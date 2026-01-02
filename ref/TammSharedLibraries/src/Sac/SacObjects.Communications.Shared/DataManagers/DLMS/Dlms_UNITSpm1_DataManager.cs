using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_UNITSpm1_DataManager : Dlms_UNITSpxx_DataManager
    {
        public Dlms_UNITSpm1_DataManager(TimeSpan OFG, TimeZoneHelper.Zone Zona)
            : base(OFG, Zona) { }

        public Dlms_UNITSpm1_DataManager(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone, TimeZoneHelper.Zone DeviceZone)
            : base(OFG, RemoteZone, DeviceZone) { }

        public bool ExtractDeviceMessage(IStrategyResult sr, PushMessage dataMessage, XmlDocument xDoc)
        {
            bool esito;
            try
            {
                if (dataMessage.Info169 != null)
                    sr.MeterInfo.RadioSignal1 = RadioLevel.ConvertRSSI(dataMessage.Info169.RSSI);    //In dbm come da 5.11 di EN13757-3:2011 (a parte i valori estremi)
                if (dataMessage is CommandResponseMessage)
                    esito = ExtractCommandResponse(sr, (CommandResponseMessage)dataMessage, xDoc);
                else
                    esito = ExtractPushedData(sr, dataMessage.UtcTimestamp.ToLocalTime(), xDoc);
                return esito;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Exception extracting data: {ex.Message}", ex);
                return false;
            }
        }

        protected bool ExtractPushedData(IStrategyResult sr, DateTime timestamp_local_time, XmlDocument xDoc)
        {
            if (xDoc == null)
            {
                sr.CommunicationResult = MeterCommunicationResult.KO_SecurityError;
                return false;
            }
            object oPush = ExtractObjectValueFromNormalResponse(xDoc);
            return ExtractPushedData(sr, timestamp_local_time, oPush);
        }

        protected bool ExtractPushedData(IStrategyResult sr, DateTime timestamp_local_time, object oPush)
        {
            //DateTime timestamp_local_time = dataMessage.UtcTimestamp.ToLocalTime();
            LoggerManager.Debug($"Id {sr.IDTLT} - Extracting data received at {timestamp_local_time}");
            object oPushCorrect = DataNotificationResolver(oPush);

            if (oPushCorrect is byte[])
                return StorePushedData(sr, oPushCorrect as byte[]);

            LoggerManager.Warn($"Id {sr.IDTLT} - Problems extracting data received at {timestamp_local_time}");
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

        //private static readonly MeterDiag?[] DIAGNOSTICA = new MeterDiag?[] {
        //            MeterDiag.Disallineamento_clock,
        //            MeterDiag.Registro_eventi_pieno,
        //            MeterDiag.Registro_eventi_90,
        //            MeterDiag.Allarme_hardware,
        //            MeterDiag.Allarme_generico,
        //            MeterDiag.Flusso_inverso,
        //            MeterDiag.Allarme_non_gestito,  //Errore di memoria
        //            MeterDiag.Stato_non_previsto,   //Modo Mautenzione o Modo Non Configurato (copia del bit meno significativo del registro UNI/TS Device Status)
        //            MeterDiag.Low_battery,
        //            MeterDiag.Low_battery,
        //            MeterDiag.Allarme_non_gestito,  //Manomissione
        //            null,                           //Ora Legale attiva
        //            MeterDiag.Errore_valvola_in_chiusura,
        //};

        private bool ExtractCommandResponse(IStrategyResult sr, CommandResponseMessage dataMessage, XmlDocument xDoc)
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
            if (xDoc == null)
                AnswerWithoutPayload(sr, dataMessage, mcr);
            else
                AnswerWithPayload(sr, xDoc, dataMessage, mcr);

            //Se è fallito un comando di Broadcast (MaintenanceWindow o EnableFWImageTransfer) annullo l'intero CMD
            if (dataMessage.Tipo != TipoComando.Broadcast
                 && (mcr.Esito == StatoComando.Ko || mcr.Esito == StatoComando.Timeout || mcr.Esito == StatoComando.Canceled))
                mcr.LastCMDD = true;

            ////Per NB-IoT aggiorno l'andamento della trasmissione
            //if (dataMessage.CMDK == "DownloadFirmware")
            //{
            //    int? x = NBIoT_FirmwareUpdate(sr.IDTLT, dataMessage.ARGS, mcr.Esito, mcr.FC);
            //    if (x.HasValue)
            //    {
            //        if (x == -3)    //Usato lo strano valore -3 perché non posso passare per ref mcr.FC
            //            mcr.FC = null;
            //        else
            //            sr.InternalInfo.MissingImageBlocks = new int[] { x.Value };
            //    }
            //}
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

        private void AnswerWithPayload(IStrategyResult sr, XmlDocument xDoc, CommandResponseMessage dataMessage, MeterCommandResult mcr)
        {
            try
            {
                string ResponseType = xDoc.ChildNodes[0].ChildNodes[1].Name;
                switch (ResponseType)
                {
                    case "GetResponse":
                        HandleGetResponse(mcr, xDoc, dataMessage, sr);
                        break;
                    case "SetResponse":
                    case "ActionResponse":
                        HandleSetResponse(mcr, xDoc, dataMessage, sr);
                        break;
                    case "DataNotification":
                        HandleNotification(mcr, xDoc, dataMessage, sr);
                        break;
                    case "ServiceError":
                        HandleServiceError(mcr, xDoc, dataMessage, sr);
                        break;
                    default:
                        //Nel dubbio lascio la risposta del concentratore ma solo se di errore, altrimenti metto un semplice KO
                        mcr.Esito = dataMessage.ResponseStatus == StatoComando.Ok ? StatoComando.Ko : dataMessage.ResponseStatus;
                        mcr.FailureRson = $"Unknown response type '{ResponseType}'";
                        LoggerManager.Warn($"ID {sr.IDTLT} - Unknown response type of [{ResponseType}]");
                        return;
                }
                if (mcr.Esito == StatoComando.Ok)
                    LoggerManager.Debug($"ID {sr.IDTLT} - Command with ticket {dataMessage.Tkt} report {ResponseType}: OK");
                else
                    LoggerManager.Info($"ID {sr.IDTLT} - Command with ticket {dataMessage.Tkt} report {ResponseType}: {mcr.Esito}");
            }
            catch (Exception ex)
            {
                mcr.Esito = dataMessage.ResponseStatus == StatoComando.Ok ? StatoComando.Ko : dataMessage.ResponseStatus;
                mcr.FailureRson = "Exception extracting response";
                LoggerManager.Error($"ID {sr.IDTLT} - Exception extracting response: {ex.Message}", ex);
            }
        }

        private int? NBIoT_FirmwareUpdate(string id_log, string args, StatoComando esito, int? frame_counter)
        {
            if (args == "Verify")
            {
                switch (esito)
                {
                    case StatoComando.Ko:
                        return -3;  //Fallimento
                    case StatoComando.Ok:
                        return -2;  //Richiesta di attivazione
                    case StatoComando.Timeout:
                        return -1;  //Richiesta di verifica
                    default:
                        LoggerManager.Warn("ID {9} - Stato {1} non ancora gestito", id_log, esito);
                        break;
                }
            }
            else
            {
                int block_number;
                if (int.TryParse(args, out block_number))
                {
                    if (esito == StatoComando.Ok)
                    {
                        if (frame_counter == null)
                            return -1;  //Richiesta di verifica
                    }
                    else
                    {
                        return block_number;
                    }
                }
            }
            return null;
        }

        private void HandleNotification(MeterCommandResult mcr, XmlDocument xDoc, CommandResponseMessage dataMessage, IStrategyResult sr)
        {
            mcr.Esito = StatoComando.Ko;  //Per default il ricevimento di una CF21 segnala KO il comando 
            try
            {
                if (xDoc.SelectSingleNode("//NotificationBody") != null)
                {
                    XmlNode resultNode = xDoc.SelectSingleNode("//Data").FirstChild;
                    byte[] cfBytes = StringByteHelper.StringToByteArray(resultNode.Attributes["Value"].Value);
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
                else
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} - NotificationBody not found");
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Exception: {ex.Message}", ex);
            }
        }

        private void HandleServiceError(MeterCommandResult mcr, XmlDocument xDoc, CommandResponseMessage dataMessage, IStrategyResult sr)
        {
            mcr.Esito = StatoComando.Ko;
            try
            {
                uint? FC;
                string Message;
                if (Dlms_UNITS_DataManager.GetCounterFromExceptionResponse(xDoc, out FC, out Message))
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
                    mcr.FailureRson = Message;
                }
                else
                {
                    LoggerManager.Error($"ID {sr.IDTLT} - {Message}");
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
        private void HandleGetResponse(MeterCommandResult mcr, XmlDocument xDoc, CommandResponseMessage dataMessage, IStrategyResult sr)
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
                        esito = Load_DisconnectControl(sr, xDoc);
                        break;
                    case "AskEvents":
                        esito = Load_AskEvents(sr, xDoc, LogSource.standard);
                        break;
                    case "DataRequest":
                        {
                            if (dataMessage.ARGS == "GsmDiagnostic")
                            {
                                esito = Load_GsmDiagnostic(sr, xDoc);
                            }
                            else if (dataMessage.ARGS.StartsWith("BatteryResidual"))
                            {
                                string[] part = dataMessage.ARGS.Split(PersistentStoreGlobals.ARGS_SEPARATOR);
                                int index = 0;
                                if (part.Length > 1)
                                    int.TryParse(part[1], out index);
                                esito = Load_BatteryResidual(sr, xDoc, index);
                            }
                            else if (dataMessage.ARGS == "PGV")
                            {
                                esito = Load_PGV(sr, xDoc);
                            }
                            else if (dataMessage.ARGS.StartsWith("EVE;"))
                            {
                                int source = int.Parse(dataMessage.ARGS.Split(';')[1]);
                                esito = Load_Events(sr, (LogSource)source, xDoc);
                            }
                            else if (dataMessage.ARGS == "VF")
                            {
                                esito = Load_NonMetrologicalFirmwareVersion(sr, xDoc);
                            }
                            else if (dataMessage.ARGS == "IMSETUP")
                            {
                                esito = Load_IMSetup(sr, xDoc);
                            }
                            else if (dataMessage.ARGS == "SnapshotPeriod")
                            {
                                esito = Load_SnapshotPeriod(sr, xDoc);
                            }
                        }
                        break;
                    default:
                        {
                            //Brutto!! Inserito per gestire i SONATA che non hanno la CF3
                            if (dataMessage.CMDK == "CF" && dataMessage.ARGS == "CF3" && LoadCf3(sr, xDoc))
                            {
                                esito = true;
                                break;
                            }
                            if (dataMessage.CMDK == "CF15" && LoadCf15(sr, xDoc))
                            {
                                esito = true;
                                break;
                            }
                            bool? isCF = HandleGetCFResponse(mcr, xDoc, dataMessage, sr);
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
                LoggerManager.Error($"ID {sr.IDTLT} - Exception: {ex.Message}", ex);
            }
            mcr.Esito = esito ? StatoComando.Ok : StatoComando.Ko;
        }

        private bool? HandleGetCFResponse(MeterCommandResult mcr, XmlDocument xDoc, CommandResponseMessage dataMessage, IStrategyResult sr)
        {
            bool? result = null;
            XmlNode octetStringNode = ExtractNode(xDoc); // Per gestione Siconia H2O
            if (octetStringNode != null)
            {
                byte[] cfBytes = StringByteHelper.StringToByteArray(octetStringNode.Attributes["Value"].Value);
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

        protected virtual XmlNode ExtractNode(XmlDocument xDoc)
        {
            return xDoc.ChildNodes[0].SelectSingleNode("GetResponse/GetResponsenormal/Result/Data/OctetString");
        }

        protected virtual bool LoadCf3(IStrategyResult sr, XmlDocument xDoc)
        {
            return false;    //Usata per gli override (SONATA e SSM)
        }
        protected virtual bool LoadCf15(IStrategyResult sr, XmlDocument xDoc)
        {
            return false;    //Usata per gli override (SONATA e SSM)
        }

        protected virtual bool Load_DisconnectControl(IStrategyResult sr, XmlDocument xDoc)
        {
            object risposta = ExtractObjectValueFromNormalResponse(xDoc, "//Data");

            if (risposta == null)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - Error reading DisconnectControl");
                return false;
            }
            else
            {
                if (risposta is byte[])
                {
                    return StorePushedData(sr, risposta as byte[]);
                }
                else
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} - Wrong parameter in DisconnectControl: {risposta.GetType()}");
                    return false;
                }
            }
        }

        protected bool Load_AskEvents(IStrategyResult sr, XmlDocument xDoc, LogSource lsrc) //Ehhhhh??
        {
            object risposta = ExtractObjectValueFromNormalResponse(xDoc, "//Data");

            if (risposta == null)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - Error reading events for {lsrc}");
                return false;
            }
            else
            {
                if (risposta is object[])
                {
                    return Store_Events(sr, lsrc, risposta as object[]);
                }
                else
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} - Wrong parameter in DisconnectControl: {risposta.GetType()}");
                    return false;
                }
            }
        }

        protected bool Load_GsmDiagnostic(IStrategyResult sr, XmlDocument xDoc)
        {
            //Object[2] in caso di richiesta con lista
            //byte      in caso di solo ECL
            //Object[5] in caso di solo LTE_Quality_of_Service
            object[] lResult = ExtractObjectValuesFromListResponse(xDoc);
            if (lResult == null)
                return false;

            if (lResult.Length == 1)
            {
                object tmp = ExtractObjectValueFromNormalResponse(xDoc);
                if (tmp is byte)
                {
                    lResult = new object[2];
                    lResult[1] = tmp;
                }
                else if (tmp is object[])
                {
                    lResult = new object[2];
                    lResult[0] = tmp;
                }
                else
                    return false;
            }

            if (lResult.Length != 2)
                return false;

            bool result = Store_LTESignalLevel(sr, lResult[0]);
            result |= Store_ECL(sr, lResult[1]);
            return result;
        }


        protected virtual bool Load_NonMetrologicalFirmwareVersion(IStrategyResult sr, XmlDocument xDoc)
        {
            object oResult = ExtractObjectValueFromNormalResponse(xDoc);
            return Store_Firmware_version(sr, oResult, FirmwareCategory.non_metrological);
        }

        protected virtual bool Load_IMSetup(IStrategyResult sr, XmlDocument xDoc)
        {
            object oResult = ExtractObjectValueFromNormalResponse(xDoc);
            return Store_IM_SETUP(sr, oResult);
        }

        protected bool Load_SnapshotPeriod(IStrategyResult sr, XmlDocument xDoc)
        {
            object oResult = ExtractObjectValueFromNormalResponse(xDoc);
            return Store_SnapshotPeriod(sr, oResult);
        }

        protected virtual bool Load_BatteryResidual(IStrategyResult sr, XmlDocument xDoc, int index)
        {
            object[] lResult;

            switch (index)
            {
                case 0:
                    lResult = ExtractObjectValuesFromListResponse(xDoc)?.ToArray() ?? new object[2];
                    break;
                case 1:
                case 2:
                    object tmp = ExtractObjectValueFromNormalResponse(xDoc);
                    lResult = new object[2];
                    lResult[index - 1] = tmp;
                    break;
                default:
                    return false;
            }
            return Store_BatteriesResidual(sr, lResult);
        }

        private bool Load_PGV(IStrategyResult sr, XmlDocument xDoc)
        {
            object[] lResult = ExtractObjectValuesFromListResponse(xDoc);
            if (lResult == null)
                return false;
            if (lResult.Length == 4)
            {
                bool result = Store_ValveConfigurationPGV(sr, lResult[0]);
                result |= Store_DaysWithoutCommsThreshold(sr, lResult[1]);
                result |= Store_TamperingAttemptsThreshold(sr, lResult[2]);
                result |= Store_PINcode(sr, lResult[3]);
                return result;
            }
            else
            {
                if (lResult[0] is UInt16)
                    return Store_ValveConfigurationPGV(sr, lResult[0]);
                else if (lResult[0] is object[])
                {
                    object[] lres = lResult[0] as object[];
                    if (lres[0] is UInt16)
                        return Store_DaysWithoutCommsThreshold(sr, lResult[0]);
                    else if (lres[0] is UInt32)
                        return Store_TamperingAttemptsThreshold(sr, lResult[0]);
                }
                return false;
            }
        }

        private bool Load_Events(IStrategyResult sr, LogSource source, XmlDocument xDoc)
        {
            List<MeterEvent> lme = ExtractSimpleEventLogs(xDoc, DateTime.MinValue, source, sr.IDTLT); //Meglio l'ID del GW?
            if (lme != null)
            {
                sr.Events.AddRange(lme);
                //Andrebbe adeguata l'anagrafica CODEVE ma dato che la richiesta eventi NON metro non è Unsolicited ci può pensare il WS
                return true;
            }
            return false;
        }

        protected virtual bool ExtractCF03(IStrategyResult sr, byte[] cfBytes)
        {
            CompactFrames.DiagnosticInformation_CF03 diagnosticCF03 = new CompactFrames.DiagnosticInformation_CF03();
            if (!diagnosticCF03.Extract(cfBytes))
                return false;
            Store_Firmware_version(sr, diagnosticCF03.MetrologicalFirmwareVersion, FirmwareCategory.metrological);
            Store_Firmware_version(sr, diagnosticCF03.NonMetrologicalFirmwareVersion, FirmwareCategory.non_metrological);
            return true;
        }

        protected bool ExtractCF14(IStrategyResult sr, byte[] cfBytes)
        {
            bool result;
            CompactFrames.DailyLoadProfile_CF14 dailyLoadProfile = new CompactFrames.DailyLoadProfile_CF14(BaseTime);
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
            CompactFrames.MetrologicalLogbook_CF15 metrologicalLogbookCF15 = GetCF15();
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
                    UNITS_GdMEventLog tmp = new UNITS_GdMEventLog();
                    tmp.Counter = item.Counter;
                    tmp.DateTime = BaseTime.ConvertUTCToRemoteTime(item.DateTime);
                    tmp.Diagnostic = item.Diagnostic;
                    tmp.IdEvent = item.IdEvent;
                    tmp.TotVb = item.TotVb;
                    tmp.User = item.User;
                    FillStrategyResultWithEvent(tmp, lme, LogSource.metrological);
                }
                sr.Events.AddRange(lme);
                return result;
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


        protected virtual CompactFrames.MetrologicalLogbook_CF15 GetCF15()
        {
            return new CompactFrames.MetrologicalLogbook_CF15();
        }

        protected bool ExtractCF_FW(CompactFrames.TransferStatus_CF cf_fw, IStrategyResult sr, byte[] cfBytes)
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
                        throw new Exception("Unexpected value for Image Tranfer Status");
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
            CompactFrames.TransferStatus_CF22 CF22 = new CompactFrames.TransferStatus_CF22(); // GetCF13(cfBytes);
            return ExtractCF_FW(CF22, sr, cfBytes);

        }

        /// <summary>
        /// Aggiorna il valore di sr.InternalInfo.MissingImageBlocks in base al contenuto della CF
        /// </summary>
        /// <param name="sr">Struttura per inserire la lista dei blocchi mancanti</param>
        /// <param name="cfBytes">CF13 da deserializzare</param>
        protected bool ExtractCF13(IStrategyResult sr, byte[] cfBytes)
        {
            CompactFrames.TransferStatus_CF13 CF13 = GetCF13(cfBytes);
            return ExtractCF_FW(CF13, sr, cfBytes);
        }

        /// <summary>
        /// Metodo per la selezione della giusta 'forma' di CF13: questa è la versione a norma UNI/TS
        /// </summary>
        /// <param name="cfBytes">Buffer contenente la CF13: in alcuni casi al suo interno sono contenute info per la corretta selezione</param>
        /// <returns>CF13 deserializzata</returns>
        protected virtual CompactFrames.TransferStatus_CF13 GetCF13(byte[] cfBytes)
        {
            return new CompactFrames.TransferStatus_CF13();
        }

        private void HandleSetResponse(MeterCommandResult mcr, XmlDocument xDoc, CommandResponseMessage dataMessage, IStrategyResult sr)
        {
            if (xDoc != null)
            {
                DlmsResult CommandResult = GetWriteResult(xDoc);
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

        //Praticamente uguale a quella nei NameReference del protocollo
        private DlmsResult GetWriteResult(XmlDocument xDoc)
        {
            if (xDoc != null)
            {
                XmlNode nodeResult = xDoc.SelectSingleNode("//Result/@Value");
                if (nodeResult != null)
                {
                    string strValue = nodeResult.Value;
                    if (!string.IsNullOrEmpty(strValue))    //Simone: questa condizione non si dovrebbe verificare praticamente mai
                        return (DlmsResult)Enum.Parse(typeof(DlmsResult), strValue);
                }
            }
            return DlmsResult.NoAnswer;
        }
    }
}