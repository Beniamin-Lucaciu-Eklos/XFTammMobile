//#define MyTest

using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsGsmLandisGyrStrategyTnv : DlmsGmeStrategyTnv
    {
        public DlmsGsmLandisGyrStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new DlmsLandisGyrDataManagerTnv(anagrafica.DTI);
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.PowerMeter);
            try
            {
                PrepareStartingInfo(communicationMode, sr);

                bool someDataCollected = false;

                if (ExecuteNormalStrategy) //Per evitare di leggere misure nel caso di direttiva anonima
                {
                    //Nota: il Landis non può rimettere il clock con il test di chiamata perchè non conoscendo la VF
                    //non può caricare la tabella degli short name corretta.
                    ExecuteStandardStrategy(sr, ref someDataCollected);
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

        private void ExecuteStandardStrategy(IStrategyResult sr, ref bool someDataCollected)
        {
            #region Association LLS ==============================================================================

            //Associazione con Password per rimettere l'orologio
            const ushort ClientSAP_DATA_COLLECTION = 32;
            executeResult = dlmsProtocolTnv.AssociationWithSecurityLevelLow(anagrafica, ClientSAP_DATA_COLLECTION);
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                sr.CommunicationResult = executeResult;
                return;
            }

            #endregion Association LLS ============================================================================


            #region Adjust Clock and TMZ ==================================================================================

            sr.Bookmark = BookMarks.Clock;
            GestoreClock.AdjustClock(sr, Policy, false);

            #endregion Adjust Clock and TMZ ========================================================================

#if (MyTest)
                    Sniffer_LandisGyr();
#else

            if (AskScaler())
            {
                #region Periodic Data ===============================================================================

                AskForPeriodicData(sr, ref someDataCollected);

                someDataCollected |= AskDbases(sr);

                someDataCollected |= AskCurrentValues(sr);

                #endregion Periodic Data =============================================================================


                #region Gestione semplificata degli eventi ====================================================================

                AskEventLogs(sr);           //Solo Std

                #endregion Gestione semplificata degli eventi =================================================================

                SendCommands(sr, new GmeDlmsCommandsFromMdmTnv(this));
            }
            else
            {
                // Bisogna segnalare che la comunicazione non è ok ma cosa ci mettiamo? Se è un problema di comunicazione
                //c'è già l'indicazione? Verificare
                sr.CommunicationResult = MeterCommunicationResult.KO_InternalError;
            }
#endif
        }

        private bool AskScaler()
        {
            return AskScaler(
                DlmsObjectId.Demand_ActivePowerImport, DlmsAttributeId.Attr4,
                DlmsObjectId.ElectricalTotEP, DlmsAttributeId.Attr3,
                DlmsObjectId.ElectricalMaxEPF1, DlmsAttributeId.Attr3
                );
        }

#if (MyTest)
            public void Sniffer_LandisGyr()
            {
                LoggerManager.Debug("Start sniffing LandisGyr...");
                object ob;

                //Load profile
                LoggerManager.Debug("Sniffing LoadProfile Objects and scaler..");
                AskValue(DlmsObjectId.LoadProfileRecordingPeriod1, DlmsAttributeId.Attr3, out ob);
                AskValue(DlmsObjectId.Demand_ActivePowerImport, DlmsAttributeId.Attr4, out ob);
                AskValue(DlmsObjectId.Demand_ActivePowerExport, DlmsAttributeId.Attr4, out ob);
                AskValue(DlmsObjectId.Demand_ReactiveQI, DlmsAttributeId.Attr4, out ob);
                AskValue(DlmsObjectId.Demand_ReactiveQII, DlmsAttributeId.Attr4, out ob);
                AskValue(DlmsObjectId.Demand_ReactiveQIII, DlmsAttributeId.Attr4, out ob);
                AskValue(DlmsObjectId.Demand_ReactiveQIV, DlmsAttributeId.Attr4, out ob);

                ////Billing profile
                LoggerManager.Debug("Sniffing Billing profile Objects and scaler..");
                AskValue(DlmsObjectId.Dbase_Billing_Period_Schema1_L, DlmsAttributeId.Attr3, out ob);

                //Valori correnti e billing
                AskValue(DlmsObjectId.ElectricalTotEP, DlmsAttributeId.Attr3, out ob);
                AskValue(DlmsObjectId.ElectricalTotEPExp, DlmsAttributeId.Attr3, out ob);
                AskValue(DlmsObjectId.ElectricalTotEQInd, DlmsAttributeId.Attr3, out ob);
                AskValue(DlmsObjectId.ElectricalTotEQCap, DlmsAttributeId.Attr3, out ob);
                AskValue(DlmsObjectId.ElectricalTotEQIndExp, DlmsAttributeId.Attr3, out ob);
                AskValue(DlmsObjectId.ElectricalTotEQCapExp, DlmsAttributeId.Attr3, out ob);
                //AskValue(DlmsObjectId.ElectricalMaxEP, DlmsAttributeId.Attr3, out ob);  Non c'è
                AskValue(DlmsObjectId.ElectricalMaxEPF1, DlmsAttributeId.Attr3, out ob);
            }
#endif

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
            bool ScambiaTabella = false;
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
            try
            {
                if (AskValue(DlmsObjectId.ElectricalTotEP, DlmsAttributeId.Attr2, out obj))
                {
                    mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EP, Check = ValidityCheck.Ok, Value = (long)obj, Timestamp = Adesso };
                    list.Add(mr);
                }
            }
            catch
            {
                // Potrei essere qui perchè la tabella è sbagliata, provo a scambiarla con la B31a
                ScambiaTabella = true;
                LoggerManager.Warn($"ID {sr.IDTLT}: Error reading Tot_EP, try load B31old CAT");
            }

            //Si cambia la tabella di conversione tra OBIS e ShortName
            if (ScambiaTabella)
            {
                dlmsProtocolTnv.LoadNewCat(sr.IDTLT, "B31old");

                if (AskValue(DlmsObjectId.ElectricalTotEP, DlmsAttributeId.Attr2, out obj))
                {
                    mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EP, Check = ValidityCheck.Ok, Value = (long)obj, Timestamp = Adesso };
                    list.Add(mr);
                }
            }

            // Reactive Inductive Imported  ---------------
            if (AskValue(DlmsObjectId.ElectricalTotEQInd, DlmsAttributeId.Attr2, out obj))
            {
                mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EQInd, Check = ValidityCheck.Ok, Value = (long)obj, Timestamp = Adesso };
                list.Add(mr);
            }

            // Reactive Capacitive Imported  --------------
            if (AskValue(DlmsObjectId.ElectricalTotEQCap, DlmsAttributeId.Attr2, out obj))
            {
                mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EQCap, Check = ValidityCheck.Ok, Value = (long)obj, Timestamp = Adesso };
                list.Add(mr);
            }

            // Active Exported  ---------------------------
            if (AskValue(DlmsObjectId.ElectricalTotEPExp, DlmsAttributeId.Attr2, out obj))
            {
                mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EPexp, Check = ValidityCheck.Ok, Value = (long)obj, Timestamp = Adesso };
                list.Add(mr);
            }

            // Reactive Inductive Exported  ---------------
            if (AskValue(DlmsObjectId.ElectricalTotEQIndExp, DlmsAttributeId.Attr2, out obj))
            {
                mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EQexpInd, Check = ValidityCheck.Ok, Value = (long)obj, Timestamp = Adesso };
                list.Add(mr);
            }

            // Reactive Capacitive Exported  --------------
            if (AskValue(DlmsObjectId.ElectricalTotEQCapExp, DlmsAttributeId.Attr2, out obj))
            {
                mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EQexpCap, Check = ValidityCheck.Ok, Value = (long)obj, Timestamp = Adesso };
                list.Add(mr);
            }

            // Max Active Imported  -----------------------
            DlmsObjectId[] maxImpIds = { DlmsObjectId.ElectricalMaxEPF1, DlmsObjectId.ElectricalMaxEPF2, DlmsObjectId.ElectricalMaxEPF3, DlmsObjectId.ElectricalMaxEPF4 };
            mr = new MeterReading() { PhysicalQuantity = OutType.PiccoPotAtt, Check = ValidityCheck.Null, Value = 0, Timestamp = Adesso };
            foreach (DlmsObjectId id in maxImpIds)
            {
                if (AskValue(id, DlmsAttributeId.Attr2, out obj))
                {
                    mr.Value = Math.Max((int)obj, mr.Value.Value);
                    mr.Check = ValidityCheck.Ok;
                }
            }
            if (executeResult == MeterCommunicationResult.OK_OK)
                list.Add(mr);

            // Max Active Exported  -----------------------
            DlmsObjectId[] maxExpIds = { DlmsObjectId.ElectricalMaxEPExpF1, DlmsObjectId.ElectricalMaxEPExpF2, DlmsObjectId.ElectricalMaxEPExpF3, DlmsObjectId.ElectricalMaxEPExpF4 };
            mr = new MeterReading() { PhysicalQuantity = OutType.PiccoPotAttExp, Check = ValidityCheck.Null, Value = 0, Timestamp = Adesso };
            foreach (DlmsObjectId id in maxExpIds)
            {
                if (AskValue(id, DlmsAttributeId.Attr2, out obj))
                {
                    mr.Value = Math.Max((int)obj, mr.Value.Value);
                    mr.Check = ValidityCheck.Ok;
                }
            }
            if (executeResult == MeterCommunicationResult.OK_OK)
                list.Add(mr);

            //Scaling  ------------------------------------
            ApplyScaler(list);
            sr.Readings.AddRange(list);
            return true;
        }

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                sr.Bookmark = BookMarks.Periodics;
                // VF ---------------------------------------------------------------------------------------------
                LoadValue(sr, DlmsObjectId.ActiveFirmwareIdentifier1, DlmsAttributeId.Attr2);

                //GetValue(DlmsObjectId.ManufacturingNumber, DlmsAttributeId.Attr2, sr);

                //GetValue(DlmsObjectId.DeviceID, DlmsAttributeId.Attr2, sr);

                // Diagnostica ------------------------------------------------------------------------------------
            }
            else
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Method not executed for previous error {executeResult}");
            }
        }
    }
}

