using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;


namespace SACObjects.Communications.Strategies
{

    public class ChintStrategy : BaseStrategy
    {
        protected CHINTProtocol mProtocol { get { return (CHINTProtocol)baseProtocol; } }
        protected CHINTDataManager mDataManager { get { return (CHINTDataManager)BaseDataMan; } }

        public ChintStrategy(CHINTProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new CHINTDataManager(TimeZoneHelper.OFG_STANDARD_ELE, (TimeZoneHelper.Zone)anagrafica.TMZ);
            MAX_MONTHS_STORED = 10; // Valore da verificare
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.BaseDevice);
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;
            sr.CommunicationResult = MeterCommunicationResult.OK_OK;

            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Strategy Start");

            sr.CommunicationResult = MeterCommunicationResult.NOK_HostNotResponding;

            if (!AdjustDateTime(sr))
                sr.DiagnosticInformation.Add(MeterDiag.Disallineamento_clock);

            if (!AskTotalCurr(sr))
                return sr;
            if (!AskDbaseBilling(sr))
                return sr;
            if (!AskDbase15(sr))
                return sr;
            if (!AskEvents(sr))
                return sr;

            sr.CommunicationResult = MeterCommunicationResult.OK_OK;
            return sr;
        }

        public override void Terminate()
        {
            LoggerManager.Debug("ID {0} - Strategy Stop", anagrafica.IDTLT);
        }

        private bool AdjustDateTime(IStrategyResult sr)
        {
            DateTime dt = new DateTime();
            if (!DateTimeGet(ref dt))
                return false;

            TimeSpan timeDelta = mDataManager.BaseTime.ConvertDeviceToUTC(dt) - DateTimeOffset.UtcNow;
            sr.MeterInfo.ClockDisplacement = timeDelta.TotalSeconds;

            if (timeDelta.Duration() < TimeLimitToSkipSetClock.Lower)
            {
                LoggerManager.Debug("ID {0} - Time difference ({1:0.0} minutes) too low, do nothing", anagrafica.IDTLT, timeDelta.Duration().TotalMinutes);
                return true;
            }
            else if (timeDelta.Duration() > TimeLimitToSkipSetClock.Upper)
            {
                LoggerManager.Warn("ID {0} - Time difference ({1:0.0} minutes) too high, unable to be remotely set", anagrafica.IDTLT, timeDelta.Duration().TotalMinutes);
                return false;
            }
            else
            {
                dt = mDataManager.BaseTime.ConvertLocalToDeviceTime(DateTime.Now);
                DateTimeSet(dt);
            }
            return true;
        }

        private bool AskEvents(IStrategyResult sr)
        {
            uint nextImportant, nextGeneric;
            uint.TryParse(anagrafica.CODEVE1, out nextImportant);
            uint.TryParse(anagrafica.CODEVE2, out nextGeneric);

            LoggerManager.Debug("ID {0} - Asking for Important Events", sr.IDTLT);
            if (!AskEvents(sr, true, ref nextImportant))
                return false;

            LoggerManager.Debug("ID {0} - Asking for Generic Events", sr.IDTLT);
            if (!AskEvents(sr, false, ref nextGeneric))
                return false;

            return true;
        }

        // F1 and F2 class 3
        private bool AskEvents(IStrategyResult sr, bool askImportant, ref uint nextEvent)
        {
            try
            {
                byte[] ObjectId = new byte[] { 0x00, 0x00, (byte)((askImportant) ? 0x01 : 0x02), 0x00 };
                byte[] ObjectVal = new byte[] { 0x00, 0xFF };
                if (!mProtocol.ReadObject(ObjectId, 3, ref ObjectVal))
                {
                    LoggerManager.Debug("ID {0} - {1} Events Read Failure",
                        anagrafica.IDTLT, askImportant ? "Important" : "Generic");
                    return false;
                }
                if (ObjectVal == null)
                    return true;    // events queue empty... just return
                return mDataManager.EventsUnpack(sr, ref nextEvent, ref ObjectVal);
            }
            catch
            {
                LoggerManager.Debug("ID {0} - Exception Reading Events", sr.IDTLT);
            }
            return false;
        }

        // F129 class 1
        protected bool AskTotalCurr(IStrategyResult sr)
        {
            try
            {
                LoggerManager.Debug("ID {0} - Asking Current Totalizer", sr.IDTLT);
                byte[] ObjectId = new byte[] { 0xFF, 0x00, 0x01, 0x10 };
                byte[] ObjectVal = null;
                if (!mProtocol.ReadObject(ObjectId, 1, ref ObjectVal))
                {
                    LoggerManager.Debug("ID {0} - Total Current Active Power Read Failure", anagrafica.IDTLT);
                    return false;
                }
                return mDataManager.UnpackMeteringEntries(sr, ObjectVal, OutType.Tot_EP);
            }
            catch
            {
                LoggerManager.Debug("ID {0} - Exception Asking Total Current", sr.IDTLT);
            }
            return false;
        }

        // F177 class 2
        protected bool GetMonth(IStrategyResult sr, DateTime dt)
        {
            LoggerManager.Debug("ID {0} - Asking for monthly data:  {1:MMMM}", sr.IDTLT, dt);
            byte[] ObjectId = new byte[] { 0x01, 0x01, 0x01, 0x16 };
            byte[] ObjectVal = new byte[] { BcdHelper.INTtoBCD(dt.Month),
                                            BcdHelper.INTtoBCD(dt.Year-2000) };
            if (!mProtocol.ReadObject(ObjectId, 2, ref ObjectVal))
            {
                LoggerManager.Debug("ID {0} - Total Monthly Active Power Read Failure", anagrafica.IDTLT);
                return false;
            }
            ObjectVal = ObjectVal.Skip(2).ToArray();
            return mDataManager.UnpackMeteringEntries(sr, ObjectVal, OutType.Tot_EP_pf);
        }

        protected virtual bool AskDbaseBilling(IStrategyResult sr)
        {
            try
            {
                DateTime dt = DateTime.Today.AddMonths(-MAX_MONTHS_STORED).Date;

                if (dt < anagrafica.DTI.Date)
                    dt = anagrafica.DTI.Date;

                while (dt.Month < DateTime.Today.Month)
                {
                    if (anagrafica.Parameters.IsMontlyMeasurePresent(OutType.DFA, dt.Year, dt.Month))
                    {
                        dt = dt.AddMonths(1);
                        continue;
                    }

                    if (!GetMonth(sr, dt))
                        return false;

                    anagrafica.Parameters.MeasureAcquired(OutType.DFA, dt.Date);
                    dt = dt.AddMonths(1);
                }
                return true;
            }
            catch
            {
                LoggerManager.Debug("ID {0} - Exception Asking DBase Billing", sr.IDTLT);
            }
            return false;
        }

        // F101 class 2
        protected bool GetDaily15(IStrategyResult sr, DateTime dt, ref double prevTot,
            bool saveValue)
        {
            if (saveValue)
                LoggerManager.Debug("ID {0} - Asking DBase15 for day {1:d}", sr.IDTLT, dt);
            else
                LoggerManager.Debug("ID {0} - Recovering last DBase15 from day {1:d}", sr.IDTLT, dt);

            byte[] ObjectId = new byte[] { 0x01, 0x01, 0x10, 0x0C };
            byte[] ObjectVal = new byte[] { BcdHelper.INTtoBCD(dt.Minute),
                                            BcdHelper.INTtoBCD(dt.Hour),
                                            BcdHelper.INTtoBCD(dt.Day),
                                            BcdHelper.INTtoBCD(dt.Month),
                                            BcdHelper.INTtoBCD(dt.Year-2000),
                                            0x01, 0x60 };
            if (!mProtocol.ReadObject(ObjectId, 2, ref ObjectVal))
            {
                LoggerManager.Debug("ID {0} - Total Daily Active Power Read Failure", anagrafica.IDTLT);
                return false;
            }

            //Spostare in DataManagere e rimettere protetto l'accesso ai dati del MeasureDescriptor
            ObjectVal = ObjectVal.Skip(7).ToArray();
            mDataManager.ExtractDaily15(dt, ref prevTot, saveValue, ref ObjectVal);
            return true;
        }

        private bool recoverPrevTot(DateTime dt, ref double prevTot)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult();   // dummy strategy result
            int maxDays = 5;
            while (prevTot == CHINTDataManager.invalidTot && maxDays-- > 0)
            {
                dt = dt.AddDays(-1);
                bool res = GetDaily15(sr, dt, ref prevTot, false);
                if (!res)
                    return false;
            }
            return true;
        }

        protected bool AskDbase15(IStrategyResult sr)
        {
            try
            {
                bool doRecover = true;
                double prevTot = CHINTDataManager.invalidTot;
                int nDays = 0;

                DateTime dt = DateTime.Today.AddDays(-MAX_DAYS_STORED).Date;
                if (dt < anagrafica.DTI.Date)
                {
                    dt = anagrafica.DTI.Date;
                    doRecover = false;          // impossibile fare il recover...
                    if (anagrafica.DTI.TimeOfDay < mDataManager.mOFG)    //Il primo giorno da chiedere è la prima OFG *precedente* al DTI
                        dt = dt.AddDays(-1);
                }

                while (dt < DateTime.Today)
                {
                    if (anagrafica.Parameters.IsMeasurePresent(OutType.EP_15, dt))
                    {
                        prevTot = CHINTDataManager.invalidTot;
                        dt = dt.AddDays(1);
                        doRecover = true;
                        continue;
                    }

                    if (doRecover)
                    {
                        if (!recoverPrevTot(dt, ref prevTot))
                            return false;
                        doRecover = false;
                    }

                    bool res = GetDaily15(sr, dt, ref prevTot, true);
                    if (!res)
                        return false;

                    nDays++;

                    anagrafica.Parameters.MeasureAcquired(OutType.EP_15, dt);
                    dt = dt.AddDays(1);
                }

                if (nDays > 0)
                    LoggerManager.Debug("ID {0} - New DBase15 days retrieved: {1} new days out", sr.IDTLT, nDays);
                else
                    LoggerManager.Debug("ID {0} - No new DBase15 values to request", sr.IDTLT);

                return (nDays > 0);
            }
            catch
            {
                LoggerManager.Debug("ID {0} - Exception Asking DBase 15", sr.IDTLT);
            }
            return false;
        }

        protected bool DateTimeGet(ref DateTime dt)
        {
            byte[] ObjectId = new byte[] { 0x00, 0x00, 0x02, 0x00 };
            byte[] ObjectVal = null;
            if (!mProtocol.ReadObject(ObjectId, 1, ref ObjectVal))
            {
                LoggerManager.Debug("ID {0} - Clock read failure", anagrafica.IDTLT);
                return false;
            }

            dt = mDataManager.DateTimeUnpack(ObjectVal.Take(6).ToArray(), true);

            LoggerManager.Debug("ID {0} - Clock value is {1}", anagrafica.IDTLT, dt);
            return true;
        }

        protected bool DateTimeSet(DateTime dt)
        {
            byte[] ObjectId = new byte[] { 0x00, 0x00, 0x40, 0x03 };
            byte[] ObjectVal = new byte[6];
            ObjectVal[0] = BcdHelper.INTtoBCD(dt.Second);
            ObjectVal[1] = BcdHelper.INTtoBCD(dt.Minute);
            ObjectVal[2] = BcdHelper.INTtoBCD(dt.Hour);
            ObjectVal[3] = BcdHelper.INTtoBCD(dt.Day);
            ObjectVal[4] = (byte)(0x80 | BcdHelper.INTtoBCD(dt.Month));
            ObjectVal[5] = BcdHelper.INTtoBCD(dt.Year - 2000);
            if (mProtocol.WriteObject(ObjectId, ObjectVal))
            {
                LoggerManager.Debug("ID {0} - Clock set to {1}", anagrafica.IDTLT, dt);
                return true;
            }
            else
            {
                LoggerManager.Warn("ID {0} - Clock set failed", anagrafica.IDTLT);
                return false;
            }
        }

    }
}
