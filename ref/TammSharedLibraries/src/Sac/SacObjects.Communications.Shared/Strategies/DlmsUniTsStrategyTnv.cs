using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
using static SACObjects.Communications.DataManagers.DlmsUniTsDataManagerTnv;
using static SACObjects.Communications.Protocols.DlmsProtocolTnv;

namespace SACObjects.Communications.Strategies
{
    public abstract class DlmsUnitsStrategyTnv : DlmsBaseStrategyTnv, IPacketEncode
    {
        #region Costanti
        //Sarebbe stato più corretto definirla nella strategia Dlms_UNITSpm1_Strategy perché tipica del MP, però è usata anche da alcuni PP4
        public const int FIRMWARE_BLOCK_SIZE = 183; //Aggiornare anche il SACService.BLL.ConfigurationManager.LoadFirmwareIfMissing
        #endregion

        #region Opzioni

        protected ushort MAX_NUMBER_OF_EVENTS_PER_REQUEST;      //Massimo numero di eventi per ogni richiesta (dato che in UNITS non esiste BlockResponse)
        protected ushort MAX_NUMBER_OF_EVENTS_REQ_PER_SESSION;  //Massimo numero di richieste di eventi (per limitare il tempo della comunicazione)
        protected bool ConfigurationRequired;

        //protected bool MaintenanceWindowStartTimesInMinutes = false;
        //protected int UniTsVersion = 1;  //0: prima edizione con finestre in minuti, 1: le FAQ dicono in secondi, 2: nuova edizione senza array per le finestre dei GW

        public class MaintenanceWindowOptions
        {
            public bool OffsetInSeconds;
            public bool WindowsArray;          //Usato solo nei GW nella prima versione della normativa
            public static MaintenanceWindowOptions ConfigForV1
            {
                get
                {
                    MaintenanceWindowOptions x = new MaintenanceWindowOptions();
                    x.OffsetInSeconds = false;
                    x.WindowsArray = true;
                    return x;
                }
            }
            public static MaintenanceWindowOptions ConfigForV1FAQ
            {
                get
                {
                    MaintenanceWindowOptions x = new MaintenanceWindowOptions();
                    x.OffsetInSeconds = true;
                    x.WindowsArray = true;
                    return x;
                }
            }
            public static MaintenanceWindowOptions ConfigForV2
            {
                get
                {
                    return new MaintenanceWindowOptions()
                    {
                        OffsetInSeconds = true,
                        WindowsArray = false
                    };
                }
            }
        }

        protected MaintenanceWindowOptions Option_MaintenanceWindow;

        public DlmsDataType Option_AutoconnectDestinationListType { get; protected set; }

        #endregion

        public int CF_For_Billing;

        public DlmsUnitsStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 64;   //Misura prevista da EDMI
            MAX_NUMBER_OF_EVENTS_REQ_PER_SESSION = 10;  //TODO: [Lorenzo] Misura da valutare, per adesso stiamo larghi
            BaseDataMan = new DlmsUniTsPxxDataManagerTnv();
            if (dlmsProtocolTnv != null)
                dlmsProtocolTnv.ChangeTimeSelectorBuilder(TimeRangeSelectorType.Unix);
            base.GetDlmsFullObjectForActualDevice = DlmsObjectInfoUniTsTnv.GetDlmsFullObject;
            base.MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = 13;
            base.IsGetWithListSupported = true;
            this.ConfigurationRequired = true;
            PresetContext = new DlmsContextInfo() { NegotiatedMaxPduSize = 229, ConformanceBit_BlockTransferWithGet = false };
            this.ManSecLvl = ManagementSecurityLevel.Pre_established;
            //this.CipherType = CipheringType.Global;
            GestoreClock = new ClockHandlerUnixTnv(this);
            Option_MaintenanceWindow = MaintenanceWindowOptions.ConfigForV1;
            Option_AutoconnectDestinationListType = DlmsDataType.VisibleString;
            CF_For_Billing = 20;
            CreateDlmsBlockRequestHelper(BaseDataMan as DlmsDataManagerTnv);
        }

        public override void OffLineExecute(IStrategyResult sr)
        {
            (BaseDataMan as MeasureStorageDataManager).EarlyReadingsRemove(sr.Id, anagrafica.DTI);
            base.OffLineExecute(sr);

            //protected virtual void Cleanup(IStrategyResult sr)
            //Se non è attivo l'apposito modulo, le curve di Tot_Vm_h vengono rimosse
            if (sr.Trace.Any(t => t.PhysicalQuantity == OutType.Tot_Vm_h)
                && !ModulesCache.IsAuthorized(anagrafica.DISCO, ModulesCache.MODULOCURVETOTALIZZATORIORARI))
                sr.Trace.RemoveAll(t => t.PhysicalQuantity == OutType.Tot_Vm_h);

            //BaseDataMan.ClearMeasuresContainer();

            //Inserimento contatore finale su strategy result
            ReportCurrentFrameCounters(sr.CurrentDeviceConfiguration);
            //Aggiornamento contatore finale in anagrafica (a rischio perdita in caso di riavvio)
            UpdateAnagraficaFrameCounters(0);
        }


        #region NBIoT_Setup

        //Questi metodi sono solo NBIoT e quindi andrebbero messi nella DlmsUniTS12StrategyTnv. Purtroppo alcuni
        //NBIoT (ad esempio Metersit) non derivano dalla DlmsUniTS12StrategyTnv e quindi scelgo di metterli qui.

        public virtual void CheckNbiotSetup(StrategyCommand Sc, ref StatoComando tmpEsito, ref string ErrorMsg)
        {
            CheckNbiotSetup(DlmsObjectId.NBIoT_Setup, 8, Sc, ref tmpEsito, ref ErrorMsg);
        }

        public class ParametersForNbiotSetup
        {
            public ushort? Plmn { get; set; }
            public ushort? Earfcn { get; set; }
            public uint? T_3412 { get; set; }
            public ushort? T_3324 { get; set; }
            public byte? Energy_strategy { get; set; }
        }

        public static ParametersForNbiotSetup PrepareParametersForNbiotSetup(string Plmn, string Earfcn, string T_3412, string T_3324, string Energy_strategy)
        {
            ParametersForNbiotSetup parametersForNbiotSetup = new ParametersForNbiotSetup();

            if (!string.IsNullOrEmpty(Plmn))
            {
                if (!ushort.TryParse(Plmn, out ushort uplmn))
                {
                    LoggerManager.Error($"{Plmn} is not a correct value for Plmn");
                    return null;
                }
                parametersForNbiotSetup.Plmn = uplmn;
            }
            else
                parametersForNbiotSetup.Plmn = null;


            if (!string.IsNullOrEmpty(Earfcn))
            {
                if (!ushort.TryParse(Earfcn, out ushort uearfcn))
                {
                    LoggerManager.Error($"{Earfcn} is not a correct value for Earfcn");
                    return null;
                }
                parametersForNbiotSetup.Earfcn = uearfcn;
            }
            else
                parametersForNbiotSetup.Earfcn = null;


            if (!string.IsNullOrEmpty(T_3412))
            {
                if (!uint.TryParse(T_3412, out uint ut_3412))
                {
                    LoggerManager.Error($"{T_3412} is not a correct value for T_3412");
                    return null;
                }
                parametersForNbiotSetup.T_3412 = ut_3412;
            }
            else
                parametersForNbiotSetup.T_3412 = null;


            if (!string.IsNullOrEmpty(T_3324))
            {
                if (!ushort.TryParse(T_3324, out ushort ut_3324))
                {
                    LoggerManager.Error($"{T_3324} is not a correct value for T_3324");
                    return null;
                }
                parametersForNbiotSetup.T_3324 = ut_3324;
            }
            else
                parametersForNbiotSetup.T_3324 = null;

            if (!string.IsNullOrEmpty(Energy_strategy))
            {
                if (!byte.TryParse(Energy_strategy, out byte uenergy_strategy))
                {
                    LoggerManager.Error($"{T_3324} is not a correct value for T_3324");
                    return null;
                }
                parametersForNbiotSetup.Energy_strategy = uenergy_strategy;
            }
            else
                parametersForNbiotSetup.Energy_strategy = null;

            return parametersForNbiotSetup;

        }

        public void CheckNbiotSetup(DlmsObjectId Obis, int StructureLenght, StrategyCommand Sc, ref StatoComando tmpEsito, ref string ErrorMsg)
        {
            //Rilettura del NBIOT_SETUP 
            if (!AskValue(Obis, DlmsAttributeId.Attr2, out object oResult))
            {
                ErrorMsg = "Error reading NBIoT_Setup";
                LoggerManager.Error(ErrorMsg);
                tmpEsito = StatoComando.Ko;
                return;
            }

            DlmsValueAndType[] Vobject = (DlmsValueAndType[])oResult;
            if (Vobject.Length != StructureLenght)
            {
                ErrorMsg = $"The lenght of NBIoT_Setup structure is not correct: aspected {StructureLenght}, received {Vobject.Length}";
                LoggerManager.Error(ErrorMsg);
                tmpEsito = StatoComando.Ko;
                return;
            }
            string[] ParamFromCommand = Sc.Value.Split(';');  //In caso di comando PLMM in Sc non ci sono ';'

            string plmn = ParamFromCommand.Length > 0 ? ParamFromCommand[0] : null;
            string earfcn = ParamFromCommand.Length > 1 ? ParamFromCommand[1] : null;
            string t_3412 = ParamFromCommand.Length > 2 ? ParamFromCommand[2] : null;
            string t_3324 = ParamFromCommand.Length > 3 ? ParamFromCommand[3] : null;
            string energy_strategy = ParamFromCommand.Length > 4 ? ParamFromCommand[4] : null;

            ParametersForNbiotSetup Param = PrepareParametersForNbiotSetup(plmn, earfcn, t_3412, t_3324, energy_strategy);

            if (Param is null)
            {
                //Non dovrei mai arrivare qui perchè altrimenti non avrei spedito il comando
                tmpEsito = StatoComando.Ko;
                return;
            }

            if (Param.Plmn.HasValue)
            {
                if (Param.Plmn != (uint)Vobject[0].value)
                {
                    ErrorMsg = $"The PLMN value is not correct: aspected {Param.Plmn}, received {(uint)Vobject[0].value}";
                }
            }

            if (Param.Earfcn.HasValue)
            {
                if (Param.Earfcn != (ushort)Vobject[2].value)
                {
                    ErrorMsg = $"The Earfcn value is not correct: aspected {Param.Earfcn}, received {(ushort)Vobject[2].value}";
                }
            }

            if (Param.T_3412.HasValue)
            {
                if (Param.T_3412 != (uint)Vobject[4].value)
                {
                    ErrorMsg = $"The Earfcn value is not correct: aspected {Param.T_3412}, received {(ushort)Vobject[4].value}";
                }
            }

            if (Param.T_3324.HasValue)
            {
                if (Param.T_3324 != (ushort)Vobject[5].value)
                {
                    ErrorMsg = $"The Earfcn value is not correct: aspected {Param.T_3324}, received {(ushort)Vobject[5].value}";
                }
            }
            if (Param.Energy_strategy.HasValue)
            {
                if (Param.Energy_strategy != (byte)Vobject[7].value)
                {
                    ErrorMsg = $"The Earfcn value is not correct: aspected {Param.Energy_strategy}, received {(byte)Vobject[7].value}";
                }
            }

            if (!string.IsNullOrEmpty(ErrorMsg))
            {
                tmpEsito = StatoComando.Ko;
                LoggerManager.Error(ErrorMsg); //In caso di multipli errori viene loggato solo l'ultimo
            }
        }

        /// <summary>
        /// Esegue delle azioni dopo aver eseguito un comando, utile per una rilettura del parametro appena scritto
        /// </summary>
        /// <param name="Request"></param>
        public override void PostExecutionActions(StrategyCommand Sc, ref StatoComando tmpEsito, ref string ErrorMsg)
        {
            if (tmpEsito == StatoComando.Ok && (Sc.Key == "PLMN" || Sc.Key == "NBIOT_SETUP"))
            {
                CheckNbiotSetup(Sc, ref tmpEsito, ref ErrorMsg);
            }
        }

        #endregion NBIoT_Setup


        void ReportCurrentFrameCounters(DeviceConfiguration dc)
        {

            if (dc is SharedDataStore.Configurations.IFrameCounters fcdc)
            {
                //(dc as GasMeterConfiguration).FCON = (int?)(_Protocol.FrameCounterLocal ?? _Protocol.online_frame_counter);
                fcdc.FCON = (int?)dlmsProtocolTnv?.online_frame_counter;
                fcdc.FCOF = (int?)dlmsProtocolTnv?.offline_frame_counter;
            }
        }
        protected void UpdateAnagraficaFrameCounters(int profile_id)    //Al momento usiamo sempre PROFILE_ID = 0 ma non si sa mai
        {
            if (profile_id != 0)
                throw new ArgumentException("Multiple profiles not supported", "profile_id");
            if (dlmsProtocolTnv.online_frame_counter.HasValue && anagrafica.Parameters.parameters.FCON != dlmsProtocolTnv.online_frame_counter)
            {
                anagrafica.Parameters.parameters.FCON = (int)dlmsProtocolTnv.online_frame_counter;
            }
            if (dlmsProtocolTnv.offline_frame_counter.HasValue && anagrafica.Parameters.parameters.FCOFF != dlmsProtocolTnv.offline_frame_counter)
            {
                anagrafica.Parameters.parameters.FCOFF = (int)dlmsProtocolTnv.offline_frame_counter;
            }
        }


        public override void End()
        {
            //E' necessario non creare il decoder in chiaro perchè altrimenti perdiamo il frame counter.
            //Il wrapper crea la ReleaseRequest in chiaro anche se il decoder usato è quello cifrato.
            //Speriamo che mantenga questo comportamento anche in futuro.

            dlmsProtocolTnv.PresetPublicAssociation(anagrafica.IDTLT, false);
            base.End();
        }

        protected virtual UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get
            {
                return new UniTsCommandsFromMdmTnv(this);
            }
        }

        protected virtual bool DBaseReadRequired { get { return true; } }
        protected virtual bool MetrologicalEventReadRequired { get { return true; } }

        /// <summary>
        /// Lettura dal meter della versione Firmware se sconosciuta ma richiesta dal VersionHelper
        /// </summary>
        /// <param name="sr"></param>
        /// <returns></returns>
        protected virtual bool RequiredInfoAvailable(IStrategyResult sr)
        {
            if (DeviceFirmwareVersion?.IsUnknown == true)
            {
                int Retrieved = MultiLoadOfAttr2From(sr, VfObjects);

                //Se
                if (Retrieved <= 0 || executeResult != MeterCommunicationResult.OK_OK)
                {
                    LoggerManager.Info($"ID {sr.IDTLT} - Try to refresh the FrameCounter after an error in the first packet");
                    RefreshRemoteManagmentFC();
                    MultiLoadOfAttr2From(sr, VfObjects);
                }
                return DeviceFirmwareVersion.Renew(sr.MeterInfo.VF);
            }
            return true;
        }


        protected void RefreshRemoteManagmentFC()
        {
            executeResult = MeterCommunicationResult.OK_OK; //altrimenti il codice successivo trova l'errore e non procede con le richieste

            LoggerManager.Info($"ID {IDTLT} - Refreshing Remote FC");
            dlmsProtocolTnv.PresetPublicAssociation(anagrafica.IDTLT);
            UInt32? counter = FrameCounterReadRemote();
            dlmsProtocolTnv.PresetManagementAssociation(anagrafica, counter, GetDeviceSysT, GetSacSysT, PresetContext);
        }


        /// <summary>
        /// Effettua il Load (Ask+Store) dell'attr2 degli OBIS elencati
        /// </summary>
        /// <param name="sr"></param>
        /// <param name="objId"></param>
        /// <returns></returns>
        protected int MultiLoadOfAttr2From(IStrategyResult sr, DlmsObjectId[] objId)
        {
            return MultipleRequestLoad(objId.Select(t => (t, DlmsAttributeId.Attr2)), sr);
        }

        #region billing

        protected bool ReadSnapshotPeriodDataBuffer(IStrategyResult sr, DlmsObjectId logProfileId, DlmsObjectId CounterId, uint LastKnownCodeEve)
        {
            //Nota 1: Il valore che abbiamo sempre considerato il contatore dell'EOB che arriva con la CF97 e CF20
            //NON è il reale contatore ma è incrementato di uno. Quindi se l'ultimo EOB ha il counter = 70 nella CF97 arriva 71
            //e noi associamo il progressivo evento = 71. Ora che si fa accesso selettivo occorre decrementare quel valore nella richiesta
            //e incrementarlo quando si memorizza l'evento per mantenere compatibilità con prima

            //Nota 2: l'ultimo snapshot acquisito viene aggiornato in cache, db e in futuro su Redis in base 
            //all'evento "Snapshot acquired at " creato dal SAC ogni volta che legge un periodo di fatturazione.
            //La funzione è codeves.UpdateAnagrafica(sr.Events) dentro la OffLineExecute del SessionManager

            //Se sono qua LastSnapshotReceivedFromDevice > LastKnownCodeEve + 1
            byte LastSnapshotStoredInDevice = (byte)(sr.InternalInfo.wSnapshot.Value - 1);
            byte LastKnownCounter = (byte)(LastKnownCodeEve - 1);
            const int MAX_NUMBER_OF_EOB_PER_REQUEST = 3;
            bool JobDone = false;
            byte FirstToRead;
            byte LastToRead;

            // Indici SAC
            // LastSnapshotReceivedFromDevice = 71 (in realtà l'ultimo è il 70)
            // LastKnownCodeEve = 71 -> non manca niente; 70 -> manca il 70; 69 -> mancano il 69 e il 70
            // LastKnownCodeEve = 67

            // Indici meter
            //LastKnownCounter = 66
            //LastSnapshotStoredInDevice = 70

            // Devo leggere 2 blocchi:  66-67-68  e 69-70

            // FirstToRead LastKnownCodeEve + 1 + (MAX_NUMBER_OF_EOB_PER_REQUEST * i) 66   69
            // LastToRead  LastKnownCodeEve + MAX_NUMBER_OF_EOB_PER_REQUEST * (i + 1) 68   70 

            int i = 0;
            while (!JobDone)
            {
                FirstToRead = (byte)(LastKnownCounter + 1 + MAX_NUMBER_OF_EOB_PER_REQUEST * i);  //Primo blocco: 66  Secondo: 69
                LastToRead = (byte)(LastKnownCounter + MAX_NUMBER_OF_EOB_PER_REQUEST * (i + 1)); //Primo blocco: 68  Secondo: 70 

                if (LastToRead >= LastSnapshotStoredInDevice)
                {
                    LastToRead = LastSnapshotStoredInDevice;
                    JobDone = true;
                }

                i++;
                //Nel log vengono mostrati gli indici con la convenzione SAC per maggior chiarezza
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - First EoB to read is #{FirstToRead + 1}, last EOB to read is #{LastToRead + 1}");

                //Non controllo l'esito di questa funzione ma vado avanti, è una scelta.
                ReadSnapshotPeriodDataBufferPartial(sr, logProfileId, CounterId, FirstToRead, LastToRead);
            }

            return true;
        }

        protected bool ReadSnapshotPeriodDataBufferPartial(IStrategyResult sr, DlmsObjectId logProfileId, DlmsObjectId CounterId, object FirstToRead, object LastToRead)
        {
            DlmsReceivedData DlmsData = AskValue(logProfileId, CounterId, FirstToRead, LastToRead);

            if (DlmsData == null)
            {
                //C'è stato un errore di livello rete, oppure non è riuscita la decodifica del pacchetto
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - No answer to event request");
                return false;
            }
            if (!DlmsData.Success)
            {
                EventFailReason = DlmsData.DlmsResult;
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Received data access error: {DlmsData.DlmsResult}");
                return false;
            }
            if (DlmsData.ArrayElements < 0)
            {
                //La struttura ricevuta non è un aggregato (array, compact array, structure) oppure non contiene dati
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Received answer for Event request is NOT an array!");
                return false;
            }
            if (DlmsData.ArrayElements == 0)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Zero events found", anagrafica.IDTLT);
                return true;
            }

            return SnapshotPeriodDataExtract(sr, logProfileId, DlmsData, anagrafica.IDTLT);

        }


        protected bool SnapshotPeriodDataExtract(IStrategyResult sr, DlmsObjectId logProfileId, DlmsReceivedData dlmsReceivedData, string idtlt)
        {
            bool Result = false;
            try
            {
                List<MeasureDescriptor> lMeasure = (BaseDataMan as DlmsUniTsPxxDataManagerTnv).EoBExtraction(idtlt, dlmsReceivedData);

                List<MeterReading> lResult = new List<MeterReading>();
                foreach (var dayReads in lMeasure.GroupBy(lettura => lettura.Timestamp_R.Date))
                {
                    DateTime SnapshotTimeStamp = dayReads.Where(q => q.Grandezza == OutType.PeriodoFatturaz).FirstOrDefault().Timestamp_R;
                    byte PfSnapshotCounter = (byte)dayReads.Where(q => q.Grandezza == OutType.PeriodoFatturaz).FirstOrDefault().Valore;
                    uint TotVbPF = (uint)dayReads.Where(q => q.Grandezza == OutType.Tot_Vb_pf).FirstOrDefault().Valore;
                    uint TotVmePF = (uint)dayReads.Where(q => q.Grandezza == OutType.Tot_Vme_pf).FirstOrDefault().Valore;
                    ushort PFDiagnostic = (ushort)dayReads.Where(q => q.Grandezza == OutType.Diagnostica).FirstOrDefault().Valore;
                    DateTime QbcMaxTimestamp = dayReads.Where(q => q.Grandezza == OutType.Qbc_max_pf).FirstOrDefault().Timestamp_R;
                    uint QbcMax = (uint)dayReads.Where(q => q.Grandezza == OutType.Qbc_max_pf).FirstOrDefault().Valore;

                    //Devo incrementare di 1 lo SnapshotCounter per mantenere la compatibilità con la vecchia gestione (lettura del solo
                    //ultimo EOB letto con la CF20 (vedi Nota 1) 
                    byte? SnapshotCounterForSAC = (byte?)(PfSnapshotCounter + 1);
                    Result = (BaseDataMan as DlmsUniTsPxxDataManagerTnv).StoreSnapshot(sr, SnapshotCounterForSAC, SnapshotTimeStamp, TotVbPF, TotVmePF, PFDiagnostic, QbcMaxTimestamp, QbcMax);

                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"{sr.Id} - {ex.Message}");
                return false;
            }
            return Result;

        }

        #endregion

        #region Eventi

        protected bool AskAllEventLogs(IStrategyResult sr)
        {
            UpdateEventMapperConditioned(sr);

            bool someDataCollected = true;

            // Non Metrologico (standard)

            UInt16? cnt = GetEventEnd(DlmsObjectId.EventCounter);                //Get end
            if (cnt.HasValue)
            {
                someDataCollected = CheckNonMetrologicalEvents(sr, (ushort)cnt);
            }

            //Metrologico

            cnt = GetEventEnd(DlmsObjectId.MetrologicalEventCounter);            //Get end

            if (cnt.HasValue)
            {
                someDataCollected |= CheckMetrologicalEvents(sr, (ushort)cnt);
            }

            return someDataCollected;
        }

        protected UInt16? GetEventEnd(DlmsObjectId Counter)
        {
            object tmp;
            if (AskValue(Counter, DlmsAttributeId.Attr2, out tmp))
                return (UInt16)tmp;
            return null;
        }

        protected virtual bool CheckMetrologicalEvents(IStrategyResult sr, ushort cnt)
        {
            sr.Bookmark = BookMarks.Events;
            ushort LastKnown = (ushort)codeves.GetLastKnown(LogSource.metrological);
            LoggerManager.Debug($"ID {sr.IDTLT} - Last metrological event ID known: {LastKnown}. Last event ID reported by device: {cnt}");
            if (LastKnown == cnt)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - No new metrological event to read");
                return false;
            }
            else if (cnt < LastKnown)
            {
                //Se il counter inviato dal meter è minore del Codeve, qualcosa non torna: Forse è stata resettata la coda degli eventi??
                LoggerManager.Warn($"ID {sr.IDTLT} - The LastKnown event ({LastKnown}) is bigger than last event on meter ({cnt}). Something is wrong !!");
                codeves.SetLastKnown(LogSource.metrological, cnt);
                LoggerManager.Info($"ID {sr.IDTLT} - Setting the codeve to {cnt}");
                return false;
            }
            LoggerManager.Debug($"ID {sr.IDTLT} - There are {cnt - LastKnown} metrological events to read");
            DlmsDataManagerTnv.DlmsLogSourceInfo source = dlmsBaseDataManagerTnv.ActualLogSources.GetInfoForLog(LogSource.metrological);
            List<MeterEvent> lme = ReadEvents(source.LogObjId, source.SelectorId, ref LastKnown, cnt); //In caso di errore ritorna cmq una lista vuota

            //Utile mantenere aggiornato per eventuali comandi espliciti di richiesta?
            codeves.SetLastKnown(LogSource.metrological, LastKnown);

            sr.Events.AddRange(lme);
            return lme.Any();
        }

        protected bool CheckNonMetrologicalEvents(IStrategyResult sr, ushort cnt)
        {
            ushort lastKnown = (ushort)codeves.GetLastKnown(LogSource.standard);
            LoggerManager.Debug($"ID {sr.IDTLT} - Ultimo EventID noto: non metrological {lastKnown}");
            if (lastKnown == cnt)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - No new non metrological event to read");
                return false;
            }
            LoggerManager.Debug($"ID {sr.IDTLT} - There are {cnt - lastKnown} non metrological events to read");
            List<MeterEvent> lme = ReadEvents(DlmsObjectId.Event_Log_Std, DlmsObjectId.EventCounter, ref lastKnown, cnt);
            codeves.SetLastKnown(LogSource.standard, lastKnown);            //Utile mantenere aggiornato per comandi espliciti di richiesta?
            sr.Events.AddRange(lme);
            return lme.Any();
        }

        protected virtual List<MeterEvent> ReadEvents(DlmsObjectId logProfileId, DlmsObjectId counterId, ref ushort lastKnownCodeEve, ushort currentCodEve)
        {
            //UNI/TS non prevede la lettura a blocchi: occorre fare richieste mirate in modo da non 'sforare' le dimensioni del singolo blocco
            //ATTENZIONE: si può perdere tempo a cercare di leggere eventi non più disponibili ma è meglio non fermarsi: in caso di buffer
            //pieno, la normativa prevede che venga sovrascritto l'ultimo evento del buffer, per cui si può formare un 'buco'. Se ci si ferma, si richia 
            //di perdere l'ultimo evento memorizzato.
            List<MeterEvent> ListMeterEvents = new List<MeterEvent>();
            List<MeterEvent> Tmp;

            ushort PerformedRequest = 0;

            //Ciclo di richiesta degli eventi a blocchi di numero limitato
            while (lastKnownCodeEve < currentCodEve)
            {
                ushort n = (ushort)Math.Min(MAX_NUMBER_OF_EVENTS_PER_REQUEST, currentCodEve - lastKnownCodeEve);
                ushort FirstToRead = (ushort)(lastKnownCodeEve + 1);
                ushort LastToRead = (ushort)(lastKnownCodeEve + n);

                LoggerManager.Debug($"ID {anagrafica.IDTLT} - First event to read is #{FirstToRead}, last event to read is #{LastToRead}");
                Tmp = ReadEventsBlock(logProfileId, counterId, FirstToRead, LastToRead);
                if (Tmp == null) //c'è stato un errore nel processo di lettura, il CurrentCodEve potrebbe non essere stato raggiunto
                    return ListMeterEvents;
                if (!Tmp.Any())
                {
                    Tmp.AddRange(FillWithDummy(FirstToRead, LastToRead, logProfileId));
                }
                ListMeterEvents.AddRange(Tmp);
                lastKnownCodeEve = (ushort)ListMeterEvents.Max(t => t.ProgressivoEvento);

                //Eventuale uscita anticipata nel caso abbia eseguito il numero massimo di richieste di eventi per la sessione in corso.
                if (++PerformedRequest >= MAX_NUMBER_OF_EVENTS_REQ_PER_SESSION)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Event request process terminated early due to maximum limit of event requests per session (PerformedRequest = {PerformedRequest}). Last event recorded is #{lastKnownCodeEve}");
                    break;
                }
            }
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - {ListMeterEvents.Count} event(s) retrieved from {counterId}");
            return ListMeterEvents;
        }

        protected List<MeterEvent> FillWithDummy(uint FirstToRead, uint LastToRead, DlmsObjectId logProfileId)
        {
            //Il device segnala che non ci sono più eventi disponibili quando invece mi sarei aspettato il Codeve segnalato come presente dalla CF
            //È una anomalia che cmq non si dovrebbe mai presentare a meno che non sia stato effettuato un reset della coda degli eventi
            LoggerManager.Warn($"ID {anagrafica.IDTLT} - Events from #{FirstToRead} to #{LastToRead} are not available in the device!");
            int SourceQueue;
            try
            {
                SourceQueue = (int)dlmsBaseDataManagerTnv.ActualLogSources.GetSourceForLog(logProfileId);
            }
            catch
            {
                //Non è garantito che esista in ActualLogSources quel logProfileId perchè i parametri
                //d'ingresso a ReadEvents non è un LogSources ma direttamente un OBIS quindi non è garantito che
                //sia presente anche in ActualLogSources
                SourceQueue = 1;  //Decido di mettere come default la coda eventi metrologici perchè è più probabile che sia quella letta
            }

            return (dlmsBaseDataManagerTnv.CreateDummyEvents(FirstToRead, LastToRead, SourceQueue, dlmsBaseDataManagerTnv.BaseTime.ConvertLocalToRemoteTime(DateTime.Now)));

        }

        protected DlmsResult EventFailReason;

        /// <summary>
        /// Legge un blocco di eventi
        /// </summary>
        /// <param name="logProfileId">Obis event logbook</param>
        /// <param name="CounterId">Obis su cui fare accesso selettivo con range</param>
        /// <param name="fromEventCode">Id primo evento</param>
        /// <param name="toEventCode">Id ultimo evento</param>
        /// <returns>Una lista con di eventi. Null se c'è un errore</returns>
        protected virtual List<MeterEvent> ReadEventsBlock(DlmsObjectId logProfileId, DlmsObjectId CounterId, object fromEventCode, object toEventCode)
        {
            DlmsReceivedData DlmsData = AskValue(logProfileId, CounterId, fromEventCode, toEventCode);
            if (DlmsData == null)
            {
                //C'è stato un errore di livello rete, oppure non è riuscita la decodifica del pacchetto
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - No answer to event request");
                return null;
            }
            if (!DlmsData.Success)
            {
                EventFailReason = DlmsData.DlmsResult;
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Received data access error: {DlmsData.DlmsResult}");
                return null;
            }
            if (DlmsData.ArrayElements < 0)
            {
                //La struttura ricevuta non è un aggregato (array, compact array, structure) oppure non contiene dati
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Received answer for Event request is NOT an array!");
                return null;
            }
            if (DlmsData.ArrayElements == 0)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Zero events found", anagrafica.IDTLT);
                return new List<MeterEvent>();
            }
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Received {DlmsData.ArrayElements} event(s)");
            List<MeterEvent> lme = dlmsBaseDataManagerTnv.EventLogsImmediateExtract(logProfileId, DlmsData, anagrafica.IDTLT);

            return lme;
        }

        /// <summary>
        /// Richiesta con accesso selettivo con RANGE
        /// </summary>
        /// <param name="logProfileId">Profile generic obis</param>
        /// <param name="counter">Obis selettore</param>
        /// <param name="start">Valore di inizio intervallo</param>
        /// <param name="end">Valore di fine intervallo</param>
        /// <returns>Il DlmsReceivedData decodificato</returns>
        protected virtual DlmsReceivedData AskValue(DlmsObjectId logProfileId, DlmsObjectId counter, object start, object end)
        {
            return AskRangedSelectiveAccess(logProfileId, counter, DlmsAttributeId.Attr2, start, end);
        }

        #endregion

        #region Periodiche

        //++++++++++++++++++++++++++++++++ I N F O R M A Z I O N I ++++++++++++++++++++++++++++++++

        /// <summary>
        /// Richiesta di informazioni sui principali parametri del dispositivo
        /// </summary>
        /// <param name="sr">Struttura dove inserire i riultati</param>
        /// <param name="bResultFilled">Flag indicante il recupero di nuove informazioni</param>
        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {

            if (executeResult == MeterCommunicationResult.OK_OK || executeResult == MeterCommunicationResult.OK_WarningUserCode)
            {
                try
                {
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - Start collecting meter information");
                    List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead = new List<(DlmsObjectId, DlmsAttributeId)>();
                    SetCustomEntitiesForPeriodicInformationRead(EntitiesToRead);
                    if (EntitiesToRead.Any())
                    {
                        int Stored = MultipleRequestLoad(EntitiesToRead.Distinct(), sr);
                        bResultFilled |= (Stored > 0);
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} - Collecting meter information: end");
                    }
                    else
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} - No meter information to collect for this");
                }
                finally
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - End collecting meter informations with result {executeResult}");
                }
            }
            else
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Meter information not collected for previous result: {executeResult}");
            }
        }

        /// <summary>
        /// Metodo per la selezione degli OBIS da leggere con la periodica.
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected virtual void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.AddRange(BatteriesResidualInfoGroup);
        }

        //In attesa di capire quali meter UNITS-12 la implementano
        //protected void ReadECL()
        //{
        //    MultipleRequestAdd(DlmsObjectId.LTE_MONITORING, DlmsAttributeId.AttrMinus3);
        //}

        protected readonly static (DlmsObjectId, DlmsAttributeId)[] BatteriesResidualInfoGroup = new (DlmsObjectId, DlmsAttributeId)[]
        {
            (DlmsObjectId.BatteryResidual, DlmsAttributeId.Attr2),
            (DlmsObjectId.CCbatteryremain, DlmsAttributeId.Attr2)
        };

        protected readonly static (DlmsObjectId, DlmsAttributeId)[] PgvInfoGroup = new (DlmsObjectId, DlmsAttributeId)[]
        {
            (DlmsObjectId.ValveConfigurationPGV, DlmsAttributeId.Attr2),
            (DlmsObjectId.DaysWithoutCommsThreshold, DlmsAttributeId.Attr2),
            (DlmsObjectId.TamperingAttemptsThreshold, DlmsAttributeId.Attr2)
        };

        protected readonly static (DlmsObjectId, DlmsAttributeId)[] ValveInfoGroup = new (DlmsObjectId, DlmsAttributeId)[]
        {
            (DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr2),
            (DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr3)
        };


        //++++++++++++++++++++++++++++++++    P A R A M E T R I    ++++++++++++++++++++++++++++++++

        protected override void AskForMeterConfigurationParameters(IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK || executeResult == MeterCommunicationResult.OK_WarningUserCode)
            {
                try
                {
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - Start collecting meter parameters");

                    List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead = new List<(DlmsObjectId, DlmsAttributeId)>();
                    SetCustomEntitiesForPeriodicConfigurationRead(EntitiesToRead);
                    if (EntitiesToRead.Any())
                    {
                        int Stored = MultipleRequestLoad(EntitiesToRead.Distinct(), sr);
                        bResultFilled |= (Stored > 0);
                    }
                    else
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} - No meter parameters to collect for this");

                    if (DeviceFirmwareVersion != null && !string.IsNullOrEmpty(sr.MeterInfo.VF) && DeviceFirmwareVersion.Renew(sr.MeterInfo.VF))
                        UpdateStrategyOptionsWithVersion();
                }
                finally
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - End collecting meter parameters with result {executeResult}");
                }
            }
            else
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Meter parameters not collected for previous result: {executeResult}");
            }
        }

        protected virtual void UpdateStrategyOptionsWithVersion() { }  //No action by default

        /// <summary>
        /// Selezione degli OBIS da leggere con la periodica lenta (ogni PUPP giorni)
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected virtual void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Add((DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.FirmwareVersionNonMetrological, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.Pdr, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.IM_Setup, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.ConventionalGasDayStart, DlmsAttributeId.Attr2));
        }

        #endregion Periodiche

        public virtual DeviceConfiguration.tExtension DeviceTypeForCost => PersistentStoreGlobals.DetDeviceTypeForCostruttore(anagrafica.COST);  //Anzichè un gasmeter potrebbe essere altro in base a campi dell'anagrafica

        protected virtual DlmsObjectId[] VfObjects => null;    //Provocherà una eccezione se la strategia che la richiede non la implementa

        #region Aggiornamento Firmware

        protected override List<DlmsDataParameter> BuildInitiateParameter(string firmwareSignature, uint firmwareFileLength, DateTime ActivationDate)
        {
            /*
             * data ::= structure
             * {
             *     image_identifier: octet-string,
             *     image_size: double-long-unsigned
             * }
             * Dove :
             * - image_identifier identifica l’immagine da trasferire
             * - contiene il KDL il relativo hash tag dell’ immagine firmware e la data di attivazione
             * - è la concatenazione secondo una codifica BER dei seguenti parametri:
             * - KDL: octet-string di 16 bytes
             * - Hash-tag: octet-string di 8 bytes
             * - Data di attivazione
             * - image_size contiene la dimensione dell’immagine, espressa in byte.
             */
            string KDL;
            string HASH;
            //La firmwareSignature è la concatenazione dii:
            //32 caratteri (Octetstring) che rappresentano i 16 byte del KDL
            //16 caratteri (Octetstring) che rappresentano gli 8 byte dell'Hash: questo prerò potrebbe essere il valore di default "00000000"
            if (firmwareSignature.Length == 48)
            {
                KDL = firmwareSignature.Substring(0, 32);
                HASH = firmwareSignature.Substring(32, 16);
            }
            else if (firmwareSignature.Length == 32)
            {
                KDL = firmwareSignature;
                HASH = StringByteHelper.EncodeAsciiStringAsOctetString("00000000");
            }
            else
                return null;
            if (!StringByteHelper.IsHex(firmwareSignature))
                return null;
            string sActivationDate = FirmwareActivationDate(ActivationDate);
            byte[] parameter = BuildImageIdentifier(KDL, HASH, sActivationDate);

            DataParametersBuilder parameterBuilder = new DataParametersBuilder();
            parameterBuilder.OpenStructure();
            parameterBuilder.AddOctetString(parameter);
            parameterBuilder.AddDoubleLongUnsigned(firmwareFileLength);
            parameterBuilder.CloseStructure();
            return parameterBuilder.Lista;
        }

        protected virtual string FirmwareActivationDate(DateTime ActivationDate)
        {
            return DlmsDataManagerTnv.DateToCosemString(ActivationDate);
        }

        protected virtual byte[] BuildImageIdentifier(string KDL, string Hash, string ActivationDate)
        {
            return BuildImageIdentifierStd1(KDL, Hash, ActivationDate);
        }

        /// <summary>
        /// Codifica BER della concatenzione dei parametri
        /// </summary>
        /// <param name="KDL"></param>
        /// <param name="Hash"></param>
        /// <param name="ActivationDate"></param>
        /// <returns></returns>
        protected static byte[] BuildImageIdentifierStd1(string KDL, string Hash, string ActivationDate)
        {
            //string ber = BER_Code(KDL + Hash + Dlms_DataManager.DateToCosemString(ActivationDate.Year, ActivationDate.Month, ActivationDate.Day));
            string ber = BER_Code(KDL + Hash + ActivationDate);
            return StringByteHelper.StringToByteArray(ber);
        }
        /// <summary>
        /// Concatenzaione della codifica BER dei singoli parametri
        /// </summary>
        /// <param name="KDL"></param>
        /// <param name="Hash"></param>
        /// <param name="ActivationDate"></param>
        /// <returns></returns>
        protected static byte[] BuildImageIdentifierStd2(string KDL, string Hash, string ActivationDate)
        {
            string berKDL = BER_Code(KDL);
            string berHASH = BER_Code(Hash);
            string berDATE = BER_Code(ActivationDate);
            return StringByteHelper.StringToByteArray(berKDL + berHASH + berDATE);
        }
        /// <summary>
        /// Concatenazione dei parametri
        /// </summary>
        /// <param name="KDL"></param>
        /// <param name="Hash"></param>
        /// <param name="ActivationDate"></param>
        /// <returns></returns>
        protected static byte[] BuildImageIdentifierStd3(string KDL, string Hash, string ActivationDate)
        {
            return StringByteHelper.StringToByteArray(KDL + Hash + ActivationDate);
        }

        protected static byte[] BuildImageIdentifierStd4(string KDL, string Hash, string ActivationDate)
        {
            return StringByteHelper.StringToByteArray("0910" + KDL + "0908" + Hash + "0905" + ActivationDate);
        }

        protected static byte[] BuildImageIdentifierStd5(string KDL, string Hash, string ActivationDate)
        {
            return StringByteHelper.StringToByteArray("3084000000230410" + KDL + "0408" + Hash + "0405" + ActivationDate);
        }

        static string BER_Code(string txt)
        {
            return "04" + (txt.Length / 2).ToString("X2") + txt;
        }
        #endregion

        #region Supporto ai comandi

        public override DlmsResult SendEventsGetRequest(IStrategyResult sr, DlmsObjectId objectId, DlmsAttributeId attributeId, DlmsObjectId ObjectSelectorId, UInt16 BeginFrom, UInt16 EndTo)
        {
            LoggerManager.Info($"ID {anagrafica.IDTLT} - Event request done for {objectId}/{attributeId} from event #{BeginFrom} to #{EndTo}");
            List<MeterEvent> result = ReadEventsBlock(objectId, ObjectSelectorId, BeginFrom, EndTo);
            if (result == null)
                return EventFailReason;     //Esito corretto? Meglio altro?
            sr?.Events.AddRange(result);
            return DlmsResult.Success;
        }

        public virtual List<DlmsDataParameter> SetDisconnectControl(string Operation, bool ClosingWithSnapshot, DateTime ActivationDate, string Password, UInt16 OpenValidityTime)
        {
            return SetDisconnectControlStandard(Operation, ClosingWithSnapshot, ActivationDate, Password, OpenValidityTime);
        }

        //Realizzata per consentirne l'invocazione da classi 'nipoti'
        protected List<DlmsDataParameter> SetDisconnectControlStandard(string Operation, bool ClosingWithSnapshot, DateTime ActivationDate, string Password, UInt16 OpenValidityTime)
        {
            DlmsUniTsPxxDataManagerTnv.CompactFrames.ValveManagementCF09 cf09 = new DlmsUniTsPxxDataManagerTnv.CompactFrames.ValveManagementCF09(new TimeZoneHelper());
            UInt16 Selector;
            if (Operation == "CC" || Operation == "CAP")
            {
                Selector = ClosingWithSnapshot ? (ushort)3 : (ushort)1;
            }
            else if (Operation == "AR")
            {
                Selector = 2;
            }
            else
                //return null;   //Simone//O lanciare eccezione?
                throw new CommandRequestException(RequestFailReason.UnavailableForRecipient, "Not available for UNITS devices, use PGV instead");
            //cf09.SingleActionSchedule = new Dlms_UNITSpp4_DataManager.CompactFrames.ValveManagement_CF09.DLMS_script("0, 0, 10, 0, 106, 255", Selector);
            cf09.SingleActionSchedule = SetupDlmsScript("0.0.10.0.106.255", Selector);
            cf09.ExecutionTime = CustomizedActivationDate(ActivationDate);
            string password = string.IsNullOrEmpty(Password) ? "000000" : Password;
            cf09.ValveEnablePassword = SetPassword(password);
            cf09.OpeningCommandDurationValidityInHours = OpenValidityTime;

            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddOctetString(cf09.Create());

            return dpb.Lista;
        }

        protected virtual ushort SetPassword(string password)
        {
            return ushort.Parse(password);
        }

        protected virtual DlmsScript SetupDlmsScript(string obisCode, UInt16 Selector)
        {
            return new DlmsScript(obisCode, Selector);
        }

        protected virtual DateTime CustomizedActivationDate(DateTime activation_date)
        {
            return activation_date;
        }

        protected virtual DataParametersBuilder BuildParametersForMaintenanceWindows(PreProtected_MaintenanceWindow mcr)
        {
            int number_of_transmission_window = mcr.WindowStartTimes.Length;
            if (number_of_transmission_window > 4)
                throw new TimeoutException($"Superato il massimo numero di finestre di trasmissione in una finestra di manutenzione {number_of_transmission_window} invece di 4");

            DataParametersBuilder MaintenanceWindowsParameters = new DataParametersBuilder();
            //Se ci fosse bisogno di un Array per i GW occorre virtualizzare
            //per quei tonti che vogliono in ogni caso 4 elementi provvedo ad inserire degli elementi a 0
            if (number_of_transmission_window < 4)
            {
                List<ushort> temp = new List<ushort>(4);
                temp.AddRange(mcr.WindowStartTimes);
                while (temp.Count < 4)
                    temp.Add(0);            //TODO §§§§ non aggiungere 0 ma l'ultimo valore utile
                mcr.WindowStartTimes = temp.ToArray();
            }
            PrepareParametersForMaintenanceWindow(MaintenanceWindowsParameters, mcr, Option_MaintenanceWindow);
            return MaintenanceWindowsParameters;
        }

        public static void PrepareParametersForMaintenanceWindow(DataParametersBuilder parameterBuilder, PreProtected_MaintenanceWindow mcr, MaintenanceWindowOptions option)
        {
            parameterBuilder.OpenStructure();
            parameterBuilder.AddLongUnsigned(mcr.ChannelAccessInfo);
            parameterBuilder.AddDoubleLongUnsigned(mcr.StartTimeUnix);
            parameterBuilder.AddLongUnsigned(mcr.Resolution);
            parameterBuilder.AddLongUnsigned(mcr.NumberOfFramesInWindow);
            parameterBuilder.AddLongUnsigned(mcr.NumberOfFramesInDrift);
            parameterBuilder.AddDoubleLongUnsigned(mcr.NumberOfRepeat);
            parameterBuilder.AddLongUnsigned(mcr.TimeBetweenRepeat);
            if (mcr.WindowStartTimes != null)
            {
                parameterBuilder.OpenArray();
                foreach (UInt16 wst in mcr.WindowStartTimes)
                {
                    parameterBuilder.AddLongUnsigned((UInt16)((option.OffsetInSeconds) ? wst : wst / 60));
                }
                parameterBuilder.CloseArray();
            }
            parameterBuilder.AddDoubleLongUnsigned(mcr.RepeaterOffsetTime);
            if (mcr.SoftAddress != null)
            {
                parameterBuilder.AddOctetString(mcr.SoftAddress);
            }
            parameterBuilder.CloseStructure();
        }

        #endregion

        #region Preprotetti

        //Simone//Sarebbero da MP1 ma forse possono essere usati per implementare i comandi del PP4 ... da verificare
        //Metodo richiesto da interfaccia IPacketEncode
        public int BuildPreProtectedManagementCommand(PreProtected_BaseRequest mcr) //IPacketEncode
        {
            int FrameCounterStart;
            try
            {
                FrameCounterStart = SetupSecurity(mcr);

                if (!dlmsProtocolTnv.DecoderIsSet)
                {
                    dlmsProtocolTnv.CreatePreEstablishedDlmsDecoder(anagrafica);
                }

                if (!BuildPacketsFor(mcr))
                {
                    LoggerManager.Error($"ID {anagrafica.IDTLT} - Unable to build the preprotected packet");
                    return -2;
                }
                //TODO Potrebbe valere la pena di incrementare qui i contatori? Andrebbe modificato il metodo BuildPacketsFor così che ritornasse il numero di pacchetti usati
            }
            catch (CommandRequestException)
            {
                throw;  //Lo faccio gestire a monte
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Exception building pre-protected message: {ex.Message}", ex);
                return -3;
            }
            return FrameCounterStart & 0x7FFFFFFF;      //Questo valore è tipico del DLMS ma è abbastanza generico, in caso virtualizzare
        }

        protected virtual int SetupSecurity(PreProtected_BaseRequest mcr)
        {
            uint FrameCounter = (mcr.TipoComando == TipoComando.Local) ?
                (uint)((anagrafica.Parameters.parameters.FCOFF ?? 1) | 0x80000000) :
                (uint)(anagrafica.Parameters.parameters.FCON ?? 1);

            uint? FrameCounterStart = dlmsProtocolTnv.SetupSecurityMaterial(anagrafica.Profile, FrameCounter, DlmsBaseProtocolTnv.UNITS_MANAGEMENT_SYSTEM_TITLE, DlmsBaseProtocolTnv.GetSysT(anagrafica.IDTLT));
            if (FrameCounterStart == null)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Security material not available");
                return -1;
            }
            return (int?)FrameCounterStart ?? 0;
        }

        protected virtual bool BuildPacketsFor(PreProtected_BaseRequest mcr)
        {
            if (mcr is PreProtected_DataRequest)
            {
                switch ((mcr as PreProtected_DataRequest).request)
                {
                    case "BatteryResidual":
                        return BuildPacketsFor_DataRequest_BatteryResidual();
                    case "GsmDiagnostic":
                        return BuildPacketsFor_DataRequest_GsmDiagnostic();
                    case "PGV":
                        return BuildPacketsForDataRequestPGV();
                    case "VF":
                        return BuildPacketsFor_DataRequest_VF();
                    case "IMSETUP":
                        return BuildPacketsFor_DataRequest_IM_SETUP();
                    case "SnapshotPeriod":
                        return BuildPacketsFor_Get_Set_SnapshotPeriod(mcr);
                    default:
                        return false;
                }
            }
            if (mcr is PreProtected_GlobalScript)
            {
                return BuildPacketsFor_GlobalScript(mcr as PreProtected_GlobalScript);
            }
            if (mcr is PreProtected_DisconnectControl)
            {
                return BuildPacketsFor_DisconnectControl(mcr as PreProtected_DisconnectControl);
            }

            //Vecchio meccanismo specifico per PM
            if (mcr is PreProtected_Get_CF X)
            {
                return BuildPacketsFor_GetCF(X);
            }
            if (mcr is PreProtected_EnableFWImageTransfer Transfer)
            {
                return BuildPacketsFor_EnableFirmwareImageTransfer(Transfer);
            }
            if (mcr is PreProtected_FWImageBlock Block)
            {
                return BuildPacketsFor_FWImageBlock(Block);
            }
            if (mcr is PreProtected_ChangePdr Pdr)
            {
                return BuildPacketsFor_ChangePdr(Pdr);
            }
            if (mcr is PreProtected_DownloadFirmware Firmware)
            {
                return BuildPacketsFor_DownloadFirmware(Firmware);
            }
            if (mcr is PreProtected_PeriodicData Data)
            {
                return BuildPacketsFor_PeriodicData(Data);
            }
            if (mcr is PreProtected_AskDbases Dbases)
            {
                return BuildPacketsFor_AskDbases(Dbases);
            }
            if (mcr is PreProtected_ShiftTime Time)
            {
                return BuildPacketsFor_ShiftTime(Time);
            }
            if (mcr is PreProtected_MaintenanceWindow Window)
            {
                return BuildPacketsFor_MaintenanceWindow(Window);
            }
            if (mcr is PreProtected_RadioChannel Channel)
            {
                return BuildPacketsFor_RadioChannel(Channel);
            }
            if (mcr is PreProtected_GatewayAssociation Association)
            {
                return BuildPacketsFor_GatewayAssociation(Association);
            }
            if (mcr is PreProtected_BroadcastingAssociation Bassociation)
            {
                return BuildPacketsFor_BroadcastingAssociation(Bassociation);
            }
            if (mcr is PreProtected_PowerLevelSelection Selection)
            {
                return BuildPacketsFor_PowerLevelSelection(Selection);
            }
            if (mcr is PreProtected_OrphanedThreshold Threshold)
            {
                return BuildPacketsFor_OrphanedThreshold(Threshold);
            }
            if (mcr is PreProtected_CF10 CF10)
            {
                return BuildPacketsFor_CF10(CF10);
            }
            if (mcr is PreProtected_Get_CF15 CF15)
            {
                return BuildPacketsFor_CF15(CF15);
            }
            if (mcr is PreProtected_ManagementSecuritySetup Setup)
            {
                return BuildPacketsFor_ManagementSecuritySetup(Setup);
            }
            if (mcr is PreProtected_SetOFG OFG)
            {
                return BuildPacketsFor_SetOFG(OFG);
            }
            //if (mcr is PreProtected_SetRIFTEL10 RifTel)    //NB-IoT
            //{
            //    return BuildPacketsFor_SetRIFTEL10(RifTel);
            //}
            //if (mcr is PreProtected_SetPushDestination) //TEST NB-IoT /* DA RIVEDERE */
            //{
            //    return BuildPacketsFor_SetRIFTEL10((PreProtected_SetRIFTEL10)mcr);
            //}
            if (mcr is PreProtected_CMDResetEventi Eventi)
            {
                return BuildPacketsFor_CMDResetEventi(Eventi);
            }
            if (mcr is PreProtected_ResetDiagnostic)
            {
                return BuildPacketsForResetDiagnostic();
            }
            if (mcr is PreProtected_SetPGV PGV)
            {
                return BuildPacketsForSetPGV(PGV);
            }
            //if (mcr is PreProtected_NBIoTTimeouts Timeouts)
            //{
            //    return BuildPacketsForNbIoTTimeouts(Timeouts);
            //}
            //if (mcr is PreProtected_APN APN)
            //{
            //    return BuildPacketsForApn(APN);
            //}
            //if (mcr is PreProtected_AutoConnect)    //Solo NB-IoT
            //{
            //    return BuildPacketsForAutoConnect(mcr as PreProtected_AutoConnect);
            //}
            //if (mcr is PreProtected_PUSH_UNITS12)    //Solo NB-IoT
            //{
            //    return BuildPacketsFor_PUSH_UNITS12(mcr as PreProtected_PUSH_UNITS12);
            //}
            if (mcr is PreProtected_AskEvents)
            {
                return BuildPacketsForAskEvents(mcr as PreProtected_AskEvents);
            }
            if (mcr is Preprotected_IMSetup IMsetup)
            {
                return BuildPacketsFor_ImSetup(IMsetup);
            }
            if (mcr is Preprotected_SetPin SetPin)
            {
                return BuildPacketsFor_SetPin(SetPin);
            }
            if (mcr is Preprotected_SnapshotPeriod)
            {
                return BuildPacketsFor_Get_Set_SnapshotPeriod(mcr);
            }
            return false;
        }

        protected DlmsObjectId GetCompats(int cf)
        {
            switch (cf)
            {
                case 1:
                    return DlmsObjectId.CompactFrame01;
                case 2:
                    return DlmsObjectId.CompactFrame02;
                case 3:
                    return DlmsObjectId.CompactFrame03;
                case 4:
                    return DlmsObjectId.CompactFrame04;
                case 5:
                    return DlmsObjectId.CompactFrame05;
                case 6:
                    return DlmsObjectId.CompactFrame06;
                case 7:
                    return DlmsObjectId.CompactFrame07;
                case 8:
                    return DlmsObjectId.CompactFrame08;
                case 9:
                    return DlmsObjectId.CompactFrame09;
                case 10:
                    return DlmsObjectId.CompactFrame10;
                case 11:
                    return DlmsObjectId.CompactFrame11;
                case 12:
                    return DlmsObjectId.CompactFrame12;
                case 13:
                    return DlmsObjectId.CompactFrame13;
                case 14:
                    return DlmsObjectId.CompactFrame14;
                case 15:
                    return DlmsObjectId.CompactFrame15;
                case 16:
                    return DlmsObjectId.CompactFrame16;
                case 17:
                    return DlmsObjectId.CompactFrame17;
                case 18:
                    return DlmsObjectId.CompactFrame18;
                case 19:
                    return DlmsObjectId.CompactFrame19;
                case 20:
                    return DlmsObjectId.CompactFrame20;
                case 21:
                    return DlmsObjectId.CompactFrame21;
                case 22:
                    return DlmsObjectId.CompactFrame22;
                case 41:
                    return DlmsObjectId.CompactFrame41;
                case 47:
                    return DlmsObjectId.CompactFrame47;
                case 48:
                    return DlmsObjectId.CompactFrame48;
                case 49:
                    return DlmsObjectId.CompactFrame49;
                default:
                    LoggerManager.Debug($"Error: Request of CF{cf} not implemented yet");
                    throw new ArgumentException($"Error: Request of CF{cf} not implemented yet");
            }
        }

        protected bool BuildPacketsFor_GlobalScript(PreProtected_GlobalScript mcr)
        {
            DataParametersBuilder paramBuilder = new DataParametersBuilder();
            paramBuilder.AddLongUnsigned(mcr.Script);
            PreprotectedForMethodInvoke(DlmsObjectId.GlobalScript, DlmsMethodId.Method1, paramBuilder.Lista);

            return true;
        }

        protected bool BuildPacketsFor_GetCF(PreProtected_Get_CF mcr)
        {
            if (mcr.CfId <= 0 || mcr.CfId > 49)
                return false;

            PreprotectedForAskValue(GetCompats(mcr.CfId), DlmsAttributeId.Attr2);
            return true;
        }

        protected virtual bool BuildPacketsFor_EnableFirmwareImageTransfer(PreProtected_EnableFWImageTransfer mcr)
        {
            //EnableImageTransferProcedure(); //§§§ Commentato per richiesta TELECOM
            PreprotectedForImageTransferInitiate(mcr.Signature, mcr.FileSize, mcr.ActivationDate);
            return true;
        }

        protected bool BuildPacketsFor_FWImageBlock(PreProtected_FWImageBlock mcr)
        {
            int ImageBlockSize = (int)GetImageBlockSize();
            foreach (int item in mcr.MissingBlocks)
            {
                SendFwBlock(mcr.IDTLT, mcr.Firmware, item, ImageBlockSize);
            }
            return true;
        }

        protected override uint GetImageBlockSize()
        {
            LoggerManager.Warn($"ID {anagrafica.IDTLT} - Used default image block size of {FIRMWARE_BLOCK_SIZE} bytes");
            return FIRMWARE_BLOCK_SIZE;
        }

        protected virtual void SendFwBlock(string idtlt, byte[] firmware, int n, int size)
        {
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.OpenStructure();
            dpb.AddDoubleLongUnsigned((uint)n);
            dpb.AddOctetString(firmware.Skip(n * size).Take(size).ToArray());
            dpb.CloseStructure();
            PreprotectedForMethodInvoke(ImageTransferID, DlmsMethodId.Method2, dpb.Lista);
        }

        private bool BuildPacketsFor_ChangePdr(PreProtected_ChangePdr mcr)
        {
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddVisibleString(mcr.PDR);
            PreprotectedForSendSetRequest(DlmsObjectId.Pdr, DlmsAttributeId.Attr2, dpb.Lista);
            return true;
        }

        protected bool BuildPacketsFor_DataRequest_BatteryResidual()
        {
            List<(DlmsObjectId id, DlmsAttributeId attr)> Requests = new List<(DlmsObjectId id, DlmsAttributeId attr)>
            {
                (DlmsObjectId.BatteryResidual, DlmsAttributeId.Attr2),
                (DlmsObjectId.CCbatteryremain, DlmsAttributeId.Attr2)
            };
            PreprotectedForMultipleRequest(Requests);
            return true;
        }

        protected bool BuildPacketsFor_DataRequest_VF()
        {
            PreprotectedForAskValue(DlmsObjectId.FirmwareVersionNonMetrological, DlmsAttributeId.Attr2);
            return true;
        }

        protected bool BuildPacketsFor_DataRequest_IM_SETUP()
        {
            PreprotectedForAskValue(DlmsObjectId.IM_Setup, DlmsAttributeId.Attr2);
            return true;
        }

        protected virtual bool BuildPacketsFor_DataRequest_GsmDiagnostic()
        {   //Invocata da dispositivi UNITS che usano i preprotetti ma non sono PM1 o NB-IoT, secondo me nessuno
            PreprotectedForAskValue(DlmsObjectId.GSM_Diagnostic, DlmsAttributeId.Attr6);
            return true;
        }

        protected bool BuildPacketsFor_Get_Set_SnapshotPeriod(PreProtected_BaseRequest mcr)
        {
            if (mcr is PreProtected_DataRequest)
                PreprotectedForAskValue(DlmsObjectId.Snapshot_Period, DlmsAttributeId.Attr2);
            else
            {
                DataParametersBuilder dpb = new DataParametersBuilder();
                dpb.AddUnsigned((mcr as Preprotected_SnapshotPeriod).Period);
                PreprotectedForSendSetRequest(DlmsObjectId.Snapshot_Period, DlmsAttributeId.Attr2, dpb.Lista);
            }
            return true;
        }

        protected virtual bool BuildPacketsFor_DisconnectControl(PreProtected_DisconnectControl mcr)
        {
            List<DlmsDataParameter> tmp = SetDisconnectControl(mcr.Operation, mcr.ClosingWithSnapshot, mcr.ActivationDate, mcr.Password, mcr.OpenValidityTime);
            if (tmp == null)
                return false;

            PreprotectedForSendSetRequest(DlmsObjectId.CompactFrame09, DlmsAttributeId.Attr2, tmp);
            //La richiesta della CF20 a seguito della chiusura valvola con contestuale periodo di fatturazione è
            //stata tolta in seguito al Task #60698
            return true;
        }

        protected virtual bool BuildPacketsFor_DownloadFirmware(PreProtected_DownloadFirmware mcr)
        {
            //Commentato perché non credo sia usato, è comunque 'fastidioso' per il Broascast. In caso da rivedere (18/01/2016)
            //string firmwareSignature = mcr.IDTLT;
            //cmdQueue = new CommandQueue();
            //DownloadFirmware(anagrafica.IDTLT, mcr.FileName, firmwareSignature, mcr.ActivationDate, DlmsDownloadMode.WithBlockStatusCheck);
            return true;
        }

        private bool BuildPacketsFor_PeriodicData(PreProtected_PeriodicData mcr)
        {
            if (mcr.PeriodicUpdate == (int)PeriodicUpdate.None)
                return true;
            bool bResultFilled = false;
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult();
            if (mcr.PeriodicUpdate == (int)PeriodicUpdate.Informations)
                PreprotectedForAskForMeterInformation();
            if (mcr.PeriodicUpdate == (int)PeriodicUpdate.Parameters)
                PreprotectedForAskForMeterConfigurationParameters(sr, ref bResultFilled);
            return true;
        }

        //Da completare //Simone//
        protected bool BuildPacketsFor_AskDbases(PreProtected_AskDbases mcr)
        {
            PreprotectedAskTimedSelectiveAccess(DlmsObjectId.CompactFrame14, mcr.StartDate, mcr.EndDate);
            return true;
        }

        private bool BuildPacketsFor_ShiftTime(PreProtected_ShiftTime mcr)
        {
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddLong(mcr.ShiftDateTime);
            PreprotectedForMethodInvoke(DlmsObjectId.Date_Time, DlmsMethodId.Method6, dpb.Lista);
            return true;
        }

        protected bool BuildPacketsFor_MaintenanceWindow(PreProtected_MaintenanceWindow mcr)
        {
            PreprotectedForSetMaintenanceWindows(mcr);
            return true;
        }

        private bool BuildPacketsFor_RadioChannel(PreProtected_RadioChannel mcr)
        {
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddLongUnsigned(mcr.RadioChannel);
            PreprotectedForSendSetRequest(DlmsObjectId.PhysicalChannelInformationPlan, DlmsAttributeId.Attr2, dpb.Lista);
            return true;
        }

        private bool BuildPacketsFor_GatewayAssociation(PreProtected_GatewayAssociation mcr)
        {
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddOctetString(mcr.Key);
            PreprotectedForMethodInvoke(DlmsObjectId.GatewayAssociation, DlmsMethodId.Method2, dpb.Lista);
            return true;
        }

        private bool BuildPacketsFor_BroadcastingAssociation(PreProtected_BroadcastingAssociation mcr)
        {
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddOctetString(mcr.Key);
            PreprotectedForMethodInvoke(DlmsObjectId.BroadcastingAssociation, DlmsMethodId.Method2, dpb.Lista);
            return true;
        }

        private bool BuildPacketsFor_PowerLevelSelection(PreProtected_PowerLevelSelection mcr)
        {
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddLongUnsigned(GetActionPowerLevelSelection(mcr.TxPowerLevel));
            PreprotectedForMethodInvoke(DlmsObjectId.PowerLevelSelection, DlmsMethodId.Method1, dpb.Lista);
            return true;
        }
        private UInt16 GetActionPowerLevelSelection(int dB)
        {
            if (dB > 27)
                return 20;
            if (dB < -27)
                return 21;
            return (UInt16)(10 - (dB + 1) / 3);
        }

        bool BuildPacketsFor_OrphanedThreshold(PreProtected_OrphanedThreshold mcr)
        {
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.OpenArray();
            dpb.AddLongUnsigned(mcr.DayThreshold);
            dpb.CloseArray();
            PreprotectedForSendSetRequest(DlmsObjectId.OrphanedThreshold, DlmsAttributeId.Attr2, dpb.Lista);
            return true;
        }

        protected virtual bool BuildPacketsFor_CF10(PreProtected_CF10 mcr)
        {
            CompactFrames.PushSetupCF10_11 pushSetup10;
            if (mcr.Cfid == 10)
                pushSetup10 = new CompactFrames.PushSetupCF10_11(CompactFrames.PushSetupCF10_11.Tipo.CF10, new TimeZoneHelper());
            else
                pushSetup10 = new CompactFrames.PushSetupCF10_11(CompactFrames.PushSetupCF10_11.Tipo.CF11, new TimeZoneHelper());

            pushSetup10.PushSchedulerA = new CompactFrames.PushSetupCF10_11.PushScheduler();
            pushSetup10.PushSchedulerA.ExecutionTime = GetDlmsDateTimeArrayScheduler1(mcr);
            pushSetup10.PushSchedulerA.PushObject = new CF10_11_DlmsObjectDefinition();
            pushSetup10.PushSchedulerA.PushObject.ClassId = 62;
            pushSetup10.PushSchedulerA.PushObject.LogicalName = (mcr.Setup1Logicalname is null) ? new byte[] { 0, 0, 66, 0, 17, 255 } : mcr.Setup1Logicalname;
            pushSetup10.PushSchedulerA.PushObject.AttributeIndex = 2;
            pushSetup10.PushSchedulerA.PushObject.DataIndex = 0;
            pushSetup10.PushSchedulerA.SendTransportServiceType = CF10_11_TransportServiceType.MBus;
            pushSetup10.PushSchedulerA.SendDestination = GetSendDestination();
            pushSetup10.PushSchedulerA.SendMessageType = ForceRightMessageType(mcr.SendMessageType);
            pushSetup10.PushSchedulerA.RandomisationStartInterval = mcr.Setup1RandomisationStartInterval;
            pushSetup10.PushSchedulerA.NumberOfRetries = mcr.Setup1NumberOfRetries;
            pushSetup10.PushSchedulerA.RepetitionDelay = mcr.Setup1RepetitionDelay;

            pushSetup10.PushSchedulerB = new CompactFrames.PushSetupCF10_11.PushScheduler();
            pushSetup10.PushSchedulerB.ExecutionTime = GetDlmsDateTimeArrayScheduler2(mcr);
            pushSetup10.PushSchedulerB.PushObject = new CF10_11_DlmsObjectDefinition();
            pushSetup10.PushSchedulerB.PushObject.ClassId = 62;
            pushSetup10.PushSchedulerB.PushObject.LogicalName = (mcr.Setup2Logicalname is null) ? new byte[] { 0, 0, 66, 0, 20, 255 } : mcr.Setup2Logicalname;
            pushSetup10.PushSchedulerB.PushObject.AttributeIndex = 2;
            pushSetup10.PushSchedulerB.PushObject.DataIndex = 0;
            pushSetup10.PushSchedulerB.SendTransportServiceType = CF10_11_TransportServiceType.MBus;
            pushSetup10.PushSchedulerB.SendDestination = GetSendDestination();
            pushSetup10.PushSchedulerB.SendMessageType = ForceRightMessageType(mcr.SendMessageType);
            pushSetup10.PushSchedulerB.RandomisationStartInterval = mcr.Setup2RandomisationStartInterval;
            pushSetup10.PushSchedulerB.NumberOfRetries = mcr.Setup2NumberOfRetries;
            pushSetup10.PushSchedulerB.RepetitionDelay = mcr.Setup2RepetitionDelay;

            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddOctetString(pushSetup10.Create());

            PreprotectedForSendSetRequest(DlmsObjectId.CompactFrame10, DlmsAttributeId.Attr2, dpb.Lista);

            return true;
        }

        protected virtual CF10_11_MessageType ForceRightMessageType(CF10_11_MessageType messageType)
        {
            return messageType;
        }
        protected virtual DlmsDateTime[] GetDlmsDateTimeArrayScheduler1(PreProtected_CF10 mcr)
        {
            return new DlmsDateTime[] { mcr.Scheduler1ExecutionTime1, mcr.Scheduler1ExecutionTime2, mcr.Scheduler1ExecutionTime3, mcr.Scheduler1ExecutionTime4 };
        }
        protected virtual DlmsDateTime[] GetDlmsDateTimeArrayScheduler2(PreProtected_CF10 mcr)
        {
            return new DlmsDateTime[] { mcr.Scheduler2ExecutionTime1, mcr.Scheduler2ExecutionTime2, mcr.Scheduler2ExecutionTime3, mcr.Scheduler2ExecutionTime4 };
        }

        protected virtual byte[] GetSendDestination()
        {
            return new byte[] { 1, 1 };
        }


        protected bool BuildPreprotectedWithoutCF10SetRequest(PreProtected_CF10 mcr)
        {
            // Alcuni costruttori non implementano la CF10, usiamo le set request       
            try
            {
                DlmsObjectId SchedulerA = (mcr.Cfid == 10) ? DlmsObjectId.PushScheduler1 : DlmsObjectId.PushScheduler3;
                DlmsObjectId SchedulerB = (mcr.Cfid == 10) ? DlmsObjectId.PushScheduler2 : DlmsObjectId.PushScheduler4;
                DlmsObjectId PushA = (mcr.Cfid == 10) ? DlmsObjectId.PushSetup1 : DlmsObjectId.PushSetup3;
                DlmsObjectId PushB = (mcr.Cfid == 10) ? DlmsObjectId.PushSetup2 : DlmsObjectId.PushSetup4;

                DlmsDateTime[] SchedulerExecutionTime1 = new DlmsDateTime[] { mcr.Scheduler1ExecutionTime1, mcr.Scheduler1ExecutionTime2, mcr.Scheduler1ExecutionTime3, mcr.Scheduler1ExecutionTime4 };
                DlmsDateTime[] SchedulerExecutionTime2 = new DlmsDateTime[] { mcr.Scheduler2ExecutionTime1, mcr.Scheduler2ExecutionTime2, mcr.Scheduler2ExecutionTime3, mcr.Scheduler2ExecutionTime4 };

                DataParametersBuilder listaParametri1 = ComposePushSchedulerList(SchedulerExecutionTime1, SchedulerExecutionTime2);
                DataParametersBuilder listaParametri2 = ComposePushSchedulerList(SchedulerExecutionTime2, SchedulerExecutionTime1);

                // Push Scheduler1
                PreprotectedForSendSetRequest(SchedulerA, DlmsAttributeId.Attr4, listaParametri1.Lista);

                // Push Scheduler2
                PreprotectedForSendSetRequest(SchedulerB, DlmsAttributeId.Attr4, listaParametri2.Lista);

                //Push Setup 1 (0-1:25.9.0.255)  000110900FF classe 40    
                DataParametersBuilder parametersList = new DataParametersBuilder();

                //randomisation_start_interval
                parametersList.AddLongUnsigned(mcr.Setup1RandomisationStartInterval);
                PreprotectedForSendSetRequest(PushA, DlmsAttributeId.Attr5, parametersList.Lista);

                //push_object_list
                byte[] LogicalName1 = mcr.Setup1Logicalname ?? new byte[] { 0, 0, 66, 0, 17, 255 };
                parametersList = ComposePushObjectList(LogicalName1);
                if (parametersList != null)
                    PreprotectedForSendSetRequest(PushA, DlmsAttributeId.Attr2, parametersList.Lista);

                //Push Setup 2 (0-2:25.9.0.255)  000210900FF classe 40    
                //randomisation_start_interval
                parametersList = new DataParametersBuilder();
                parametersList.AddLongUnsigned(mcr.Setup2RandomisationStartInterval);
                if (parametersList != null)
                    PreprotectedForSendSetRequest(PushB, DlmsAttributeId.Attr5, parametersList.Lista);

                //push_object_list
                byte[] LogicalName2 = mcr.Setup2Logicalname ?? new byte[] { 0, 0, 66, 0, 20, 255 };
                parametersList = ComposePushObjectList(LogicalName2);
                if (parametersList != null)
                    PreprotectedForSendSetRequest(PushB, DlmsAttributeId.Attr2, parametersList?.Lista);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Exception Message {ex.Message}: {ex}");
                return false;
            }
            return true;
        }

        protected virtual DataParametersBuilder ComposePushSchedulerList(DlmsDateTime[] SchedulingTimes, DlmsDateTime[] ValidatingTimes)
        {

            //Nella versione base si suppone che i PushA e B non siano collegati e quindi non è necessario cambiare lo scheduler
            //in base alle wild card presenti nell'uno e nell'altro

            DataParametersBuilder parametersList = new DataParametersBuilder();
            parametersList.OpenArray();

            foreach (DlmsDateTime ExecutionTime in SchedulingTimes)
            {
                parametersList.OpenStructure();
                parametersList.AddOctetString(ExecutionTime.AsValueForTimeType);
                parametersList.AddOctetString(ExecutionTime.AsValueForDateType);
                parametersList.CloseStructure();
            }

            parametersList.CloseArray();

            return parametersList;
        }

        protected virtual DataParametersBuilder ComposePushObjectList(byte[] LogicalName)
        {

            DataParametersBuilder parametersList = new DataParametersBuilder();
            parametersList.OpenArray();

            parametersList.OpenStructure();
            parametersList.AddLongUnsigned(62);
            parametersList.AddOctetString(LogicalName);
            parametersList.AddInteger(2);
            parametersList.AddLongUnsigned(0);
            parametersList.CloseStructure();

            parametersList.CloseArray();

            return parametersList;
        }



        protected virtual bool BuildPacketsFor_CF15(PreProtected_Get_CF15 mcr)
        {
            if (mcr.FromSelectiveAccess.HasValue && mcr.ToSelectiveAccess.HasValue)
            {
                int events_to_ask = mcr.ToSelectiveAccess.Value - mcr.FromSelectiveAccess.Value + 1;
                LoggerManager.Debug($"ID {mcr.IDTLT} - {events_to_ask} event(s) cannot be read from remote (from CODEVE {mcr.FromSelectiveAccess.Value} to CODEVE {mcr.ToSelectiveAccess.Value})");
            }
            return true;

            #region CODICE DA PROVARE MA REALIZZATO SECONDO IL DLMS

            /*

            //Secondo il Blue Book (4.3.10 12Ed. pag 73) l'accesso selettivo ad un buffer di un profile generic
            //utilizzando le CompactData può essere fatto solo programmando in maniera adeguata l'attributo 3
            //della stssa Compact Data
            //In particolare è possibile richiedere solo le ULTIME n entry del profile generic
            //È compito del NM non richiedere troppi eventi (la risposta deve potere entrare in un messaggio WMBus)
            if (mcr.FromSelectiveAccess.HasValue && mcr.ToSelectiveAccess.HasValue)
            {
                int events_to_ask = mcr.ToSelectiveAccess.Value - mcr.FromSelectiveAccess.Value;
                if (events_to_ask > MAX_NUMBER_OF_EVENTS_PER_REQUEST)
                {
                    LoggerManager.Warn("ID {0} - {1} event(s) cannot be read from remote (from CODEVE {2} to CODEVE {3})",
                        mcr.IDTLT,
                        events_to_ask - MAX_NUMBER_OF_EVENTS_PER_REQUEST,
                        mcr.FromSelectiveAccess.Value,
                        mcr.ToSelectiveAccess.Value - MAX_NUMBER_OF_EVENTS_PER_REQUEST);
                    events_to_ask = MAX_NUMBER_OF_EVENTS_PER_REQUEST;
                }
                //Scrittura dell'attributo 3 della CF15 per selezionare l'intervallo desiderato
                //Per motivi di prestazioni inserisco direttamente il codice DLMS corrispondente a:
                //
	            //    <Array Qty='0002' >
		        //        <Structure Qty='0004' >
			    //           <LongUnsigned Value='003E' />
			    //           <OctetString  Value='000042000FFF' />
			    //           <Integer Value='04' />
			    //           <LongUnsigned Value='0000' />
		        //        </Structure>
		        //        <Structure Qty='0004' >
			    //           <LongUnsigned Value='0007' />
			    //           <OctetString  Value='0700636201FF' />  
			    //           <Integer Value='02' />
			    //           <LongUnsigned Value='10xx' />
		        //        </Structure>
	            //    </Array>
                //    0102020412003E0906000042000FFF0F04120000020412000709060700636201FF0F021210xx
                byte[] param = new byte[]
                {
                    0x01, 0x02, 0x02, 0x04, 0x12, 0x00, 0x3E, 0x09, 0x06, 0x00, 0x00, 0x42, 0x00, 0x0F, 0xFF, 0x0F,
                    0x04, 0x12, 0x00, 0x00, 0x02, 0x04, 0x12, 0x00, 0x07, 0x09, 0x06, 0x07, 0x00, 0x63, 0x62, 0x01,
                    0xFF, 0x0F, 0x02, 0x12, 0x10, 0x00
                };
                param[37] = (byte)events_to_ask;
                SendValue(DlmsObjectId.CompactFrame15, DlmsAttributeId.Attr3, param);
            }
            //Lettura della CF15
            PreprotectedForAskValue(DlmsObjectId.CompactFrame15, DlmsAttributeId.Attr2);
            return true;

            */

            #endregion
        }

        bool BuildPacketsFor_ManagementSecuritySetup(PreProtected_ManagementSecuritySetup mcr)
        {
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddOctetString(mcr.client_system_title);
            PreprotectedForSendSetRequest(DlmsObjectId.ManagementSecuritySetup, DlmsAttributeId.Attr4, dpb.Lista);
            return true;
        }

        bool BuildPacketsFor_ImSetup(Preprotected_IMSetup mcr)
        {
            DataParametersBuilder dpb = ParametersForImSetup(mcr.ScheduledTime, mcr.PresetDuration);
            PreprotectedForSendSetRequest(DlmsObjectId.IM_Setup, DlmsAttributeId.Attr2, dpb.Lista);
            return true;
        }

        bool BuildPacketsFor_SetPin(Preprotected_SetPin mcr)
        {
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddLongUnsigned(mcr.PinValue);

            PreprotectedForSendSetRequest(DlmsObjectId.ValveEnablePassword, DlmsAttributeId.Attr2, dpb.Lista);
            return true;
        }

        public static DataParametersBuilder ParametersForImSetup(UInt32 UnixTime, UInt16 Validity)
        {
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.OpenStructure();
            dpb.AddUnsigned(0xBF);
            dpb.AddDoubleLongUnsigned(UnixTime);
            dpb.AddLongUnsigned(Validity);
            dpb.CloseStructure();
            return dpb;
        }

        private bool BuildPacketsFor_SetOFG(PreProtected_SetOFG mcr)
        {
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddTime(mcr.OFG);
            PreprotectedForSendSetRequest(DlmsObjectId.ConventionalGasDayStart, DlmsAttributeId.Attr2, dpb.Lista);
            return true;
        }

        bool BuildPacketsFor_CMDResetEventi(PreProtected_CMDResetEventi mcr)
        {
            DlmsObjectId obis = DlmsObjectId.DUMMY;
            switch (mcr.Coda)
            {
                case LogSource.standard:
                    break;
                case LogSource.metrological:
                    obis = DlmsObjectId.EventLog2; // 7-0:99.98.1.255  0700636201FF
                    break;
                case LogSource.metrological_alarm:
                    break;
                case LogSource.communication:
                    break;
                case LogSource.commparameter:
                    break;
                case LogSource.extra:
                    break;
                default:
                    break;
            }
            if (obis == DlmsObjectId.DUMMY)
            {
                LoggerManager.Warn($"ID {mcr.IDTLT} - Command not implemented yet [Reset {mcr.Coda}]");
                return false;
            }
            PreprotectedForMethodInvoke(obis, DlmsMethodId.Method1, DataParametersBuilder.SingleElementList((byte)0));
            return true;
        }


        bool BuildPacketsForResetDiagnostic()
        {
            PreprotectedForMethodInvoke(DlmsObjectId.Diagnostic_longformat, DlmsMethodId.Method1, DataParametersBuilder.SingleElementList(0));
            return true;
        }

        ///[UNUSED]
        //bool BuildPacketsFor_SetPushObjectList(PreProtected_SetPushObjectList mcr)
        //{
        //    DataParametersBuilder dpb = new DataParametersBuilder();
        //    dpb.OpenArray();
        //    dpb.OpenStructure();
        //    dpb.AddLongUnsigned(mcr.class_id);
        //    dpb.AddOctetString(mcr.logical_name);
        //    dpb.AddInteger(mcr.attribute_index);
        //    dpb.AddLongUnsigned(mcr.data_index);
        //    dpb.CloseStructure();
        //    dpb.CloseArray();
        //    PreprotectedForSendSetRequest(DlmsObjectId.PushSetup1, DlmsAttributeId.Attr2, dpb.Lista);
        //    return true;
        //}

        bool BuildPacketsForDataRequestPGV()
        {
            List<(DlmsObjectId id, DlmsAttributeId attr)> Requests = new List<(DlmsObjectId id, DlmsAttributeId attr)>
            {
                (DlmsObjectId.ValveConfigurationPGV, DlmsAttributeId.Attr2),
                (DlmsObjectId.DaysWithoutCommsThreshold, DlmsAttributeId.Attr2),
                (DlmsObjectId.TamperingAttemptsThreshold, DlmsAttributeId.Attr2)
            };
            if (IsGetWithListSupported)
                Requests.Add((DlmsObjectId.ValveEnablePassword, DlmsAttributeId.Attr2));

            PreprotectedForMultipleRequest(Requests);
            return true;
        }

        private bool BuildPacketsForSetPGV(PreProtected_SetPGV mcr)
        {
            //Logica complicata per potere consentire di scrivere i registri numerici senza modificare la PGV
            //se tutti i bit della configurazione sono a 0 *E* sono presenti valori numerici (giorni e/o soglia) NON invio il comando di PGV
            if (mcr.Config != 0 || !(mcr.DaysWithoutCommThreshold.HasValue || mcr.TamperingAttemptThreshold.HasValue))
            {
                DataParametersBuilder dpb = new DataParametersBuilder();
                dpb.AddLongUnsigned(UpdatePGVbit(mcr.Config));
                PreprotectedForSendSetRequest(DlmsObjectId.ValveConfigurationPGV, DlmsAttributeId.Attr2, dpb.Lista);
            }
            if (mcr.DaysWithoutCommThreshold.HasValue)
            {
                DataParametersBuilder dpb = new DataParametersBuilder();
                dpb.OpenArray();
                dpb.AddLongUnsigned(mcr.DaysWithoutCommThreshold.Value);
                dpb.CloseArray();
                PreprotectedForSendSetRequest(DlmsObjectId.DaysWithoutCommsThreshold, DlmsAttributeId.Attr2, dpb.Lista);
            }
            if (mcr.TamperingAttemptThreshold.HasValue)
            {
                DataParametersBuilder dpb = new DataParametersBuilder();
                dpb.OpenArray();
                dpb.AddDoubleLongUnsigned(mcr.TamperingAttemptThreshold.Value);
                dpb.CloseArray();
                PreprotectedForSendSetRequest(DlmsObjectId.TamperingAttemptsThreshold, DlmsAttributeId.Attr2, dpb.Lista);
            }
            return true;
        }

        protected virtual UInt16 UpdatePGVbit(UInt16 x)
        {
            return x;
        }

        //private bool BuildPacketsForNbIoTTimeouts(PreProtected_NBIoTTimeouts mcr)
        //{
        //    DataParametersBuilder dpb = new DataParametersBuilder();
        //    dpb.OpenStructure();
        //    dpb.AddDoubleLongUnsigned(mcr.session_max_duration);
        //    dpb.AddDoubleLongUnsigned(mcr.inactivity);
        //    dpb.AddDoubleLongUnsigned(mcr.network_attach);
        //    dpb.CloseStructure();
        //    PreprotectedForSendSetRequest(DlmsObjectId.NBIOT_Timeouts, DlmsAttributeId.Attr2, dpb.Lista);
        //    return true;
        //}

        //private bool BuildPacketsForApn(PreProtected_APN mcr)
        //{
        //    if (!string.IsNullOrEmpty(mcr.APN))
        //    {
        //        DataParametersBuilder dpb = new DataParametersBuilder();
        //        dpb.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(mcr.APN));
        //        PreprotectedForSendSetRequest(DlmsObjectId.NBIOT_SIM_Setup, DlmsAttributeId.Attr2, dpb.Lista);
        //    }
        //    // Se i campi User e Pass sono entrambi !=0 aggiorno, altrimenti rimuovo il meccanismo di autenticazione
        //    if ((mcr.PASSWORD.Length != 0) && (mcr.USERNAME.Length != 0))
        //    {
        //        DataParametersBuilder dpb = new DataParametersBuilder();
        //        dpb.OpenStructure();
        //        dpb.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(mcr.USERNAME));
        //        dpb.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(mcr.PASSWORD));
        //        dpb.CloseStructure();
        //        PreprotectedForSendSetRequest(DlmsObjectId.NBIOT_PPP_Setup, DlmsAttributeId.Attr5, dpb.Lista);
        //    }
        //    else
        //    {
        //        DataParametersBuilder dpb = new DataParametersBuilder();
        //        NullifyAuthenticationCredentials(dpb);
        //        PreprotectedForSendSetRequest(DlmsObjectId.NBIOT_PPP_Setup, DlmsAttributeId.Attr5, dpb.Lista);
        //    }
        //    return true;
        //}

        //protected virtual bool BuildPacketsForAutoConnect(PreProtected_AutoConnect mcr)
        //{
        //    return false;   //Gestito solo dai dispositivi NB-IoT con apposito helper
        //}

        //protected virtual bool BuildPacketsFor_SetRIFTEL10(PreProtected_SetRIFTEL10 mcr)
        //{
        //    DataParametersBuilder dpb = new DataParametersBuilder();
        //    dpb.OpenArray();
        //    dpb.AddVisibleString($"{mcr.address}:{mcr.port}");
        //    dpb.CloseArray();
        //    SendSetRequest(DlmsObjectId.AutoConnect, DlmsAttributeId.Attr6, dpb.Lista);
        //    return true;
        //}

        //bool BuildPacketsFor_SetPushDestination(PreProtected_SetRIFTEL10 mcr)
        //{
        //    DataParametersBuilder dpb = new DataParametersBuilder();
        //    dpb.OpenStructure();
        //    dpb.AddEnum(1);         //UDP
        //    dpb.AddOctetString(Encoding.ASCII.GetBytes(mcr.address.ToString() + ":" + mcr.port.ToString()));
        //    dpb.AddEnum(0);         //A-XDR encoded xDLMS APDU
        //    dpb.CloseStructure();
        //    SendSetRequest(DlmsObjectId.PushSetup1, DlmsAttributeId.Attr3, dpb.Lista);
        //    return true;
        //}

        //private bool BuildPacketsForNbIoTTimeouts(PreProtected_NBIoTTimeouts mcr)
        //{
        //    DataParametersBuilder dpb = new DataParametersBuilder();
        //    dpb.OpenStructure();
        //    dpb.AddDoubleLongUnsigned(mcr.session_max_duration);
        //    dpb.AddDoubleLongUnsigned(mcr.inactivity);
        //    dpb.AddDoubleLongUnsigned(mcr.network_attach);
        //    dpb.CloseStructure();
        //    SendSetRequest(DlmsObjectId.NBIOT_Timeouts, DlmsAttributeId.Attr2, dpb.Lista);
        //    return true;
        //}

        //private bool BuildPacketsForApn(PreProtected_APN mcr)
        //{
        //    if (!string.IsNullOrEmpty(mcr.APN))
        //    {
        //        DataParametersBuilder dpb = new DataParametersBuilder();
        //        dpb.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(mcr.APN));
        //        SendSetRequest(DlmsObjectId.NBIOT_SIM_Setup, DlmsAttributeId.Attr2, dpb.Lista);
        //    }
        //    // Se i campi User e Pass sono entrambi !=0 aggiorno, altrimenti rimuovo il meccanismo di autenticazione
        //    if ((mcr.PASSWORD.Length != 0) && (mcr.USERNAME.Length != 0))
        //    {
        //        DataParametersBuilder dpb = new DataParametersBuilder();
        //        dpb.OpenStructure();
        //        dpb.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(mcr.USERNAME));
        //        dpb.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(mcr.PASSWORD));
        //        dpb.CloseStructure();
        //        SendSetRequest(DlmsObjectId.NBIOT_PPP_Setup, DlmsAttributeId.Attr5, dpb.Lista);
        //    }
        //    else
        //    {
        //        DataParametersBuilder dpb = new DataParametersBuilder();
        //        NullifyAuthenticationCredentials(dpb);
        //        SendSetRequest(DlmsObjectId.NBIOT_PPP_Setup, DlmsAttributeId.Attr5, dpb.Lista);
        //    }
        //    return true;
        //}

        //protected virtual bool BuildPacketsForAutoConnect(PreProtected_AutoConnect mcr)
        //{
        //    return false;   //Gestito solo dai dispositivi NB-IoT con apposito helper
        //}

        //protected virtual bool BuildPacketsFor_PUSH_UNITS12(PreProtected_PUSH_UNITS12 mcr)
        //{
        //    return false;   //Gestito solo da alcuni dispositivi NB-IoT 
        //}

        protected bool BuildPacketsForAskEvents(PreProtected_AskEvents mcr)
        {
            List<DlmsRequestData> lRequests = CollectEventLogBookRead(mcr.Source, mcr.BeginFrom, mcr.EndTo);
            foreach (DlmsRequestData req in lRequests)
            {
                (req as DlmsEventGetRequest).PreprotectedForPerformRequest(null, this);
            }
            return true;
        }

        protected DlmsDataManagerTnv.DlmsLogSourceInfo GetLogSourceInfo(LogSource logbook)
        {
            return dlmsBaseDataManagerTnv.ActualLogSources.GetInfoForLog(logbook);
        }

        public virtual bool CanUseLastKnownEvent(LogSource logbook)
        {
            return dlmsProtocolTnv.IsUNITSPP;
        }

        public List<DlmsRequestData> CollectEventLogBookRead(LogSource logbook, UInt16 BeginFrom, UInt16? EndTo)
        {
            //Per farla semplice inchiodi gli obis ma andrebbero recuperati da DataManager.ActualLogSources
            DlmsDataManagerTnv.DlmsLogSourceInfo si = GetLogSourceInfo(logbook);
            if (si == null)
            {
                return new List<DlmsRequestData>();
            }
            if (!EndTo.HasValue)
            {
                //Supposizione molto ottimistica! Ci possono essere altre code eventi che non
                //trovano posto nelle push per cui non si conosce l'ultimo counter e va chiesto, esempio il FIORENTINI_SSM_ICON250_LTE
                if (CanUseLastKnownEvent(logbook))
                    EndTo = (ushort)GetLastKnownEvent(logbook);
                else
                {
                    //Se è sconosciuto e sono GPRS lo chiedo direttamente al misuratore a patto di avere il selettore (il counter)
                    if (anagrafica.MCI == InboundCommunicationMode.PuntoPunto && si.SelectorId != DlmsObjectId.DUMMY)
                    {
                        object valore;
                        if (AskValue(si.SelectorId, DlmsAttributeId.Attr2, out valore))
                        {
                            EndTo = (ushort)valore;
                            if (EndTo >= 1)
                                EndTo--;
                        }
                        else
                            return new List<DlmsRequestData>();
                    }
                    else
                        return new List<DlmsRequestData>();
                }

                BeginFrom = (ushort)((EndTo >= BeginFrom) ? (EndTo - BeginFrom + 1) : 0);
            }
            int delta = EndTo.Value - BeginFrom + 1;
            if (delta <= 0)
            {
                return new List<DlmsRequestData>();
            }
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            foreach (int step in ListHelper.EqualDistributeWithMaxSize(delta, MaxSize())) // 7 <---- Massimo numero di eventi per singola richiesta
            {
                DlmsRequestData tmp = new DlmsEventGetRequest(si.LogObjId, DlmsAttributeId.Attr2, si.SelectorId, BeginFrom, (ushort)(BeginFrom + step - 1));
                lRequests.Add(tmp);
                BeginFrom += (ushort)step;
            }
            return lRequests;
        }

        protected virtual int MaxSize()
        {
            return 7;
        }

        protected virtual void NullifyAuthenticationCredentials(DataParametersBuilder data)
        {
            data.AddNull();
        }

        #endregion

        public static List<DlmsDataParameter> BuildParametersForActivationDate(DateTime x)
        {
            DataParametersBuilder parametersList = new DataParametersBuilder();
            parametersList.OpenArray();
            parametersList.OpenStructure();
            parametersList.AddOctetString(DlmsDataManagerTnv.TimeToCosemString(x.TimeOfDay));
            parametersList.AddOctetString(DlmsDataManagerTnv.DateToCosemString(x.Date));
            parametersList.CloseStructure();
            parametersList.CloseArray();
            return parametersList.Lista;
        }


        #region Preprotected Packets
        /// <summary>
        /// Metodo equivalente alla AskForMeterInformation, ma usato per i preprotetti perchè non aspetta la risposta.
        /// </summary>
        /// <param name="sr"></param>
        /// <param name="bResultFilled"></param>
        protected MeterCommunicationResult PreprotectedForAskForMeterInformation()
        {
            if (executeResult == MeterCommunicationResult.OK_OK || executeResult == MeterCommunicationResult.OK_WarningUserCode)
            {
                try
                {
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - Creating preprotected to collect meter information");
                    List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead = new List<(DlmsObjectId, DlmsAttributeId)>();
                    SetCustomEntitiesForPeriodicInformationRead(EntitiesToRead);
                    if (EntitiesToRead.Any())
                    {
                        return PreprotectedForMultipleRequest(EntitiesToRead.Distinct());
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} - No meter information to collect for this");
                        return MeterCommunicationResult.OK_OK;
                    }
                }
                finally
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - End collecting meter informations with result {executeResult}");
                }
            }
            else
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Meter information not collected for previous result: {executeResult}");
                return executeResult;
            }
        }


        /// <summary>
        /// Metodo equivalente alla AskForMeterConfigurationParameters, ma usato per i preprotetti perchè non aspetta la risposta.
        /// </summary>
        /// <param name="sr"></param>
        /// <param name="bResultFilled"></param>
        protected MeterCommunicationResult PreprotectedForAskForMeterConfigurationParameters(IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK || executeResult == MeterCommunicationResult.OK_WarningUserCode)
            {
                try
                {
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - Start collecting meter parameters");

                    List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead = new List<(DlmsObjectId, DlmsAttributeId)>();
                    SetCustomEntitiesForPeriodicConfigurationRead(EntitiesToRead);
                    if (EntitiesToRead.Any())
                    {
                        return PreprotectedForMultipleRequest(EntitiesToRead.Distinct());
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} - No meter parameters to collect for this");
                        return MeterCommunicationResult.OK_OK;
                    }
                }
                finally
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - End collecting meter parameters with result {executeResult}");
                }
            }
            else
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Meter parameters not collected for previous result: {executeResult}");
                return executeResult;
            }
        }

        protected virtual MeterCommunicationResult PreprotectedForSetMaintenanceWindows(PreProtected_MaintenanceWindow mcr)
        {
            DataParametersBuilder parameterBuilder = BuildParametersForMaintenanceWindows(mcr);
            return PreprotectedForSendSetRequest(DlmsObjectId.MaintenanceWindow, DlmsAttributeId.Attr2, parameterBuilder.Lista);
        }

        #endregion Preprotected Packets
    }

    // ------------------------------------------------------------------------------------------
    // ---                                                                                    ---
    // ---                                    B R O A D C A S T                               ---
    // ---                                                                                    ---
    // ------------------------------------------------------------------------------------------
    public static class UniTsBroadcastOptionsTnv
    {
        #region Parametri di default

        public const int DEFAULT_NUMBER_OF_BROADCAST_TRANSMISSIONS = 2;
        //Costanti definitive
        private const UInt16 DEFAULT_RESOLOUTION_AT_4800 = 1500;
        private const UInt16 DEFAULT_RESOLOUTION_AT_2400 = 1900;

        private readonly static TimeSpan DEFAULT_DRIFT_TIME = TimeSpan.FromSeconds(60);  //pari all'errore ammesso prima del set del clock
        private const UInt16 DEFAULT_CHANNEL = 0x800;
        private const int DEFAULT_PACKET_BUFFER_SIZE = 2100;
        //private readonly static TimeSpan DEFAULT_MAX_WINDOW_DURATION = TimeSpan.FromSeconds(750); //12'30"

        private readonly static TimeSpan DEFAULT_MAX_WINDOW_DURATION = TimeSpan.FromSeconds(1800); //Comprensiva di DRIFT
        private readonly static TimeSpan DEFAULT_TRANSMISSIONS_RELAX = TimeSpan.FromSeconds(60);
        private const int TRANSMISSIONS_PER_WINDOW = 4;

        #endregion

        #region Parametri di lavoro

        //private static UInt16 BROADCAST_RADIO_CHANNEL;
        //public static int NUMBER_OF_BROADCAST_TRANSMISSIONS = 2;
        //private static TimeSpan MINIMUM_WAIT_TIME;
        //private static TimeSpan BASE_START;

        #endregion

        public static DateTime GetEndOfBroadcast(IBroadcastInfo broadcast)
        {
            try
            {
                string[] broadcast_part = broadcast.ARGS.Split(';');
                if (broadcast_part.Length == 10)
                {
                    int unix_start_time = int.Parse(broadcast_part[1]);
                    int cadenza_ms = int.Parse(broadcast_part[2]);
                    int tranmitted_packets = int.Parse(broadcast_part[3]) + 2 * int.Parse(broadcast_part[4]);
                    int repetition_number = int.Parse(broadcast_part[5]);
                    int repetition_delay_min = int.Parse(broadcast_part[6]);
                    int last_transmission_offset = GetLastOffset(broadcast_part[7]);

                    DateTime start_timestamp = EpochLibrary.Unix.ToDateTime(unix_start_time);
                    TimeSpan transmission_duration = TimeSpan.FromMilliseconds(cadenza_ms * tranmitted_packets);
                    TimeSpan last_transmission_start = TimeSpan.FromSeconds(last_transmission_offset);
                    TimeSpan repeat_delay = TimeSpan.FromMinutes(repetition_delay_min * repetition_number);

                    return start_timestamp + repeat_delay + last_transmission_start + transmission_duration;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error(ex);
            }
            return DateTime.MaxValue;
        }

        private static int GetLastOffset(string txt)
        {
            string[] parts = txt.Split(',');
            int max = 0;
            foreach (string item in parts)
            {
                int tmp = int.Parse(item);
                if (max < tmp)
                    max = tmp;
            }
            return max;
        }

        //public static DateTime GetEndOfBroadcast(BroadcastInfoGW infoGW)
        //{

        //    int days_load_rate, frames_per_load, frames_per_window, days_duration;
        //    GetMaintenanceWindowInfo2(infoGW.Total_Frames, out days_load_rate, out frames_per_window, out frames_per_load, out days_duration);
        //    DateTime TimestampAppuntamento = FirstAvailableBroadcastMeetingTimestampUTC(infoGW.DTC);
        //    return TimestampAppuntamento + TimeSpan.FromDays(days_duration) + TimeSpan.FromMinutes(66);
        //}
    }


    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                               U N I / T S      O B J E C T S       P R O P E R T I E S                             ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public static class DlmsObjectInfoUniTsTnv
    {
        /// <summary>
        /// Recupera informazioni sull'oggetto DLMS cercando prima tra le proprietà specifiche del ItronCompact e poi, se non trovate, tra quelle di default
        /// </summary>
        /// <param name="oId">Identificatore dell'oggetto DLMS</param>
        /// <returns>Oggetto che contiene le proprietà dell'OBIS code richiesto</returns>
        public static DlmsFullObject GetDlmsFullObject(DlmsObjectId oId)
        {
            DlmsObjectProperties objProp = GetInfo(oId);   //Qui si perde un po' di tempo ma il dizionario dovrebbe essere veramente piccolo!
            if (objProp != null)
            {
                return new DlmsFullObject(oId, objProp);
            }
            return new DlmsFullObject(oId, DlmsObjectInfo_Default.GetInfo(oId));
        }

        private static Dictionary<DlmsObjectId, DlmsObjectProperties> _objectsProperties = new Dictionary<DlmsObjectId, DlmsObjectProperties>();

        static DlmsObjectInfoUniTsTnv()
        {
            //---------------------------------------------------------------  C L A S S E  1  -------------------------------------
            _objectsProperties.Add(DlmsObjectId.ConventionalGasDayStart, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.OctetString }));
            _objectsProperties.Add(DlmsObjectId.MaintenanceWindow, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.OctetString }));
            _objectsProperties.Add(DlmsObjectId.PhysicalChannelInformationPlan, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.OctetString }));
            _objectsProperties.Add(DlmsObjectId.ValveConfigurationPGV, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.LongUnsigned }));
            //---------------------------------------------------------------  C L A S S E  3  -------------------------------------
            //---------------------------------------------------------------  C L A S S E  4  -------------------------------------
            //---------------------------------------------------------------  C L A S S E  7  -------------------------------------
            //---------------------------------------------------------------  C L A S S E  8  -------------------------------------
            //---------------------------------------------------------------  C L A S S E  9  -------------------------------------
            //---------------------------------------------------------------  C L A S S E  12  ------------------------------------
            //---------------------------------------------------------------  C L A S S E  15  ------------------------------------
            _objectsProperties.Add(DlmsObjectId.GatewayAssociation, new DlmsObjectProperties(DlmsClass.C000F, new DlmsDataType[] { DlmsDataType.OctetString }));
            _objectsProperties.Add(DlmsObjectId.BroadcastingAssociation, new DlmsObjectProperties(DlmsClass.C000F, new DlmsDataType[] { DlmsDataType.OctetString }));
            //---------------------------------------------------------------  C L A S S E  17  ------------------------------------
            //---------------------------------------------------------------  C L A S S E  18  ------------------------------------
            //---------------------------------------------------------------  C L A S S E  70  ------------------------------------
        }

        public static DlmsObjectProperties GetInfo(DlmsObjectId objId)
        {
            DlmsObjectProperties oResult;
            if (_objectsProperties.TryGetValue(objId, out oResult))
                return oResult;
            return null;
        }

        public static DlmsDataType GetValueDataType(DlmsObjectId objectId, DlmsAttributeId attributeId)
        {
            return GetInfo(objectId).GetAttributeDataType(attributeId);
        }
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class UniTsCommandsFromMdmTnv : DLMSCommandsFromMDMTnv
    {
        //protected int UniTsVersion;
        public UniTsCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy) : base(strategy)
        {
            //this.UniTsVersion = UniTsVersion;
        }

        protected override List<DlmsRequestData> Encode(MdmCommand CommandCode, string value)
        {
            string[] sValues = value.Split(';');
            int ParameterRequired = -1;
            try
            {
                switch (CommandCode)
                {
                    case MdmCommand.BROADCAST_COMMAND_QUEUE:
                        ParameterRequired = 2;
                        if (sValues.Length == 2)
                        {
                            DateTime UnixTime = DlmsDataManagerTnv.CosemOctetStringToDateTime(sValues[0]);
                            return CommandBroadcastCommandQueue(EpochLibrary.Unix.FromDateTime(UnixTime), sValues[1].ToString());
                        }
                        break;
                    case MdmCommand.MAINTENANCE_WINDOW:
                        ParameterRequired = 13;
                        if (sValues.Length == 13)
                        {
                            UInt16 ChannelAccessInfo;
                            UInt32 StartTimeUnix;
                            UInt16 Resolution;
                            UInt16 NumberOfFramesInWindow;
                            UInt16 NumberOfFramesInDrift;
                            UInt32 NumberOfRepeat;
                            UInt16 TimeBetweenRepeat;
                            UInt16 WindowStartTimes0;
                            UInt16 WindowStartTimes1;
                            UInt16 WindowStartTimes2;
                            UInt16 WindowStartTimes3;
                            UInt32 RepeaterOffsetTime;
                            byte[] SoftAddress = new byte[6];    //Tutti a zero per il broadcast

                            if (UInt16.TryParse(sValues[0], out ChannelAccessInfo) &&
                                UInt32.TryParse(sValues[1], out StartTimeUnix) &&
                                UInt16.TryParse(sValues[2], out Resolution) &&
                                UInt16.TryParse(sValues[3], out NumberOfFramesInWindow) &&
                                UInt16.TryParse(sValues[4], out NumberOfFramesInDrift) &&
                                UInt32.TryParse(sValues[5], out NumberOfRepeat) &&
                                UInt16.TryParse(sValues[6], out TimeBetweenRepeat) &&
                                UInt16.TryParse(sValues[7], out WindowStartTimes0) &&
                                UInt16.TryParse(sValues[8], out WindowStartTimes1) &&
                                UInt16.TryParse(sValues[9], out WindowStartTimes2) &&
                                UInt16.TryParse(sValues[10], out WindowStartTimes3) &&
                                UInt32.TryParse(sValues[11], out RepeaterOffsetTime))
                            {
                                return CommandMaintenanceWindow(ChannelAccessInfo,
                                                                 StartTimeUnix,
                                                                 Resolution,
                                                                 NumberOfFramesInWindow,
                                                                 NumberOfFramesInDrift,
                                                                 NumberOfRepeat,
                                                                 TimeBetweenRepeat,
                                                                 WindowStartTimes0,
                                                                 WindowStartTimes1,
                                                                 WindowStartTimes2,
                                                                 WindowStartTimes3,
                                                                 RepeaterOffsetTime,
                                                                 SoftAddress);
                                //StringByteHelper.StringToByteArray(sValues[12]));
                            }
                        }
                        break;
                    case MdmCommand.DATA_REQ:
                        switch (sValues[0])
                        {
                            case "EVE":
                                ParameterRequired = 4;
                                if (sValues.Length == 4)
                                {
                                    UInt16 logbook = UInt16.Parse(sValues[1]);
                                    UInt16 bf = UInt16.Parse(sValues[2]);
                                    UInt16? et = null;
                                    if (!string.IsNullOrEmpty(sValues[3]))
                                        et = UInt16.Parse(sValues[3]);
                                    return CommandEventLogBookRead((LogSource)logbook, bf, et);
                                }
                                break;
                            case "EOB":
                                ParameterRequired = 1;
                                if (sValues.Length == 1)
                                {
                                    return Command_GetSetSnapshotPeriod(string.Empty);
                                }
                                break;
                            default:
                                break;
                        }
                        break;
                    case MdmCommand.IMSETUP:
                        ParameterRequired = 2;
                        if (sValues.Length == 2)
                        {
                            DateTime setupTime = SACUtils.UnpackDate(sValues[0]).Value;
                            return CommandImSetup(EpochLibrary.Unix.FromDateTime(setupTime), UInt16.Parse(sValues[1]));
                        }
                        break;
                    case MdmCommand.SNAPSHOT_PERIOD:
                        ParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            return Command_GetSetSnapshotPeriod(sValues[0]);
                        }
                        break;
                    case MdmCommand.PUSH_UNITS12_1:
                    case MdmCommand.PUSH_UNITS12_2:
                    case MdmCommand.PUSH_UNITS12_3:
                    case MdmCommand.PUSH_UNITS12_4:
                    case MdmCommand.PUSH_UNITS13_1:
                    case MdmCommand.PUSH_UNITS13_2:
                    case MdmCommand.PUSH_UNITS13_3:
                    case MdmCommand.PUSH_UNITS13_4:
                        return CommandPushUniTs12(value);
                    case MdmCommand.NBIOT_TIMEOUTS:
                        ParameterRequired = 3;
                        if (sValues.Length == ParameterRequired)
                        {
                            uint session_max_duration = uint.Parse(sValues[0], System.Globalization.CultureInfo.InvariantCulture);
                            uint inactivity = uint.Parse(sValues[1], System.Globalization.CultureInfo.InvariantCulture);
                            uint network_attach = uint.Parse(sValues[2], System.Globalization.CultureInfo.InvariantCulture);
                            return CommandNbIoTTimeouts(session_max_duration, inactivity, network_attach);
                        }
                        break;
                    case MdmCommand.PressureThresholds:
                        ParameterRequired = 4;
                        if (sValues.Length == ParameterRequired)
                        {
                            return CommandPressureThresholds(sValues[0], sValues[1], sValues[2], sValues[3]);
                        }
                        break;
                    case MdmCommand.NBIOTBANDS:
                        ParameterRequired = 2;
                        if (sValues.Length == 2)
                        {
                            return CommandSetNBIOTBANDS(sValues[0], sValues[1]);
                        }
                        break;
                    case MdmCommand.CATMNBPRIORITY:
                        ParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            return CommandSetCATMNBPRIORITY(sValues[0]);
                        }
                        break;
                    case MdmCommand.PROVERPULSE:
                        ParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            return CommandSetPROVERPULSE(sValues[0]);
                        }
                        break;
                    case MdmCommand.PLMN:
                        ParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            return CommandSetNBIOTSETUP(sValues[0], null, null, null, null);
                        }
                        break;
                    case MdmCommand.NBIOT_SETUP:   //NBIOT_SETUP  PLMN;EARFCN;t_3412;t_3324;energy_strategy
                        ParameterRequired = 5;
                        if (sValues.Length == 5)
                        {
                            return CommandSetNBIOTSETUP(sValues[0], sValues[1], sValues[2], sValues[3], sValues[4]);
                        }
                        break;
                    case MdmCommand.ICCID_READING:
                        return CommandCCIDReading();
                    default:
                        return base.Encode(CommandCode, value);
                }
            }
            catch (Exception ex)
            {
                //Log errore nel parsing
                ErrorMessage = $"Exception parsing command '{CommandCode}': {ex.Message}";
                return null;
            }
            ErrorMessage = $"Wrong number of parameters for '{CommandCode}' command: provided {sValues.Length} instead of {ParameterRequired}";
            return null;
        }

        public virtual List<DlmsRequestData> CommandCCIDReading()
        {
            throw new NotSupportedException("Set CCID_READING not allowed for this type of device. It's just for UNITS-12 and -13");
        }

        //La strategia è stata passata all'Encoder in fase di costruzione
        //Anziché preparare la richiesta è quindi possibile inviarla subito usando la Strategia stessa
        //Nel caso dei PreProtetti il Device è uno Stream e la risposta è un FAKE da non utilizzare
        //Nel caso standard invece si hanno delle risposte che è possibile utilizzare immediataente per essere inserite nella StrategyResult (eventualmente in spazi temporanei)
        public override List<DlmsRequestData> CommandDisconnectControl(PreProtected_DisconnectControl mcr)
        {
            List<DlmsDataParameter> tmp = (currentStrategy as DlmsUnitsStrategyTnv).SetDisconnectControl(mcr.Operation, mcr.ClosingWithSnapshot, mcr.ActivationDate, mcr.Password, mcr.OpenValidityTime);
            if (tmp == null)
            {
                ErrorMessage = "Command not available";
                return null;
            }
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.CompactFrame09, DlmsAttributeId.Attr2, tmp));
            return lRequests;
        }

        protected override void BuildParameterForPdrSet(DataParametersBuilder dpb, string sPDRcode)
        {
            dpb.AddVisibleString(sPDRcode);
        }

        protected override List<DlmsRequestData> Command_RifTel10(string tipo, string indirizzo, ushort porta)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            if (tipo == "GPRS")
            {
                //UNI/TS prevede un array di un solo elemento VISIBLE-STRING
                string newDestination = string.Format($"{indirizzo}:{porta}");
                DataParametersBuilder dataParameter = new DataParametersBuilder();
                dataParameter.OpenArray();
                if ((currentStrategy as DlmsUnitsStrategyTnv).Option_AutoconnectDestinationListType == DlmsDataType.VisibleString)
                    dataParameter.AddVisibleString(newDestination);
                else
                    dataParameter.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(newDestination));
                dataParameter.CloseArray();

                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.AutoConnect, DlmsAttributeId.Attr6, dataParameter.Lista));

                return lRequests;
            }
            return null;
        }
        protected override List<DlmsRequestData> Command_OFG(byte OraFineGiornoGas)
        {
            byte[] Orario = new byte[] { 0x00, 0x00, 0x00, 0x00 };
            Orario[0] = OraFineGiornoGas;
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dataParameter = new DataParametersBuilder();
            dataParameter.AddTime(Orario);
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.ConventionalGasDayStart, DlmsAttributeId.Attr2, dataParameter.Lista));
            return lRequests;
        }

        protected List<DlmsRequestData> Command_GetSetSnapshotPeriod(string period)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            if (string.IsNullOrEmpty(period))
                lRequests.Add(new DlmsGetRequestData(DlmsObjectId.Snapshot_Period, DlmsAttributeId.Attr2, dpb.Lista));
            else
            {
                byte prd = byte.Parse(period);
                dpb.AddUnsigned(prd);
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.Snapshot_Period, DlmsAttributeId.Attr2, dpb.Lista));
            }
            return lRequests;
        }

        protected List<DlmsRequestData> CommandImSetup(UInt32 UnixTime, UInt16 validity)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder parameterBuilder = DlmsUnitsStrategyTnv.ParametersForImSetup(UnixTime, validity);
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.IM_Setup, DlmsAttributeId.Attr2, parameterBuilder.Lista));
            return lRequests;
        }

        protected override List<DlmsRequestData> CommandApn(string apn, string apnUsername, string apnPassword)
        {
            return CommandApn2(UNITSType.TCP_GPRS, apn, apnUsername, apnPassword);
        }

        protected override List<DlmsRequestData> CommandResetEventMetrological()
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddInteger(0);
            DlmsRequestData tmp = new DlmsActionRequestData(DlmsObjectId.EventLog2, DlmsMethodId.Method1, dpb.Lista);
            lRequests.Add(tmp);
            return lRequests;
        }

        protected override List<DlmsRequestData> CommandSetPGV(string bits, UInt16 DaysWithoutComm, UInt32 TamperingAttempts)
        {
            //Ad es. 000000010;FFFF;FFFFFFFF 
            // Deve diventare: 0000 0000 1000 0000
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddLongUnsigned(Convert.ToUInt16(Reverse(bits.PadRight(16, '0')), 2));
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.ValveConfigurationPGV, DlmsAttributeId.Attr2, dpb.Lista));
            if (DaysWithoutComm != UInt16.MinValue)
            {
                dpb.Clear();
                dpb.OpenArray();
                dpb.AddLongUnsigned(DaysWithoutComm);
                dpb.CloseArray();
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DaysWithoutCommsThreshold, DlmsAttributeId.Attr2, dpb.Lista));
            }
            if (TamperingAttempts != UInt32.MinValue)
            {
                dpb.Clear();
                dpb.OpenArray();
                dpb.AddDoubleLongUnsigned(TamperingAttempts);
                dpb.CloseArray();
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.TamperingAttemptsThreshold, DlmsAttributeId.Attr2, dpb.Lista));
            }
            return lRequests;
        }

        protected static string Reverse(string s)
        {
            char[] charArray = s.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }

        protected virtual List<DlmsRequestData> CommandBroadcastCommandQueue(UInt32 UnixTime, string RequestIdentifier)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder parameterBuilder = new DataParametersBuilder();
            parameterBuilder.OpenStructure();
            parameterBuilder.OpenCompactArray();
            parameterBuilder.AddDoubleLongUnsigned(UnixTime);
            parameterBuilder.AddVisibleString(RequestIdentifier);
            parameterBuilder.CloseCompactArray();
            parameterBuilder.CloseStructure();
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.BroadcastCommandQueue, DlmsAttributeId.Attr2, parameterBuilder.Lista));
            return lRequests;
        }

        protected virtual List<DlmsRequestData> CommandMaintenanceWindow(UInt16 ChannelAccessInfo, UInt32 StartTimeUnix, UInt16 Resolution, UInt16 NumberOfFramesInWindow,
            UInt16 NumberOfFramesInDrift, UInt32 NumberOfRepeat, UInt16 TimeBetweenRepeat, UInt16 WindowStartTimes0, UInt16 WindowStartTimes1, UInt16 WindowStartTimes2,
            UInt16 WindowStartTimes3, UInt32 RepeaterOffsetTime, byte[] SoftAddress)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder parameterBuilder = new DataParametersBuilder();
            parameterBuilder.OpenStructure();
            parameterBuilder.AddLongUnsigned(ChannelAccessInfo);
            parameterBuilder.AddDoubleLongUnsigned(StartTimeUnix);
            parameterBuilder.AddLongUnsigned(Resolution);
            parameterBuilder.AddLongUnsigned(NumberOfFramesInWindow);
            parameterBuilder.AddLongUnsigned(NumberOfFramesInDrift);
            parameterBuilder.AddDoubleLongUnsigned(NumberOfRepeat);
            parameterBuilder.AddLongUnsigned(TimeBetweenRepeat);
            parameterBuilder.OpenArray();
            parameterBuilder.AddLongUnsigned(WindowStartTimes0);
            parameterBuilder.AddLongUnsigned(WindowStartTimes1);
            parameterBuilder.AddLongUnsigned(WindowStartTimes2);
            parameterBuilder.AddLongUnsigned(WindowStartTimes3);
            parameterBuilder.CloseArray();
            parameterBuilder.AddDoubleLongUnsigned(RepeaterOffsetTime);
            parameterBuilder.AddOctetString(SoftAddress);
            parameterBuilder.CloseStructure();
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.MaintenanceWindow, DlmsAttributeId.Attr2, parameterBuilder.Lista));
            return lRequests;
        }

        protected virtual List<DlmsRequestData> CommandEventLogBookRead(LogSource logbook, UInt16 BeginFrom, UInt16? EndTo)
        {
            return (currentStrategy as DlmsUnitsStrategyTnv).CollectEventLogBookRead(logbook, BeginFrom, EndTo);
        }


        #region Funzioni a comune tra NB-IoT e GPRS

        #region NBIOT_TIMEOUTS
        protected List<DlmsRequestData> CommandNbIoTTimeouts(uint session_max_duration, uint inactivity, uint network_attach)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();

            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.OpenStructure();
            dpb.AddDoubleLongUnsigned(session_max_duration);
            dpb.AddDoubleLongUnsigned(inactivity);
            dpb.AddDoubleLongUnsigned(network_attach);
            dpb.CloseStructure();
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.NBIOT_Timeouts, DlmsAttributeId.Attr2, dpb.Lista));

            return lRequests;
        }

        #endregion

        #region PUSH_UNITS12
        public List<DlmsRequestData> CommandPushUniTs12(string param, bool utcTime = false)
        {
            //1;7200;48;3,8,06,00;,,09,00;,,15,00;,,18,00

            PreProtected_CF10 CF10;
            int PushNumber;
            byte? CF;

            CreatePushParameters(param, out PushNumber, out CF10, out CF, utcTime);
            return CreatePushRequest(PushNumber, CF10, CF);
        }

        public virtual List<DlmsRequestData> CreatePushRequest(int PushNumber, PreProtected_CF10 CF10, ushort? CF)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder parametersList;

            // Push Scheduler x
            DlmsObjectId OBIS = GetOBISPushScheduler(PushNumber);
            DlmsDateTime[] SchedulerExecutionTime = new DlmsDateTime[] { CF10.Scheduler1ExecutionTime1, CF10.Scheduler1ExecutionTime2, CF10.Scheduler1ExecutionTime3, CF10.Scheduler1ExecutionTime4 };
            parametersList = composePushSchedulerList(SchedulerExecutionTime);
            lRequests.Add(new DlmsSetRequestData(OBIS, DlmsAttributeId.Attr4, parametersList.Lista));

            //Push Setup x (0-x:25.9.0.255)  classe 40  
            OBIS = GetOBISPushSetup(PushNumber);
            CreateCF(lRequests, CF, OBIS);

            //randomisation_start_interval
            parametersList = new DataParametersBuilder();
            parametersList.AddLongUnsigned(CF10.Setup1RandomisationStartInterval);
            lRequests.Add(new DlmsSetRequestData(OBIS, DlmsAttributeId.Attr5, parametersList.Lista));

            return lRequests;
        }

        protected virtual void CreateCF(List<DlmsRequestData> lRequests, ushort? CF, DlmsObjectId OBIS)
        {
            if (CF != null)
            {
                DataParametersBuilder parametersList;
                parametersList = composePushObjectList((ushort)CF);
                lRequests.Add(new DlmsSetRequestData(OBIS, DlmsAttributeId.Attr2, parametersList.Lista));
            }
        }

        #endregion PUSH_UNITS12


        public List<DlmsRequestData> CommandPressureThresholds(string LowLowTh, string LowTh, string HighTh, string HighHighTh)
        {
            //Il comando, per ora, è implementato solo sui FIORENTINI_SSM_ICON250_LTE
            //I valori sono in mPSIg (1000 mpsig = 1 psig)
            Int32 LowLow = int.Parse(LowLowTh, System.Globalization.CultureInfo.InvariantCulture);
            Int32 Low = int.Parse(LowTh, System.Globalization.CultureInfo.InvariantCulture);
            Int32 High = int.Parse(HighTh, System.Globalization.CultureInfo.InvariantCulture);
            Int32 HighHigh = int.Parse(HighHighTh, System.Globalization.CultureInfo.InvariantCulture);

            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.OpenStructure();
            dpb.AddDoubleLong(LowLow);
            dpb.AddDoubleLong(Low);
            dpb.AddDoubleLong(High);
            dpb.AddDoubleLong(HighHigh);
            dpb.CloseStructure();
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.Pressure_Thresholds, DlmsAttributeId.Attr2, dpb.Lista));

            return lRequests;
        }

        protected override List<DlmsRequestData> CommandResetDiagnostic()
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddInteger(0);
            DlmsRequestData tmp = new DlmsActionRequestData(DlmsObjectId.Diagnostic_longformat, DlmsMethodId.Method1, dpb.Lista);
            lRequests.Add(tmp);
            return lRequests;
        }



        /// <summary>
        /// Interpretazione dei parametri inviati dall'MDM
        /// </summary>
        /// <param name="param">Stringa contenete i parametri inviati dall'MDM</param>
        /// <param name="PushNumber">Il numero del PushScheduler e PushSetup</param>
        /// <param name="CF10">Struttura di appoggio dei dati ricavati dal comando</param>
        /// <param name="CF">Compact frame che si vuole venga spedita con questo push </param>
        public void CreatePushParameters(string param, out int PushNumber, out PreProtected_CF10 CF10, out byte? CF, bool utcTime = false)
        {
            string[] Par = param.Split(';');
            string pushnumber = Par[0];
            string random = Par[1];
            string cf = Par[2];

            // In CF10 riempio sempre solo la prima struttura
            //Par[1]-> primo scheduler (obbligatorio)
            //Par[2-4]-> scheduler 2-4 (possono esserci come no)
            CF10 = BuildScheduler(ConvertDateTime(Par.Skip(3), utcTime));

            CF = ValidByte(cf, "CF number");

            PushNumber = ValidInt(pushnumber, 1, 4, "Push number");
            CF10.Setup1RandomisationStartInterval = ValidUshort(random, "random") ?? 0;  // Non è detto che 0 sia un valore valido per tutti i meter
        }

        /// <summary>
        /// Stabilisce se una CF è valida per essere spedita dal dispositivo
        /// </summary>
        /// <param name="cF">Numero della CF che si vuole inserire</param>
        /// <returns></returns>
        protected virtual bool IsValidCF(byte? cF)
        {
            return true;
        }

        protected virtual IEnumerable<DlmsDateTime> ConvertDateTime(IEnumerable<string> Par, bool useUtcTime)
        {
            return Par.Select(t => CreateDlmsDateTime(t, useUtcTime));
        }

        protected virtual PreProtected_CF10 BuildScheduler(IEnumerable<DlmsDateTime> ddti)
        {
            PreProtected_CF10 result = new PreProtected_CF10();
            DlmsDateTime[] ddt = ddti.ToArray();
            for (int i = 0; i < ddt.Length && i < 4; i++)
            {
                PropertyInfo PI = result.GetType().GetProperty($"Scheduler1ExecutionTime{i + 1}");
                PI.SetValue(result, ddt[i]);
            }
            return result;
        }

        public byte? ValidByte(string s, string ErrorMessage)
        {
            if (string.IsNullOrEmpty(s))
                return null;
            if (byte.TryParse(s, out byte cf))
                return cf;
            throw new ArgumentException($"Invalid value for {ErrorMessage}");
        }

        private ushort? ValidUshort(string s, string ErrorMessage)
        {
            if (string.IsNullOrEmpty(s))
                return null;
            if (ushort.TryParse(s, out ushort cf))
                return cf;
            throw new ArgumentException($"Invalid value for {ErrorMessage}");
        }

        public DlmsObjectId GetOBISPushScheduler(int PushNum)
        {
            switch (PushNum)
            {
                case 1:
                    return DlmsObjectId.PushScheduler1;
                case 2:
                    return DlmsObjectId.PushScheduler2;
                case 3:
                    return DlmsObjectId.PushScheduler3;
                case 4:
                    return DlmsObjectId.PushScheduler4;
                default:
                    throw new ArgumentException("Invalid value for Push number");
            }
        }

        public DlmsObjectId GetOBISPushSetup(int PushNum)
        {
            switch (PushNum)
            {
                case 1:
                    return DlmsObjectId.PushSetup1;
                case 2:
                    return DlmsObjectId.PushSetup2;
                case 3:
                    return DlmsObjectId.PushSetup3;
                case 4:
                    return DlmsObjectId.PushSetup4;
                default:
                    throw new ArgumentException("Invalid value for Push Setup number");
            }
        }

        public virtual DlmsDateTime CreateDlmsDateTime(string date, bool utcTime)
        {
            DlmsDateTime dt = new DlmsDateTime();
            string[] s = date.Split(',');
            if (s.Length != 4)
                throw new ArgumentException("Invalid number of parameters");

            dt.day = ValidInt(s[0], 1, 31, "day");
            dt.dayofweek = DayOfWeek(s[1], utcTime);
            UpdateDays(dt);
            dt.hour = ValidInt(s[2], 0, 23, "hour");
            dt.minute = ValidInt(s[3], 0, 59, "minute");
            dt.second = 0;
            dt.hundredths = 0;   //Da blue book: The two octet-strings contain time and date, in this order; time and date are formatted as specified in 4.1.6.1. Hundredths of seconds shall be zero.
            return dt;
        }

        protected virtual void UpdateDays(DlmsDateTime dt)
        {
        }

        /// <summary>
        /// I limiti min e max sono compresi
        /// </summary>
        /// <param name="Value"></param>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        private int ValidInt(string value, int min, int max, string errorMessage)
        {
            // Return special value for empty strings
            if (string.IsNullOrEmpty(value))
                return 0xFF;

            // Try to parse the value and validate range in one go
            if (!int.TryParse(value, out int result) || result < min || result > max)
                throw new ArgumentException($"Invalid value for {errorMessage}");

            return result;
        }

        private int DayOfWeek(string p, bool utcTime)
        {
            if (string.IsNullOrEmpty(p))
            {
                return 0xFF;
            }

            int n;
            if (!int.TryParse(p, out n))
                throw new ArgumentException("Invalid value for day of week");

            return MapDayOfWeek(n, utcTime);
        }

        public virtual int MapDayOfWeek(int n, bool utcTime)
        {
            if (n > 0 && n < 8)
                return n;
            switch (n)
            {
                case 8:
                    return utcTime ? 0xD9 : 0xD8;  //Ogni “dayOfMonth” giorni dall’inizio del mese
                case 9:
                    return 0xD7;  //Come 0xD8, ma a partire dal secondo giorno del mese
                case 10:
                    return 0xD6;  //Come 0xD8, ma a partire dal terzo giorno del mese
                case 11:
                    return utcTime ? 0xDD : 0xDC;  //Alla fine del periodo di fatturazione
                case 12:
                    return utcTime ? 0xDF : 0xDE; //Periodo di Intercorrenza ovvero da cinque giorni prima a cinque giorni dopo la chiusura di un periodo di fatturazione.
                default:
                    throw new ArgumentException("Invalid value for day of week");
            }
        }

        protected virtual DataParametersBuilder composePushSchedulerList(DlmsDateTime[] SchedulerExecutionTime)
        {
            DataParametersBuilder parametersList = new DataParametersBuilder();
            parametersList.OpenArray();
            // Attenzione che possono esserci Wildcards
            foreach (DlmsDateTime ExecutionTime in SchedulerExecutionTime.Where(t => t != null))
            {
                parametersList.OpenStructure();
                parametersList.AddOctetString(ExecutionTime.AsValueForTimeType);
                parametersList.AddOctetString(ExecutionTime.AsValueForDateType);
                parametersList.CloseStructure();
            }

            parametersList.CloseArray();
            return parametersList;
        }

        public virtual DataParametersBuilder composePushObjectList(ushort CF_Number)
        {
            //Attenzione, non c'è un controllo sulla CF scelta, c'è solo sul fatto se sia o meno un numero.

            byte[] OBIS = GetOBIS(CF_Number);
            DataParametersBuilder parametersList = new DataParametersBuilder();
            parametersList.OpenArray();
            parametersList.OpenStructure();

            parametersList.AddLongUnsigned(0x3E);       //Class_id 62
            parametersList.AddOctetString(OBIS);        //OBIS CF
            parametersList.AddInteger(0x02);            //Attribute
            parametersList.AddLongUnsigned(0x0000);     //0x0000 = identifies the whole attribute;

            parametersList.CloseStructure();
            parametersList.CloseArray();

            return parametersList;
        }

        public virtual byte[] GetOBIS(ushort CF_Number)
        {
            // (es CF17 0-0:66.0.17.255)
            return new byte[] { 0x00, 0x00, 0x42, 0x00, (byte)CF_Number, 0xFF };
        }

        #endregion
    }
}
