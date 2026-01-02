using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsElsterDataManagerTnv;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsElsterStrategyTnv : DlmsBaseStrategyTnv
    {
        public ElsterDlmsDeviceType ElsterDeviceType { get; set; }

        bool EndSession = true;

        public DlmsElsterStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;

            ElsterDeviceType = ((DlmsElsterProtocolTnv)protocol).ElsterDeviceType;
            LoggerManager.Debug($"elsterDeviceType = {ElsterDeviceType} ");
            BaseDataMan = new DlmsElsterDataManagerTnv(ElsterDeviceType, anagrafica.VF, anagrafica.OFGC, remoteZoneCode, deviceZoneCode);

            if (ElsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
            {
                BaseDataMan.EventsInfoMapper = EventInfoMapper;
            }

            dlmsProtocolTnv.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(15);
            available_valve_scheduler = false;
            blockRequestHelper = new DlmsBlockRequestHelperTnv(anagrafica, (DlmsDataManagerTnv)BaseDataMan, LOAD_TODAY_UNCOMPLETE_TRACES);
            ForceAskStatusValve = true;
            GetDlmsFullObjectForActualDevice = GetDlmsFullObjectElster; //Per ora lo metto unico. Spero di non dover differenziare tra i vari modelli
        }


        /// <summary>
        /// Recupera informazioni sull'oggetto DLMS cercando prima tra le proprietà specifiche dei due device Elster e poi, se non trovate, tra quelle di default
        /// </summary>
        /// <param name="oId">Identificatore dell'oggetto DLMS</param>
        /// <returns>Oggetto che contiene le proprietà dell'OBIS code richiesto</returns>
        public DlmsFullObject GetDlmsFullObjectElster(DlmsObjectId oId)
        {
            DlmsObjectProperties objProp = DlmsObjectInfoElsterTnv.GetInfo(oId, ElsterDeviceType);   //Per ora lo metto unico. Spero di non dover differenziare tra i vari modelli
            if (objProp != null)
            {
                return new DlmsFullObject(oId, objProp);
            }
            return base.GetDlmsFullObject_Default(oId);
        }


        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.GasMeter);
            try
            {
                PrepareStartingInfo(communicationMode, sr);

                UInt16 ProfileProprietaryELSTER = 0x29;
                executeResult = dlmsProtocolTnv.AssociationWithSecurityLevelHigh(anagrafica, ProfileProprietaryELSTER, 0x0010, 0x1747);

                if (executeResult != MeterCommunicationResult.OK_OK)//Perchè sovrascrivo solo se != OK?
                {
                    sr.CommunicationResult = executeResult;
                    return sr;
                }

                enrollmentStatus = ElsterDeviceType == ElsterDlmsDeviceType.EK280 ? EnrollmentStatus.ENROLLMENT_NOT_NECESSARY : MeterEnrollment();

                //Continuo la strategia solo se tutto l'arruolamento non era necessario o è andato bene
                switch (enrollmentStatus)
                {
                    case EnrollmentStatus.COMPLETE_ENROLLMENT:
                    case EnrollmentStatus.ENROLLMENT_NOT_NECESSARY:
                        break;
                    case EnrollmentStatus.MINIMAL_ENROLLMENT:
                        SendCommands(sr, new ElsterDlmsCommandsFromMdmTnv(this));
                        EndSession = false;
                        return sr;
                    default:
                        EndSession = false;
                        return sr;
                }

                bool someDataCollected = false;

                //Rivedere
                //Questo usa la definizione base in dlmsBaseStrategy. Vedere se va bene cosi o occorre ridefinire la AskForPeriodicData per fargli mantenere
                //il vecchio comportamento. Ricontrollare quale è la via più corretta

                AskForPeriodicData(sr, ref someDataCollected);

                someDataCollected |= AskDbases(sr);

                #region Adjust Clock and TMZ

                ClockHandler.AdjustPolicy adjust_policy = CanSendSetClock(sr) ? ClockHandler.AdjustPolicy.IfNeededLimited : ClockHandler.AdjustPolicy.Never;
                GestoreClock = new ClockHandlerDateTimeTnv(this);
                GestoreClock.AdjustClock(sr, adjust_policy, true);

                #endregion

                AskEventLogs(sr);

                someDataCollected |= SendCommands(sr, new ElsterDlmsCommandsFromMdmTnv(this));
            }
            //Vedere se è necessario aggiungere un doppio catch per intercettare l'interruzione del thread come in Itron 
            catch (Exception ex)
            {
                LoggerManager.Error("Errore: " + ex.Message + Environment.NewLine + ex.StackTrace, ex);
                executeResult = MeterCommunicationResult.NOK_HostNotResponding;
            }
            finally
            {
                //do nothing
            }

            sr.CommunicationResult = executeResult;
            return sr;
        }

        public override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {
            switch (Grandezza)
            {
                case OutType.Tot_Vb_g:
                    return 0;
                case OutType.Tot_Vme_g:
                    return 1;
                case OutType.Qbc_max_g:  //(ELSTER_THEMISPLUS)
                    return 2;
                case OutType.Tot_Vb_h: //(ELSTER_EK280) 
                    return 3;
                case OutType.Tot_Vm_h: //(ELSTER_EK280) 
                    return 4;
                case OutType.P_h: //(ELSTER_EK280) 
                    return 5;
                case OutType.T_h: //(ELSTER_EK280) 
                    return 6;
                default:
                    return -1;
            }
        }

        #region Enrollment

        public const byte NORMAL_MODE = 1;
        public const byte MAINTENANCE_MODE = 2;
        public const byte NON_CONFIGURED_MODE = 3;
        public const byte FROM_NOT_CONFIGURED_TO_NORMAL = 1;
        private EnrollmentStatus enrollmentStatus;

        private enum EnrollmentStatus
        {
            ENROLLMENT_NOT_NECESSARY,
            NOT_ENROLLED,
            MINIMAL_ENROLLMENT,
            COMPLETE_ENROLLMENT,
            ENROLLMENT_ERROR
        }

        private EnrollmentStatus MeterEnrollment()
        {
            //Se lo stato del meter è non configurato devo procedere con l'arruolamento.
            EnrollmentStatus retVal = EnrollmentConditionCheck();
            LoggerManager.Debug($"PDR: {anagrafica.IDTLT} Arruolamento: EnrollmentConditionCheck ha restituito {retVal}");

            if (retVal != EnrollmentStatus.NOT_ENROLLED)
            {
                return retVal;
            }

            //Verifico che sia stato fatto l'arruolamento minimo
            retVal = MinimalEnrollmentCheck();
            LoggerManager.Debug($"PDR: {anagrafica.IDTLT} Arruolamento: MinimalEnrollmentCheck ha restituito {retVal}");
            if (retVal == EnrollmentStatus.NOT_ENROLLED)
            {
                //Devo fare il minimal enrollment e poi uscire
                if (!MinimalEnrollment())
                {
                    LoggerManager.Error($"PDR: {anagrafica.IDTLT} Arruolamento: fallita la configurazione minima");
                    retVal = EnrollmentStatus.ENROLLMENT_ERROR;
                    return retVal;
                }
                retVal = EnrollmentStatus.MINIMAL_ENROLLMENT;
                LoggerManager.Debug($"PDR: {anagrafica.IDTLT} Arruolamento: andata a buon fine la configurazione minima: nuovo stato: {retVal}");
            }
            else if (retVal == EnrollmentStatus.MINIMAL_ENROLLMENT)
            {
                //Devo fare il set di PDR e cambio di stato ed eseguire la strategia.
                //Adesso devo verificare se conosco il PDR
                if (anagrafica.USERCODE != anagrafica.IDTLT)
                {
                    //conosco il PDR lo imposto sul meter
                    if (!CompleteEnrollment())
                    {
                        LoggerManager.Error($"PDR: {anagrafica.IDTLT} Arruolamento: fallita la configurazione totale");
                        retVal = EnrollmentStatus.ENROLLMENT_ERROR;
                        return retVal;
                    }
                    retVal = EnrollmentStatus.COMPLETE_ENROLLMENT;
                    LoggerManager.Debug($"PDR: {anagrafica.IDTLT} Arruolamento: andata a buon fine la configurazione completa: nuovo stato {retVal}");
                }
            }
            else
            {
                //Caso di errore: esco e termino la strategia
                LoggerManager.Debug($"PDR: {anagrafica.IDTLT} Arruolamento: terminato con stato {retVal}");
                return retVal;
            }
            return retVal;
        }

        private EnrollmentStatus EnrollmentConditionCheck()
        {
            EnrollmentStatus Status = EnrollmentStatus.ENROLLMENT_NOT_NECESSARY;
            //Se la DTUPP è nulla o non configurata allora non ho mai comunicato col meter prima d'ora.
            //chiedo lo stato al meter
            if ((anagrafica.DTUPP == DateTime.MinValue) || (anagrafica.DTUPP.Date < anagrafica.DTI.Date))
            {
                //chiedo lo stato al meter
                if (!AskValue(DlmsObjectId.GasDeviceStatus, DlmsAttributeId.Attr2, out object obj))
                {
                    executeResult = MeterCommunicationResult.NOK_MalformedPacket;
                    Status = EnrollmentStatus.ENROLLMENT_ERROR;
                    return Status;
                }

                byte statusByte = (byte)obj;
                if (statusByte == NON_CONFIGURED_MODE)
                {
                    Status = EnrollmentStatus.NOT_ENROLLED;
                    return Status;
                }
            }
            return Status;
        }

        private EnrollmentStatus MinimalEnrollmentCheck()
        {
            object obj;
            if (!AskValue(DlmsObjectId.CustomConfigThemis, DlmsAttributeId.Attr17, out obj))
            {
                executeResult = MeterCommunicationResult.NOK_MalformedPacket;
                return EnrollmentStatus.ENROLLMENT_ERROR;
            }
            UInt32 callingPeriod = (UInt32)obj;

            if (callingPeriod == CALLING_PERIOD_24_HOURS)
            {
                //Sono già a posto non faccio niente
                return EnrollmentStatus.MINIMAL_ENROLLMENT;
            }
            return EnrollmentStatus.NOT_ENROLLED;
        }

        private bool MinimalEnrollment()
        {
            //Prima di tutto metto a 10 l'attributo 17 dell'obis 0.128.96.101.255, ossia 0x008060C265FF
            //Questo imposta un periodo di chiamata pari a 24 ore
            if (!DailyCallEnable())
            {
                return false;
            }

            //Metto a 3 l'attributo 4 dell'obis 0.128.96.102.255, ossia 0x008060C265FF
            //Questo fa ripartire lo scheduler
            if (!SchedulerRestart())
            {
                return false;
            }

            return true;
        }

        private bool CompleteEnrollment()
        {
            //Imposto il PDR così come preso dalla anagrafica
            if (!SetPdr())
            {
                return false;
            }

            //Imposto lo stato configurato
            if (!SetConfiguredStatus())
            {
                return false;
            }

            return true;
        }

        private const uint CALLING_PERIOD_24_HOURS = 10;
        private const UInt16 SCHEDULER_RESTART = 3;

        private bool DailyCallEnable()
        {
            //Non sarebbe necessario usare il DataParametersBuilder perchè non ci sono strutture o array
            DataParametersBuilder paramListBuilder = new DataParametersBuilder();
            paramListBuilder.AddDoubleLongUnsigned(CALLING_PERIOD_24_HOURS);
            DlmsResult result = SendSetRequest(DlmsObjectId.CustomConfigThemis, DlmsAttributeId.Attr17, paramListBuilder.Lista);
            if (result != DlmsResult.Success)
            {
                return false;
            }
            return true;
        }

        private bool SchedulerRestart()
        {
            //Non sarebbe necessario usare il DataParametersBuilder perchè non ci sono strutture o array
            DataParametersBuilder paramListBuilder = new DataParametersBuilder();
            paramListBuilder.AddLongUnsigned(SCHEDULER_RESTART);
            DlmsResult result = SendSetRequest(DlmsObjectId.CustomConfigThemis2, DlmsAttributeId.Attr4, paramListBuilder.Lista);
            if (result != DlmsResult.Success)
            {
                return false;
            }
            return true;
        }

        private bool SetPdr()
        {
            //Imposto il PDR così come preso dalla anagrafica
            DataParametersBuilder paramListBuilder = new DataParametersBuilder();
            paramListBuilder.AddVisibleString(anagrafica.USERCODE);
            DlmsResult result = SendSetRequest(DlmsObjectId.Pdr, DlmsAttributeId.Attr2, paramListBuilder.Lista);
            if (result != DlmsResult.Success)
            {
                return false;
            }
            return true;
        }

        private bool SetConfiguredStatus()
        {
            //Imposto lo stato configurato
            DataParametersBuilder paramBuilder = new DataParametersBuilder();
            paramBuilder.AddLongUnsigned(FROM_NOT_CONFIGURED_TO_NORMAL);
            DlmsReceivedData ReceivedData = MethodInvoke(DlmsObjectId.GlobalScript, DlmsMethodId.Method1, paramBuilder.Lista);
            if (ReceivedData.DlmsResult != DlmsResult.Success)
            {
                return false;
            }
            return true;
        }

        #endregion Enrollment

        public override void End()
        {
            if (EndSession)
            {
                base.End();
            }
        }

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            try
            {
                if (executeResult == MeterCommunicationResult.OK_OK)
                {
                    if (ElsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
                    {
                        List<(DlmsObjectId id, DlmsAttributeId attr)> Requests = new List<(DlmsObjectId id, DlmsAttributeId attr)>
                        {
                            (DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2),
                            (DlmsObjectId.Diagnostic_shortformat, DlmsAttributeId.Attr2),
                            (DlmsObjectId.BatteryResidual, DlmsAttributeId.Attr2),
                            (DlmsObjectId.BatteryVoltage, DlmsAttributeId.Attr2),
                            (DlmsObjectId.ModemBatteryRemainThemis, DlmsAttributeId.Attr2),
                            (DlmsObjectId.ModemBatteryVoltageThemis, DlmsAttributeId.Attr2),
                            (DlmsObjectId.RSSIThemis, DlmsAttributeId.Attr2),
                            (DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr2),
                            (DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr3)
                        };
                        MultipleRequestLoad(Requests, sr);
                    }
                    else
                    {
                        //negli EK280 devo chiedere un solo valore: inutile usare la lista
                        LoadValue(sr, DlmsObjectId.BatteryResidual, DlmsAttributeId.Attr2);
                    }
                }
                else
                {
                    LoggerManager.Warn($"ID {sr.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo");
                }
            }
            finally
            {
                //do nothing
            }
        }


        protected override void AskForMeterConfigurationParameters(IStrategyResult sr, ref bool bResultFilled)
        {
            if (enrollmentStatus == EnrollmentStatus.MINIMAL_ENROLLMENT)
            {
                LoggerManager.Info($"ID {sr.IDTLT} - Stato di minimal enrollment: non chiedo la configurazione");
                return;
            }
            try
            {
                if (executeResult != MeterCommunicationResult.OK_OK)
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} - Skipping procedure for communication error {executeResult}");
                    return;
                }
                // AskValue di: WakeUp, RifTelSAC1, RifTelSAC2, Composizione Gas, Ora Inizio Giorno Gas

                #region Composizione gas
                if (ElsterDeviceType == ElsterDlmsDeviceType.EK280)
                {
                    List<(DlmsObjectId id, DlmsAttributeId attr)> Requests = new List<(DlmsObjectId id, DlmsAttributeId attr)>
                    {
                        //DlmsObjectId.AirVolumicmass non è gestito 
                        (DlmsObjectId.CO2, DlmsAttributeId.Attr2),
                        (DlmsObjectId.CurrentZcomputationformula, DlmsAttributeId.Attr2),
                        (DlmsObjectId.Densityofgas_baseconditions, DlmsAttributeId.Attr2),
                        (DlmsObjectId.H2, DlmsAttributeId.Attr2),
                        (DlmsObjectId.N2, DlmsAttributeId.Attr2),
                        (DlmsObjectId.CH4, DlmsAttributeId.Attr2),
                        //DlmsObjectId.CO non è gestito
                        (DlmsObjectId.PCS, DlmsAttributeId.Attr2),
                        (DlmsObjectId.Relativedensity, DlmsAttributeId.Attr2)
                    };
                    //DlmsObjectId.InputPulseWeight  non è gestito
                    MultipleRequestLoad(Requests, sr);
                }

                LoadValue(sr, DlmsObjectId.Pb_reference, DlmsAttributeId.Attr2);
                LoadValue(sr, DlmsObjectId.Tb_reference, DlmsAttributeId.Attr2);

                #endregion Composizione gas

                #region WakeUp Window
                //DlmsObjectId.ListeningWindow1 non è gestito nè in EK280 nè in themis plus  
                #endregion WakeUp Window

                #region Ora fine giorno gas

                if (ElsterDeviceType == ElsterDlmsDeviceType.EK280)
                {
                    LoadValue(sr, DlmsObjectId.ConventionalGasDayStart, DlmsAttributeId.Attr2);
                }

                //TODO: rimuovere commento se si vuole forzare il cambio di ora in caso OraInizioGiornoGas != 6
                //if (sr.CurrentDeviceConfiguration.OraInizioGiornoGas != _DataManager.BaseTime.OFG.Hours)
                //{
                //    SendSetRequest(sr.IDTLT, DlmsObjectId.Conventionalhourgasday, DlmsAttributeId.Attr2, "06");
                //}
                #endregion Ora fine giorno gas

                #region Pdr
                LoadValue(sr, DlmsObjectId.Pdr, DlmsAttributeId.Attr2);
                #endregion Pdr
            }
            finally
            {
                //Do nothing
            }
        }

        public bool CanSendSetClock(IStrategyResult sr)
        {
            //Devo gestire il comportamento diverso delle diverse versioni firmware
            string CurrentVF = string.IsNullOrEmpty(sr.MeterInfo.VF) ? anagrafica.VF : sr.MeterInfo.VF;
            if (!string.IsNullOrEmpty(CurrentVF))
            {
                DeviceFirmwareVersion = new DeviceFirmwareVersion(0, CurrentVF);
                if (DeviceFirmwareVersion.IsAtLeast(1, 21, 87))
                {
                    return true;
                }
            }
            string logString = string.IsNullOrEmpty(CurrentVF) ?
               string.Format($"ID {anagrafica.IDTLT} - Unknown firmware version, don't try clock modification") :
               string.Format($"ID {anagrafica.IDTLT} - Current firmware version {CurrentVF} doesn't support clock modification");
            LoggerManager.Warn(logString);
            return false;
        }

        //Workaround bruttissimo per evitare che nei themis plus si perdano i totalizzatori dei giorni in cui il misuratore non comunica
        protected override bool IsMeasurePresent(OutType otGrandezza, DateTime date)
        {
            return anagrafica.Parameters.IsMeasurePresent(otGrandezza, date.AddDays(1));
        }

        //Il metodo base è stato modificato. è stato tolto il controllo.
        //In realtà in Gallus ed in Elster i controllo è necessario. 
        //Ci sono due override identici in due classi diverse.
        public override bool EnableImageTransferProcedure()
        {
            if (!AskValue(DlmsObjectId.Imagetransfer, DlmsAttributeId.Attr5, out object oResult))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Image transfer not received Attr5");
                return false;
            }
            bool isImageTransferEnabled = (bool)oResult;
            if (!isImageTransferEnabled)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Image transfer not enabled");
                if (SendValue(DlmsObjectId.Imagetransfer, DlmsAttributeId.Attr5, true) != DlmsResult.Success)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Image transfer abilitation failed");
                    return false;
                }
            }
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Image transfer enabled");
            return true;
        }

        //Il metodo della classe base disabilita e riabilita il download del firmware mettendo prima a false e poi a true
        //l'attributo 5 dell'oggetto image transfer. Ma quando si tenta di abilitare il download mettendo a true 
        //l'attributo 5  dell'oggetto image transfer il Themis risponde con "Object undefined".
        protected override void ResetDownload()
        {
            //do nothing
        }
    }

    public static class DlmsObjectInfoElsterTnv
    {
        private static Dictionary<DlmsObjectId, DlmsObjectProperties> _objectsPropertiesEK280 = new Dictionary<DlmsObjectId, DlmsObjectProperties>();
        private static Dictionary<DlmsObjectId, DlmsObjectProperties> _objectsPropertiesThemis = new Dictionary<DlmsObjectId, DlmsObjectProperties>();

        static DlmsObjectInfoElsterTnv()
        {
            //Inizializzo array di tipo per l'EK280
            //---------------------------------------------------------------  C L A S S E  3  -------------------------------------
            _objectsPropertiesEK280.Add(DlmsObjectId.CO2, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned }));
            _objectsPropertiesEK280.Add(DlmsObjectId.Densityofgas_baseconditions, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned }));
            _objectsPropertiesEK280.Add(DlmsObjectId.H2, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned }));
            _objectsPropertiesEK280.Add(DlmsObjectId.N2, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned }));
            _objectsPropertiesEK280.Add(DlmsObjectId.CH4, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned }));
            _objectsPropertiesEK280.Add(DlmsObjectId.CO, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned }));
            _objectsPropertiesEK280.Add(DlmsObjectId.PCS, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned }));
            _objectsPropertiesEK280.Add(DlmsObjectId.Relativedensity, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned }));
            _objectsPropertiesEK280.Add(DlmsObjectId.Pb_reference, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.Float32 }));
            _objectsPropertiesEK280.Add(DlmsObjectId.Tb_reference, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned }));
            _objectsPropertiesEK280.Add(DlmsObjectId.ConventionalGasDayStart, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.OctetString }));
            _objectsPropertiesEK280.Add(DlmsObjectId.BatteryResidual, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned }));



            //Inizializzo array di tipo per il Themis Plus
            //---------------------------------------------------------------  C L A S S E  1  -------------------------------------
            _objectsPropertiesThemis.Add(DlmsObjectId.Pdr, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.VisibleString }));
            _objectsPropertiesThemis.Add(DlmsObjectId.Firmware_version, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.VisibleString }));
            //---------------------------------------------------------------  C L A S S E  3  -------------------------------------
            _objectsPropertiesThemis.Add(DlmsObjectId.Pb_reference, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned }));
            _objectsPropertiesThemis.Add(DlmsObjectId.Tb_reference, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.Long }));
            _objectsPropertiesThemis.Add(DlmsObjectId.BatteryResidual, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned }));
            //---------------------------------------------------------------  C L A S S E  9138  ------------------------------------
            _objectsPropertiesThemis.Add(DlmsObjectId.CustomConfigThemis, new DlmsObjectProperties(DlmsClass.C23B2, new
                DlmsDataType[] { DlmsDataType.VisibleString, DlmsDataType.LongUnsigned, DlmsDataType.DontCare, DlmsDataType.DontCare, DlmsDataType.DontCare, DlmsDataType.DontCare,
                DlmsDataType.DontCare, DlmsDataType.DontCare, DlmsDataType.DontCare, DlmsDataType.DontCare, DlmsDataType.DontCare, DlmsDataType.DontCare, DlmsDataType.DontCare,
                DlmsDataType.DontCare, DlmsDataType.DontCare, DlmsDataType.DoubleLongUnsigned }));
            //---------------------------------------------------------------  C L A S S E  9139  ------------------------------------
            _objectsPropertiesThemis.Add(DlmsObjectId.CustomConfigThemis2, new DlmsObjectProperties(DlmsClass.C23B3, new DlmsDataType[] { DlmsDataType.DontCare, DlmsDataType.DontCare, DlmsDataType.LongUnsigned }));

        }


        public static DlmsObjectProperties GetInfo(DlmsObjectId objId, ElsterDlmsDeviceType elsterDeviceType)
        {
            DlmsObjectProperties retVal = null;

            if (elsterDeviceType == ElsterDlmsDeviceType.EK280)
            {
                _objectsPropertiesEK280.TryGetValue(objId, out retVal);
            }
            if (elsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
            {
                _objectsPropertiesThemis.TryGetValue(objId, out retVal);
            }
            return retVal;
        }

        public static DlmsDataType GetValueDataType(DlmsObjectId objectId, DlmsAttributeId attributeId, ElsterDlmsDeviceType elsterDeviceType)
        {
            DlmsObjectProperties objProps = GetInfo(objectId, elsterDeviceType);
            if (objProps == null)
                objProps = DlmsObjectInfo_Default.GetInfo(objectId);
            if (objProps == null)
                return DlmsDataType.NullData;
            return objProps.GetAttributeDataType(attributeId);
        }
    }


    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class ElsterDlmsCommandsFromMdmTnv : DLMSCommandsFromMDMTnv
    {
        public ElsterDlmsCommandsFromMdmTnv(DlmsElsterStrategyTnv strategy)
            : base(strategy)
        {
        }

        protected override List<DlmsRequestData> Command_RifTel10(string tipo, string indirizzo, ushort porta)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            if (tipo == "GPRS")
            {
                string newIp = StringByteHelper.ByteArrayToString(Encoding.ASCII.GetBytes(indirizzo));

                lRequests.Add(new DlmsElsterSetRequestDataTnv(DlmsObjectId.CustomConfigThemis, DlmsAttributeId.Attr2, newIp, ((DlmsElsterStrategyTnv)currentStrategy).ElsterDeviceType));
                lRequests.Add(new DlmsElsterSetRequestDataTnv(DlmsObjectId.CustomConfigThemis, DlmsAttributeId.Attr3, porta.ToString("X4"), ((DlmsElsterStrategyTnv)currentStrategy).ElsterDeviceType));

                return lRequests;
            }
            return null;
        }

        protected override List<DlmsRequestData> Command_PDR(string sPDRcode)
        {
            if (sPDRcode.Length != 14)
            {
                ErrorMessage = string.Format($"Bad Format for ID {sPDRcode}, length must be 14, not {sPDRcode.Length}");
                return null;
            }
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            lRequests.Add(new DlmsElsterSetRequestDataTnv(DlmsObjectId.Pdr, DlmsAttributeId.Attr2, StringByteHelper.EncodeAsciiStringAsOctetString(sPDRcode), ElsterDlmsDeviceType.ThemisPlus));
            return lRequests;
        }

        protected override List<DlmsRequestData> Command_WakeUp1(CallingWindow cw)
        {
            return CommandAutoConnect(new CallingWindow[] { cw });
        }

        protected override List<DlmsRequestData> CommandAutoConnect(CallingWindow[] cwArray)
        {
            DataParametersBuilder listaParametri = composeAutoConnectParametersList(cwArray);
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            lRequests.Add(new DlmsElsterSetRequestDataTnv(DlmsObjectId.AutoConnect, DlmsAttributeId.Attr5, listaParametri.Lista, ElsterDlmsDeviceType.ThemisPlus));
            return lRequests;
        }


        protected override List<DlmsRequestData> CommandApn(string apn, string apnUsername, string apnPassword)
        {
            //Se non forzassi a stringa vuota eventuali parametri null, dopo il controllo sulle condizioni
            //inconsistenti potrei trovare il caso in cui apn è stringa vuota, userName è null e password è stringa vuota.
            //Questa condizione non verrebbe bloccata dai controlli sottostanti ma sarebbe comunque inconsistente per il comando
            //Forzando a stringa vuota eventuali parametri null facilito i controlli.

            if (apn == null)
                apn = string.Empty;

            if (apnUsername == null)
                apnUsername = string.Empty;

            if (apnPassword == null)
                apnPassword = string.Empty;

            //Ammetto il caso di APN vuoto solo se sono vuoti anche username e password. 
            //Potrebbe servire per sbiancare cancellare l'APN corrente.
            if (string.IsNullOrEmpty(apn) && ((!string.IsNullOrEmpty(apnUsername)) || (!string.IsNullOrEmpty(apnPassword))))
            {
                throw new ArgumentException("Invalid parameters for APN comand");
            }

            //Non può essere lo username vuoto e la password popolata. 
            if (string.IsNullOrEmpty(apnUsername) && (!string.IsNullOrEmpty(apnPassword)))
            {
                throw new ArgumentException("Invalid parameters for APN comand");
            }

            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();

            //Richiesta per set attributo 2: APN
            DataParametersBuilder dataParameter = new DataParametersBuilder();
            dataParameter.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(apn));
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.GPRS_Setup, DlmsAttributeId.Attr2, dataParameter.Lista));

            //Sovrascrivo sempre username e password. Anche se sono vuoti. 
            //Vengono sempre applicati tutti e tre i parametri del comando. 
            //Non è possibile aggiornare solo l'apn senza cambiare username e password.
            //Del resto non avrebbe nemmeno molto senso.
            DlmsAttributeId userNameAttrID = DlmsAttributeId.Attr30;
            DlmsAttributeId passwordAttrID = DlmsAttributeId.Attr31;

            //Scrivo lo username
            dataParameter = new DataParametersBuilder();
            if (((DlmsElsterStrategyTnv)currentStrategy).ElsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
            {
                //Attenzione!! il Themis plus non vuole lo user name dell'APN vuoto ma vuole un asterisco
                if (apnUsername == string.Empty)
                    apnUsername = "*";
                dataParameter.AddVisibleString(apnUsername);
            }
            else
            {
                userNameAttrID = DlmsAttributeId.AttrMinus5;
                dataParameter.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(apnUsername));
            }
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.GPRS_Setup, userNameAttrID, dataParameter.Lista));


            //Scrivo la password
            dataParameter = new DataParametersBuilder();
            if (((DlmsElsterStrategyTnv)currentStrategy).ElsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
            {
                //Attenzione!! il Themis plus non vuole la password dell'APN vuota ma vuole un asterisco
                if (apnPassword == string.Empty)
                    apnPassword = "*";
                dataParameter.AddVisibleString(apnPassword);
            }
            else
            {
                passwordAttrID = DlmsAttributeId.AttrMinus6;
                dataParameter.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(apnPassword));
            }
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.GPRS_Setup, passwordAttrID, dataParameter.Lista));

            return lRequests;
        }
    }


    public class DlmsElsterSetRequestDataTnv : DlmsSetRequestDataBase
    {
        public DlmsElsterSetRequestDataTnv(DlmsObjectId objectId, DlmsAttributeId Attr, string value, ElsterDlmsDeviceType elsterDeviceType)
            : base(objectId, Attr, new List<DlmsDataParameter>())
        {
            DlmsDataType dataType = DlmsObjectInfoElsterTnv.GetValueDataType(ObjectId, Attrib, elsterDeviceType);
            if (dataType == DlmsDataType.NullData)
            {
                dataType = DlmsObjectInfo_Default.GetValueDataType(ObjectId, Attrib);
            }
            lParamList.Add(new DlmsDataParameter(dataType, value));
        }

        //Per ora l'unico dispositivo accertato è il ThemisPlus, adeguo quindi il codice per gli altri a quello del ThemisPlus, il parametro elsterDeviceType è di fatto superfluo
        public DlmsElsterSetRequestDataTnv(DlmsObjectId oId, DlmsAttributeId Attr, List<DlmsDataParameter> value, ElsterDlmsDeviceType elsterDeviceType)
            : base(oId, Attr, value) { }
    }
}
