using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.HAL.DataManager;
using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.Types;
using System.IO;
using System.Globalization;
using System.Text;

namespace TammMobile.Comm.Ctr.HAL.Strategies
{
    public class CTRV8_Socket_Tecnosystem_Rx_Strategy : CTRV8_Socket_Base_Rx_Strategy
    {
        public CTRV8_Socket_Tecnosystem_Rx_Strategy(CTRV8SocketProtocol protocol, StrategyRegistry anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new CTRV8_Tecnosystem_DataManager();
            //Lasciato a true su richiesta di Arecchi Tecnosystem che lamenta una chiusura troppo anticipata della connessione
            //waitForEndSessionAnswer = false; //qui e' necessario perche' nella classe CTRBaseStrategy e' a true
        }

        public const string pitagoraCia = "PITAG";
        public const string picoElcorTecnosystemCia = "ECOR3";
        public const string picoElcorMetrixItaliaCia = "PICO";

        
        protected override List<object> FetchWriteRegisterVoluntaryIssues(CTRObj[] traceBIDs, CTRObj[] traceCBIDs)
        {
            if (traceCBIDs.Length == 0)
                return null;

            List<object> writeRegisterDataList = new List<object>();

            int maxNumberOfIDs = 6;
            int messageCountForCfgSpontanee = traceCBIDs.Length > maxNumberOfIDs ? 2 : 1;
            int messageCount = messageCountForCfgSpontanee + 2;

            byte messageNumber = 0;

            CTRQ_WriteRegisterData reqData;
            CTRObj obj;
            ushort id;
            byte[] value;
            int index;

            for (int i = 0; i < messageCountForCfgSpontanee; i++)
            {
                reqData = PrepareWriteRegisterData(messageNumber);
                writeRegisterDataList.Add(reqData);
                messageNumber++;

                obj = (CTRObj)Enum.Parse(typeof(CTRObj), string.Format(CultureInfo.InvariantCulture, "CfgSpontanee{0}", i), true);
                id = (ushort)obj;
                StringBuilder sb = new StringBuilder();
                int from = i * maxNumberOfIDs;
                int to = Math.Min((i + 1) * maxNumberOfIDs, traceCBIDs.Length);
                for (int j = from; j < to; j++)
                {
                    if (sb.Length > 0)
                        sb.Append(";");
                    sb.Append(((ushort)traceCBIDs[j]).ToString("X4", CultureInfo.InvariantCulture));
                }
                value = BaseDataMan.FormatValue(obj, sb.ToString());
                if (value == null)
                {
                    throw new ArgumentException("Unsupported value type for object 0x" + id.ToString("X4"));
                }

                index = 0;
                reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                for (int ii = 0; ii < value.Length; ii++)
                {
                    reqData.setWObjectsElementAtIndex(value[ii], index + ii);
                }

                reqData.byNrObj++;
            }

            reqData = PrepareWriteRegisterData(messageNumber);
            writeRegisterDataList.Add(reqData);
            messageNumber++;

            obj = CTRObj.InboundDataCommunicationParameters;
            id = (ushort)obj;
            //string val = "0;1;0";
            string val = "disabilita";
            value = BaseDataMan.FormatValue(obj, val);
            if (value == null)
            {
                throw new ArgumentException("Unsupported value type for object 0x" + id.ToString("X4"));
            }

            index = 0;
            reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
            reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

            for (int ii = 0; ii < value.Length; ii++)
            {
                reqData.setWObjectsElementAtIndex(value[ii], index + ii);
            }

            reqData.byNrObj++;

            reqData = PrepareWriteRegisterData(messageNumber);
            writeRegisterDataList.Add(reqData);
            messageNumber++;

            obj = CTRObj.InboundSMSCommunicationParameters;
            id = (ushort)obj;
            val = "0;1;0";
            value = BaseDataMan.FormatValue(obj, val);
            if (value == null)
            {
                throw new ArgumentException("Unsupported value type for object 0x" + id.ToString("X4"));
            }

            index = 0;
            reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
            reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

            for (int ii = 0; ii < value.Length; ii++)
            {
                reqData.setWObjectsElementAtIndex(value[ii], index + ii);
            }

            reqData.byNrObj++;
            return writeRegisterDataList;
        }

        protected override void customIdsCorrection(CTRObjectLists objectListsToQuery)
        {
            if ((objectListsToQuery != null) && (meterInfo != null) && (!string.IsNullOrEmpty(meterInfo.CIA)))
            {
                switch (meterInfo.CIA.ToUpper())
                {
                    case "PICO":
                        objectListsToQuery.Remove(CTRObj.Qm1h);
                        break;
                    default:
                        break;
                }
            }
        }


        //Il metodo DownloadFirmware base si trova nella CTRV8_Socket_Base_Rx_Strategy, questo override è stato
        //fatto per permettere una modifica per TECNOSYSTEM GROUP
        /* DOWNLOAD DEL FIRMWARE secondo TECNOSYSTEM GROUP per PITAGORA
         * 
         * Il download del firmware viene effettuato in pacchetta a trama lunga, con un ACK per ogni pacchetto inviato.
         * Nei pacchetti ACK e NACK in fondo al campo dati, negli 11 byte dalla posizione [124] alla [134] compresi (in trama DATI),
         * viene inviato il valore aggiornato dell'oggetto PADL (aggiornato in base all'esito dell'invio del pacchetto).
         * In caso di NACK è possibile che il progressivo PADL.segm (l'ultimo pacchetto scaricato correttamente) torni indietro
         * di qualche unità: questo perché i banchi della flash di Pitagora possono essere resettati solo a blocchi di 4096 byte.
         * Per velocizzare le operazioni in caso di pacchetto doppio, se uno dei due ha già ricevuto un ACK l'altro viene
         * ignorato (non viene inviata risposta).
         * E' possibile impostare una data di attivazione del nuovo firmware nel passato: tuttavia il bootloader per cambiare il 
         * firmware su Pitagora viene attivato solo alla fine della giornata gas, per preservare la coerenza delle trame.
         */
        //Ma channel non dovrebbe essere per forza 0???
        protected override void DownloadFirmware(string firmwareFilePathName, byte channel, StrategyRegistry anagrafica, PADL padl, StrategyResult sr,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacketShortFrame,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacketLongFrame,
            Func<byte[]> receivePacket)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo; FirmwareFilePathName='{1}'", anagrafica.CODUTE, firmwareFilePathName), LoggerLevel.Debug, LoggerTypes.TextFile);

            for (int i = 0; i < procedureData.firmwareDownloadData.identify.Length; i++)
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} *XX* softwareId[{1}] = {2}", anagrafica.CODUTE, i, procedureData.firmwareDownloadData.identify[i]), LoggerLevel.Debug, LoggerTypes.TextFile);
            for (int i = 0; i < procedureData.firmwareDownloadData.cia.Length; i++)
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} *XX* cia[{1}] = {2}", anagrafica.CODUTE, i, procedureData.firmwareDownloadData.cia[i]), LoggerLevel.Debug, LoggerTypes.TextFile);
            for (int i = 0; i < procedureData.firmwareDownloadData.vf.Length; i++)
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} *XX* vf[{1}] = {2}", anagrafica.CODUTE, i, procedureData.firmwareDownloadData.vf[i]), LoggerLevel.Debug, LoggerTypes.TextFile);
            for (int i = 0; i < procedureData.firmwareDownloadData.activationDate.Length; i++)
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} *XX* activationDate[{1}] = {2}", anagrafica.CODUTE, i, procedureData.firmwareDownloadData.activationDate[i]), LoggerLevel.Debug, LoggerTypes.TextFile);

            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    if (!File.Exists(firmwareFilePathName))
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Firmware file {1} non trovato, procedura di download abortita.",
                            anagrafica.CODUTE, firmwareFilePathName), LoggerLevel.Warning, LoggerTypes.TextFile);
                        procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                        return;
                    }

                    //Trama lunga
                    const int TRAMA_LUNGA = 1000;
                    const int answerTimeout = 60000;
                    using (FileStream firmwareFile = new FileStream(firmwareFilePathName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        CTRBaseProtocol protocol = (CTRBaseProtocol)baseProtocol;

                        int fileSize = (int)firmwareFile.Length;
                        int numberOfSegments = fileSize / TRAMA_LUNGA;
                        if (fileSize % TRAMA_LUNGA > 0)
                            numberOfSegments++;

                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} fileSize = {1}, segmLength = {2}, numberOfSegments = {3}",
                            anagrafica.CODUTE, fileSize, TRAMA_LUNGA, numberOfSegments), LoggerLevel.Debug, LoggerTypes.TextFile);

                        //Il pacchetto di init e' sempre a trama corta
                        CTR_DownloadData_TC initializationData = new CTR_DownloadData_TC();
                        fillDataForDownloadInitialization(ref initializationData, fileSize, numberOfSegments, procedureData.firmwareDownloadData);

                        if ((padl.status == (byte)PadlStatus.Downloading) && (isSameFirmware(padl.ident, procedureData.firmwareDownloadData.identify)) && (padl.segm <= numberOfSegments))
                        {
                            //Ho aggiunto la condizione padl.segm <= numberOfSegments per sicurezza. In realtà padl.segm può essere maggiore del numero di segmenti 
                            //totali solo per un errore nel padl.segm o perchè un download che era stato iniziato con trama corta è stato interrotto ed è stato ripreso 
                            //usando la trama lunga. In ambedue i casi conviene ricominciare da capo il download.
                            
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Sto continuando un download già avviato. Non mando la inizializzazione.",
                                anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

                            procedureData.firmwareDownloadData.downloadedSegments = (int)padl.segm;
                            procedureData.firmwareDownloadData.totalSegments = numberOfSegments;
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Percentuale di avanzamento di partenza = {1:0.0}%. Segmento {2} di {3}.",
                                anagrafica.CODUTE,
                                ((float)procedureData.firmwareDownloadData.downloadedSegments /
                                (float)procedureData.firmwareDownloadData.totalSegments) * (float)100,
                                procedureData.firmwareDownloadData.downloadedSegments,
                                procedureData.firmwareDownloadData.totalSegments),
                                LoggerLevel.Debug, LoggerTypes.TextFile);
                        }
                        else
                        {
                            //CTR_DownloadPacket pckD = new CTR_DownloadPacket(CTRBaseProtocol.broadcastAddress, 0, 0, initializationData.structToByteArray());
                            CtrPacket pckD = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, 0, initializationData);
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Devo iniziare un nuovo download. Preparato messaggio CTR_DownloadPacket di inizializzazione.",
                                anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                            
                            procedureData.firmwareDownloadData.downloadedSegments = 0;
                            procedureData.firmwareDownloadData.totalSegments = numberOfSegments; protocol.PackSend(pckD, false);

                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inviato messaggio CTR_DownloadPacket di inizializzazione; in attesa della risposta",
                                anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

                            CtrPacket answPack = new CtrPacket();
                            int nRx = protocol.ReceiveUnpack(ref answPack, answerTimeout);
                            StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AppAckV8, CTRStruct.None);
                            if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto Ack all'inizializzazione.", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                                //Quando il misuratore riceve l'inizializzazione mette il padl.status = Downloading ed il padl.segment = 0
                                //Lo faccio anche io per poter iniziare un nuovo download
                                padl.segm = 0;
                                padl.status = (byte)PadlStatus.Downloading;
                            }
                            else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto di tipo Nack all'inizializzazione; procedura di download abortita.", anagrafica.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                                return;
                            }
                            else
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto non di tipo Ack o Nack all'inizializzazione; procedura di download abortita.", anagrafica.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                                return;
                            }
                        }
                        CTR_DownloadData_TL downloadData_TL = new CTR_DownloadData_TL();
                        copyToTL(downloadData_TL, initializationData);
                        downloadData_TL.byGruppoC = 1;
                        downloadData_TL.byGruppoS = 1;
                        sendFirmwareDataByTL(downloadData_TL, firmwareFile, padl, sr);
                    }
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
                            anagrafica.CODUTE, executeResult), LoggerLevel.Information, LoggerTypes.TextFile);

                    procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        /// <summary>
        /// Preparzione pacchetti da spedire
        /// </summary>
        /// <param name="downloadData_TL">Pacchetto DATI CTR per il DownLoad del codice già inizializzato per le parti comuni a tutte le trasmissioni</param>
        /// <param name="firmwareFile">Stream da cui leggere il codice da spedire</param>
        /// <param name="padl">Parametri per il Download</param>
        /// <returns>True se il codice è stato completamente ricevuto dal dispositivo remoto</returns>
        protected virtual bool sendFirmwareDataByTL(CTR_DownloadData_TL downloadData_TL, FileStream firmwareFile, PADL padl, StrategyResult sr)
        {
            bool retVal = false;
            //bool groupRetVal = false;
            LoggerManager.GetInstance().Write(string.Format("Inizio metodo procedureData.firmwareDownloadData.totalSegments = {0};",
                procedureData.firmwareDownloadData.totalSegments), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                const int SEGMLENGTH = 1000;
                byte[] tmpSegment = new byte[SEGMLENGTH]; //buffer dati che via via conterrà i segmenti di codice da trsmettere
                int iErrorCounter = 0;  //Contatatore di errori per limitare i tentativi di DL (fuori specifica CTR)

                //Potrebbe accadere che riprendo un download già iniziato, invio il primo blocco di 8 segmenti e non ricevo ack. 
                //In tal caso il download status non verrebbe inizializzato e rimarrebbe ad n/a. Per questo aggiungo una inizializzazione qui.
                sr.MeterInfo.DownloadStatus = string.Format("{0}/{1}", (ushort)(padl.segm + 1), procedureData.firmwareDownloadData.totalSegments.ToString());

                while (padl.segm <= procedureData.firmwareDownloadData.totalSegments && padl.status == (byte)PadlStatus.Downloading)
                {
                    if (padl.segm == procedureData.firmwareDownloadData.totalSegments)  
                    {
                        Array.Clear(tmpSegment, 0, tmpSegment.Length);
                    }
                    firmwareFile.Seek(padl.segm * SEGMLENGTH, SeekOrigin.Begin);
                    firmwareFile.Read(tmpSegment, 0, SEGMLENGTH);

                    LoggerManager.GetInstance().Write(string.Format("*XX* lettura da file del segmento {0}, padl.status = {1}",
                        padl.segm + 1, padl.status), LoggerLevel.Debug, LoggerTypes.TextFile);

                    if (executeResult == CommunicationResult.OK)
                    {
                        //Predisposizione parti del pacchetto DATI dipendenti dal segmento da spedire
                        downloadData_TL.wSegmento = UintHelper.SwapUshort(padl.segm);
                        downloadData_TL.setByCodiceArray(tmpSegment);
                        downloadData_TL.byWDB = GetNextSessionWriteDataBlock();
                        retVal = sendSegmentByTL(downloadData_TL, ref padl, ref iErrorCounter);
                        if (retVal)
                        {
                            procedureData.firmwareDownloadData.downloadedSegments = (int)padl.segm;
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Spedito correttamente il segmento {1} di {2} (Percentuale di avanzamento: {3:0.0}%)",
                                anagrafica.CODUTE, 
                                procedureData.firmwareDownloadData.downloadedSegments, 
                                procedureData.firmwareDownloadData.totalSegments,
                                ((float)procedureData.firmwareDownloadData.downloadedSegments /
                                (float)procedureData.firmwareDownloadData.totalSegments) * (float)100),
                                LoggerLevel.Debug, LoggerTypes.TextFile);

                            sr.MeterInfo.DownloadStatus = string.Format("{0}/{1}", (ushort)(padl.segm + 1), procedureData.firmwareDownloadData.totalSegments.ToString());
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore non recuperabile durante l'invio del segmento dati {1}",
                                anagrafica.CODUTE, executeResult, padl.segm+1), LoggerLevel.Warning, LoggerTypes.TextFile);
                            break;
                        }
                    }
                    else
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Rilevato errore di tipo {1} prima di inviare il segmento {2}",
                            anagrafica.CODUTE, executeResult, padl.segm+1), LoggerLevel.Warning, LoggerTypes.TextFile);
                        retVal = false;
                        break;
                    }
                }   //fine while
                if (retVal == true)
                {
                    //procedureData.firmwareDownloadData.mcr.Avanzamento = 100;
                    procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Download del Firmware completato", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Download del Firmware interrotto", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                }

            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            return retVal;
        }

        /// <summary>
        /// Invio di un singolo pacchetto contenente un segmento di codice
        /// </summary>
        /// <param name="downloadData_TL">Pacchetto DATI CTR completo da spedire per il DownLoad del codice</param>
        /// <param name="channel">Canale su cui trasmettere</param>
        /// <param name="padl">Parametri per il Download da aggiornare in base alla riposta ACK/NACK</param>
        /// <param name="iErrorCnt">Contatore degli errori in trasmissione</param>
        /// <returns>True se il codice del segmento richiesto è stato ricevuto dal dispositivo remoto</returns>
        private bool sendSegmentByTL(CTR_DownloadData_TL downloadData_TL, ref PADL padl, ref int iErrorCnt)
        {
            bool downloaddaproseguire = false;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                const int MAX_ERROR_ALLOWED = 5;    //oppure procedureData.firmwareDownloadData.totalSegments / 10 ???
                //CTRBaseProtocol protocol = (CTRBaseProtocol)baseProtocol;
                
                //Preparo il segmento
                //CTR_DownloadPacket pckD = new CTR_DownloadPacket(CTRBaseProtocol.broadcastAddress, 128, 0, downloadData_TL.structToByteArray());
                CtrPacket pckD = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 128, 0, downloadData_TL);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Preparato messaggio CTR_DownloadPacket per segmento {1}",
                    anagrafica.CODUTE, UintHelper.SwapUshort(downloadData_TL.wSegmento)), LoggerLevel.Debug, LoggerTypes.TextFile);
                //Invio il segmento
                protocol.PackSendTramaLunga(pckD, false);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Segmento {1} inviato", anagrafica.CODUTE, UintHelper.SwapUshort(downloadData_TL.wSegmento)),
                    LoggerLevel.Debug, LoggerTypes.TextFile);
                //Attendo risposta
                CtrPacket answPack = new CtrPacket();
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Attesa risposta al CTR_DownloadPacket di fine gruppo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                int nRx = protocol.ReceiveUnpack(ref answPack, padl.to_ack * 1000 + AnswerTimeout);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Dopo la ReceiveUnpack: nRx = {1}", anagrafica.CODUTE, nRx), LoggerLevel.Debug, LoggerTypes.TextFile);
                if (nRx > 0)
                {
                    StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AppAckV8, CTRStruct.None);                        
                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto ACK al CTR_DownloadPacket", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        EstrazioneNuovoPADL(answPack, ref padl);    //Essendo arrivato un ACK sull'invio di un solo segmento non vado a vedere altro, per me è OK
                        downloaddaproseguire = true;                           
                    }
                    else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto di tipo NACK al CTR_DownloadPacket, tentativo di ripartenza dal segmento {1}", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        EstrazioneNuovoPADL(answPack, ref padl);
                        iErrorCnt++;
                        if (iErrorCnt > MAX_ERROR_ALLOWED)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Troppi errori durante il DownLoad del firmware", anagrafica.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                            procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                            downloaddaproseguire = false;
                        }
                        else
                        {
                            downloaddaproseguire = true;
                        }
                    }
                    else
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto non di tipo Ack o Nack al CTR_DownloadPacket di fine gruppo; procedura di download abortita", anagrafica.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                        procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                        downloaddaproseguire = false;
                    }
                }
                else
                {
                    //qui non devo mettere procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                    //perchè potrebbe essere scaduto il timeout, nel qual caso deve restare
                    //procedureData.firmwareDownloadData.mcr.Esito = StatoComando.InEsecuzione;
                    executeResult = protocol.mapReceiveError(nRx);
                    downloaddaproseguire = false;
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            return downloaddaproseguire;
        }

        /// <summary>
        /// Recupero informazioni relative al PADL dal pachetto ACK/NACK (personalizzazione TECNOSYSTEM GROUP)
        /// </summary>
        protected void EstrazioneNuovoPADL(CtrPacket answPack, ref PADL padl)
        {
            //Questo codice è molto simile ad altro contenuto in CTRV8_DataManager.ExtractPADLValue
            //forse potrebbe essere realizzata una funzioncina a comune??
            uint index = 117;
            padl.status = answPack.packetData[index++];
            for (int i = 0; i < 4; i++)
                padl.ident[i] = answPack.packetData[index++];
            padl.trama = answPack.packetData[index++];
            padl.gruppo = answPack.packetData[index++];
            padl.to_pck = answPack.packetData[index++];
            padl.to_ack = answPack.packetData[index++];
            padl.segm = (ushort)UintHelper.ByteArrToUInt(answPack.packetData, index, 2);
        }

    }
}
