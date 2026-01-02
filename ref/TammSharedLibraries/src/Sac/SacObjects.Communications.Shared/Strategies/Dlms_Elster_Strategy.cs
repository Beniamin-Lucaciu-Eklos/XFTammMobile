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
using static SACObjects.Communications.DataManagers.Dlms_Elster_DataManager;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_Elster_Strategy : DlmsBaseStrategy
    {
        public ElsterDlmsDeviceType elsterDeviceType;
        bool endSession = true;

        public Dlms_Elster_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeSpan ofgSpan = new TimeSpan(anagrafica.OFGC, 0, 0);

            elsterDeviceType = ((DlmsElsterProtocol)protocol).elsterDeviceType;
            LoggerManager.Debug("elsterDeviceType = {0} ", elsterDeviceType);
            BaseDataMan = new Dlms_Elster_DataManager(elsterDeviceType, anagrafica.VF, anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            _Protocol.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(15);
            available_valve_scheduler = false;
            blockRequestHelper = new DlmsBlockRequestHelper(anagrafica, (Dlms_DataManager)BaseDataMan, LOAD_TODAY_UNCOMPLETE_TRACES);
            ForceAskStatusValve = true;
        }


        /// <summary>
        /// Recupera informazioni sull'oggetto DLMS cercando prima tra le proprietà specifiche dei due device Elster e poi, se non trovate, tra quelle di default
        /// </summary>
        /// <param name="oId">Identificatore dell'oggetto DLMS</param>
        /// <returns>Oggetto che contiene le proprietà dell'OBIS code richiesto</returns>
        protected DlmsFullObject GetDlmsFullObject_Elster(DlmsObjectId oId)
        {
            DlmsObjectProperties objProp = DlmsObjectInfo_Elster.GetInfo(oId, elsterDeviceType);   //Per ora lo metto unico. Spero di non dover differenziare tra i vari modelli
            if (objProp != null)
            {
                return new DlmsFullObject(oId, objProp);
            }
            return base.GetDlmsFullObject_Default(oId);
        }


        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            GetDlmsFullObjectForActualDevice = GetDlmsFullObject_Elster; //Per ora lo metto unico. Spero di non dover differenziare tra i vari modelli
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.GasMeter);
            try
            {
                if (!PrepareStartingInfo(communicationMode, sr))
                {
                    sr.CommunicationResult = executeResult;
                    return sr;
                }
                UInt16 ProfileProprietaryELSTER = 0x29;
                executeResult = _Protocol.AssociationWithSecurityLevelHigh(anagrafica, ProfileProprietaryELSTER, 0x0010, 0x1747);

                if (executeResult != MeterCommunicationResult.OK_OK)//Perchè sovrascrivo solo se != OK?
                {
                    sr.CommunicationResult = executeResult;
                    return sr;
                }

                enrollmentStatus = elsterDeviceType == ElsterDlmsDeviceType.EK280 ? EnrollmentStatus.ENROLLMENT_NOT_NECESSARY : meterEnrollment(sr);

                //Continuo la strategia solo se tutto l'arruolamento non era necessario o è andato bene
                switch (enrollmentStatus)
                {
                    case EnrollmentStatus.COMPLETE_ENROLLMENT:
                    case EnrollmentStatus.ENROLLMENT_NOT_NECESSARY:
                        break;
                    case EnrollmentStatus.MINIMAL_ENROLLMENT:
                        SendCommands(sr, new Elster_DLMSCommandsFromMDM(this));
                        endSession = false;
                        return sr;
                    default:
                        endSession = false;
                        return sr;
                }

                bool someDataCollected = false;

                //Rivedere
                //Questo usa la definizione base in dlmsBaseStrategy. Vedere se va bene cosi o occorre ridefinire la AskForPeriodicData per fargli mantenere
                //il vecchio comportamento. Ricontrollare quale è la via più corretta
                AskForPeriodicData(sr, ref someDataCollected);

                someDataCollected |= AskDbases(sr);

                #region Adjust Clock and TMZ

                ClockHandlerDlms.AdjustPolicy adjust_policy = CanSendSetClock(sr) ? ClockHandler.AdjustPolicy.IfNeededLimited : ClockHandler.AdjustPolicy.Never;
                GestoreClock = new ClockHandlerDateTime(this);
                GestoreClock.AdjustClock(sr, adjust_policy, true);

                #endregion

                #region Device Status (diagnostic)

                //string retVal;
                //if (AskValue(sr.IDTLT, DlmsObjectId.AbstractDeviceStatus, DlmsAttributeId.Attr2, out retVal)) // 00000...
                //    Dlms_DataManager.ExtractDeviceStatus(ref sr, retVal);

                #endregion

                AskEventLogs(sr);

                someDataCollected |= SendCommands(sr, new Elster_DLMSCommandsFromMDM(this));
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

            // sr.CommunicationResult has priority over CommunicationResult
            if (executeResult != MeterCommunicationResult.OK_OK) //Perchè sovrascrivo solo se != OK?
            {
                sr.CommunicationResult = executeResult;
            }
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

        private EnrollmentStatus meterEnrollment(IStrategyResult sr)
        {
            EnrollmentStatus retVal = EnrollmentStatus.ENROLLMENT_NOT_NECESSARY;

            //Se lo stato del meter è non configurato devo procedere con l'arruolamento.
            retVal = enrollmentConditionCheck();
            LoggerManager.Debug("PDR: {0} Arruolamento: enrollmentConditionCheck ha restituito {1}", anagrafica.IDTLT, retVal.ToString());

            if (retVal != EnrollmentStatus.NOT_ENROLLED)
            {
                return retVal;
            }

            //Verifico che sia stato fatto l'arruolamento minimo
            retVal = minimalEnrollmentCheck();
            LoggerManager.Debug("PDR: {0} Arruolamento: minimalEnrollmentCheck ha restituito {1}", anagrafica.IDTLT, retVal.ToString());
            if (retVal == EnrollmentStatus.NOT_ENROLLED)
            {
                //Devo fare il minimal enrollment e poi uscire
                if (!minimalEnrollment())
                {
                    LoggerManager.Error("PDR: {0} Arruolamento: fallita la configurazione minima", anagrafica.IDTLT);
                    retVal = EnrollmentStatus.ENROLLMENT_ERROR;
                    return retVal;
                }
                retVal = EnrollmentStatus.MINIMAL_ENROLLMENT;
                LoggerManager.Debug("PDR: {0} Arruolamento: andata a buon fine la configurazione minima: nuovo stato: {1}", anagrafica.IDTLT, retVal.ToString());
            }
            else if (retVal == EnrollmentStatus.MINIMAL_ENROLLMENT)
            {
                //Devo fare il set di PDR e cambio di stato ed eseguire la strategia.
                //Adesso devo verificare se conosco il PDR
                if (anagrafica.USERCODE != anagrafica.IDTLT)
                {
                    //conosco il PDR lo imposto sul meter
                    if (!completeEnrollment())
                    {
                        LoggerManager.Error("PDR: {0} Arruolamento: fallita la configurazione totale", anagrafica.IDTLT);
                        retVal = EnrollmentStatus.ENROLLMENT_ERROR;
                        return retVal;
                    }
                    retVal = EnrollmentStatus.COMPLETE_ENROLLMENT;
                    LoggerManager.Debug("PDR: {0} Arruolamento: andata a buon fine la configurazione completa: nuovo stato {1}", anagrafica.IDTLT, retVal.ToString());
                }
            }
            else
            {
                //Caso di errore: esco e termino la strategia
                LoggerManager.Debug("PDR: {0} Arruolamento: terminato con stato {1}", anagrafica.IDTLT, retVal.ToString());
                return retVal;
            }
            return retVal;
        }

        private EnrollmentStatus enrollmentConditionCheck()
        {
            //Se la DTUPP è nulla o non configurata allora non ho mai comunicato col meter prima d'ora.
            //chiedo lo stato al meter
            if ((anagrafica.DTUPP == null) || (anagrafica.DTUPP == DateTime.MinValue) || (anagrafica.DTUPP.Date < anagrafica.DTI.Date))
            {
                //chiedo lo stato al meter
                object obj;
                if (!AskValue(DlmsObjectId.GasDeviceStatus, DlmsAttributeId.Attr2, out obj))
                {
                    executeResult = MeterCommunicationResult.NOK_MalformedPacket;
                    return EnrollmentStatus.ENROLLMENT_ERROR;
                }

                byte statusByte = (byte)obj;
                if (statusByte == NON_CONFIGURED_MODE)
                {
                    return EnrollmentStatus.NOT_ENROLLED;
                }
            }
            return EnrollmentStatus.ENROLLMENT_NOT_NECESSARY;
        }

        private EnrollmentStatus minimalEnrollmentCheck()
        {
            object obj;
            if (!AskValue(DlmsObjectId.CustomConfigThemis, DlmsAttributeId.Attr17, out obj))
            {
                executeResult = MeterCommunicationResult.NOK_MalformedPacket;
                return EnrollmentStatus.ENROLLMENT_ERROR;
            }
            UInt32 callingPeriod = (UInt32)obj;

            //if (!AskObjectValue(anagrafica.IDTLT, DlmsObjectId.CustomConfigThemis2, DlmsAttributeId.Attr4, out obj))
            //{
            //    executeResult = MeterCommunicationResult.NOK_MalformedPacket;
            //    return EnrollmentStatus.ENROLLMENT_ERROR;
            //}
            //UInt16 scheduler = (UInt16)obj;

            if ((callingPeriod == CALLING_PERIOD_24_HOURS) /*&& (scheduler == SCHEDULER_RESTART)*/)
            {
                //Sono già a posto non faccio niente
                return EnrollmentStatus.MINIMAL_ENROLLMENT;
            }
            return EnrollmentStatus.NOT_ENROLLED;
        }

        private bool minimalEnrollment()
        {
            //Prima di tutto metto a 10 l'attributo 17 dell'obis 0.128.96.101.255, ossia 0x008060C265FF
            //Questo imposta un periodo di chiamata pari a 24 ore
            if (!dailyCallEnable())
            {
                return false;
            }

            //Metto a 3 l'attributo 4 dell'obis 0.128.96.102.255, ossia 0x008060C265FF
            //Questo fa ripartire lo scheduler
            if (!schedulerRestart())
            {
                return false;
            }

            return true;
        }

        private bool completeEnrollment()
        {
            //Imposto il PDR così come preso dalla anagrafica
            if (!setPdr())
            {
                return false;
            }

            //Imposto lo stato configurato
            if (!setConfiguredStatus())
            {
                return false;
            }

            return true;
        }

        private const uint CALLING_PERIOD_24_HOURS = 10;
        private const UInt16 SCHEDULER_RESTART = 3;
        private bool dailyCallEnable()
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

        private bool schedulerRestart()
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

        private bool setPdr()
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

        private bool setConfiguredStatus()
        {
            //Imposto lo stato configurato
            DataParametersBuilder paramBuilder = new DataParametersBuilder();
            paramBuilder.AddLongUnsigned(FROM_NOT_CONFIGURED_TO_NORMAL);
            DlmsResult result = MethodInvoke(DlmsObjectId.GlobalScript, DlmsMethodId.Method1, paramBuilder.Lista);
            if (result != DlmsResult.Success)
            {
                return false;
            }
            return true;
        }

        public override void End()
        {
            if (endSession)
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
                    if (elsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
                    {
                        List<(DlmsObjectId id, DlmsAttributeId attr)> Requests = new List<(DlmsObjectId id, DlmsAttributeId attr)>();
                        Requests.Add((DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2));
                        Requests.Add((DlmsObjectId.Diagnostic_shortformat, DlmsAttributeId.Attr2));
                        Requests.Add((DlmsObjectId.BatteryResidual, DlmsAttributeId.Attr2));
                        Requests.Add((DlmsObjectId.BatteryVoltage, DlmsAttributeId.Attr2));
                        Requests.Add((DlmsObjectId.ModemBatteryRemainThemis, DlmsAttributeId.Attr2));
                        Requests.Add((DlmsObjectId.ModemBatteryVoltageThemis, DlmsAttributeId.Attr2));
                        Requests.Add((DlmsObjectId.RSSIThemis, DlmsAttributeId.Attr2));
                        Requests.Add((DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr2));
                        Requests.Add((DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr3));
                        MultipleRequestLoad(Requests, sr);
                    }
                    else
                    {
                        //negli EK280 devo chiedere un solo valore: inutile usare la lista
                        //GetValue(DlmsObjectId.BatteryResidual, DlmsAttributeId.Attr2, sr);
                        LoadValue(sr, DlmsObjectId.BatteryResidual, DlmsAttributeId.Attr2);
                    }
                }
                else
                {
                    LoggerManager.Warn("ID {0}: Per un errore di tipo {1} non eseguo il metodo.", sr.IDTLT, executeResult);
                }
            }
            finally
            {
                //do nothing
            }
        }


        //TODO: metterne uno generico nalla DlmsBaseStrategy
        protected override void AskForMeterConfigurationParameters(IStrategyResult sr, ref bool bResultFilled)
        {
            if (enrollmentStatus == EnrollmentStatus.MINIMAL_ENROLLMENT)
            {
                LoggerManager.Info("ID {0}: Sono in stato di minimal enrollment: non chiedo la configurazione.", sr.IDTLT);
                return;
            }
            try
            {
                if (executeResult != MeterCommunicationResult.OK_OK)
                {
                    LoggerManager.Debug("ID {0} - Skipping procedure for communication error ({1})", sr.IDTLT, executeResult);
                    return;
                }
                // AskValue di: WakeUp, RifTelSAC1, RifTelSAC2, Composizione Gas, Ora Inizio Giorno Gas
                #region Composizione gas

                if (elsterDeviceType == ElsterDlmsDeviceType.EK280)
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

                #endregion

                #region WakeUp Window
                //DlmsObjectId.ListeningWindow1 non è gestito nè in EK280 nè in themis plus  
                #endregion

                #region Ora fine giorno gas

                if (elsterDeviceType == ElsterDlmsDeviceType.EK280)
                {
                    LoadValue(sr, DlmsObjectId.ConventionalGasDayStart, DlmsAttributeId.Attr2);
                }
                // TODO: rimuovere commento se si vuole forzare il cambio di ora in caso OraInizioGiornoGas != 6
                //if (sr.CurrentDeviceConfiguration.OraInizioGiornoGas != _DataManager.BaseTime.OFG.Hours)
                //{
                //    SendSetRequest(sr.IDTLT, DlmsObjectId.Conventionalhourgasday, DlmsAttributeId.Attr2, "06");
                //}
                #endregion

                LoadValue(sr, DlmsObjectId.Pdr, DlmsAttributeId.Attr2);
            }
            finally
            {
            }
        }

        public bool CanSendSetClock(IStrategyResult sr)
        {
            //Devo gestire il comportamento diverso delle diverse versioni firmware
            string currentVF = string.Empty;
            currentVF = string.IsNullOrEmpty(sr.MeterInfo.VF) ? anagrafica.VF : sr.MeterInfo.VF;
            if (!string.IsNullOrEmpty(currentVF))
            {
                DeviceFirmwareVersion = new DeviceFirmwareVersion(0, currentVF);
                if (DeviceFirmwareVersion.IsAtLeast(1, 21, 87))
                {
                    return true;
                }
            }
            string logString = string.IsNullOrEmpty(currentVF) ?
               string.Format("ID {0} - Unknown firmware version, don't try clock modification.", anagrafica.IDTLT) :
               string.Format("ID {0} - Current firmware version {1} doesn't support clock modification.", anagrafica.IDTLT, currentVF);
            LoggerManager.Warn(logString);
            return false;
        }

        //Workaround bruttissimo per evitare che nei themis plus si perdano i totalizzatori dei giorni in cui il misuratore non comunica
        protected override bool IsMeasurePresent(OutType otGrandezza, DateTime date)
        {
            return (anagrafica.Parameters.IsMeasurePresent(otGrandezza, date.AddDays(1)));
        }

        ////Workaround per fare in modo che nei themis plus si chiedano anche i campioni orari del giorno corrente. 
        ////Questo serve perchè i Tot_Vb_g e Tot_Vm_g si ricavano dai campioni orari.
        //protected override void computeBlockRequestDates(out DateTime dtBeginCollection, out DateTime dtEndCollection, DataHelper.Period period)
        //{
        //    base.computeBlockRequestDates(out dtBeginCollection, out dtEndCollection, period);
        //    if ((elsterDeviceType == ElsterDlmsDeviceType.ThemisPlus) && (period == DataHelper.Period.Hour))
        //    {
        //        dtEndCollection += TimeSpan.FromDays(1);
        //    }
        //}

        //Il metodo base è stato modificato. è stato tolto il controllo.
        //In realtà in Gallus ed in Elster i controllo è necessario. 
        //Ci sono due override identici in due classi diverse.
        public override bool EnableImageTransferProcedure()
        {
            object oResult;
            bool isImageTransferEnabled = false;
            if (!AskValue(DlmsObjectId.Imagetransfer, DlmsAttributeId.Attr5, out oResult))
            {
                LoggerManager.Warn("ID {0} - ImageTransfer not received Attr5", anagrafica.IDTLT);
                return false;
            }
            isImageTransferEnabled = (bool)oResult;
            if (!isImageTransferEnabled)
            {
                LoggerManager.Warn("ID {0} - ImageTransfer not enabled", anagrafica.IDTLT);
                if (SendValue(DlmsObjectId.Imagetransfer, DlmsAttributeId.Attr5, true) != DlmsResult.Success)
                {
                    LoggerManager.Warn("ID {0} - Abilitation ImageTransfer failed", anagrafica.IDTLT);
                    return false;
                }
            }
            LoggerManager.Debug("ID {0} - Image transfer enabled", anagrafica.IDTLT);
            return true;
        }

        //Il metodo della classe base disabilita e riabilita il download del firmware mettendo prima a false e poi a true
        //l'attributo 5 dell'oggetto image transfer. Ma quando si tenta di abilitare il download mettendo a true 
        //l'attributo 5  dell'oggetto image transfer il Themis risponde con "Object undefined".
        protected override void ResetDownload()
        {
        }
    }

    public static class DlmsObjectInfo_Elster
    {
        private static Dictionary<DlmsObjectId, DlmsObjectProperties> _objectsPropertiesEK280 = new Dictionary<DlmsObjectId, DlmsObjectProperties>();
        private static Dictionary<DlmsObjectId, DlmsObjectProperties> _objectsPropertiesThemis = new Dictionary<DlmsObjectId, DlmsObjectProperties>();

        static DlmsObjectInfo_Elster()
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
            DlmsObjectProperties objProps = DlmsObjectInfo_Elster.GetInfo(objectId, elsterDeviceType);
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
    public class Elster_DLMSCommandsFromMDM : DLMSCommandsFromMDM
    {
        public Elster_DLMSCommandsFromMDM(Dlms_Elster_Strategy strategy)
            : base(strategy)
        {
        }

        protected override List<DlmsRequestData> Command_RifTel10(string tipo, string indirizzo, ushort porta)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            if (tipo == "GPRS")
            {
                string newIp = StringByteHelper.ByteArrayToString(Encoding.ASCII.GetBytes(indirizzo));

                lRequests.Add(new DlmsElsterSetRequestData(DlmsObjectId.CustomConfigThemis, DlmsAttributeId.Attr2, newIp, ((Dlms_Elster_Strategy)currentStrategy).elsterDeviceType));
                lRequests.Add(new DlmsElsterSetRequestData(DlmsObjectId.CustomConfigThemis, DlmsAttributeId.Attr3, porta.ToString("X4"), ((Dlms_Elster_Strategy)currentStrategy).elsterDeviceType));

                return lRequests;
            }
            return null;
        }

        protected override List<DlmsRequestData> Command_PDR(string sPDRcode)
        {
            if (sPDRcode.Length != 14)
            {
                ErrorMessage = string.Format("Bad Format for ID {0}, length must be 14: '{1}' is ", sPDRcode, sPDRcode.Length);
                return null;
            }
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            lRequests.Add(new DlmsElsterSetRequestData(DlmsObjectId.Pdr, DlmsAttributeId.Attr2, StringByteHelper.EncodeAsciiStringAsOctetString(sPDRcode), ElsterDlmsDeviceType.ThemisPlus));
            return lRequests;
        }

        protected override List<DlmsRequestData> Command_WakeUp1(CallingWindow cw)
        {
            return Command_AutoConnect(new CallingWindow[] { cw });
        }

        protected override List<DlmsRequestData> Command_AutoConnect(CallingWindow[] cwArray)
        {
            DataParametersBuilder listaParametri = composeAutoConnectParametersList(cwArray);
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            lRequests.Add(new DlmsElsterSetRequestData(DlmsObjectId.AutoConnect, DlmsAttributeId.Attr5, listaParametri.Lista, ElsterDlmsDeviceType.ThemisPlus));
            return lRequests;
        }


        protected override List<DlmsRequestData> Command_Apn(string apn, string apnU, string apnP)
        {
            //Se non forzassi a stringa vuota eventuali parametri null, dopo il controllo sulle condizioni
            //inconsistenti potrei trovare il caso in cui apn è stringa vuota, userName è null e password è stringa vuota.
            //Questa condizione non verrebbe bloccata dai controlli sottostanti ma sarebbe comunque inconsistente per il comando
            //Forzando a stringa vuota eventuali parametri null facilito i controlli.

            if (apn == null)
                apn = string.Empty;

            if (apnU == null)
                apnU = string.Empty;

            if (apnP == null)
                apnP = string.Empty;

            //Ammetto il caso di APN vuoto solo se sono vuoti anche username e password. 
            //Potrebbe servire per sbiancare cancellare l'APN corrente.
            if ((string.IsNullOrEmpty(apn)) && ((!string.IsNullOrEmpty(apnU)) || (!string.IsNullOrEmpty(apnP))))
            {
                throw new Exception("Invalid parameters for APN comand");
            }

            //Non può essere lo username vuoto e la password popolata. 
            if ((string.IsNullOrEmpty(apnU)) && (!string.IsNullOrEmpty(apnP)))
            {
                throw new Exception("Invalid parameters for APN comand");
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
            if (((Dlms_Elster_Strategy)currentStrategy).elsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
            {
                //Attenzione!! il Themis plus non vuole lo user name dell'APN vuoto ma vuole un asterisco
                if (apnU == string.Empty)
                    apnU = "*";
                dataParameter.AddVisibleString(apnU);
            }
            else
            {
                userNameAttrID = DlmsAttributeId.AttrMinus5;
                dataParameter.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(apnU));
            }
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.GPRS_Setup, userNameAttrID, dataParameter.Lista));


            //Scrivo la password
            dataParameter = new DataParametersBuilder();
            if (((Dlms_Elster_Strategy)currentStrategy).elsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
            {
                //Attenzione!! il Themis plus non vuole la password dell'APN vuota ma vuole un asterisco
                if (apnP == string.Empty)
                    apnP = "*";
                dataParameter.AddVisibleString(apnP);
            }
            else
            {
                passwordAttrID = DlmsAttributeId.AttrMinus6;
                dataParameter.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(apnP));
            }
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.GPRS_Setup, passwordAttrID, dataParameter.Lista));

            return lRequests;
        }
    }


    public class DlmsElsterSetRequestData : DlmsSetRequestDataBase
    {
        public DlmsElsterSetRequestData(DlmsObjectId objectId, DlmsAttributeId Attr, string value, ElsterDlmsDeviceType elsterDeviceType)
            : base(objectId, Attr, new List<DlmsDataParameter>())
        {
            DlmsDataType dataType = DlmsObjectInfo_Elster.GetValueDataType(ObjectId, Attrib, elsterDeviceType);
            if (dataType == DlmsDataType.NullData)
            {
                dataType = DlmsObjectInfo_Default.GetValueDataType(ObjectId, Attrib);
            }
            lParamList.Add(new DlmsDataParameter(dataType, value));
        }

        //Per ora l'unico dispositivo accertato è il ThemisPlus, adeguo quindi il codice per gli altri a quello del ThemisPlus, il parametro elsterDeviceType è di fatto superfluo
        public DlmsElsterSetRequestData(DlmsObjectId oId, DlmsAttributeId Attr, List<DlmsDataParameter> value, ElsterDlmsDeviceType elsterDeviceType)
            : base(oId, Attr, value) { }
    }
}
