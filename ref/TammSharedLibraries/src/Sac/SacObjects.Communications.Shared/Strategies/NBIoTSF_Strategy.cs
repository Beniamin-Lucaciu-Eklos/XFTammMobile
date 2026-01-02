using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SACObjects.Communications.Protocols.NBIoTSFProtoStructs;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public class NBIoTSF_Strategy : BaseStrategy, IPacketEncode, IPacketDecode
    {
        private NBIoTSFDataManager dataManager;
        private byte packetCounter = 1;

        public NBIoTSF_Strategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica) : base(protocol, anagrafica, null)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            BaseDataMan = null;
            dataManager = new NBIoTSFDataManager(anagrafica.OFGC, remoteZoneCode, remoteZoneCode);
            if ((baseProtocol != null) && (baseProtocol.Anagrafica == null))
            {
                baseProtocol.Anagrafica = anagrafica;
            }
        }

        #region  implementazione di IPacketDecode

        public string Id { get { return anagrafica.IDTLT; } }
        public string KPDR { get { return anagrafica.KPDR; } }


        //Qui dentro devo fare la decode del singolo pacchetto. L'array di bytes dovrebbe arrivare nel campo payload
        public IStrategyResult DecodeSinglePayload(PushMessage dataMessage)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.GasMeter);
            try
            {
                sr.IDTLT = anagrafica.IDTLT; //Mi sa che questo viene sovrascritto nella estrazione della push
                //sr.InternalInfo.Anagrafica = anagrafica;
                sr.CommunicationStartTime = dataManager.BaseTime.ConvertUTCToRemoteTime(dataMessage.UtcTimestamp);
                sr.CommunicationEndTime = sr.CommunicationStartTime;
                sr.MeterInfo.RxBytes = dataMessage.Payload.Length;
                sr.MeterInfo.RxPackets = 1;
                sr.MeterInfo.ClockDisplacement = 0; //Nel caso di Report registration viene sovrascritto.
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Exception working with push data: {ex.Message}", ex);
                return null;
            }

            if (dataMessage is CommandResponseMessage)
            {
                return decodeSinglePayloadAsResp((CommandResponseMessage)dataMessage, sr);
            }
            //Questa non è più usata perchè SF non ha più le richieste dirette via Web Service
            else if (dataMessage is ResponseDirect)
            {
                return decodeSinglePayloadAsDirectResp((ResponseDirect)dataMessage, sr);
            }
            else
            {
                return decodeSinglePayloadAsPush(dataMessage, sr);
            }
        }

        #endregion

        #region  altri metodi per la implementazione di IPacketDecode

        private IStrategyResult decodeSinglePayloadAsPush(PushMessage dataMessage, IStrategyResult sr)
        {
            if ((dataMessage.Payload != null) && (dataMessage.Payload.Length > 0))
            {
                NBIoTSFGeneralPacket currPacket = ((NBIoTSFProtocol)baseProtocol).createPacket(dataMessage.Payload, anagrafica.Profile.KEY_MANAGEMENT, anagrafica.Profile.KEY_GARANTE);
                if (currPacket == null)
                {
                    sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
                    return sr;
                }
                sr.CurrentDeviceConfiguration.Encryption = ((NBIoTSFProtocol)baseProtocol).encryption ? "ENC" : "CLEAR";

                if (currPacket.isAPush())
                {
                    if (!currPacket.ExtractData(sr))
                    {
                        //In caso di fallimento della estrazione si potrebbe trattare di un pacchetto malformato
                        LoggerManager.Error($"ID {anagrafica.IDTLT} - Error while extracting data for push from {dataMessage.Collector} at {dataMessage.UtcTimestamp}");
                        sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
                    }
                }
                else
                {
                    //Ricevo una response in una Push. Che faccio? Lo processo lo stesso? 
                    //No, perchè non ho il ticket del comando. Per adesso emetto un log con l'errore,
                    //ma non posso nemmeno mettere un non ok nel communication result.
                    LoggerManager.Error($"ID {anagrafica.IDTLT} - Message type ACK doesn't match with struct type");
                }
            }
            else
            {
                //E' arrivata una push con payload vuoto. Che faccio?
                LoggerManager.Error($"ID {anagrafica.IDTLT} - empty payload received");
                sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
            }
            return sr;
        }

        bool respCRCError = false;
        private IStrategyResult decodeSinglePayloadAsResp(CommandResponseMessage dataMessage, IStrategyResult sr)
        {
            MeterCommandResult mcr = new MeterCommandResult();
            mcr.Ticket = dataMessage.Tkt;
            mcr.FC = dataMessage.FC;
            mcr.LastCMDD = dataMessage.LastOfTkt;
            mcr.DataExe = dataManager.BaseTime.ConvertUTCToRemoteTime(dataMessage.UtcTimestamp);
            if (mcr.DataExe == DateTime.MinValue)
                mcr.DataExe = dataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);
            mcr.Esito = dataMessage.ResponseStatus;

            if ((dataMessage.Payload != null) && (dataMessage.Payload.Length > 0))
            {
                NBIoTSFGeneralPacket currPacket = ((NBIoTSFProtocol)baseProtocol).createPacket(dataMessage.Payload, anagrafica.Profile.KEY_MANAGEMENT, anagrafica.Profile.KEY_GARANTE);
                if (currPacket == null)
                {
                    sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
                    mcr.Esito = StatoComando.Pending;
                    sr.CommandResults.Add(mcr);
                    respCRCError = true;
                    return sr;
                }
                sr.CurrentDeviceConfiguration.Encryption = ((NBIoTSFProtocol)baseProtocol).encryption ? "ENC" : "CLEAR";

                mcr.Esito = StatoComando.Ko;
                if (currPacket.isAnAckMessage())
                {
                    mcr.Esito = StatoComando.Ok;

                    //Se nel payload c'è effettivamente un ack sovrascrivo lo stato comando
                    if (currPacket.isAResponseToWrite())
                    {
                        if (((currPacket.structID == NBIoTSFObjId.FrmwDwldInit) || (currPacket.structID == NBIoTSFObjId.FrmwSegmentDwld) || (currPacket.structID == NBIoTSFObjId.FirmwareRun)) && (respCRCError))
                        {
                            mcr.Esito = StatoComando.Pending;
                        }
                    }

                    if (currPacket.isAResponseToRead())
                    {
                        if (!currPacket.ExtractData(sr))
                        {
                            //In caso di fallimento della estrazione si potrebbe trattare di un pacchetto malformato
                            LoggerManager.Error($"ID {anagrafica.IDTLT} - Error while extracting data for push from {dataMessage.Collector} at {dataMessage.UtcTimestamp}");
                            sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
                            mcr.Esito = StatoComando.Ko;
                        }

                        //Se ho ricevuto una risposta alla richiesta dello stato della valvola allora ho letto i dati della MeterInfo
                        if (currPacket.structID == NBIoTSFObjId.ValveControl)
                            sr.ComunicInfo.parameters = ComInfo.PeriodicDataRead.Done;
                    }
                }

                if (mcr.Esito == StatoComando.Ko)
                    LoggerManager.Error($"ID {anagrafica.IDTLT} - Error in execution of command {dataMessage.CMDK} with tkt {dataMessage.Tkt}");
            }
            else
            {
                //E' arrivata una push con payload vuoto. Che faccio? 
                //Devo anche aggiungere un esito Ko del comando.
                LoggerManager.Error($"ID {anagrafica.IDTLT} - empty payload received");
                sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
            }
            sr.CommandResults.Add(mcr);
            return sr;
        }

        //Questa non è più usata perchè SF non ha più le richieste dirette via Web Service
        private IStrategyResult decodeSinglePayloadAsDirectResp(ResponseDirect dataMessage, IStrategyResult sr)
        {
            NBIoTSFGeneralPacket currPacket = ((NBIoTSFProtocol)baseProtocol).createPacket(dataMessage.Payload, anagrafica.Profile.KEY_MANAGEMENT, anagrafica.Profile.KEY_GARANTE);
            if (currPacket == null)
            {
                sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
                return sr;
            }
            sr.CurrentDeviceConfiguration.Encryption = ((NBIoTSFProtocol)baseProtocol).encryption ? "ENC" : "CLEAR";

            //Se nel payload c'è effettivamente un ack sovrascrivo lo stato comando
            switch (currPacket.structID)
            {
                case NBIoTSFObjId.MoneyParameter:
                    if (currPacket.controlCode == NBIoTSFControlCode.WriteAck)
                    {
                        //E' la risposta al write della money parameter.
                        //Salvo il dato in configurazione. Solo se è un ACK!
                        if (sr.CurrentDeviceConfiguration.PrePayment == null)
                            sr.CurrentDeviceConfiguration.PrePayment = new PrePaymentGroup();

                        int? balance = BitConverter.ToInt32(dataMessage.AddInfo, 0);
                        sr.CurrentDeviceConfiguration.PrePayment.balance = balance;
                    }
                    break;
            }
            return sr;
        }

        #endregion

        #region richieste e comandi da inviare durante la sessione
        public List<PreProtected_BaseRequest> GenerateRequests(IEnumerable<IStrategyResult> results, bool DaysLimitationActive, bool FlagCF20SkipActive)
        {
            List<PreProtected_BaseRequest> requests = new List<PreProtected_BaseRequest>();

            //Se nella push c'è stato un errore (di CRC) non posso sapere se era cifrata o meno, e non ho 
            //fatto correttamente l'estrazione perciò non posso sapere se devo inserire comandi per il meter.
            if (results.First().CommunicationResult != MeterCommunicationResult.OK_OK)
                return requests;

            if (!results.First().CurrentDeviceConfiguration.DeviceStatus.HasValue)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Missing value for device status");
                return requests;
            }

            switch (results.First().CurrentDeviceConfiguration.DeviceStatus)
            {
                case 0:
                    break;

                case 1:
                    break;

                case 2:
                    requests.AddRange(RequestsForPeriodicData(results));
                    break;

                default:
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Invalid value {results.First().CurrentDeviceConfiguration.DeviceStatus.Value} for device status");
                    return requests;
            }

            if (results.Any(sr => !string.IsNullOrEmpty(sr.CurrentDeviceConfiguration.Encryption) && sr.CurrentDeviceConfiguration.Encryption == "ENC"))
            {
                foreach (PreProtected_BaseRequest pbr in requests)
                    pbr.Encryption = "ENC";
            }
            return requests;
        }


        private List<PreProtected_BaseRequest> RequestsForPeriodicData(IEnumerable<IStrategyResult> srList)
        {
            List<PreProtected_BaseRequest> Result = new List<PreProtected_BaseRequest>();

            PeriodicUpdate periods = GetAskDataPeriods();
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Periodic data to read: {periods}");
            if (periods.HasFlag(PeriodicUpdate.Informations))
            {
                Result.AddRange(PacketsForMeterInformation());
            }
            if (periods.HasFlag(PeriodicUpdate.Parameters))
            {
                Result.AddRange(PacketsForMeterConfigurationParameters(srList));
            }

            return Result;
        }

        private List<PreProtected_BaseRequest> PacketsForMeterInformation()
        {
            List<PreProtected_BaseRequest> result = new List<PreProtected_BaseRequest>();
            return result;
        }

        private List<PreProtected_BaseRequest> PacketsForMeterConfigurationParameters(IEnumerable<IStrategyResult> srList)
        {
            List<PreProtected_BaseRequest> result = new List<PreProtected_BaseRequest>();
            //Potrebbe accadere che alla precedente comunicazione ho inviato il comando, 
            //alla comunicazione attuale ho ottenuto la risposta e quindi non è necessario inserire di nuovo il comando
            if (srList.All(sr => sr.CurrentDeviceConfiguration.ValveStatus == null))
            {
                result.AddRange(RequestsForGetParams(new List<string>(new string[] { "Valve" })));
            }
            return result;
        }

        private List<PreProtected_BaseRequest> RequestsForDbases()
        {
            List<PreProtected_BaseRequest> Result = new List<PreProtected_BaseRequest>();

            //Per adesso metto le ultime 24 ore. Poi rivedere le date.
            DateTime endDate = DateTime.Now; //qui poi vediamo il fuso e fino a quando devo chiedere
            DateTime startDate = endDate.AddDays(-1);

            LoggerManager.Info($"ID {anagrafica.IDTLT} - Building command Ask Dbases between {startDate} and {endDate}");
            PreProtected_AskDbases askDbasesPacket = new PreProtected_AskDbases();//
            askDbasesPacket.IDTLT = anagrafica.IDTLT;
            askDbasesPacket.StartDate = startDate;
            askDbasesPacket.EndDate = endDate;
            askDbasesPacket.TipoComando = TipoComando.Unsolicited;
            //askDbasesPacket.Ticket = Guid.NewGuid().ToString();

            Result.Add(askDbasesPacket);

            return Result;
        }

        private List<PreProtected_BaseRequest> RequestsForGetParams(List<string> paramsList)
        {
            List<PreProtected_BaseRequest> Result = new List<PreProtected_BaseRequest>();
            foreach (string param in paramsList)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Building request for param '{param}'");
                PreProtected_DataRequest dataRequest = new PreProtected_DataRequest();
                dataRequest.IDTLT = anagrafica.IDTLT;
                dataRequest.TipoComando = TipoComando.Unsolicited;
                dataRequest.request = param;

                Result.Add(dataRequest);
            }
            return Result;
        }

        private List<PreProtected_BaseRequest> RequestsForOneToTwoSwitch(byte newMode)
        {
            List<PreProtected_BaseRequest> Result = new List<PreProtected_BaseRequest>();

            PreProtected_OperationMode opMode = new PreProtected_OperationMode();
            opMode.IDTLT = anagrafica.IDTLT;
            opMode.operationMode = newMode;

            opMode.TipoComando = TipoComando.Unsolicited;
            opMode.Ticket = new Guid();

            Result.Add(opMode);

            return Result;
        }

        #endregion

        #region post process risultati della chiamata
        public void PostProcessResults(List<IStrategyResult> results)
        {
            firmwareUpgradeProgressCalculate(results);
        }


        /// <summary>
        /// This method is used to calculate firmware download progress.
        /// It calculates progress as the number of packets SENT to the meter and for wich the meter answered OK
        /// divided by the total number of packets to be sent to the meter
        /// </summary>
        /// <param name="results"></param>
        private void firmwareUpgradeProgressCalculate(List<IStrategyResult> results)
        {
            if (results.Count == 0)
                return;
            //TODO: eliminare questa query e portarsi nelle internal info della strategy l'informazione sul campo COM dei comandi gestiti

            IComandiDB comandiDB = SacApplication.Current.GetComandiDB();

            List<IComando> frmwCommands = comandiDB.GetComandi(null, results[0].IDTLT, new List<StatoComando>() { StatoComando.Pending, StatoComando.InProgress });
            IComando cmd;
            try
            {
                cmd = frmwCommands.SingleOrDefault(t => t.COM == "Preprotetto per DownloadFirmware");
                if (cmd == null) //There is no firmware upgrade in progress.
                    return;
            }
            catch (Exception)     //There is more than one firmware upgrade in progress for the same device. It should be impossible.
            {
                LoggerManager.Warn($"Id {results[0].IDTLT} - Detected more than one firmware upgrade commands");
                return;
            }

            try
            {
                Guid frmwCmdTkt = cmd.TKT;
                int frmwCmdTotPackets = cmd.Details.Count;
                //Estrazione coppie (MeterInfo)-(Massimo FC del tkt di aggiornamento FW)
                Tuple<MeterInfo, int?>[] xx = results.Select(v => new Tuple<MeterInfo, int?>(v.MeterInfo, v.CommandResults.Where(c => c.Ticket == frmwCmdTkt && c.Esito == StatoComando.Ok).Max(t => t.FC))).ToArray();
                int? maxs = xx.Select(t => t.Item2).Max();
                if (maxs.HasValue)
                {
                    maxs++; //da 0 based a 1 based
                    string status = $"{maxs}/{frmwCmdTotPackets}";
                    foreach (MeterInfo mi in xx.Where(t => t.Item2.HasValue).Select(t => t.Item1))
                        mi.DownloadStatus = status;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Warn($"ID {results[0].IDTLT} - Failed to extract firmware upgrade % for: {ex.Message}");
            }
        }

        #endregion post process risultati della chiamata

        #region metodi di richiesta

        private bool askForHourlyRecords(byte packetCounter, byte startHour, byte endHour, bool encryption)
        {
            return ((NBIoTSFProtocol)baseProtocol).askForHourlyRecords(packetCounter, startHour, endHour, encryption);
        }

        private bool askForDailyRecords(byte packetCounter, byte startDay, byte endDay, bool encryption)
        {
            return ((NBIoTSFProtocol)baseProtocol).askForDailyRecords(packetCounter, startDay, endDay, encryption);
        }

        private bool askForParameter(byte packetCounter, NBIoTSFObjId structID, bool encryption)
        {
            return ((NBIoTSFProtocol)baseProtocol).askForParameter(packetCounter, structID, encryption);
        }

        #endregion

        #region metodo di set

        private bool setAlertLimit(byte packetCounter, uint limit, bool encryption)
        {
            return ((NBIoTSFProtocol)baseProtocol).setAlertLimit(packetCounter, limit, encryption);
        }

        private bool setServerAddr(byte packetCounter, IPAddress ipAdd, ushort port, bool primary, bool encryption)
        {
            return ((NBIoTSFProtocol)baseProtocol).setServerAddr(packetCounter, ipAdd, port, primary, encryption);
        }

        private bool reportParamSettings(byte packetCounter, DateTime dataStart, ushort periodInHour, ushort timeoutInSeconds, byte retries, bool encryption)
        {
            return ((NBIoTSFProtocol)baseProtocol).reportParamSettings(packetCounter, dataStart, periodInHour, timeoutInSeconds, retries, encryption);
        }

        private bool setMoneyParameter(byte packetCounter, DateTime timeStamp, uint remainingGasConsumption, uint newBalance, bool encryption)
        {
            return ((NBIoTSFProtocol)baseProtocol).setMoneyParameter(packetCounter, timeStamp, remainingGasConsumption, newBalance, encryption);
        }

        #endregion

        #region metodi di action

        private bool disconnectControl(byte packetCounter, byte controlAction, bool encryption)
        {
            return ((NBIoTSFProtocol)baseProtocol).disconnectControl(packetCounter, controlAction, encryption);
        }

        private bool operationModeChange(byte packetCounter, byte newMode, bool encryption)
        {
            return ((NBIoTSFProtocol)baseProtocol).operationModeChange(packetCounter, newMode, encryption);
        }

        private bool firmwareDownloadInitiate(byte packetCounter, ushort numbOfPackets, bool encryption)
        {
            return ((NBIoTSFProtocol)baseProtocol).firmwareDownloadInitiate(packetCounter, numbOfPackets, encryption);
        }

        //In realtà il file del firmware non contiene il vero e proprio firmware. Il file è formatoda una sequenza
        //di righe ed ogni riga contiene il payload del pacchetto da inviare al meter. All'inizio della riga c'è
        //il numero d'ordine del segmento e la lunghezza del segmento, pertanto, non è necessario inserirli nel 
        //pacchetto da inviare al meter.
        private bool sendFirmwareSegment(byte packetCounter, byte[] segment, bool encryption)
        {
            return ((NBIoTSFProtocol)baseProtocol).sendFirmwareSegment(packetCounter, segment, encryption);
        }

        private bool firmwareRun(byte packetCounter, byte partitionNumber, bool encryption)
        {
            return ((NBIoTSFProtocol)baseProtocol).firmwareRun(packetCounter, partitionNumber, encryption);
        }

        #endregion metodi di action

        #region implementazione di IPacketEncode

        public int BuildPreProtectedManagementCommand(PreProtected_BaseRequest mcr)
        {
            if (!BuildPacketsFor(mcr, packetCounter))
            {
                return -1;
            }
            return 0;
        }

        private bool BuildPacketsFor(PreProtected_BaseRequest mcr, byte packetCounter)
        {
            bool retVal = true;
            if (mcr is PreProtected_AskDbases)
            {
                retVal = BuildPacketsFor_AskDbase((PreProtected_AskDbases)mcr, packetCounter);
            }
            //else if (mcr is PreProtected_SetRIFTEL20) //Attenzione! anche qui l'ordine è importante perchè riftel20 deriva da riftel10
            //{
            //    retVal = BuildPacketsFor_SetRIFTEL((PreProtected_SetRIFTEL20)mcr, packetCounter, false);
            //}
            //else if (mcr is PreProtected_SetRIFTEL10)
            //{
            //    retVal = BuildPacketsFor_SetRIFTEL((PreProtected_SetRIFTEL10)mcr, packetCounter, true);
            //}
            else if (mcr is PreProtected_DisconnectControl)
            {
                retVal = BuildPacketsFor_DisconnectControl((PreProtected_DisconnectControl)mcr, packetCounter);
            }
            else if (mcr is PreProtected_DataRequest)
            {
                retVal = BuildPacketsFor_DataRequest((PreProtected_DataRequest)mcr, packetCounter);
            }
            //else if (mcr is PreProtected_AutoConnect)
            //{
            //    retVal = BuildPacketsFor_AutoConnect((PreProtected_AutoConnect)mcr, packetCounter);
            //}
            else if (mcr is PreProtected_OperationMode)
            {
                retVal = BuildPacketsFor_OperationMode((PreProtected_OperationMode)mcr, packetCounter);
            }
            else if (mcr is PreProtected_MoneyParameters)
            {
                retVal = BuildPacketsFor_MoneyParameters((PreProtected_MoneyParameters)mcr, packetCounter);
            }
            else if (mcr is PreProtected_MoneyRecharge)
            {
                retVal = BuildPacketsFor_MoneyRecharge((PreProtected_MoneyRecharge)mcr, packetCounter);
            }
            if (mcr is PreProtected_DownloadFirmware)
            {
                return BuildPacketsFor_DownloadFirmware((PreProtected_DownloadFirmware)mcr);
            }
            packetCounter++;
            return retVal;
        }


        private bool BuildPacketsFor_AskDbase(PreProtected_AskDbases mcr, byte packetCounter)
        {
            //Qui, in qualche modo devo arrivare a fare la send sul device tramite il protocollo.
            //Per adesso metto 0-23 ma poi dovrò fare in modo da leggere data inizio e data fine dalla mcr
            //Mi dicono che i record orari possono essere letti solo da locale. Per adesso tolgo la richiesta.
            //askForHourlyRecords(packetCounter++, 0, 23);

            //Qui le date le prendo da mcr? O devo verifcare la presenza dei giornalieri nel database?
            //Per adesso le calcolo in maniera molto semplice (si fa per dire).

            //byte[][] dates = dailyReportDaysToQuery();
            //foreach(byte[] days in dates)
            //{
            //    askForDailyRecords(mcr.IDTLT, packetCounter++, (byte)days[0], (byte)days[1]);
            //}

            byte[] days = dailyReportDaysToQuery();
            if (days != null)
            {
                bool encryption = !string.IsNullOrEmpty(mcr.Encryption) && mcr.Encryption == "ENC";
                askForDailyRecords(packetCounter, days[0], days[1], encryption);
            }
            //setAlertLimit(packetCounter++, 5000);

            return true;
        }

        private bool BuildPacketsFor_DisconnectControl(PreProtected_DisconnectControl mcr, byte packetCounter)
        {
            byte controlAction = 0; //(0: open,     1: close)
            if ((string.Compare(mcr.Operation, "CC") == 0) || (string.Compare(mcr.Operation, "CAP") == 0))
            {
                controlAction = 1;
            }

            bool encryption = !string.IsNullOrEmpty(mcr.Encryption) && mcr.Encryption == "ENC";
            return disconnectControl(packetCounter, controlAction, encryption);
        }

        private byte[] dailyReportDaysToQuery()
        {
            byte[] retVal = null;
            int daysToAsk = 5;
            DateTime today = DateTime.Today;
            DateTime endDate = today.AddDays(-1);
            DateTime startDate = endDate.AddDays(-daysToAsk);
            if (startDate.Month == endDate.Month)
            {
                retVal = new byte[] { (byte)startDate.Day, (byte)endDate.Day };
            }
            else
            {
                if (endDate.Day > 1)
                {
                    startDate = new DateTime(endDate.Year, endDate.Month, 1);
                    retVal = new byte[] { (byte)startDate.Day, (byte)endDate.Day };

                }
            }
            return retVal;
        }

        private bool BuildPacketsFor_DataRequest(PreProtected_DataRequest mcr, byte packetCounter)
        {
            NBIoTSFObjId structID = NBIoTSFObjId.NullStruct;
            switch (mcr.request)
            {
                case "Valve":
                    structID = NBIoTSFObjId.ValveControl;
                    break;

                case "Money":
                    structID = NBIoTSFObjId.MoneyParameter;
                    break;

                default:
                    LoggerManager.Error($"ID {anagrafica.IDTLT} - Request for object '{mcr.request}' is not implemented");
                    return false;
            }

            bool encryption = !string.IsNullOrEmpty(mcr.Encryption) && mcr.Encryption == "ENC";
            askForParameter(packetCounter, structID, encryption);

            return true;
        }

        //private bool BuildPacketsFor_SetRIFTEL(PreProtected_SetRIFTEL10 mcr, byte packetCounter, bool primary)
        //{
        //    bool encryption = !string.IsNullOrEmpty(mcr.Encryption) && mcr.Encryption == "ENC";
        //    setServerAddr(packetCounter, mcr.address, mcr.port, primary, encryption);
        //    return true;
        //}

        //private bool BuildPacketsFor_AutoConnect(PreProtected_AutoConnect mcr, byte packetCounter)
        //{
        //    if ((mcr.cwArray == null) || (mcr.cwArray.Length < 1))
        //    {
        //        LoggerManager.Error("Wrong command format");
        //        return false;
        //    }


        //    //F;3600;AAAA;MM;GG;W;02;30;00;00;00;00
        //    //Prendo solo l'ora di partenza ed il timeout in secondi. Questi non devono avere wildcards
        //    if ((mcr.cwArray[0].start_hour == 0xFF) || (mcr.cwArray[0].start_minute == 0xFF))
        //    {
        //        LoggerManager.Error("Wrong command format: first date: year, month, day hour and minutes can't be wildcards");
        //        return false;
        //    }

        //    //Uso la durata come period deve essere pari ad un numero intero di ore
        //    if (mcr.cwArray[0].intervalInSeconds % 3600 != 0)
        //    {
        //        LoggerManager.Error("Wrong command format: interval must be an integer number of hours");
        //        return false;
        //    }

        //    //Confeziono la data start partendo da oggi all'ora indicata nel comando
        //    DateTime dataStart = DateTime.Today.AddHours(mcr.cwArray[0].start_hour);
        //    if (mcr.cwArray[0].start_minute != 0)
        //        dataStart = dataStart.AddMinutes(mcr.cwArray[0].start_minute);

        //    ushort periodInHour = (ushort)(mcr.cwArray[0].intervalInSeconds / 3600);

        //    ushort timeoutInSeconds = 30;
        //    byte retries = 3;

        //    bool encryption = !string.IsNullOrEmpty(mcr.Encryption) && mcr.Encryption == "ENC";
        //    reportParamSettings(packetCounter, dataStart, periodInHour, timeoutInSeconds, retries, encryption);

        //    return true;
        //}

        private bool BuildPacketsFor_OperationMode(PreProtected_OperationMode mcr, byte packetCounter)
        {
            if (!Enum.IsDefined(typeof(OperationMode), mcr.operationMode))
                return false;
            bool encryption = !string.IsNullOrEmpty(mcr.Encryption) && mcr.Encryption == "ENC";
            operationModeChange(packetCounter, mcr.operationMode, encryption);
            return true;
        }

        private bool BuildPacketsFor_MoneyParameters(PreProtected_MoneyParameters mcr, byte packetCounter)
        {
            bool encryption = !string.IsNullOrEmpty(mcr.Encryption) && mcr.Encryption == "ENC";
            setMoneyParameter(packetCounter, mcr.TimeStamp, mcr.RemainingGasConsumption, mcr.NewBalance, encryption);
            return true;
        }

        private bool BuildPacketsFor_MoneyRecharge(PreProtected_MoneyRecharge mcr, byte packetCounter)
        {
            //Qui non deve costruire il pacchetto.
            return true;
        }

        private bool BuildPacketsFor_DownloadFirmware(PreProtected_DownloadFirmware mcr)
        {
            //Inizializzazione
            FirmwareHelper.Info fwi;
            if (!FirmwareHelper.Info_Cache.TryGet(mcr.FileName, out fwi))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - firmware info missing from cache");
                return false;
            }

            byte partition = 1;

            ushort numbOfPackets = 0;
            StreamReader sr = new StreamReader(new MemoryStream(fwi.dat));


            string line;
            List<string> lines = new List<string>();
            while ((line = sr.ReadLine()) != null)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - line {line} ");

                lines.Add(line);
                numbOfPackets++;
            }


            bool encryption = !string.IsNullOrEmpty(mcr.Encryption) && mcr.Encryption == "ENC";
            firmwareDownloadInitiate(packetCounter, numbOfPackets, encryption);

            //Blocchi
            uint cnt = 0;
            foreach (string fwLine in lines)
            {
                sendFirmwareSegment((byte)cnt, StringByteHelper.StringToByteArray(fwLine), encryption);
                cnt++;
            }


            //Attivazione firmware
            firmwareRun(packetCounter, partition, encryption);
            return true;
        }

        #endregion

        #region implementazione di  BaseStrategy

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            throw new Exception("Execute not available for " + anagrafica.IDTLT);
        }

        public override void Terminate()
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
