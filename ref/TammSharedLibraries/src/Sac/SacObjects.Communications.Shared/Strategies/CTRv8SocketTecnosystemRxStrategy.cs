using System;
using SACObjects.Communications.Protocols;
using PersistentStore;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using SACObjects.Abstractions.SharedHelpers;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;


namespace SACObjects.Communications.Strategies
{
    public class CtrV8SocketTecnosystemRxStrategy : CtrV8SocketBaseRxStrategy
    {
        public CtrV8SocketTecnosystemRxStrategy(CtrV8SocketProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV8TecnosystemDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            BaseDataMan.EventsInfoMapper = DeviceEventsMapper.GetEventsInfoMapper(anagrafica.COST.ToString());

            //Lasciato a true su richiesta di Arecchi Tecnosystem che lamenta una chiusura troppo anticipata della connessione
            //waitForEndSessionAnswer = false; //qui e' necessario perche' nella classe CTRBaseStrategy e' a true
        }


        protected override void CustomIdsCorrection(CTRObjectLists objectListsToQuery)
        {
            if ((objectListsToQuery != null) && (meterInfo != null) && (!string.IsNullOrEmpty(meterInfo.CIA)))
            {
                switch (meterInfo.CIA.ToUpper())
                {
                    case "PICO":
                        objectListsToQuery.Remove(CtrObj.Qm_1h);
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
         * Il download del firmware viene effettuato in pacchetti a trama lunga, con un ACK per ogni pacchetto inviato.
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
        protected override void DownloadFirmware(string firmwareFileName, byte channel, StrategyRegistryEnhanced anagrafica, PADL padl, IStrategyResult sr)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT}: firmwareFileName='{1}'", firmwareFileName);

            for (int i = 0; i < ctrCommandManager.procedureData.firmwareDownloadData.identify.Length; i++)
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: *XX* softwareId[{i}]: {ctrCommandManager.procedureData.firmwareDownloadData.identify[i]}");
            for (int i = 0; i < ctrCommandManager.procedureData.firmwareDownloadData.cia.Length; i++)
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: *XX* cia[{i}]: {ctrCommandManager.procedureData.firmwareDownloadData.cia[i]}");
            for (int i = 0; i < ctrCommandManager.procedureData.firmwareDownloadData.vf.Length; i++)
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: *XX* vf[{i}]: {ctrCommandManager.procedureData.firmwareDownloadData.vf[i]}");
            for (int i = 0; i < ctrCommandManager.procedureData.firmwareDownloadData.activationDate.Length; i++)
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: *XX* activationDate[{i}]: {ctrCommandManager.procedureData.firmwareDownloadData.activationDate[i]}");

            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                //Trama lunga
                const int TRAMA_LUNGA = 1000;
                const int answerTimeout = 60000;
                //using (FileStream firmwareFile = new FileStream(firmwareFilePathName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {

                    int fileSize = (int)availableCommands.FirmwareCache.GetSize(firmwareFileName);
                    if (fileSize <= 0)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT}: Firmware file {firmwareFileName} non trovato, procedura di download abortita");
                        ctrCommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                        return;
                    }
                    int numberOfSegments = fileSize / TRAMA_LUNGA;
                    if (fileSize % TRAMA_LUNGA > 0)
                        numberOfSegments++;

                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: fileSize: {fileSize}, segmLength: {TRAMA_LUNGA}, numberOfSegments: {numberOfSegments}");

                    //Il pacchetto di init e' sempre a trama corta
                    CtrDownloadDataTC initializationData = new CtrDownloadDataTC();
                    FillDataForDownloadInitialization(ref initializationData, fileSize, numberOfSegments, ctrCommandManager.procedureData.firmwareDownloadData);

                    if ((padl.status == (byte)padlStatus.Downloading) && (IsSameFirmware(padl.ident, ctrCommandManager.procedureData.firmwareDownloadData.identify)) && (padl.segm <= numberOfSegments))
                    {
                        //Ho aggiunto la condizione padl.segm <= numberOfSegments per sicurezza. In realtà padl.segm può essere maggiore del numero di segmenti 
                        //totali solo per un errore nel padl.segm o perchè un download che era stato iniziato con trama corta è stato interrotto ed è stato ripreso 
                        //usando la trama lunga. In ambedue i casi conviene ricominciare da capo il download.

                        LoggerManager.Debug($"ID {anagrafica.IDTLT}: Sto continuando un download già avviato. Non mando la inizializzazione.");

                        ctrCommandManager.procedureData.firmwareDownloadData.downloadedSegments = (int)padl.segm;
                        ctrCommandManager.procedureData.firmwareDownloadData.totalSegments = numberOfSegments;
                        LoggerManager.Debug("ID {0}: Percentuale di avanzamento di partenza = {1:0.0}%. Segmento {2} di {3}.",
                            anagrafica.IDTLT,
                            ((float)ctrCommandManager.procedureData.firmwareDownloadData.downloadedSegments /
                            (float)ctrCommandManager.procedureData.firmwareDownloadData.totalSegments) * (float)100,
                            ctrCommandManager.procedureData.firmwareDownloadData.downloadedSegments,
                            ctrCommandManager.procedureData.firmwareDownloadData.totalSegments);
                    }
                    else
                    {
                        CtrPacket pckD = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, 0, initializationData);
                        LoggerManager.Debug($"ID {anagrafica.IDTLT}: Devo iniziare un nuovo download. Preparato messaggio di inizializzazione.");

                        ctrCommandManager.procedureData.firmwareDownloadData.downloadedSegments = 0;
                        ctrCommandManager.procedureData.firmwareDownloadData.totalSegments = numberOfSegments; ctrBaseProtocol.PackSend(pckD, false);

                        LoggerManager.Debug($"ID {anagrafica.IDTLT}: Inviato messaggio di inizializzazione; in attesa della risposta");

                        CtrPacket answPack;
                        ctrBaseProtocol.ReceiveUnpack(out answPack, answerTimeout);
                        StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.APP_ACK_V8, CtrStructs.NONE);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT}:Ricevuto pacchetto Ack all'inizializzazione.");
                            //Quando il misuratore riceve l'inizializzazione mette il padl.status = Downloading ed il padl.segment = 0
                            //Lo faccio anche io per poter iniziare un nuovo download
                            padl.segm = 0;
                            padl.status = (byte)padlStatus.Downloading;
                        }
                        else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                        {
                            LoggerManager.Warn($"ID {anagrafica.IDTLT}: Ricevuto pacchetto di tipo Nack all'inizializzazione; procedura di download abortita.");
                            ctrCommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                            return;
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {anagrafica.IDTLT}: Ricevuto pacchetto non di tipo Ack o Nack all'inizializzazione; procedura di download abortita.");
                            ctrCommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                            return;
                        }
                    }
                    CtrDownloadDataTL downloadData_TL = new CtrDownloadDataTL();
                    CopyToTL(downloadData_TL, initializationData);
                    downloadData_TL.byGruppoC = 1;
                    downloadData_TL.byGruppoS = 1;
                    SendFirmwareDataByTL(downloadData_TL, firmwareFileName, padl, sr);
                }
            }
            else
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
                ctrCommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
            }
        }


        long position = 0;

        /// <summary>
        /// Preparzione pacchetti da spedire
        /// </summary>
        /// <param name="downloadData_TL">Pacchetto DATI CTR per il DownLoad del codice già inizializzato per le parti comuni a tutte le trasmissioni</param>
        /// <param name="firmwareFileName">Nome del file da leggere e spedire</param>
        /// <param name="padl">Parametri per il Download</param>
        /// <returns>True se il codice è stato completamente ricevuto dal dispositivo remoto</returns>
        protected virtual bool SendFirmwareDataByTL(CtrDownloadDataTL downloadData_TL, string firmwareFileName, PADL padl, IStrategyResult sr)
        {
            bool retVal = false;
            LoggerManager.Debug($"ID {anagrafica.IDTLT}: ctrCommandManager.procedureData.firmwareDownloadData.totalSegments: {ctrCommandManager.procedureData.firmwareDownloadData.totalSegments}");

            const int SEGMLENGTH = 1000;
            byte[] tmpSegment = new byte[SEGMLENGTH]; //buffer dati che via via conterrà i segmenti di codice da trsmettere
            byte[] readChunk;

            //Potrebbe accadere che riprendo un download già iniziato, invio il primo blocco di 8 segmenti e non ricevo ack. 
            //In tal caso il download status non verrebbe inizializzato e rimarrebbe ad n/a. Per questo aggiungo una inizializzazione qui.
            sr.MeterInfo.DownloadStatus = string.Format("{0}/{1}", (ushort)(padl.segm + 1), ctrCommandManager.procedureData.firmwareDownloadData.totalSegments.ToString());

            while (padl.segm < ctrCommandManager.procedureData.firmwareDownloadData.totalSegments && padl.status == (byte)padlStatus.Downloading)
            {
                if (padl.segm == ctrCommandManager.procedureData.firmwareDownloadData.totalSegments)
                {
                    Array.Clear(tmpSegment, 0, tmpSegment.Length);
                }
                //firmwareFile.Seek(padl.segm * SEGMLENGTH, SeekOrigin.Begin);
                //firmwareFile.Read(tmpSegment, 0, SEGMLENGTH);
                int readResult = availableCommands.FirmwareCache.Read(firmwareFileName, (uint)position, (uint)SEGMLENGTH, out readChunk);
                if (readResult == 0)
                {
                    //Devo inviare sempre un segmento lungo SEGMLENGTH bytes
                    if (readChunk.Length == SEGMLENGTH)
                    {
                        tmpSegment = readChunk;
                    }
                    else if (readChunk.Length < SEGMLENGTH)
                    {
                        Array.Copy(readChunk, 0, tmpSegment, 0, readChunk.Length);
                    }
                    else
                    {
                        LoggerManager.Info($"ID {anagrafica.IDTLT}: Numero di bytes letti superiore alla lunghezza del segmento. Interrompo il download.");
                    }
                    position += SEGMLENGTH;
                }
                else
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Segment reading error {firmwareFileName} [error code {readResult}] Transfer aborted");
                    break;
                }
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: *XX* lettura da file del segmento {padl.segm + 1}, padl.status: {padl.status}");

                if (executeResult == MeterCommunicationResult.OK_OK)
                {
                    //Predisposizione parti del pacchetto DATI dipendenti dal segmento da spedire
                    downloadData_TL.wSegmento = UintHelper.SwapUshort(padl.segm);
                    downloadData_TL.SetByCodiceArray(tmpSegment);
                    downloadData_TL.byWDB = ctrBaseProtocol.GetNextSessionWriteDataBlock();
                    retVal = SendSegmentByTL(downloadData_TL, ref padl);
                    if (retVal)
                    {
                        ctrCommandManager.procedureData.firmwareDownloadData.downloadedSegments = (int)padl.segm;
                        LoggerManager.Debug("ID {0}: Spedito correttamente il segmento {1} di {2} (Percentuale di avanzamento: {3:0.0}%)",
                            anagrafica.IDTLT,
                            ctrCommandManager.procedureData.firmwareDownloadData.downloadedSegments,
                            ctrCommandManager.procedureData.firmwareDownloadData.totalSegments,
                            ((float)ctrCommandManager.procedureData.firmwareDownloadData.downloadedSegments /
                            (float)ctrCommandManager.procedureData.firmwareDownloadData.totalSegments) * (float)100);

                        sr.MeterInfo.DownloadStatus = string.Format("{0}/{1}", (ushort)(padl.segm + 1), ctrCommandManager.procedureData.firmwareDownloadData.totalSegments.ToString());
                    }
                    else
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT}: Errore non recuperabile durante l'invio del segmento dati {padl.segm + 1}");
                        break;
                    }
                }
                else
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT}: Rilevato errore di tipo {executeResult} prima di inviare il segmento {padl.segm + 1}");
                    retVal = false;
                    break;
                }
            }   //fine while
            if (retVal)
            {
                //ctrCommandManager.procedureData.firmwareDownloadData.mcr.Avanzamento = 100;
                ctrCommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Download del Firmware completato");
            }
            else
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Download del Firmware interrotto");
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
        private bool SendSegmentByTL(CtrDownloadDataTL downloadData_TL, ref PADL padl)
        {
            bool EndWhile = false;
            bool KeepOn = false;
            int Errors = 0;

            const int MAX_ERROR_ALLOWED = 3;    //oppure ctrCommandManager.procedureData.firmwareDownloadData.totalSegments / 10 ???
                                                //CTRBaseProtocol protocol = (CTRBaseProtocol)baseProtocol;

            while (!EndWhile)
            {
                //Preparo il segmento
                CtrPacket pckD = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 128, 0, downloadData_TL);
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Preparato messaggio per segmento {UintHelper.SwapUshort(downloadData_TL.wSegmento)}");
                //Invio il segmento
                ((CtrV8SocketProtocol)ctrBaseProtocol).PackSendTramaLunga(pckD, false);
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Segmento {UintHelper.SwapUshort(downloadData_TL.wSegmento)} inviato");
                //Attendo risposta
                CtrPacket answPack;
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Attesa risposta al di fine gruppo");
                int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, padl.to_ack * 1000 + AnswerTimeout);
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Dopo la ReceiveUnpack: nRx: {nRx}");
                if (nRx > 0)
                {
                    StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.APP_ACK_V8, CtrStructs.NONE);
                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT}: Ricevuto pacchetto ACK");
                        EstrazioneNuovoPadl(answPack, ref padl);    //Essendo arrivato un ACK sull'invio di un solo segmento non vado a vedere altro, per me è OK
                        KeepOn = true;
                        EndWhile = true;
                    }
                    else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT}: Ricevuto pacchetto di tipo NACK, tentativo di ripartenza dal segmento {UintHelper.SwapUshort(downloadData_TL.wSegmento)}");
                        EstrazioneNuovoPadl(answPack, ref padl);
                        Errors++;
                        if (Errors >= MAX_ERROR_ALLOWED)
                        {
                            LoggerManager.Warn($"ID {anagrafica.IDTLT}: Troppi errori durante il DownLoad del firmware");
                            ctrCommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                            EndWhile = true;
                        }
                    }
                    else
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT}: Ricevuto pacchetto non di tipo Ack o Nack di fine gruppo; procedura di download abortita");
                        ctrCommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                        EndWhile = true;
                    }
                }
                else
                {
                    //qui non devo mettere ctrCommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                    //perchè potrebbe essere scaduto il timeout, nel qual caso deve restare
                    //ctrCommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.InProgress;
                    executeResult = ctrBaseProtocol.MapReceiveError(nRx);
                    EndWhile = true;
                }
            }//Fine while

            return KeepOn;
        }

        /// <summary>
        /// Recupero informazioni relative al PADL dal pachetto ACK/NACK (personalizzazione TECNOSYSTEM GROUP)
        /// </summary>
        protected void EstrazioneNuovoPadl(CtrPacket answPack, ref PADL padl)
        {
            //Questo codice è molto simile ad altro contenuto in CTRV8_DataManager.ExtractPADLValue
            //forse potrebbe essere realizzata una funzioncina a comune??
            uint index = 117;
            padl.status = answPack.PacketData[index++];
            for (int i = 0; i < 4; i++)
                padl.ident[i] = answPack.PacketData[index++];
            padl.trama = answPack.PacketData[index++];
            padl.gruppo = answPack.PacketData[index++];
            padl.to_pck = answPack.PacketData[index++];
            padl.to_ack = answPack.PacketData[index++];
            padl.segm = (ushort)UintHelper.ByteArrToUInt(answPack.PacketData, index, 2);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} padl dump: {padl}");
        }
    }
}
