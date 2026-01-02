using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_Levertech_Strategy : DlmsBaseStrategy
    {
        protected Dlms_Levertech_DataManager mDataManager { get { return (Dlms_Levertech_DataManager)BaseDataMan; } }

        public Dlms_Levertech_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica,
                                         CommandsContainer commands)
            :
            base(protocol, anagrafica, commands)
        {
            // From Way di Levertech:
            // Single phase (LEV10007...) records max 1.3  days (128 records).
            // Three  phase  LEV10107...) records max 3.25 days (314 records).
            // maxRecords = (anagrafica.IDTLT[5] == '1') ? 314 : 128;

            BaseDataMan = new Dlms_Levertech_DataManager((TimeZoneHelper.Zone)anagrafica.TMZ, anagrafica.DTI, anagrafica.KPDR);
            _Protocol.ChangeTimeSelectorBuilder(TimeRangeSelectorType.Clock);
            CreateDlmsBlockRequestHelper(BaseDataMan as Dlms_DataManager);
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            LoggerManager.Info("ID {0} - Electric meter generic strategy start", anagrafica.IDTLT);

            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.PowerMeter);
            try
            {
                if (!PrepareStartingInfo(communicationMode, sr))
                    return sr;

                if (_Protocol.FirstAssociationDone)
                {
                    LoggerManager.Info("ID {0} - Public association release", anagrafica.IDTLT);
                    _Protocol.RequestRelease();
                }

                executeResult = _Protocol.AssociationWithSecurityLevelLow(anagrafica, 0x11);
                if (executeResult != MeterCommunicationResult.OK_OK)
                {
                    sr.CommunicationResult = executeResult;
                    return sr;
                }

                bool dataCollected = false;

                if (AskCTValue())
                    dataCollected = AskDbases(sr);

                GestoreClock = new ClockHandlerDateTimeEx(this);
                GestoreClock.AdjustClock(sr, ClockHandler.AdjustPolicy.IfNeededLimited, true);

                AskEventLogs(sr);

                //GetMeterInfo(sr);

                dataCollected |= SendCommands(sr, new DLMSCommandsFromMDM(this));

                if ((!dataCollected) && (sr.CommunicationResult == MeterCommunicationResult.OK_OK))
                {
                    LoggerManager.Info("ID {0} - No new data acquired", anagrafica.IDTLT);
                    sr.CommunicationResult = MeterCommunicationResult.OK_OK;
                }
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info("ID {0} - Terminating strategy: {1}", anagrafica.IDTLT, ex.Message);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception {1}", ex, anagrafica.IDTLT, ex.Message);
                if (sr.CommunicationResult == MeterCommunicationResult.OK_OK && executeResult == MeterCommunicationResult.OK_OK)
                    executeResult = MeterCommunicationResult.NOK_HostNotResponding; //quale altro result assegnare?
            }
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Error("ID {0} - Strategy terminated for {1}", anagrafica.IDTLT, executeResult);
                sr.CommunicationResult = executeResult;
            }
            return sr;
        }

        public override void End()
        {
            LoggerManager.Info("ID {0} - Electric generic end session", anagrafica.IDTLT);
            _Protocol.RequestRelease();
        }

        protected override bool DBCustomAcquisition()
        {
            bool dataCollected = false;
            DlmsDataManagerHelper.DlmsProfileElement[] elenco = mDataManager.ActualDBases.GetPeriodicProfiles(DataHelper.Period.QuarterHour);
            if (elenco.Length != 1)
                return false;

            /* Request data for current day */
            DateTime today = mDataManager.BaseTime.ConventionalNow.Date;
            DaysInterval interval = new DaysInterval(today, today);
            if (RetrieveDBaseData(elenco[0], interval) > 0)
                dataCollected = true;

            /* Request the day before the most recent trace measure hole */
            if (mDataManager.LastMeasuredDay != null)
            {
                interval = new DaysInterval(mDataManager.LastMeasuredDay, mDataManager.LastMeasuredDay);
                if (RetrieveDBaseData(elenco[0], interval) > 0)
                    dataCollected = true;
            }

            return dataCollected;
        }

        private bool AskCTValue()
        {
            object out_obj;
            if (!AskValue(DlmsObjectId.LeverTech_CTScalerNum, DlmsAttributeId.Attr2, out out_obj))
                return false;
            mDataManager.CT_Value = (UInt16)out_obj;
            if (!AskValue(DlmsObjectId.LeverTech_CTScalerDen, DlmsAttributeId.Attr2, out out_obj))
                return false;
            mDataManager.CT_Value /= (UInt16)out_obj;
            LoggerManager.Info("ID {0} - Got CT-value = {1}", anagrafica.IDTLT, mDataManager.CT_Value);
            return true;
        }

        private void GetMeterInfo(IStrategyResult sr)
        {
            AskValue(DlmsObjectId.ActiveFirmwareIdentifier1, DlmsAttributeId.Attr2, out object outObj);
            string sVersion = (outObj.GetType() == typeof(byte[])) ? Encoding.ASCII.GetString((byte[])outObj) : (string)outObj;
            sr.MeterInfo.VF = StringByteHelper.StripNonVisibleChar(sVersion);
        }
    }
}
