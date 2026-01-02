using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{

    public class DlmsGsmEmhStrategy : Dlms_GME_Strategy
    {
        public DlmsGsmEmhStrategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new Dlms_EMH_DataManager(anagrafica.DTI);
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.PowerMeter);
            try
            {
                if (!PrepareStartingInfo(communicationMode, sr))
                {
                    return sr;
                }

                bool someDataCollected = false;
                if (ExecuteNormalStrategy) //Per evitare di leggere misure nel caso di direttiva anonima
                {
                    //Nota: l'EMH quando gestito in HDLMS non può rimettere il clock con il test di chiamata perchè non conoscendo la VF
                    //non può caricare la tabella degli short name corretta.

                    //Associazione con Password per rimettere l'orologio
                    const ushort ClientSAP_DATA_COLLECTION = 32;
                    ushort PhysicalDeviceAddress = DlmsEMHProtocol.PhysicalDeviceServerFromIDTLT(anagrafica.IDTLT);
                    executeResult = _Protocol.AssociationWithSecurityLevelLow(anagrafica, ClientSAP_DATA_COLLECTION, 16, PhysicalDeviceAddress, false);

                    if (executeResult != MeterCommunicationResult.OK_OK)
                    {
                        sr.CommunicationResult = executeResult;
                        return sr;
                    }

                    #region Adjust Clock and TMZ ==================================================================================

                    sr.Bookmark = BookMarks.Clock;
                    GestoreClock.AdjustClock(sr, Policy, false);

                    #endregion

                    if (AskScaler())
                    {
                        AskForPeriodicData(sr, ref someDataCollected);

                        someDataCollected |= AskDbases(sr);

                        someDataCollected |= AskCurrentValues(sr);

                        AskEventLogs(sr);

                        SendCommands(sr, new GME_DLMSCommandsFromMDM(this));
                    }
                    else
                    {
                        // Bisogna segnalare che la comunicazione non è ok ma cosa ci mettiamo? Se è un problema di comunicazione
                        //c'è già l'indicazione? Verificare
                        sr.CommunicationResult = MeterCommunicationResult.KO_InternalError;
                    }
                }
                else
                {
                    SetCommunicationResultForCallWithParameters(sr);
                }
                if ((!someDataCollected) && (sr.CommunicationResult == MeterCommunicationResult.OK_OK))
                {
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - No new data acquired");
                    sr.CommunicationResult = MeterCommunicationResult.OK_OK;
                }
            }
            catch (System.IO.IOException ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - IO-Exception {ex.Message}");
                sr.CommunicationResult = MeterCommunicationResult.NOK_HostNotResponding;
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Terminating strategy: {ex.Message}");
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Exception {ex.Message}");
                if (sr.CommunicationResult == MeterCommunicationResult.OK_OK && executeResult == MeterCommunicationResult.OK_OK)
                    executeResult = MeterCommunicationResult.NOK_HostNotResponding; //quale altro result assegnare?
            }
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Strategy terminated for {executeResult}");
                sr.CommunicationResult = executeResult;
            }
            return sr;
        }

        private bool AskScaler()
        {
            return AskScaler(
                DlmsObjectId.Demand_ActivePowerImport, DlmsAttributeId.Attr3,//Riccardo era 4
                DlmsObjectId.ElectricalTotEP, DlmsAttributeId.Attr3,
                DlmsObjectId.ElectricalMaxEPF1, DlmsAttributeId.Attr3
                );
        }

        protected override bool Syncronize(TimeSpan offset)
        {
            ClockValue TimeToSet = GetTimeForSync(offset);

            if ((TimeToSet.When.Date == CalendarHelper.GetEndOfDaylightSaving(TimeToSet.When.Year).Date) || (TimeToSet.When.Date == CalendarHelper.GetStartOfDaylightSaving(TimeToSet.When.Year).Date))
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Set clock is not permitted today for chance DST");
                return false;
            }
            return (SendValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr2, TimeToSet) == DlmsResult.Success);
        }

        protected override int AskWithSelection(DlmsObjectId obis, DateTime dtStartTime, DateTime dtEndTime, out XmlDocument docResponse)
        {
            if (obis == DlmsObjectId.LoadProfileRecordingPeriod1)
                return AskTimedSelectiveAccess(obis, dtStartTime.AddMinutes(-15), dtEndTime.AddMinutes(-14).AddSeconds(-59), out docResponse);
            else
                return base.AskWithSelection(obis, dtStartTime, dtEndTime, out docResponse);
        }

        protected override bool IsMeasurePresent(OutType otGrandezza, DateTime date)
        {
            if (date.Date == anagrafica.DTI)
            {

                if (anagrafica.Parameters.IsMeasurePresent(otGrandezza, date))
                {
                    //Se la DTI è già presente devo decidere se richiederla o no
                    //Se manca il giorno successivo alla DTI allora chiedo anche la DTI.
                    DateTime dt = anagrafica.Parameters.GetYoungestTimestamp(otGrandezza);
                    if (dt > anagrafica.DTI)
                        return true;
                    else
                        return false;
                }
                else
                {
                    //Se manca la DTI la chiedo
                    return false;
                }
            }
            return anagrafica.Parameters.IsMeasurePresent(otGrandezza, date);
        }

        protected bool AskCurrentValues(IStrategyResult sr)
        {

            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                return false;
            }

            sr.Bookmark = BookMarks.Readings;
            object obj;
            MeterReading mr;
            List<MeterReading> list = new List<MeterReading>();
            DateTime Adesso = DateTime.Now;

            // Active Imported  ---------------------------       
            if (AskValue(DlmsObjectId.ElectricalTotEP, DlmsAttributeId.Attr2, out obj))
            {
                mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EP, Check = ValidityCheck.Ok, Value = (Int32)obj, Timestamp = Adesso };
                list.Add(mr);
            }

            // Reactive Inductive Imported  ---------------
            if (AskValue(DlmsObjectId.ElectricalTotEQInd, DlmsAttributeId.Attr2, out obj))
            {
                mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EQInd, Check = ValidityCheck.Ok, Value = (Int32)obj, Timestamp = Adesso };
                list.Add(mr);
            }

            // Reactive Capacitive Imported  --------------
            if (AskValue(DlmsObjectId.ElectricalTotEQCap, DlmsAttributeId.Attr2, out obj))
            {
                mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EQCap, Check = ValidityCheck.Ok, Value = (Int32)obj, Timestamp = Adesso };
                list.Add(mr);
            }

            // Active Exported  ---------------------------
            if (AskValue(DlmsObjectId.ElectricalTotEPExp, DlmsAttributeId.Attr2, out obj))
            {
                mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EPexp, Check = ValidityCheck.Ok, Value = (Int32)obj, Timestamp = Adesso };
                list.Add(mr);
            }

            // Reactive Inductive Exported  ---------------
            if (AskValue(DlmsObjectId.ElectricalTotEQIndExp, DlmsAttributeId.Attr2, out obj))
            {
                mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EQexpInd, Check = ValidityCheck.Ok, Value = (Int32)obj, Timestamp = Adesso };
                list.Add(mr);
            }

            // Reactive Capacitive Exported  --------------
            if (AskValue(DlmsObjectId.ElectricalTotEQCapExp, DlmsAttributeId.Attr2, out obj))
            {
                mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EQexpCap, Check = ValidityCheck.Ok, Value = (Int32)obj, Timestamp = Adesso };
                list.Add(mr);
            }

            // Max Active Imported  -----------------------          
            if (AskValue(DlmsObjectId.ElectricalMaxEP, DlmsAttributeId.Attr2, out obj))
            {
                list.Add(new MeterReading() { PhysicalQuantity = OutType.PiccoPotAtt, Check = ValidityCheck.Ok, Value = (UInt32)obj, Timestamp = Adesso });
            }

            // Max Active Exported  -----------------------
            if (AskValue(DlmsObjectId.ElectricalMaxEPExp, DlmsAttributeId.Attr2, out obj))
            {
                list.Add(new MeterReading() { PhysicalQuantity = OutType.PiccoPotAttExp, Check = ValidityCheck.Ok, Value = (UInt32)obj, Timestamp = Adesso });
            }

            //Scaling  ------------------------------------
            ApplyScaler(list);
            sr.Readings.AddRange(list);
            return true;
        }

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            try
            {
                if (executeResult == MeterCommunicationResult.OK_OK)
                {
                    sr.Bookmark = BookMarks.Periodics;
                    // VF ---------------------------------------------------------------------------------------------
                    LoadValue(sr, DlmsObjectId.ActiveFirmwareIdentifier1, DlmsAttributeId.Attr2);
                }
                else
                {
                    LoggerManager.Warn($"ID {sr.IDTLT}: Method not executed for previous error {executeResult}");
                }
            }
            finally
            {

            }
        }

    }
}
