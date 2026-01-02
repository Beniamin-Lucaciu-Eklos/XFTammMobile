using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsItronGallusStrategyTnv : DlmsItronStrategyTnv
    {
        delegate DlmsObjectProperties GetInfoDelegate(DlmsObjectId objId);
        GetInfoDelegate GetDlmsInfo;

        public DlmsItronGallusStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = (UInt16)((anagrafica.IDTLT[3] == 'F') ? 10 : 13);

            dlmsProtocolTnv.InvokeIdCheck = true;
            GetDlmsFullObjectForActualDevice = GetDlmsFullObject_ItronGallus;
            CurrentDevice = ItronDevice.Gallus;     //Inutile perché ora ha una classe dedicata
            AssociationReleaseRequest = ReleaseRequestReason.userdefined;
            BaseDataMan = new DlmsItronGallusDataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)(anagrafica.TMZ), anagrafica.DST != DSTValue.Disabled);
            PresetModelInfo(anagrafica.IDTLT, anagrafica.VF);
            blockRequestHelper.maxDaysNumberPerRequestOfDay = MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY;
            ForceAskStatusValve = true;
            IsGetWithListSupported = anagrafica.IDTLT[3] == 'G';
        }

        void PresetModelInfo(string idtlt, string version)
        {
            DeviceFirmwareVersion = new ItronGallusFirmwareVersion(version);
            ((DlmsItronGallusDataManagerTnv)BaseDataMan).PresetModel(idtlt, DeviceFirmwareVersion.IsAtLeast(2, 16) ? ITRON_Type.R2_CELL : ITRON_Type.R1);
            BaseDataMan.EventsInfoMapper = EventInfoMapper;

            if (DeviceFirmwareVersion.IsAtLeast(2, 16))
            {
                dlmsProtocolTnv.ChangeTimeSelectorBuilder(TimeRangeSelectorType.Clock);
                dlmsProtocolTnv.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(20);
            }

            if (DeviceFirmwareVersion.IsAtMax(0, 71))
                GetDlmsInfo = DlmsObjectInfo_ItronGallus.GetInfo_A;
            else
                GetDlmsInfo = DlmsObjectInfo_ItronGallus.GetInfo_B;

            available_valve_scheduler = DeviceFirmwareVersion.IsAtLeast(0, 73);
        }

        protected DlmsFullObject GetDlmsFullObject_ItronGallus(DlmsObjectId oId)
        {
            DlmsObjectProperties objProp = GetDlmsInfo(oId);
            if (objProp != null)
            {
                return new DlmsFullObject(oId, objProp);
            }
            //qui potrei mettere anche un altro object info di Itron prima di passare al default
            return base.GetDlmsFullObject_Default(oId);
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.GasMeter);
            try
            {
                PrepareStartingInfo(communicationMode, sr);

                #region Connessione LLS =======================================================================================

                sr.Bookmark = BookMarks.Login;
                //Seguendo istruzioni di Benvenuti come da mail di martedì 30/05/2017 15:09
                //LDN ITGSxxxx -> Non si deve rilasciare l'associazione pubblica
                //LDN ITGFxxxx -> Gallus SvG il cui comportamento è legato alla versione (rilasciare se >= 0.71)
                //LDN ITGGxxxx -> Si deve rilasciare l'associazione pubblica
                char key = anagrafica.IDTLT[3];
                if (key == 'G')
                    executeResult = dlmsProtocolTnv.ItronBuggedRequestReleaseWithoutDisconnection();  //Deve essere vuota altrimenti chiude anche la connessione TCP
                else if (key == 'F' &&
                                (DeviceFirmwareVersion.IsAtLeast(0, 71) || (DeviceFirmwareVersion.IsUnknown && AskMeterIfDisconnectionIsRequired())))
                {
                    executeResult = dlmsProtocolTnv.ItronBuggedRequestReleaseWithoutDisconnection();  //Deve essere custom altrimenti chiude anche la connessione TCP
                }
                if (executeResult != MeterCommunicationResult.OK_OK)     //Se la chiusura della associazione pubblica non è riuscita ritorno un errore
                {
                    sr.CommunicationResult = executeResult;
                    return sr;
                }
                executeResult = dlmsProtocolTnv.AssociationWithSecurityLevelLow(anagrafica);
                if (executeResult != MeterCommunicationResult.OK_OK)     //Se la chiusura della associazione pubblica non è riuscita ritorno un errore
                {
                    sr.CommunicationResult = executeResult;
                    return sr;
                }

                #endregion


                #region Configurazione ========================================================================================

                sr.Bookmark = BookMarks.Configuration;
                //Se il device è in stato non configurato lo porto in stato attivo
                if (anagrafica.DTUPP == DateTime.MinValue && IsDeviceInNotConfiguredState())
                    ActivateDeviceProcedurefromNCF();

                //if (IsDeviceInMainteinanceMode())  // Porta il device da MAINTENANCE a ACTIVE status, Fix temporaneo per permettere il recupero dei misuratori rimasti in Maintenance status a seguito del cambio pdr 
                //    ActivateDeviceProcedurefromMNT();

                if (DeviceFirmwareVersion.IsUnknown && LoadValue(sr, DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2))
                {
                    PresetModelInfo(sr.IDTLT, sr.MeterInfo.VF);
                    LoadValue(sr, DlmsObjectId.ModemFirmwareVersion, DlmsAttributeId.Attr2);
                }

                #endregion


                bool someDataCollected = false;

                sr.Bookmark = BookMarks.Periodics;
                AskForPeriodicData(sr, ref someDataCollected);


                #region Readings ==============================================================================================

                sr.Bookmark = BookMarks.Readings;
                if (DeviceFirmwareVersion.IsAtMax(0, 71))  // Se VF<=0.71
                    LoadValue(sr, DlmsObjectId.VTotAttuale, DlmsAttributeId.Attr2);

                AskDbases(sr);

                #endregion


                #region Adjust Clock and not TMZ ==============================================================================

                sr.Bookmark = BookMarks.Clock;
                ClockHandlerDateTimeTnv clock = new ClockHandlerWithWrongOffsetTnv(this);
                clock.AdjustClock(sr, ClockHandler.AdjustPolicy.IfNeededLimited, false);

                #endregion


                #region Device Status (diagnostic) ============================================================================

                AskValue(DlmsObjectId.Diagnostic_longformat, DlmsAttributeId.Attr2, out object oretVal);

                if (!DeviceFirmwareVersion.IsUnknown)
                {
                    List<(DlmsObjectId id, DlmsAttributeId attr)> Requests = new List<(DlmsObjectId id, DlmsAttributeId attr)>
                    {
                        (DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr2),
                        (DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr3)
                    };
                    MultipleRequestLoad(Requests, sr);
                }

                #endregion


                #region Events ================================================================================================

                sr.Bookmark = BookMarks.Events;
                if (DeviceFirmwareVersion.IsAtLeast(0, 71)) //Attenzione!! 0.71 e non 02.016  Se >=0.71
                    AskEventLogs(sr);

                #endregion


                #region Commands ==============================================================================================

                //Gestione Gallus R1 fino alla versione 0.71, Gallus R2 oppure Cell  (fino alla versione 2.016)
                sr.Bookmark = BookMarks.Commands;
                DLMSCommandsFromMDMTnv cmd;
                if (anagrafica.IDTLT[3] == 'G')
                    cmd = new ItronGallusCellDlmsCommandsFromMdmTnv(this);    //Specializzata per cambio PDR, gestione valvola, Reset Eventi Metro
                else if (DeviceFirmwareVersion.IsAtLeast(0, 73))
                    cmd = new ItronGallusDlmsCommandsFromMdmTnv(this);        //Specializzata per cambio PDR, gestione valvola
                else
                    cmd = new ItronGallusAlfaDlmsCommandsFromMdmTnv(this);    //Specializzata per cambio PDR
                SendCommands(sr, cmd);

                #endregion

            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Terminating strategy: {ex.Message}");
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Exception {ex.Message}");
                executeResult = MeterCommunicationResult.NOK_HostNotResponding;
            }
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                sr.CommunicationResult = executeResult;
            }
            return sr;
        }

        protected override ClockValue ReadDateTimeFromDevice()
        {
            ClockValue cv = base.ReadDateTimeFromDevice();
            //Il campo offset è in realtà il GMT
            if (cv.Gmt != DlmsDataManagerTnv.NOT_SPECIFIED_GMT_DEVIATION && cv.IsLegal)
                cv.Gmt++;
            return cv;
        }

        private bool AskMeterIfDisconnectionIsRequired()
        {
            //Se risponde alla richiesta di modello è una versione 'nuova' e quindi è richiesta la disconnesione della pubblica
            return AskValue(DlmsObjectId.Model_Identifier, DlmsAttributeId.Attr2, out _);
        }

        //Ovveride fatto per convertire prima in UTC i timestamp dell'intervallo
        protected override DlmsReceivedData AskWithSelection(DlmsObjectId obis, DateTime dtStartTime, DateTime dtEndTime)
        {
            //Nota: probabilmente il meter lavora in ora locale quindi le richieste andrebbero fatte
            //dalle ore 6 e il meter risponde con le ore 6 (nel 2016 funzionava così)
            //Ora la richiesta (in Italia) viene fatta dalle ore 5 (UTC) e il meter risponde comunque con le ore 6
            //Non funzionerà se il meter si troverà in un Paese a ovest rispetto a Greenwich
            DateTime dtUtcStartTime = dlmsBaseDataManagerTnv.BaseTime.ConvertRemoteToUTC(dtStartTime);
            DateTime dtUTCEndTime = dlmsBaseDataManagerTnv.BaseTime.ConvertRemoteToUTC(dtEndTime);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Asking {obis} for records between {dtUtcStartTime}UTC and {dtUTCEndTime}UTC");
            return AskTimedSelectiveAccess(obis, dtUtcStartTime, dtUTCEndTime);
        }

        protected bool AskDbasesBilling()
        {
            bool bAcquired = false;
            DlmsDataManagerHelper.DlmsProfileElement[] elenco = dlmsBaseDataManagerTnv.ActualDBases.GetPeriodicProfiles(DataHelper.Period.Billing);
            if (elenco != null && elenco.Length == 1)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - {elenco.Length} DlmsObject(s) to read for {LogHelper.GetStringAfterLastChar(elenco[0].ToString(), ',')} period");
                bAcquired |= (dlmsProtocolTnv.ContextInfo.ConformanceBit_BlockTransferWithGet) ? SendDbaseBlockRequests(elenco[0]) : SendDbaseDailyRequests(elenco[0]);
            }
            return bAcquired;
        }

        #region Periodiche

        protected override void AskForMeterConfigurationParameters(IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - Skip reading configuration parameters for communication error: {executeResult}");
                return;
            }
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Reading configuration parameters");

            List<(DlmsObjectId id, DlmsAttributeId attr)> Requests = new List<(DlmsObjectId id, DlmsAttributeId attr)>
            {
                (DlmsObjectId.ListeningWindow1, DlmsAttributeId.Attr2),
                (DlmsObjectId.Pdr, DlmsAttributeId.Attr2),
                (DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2),
                (DlmsObjectId.ModemFirmwareVersion, DlmsAttributeId.Attr2),
                (DlmsObjectId.ValveConfigurationPGV, DlmsAttributeId.Attr2),
                (DlmsObjectId.DaysWithoutCommsThreshold, DlmsAttributeId.Attr2),
                (DlmsObjectId.TamperingAttemptsThreshold, DlmsAttributeId.Attr2)
            };

            int Stored = MultipleRequestLoad(Requests, sr);
            bResultFilled |= (Stored > 0);
        }

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK || executeResult == MeterCommunicationResult.OK_WarningUserCode)
            {
                try
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Collecting meter information");
                    List<(DlmsObjectId id, DlmsAttributeId attr)> Requests = new List<(DlmsObjectId id, DlmsAttributeId attr)>
                    {
                        (DlmsObjectId.Diagnostic_shortformat, DlmsAttributeId.Attr2),
                        (DlmsObjectId.CCbatteryremain, DlmsAttributeId.Attr2),
                        (DlmsObjectId.BatteryResidual, DlmsAttributeId.Attr2)
                    };

                    int Stored = MultipleRequestLoad(Requests, sr);
                    bResultFilled |= (Stored > 0);
                }
                catch (Exception ex)
                {
                    LoggerManager.Error($"ID {anagrafica.IDTLT} - Exception: {ex.Message}", ex);
                }
            }
            else
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Meter information not collected for {executeResult}");
            }
        }

        #endregion

        #region metodi per download firmware

        public override StatoComando DownloadFirmware(string sIDTLT, string firmwareFileName, string firmwareSignature, DateTime ActivationDate, DlmsDownloadMode mode, string RealSize)
        {
            string DownloadStep = string.Empty;

            try
            {
                LoggerManager.Debug($"ID {sIDTLT} - Start downloading firmware!");

                #region Binary file check =====================================================================================

                DownloadStep = "Binary file check";

                //Read binary code to transfer
                //uint firmwareFileLength = (uint)FirmwareFileHandler.GetSize(firmwareFileName);
                uint firmwareFileLength = (uint)availableCommands.FirmwareCache.GetSize(firmwareFileName);
                if (firmwareFileLength == 0)
                {
                    LoggerManager.Warn($"ID {sIDTLT} - Image file {firmwareFileName} not found, transfer aborted");
                    return StatoComando.Ko;
                }
                LoggerManager.Debug($"ID {sIDTLT} - {DownloadStep}: OK. File {firmwareFileName} is {firmwareFileLength} byte long");

                #endregion


                return DownloadProcedure(sIDTLT, firmwareFileName, firmwareSignature, firmwareFileLength, ActivationDate, mode);
            }
            catch (System.Net.Sockets.SocketException se)
            {
                LoggerManager.Error($"ID {sIDTLT} - Error while downloading Image at '{DownloadStep}': {se.Message}");
                executeResult = MeterCommunicationResult.NOK_HostNotResponding;
                return StatoComando.InProgress;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sIDTLT} - Error while downloading Image at '{DownloadStep}': {ex.Message}");
                executeResult = MeterCommunicationResult.NOK_HostNotResponding;
                return StatoComando.Ko;
            }
            //return EsitoComando.Eseguito;
        }

        /// <summary>
        /// Occorre ribadire il metodo del 'nonno' perché il 'padre' ne usa un altro
        /// </summary>
        /// <returns></returns>
        protected override uint GetFirstNonTransferredBlockNumber()
        {
            return AskFirstNonTransferredBlockNumber();
        }

        /// <summary>
        /// Occorre ribadire il metodo del 'nonno' perché il 'padre' ne usa un altro
        /// </summary>
        /// <returns></returns>
        protected override uint GetImageBlockSize()
        {
            return AskImageBlockSize();
        }

        private StatoComando transferInitiate(DlmsImageTransferstatus currentStatus, string sIDTLT, string firmwareFileName, string firmwareSignature, uint firmwareFileLength, DateTime ActivationDate, DlmsDownloadMode mode)
        {
            //if (!initiateNewTransfer(currentStatus, sIDTLT, firmwareSignature, firmwareFileLength, ActivationDate))
            //{
            //    return StatoComando.Ko;
            //}

            bool? retVal = ImageTransferInitiate(firmwareSignature, firmwareFileLength, ActivationDate);
            if (!retVal.HasValue)
            {
                LoggerManager.Warn($"ID {sIDTLT} - {currentStatus}: FAILED, transfer delayed");
                return StatoComando.InProgress;
            }
            if (!retVal.Value)
            {
                LoggerManager.Warn($"ID {sIDTLT} - {currentStatus}: FAILED");
                return StatoComando.Ko;
            }

            LoggerManager.Debug($"ID {sIDTLT} - {currentStatus}: success");
            return DownloadProcedure(sIDTLT, firmwareFileName, firmwareSignature, firmwareFileLength, ActivationDate, mode);
        }

        //private byte ImageActivationInitiatedCounter = 0;
        //private byte ImageVerificationInitiatedCounter = 0;
        private DlmsImageTransferstatus? lastStatus = null;

        private StatoComando DownloadProcedure(string sIDTLT, string firmwareFileName, string firmwareSignature, uint firmwareFileLength, DateTime ActivationDate, DlmsDownloadMode mode)
        {
            if (!cmdQueue.HasValue)
            {
                throw new ArgumentException("Ambiguous command source.");
            }

            DlmsImageTransferstatus currentStatus = ImageGetStatus(3, 1000);
            LoggerManager.Debug($"ID {sIDTLT} - Current download status is {currentStatus}");

            if ((cmdQueue == CommandQueue.Inbox) && (!lastStatus.HasValue))
            {
                //Condizione di inizio del download. 
                //Il comando è in inbox e la mia variabile contenente il precedente stato del download non è ancora stata inizializzata
                lastStatus = currentStatus;
                return transferInitiate(currentStatus, sIDTLT, firmwareFileName, firmwareSignature, firmwareFileLength, ActivationDate, mode);
            }

            LoggerManager.Debug($"ID {sIDTLT} - Current download status is {currentStatus} and current command is from {cmdQueue}");
            switch (currentStatus)
            {
                //In teoria il case DlmsImageTransferstatus.ImageTransferNotInitiated: potrei anche toglierlo percho questo è il caso in cui il
                //download non è ancora iniziato ed è coperto dalla condizione di inizio download che gestisco prima della switch
                case DlmsImageTransferstatus.ImageTransferNotInitiated:
                case DlmsImageTransferstatus.ImageVerificationFailed:
                case DlmsImageTransferstatus.ImageActivationFailed:
                    lastStatus = currentStatus;
                    return transferInitiate(currentStatus, sIDTLT, firmwareFileName, firmwareSignature, firmwareFileLength, ActivationDate, mode);

                case DlmsImageTransferstatus.ImageTransferInitiated:
                    lastStatus = currentStatus;
                    switch (TransferBlocks(firmwareFileName, firmwareFileLength, mode))
                    {
                        case StatoComando.Ok:
                            return ImageVerify();
                        //break;
                        case StatoComando.InProgress:
                        case StatoComando.Timeout:
                            return StatoComando.InProgress;
                        case StatoComando.Ko:
                            return StatoComando.Ko;
                    }
                    break;

                case DlmsImageTransferstatus.ImageVerificationInitiated:
                    //if (ImageVerificationInitiatedCounter == 3)
                    //{
                    //    return StatoComando.InProgress;
                    //}
                    //else
                    //{
                    //    ImageVerificationInitiatedCounter++;
                    //    System.Threading.Thread.Sleep(5000);
                    //    lastStatus = currentStatus;
                    //    return downloadProcedure(sIDTLT, firmwareFileName, firmwareSignature, firmwareFileLength, ActivationDate, mode);
                    //}
                    lastStatus = currentStatus;
                    return StatoComando.InProgress;

                case DlmsImageTransferstatus.ImageVerificationSuccessful:
                    //questa è la comunicazione successiva al termine dello scaricamento quando si ritrova lo stato correttamente verificato
                    //Devo chiamare il comando di attivazione. (Metodo 4)
                    lastStatus = currentStatus;
                    return ImageActivate();

                case DlmsImageTransferstatus.ImageActivationInitiated:
                    //if (ImageActivationInitiatedCounter == 3)
                    //{
                    //    return StatoComando.InProgress;
                    //}
                    //else
                    //{
                    //    ImageActivationInitiatedCounter++;
                    //    System.Threading.Thread.Sleep(5000);
                    //    lastStatus = currentStatus;
                    //    return downloadProcedure(sIDTLT, firmwareFileName, firmwareSignature, firmwareFileLength, ActivationDate, mode);
                    //}
                    lastStatus = currentStatus;
                    return StatoComando.InProgress;

                case DlmsImageTransferstatus.ImageActivationSuccessful:
                    return StatoComando.Ok;

                default:
                    return transferInitiate(currentStatus, sIDTLT, firmwareFileName, firmwareSignature, firmwareFileLength, ActivationDate, mode);
            }
            return StatoComando.InProgress;
        }

        //È stato verificato che il set diretto a true interrompe la comunicazione (almeno se già a true, non è mai stata verificata la condizione in cui l'attributo sia a false)
        public override bool EnableImageTransferProcedure()
        {
            //Sul Gallus non è possibile effettuare la Set di DlmsObjectId.Imagetransfer, DlmsAttributeId.Attr5
            //Quindi è necessario effettuare l'ioverride del metodo base
            object oResult;
            bool isImageTransferEnabled = false;
            if (!AskValue(DlmsObjectId.Imagetransfer, DlmsAttributeId.Attr5, out oResult))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - ImageTransfer not received Attr5");
                return false;
            }
            isImageTransferEnabled = (bool)oResult;
            if (!isImageTransferEnabled)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - ImageTransfer not enabled");
                if (SendValue(DlmsObjectId.Imagetransfer, DlmsAttributeId.Attr5, true) != DlmsResult.Success)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Abilitation ImageTransfer failed");
                    return false;
                }
            }
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Image transfer enabled");
            return true;
        }

        //Negli Itron Gallus la verifica della immagine non è MAI immediata. Devo restituire sempre "In Esecuzione"
        protected override StatoComando ImageVerify()
        {
            StatoComando esito = base.ImageVerify();
            if (esito != StatoComando.Ok)
            {
                esito = StatoComando.InProgress;
            }
            return esito;
        }

        //Negli Itron Gallus la attivazione della immagine non è MAI immediata. devo restituire sempre "In Esecuzione"
        protected override StatoComando ImageActivate()
        {
            StatoComando esito = base.ImageActivate();
            if (esito != StatoComando.Ok)
            {
                esito = StatoComando.InProgress;
            }
            return esito;
        }

        #endregion

        #region metodi per arruolamento

        private bool DeviceActivate(UInt16 script)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Device activation");
            DataParametersBuilder methodParamList = new DataParametersBuilder();
            methodParamList.Clear();
            methodParamList.AddLongUnsigned(script); //Script 1: Change Mode NON CONFIGURED > ACTIVE, Script 3: change Mode MAINTENANCE > ACTIVE
            DlmsReceivedData ReceivedData = MethodInvoke(DlmsObjectId.ItronFunctionChangeMode, DlmsMethodId.Method1, methodParamList.Lista);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Device activation result: {ReceivedData.DlmsResult}");
            return ReceivedData.DlmsResult == DlmsResult.Success;
        }

        private bool SetPdr()
        {
            //Imposto il PDR così come preso dalla anagrafica
            DataParametersBuilder paramListBuilder = new DataParametersBuilder();

            string octetString = anagrafica.IDTLT;

            //controlliamo il pdr: 
            //1) se la lunghezza pdr != 14 allora gli assegno 00000000000000001, altrimenti controllo 2)
            //2) Converto il pdr ASCII a OctetString, eccezioni: gli assegno 00000000000000001
            if (anagrafica.IDTLT.Length != 14)
            {
                octetString = "3030303030303030303030303031";
            }
            else
            {
                try
                {
                    octetString = StringByteHelper.EncodeAsciiStringAsOctetString(anagrafica.IDTLT);
                }
                catch (FormatException)
                {
                    octetString = "3030303030303030303030303031";
                }
            }

            //paramListBuilder.AddOctetString(anagrafica.IDTLT);
            paramListBuilder.AddOctetString(octetString);
            DlmsResult result = SendSetRequest(DlmsObjectId.Pdr, DlmsAttributeId.Attr2, paramListBuilder.Lista);
            if (result != DlmsResult.Success)
            {
                return false;
            }
            return true;
        }

        //funzione per passare dallo stato NON CONFIGURATO allo stato ATTIVO
        private void ActivateDeviceProcedurefromNCF()
        {
            if (!SetPdr())
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - ActivateDeviceProcedure failed on: SetPdr");
                return;
            }
            if (!Syncronize(TimeSpan.Zero))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - ActivateDeviceProcedure failed on: Syncronize");
                return;
            }
            if (!DeviceActivate(1))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - ActivateDeviceProcedure failed on: DeviceActivate");
            }
        }

        //funzione per passare dallo stato MANUTENZIONE allo stato ATTIVO
        private void ActivateDeviceProcedurefromMNT()
        {
            bool activated = DeviceActivate(3);
            LoggerManager.Info($"ID {anagrafica.IDTLT} - ActivateDeviceProcedure END with RESULT: {activated}");
        }

        //Se i bit 4 e 5 valgono 00 il meter è ACTIVE 
        //Se i bit 4 e 5 valgono 11 il meter è NON CONFIGURATO 
        private bool IsDeviceInNotConfiguredState()
        {
            LoggerManager.Info($"ID {anagrafica.IDTLT} - Check configuration status");
            if (!AskValue(DlmsObjectId.GasDeviceStatus, DlmsAttributeId.Attr2, out object obj))
            {
                throw new FormatException();
            }
            BitArray bitString = (BitArray)obj;  //sono 4 bytes
            LoggerManager.Info($"ID {anagrafica.IDTLT} - Device status: {BitArrayHelper.BitArrayToString(bitString)}");

            //return (bitString[0] & 0x30) == 0x30; //se i bits 4 e 5 sono a 11 non è inizializzato
            return (bitString[4] && bitString[5]);
        }

        #endregion

        #region metodi per ripristino valvola e reset stato batterie

        // Se i bit 4 e 5 valgono 01 o 10 il meter è MAINTEINANCE
        private bool IsDeviceInMainteinanceMode()
        {
            LoggerManager.Info($"ID {anagrafica.IDTLT} - Check configuration status (Maintenance Mode)");
            if (!AskValue(DlmsObjectId.GasDeviceStatus, DlmsAttributeId.Attr2, out object obj))
            {
                throw new FormatException();
            }
            BitArray bitString = (BitArray)obj;  //sono 4 bytes 
            LoggerManager.Info($"ID {anagrafica.IDTLT} - Device status: {BitArrayHelper.BitArrayToString(bitString)}");

            //return (((bitString[0] & 0x10) == 0x10) || ((bitString[0] & 0x20) == 0x20));
            return ((!bitString[4] && bitString[5]) || (bitString[4] && !bitString[5]));
        }

        //private bool isValveStateOpen()
        //{
        //    LoggerManager.Info($"ID {anagrafica.IDTLT} - Check valve status");
        //    object obj;
        //    if (!AskValue(DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr2, out obj))
        //    {
        //        throw new Exception();
        //    }
        //    bool res = (bool)obj;
        //    LoggerManager.Info($"ID {anagrafica.IDTLT} - Valve status: {res}");
        //    return !res;
        //}

        //private bool DeviceMainteinanceMode()
        //{
        //    LoggerManager.Info($"ID {anagrafica.IDTLT} - Device mainteinance mode");
        //    DataParametersBuilder methodParamList = new DataParametersBuilder();
        //    methodParamList.Clear();
        //    methodParamList.AddLongUnsigned(2); //Script 1: Change Mode ACTIVE > MAINTEINANCE
        //    DlmsResult result = MethodInvoke(DlmsObjectId.ItronFunctionChangeMode, DlmsMethodId.Method1, methodParamList.Lista);
        //    LoggerManager.Info($"ID {anagrafica.IDTLT} result: {result}");
        //    return result == DlmsResult.Success;
        //}

        //////0 ref method
        ////private bool BatteryReset()
        ////{
        ////    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Battery counter reset");
        ////    DataParametersBuilder methodParamList = new DataParametersBuilder();
        ////    methodParamList.AddLongUnsigned(1); //Script 1: unico script
        ////    DlmsResult result = MethodInvoke(DlmsObjectId.ItronFunctionBatteryChangeMB, DlmsMethodId.Method1, methodParamList.Lista);
        ////    LoggerManager.Info($"ID {anagrafica.IDTLT} result: {result}");
        ////    return result == DlmsResult.Success;
        ////}

        //////0 ref method
        ////private bool ValveReconnect()
        ////{
        ////    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Valve reconnect");
        ////    DataParametersBuilder methodParamList = new DataParametersBuilder();
        ////    methodParamList.AddInteger(0); //Script 0: un solo valore di defualt
        ////    DlmsResult result = MethodInvoke(DlmsObjectId.DisconnectControlObject, DlmsMethodId.Method2, methodParamList.Lista);
        ////    LoggerManager.Info($"ID {anagrafica.IDTLT} result: {result}");
        ////    return result == DlmsResult.Success;
        ////}

        #endregion
    }

    // ========================================================================================================================
    // ===                                                                                                                  ===
    // ===                                                 C O M M A N D S                                                  ===
    // ===                                                                                                                  ===
    // ========================================================================================================================
    public class ItronGallusAlfaDlmsCommandsFromMdmTnv : ItronDlmsCommandsFromMdmTnv
    {
        public ItronGallusAlfaDlmsCommandsFromMdmTnv(DlmsItronGallusStrategyTnv strategy)
            : base(strategy) { }

        protected override List<DlmsRequestData> Command_PDR(string sPDRcode)
        {
            if (sPDRcode.Length > 14)
            {
                LoggerManager.Warn($"Bad Format for PDR id, max length is 14: '{sPDRcode}' is {sPDRcode.Length}");
                return null;
            }

            //Istanzio la lista dei comandi
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();

            //Inserisco il comando di passaggo a stato Manutenzione
            dpb.AddLongUnsigned(2); //Script 2: Change Mode ACTIVE > MAINTEINANCE
            lRequests.Add(new DlmsActionRequestData(DlmsObjectId.ItronFunctionChangeMode, DlmsMethodId.Method1, dpb.Lista));

            //Inserisco il comando di modifica PDR
            dpb.Clear();
            dpb.AddOctetString(Encoding.ASCII.GetBytes(sPDRcode));
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.Pdr, DlmsAttributeId.Attr2, dpb.Lista));

            //Inserisco il comando di passaggio a stato Normale
            dpb.Clear();
            dpb.AddLongUnsigned(3); //Script 1: change Mode NON CONFIGURED -> ACTIVE, Script 3: change Mode MAINTENANCE -> ACTIVE
            lRequests.Add(new DlmsActionRequestData(DlmsObjectId.ItronFunctionChangeMode, DlmsMethodId.Method1, dpb.Lista));
            return lRequests;
        }

        protected override List<DlmsRequestData> CommandSetPGV(string bits, UInt16 DaysWithoutComm, UInt32 TamperingAttempts)
        {
            //Ad es. 1100100000000000;FFFF;FFFFFFFF 
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddLongUnsigned(Convert.ToUInt16(bits, 2));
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

        protected override void SetAuthenticationParameter(DataParametersBuilder dpb, byte n)
        {
            dpb.AddEnum(n);
        }
    }

    public class ItronGallusDlmsCommandsFromMdmTnv : ItronGallusAlfaDlmsCommandsFromMdmTnv
    {
        public ItronGallusDlmsCommandsFromMdmTnv(DlmsItronGallusStrategyTnv strategy)
            : base(strategy) { }

        public override List<DlmsRequestData> CommandDisconnectControl(PreProtected_DisconnectControl mcr)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            try
            {
                switch (mcr.Operation.ToUpper())
                {
                    case "CC":
                        //Comando Chiusura
                        //Date and time for valve disconnection
                        {
                            //L'ordine in cui devono  essere inviati i comandi è diverso sda quello usato negli AEM.
                            //Qui prima devo settare l'attributo 2 che invoca lo script e poi l'attributo 4 che imposta la data di chiusura 
                            DlmsUniTsPxxDataManagerTnv.DlmsScript script = new DlmsUniTsPxxDataManagerTnv.DlmsScript("0.0.10.0.106.255", (UInt16)(mcr.ClosingWithSnapshot ? 3 : 1));
                            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr2, script.AsParametersList));

                            List<DlmsDataParameter> x = DlmsUnitsStrategyTnv.BuildParametersForActivationDate(mcr.ActivationDate);
                            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr4, x));
                        }
                        break;
                    case "AR":
                        //Abilita riapertura
                        {
                            //Remote reconnection  of the valve
                            DlmsUniTsPxxDataManagerTnv.DlmsScript script = new DlmsUniTsPxxDataManagerTnv.DlmsScript("0.0.10.0.106.255", 2);
                            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr2, script.AsParametersList));

                            List<DlmsDataParameter> x = DlmsUnitsStrategyTnv.BuildParametersForActivationDate(mcr.ActivationDate);
                            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr4, x));

                            //Ending date and time for the time interval of the valve reconnection
                            dpb = new DataParametersBuilder();
                            dpb.Add((UInt16)(mcr.OpenValidityTime == 0 ? 0xFFFF : mcr.OpenValidityTime));
                            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.OpeningCommandDurationValidity, DlmsAttributeId.Attr2, dpb.Lista));
                        }
                        break;
                    default:
                        LoggerManager.Warn($"ID {mcr.IDTLT} - Command '{mcr.Operation.ToUpper()}' not implemented");
                        lRequests = null;
                        break;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Exception {ex} - Message {ex.Message}");
                lRequests = null;
            }
            return lRequests;
        }
    }

    public class ItronGallusCellDlmsCommandsFromMdmTnv : ItronGallusDlmsCommandsFromMdmTnv
    {
        public ItronGallusCellDlmsCommandsFromMdmTnv(DlmsItronGallusStrategyTnv strategy)
            : base(strategy) { }

        protected override List<DlmsRequestData> CommandResetEventMetrological()
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddInteger(0);
            DlmsRequestData tmp = new DlmsActionRequestData(DlmsObjectId.EventLog2, DlmsMethodId.Method1, dpb.Lista);
            lRequests.Add(tmp);
            return lRequests;
        }

    }

    // ========================================================================================================================
    // ===                                                                                                                  ===
    // ===                         I T R O N    G A L L U S    O B J E C T S    P R O P E R T I E S                         ===
    // ===                                                                                                                  ===
    // ========================================================================================================================
    //public static class DlmsObjectInfoItronGallusTnv
    //{
    //    private static Dictionary<DlmsObjectId, DlmsObjectProperties> _objectsPropertiesBase;
    //    private static Dictionary<DlmsObjectId, DlmsObjectProperties> _objectsProperties02016;

    //    static DlmsObjectInfoItronGallusTnv()
    //    {
    //        _objectsPropertiesBase = new Dictionary<DlmsObjectId, DlmsObjectProperties>();
    //        _objectsProperties02016 = new Dictionary<DlmsObjectId, DlmsObjectProperties>();
    //        //Inizializzo array di tipo per il Gallus base
    //        //---------------------------------------------------------------  C L A S S E  1  -------------------------------------
    //        _objectsPropertiesBase.Add(DlmsObjectId.Pdr, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.OctetString }));
    //        _objectsPropertiesBase.Add(DlmsObjectId.Model_Identifier, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.OctetString }));
    //        //---------------------------------------------------------------  C L A S S E  3  -------------------------------------
    //        _objectsPropertiesBase.Add(DlmsObjectId.GasDeviceStatus, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.BitString, DlmsDataType.Array }));
    //        //---------------------------------------------------------------  C L A S S E  9  -------------------------------------
    //        _objectsPropertiesBase.Add(DlmsObjectId.ItronFunctionChangeMode, new DlmsObjectProperties(DlmsClass.C0009, new DlmsDataType[] { DlmsDataType.OctetString, DlmsDataType.Array }));
    //        _objectsPropertiesBase.Add(DlmsObjectId.ItronFunctionBatteryChangeMB, new DlmsObjectProperties(DlmsClass.C0009, new DlmsDataType[] { DlmsDataType.OctetString, DlmsDataType.Array }));

    //        //Inizializzo array di tipo per il Gallus versione 02016
    //        //---------------------------------------------------------------  C L A S S E  3  -------------------------------------
    //        _objectsProperties02016.Add(DlmsObjectId.CCbatteryremain, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned }));
    //        _objectsProperties02016.Add(DlmsObjectId.BatteryResidual, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned }));
    //        //---------------------------------------------------------------  C L A S S E  7  -------------------------------------
    //        //_objectsProperties02016.Add(DlmsObjectId.Itron_Event_Log_Met_Par, new DlmsObjectProperties(DlmsClass.C0007, null));
    //        //_objectsProperties02016.Add(DlmsObjectId.Itron_Event_Log_Mid, new DlmsObjectProperties(DlmsClass.C0007, null));
    //        //_objectsProperties02016.Add(DlmsObjectId.Itron_Event_Log_Non_Mid, new DlmsObjectProperties(DlmsClass.C0007, null));
    //    }

    //    public static DlmsObjectProperties GetInfo_A(DlmsObjectId objId)
    //    {
    //        DlmsObjectProperties oResult;
    //        _objectsPropertiesBase.TryGetValue(objId, out oResult);
    //        return oResult;
    //    }
    //    public static DlmsObjectProperties GetInfo_B(DlmsObjectId objId)
    //    {
    //        DlmsObjectProperties oResult;
    //        if (_objectsProperties02016.TryGetValue(objId, out oResult))
    //            return oResult;
    //        return GetInfo_A(objId);
    //    }
    //}
}
