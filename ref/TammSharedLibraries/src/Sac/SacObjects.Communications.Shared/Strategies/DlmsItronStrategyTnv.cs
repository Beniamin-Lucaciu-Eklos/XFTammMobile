using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsItronStrategyTnv : DlmsBaseStrategyTnv
    {
        protected const ushort PROFILE_PROPRIETARY_ITRON = 0x7A;

        protected ItronDevice CurrentDevice;

        public DlmsItronStrategyTnv(DlmsBaseProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new DlmsItronDataManagerTnv();
            BaseDataMan.EventsInfoMapper = EventInfoMapper;
            //Cambiamenti al protocollo base
            //dlmsProtocolTnv.ChangeReference(new DlmsItronCigNameReference()); //Da rimuovere dopo le verifiche
            //dlmsProtocolTnv.ChangeTimeSelectorBuilder(TimeRangeSelectorType.Null);
            MAX_MONTHS_STORED = 3;
            CurrentDevice = ItronDevice.Corus_CIG;
            //protocol.InvokeIdCheck = false; Il CORUS lascia il campo InvokeIdAndPriority valorizzato sempre con lo stesso numero, lo smart compact non lo aggiorna durante le risposte a blocchi
            available_valve_scheduler = false;
            AssociationReleaseRequest = ReleaseRequestReason.noreason;
            blockRequestHelper = new DlmsItronBlockRequestHelperTnv(anagrafica, (DlmsDataManagerTnv)BaseDataMan, LOAD_TODAY_UNCOMPLETE_TRACES);
            ((DlmsItronBlockRequestHelperTnv)blockRequestHelper).maxMonthStored = MAX_MONTHS_STORED;

            //Setta un flag per usare il time selector relativo agli Itron (diverso da quello standard)
            dlmsProtocolTnv.ChangeTimeSelectorBuilder(TimeRangeSelectorType.Null);
            ForceAskStatusValve = true;
        }

        /// <summary>
        /// Recupera informazioni sull'oggetto DLMS cercando prima tra le proprietà specifiche del ItronCompact e poi, se non trovate, tra quelle di default
        /// </summary>
        /// <param name="oId">Identificatore dell'oggetto DLMS</param>
        /// <returns>Oggetto che contiene le proprietà dell'OBIS code richiesto</returns>
        protected DlmsFullObject GetDlmsFullObject_ItronCompact(DlmsObjectId oId)
        {
            DlmsObjectProperties objProp = DlmsObjectInfo_ItronCompact.GetInfo(oId);   //Qui si perde un po' di tempo ma il dizionario dovrebbe essere veramente piccolo!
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

                executeResult = dlmsProtocolTnv.AssociationWithSecurityLevelLow(anagrafica, PROFILE_PROPRIETARY_ITRON);
                if (executeResult != MeterCommunicationResult.OK_OK)
                {
                    sr.CommunicationResult = executeResult;
                    return sr;
                }

                //Verifica Itron Compact tramite lettura del numero di serie del convertitore
                DetectItronType();

                bool someDataCollected = false;

                #region Meter information and configuration ===================================================================

                AskForPeriodicData(sr, ref someDataCollected);

                #endregion

                #region DBases ================================================================================================

                someDataCollected |= AskDbases(sr);

                #endregion

                #region Itron specific parameters =============================================================================

                object oretVal;
                if (CurrentDevice == ItronDevice.Corus_CIG)
                {
                    if (AskValue(DlmsObjectId.ItalGasMode, DlmsAttributeId.Attr2, out oretVal)) // modalità Italgas
                    {
                        if ((bool)oretVal != true)
                        {
                            SendValue(DlmsObjectId.ItalGasMode, DlmsAttributeId.Attr2, true);
                        }
                    }
                }
                // check device connection parameter
                if (AskValue(DlmsObjectId.outgoingsockettries, DlmsAttributeId.Attr2, out oretVal))
                {
                    // nel Corus il valore richiesto è 1, nei Compact/Ecora il valore richiesto è 3
                    int desiredValue;
                    switch (CurrentDevice)
                    {
                        case ItronDevice.Corus_Compact:
                            desiredValue = 3;
                            break;
                        default:
                            desiredValue = 1;
                            break;
                    }

                    if ((byte)oretVal != desiredValue)
                        SendValue(DlmsObjectId.outgoingsockettries, DlmsAttributeId.Attr2, desiredValue);
                }

                #endregion

                #region Adjust Clock and TMZ ==================================================================================

                GestoreClock = new ClockHandlerDateTimeTnv(this);
                GestoreClock.AdjustClock(sr, ClockHandler.AdjustPolicy.IfNeededLimited, true);

                #endregion

                #region Device Status (diagnostic) ============================================================================

                //AskValue(sr.IDTLT, DlmsObjectId.Diagnostic_longformat, DlmsAttributeId.Attr2, out retVal); // 00000...

                #endregion

                #region Events ================================================================================================

                AskEventLogs(sr);

                #endregion

                #region Commands ==============================================================================================

                someDataCollected |= SendCommands(sr, new ItronDlmsCommandsFromMdmTnv(this)); // shoud use someDataCollected here?              

                #endregion

                if ((!someDataCollected) && (sr.CommunicationResult == MeterCommunicationResult.OK_OK))
                {
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - No new data acquired");
                    sr.CommunicationResult = MeterCommunicationResult.OK_OK;
                }
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Terminating strategy: {ex.Message}");
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Exception {ex.Message}", ex);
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
        //protected override OutType OneForAll(DlmsProfileElement profileElement)
        //{
        //    if (profileElement.obis == DlmsObjectId.Dbase_Day)
        //        return OutType.Tot_Vb_g;  //Bisogna essere sicuri che sia tra le TM
        //    else if (profileElement.obis == DlmsObjectId.Dbase_Hour)
        //        return OutType.Qb_h;
        //    else
        //        return OutType.DFA;
        //}

        public override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {

            switch (Grandezza)
            {
                case OutType.Tot_Vb_g:
                    return 0;
                case OutType.P_h:
                    return 1;
                case OutType.T_h:
                    return 2;
                case OutType.Qm_1h:
                    return 3;
                case OutType.Qb_h:  //Spostata sul 4 perchè alcuni meter (Es. FIORENTINI_RSE_NBIOT) potrebbero avere la curva oraria
                    return 4;
                case OutType.DFA:
                    return 5;
                default:
                    return -1;
            }
        }

        protected virtual void DetectItronType()
        {
            //Trascuro il campo Tipo per concentrarmi sul valore che comunque è una stringa ASCII sia per il CIG che per il COMPACT
            string sVersione;

            object oResult;
            AskValue(DlmsObjectId.ConverterType, DlmsAttributeId.Attr2, out oResult);
            if (oResult.GetType() == typeof(byte[]))
                sVersione = Encoding.ASCII.GetString((byte[])oResult);
            else
                sVersione = (string)oResult;
            sVersione = StringByteHelper.StripNonVisibleChar(sVersione);

            string sNome = "CORUS";
            if (sVersione.Substring(0, 2) == "EC")
                sNome = "ECORA";
            if (sVersione.Substring(0, 3) == "STK")
                sNome = "CORUS COMPACT";
            LoggerManager.Info($"ID {anagrafica.IDTLT} - Converter Type {sVersione} identified as '{sNome}'");

            if (sNome == "CORUS")
            {
                //Il CORUS è affetto dal bug della mancata segnalazione dell'ultimo blocco nelle risposte a blocchi
                //Con l'utilizzo del Wrapper il flag ItronLastBlockBug non è più utilizzabile perchè non è il SAC ad estrarre il blocco
                //ma è il Wrapper. Per informare il Wrapper del fatto che non deve fare affidamento sull'indicazione di ultimo blocco
                //non si usa il flag come avveniva nel SAC ma si ua una nuance: la nuance DlmsNuanceTsmMap.OmitLastBlockBitCheck
                //Per questo motivo solo per i CORUS si modifica la nuance prestabilita per la comunicazione aggiungendo il flag
                //DlmsNuanceTsmMap.OmitLastBlockBitCheck
                if (!dlmsProtocolTnv.AddDecoderNuance(DlmsNuanceTsmMap.OmitLastBlockBitCheck))
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Can't add nuance {DlmsNuanceTsmMap.OmitLastBlockBitCheck} to DlmsDecoder");
            }
            else
            {
                //Per ora COMPACT ed ECORA sono equivalenti ed hanno bisogno delle seguenti personalizzazioni
                CurrentDevice = ItronDevice.Corus_Compact;
                //Data manager personalizzato
                BaseDataMan = new DlmsItronCompactDataManagerTnv();
                BaseDataMan.EventsInfoMapper = DeviceEventsMapper.GetEventsInfoMapperByItronDevice(CurrentDevice.ToString());
                //Metodo personalizzato per il recupero delle informazioni sulle proprietà degli oggetti DLMS
                GetDlmsFullObjectForActualDevice = GetDlmsFullObject_ItronCompact;
                //Riduzione richiesta giorni da 10 a 6/7 per singola richiesta coma richiesto da Itron (Benvenuti) vd TKT 2017052901000511
                MAX_DAYS_NUMBER_PER_REQUEST_OF_HOUR = 6;
                AssociationReleaseRequest = ReleaseRequestReason.userdefined;
                blockRequestHelper.maxDaysNumberPerRequestOfHour = MAX_DAYS_NUMBER_PER_REQUEST_OF_HOUR;
            }
        }

        #region Periodiche

        protected override void AskForMeterConfigurationParameters(IStrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Reading configuration parameters");
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Skipping procedure for communication error ({executeResult})");
                return;
            }
            // AskValue di: WakeUp, RifTelSAC1, RifTelSAC2, Composizione Gas, Ora Inizio Giorno Gas

            #region Composizione gas

            List<(DlmsObjectId id, DlmsAttributeId attr)> Requests = new List<(DlmsObjectId id, DlmsAttributeId attr)>
            {
                (DlmsObjectId.AirVolumicmass, DlmsAttributeId.Attr2),
                (DlmsObjectId.CO2, DlmsAttributeId.Attr2),
                (DlmsObjectId.CurrentZcomputationformula, DlmsAttributeId.Attr2),
                (DlmsObjectId.Densityofgas_baseconditions, DlmsAttributeId.Attr2),
                (DlmsObjectId.H2, DlmsAttributeId.Attr2),
                (DlmsObjectId.N2, DlmsAttributeId.Attr2),
                (DlmsObjectId.PCS, DlmsAttributeId.Attr2),
                (DlmsObjectId.Relativedensity, DlmsAttributeId.Attr2),
                (DlmsObjectId.Pb_reference, DlmsAttributeId.Attr2),
                (DlmsObjectId.Tb_reference, DlmsAttributeId.Attr2)
            };

            int Stored = MultipleRequestLoad(Requests, sr);
            bResultFilled |= (Stored > 0);


            #endregion

            #region WakeUp Window

            LoadValue(sr, DlmsObjectId.ListeningWindow1, DlmsAttributeId.Attr2);

            #endregion

            #region OraInizioGiornoGas

            LoadValue(sr, DlmsObjectId.ConventionalGasDayStart, DlmsAttributeId.Attr2);
            //GetValue(DlmsObjectId.Conventionalhourgasday, DlmsAttributeId.Attr2, sr);
            // TODO: rimuovere commento se si vuole forzare il cambio di ora in caso OraInizioGiornoGas != 6
            //if (sr.CurrentDeviceConfiguration.OraInizioGiornoGas != _DataManager.BaseTime.OFG.Hours)
            //{
            //    SendSetRequest(sr.IDTLT, DlmsObjectId.Conventionalhourgasday, DlmsAttributeId.Attr2, "06");
            //}
            #endregion

            #region Gestione automatica DST

            CheckAutomaticDST(sr);

            #endregion
        }

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Skip reading meter information for communication error: {executeResult}");
                return;
            }
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Reading meter information");
            base.AskForMeterInformation(sr, ref bResultFilled);
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                if (CurrentDevice == ItronDevice.Corus_Compact)
                    _ = AskExtraInformation(sr);
            }
            else
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} -  Extra request not executed for communication error: {executeResult}");
            }
        }

        protected int AskExtraInformation(IStrategyResult sr)
        {
            List<(DlmsObjectId id, DlmsAttributeId attr)> Requests = new List<(DlmsObjectId id, DlmsAttributeId attr)>
            {
                (DlmsObjectId.CCbatteryremain, DlmsAttributeId.Attr2),
                (DlmsObjectId.BatteryResidual, DlmsAttributeId.Attr2),
                (DlmsObjectId.ModemFirmwareVersion, DlmsAttributeId.Attr2),
            };

            return MultipleRequestLoad(Requests, sr);
        }

        #endregion


        #region ReleaseRequest che ignora la risposta e non la fa passare dal Decoder

        public override void End()
        {
            try
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - End of strategy");
                if (PUBLIC_ASSOCIATION_ACTIVE_DURING_PRESTABILISHED)
                {
                    if (AssociationReleaseRequest.HasValue)
                    {
                        LoggerManager.Info($"ID {anagrafica.IDTLT} - Release association with {AssociationReleaseRequest}");
                        dlmsProtocolTnv.RequestReleaseNoAnswer(AssociationReleaseRequest.Value);
                    }
                    else
                        dlmsProtocolTnv.RequestReleaseNoAnswer();
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Exception during association release: {ex.Message}", ex);
            }
            dlmsProtocolTnv.EndSession(true);
        }

        #endregion ReleaseRequest che ignora la risposta e non la fa passare dal Decoder



        #region Firmware Download

        protected override uint GetFirstNonTransferredBlockNumber()
        {
            return ImageTransferProgress.NextToTransfer;
        }

        protected override uint GetImageBlockSize()
        {
            return 256; // fixed value for Itron
        }

        #endregion
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class ItronDlmsCommandsFromMdmTnv : DLMSCommandsFromMDMTnv
    {

        public ItronDlmsCommandsFromMdmTnv(DlmsItronStrategyTnv strategy) : base(strategy) { }

        //************************************************************************

        protected override List<DlmsRequestData> Command_RifTel10(string tipo, string indirizzo, ushort porta)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            if (tipo == "GPRS")
            {
                // address
                UInt32 uiAddr = DlmsDataManagerTnv.ConvertIPToUInt(indirizzo);
                if (uiAddr != 0)  //se la conversione non riesce meglio segnalare l'errore e non inviare un indirizzo errato al device
                {
                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.outgoingsocketremoteaddress, DlmsAttributeId.Attr2, uiAddr.ToString("X8")));
                    // port
                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.outgoingsocketremoteport, DlmsAttributeId.Attr2, porta.ToString("X4")));
                    //OK
                    return lRequests;
                }
            }
            ErrorMessage = string.Format($"Wrong value for command 'RifTel10': {tipo} {indirizzo}:{porta}");
            return null;
        }

        protected override List<DlmsRequestData> Command_WakeUp1(CallingWindow cw)
        {
            DataParametersBuilder listaParametri = new DataParametersBuilder();
            //Itron non vuole un array di strutture, ma una sola struttura
            FillCallingWindowParamList(listaParametri, cw);

            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.ListeningWindow1, DlmsAttributeId.Attr2, listaParametri.Lista));
            return lRequests;
        }

        protected override List<DlmsRequestData> CommandApn(string apn, string apnUsername, string apnPassword)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            if (!string.IsNullOrEmpty(apn))
            {
                DataParametersBuilder dataParameter = new DataParametersBuilder();
                dataParameter.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(apn).PadRight(128, '0'));
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.GPRSAPN, DlmsAttributeId.Attr2, dataParameter.Lista));
            }

            if (apnUsername != null && apnPassword != null)
            {
                // Attenzione, passeremo sempre di qui, se i campi UserName e Pass sono nulli nel comando, qui abbiamo comunque una stringa vuota, non null
                // Se i campi User e Pass sono entrambi != 0 aggiorno, altrimenti no. Non sarebbe necessario, ma è stato fatto per coerenza con il cambio APN dell'UNITS
                if ((apnUsername.Length != 0) && (apnPassword.Length != 0))
                {
                    // User
                    DataParametersBuilder dataParameter = new DataParametersBuilder();
                    dataParameter.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(apnUsername).PadRight(64, '0'));
                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.GPRSuser, DlmsAttributeId.Attr2, dataParameter.Lista));

                    // Password
                    dataParameter.Clear();
                    dataParameter.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(apnPassword).PadRight(64, '0'));
                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.GPRSpassword, DlmsAttributeId.Attr2, dataParameter.Lista));

                    // GPRSAuthenticationMode
                    dataParameter.Clear();
                    SetAuthenticationParameter(dataParameter, 1);
                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.GPRSauthenticationmode, DlmsAttributeId.Attr2, dataParameter.Lista));
                }
                else
                {
                    DataParametersBuilder dataParameter = new DataParametersBuilder();
                    SetAuthenticationParameter(dataParameter, 0);
                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.GPRSauthenticationmode, DlmsAttributeId.Attr2, dataParameter.Lista));
                    LoggerManager.Error("Bad Format for Apn UserName or Password");
                }
            }
            else
            {
                DataParametersBuilder dataParameter = new DataParametersBuilder();
                SetAuthenticationParameter(dataParameter, 0);
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.GPRSauthenticationmode, DlmsAttributeId.Attr2, dataParameter.Lista));
            }
            return lRequests;
        }

        protected virtual void SetAuthenticationParameter(DataParametersBuilder dpb, byte n)
        {
            dpb.AddUnsigned(n);
        }

        protected override List<DlmsRequestData> CommandAutoConnect(CallingWindow[] cwArray)
        {
            uint i = 0;
            DataParametersBuilder listaParametri;
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            for (i = 0; i < 5; i++)
            {
                listaParametri = new DataParametersBuilder();
                //Itron non vuole un array di strutture, ma una sola struttura //TODO: 24/05 Non è chiaro! se accetta una sola struttura perché se ne permettono eventualmente altre?
                if (i < cwArray.Length)
                {
                    FillCallingWindowParamList(listaParametri, cwArray[i]);
                }
                else
                {
                    FillUnusedWindowParamList(listaParametri);
                }
                uint uiObjId = (uint)DlmsObjectId.ListeningWindow1 + 0x010000 * i;
                DlmsObjectId currObjId = (DlmsObjectId)uiObjId;
                lRequests.Add(new DlmsSetRequestData(currObjId, DlmsAttributeId.Attr2, listaParametri.Lista));
            }
            return lRequests;
        }

        private void FillUnusedWindowParamList(DataParametersBuilder listaParametri)
        {
            const string UNDEFINED_WINDOW = "FFFFFFFFFFFFFFFFFFFFFFFF";
            listaParametri.OpenStructure();
            listaParametri.AddOctetString(UNDEFINED_WINDOW);
            listaParametri.AddOctetString(UNDEFINED_WINDOW);
            listaParametri.CloseStructure();
        }

        protected override List<DlmsRequestData> Command_DSTHandling(bool bEnable, byte byStartMonth, byte byStartDay, byte byEndMonth, byte byEndDay)
        {
            List<DlmsRequestData> lRequests = base.Command_DSTHandling(bEnable, byStartMonth, byStartDay, byEndMonth, byEndDay);
            //Rimuove il comando di set della Deviazione perchè altrimenti ritorna un ReadWriteDenied che fa fallire tutto il comando
            lRequests.RemoveAt(2);
            return lRequests;
        }

        protected override List<DlmsRequestData> Command_DlmsDSTHandling(bool bEnable, byte byDeviation, byte byStartMonth, byte byStartDay, byte byStartDofW, byte byStartH, byte byStartM, byte byEndMonth, byte byEndDay, byte byEndDofW, byte byEndH, byte byEndM)
        {
            List<DlmsRequestData> lRequests = base.Command_DlmsDSTHandling(bEnable, byDeviation, byStartMonth, byStartDay, byStartDofW, byStartH, byStartM, byEndMonth, byEndDay, byEndDofW, byEndH, byEndM);
            //Rimuove il comando di set della Deviazione perchè altrimenti ritorna un ReadWriteDenied che fa fallire tutto il comando
            lRequests.RemoveAt(2);
            return lRequests;
        }
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                         I T R O N    C O M P A C T    O B J E C T S    P R O P E R T I E S                         ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public static class DlmsObjectInfoItronCompactTnv
    {
        private static Dictionary<DlmsObjectId, DlmsObjectProperties> _objectsProperties = new Dictionary<DlmsObjectId, DlmsObjectProperties>();

        static DlmsObjectInfoItronCompactTnv()
        {
            //---------------------------------------------------------------  C L A S S E  1  -------------------------------------
            _objectsProperties.Add(DlmsObjectId.ConverterType, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.VisibleString }));
            //---------------------------------------------------------------  C L A S S E  3  -------------------------------------
            _objectsProperties.Add(DlmsObjectId.ConventionalGasDayStart, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.OctetString }));
            //---------------------------------------------------------------  C L A S S E  4  -------------------------------------
            //---------------------------------------------------------------  C L A S S E  7  -------------------------------------
            //---------------------------------------------------------------  C L A S S E  8  -------------------------------------
            //---------------------------------------------------------------  C L A S S E  9  -------------------------------------
            //_objectsProperties.Add(DlmsObjectId.ItronFunctionChangeMode, new DlmsObjectProperties(DlmsClass.C0009, new DlmsDataType[] { DlmsDataType.OctetString, DlmsDataType.Array}));
            //---------------------------------------------------------------  C L A S S E  12  ------------------------------------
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
    }

    //public enum ItronDevice
    //{
    //    Corus_CIG,
    //    Corus_Compact,
    //    Gallus,
    //    Ismp
    //}

    #region block request helper
    public class DlmsItronBlockRequestHelperTnv : DlmsBlockRequestHelperTnv
    {
        public DlmsItronBlockRequestHelperTnv(StrategyRegistryEnhanced anagrafica, DlmsDataManagerTnv dataManager, bool loadUncomplete) : base(anagrafica, dataManager, loadUncomplete)
        {
        }

        protected override OutType OneForAll(DlmsDataManagerHelper.DlmsProfileElement profileElement)
        {
            if (profileElement.Obis == DlmsObjectId.Dbase_Day)
                return OutType.Tot_Vb_g;  //Bisogna essere sicuri che sia tra le TM
            else if (profileElement.Obis == DlmsObjectId.Dbase_Hour)
                return OutType.Qb_h;
            else
                return OutType.DFA;
        }
    }
    #endregion block request helper
}
