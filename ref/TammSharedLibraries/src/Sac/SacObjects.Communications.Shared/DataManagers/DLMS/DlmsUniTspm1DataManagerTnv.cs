using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTspm1DataManagerTnv : DlmsUniTsPxxDataManagerTnv
    {
        public DlmsUniTspm1DataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone Zona)
            : base(OFG, Zona) { }

        public DlmsUniTspm1DataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone, TimeZoneHelper.Zone DeviceZone)
            : base(OFG, RemoteZone, DeviceZone) { }

        public bool ExtractDeviceMessage(IStrategyResult sr, PushMessage dataMessage, DlmsReceivedData dlmsReceivedData)
        {
            bool esito;
            try
            {
                if (dataMessage.Info169 != null)
                    sr.MeterInfo.RadioSignal1 = RadioLevel.ConvertRSSI(dataMessage.Info169.RSSI);    //In dbm come da 5.11 di EN13757-3:2011 (a parte i valori estremi)
                if (dataMessage is CommandResponseMessage message)
                    esito = ExtractCommandResponse(sr, message, dlmsReceivedData);
                else
                    esito = ExtractPushedData(sr, dataMessage.UtcTimestamp.ToLocalTime(), dlmsReceivedData);
                return esito;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Exception extracting data: {ex.Message}", ex);
                return false;
            }
        }

        protected bool ExtractPushedData(IStrategyResult sr, DateTime timestampLocalTime, DlmsReceivedData dlmsReceivedData)
        {
            if (dlmsReceivedData == null)
            {
                sr.CommunicationResult = MeterCommunicationResult.KO_SecurityError;
                return false;
            }
            object oPush = dlmsReceivedData.dlmsValueAndType.value;
            return ExtractPushedData(sr, timestampLocalTime, oPush);
        }

        protected bool ExtractPushedData(IStrategyResult sr, DateTime timestampLocalTime, object oPush)
        {
            //DateTime timestamp_local_time = dataMessage.UtcTimestamp.ToLocalTime();
            LoggerManager.Debug($"Id {sr.IDTLT} - Extracting data received at {timestampLocalTime}");
            object oPushCorrect = DataNotificationResolver(oPush);

            if (oPushCorrect is byte[])
                return StorePushedData(sr, oPushCorrect as byte[]);

            LoggerManager.Warn($"Id {sr.IDTLT} - Problems extracting data received at {timestampLocalTime}");
            sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
            return false;
        }

        protected bool StorePushedData(IStrategyResult sr, byte[] dataPush)
        {
            MeasuresContainer.Clear();
            if (!Store_CompactFrame(sr, dataPush))
            {
                LoggerManager.Warn($"Id {sr.IDTLT} - Extracted no data to process");
                return false;
            }
            //Qui si potrebbe operare la rimozione delle misure già note ma il Datamanager (per ora) non ha accesso alle TM (vedi anche Bookmark #124)
            ProcessElements(sr);
            if (!sr.MeterInfo.ClockDisplacement.HasValue)
            {
                if (sr.InternalInfo.clockValue != null)
                    sr.MeterInfo.ClockDisplacement = (sr.InternalInfo.clockValue.When - BaseTime.ConvertRemoteToUTC(sr.CommunicationStartTime)).TotalSeconds;
                else
                    LoggerManager.Debug($"Id {sr.IDTLT} - ClockDisplacement is null because clockValue is null");
            }
            LoggerManager.Debug($"Id {sr.IDTLT} - Extracted {sr.Readings.Count} day reading with CF{dataPush[0]}");
            return true;
        }

        private bool ExtractCommandResponse(IStrategyResult sr, CommandResponseMessage dataMessage, DlmsReceivedData dlmsReceivedData)
        {
            MeterCommandResult mcr = new MeterCommandResult
            {
                Ticket = dataMessage.Tkt,
                FC = dataMessage.FC,
                LastCMDD = dataMessage.Tipo != TipoComando.Broadcast && dataMessage.LastOfTkt,  //I comandi broadcast non devono mai far terminare il comando 
                DataExe = BaseTime.ConvertUTCToRemoteTime(dataMessage.UtcTimestamp)
            };

            if ((dataMessage.CMDK == "MaintenanceWindow") || (dataMessage.CMDK == "EnableFWImageTransfer"))
                dataMessage.Tipo = TipoComando.ConfigurazionePDR;  // Imposto ConfigurazionePDR; basta che sia diverso da Broadcast per usare il meccanismo standard di CMD set in caso di fallimento di un CMDD

            // se la conversione ha avuto esito negativo, inserisco una data più "plausibile", i.e. quella attuale
            if (mcr.DataExe == DateTime.MinValue)
                mcr.DataExe = BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);
            if (dlmsReceivedData == null)
                AnswerWithoutPayload(sr, dataMessage, mcr);
            else
                AnswerWithPayload(sr, dlmsReceivedData, dataMessage, mcr);

            //Se è fallito un comando di Broadcast (MaintenanceWindow o EnableFWImageTransfer) annullo l'intero CMD
            if (dataMessage.Tipo != TipoComando.Broadcast
                 && (mcr.Esito == StatoComando.Ko || mcr.Esito == StatoComando.Timeout || mcr.Esito == StatoComando.Canceled))
                mcr.LastCMDD = true;

            sr.CommandResults.Add(mcr);
            return true;
        }

        private static void AnswerWithoutPayload(IStrategyResult sr, CommandResponseMessage dataMessage, MeterCommandResult mcr)
        {
            //Un esito diverso da OK non ha informazioni dal meter ma potrebbe avere il payload popolato con il motivo dell fallimento
            if (dataMessage.ResponseStatus != StatoComando.Ok)
            {   //ATTENZIONE!! Non cambiare la parola delivery perchè usata in una ricerca per stringa
                mcr.Esito = dataMessage.ResponseStatus;
                mcr.FailureRson = (dataMessage.Payload?.Length > 0) ? "Message from NM: " + Encoding.ASCII.GetString(dataMessage.Payload) : $"failure in delivery ({dataMessage.ResponseStatus})";
            }
            else
            {
                mcr.Esito = StatoComando.Ko;
                if (sr.CommunicationResult == MeterCommunicationResult.NOK_MalformedPacket)
                {
                    mcr.FailureRson = "empty answer returned";
                }
                else
                {
                    sr.CommunicationResult = MeterCommunicationResult.KO_SecurityError;
                    mcr.FailureRson = "authentication failure";
                }
            }
            LoggerManager.Warn($"ID {sr.IDTLT} - Response '{mcr.FailureRson}' for ticket {mcr.Ticket} at {mcr.DataExe}");
        }

        private void AnswerWithPayload(IStrategyResult sr, DlmsReceivedData dlmsReceivedData, CommandResponseMessage dataMessage, MeterCommandResult mcr)
        {
            try
            {
                switch (dlmsReceivedData.dlmsServiceType)
                {
                    case DlmsServiceType.GetResponse:
                    case DlmsServiceType.GetResponseWithList:
                        HandleGetResponse(mcr, dlmsReceivedData, dataMessage, sr);
                        break;
                    case DlmsServiceType.SetResponse:
                    case DlmsServiceType.ActionResponse:
                        HandleSetResponse(mcr, dlmsReceivedData, dataMessage, sr);
                        break;
                    case DlmsServiceType.DataNotification:
                        HandleNotification(mcr, dlmsReceivedData, dataMessage, sr);
                        break;
                    case DlmsServiceType.ExceptionResponse:
                        HandleServiceError(mcr, dlmsReceivedData, dataMessage, sr);
                        break;
                    default:
                        //Nel dubbio lascio la risposta del concentratore ma solo se di errore, altrimenti metto un semplice KO
                        mcr.Esito = dataMessage.ResponseStatus == StatoComando.Ok ? StatoComando.Ko : dataMessage.ResponseStatus;
                        mcr.FailureRson = $"Unknown response type '{dlmsReceivedData.dlmsServiceType}'";
                        LoggerManager.Warn($"ID {sr.IDTLT} - Unknown response type of [{dlmsReceivedData.dlmsServiceType}]");
                        return;
                }
                if (mcr.Esito == StatoComando.Ok)
                    LoggerManager.Debug($"ID {sr.IDTLT} - Command with ticket {dataMessage.Tkt} report {dlmsReceivedData.dlmsServiceType}: OK");
                else
                    LoggerManager.Info($"ID {sr.IDTLT} - Command with ticket {dataMessage.Tkt} report {dlmsReceivedData.dlmsServiceType}: {mcr.Esito}");
            }
            catch (Exception ex)
            {
                mcr.Esito = dataMessage.ResponseStatus == StatoComando.Ok ? StatoComando.Ko : dataMessage.ResponseStatus;
                mcr.FailureRson = "Exception extracting response";
                LoggerManager.Error($"ID {sr.IDTLT} - Exception extracting response: {ex.Message}", ex);
            }
        }

        private void HandleNotification(MeterCommandResult mcr, DlmsReceivedData dlmsReceivedData, CommandResponseMessage dataMessage, IStrategyResult sr)
        {
            mcr.Esito = StatoComando.Ko;  //Per default il ricevimento di una CF21 segnala KO il comando 
            try
            {
                //[9/1/24] (Confermato da Tommaso)
                //In caso di DataNotification, il wrapper mette il tag <Data> dell'XML nel dlmsResponse.Data
                //in modo da poterlo ottenere nel nostro dlmsValueAndType.value.
                //Viene inserito come OctetString, pertanto è facile castarlo a byte[]

                DlmsValueAndType Node = dlmsReceivedData.dlmsValueAndType;
                byte[] cfBytes = (byte[])Node.value;
                string esito = "failed";
                switch (cfBytes[0])
                {
                    case 21:     //Session Error
                        if (ExtractCF21(sr, cfBytes, dataMessage.FC))
                        {
                            esito = "succeeded";
                            GasMeterConfiguration gmc = sr.CurrentDeviceConfiguration as GasMeterConfiguration;
                            mcr.FailureRson = $"NAK: {gmc.FCON}/{gmc.FCOF}";
                            //Se ho ricevuto un NAK che mi chiede di usare lo stesso FC usato nel comando
                            //potrebbe essere la risposta ad una ripetizione del comando e quindi non
                            //lo posso mettere con sicurezza in KO: meglio ripiegare su un generico TO
                            if (gmc.FCON == gmc.FCON_FC + 1)
                                mcr.Esito = StatoComando.Timeout;
                        }
                        break;
                    default:
                        LoggerManager.Warn($"ID {sr.IDTLT} - Extraction of CF{cfBytes[0]} is not implemented yet: {LogHelper.HexFormat(cfBytes)}");
                        break;
                }
                LoggerManager.Debug($"ID {sr.IDTLT} - Extraction of CF{cfBytes[0]} {esito}");
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Exception: {ex.Message}", ex);
            }
        }

        private void HandleServiceError(MeterCommandResult mcr, DlmsReceivedData dlmsReceivedData, CommandResponseMessage dataMessage, IStrategyResult sr)
        {
            mcr.Esito = StatoComando.Ko;
            try
            {
                uint? FC;
                if (GetCounterFromExceptionResponse(dlmsReceivedData, out FC))
                {
                    if (FC != null)
                    {
                        (sr.CurrentDeviceConfiguration as GasMeterConfiguration).FCON = (int)FC;
                        (sr.CurrentDeviceConfiguration as GasMeterConfiguration).FCON_FC = dataMessage.FC;
                        //Se ho ricevuto un NAK con lo stesso FC, potrebbe essere la risposta ad una ripetizione del comando
                        //e quindi non lo posso mettere con sicurezza in KO: meglio ripiegare su un generico TO
                        if ((int)FC == dataMessage.FC + 1)
                            mcr.Esito = StatoComando.Timeout;
                    }
                    mcr.FailureRson = "Unknown";
                }
                else
                {
                    LoggerManager.Error($"ID {sr.IDTLT} - Failed to extract FC from ExceptionResponse");
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Exception: {ex.Message}");
            }
        }

        public bool ExtractCF21(IStrategyResult sr, byte[] cfBytes, int actual_FC)
        {
            SessionError_CF21 SessionErrorCF21 = new SessionError_CF21();
            if (!SessionErrorCF21.Extract(cfBytes))
                return false;
            if (sr.CurrentDeviceConfiguration is GasMeterConfiguration dv)
            {
                try
                {
                    dv.FCON = Convert.ToInt32(SessionErrorCF21.FrameCounter_Management_Online.Value + 1);
                    UInt32 Cf_Off = SessionErrorCF21.FrameCounter_Management_Offline.Value + 1; // Come scritto nella CF (bit più significativo a 1)                     
                    Cf_Off &= 0x7FFFFFFF;                                                       // Come memorizzato nel DB (bit più significativo a 0)              
                    dv.FCOF = Convert.ToInt32(Cf_Off);
                    dv.FCON_FC = actual_FC;
                    return true;
                }
                catch (Exception ex)
                {
                    LoggerManager.Error($"ID {sr.IDTLT} - Exception recording CF21: {ex.Message}");
                }
            }
            LoggerManager.Warn($"ID {sr.IDTLT} - CF21: FCON e FCOFF estratti ma non memorizzati");
            return false;
        }

        //Parametri ipotetici, da rivedere
        private void HandleGetResponse(MeterCommandResult mcr, DlmsReceivedData dlmsReceivedData, CommandResponseMessage dataMessage, IStrategyResult sr)
        {
            ////Potrei splittare il campo ARGS su $ ed usare il part[1] come indicatore in fase di estrazione
            //string[] part = dataMessage.ARGS.Split('^');
            //string realARGS = part[0];
            //int index = 0;
            //if (part.Length > 1)
            //    int.TryParse(part[1], out index);

            bool esito = false;
            try
            {
                //if (dataMessage.CMDK == "AskDbases")
                //{
                //    esito = Load_DBases(sr, xDoc);
                //}
                //else 
                switch (dataMessage.CMDK)
                {
                    case "DisconnectControl":
                        esito = Load_DisconnectControl(sr, dlmsReceivedData);
                        break;
                    case "AskEvents":
                        esito = Load_AskEvents(sr, dlmsReceivedData, LogSource.standard);
                        break;
                    case "DataRequest":
                        {
                            if (dataMessage.ARGS == "GsmDiagnostic")
                            {
                                esito = Load_GsmDiagnostic(sr, dlmsReceivedData);
                            }
                            else if (dataMessage.ARGS.StartsWith("BatteryResidual"))
                            {
                                string[] part = dataMessage.ARGS.Split(PersistentStoreGlobals.ARGS_SEPARATOR);
                                int index = 0;
                                if (part.Length > 1)
                                    int.TryParse(part[1], out index);
                                esito = LoadBatteryResidual(sr, dlmsReceivedData, index);
                            }
                            else if (dataMessage.ARGS == "PGV")
                            {
                                esito = Load_PGV(sr, dlmsReceivedData);
                            }
                            else if (dataMessage.ARGS.StartsWith("EVE;"))
                            {
                                int source = int.Parse(dataMessage.ARGS.Split(';')[1]);
                                esito = Load_Events(sr, (LogSource)source, dlmsReceivedData);
                            }
                            else if (dataMessage.ARGS == "VF")
                            {
                                esito = LoadNonMetrologicalFirmwareVersion(sr, dlmsReceivedData);
                            }
                            else if (dataMessage.ARGS == "IMSETUP")
                            {
                                esito = LoadImSetup(sr, dlmsReceivedData);
                            }
                            else if (dataMessage.ARGS == "SnapshotPeriod")
                            {
                                esito = LoadSnapshotPeriod(sr, dlmsReceivedData);
                            }
                        }
                        break;
                    default:
                        {
                            //Brutto!! Inserito per gestire i SONATA che non hanno la CF3
                            if (dataMessage.CMDK == "CF" && dataMessage.ARGS == "CF3" && LoadCF3(sr, dlmsReceivedData))
                            {
                                esito = true;
                                break;
                            }
                            if (dataMessage.CMDK == "CF15" && LoadCF15(sr, dlmsReceivedData))
                            {
                                esito = true;
                                break;
                            }
                            bool? isCF = HandleGetCFResponse(mcr, dlmsReceivedData, dataMessage, sr);
                            if (isCF.HasValue)
                            {
                                esito = isCF.Value;
                            }
                            else
                            {
                                LoggerManager.Warn($"ID {sr.IDTLT} - Get Response is not a COMPACT FRAME");
                                esito = false;
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Exception handling GetResponse: {ex.Message}", ex);
            }
            mcr.Esito = esito ? StatoComando.Ok : StatoComando.Ko;
        }

        private bool? HandleGetCFResponse(MeterCommandResult mcr, DlmsReceivedData dlmsReceivedData, CommandResponseMessage dataMessage, IStrategyResult sr)
        {
            bool? result = null;
            DlmsValueAndType OctetStringNode = dlmsReceivedData.dlmsValueAndType.SelectSingleNode(DlmsDataType.OctetString); // Per gestione Siconia H2O
            if (OctetStringNode != null)
            {
                byte[] cfBytes = (byte[])OctetStringNode.value;
                switch (cfBytes[0])
                {
                    case 3:     //Read of Diagn. and Alarms
                        result = ExtractCF03(sr, cfBytes);
                        break;
                    case 10:   //La CF10 è chiesta per test, non viene estratta (per ora). Non voglio che venga segnalato in RDB
                        result = true;
                        break;
                    case 13:    //FW Transfer Status
                    case 22:
                        //NOTA il seguente codice prevede l'utilizzo della CF13/CF22 *SOLO* come parte del processo di Aggiornamento Firmware
                        result = ExtractCF13orCF22(sr, cfBytes, mcr);
                        break;
                    case 14:
                        result = ExtractCF14(sr, cfBytes);
                        break;
                    case 15:
                        result = ExtractCF15(sr, cfBytes, dataMessage);
                        break;
                    case 17:
                    case 18:
                    case 19:
                    case 20:
                    case 49:
                        //Una CF possibile risposta ad una esplicita richiesta (ad es. in caso di richiesta di CF20 per Snapshot)
                        result = StorePushedData(sr, cfBytes);
                        break;
                    default:
                        LoggerManager.Warn($"ID {sr.IDTLT} - Extraction of CF{cfBytes[0]} is not implemented yet: {LogHelper.HexFormat(cfBytes)}");
                        break;
                }
                LoggerManager.Debug($"ID {sr.IDTLT} - Extraction of CF{cfBytes[0]} " + ((result.HasValue && result.Value) ? "succeeded" : "failed"));
            }
            return result;
        }

        protected bool ExtractCF13orCF22(IStrategyResult sr, byte[] cfBytes, MeterCommandResult mcr)
        {
            bool result = (cfBytes[0] == 13) ? ExtractCF13(sr, cfBytes) : ExtractCF22(sr, cfBytes);
            //In caso di Fine trasferimento occorre segnalare il completamento dell'intero processo
            if (result)
            {
                sr.InternalInfo.BroadcastTicket = mcr.Ticket;
                result = SuccesStati.Contains(sr.InternalInfo.BroadcastStatus ?? 1);
                if (sr.InternalInfo.MissingImageBlocks?.Length == 0 && sr.InternalInfo.ImageTransferCompleted) //Questa è la condizione per cui l'aggiornamento è terminato
                    mcr.LastCMDD = true;
            }
            return result;
        }

        private static readonly int[] SuccesStati = new int[] { 1, 2, 3, 5, 6 };


        protected virtual bool LoadCF3(IStrategyResult sr, DlmsReceivedData dlmsReceivedData)
        {
            return false;    //Usata per gli override (SONATA e SSM)
        }
        protected virtual bool LoadCF15(IStrategyResult sr, DlmsReceivedData dlmsReceivedData)
        {
            return false;    //Usata per gli override (SONATA e SSM)
        }

        protected virtual bool Load_DisconnectControl(IStrategyResult sr, DlmsReceivedData dlmsReceivedData)
        {
            object Response = dlmsReceivedData.dlmsValueAndType.value;

            if (Response == null)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - Error reading DisconnectControl");
                return false;
            }
            else
            {
                if (Response is byte[])
                {
                    return StorePushedData(sr, Response as byte[]);
                }
                else
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} - Wrong parameter in DisconnectControl: {Response.GetType()}");
                    return false;
                }
            }
        }

        protected bool Load_AskEvents(IStrategyResult sr, DlmsReceivedData dlmsReceivedData, LogSource lsrc) //Ehhhhh??
        {
            object Response = dlmsReceivedData.dlmsValueAndType.value;

            if (Response == null)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - Error reading events for {lsrc}");
                return false;
            }
            else
            {
                if (Response is object[]) //Cambiare in : Response is DlmsValueAndType[] ???
                {
                    return Store_Events(sr, lsrc, Response as object[]);
                }
                else
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} - Wrong parameter in DisconnectControl: {Response.GetType()}");
                    return false;
                }
            }
        }

        ////Estrazione misure storiche da Profile Generic (sostituito da CF14)
        //protected virtual bool Load_DBases(IStrategyResult sr, DlmsReceivedData dlmsReceivedData)
        //{
        //    LoggerManager.Debug($"ID {sr.IDTLT} - Not Implemented yet.");
        //    return true;
        //}

        protected bool Load_GsmDiagnostic(IStrategyResult sr, DlmsReceivedData dlmsReceivedData)
        {
            //Object[2] in caso di richiesta con lista
            //byte      in caso di solo ECL
            //Object[5] in caso di solo LTE_Quality_of_Service

            DlmsValueAndType[] Nodes = dlmsReceivedData.ValueAndTypeList.ToArray();
            if (Nodes == null)
                return false;

            object[] Results = new object[2];

            if (Nodes.Length == 1)
            {
                object tmp = Nodes[0].value;
                if (tmp is byte)
                {
                    Results[1] = tmp;
                }
                else if (tmp is DlmsValueAndType[])
                {
                    Results[0] = tmp;
                }
                else
                    return false;
            }

            if (Nodes.Length != 2)
                return false;

            bool result = StoreLteSignalLevel(sr, Results[0]);
            result |= StoreECL(sr, Results[1]);
            return result;
        }


        protected virtual bool LoadNonMetrologicalFirmwareVersion(IStrategyResult sr, DlmsReceivedData dlmsReceivedData)
        {
            object oResult = dlmsReceivedData.dlmsValueAndType.value;
            return Store_Firmware_version(sr, oResult, FirmwareCategory.non_metrological);
        }

        protected virtual bool LoadImSetup(IStrategyResult sr, DlmsReceivedData dlmsReceivedData)
        {
            object oResult = dlmsReceivedData.dlmsValueAndType.value;
            return Store_IM_SETUP(sr, oResult);
        }

        protected bool LoadBatteryResidual(IStrategyResult sr, DlmsReceivedData dlmsReceivedData, int index)
        {
            DlmsValueAndType[] Result;

            switch (index)
            {
                case 0:
                    Result = dlmsReceivedData.ValueAndTypeList.ToArray() ?? new DlmsValueAndType[2];
                    break;
                case 1:
                case 2:
                    DlmsValueAndType tmp = dlmsReceivedData.dlmsValueAndType;
                    Result = new DlmsValueAndType[2];
                    Result[index - 1] = tmp;
                    break;
                default:
                    return false;
            }
            return StoreBatteriesResidual(sr, Result);
        }

        //(Lorenzo): in pratica qui si da per scontato che sia una response with list???
        private bool Load_PGV(IStrategyResult sr, DlmsReceivedData dlmsReceivedData)
        {
            DlmsValueAndType[] Result = dlmsReceivedData.ValueAndTypeList.ToArray();
            if (Result == null)
                return false;
            if (Result.Length == 4)
            {
                bool Esito = StoreValveConfigurationPGV(sr, Result[0].value);
                Esito |= StoreDaysWithoutCommsThreshold(sr, Result[1].value);
                Esito |= StoreTamperingAttemptsThreshold(sr, Result[2].value);
                Esito |= Store_PINcode(sr, Result[3].value);
                return Esito;
            }
            else
            {
                if (Result[0].value is UInt16)
                    return StoreValveConfigurationPGV(sr, Result[0]);
                else if (Result[0].value is object[])
                {
                    object[] Res = Result[0].value as object[]; //(Lorenzo): Andrà bene object[] oppure sarà necessario DlmsValueAndType[]??
                    if (Res[0] is UInt16)
                        return StoreDaysWithoutCommsThreshold(sr, Result[0].value);
                    else if (Res[0] is UInt32)
                        return StoreTamperingAttemptsThreshold(sr, Result[0]);
                }
                return false;
            }
        }

        private bool Load_Events(IStrategyResult sr, LogSource source, DlmsReceivedData dlmsReceivedData)
        {
            List<MeterEvent> lme = ExtractSimpleEventLogs(dlmsReceivedData, DateTime.MinValue, source, sr.IDTLT); //Meglio l'ID del GW?
            if (lme != null)
            {
                sr.Events.AddRange(lme);
                //Andrebbe adeguata l'anagrafica CODEVE ma dato che la richiesta eventi NON metro non è Unsolicited ci può pensare il WS
                return true;
            }
            return false;
        }

        protected bool LoadSnapshotPeriod(IStrategyResult sr, DlmsReceivedData dlmsReceivedData)
        {
            return Store_SnapshotPeriod(sr, dlmsReceivedData.dlmsValueAndType.value);
        }

        protected virtual bool ExtractCF03(IStrategyResult sr, byte[] cfBytes)
        {
            CompactFrames.DiagnosticInformationCF03 diagnosticCF03 = new CompactFrames.DiagnosticInformationCF03();
            if (!diagnosticCF03.Extract(cfBytes))
                return false;
            Store_Firmware_version(sr, diagnosticCF03.MetrologicalFirmwareVersion, FirmwareCategory.metrological);
            Store_Firmware_version(sr, diagnosticCF03.NonMetrologicalFirmwareVersion, FirmwareCategory.non_metrological);
            return true;
        }

        protected bool ExtractCF14(IStrategyResult sr, byte[] cfBytes)
        {
            bool result;
            CompactFrames.DailyLoadProfileCF14 dailyLoadProfile = new CompactFrames.DailyLoadProfileCF14(BaseTime);
            if (dailyLoadProfile.Extract(cfBytes))
            {
                LoggerManager.Info($"ID {sr.IDTLT} - CF14 contains {dailyLoadProfile.DailyReading.Length} dailies");
                if (dailyLoadProfile.DailyReading.Length > 0)
                {
                    //Conversione daily profile to Readings
                    foreach (var item in dailyLoadProfile.DailyReading)
                    {
                        GotMeasure(item.EndOfGasDayTimestamp, OutType.Tot_Vb_g, (double)item.TotVbg / 1000.0, item.DailyDiagnostic, sr.CommunicationStartTime);
                        GotMeasure(item.EndOfGasDayTimestamp, OutType.Tot_Vme_g, (double)item.TotVag / 1000.0, item.DailyDiagnostic, sr.CommunicationStartTime);
                    }
                    ReadingsCleanUp(sr.IDTLT);
                    ReadingsAggregation(sr);
                }
                result = true;
            }
            else
            {
                LoggerManager.Info($"ID {sr.IDTLT} - Error extracting CF14");
                result = false;
            }
            return result;
        }

        protected bool ExtractCF15(IStrategyResult sr, byte[] cfBytes, CommandResponseMessage message)
        {
            CompactFrames.MetrologicalLogbookCF15 metrologicalLogbookCF15 = GetCF15();
            bool result = metrologicalLogbookCF15.Extract(cfBytes);

            //Casi possibili:
            // result = false  Errore di estrazione -> comando fallito -> verrà richiesto lo stesso range di eventi
            // result = true   Events = null  -> Il meter ha risposto con zero eventi -> comando ok -> Dummy events
            // result = true   Events = lista vuota  -> pacchetto mal formattato, forse ricevuti alcuni eventi -> comando OK -> verranno richiesti i mancanti


            if (result && metrologicalLogbookCF15.Events?.Length > 0)
            {
                List<MeterEvent> lme = new List<MeterEvent>();
                LoggerManager.Info($"ID {sr.IDTLT} - CF15 contains {metrologicalLogbookCF15.Events.Length} metrological events");
                foreach (var item in metrologicalLogbookCF15.Events)
                {
                    UniTsGdmEventLog tmp = new UniTsGdmEventLog();
                    tmp.Counter = item.Counter;
                    tmp.DateTime = BaseTime.ConvertUTCToRemoteTime(item.DateTime);
                    tmp.Diagnostic = item.Diagnostic;
                    tmp.IdEvent = item.IdEvent;
                    tmp.TotVb = item.TotVb;
                    tmp.User = item.User;
                    FillStrategyResultWithEvent(tmp, lme, LogSource.metrological);
                }
                sr.Events.AddRange(lme);
                return true;
            }
            else
            {
                LoggerManager.Info($"ID {sr.IDTLT} - No events found extracting CF15");
                if (result && metrologicalLogbookCF15.Events is null)
                {
                    //ARGS=CF15;1;6
                    List<MeterEvent> Lme = new List<MeterEvent>();
                    string[] Params = message.ARGS.Split(';');
                    LoggerManager.Info($"ID {sr.IDTLT} - Create dummy events from {Params[1]} to {Params[2]}");
                    sr.Events.AddRange(CreateDummyEvents(uint.Parse(Params[1]), uint.Parse(Params[2]), (int)LogSource.metrological, BaseTime.ConvertUTCToRemoteTime(DateTime.Now)));
                }
            }
            return result;
        }

        protected virtual CompactFrames.MetrologicalLogbookCF15 GetCF15()
        {
            return new CompactFrames.MetrologicalLogbookCF15();
        }

        protected bool ExtractCF_FW(CompactFrames.TransferStatusCF cf_fw, IStrategyResult sr, byte[] cfBytes)
        {
            if (!cf_fw.Extract(cfBytes))
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - Failed extraction of CF{cf_fw.Tipo} for FW status");
                return false;
            }
            LoggerManager.Debug($"ID {sr.IDTLT} - CF{cf_fw.Tipo}: {cf_fw}");
            try
            {
                if (!cf_fw.ImageTransferStatus.HasValue)
                {
                    sr.InternalInfo.MissingImageBlocks = null;
                    sr.InternalInfo.BroadcastStatus = null;
                    LoggerManager.Warn($"ID {sr.IDTLT} - Bad format for CF{cf_fw.Tipo} info");
                    return false;
                }
                sr.InternalInfo.BroadcastStatus = cf_fw.ImageTransferStatus;
                switch (cf_fw.ImageTransferStatus)
                {
                    case 0: //Image transfer not initiated ????? Mai visto, è al posto giusto?
                    case 1: //Image transfer initiated
                        sr.InternalInfo.MissingImageBlocks = cf_fw.GetMissingBlocks();
                        if (sr.InternalInfo.MissingImageBlocks.Length == 0)
                        {
                            LoggerManager.Warn($"ID {sr.IDTLT} - Bad format for CF{cf_fw.Tipo}: no missing blocks but still in transferring status");
                            //Per alcuni meter potrebbe significare che è il momento della verifica esplicita ma per UNI/TS non dovrebbe essere necessario
                            //TODO (Simone) Verificare l'opportunità di inserire la riga seguente
                            //sr.InternalInfo.ImageTransferCompleted = true;
                        }
                        sr.MeterInfo.DownloadStatus = "Trn=" + cf_fw.Progress();
                        break;
                    case 2: //Image verification initiated
                        sr.InternalInfo.MissingImageBlocks = new int[0];
                        sr.InternalInfo.ImageTransferCompleted = false;
                        sr.MeterInfo.DownloadStatus = "Check";
                        break;
                    case 4: //Image verification failed
                    case 7: //Image activation failed
                        sr.InternalInfo.MissingImageBlocks = new int[0];
                        sr.InternalInfo.ImageTransferCompleted = true;
                        sr.MeterInfo.DownloadStatus = "Error";
                        break;
                    case 3: //Image verification successful
                    case 5: //Image activation initiated
                    case 6: //Image activation successful
                        sr.InternalInfo.MissingImageBlocks = new int[0];
                        sr.InternalInfo.ImageTransferCompleted = true;
                        sr.MeterInfo.DownloadStatus = "Complete";
                        break;
                    default:
                        throw new FormatException("Unexpected value for Image Tranfer Status");
                }
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Exception: {ex.Message}", ex);
                return false;
            }
        }

        protected bool ExtractCF22(IStrategyResult sr, byte[] cfBytes)
        {
            CompactFrames.TransferStatusCF22 CF22 = new CompactFrames.TransferStatusCF22(); // GetCF13(cfBytes);
            return ExtractCF_FW(CF22, sr, cfBytes);

        }

        /// <summary>
        /// Aggiorna il valore di sr.InternalInfo.MissingImageBlocks in base al contenuto della CF
        /// </summary>
        /// <param name="sr">Struttura per inserire la lista dei blocchi mancanti</param>
        /// <param name="cfBytes">CF13 da deserializzare</param>
        protected bool ExtractCF13(IStrategyResult sr, byte[] cfBytes)
        {
            CompactFrames.TransferStatusCF13 CF13 = GetCF13(cfBytes);
            return ExtractCF_FW(CF13, sr, cfBytes);
        }

        /// <summary>
        /// Metodo per la selezione della giusta 'forma' di CF13: questa è la versione a norma UNI/TS
        /// </summary>
        /// <param name="cfBytes">Buffer contenente la CF13: in alcuni casi al suo interno sono contenute info per la corretta selezione</param>
        /// <returns>CF13 deserializzata</returns>
        protected virtual CompactFrames.TransferStatusCF13 GetCF13(byte[] cfBytes)
        {
            return new CompactFrames.TransferStatusCF13();
        }

        private void HandleSetResponse(MeterCommandResult mcr, DlmsReceivedData dlmsReceivedData, CommandResponseMessage dataMessage, IStrategyResult sr)
        {
            if (dlmsReceivedData != null)
            {
                DlmsResult CommandResult = GetWriteResult(dlmsReceivedData);
                mcr.Esito = (dataMessage.ResponseStatus == StatoComando.Ok && CommandResult == DlmsResult.Success) ? StatoComando.Ok : StatoComando.Ko;
                LoggerManager.Info($"ID {sr.IDTLT} - Dlms response '{CommandResult}' for ticket {mcr.Ticket} at {mcr.DataExe}: command result is {mcr.Esito}");
                if ((dataMessage.CMDK == "EnableFWImageTransfer") && (mcr.Esito == StatoComando.Ok))
                {
                    // Indico che è stato eseguito con successo un comando di broadcast e quindi è iniziato l'aggiornamento del meter
                    sr.MeterInfo.DownloadStatus = "Running...";
                    if (dataMessage.ARGS.Split(';')[1] == "NBIoT")
                    {
                        sr.InternalInfo.BroadcastTicket = mcr.Ticket;
                        sr.InternalInfo.MissingImageBlocks = null;
                    }
                }
            }
            else
            {
                mcr.Esito = dataMessage.ResponseStatus;
                if (mcr.Esito == StatoComando.Ok)
                {
                    mcr.Esito = StatoComando.Ko;    //Strano, non dovrebbe passare mai di qui
                    LoggerManager.Error($"ID {sr.IDTLT} - Come mai il payload era vuoto e l'esito era OK????");
                }
                LoggerManager.Debug($"ID {sr.IDTLT} - No command response for ticket {mcr.Ticket} at {mcr.DataExe}: command result is KO");
            }
        }

        private DlmsResult GetWriteResult(DlmsReceivedData dlmsReceivedData)
        {
            if (dlmsReceivedData != null)
            {
                return dlmsReceivedData.DlmsResult;
            }
            return DlmsResult.NoAnswer;
        }
    }
}