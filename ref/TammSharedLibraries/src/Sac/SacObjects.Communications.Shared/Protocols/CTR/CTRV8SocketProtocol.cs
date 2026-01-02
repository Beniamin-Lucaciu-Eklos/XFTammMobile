using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.IO;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class CtrV8SocketProtocol : CtrBaseProtocol
    {

        const int ixFunct = 4;          //indice byte iniziale campo Funct
        const int ixStruct = 5;         //indice byte iniziale campo Struct
        const int ixCPA = 135;          //indice byte iniziale campo CPA


        public class CtrV8DataPacket : GeneralPacket
        {

            public CtrV8DataPacket()
                : base(142)
            {
            }

            public byte byStx { get { return GetByte(0); } set { SetByte(value, 0); } }
            public byte byAdd1 { get { return GetByte(1); } set { SetByte(value, 1); } }
            public byte byAdd0 { get { return GetByte(2); } set { SetByte(value, 2); } }
            public byte byProfi { get { return GetByte(3); } set { SetByte(value, 3); } }
            public byte byFunct { get { return GetByte(4); } set { SetByte(value, 4); } }
            public byte byStruct { get { return GetByte(5); } set { SetByte(value, 5); } }
            public byte byChan { get { return GetByte(6); } set { SetByte(value, 6); } }

            public byte[] packetData { get { return GetByteArray(7, 128); } set { SetByteArray(value, 7, 128); } }

            public byte byCPA3 { get { return GetByte(135); } set { SetByte(value, 135); } }
            public byte byCPA2 { get { return GetByte(136); } set { SetByte(value, 136); } }
            public byte byCPA1 { get { return GetByte(137); } set { SetByte(value, 137); } }
            public byte byCPA0 { get { return GetByte(138); } set { SetByte(value, 138); } }
            //public byte byCRC1 { get { return getByte(139); } set { setByte(value, 139); } }
            //public byte byCRC0 { get { return getByte(140); } set { setByte(value, 140); } }
            public byte byEtx { get { return GetByte(141); } set { SetByte(value, 141); } }

            public byte[] GetPacketDataCopy()
            {
                return GetByteArray(7, 128);
            }
        }


        public class CtrV8DataPacketTL : GeneralPacket
        {

            public CtrV8DataPacketTL()
                : base(1026)
            {
            }

            public byte byStx { get { return GetByte(0); } set { SetByte(value, 0); } }
            public byte byAdd1 { get { return GetByte(1); } set { SetByte(value, 1); } }
            public byte byAdd0 { get { return GetByte(2); } set { SetByte(value, 2); } }
            public byte byProfi { get { return GetByte(3); } set { SetByte(value, 3); } }
            public byte byFunct { get { return GetByte(4); } set { SetByte(value, 4); } }
            public byte byStruct { get { return GetByte(5); } set { SetByte(value, 5); } }
            public byte byChan { get { return GetByte(6); } set { SetByte(value, 6); } }

            public byte[] packetData { get { return GetByteArray(7, 1012); } set { SetByteArray(value, 7, 1012); } }

            public byte byCPA3 { get { return GetByte(1019); } set { SetByte(value, 1019); } }
            public byte byCPA2 { get { return GetByte(1020); } set { SetByte(value, 1020); } }
            public byte byCPA1 { get { return GetByte(1021); } set { SetByte(value, 1021); } }
            public byte byCPA0 { get { return GetByte(1022); } set { SetByte(value, 1022); } }
            //public byte byCRC1 { get { return getByte(1023); } set { setByte(value, 1023); } }
            //public byte byCRC0 { get { return getByte(1024); } set { setByte(value, 1024); } }
            public byte byEtx { get { return GetByte(1025); } set { SetByte(value, 1025); } }

            public byte[] GetPacketDataCopy()
            {
                return GetByteArray(7, 1012);
            }
        }


        public CtrV8SocketProtocol(IBaseDevice socketDev)
            : base(socketDev)
        {
            protoc = Protocolli.CTRV8;
            cmod = StrategyMode.GPRS_Inbound;
            //packetSize = 142;
        }


        public override CtrPacket CreateCtrPacket(uint address, byte byProfi, byte byChan, GeneralPacket genPkt)
        {
            CtrPacket packet = new CtrPacket(address, byProfi, byChan, genPkt.StructToByteArray());
            Type dataType = genPkt.GetType();
            LoggerManager.Debug($"Data type is {dataType}");

            if (dataType == typeof(CtrV8IdentifData))
            {
                packet.ByFunct = (byte)(CtrFunctions.IDENTIF_V8);
                packet.ByStruct = (byte)(CtrStructs.IDENTIF);
            }
            if (dataType == typeof(CtrRegisterData))
            {
                packet.ByFunct = (byte)(CtrFunctions.QUERY_V8);
                packet.ByStruct = (byte)(CtrStructs.REGISTER);
            }
            if (dataType == typeof(CtrV8WriteRegisterData))
            {
                packet.ByFunct = (byte)(CtrFunctions.WRITE_V8);
                packet.ByStruct = (byte)(CtrStructs.REGISTER);
            }
            if (dataType == typeof(CtrTraceData))
            {
                packet.ByFunct = (byte)(CtrFunctions.QUERY_V8);
                packet.ByStruct = (byte)(CtrStructs.TRACE);
            }
            if (dataType == typeof(CtrTraceCData))
            {
                packet.ByFunct = (byte)(CtrFunctions.QUERY_V8);
                packet.ByStruct = (byte)(CtrStructs.TRACE_C);
            }
            if (dataType == typeof(CtrTableData))
            {
                packet.ByFunct = (byte)(CtrFunctions.QUERY_V8);
            }
            if (dataType == typeof(CtrArrayEventData))
            {
                packet.ByFunct = (byte)(CtrFunctions.QUERY_V8);
                packet.ByStruct = (byte)(CtrStructs.ARRAY_EV);
            }
            if (dataType == typeof(CtrV8ExecuteData))
            {
                packet.ByFunct = (byte)(CtrFunctions.EXECUTE_V8);
                packet.ByStruct = (byte)(CtrStructs.NONE);
            }
            if (dataType == typeof(CtrDownloadDataTC))
            {
                packet.ByFunct = (byte)(CtrFunctions.DOWNLOAD_V8);
                packet.ByStruct = (byte)(CtrStructs.NONE);
            }
            if (dataType == typeof(CtrDownloadDataTL))
            {
                packet.ByFunct = (byte)(CtrFunctions.DOWNLOAD_V8);
                packet.ByStruct = (byte)(CtrStructs.NONE);
            }

            return packet;
        }

        /// <summary>
        /// Calcolo CPA V8
        /// </summary>
        /// <param name="packetInfo"></param>
        /// <returns>array di bytes contenente il CPA</returns>
        public override byte[] CalcolaCPA(CtrPacket packetInfo)
        {
            AuxForCPANoSpare work = new AuxForCPANoSpare();

            //Valorizza la struttura di lavoro per il calcolo del CPA
            work.Add0 = (byte)((packetInfo.Address & 0xff00) >> 8);
            work.Add1 = (byte)(packetInfo.Address & 0xff);
            work.ByProfi = packetInfo.ByProfi;
            work.ByFunct = packetInfo.ByFunct;
            work.ByStruct = packetInfo.ByStruct;
            work.ByChan = packetInfo.ByChan;
            work.PacketData = packetInfo.PacketData;

            byte[] workArea = work.StructToByteArray();

            //Calcola AES 128 in modo CMAC sull'area di lavoro (utilizzando la chiave KEY_MANAGEMENT e 
            //aggiustando la lunghezza dell'area di lavoro per ottenere 9 blocchi da 16 byte 
            //il CPA è costituito dai primi 4 byte dell'array risultato
            return AesCmac.CalcolaAesCmac(workArea).Take(4).ToArray();
        }

        public byte[] CalcolaCpaForTL(CtrPacket packetInfo)
        {
            AuxForCPANoSpareTL work = new AuxForCPANoSpareTL();

            //Valorizza la struttura di lavoro per il calcolo del CPA
            work.Add0 = (byte)((packetInfo.Address & 0xff00) >> 8);
            work.Add1 = (byte)(packetInfo.Address & 0xff);
            work.ByProfi = packetInfo.ByProfi;
            work.ByFunct = packetInfo.ByFunct;
            work.ByStruct = packetInfo.ByStruct;
            work.ByChan = packetInfo.ByChan;
            work.PacketData = packetInfo.PacketData;

            byte[] workArea = work.StructToByteArray();

            //Calcola AES 128 in modo CMAC sull'area di lavoro (utilizzando la chiave KEY_MANAGEMENT e 
            //aggiustando la lunghezza dell'area di lavoro per ottenere 9 blocchi da 16 byte 
            //con un padding secondo le regole di AES-CMAC)
            return AesCmac.CalcolaAesCmac(workArea).Take(4).ToArray();
        }


        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            byte[] puk = new byte[8];
            identifData = new IdentifyData(_device.RemoteAddress);

            try
            {
                //Genera un PUK pseudocasuale che il Server utilizzera', insieme a KEY(profilo),
                //per il calcolo del VIS che verra' inviato al Client nella risposta
                for (int ix = 0; ix < puk.Length; ++ix)
                    puk[ix] = (byte)RandomGenerator.Next(255);
                LoggerManager.Debug($"Generato PUK: {HexFormat(puk)}");

                //Prepara la struttura dati con il payload per il pacchetto di Identification
                CtrV8IdentifData idData = new CtrV8IdentifData();
                idData.bySACTerm = (byte)(CtrSacTermFlag.SAC);
                idData.wSTId = UintHelper.SwapUshort(0);
                idData.byPUK_S = puk;

                //Costruisce, impacchetta e trasmette il pacchetto di Identification                
                CtrPacket pckI = CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, 0, idData);

                PackSend(pckI, false);

                //Attende il pacchetto di Identification Answer e lo interpreta
                CtrPacket answPack;
                int nRx = ReceiveUnpack(out answPack, AnswerTimeout);
                if (nRx <= 0)
                {
                    LoggerManager.Warn($"Arrivata una risposta non valida: ReceiveUnpack ha restituito {nRx}");
                    return MapReceiveError(nRx, true);
                }

                StatoPacchetto pktStatus = ValidaPacchettoRx(answPack, CtrFunctions.IDENT_ANSW_V8, CtrStructs.IDENTIF);
                if (pktStatus != StatoPacchetto.Pacchetto_atteso)
                {
                    LoggerManager.Warn("Arrivata una risposta non valida");
                    return MeterCommunicationResult.NOK_MalformedPacket;
                }

                CtrV8IdentifAnsw identifAnswer = new CtrV8IdentifAnsw(answPack.PacketData);
                string sPDR = StringByteHelper.ByteArrayToString(identifAnswer.GetByPDRCopy());
                identificationAnswer = answPack;
                LoggerManager.Info($"ID {sPDR} - Numero di matricola: {System.Text.Encoding.ASCII.GetString(StringByteHelper.StripNonVisibleChar(identifAnswer.GetMatricolaCopy()))} ricavato dai bytes: {HexFormat(identifAnswer.GetMatricolaCopy())}");

                identifData.idtlt = sPDR;
                identifData.cost = GetCostruttoreByIdentificationAnswer(identifAnswer.GetParamsCopy());

                _device.sHeaderLog = sPDR;

                LoggerManager.Debug($"ID {sPDR} - Arrivata risposta CTRV8IdentifAnsw con puk {HexFormat(identifAnswer.GetPukCopy())}");
                bool samePuk = true;
                byte[] pukCopy = identifAnswer.GetPukCopy();
                for (int i = 0; i < 8; i++)
                {
                    if (puk[i] != pukCopy[i])
                    {
                        samePuk = false;
                        break;
                    }
                }
                if (!samePuk)
                {
                    LoggerManager.Debug($"ID {sPDR} - Ricevuto puk {HexFormat(pukCopy)} diverso da quello inviato {HexFormat(puk)}");
                }
                LoggerManager.Debug($"ID {sPDR} - profilo:{answPack.ByProfi}");

                //Accesso a cache con sPDR per ricavare KEY_MANAGEMENT e key e usarli per ricalcolare il CPA e il VIS
                //e di conseguenza validare l'identita' del misuratore
                IPdrInfoSource pdrInfoSource = SacApplication.Current.GetLimitedPdrInfoSource();

                if (!pdrInfoSource.GetRegistryByIDTLT(identifData, out anagrafica))
                {
                    //PDR non presente nel DB
                    LoggerManager.Warn($"ID {sPDR} - Dati misuratore term: {idData.bySACTerm} profilo: {answPack.ByProfi} non presenti nel DB");
                    return MeterCommunicationResult.KO_UnknownDevice;
                }
                else
                {
                    LoggerManager.Warn($"ID {sPDR} - Dati misuratore term: {idData.bySACTerm} profilo: {answPack.ByProfi} presenti nel DB");
                    if (identifData.cost != anagrafica.COST)
                    {
                        LoggerManager.Debug($"ID {sPDR} - rilevato con costruttore {identifData.cost} censito con costruttore {anagrafica.COST}");
                    }
                }

                ////Attenzione!!! 30-04-2018 Nel mezzo di un download il flag Ldt viene messo ad 1 quindi il profi assume valore 0x80
                ////Pertanto la ricerca delle chiavi e della password fallisce. Per evitare il fallimento abbasso il bit 7 del byte profi
                ////Prima di usarlo come indice del dizionario per fare la ricerca di chiavi e password.
                ////Non posso abbassare il bit 7 nel pacchetto, al momento della ricezione, altimenti fallisce la verifica del CRC
                //EncryptionKey = StringByteHelper.StringToByteArray(anagrafica.Profiles[(byte)(answPack.byProfi & 0x7F)].KEY_MANAGEMENT);

                //Con la nuova gestione non è piu necessario fornire il profilo per recuperare la chiave.

                string strEncKey = CtrKeyHelper.GetEncryptionKey(anagrafica);
                if (string.IsNullOrEmpty(strEncKey))
                {
                    //Chiavi non presenti in anagrafica
                    LoggerManager.Warn($"Chiavi misuratore {sPDR} non presenti");
                    return MeterCommunicationResult.KO_UnknownDevice;
                }

                SetEncryptionKey(StringByteHelper.StringToByteArray(strEncKey));

                LoggerManager.Debug($"ID {sPDR} - Trovate chiavi profilo {answPack.ByProfi}");

                byte[] computedCPA = CalcolaCPA(answPack);
                if (computedCPA[3] != answPack.Cpa[3] || computedCPA[2] != answPack.Cpa[2] ||
                    computedCPA[1] != answPack.Cpa[1] || computedCPA[0] != answPack.Cpa[0])
                {
                    //CPA errato
                    LoggerManager.Warn("ID {0} - Validazione: CPA errato (CPA ricevuto: {1}, CPA atteso: {2})",
                                sPDR,
                                StringByteHelper.ByteArrayToString(new byte[] { answPack.Cpa[0], answPack.Cpa[1], answPack.Cpa[2], answPack.Cpa[3] }),
                                StringByteHelper.ByteArrayToString(new byte[] { computedCPA[0], computedCPA[1], computedCPA[2], computedCPA[3] }));
                    return MeterCommunicationResult.KO_SecurityError;
                }
                return MeterCommunicationResult.OK_OK;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {_device.sHeaderLog} - incontrato un errore {ex.Message}", ex);
                //throw;  Non deve essere rilanciato altrimenti il session manager non serializza l'avvenimento
                return MeterCommunicationResult.KO_HostDisconnected;
            }
            finally
            {
                //do nothing
            }
        }


        public override void EndSession(bool waitForAnswer)
        {
            //Costruisce, impacchetta e trasmette il pacchetto di End Of Session
            CtrPacket pck = new CtrPacket(BROADCASTADDRESS, 0, 0, new byte[128]);
            pck.ByFunct = (byte)(CtrFunctions.END_SESS_V8);
            pck.ByStruct = (byte)(CtrStructs.NONE);

            PackSend(pck, false);

            if (waitForAnswer)
            {
                //Attende l'eventuale Ack (con timeout)
                CtrPacket answPack;
                ReceiveUnpack(out answPack, AnswerTimeout);
            }

            //Comunque sia andata, chiude il socket
            CloseCommunication();
        }

        public string GetIdentificationExtendedData()
        {
            throw new NotImplementedException();
        }

        public override void PackSend(CtrPacket packetInfo, bool bCrittografiaOn)
        {
            if (bCrittografiaOn)
            {
                packetInfo.ByFunct |= 0x40;     //Imposta il flag di pacchetto crittografato
            }

            CtrV8DataPacket packet = new CtrV8DataPacket();
            int packetSize = packet.SizeOf();

            packet.byStx = BEGFRAME;
            packet.byEtx = ENDFRAME;
            packet.byAdd1 = (byte)((packetInfo.Address & 0xff00) >> 8);
            packet.byAdd0 = (byte)(packetInfo.Address & 0xff);
            packet.byProfi = packetInfo.ByProfi;
            packet.byFunct = packetInfo.ByFunct;
            packet.byStruct = packetInfo.ByStruct;
            packet.byChan = packetInfo.ByChan;
            packet.packetData = packetInfo.PacketData;

            //Nel caso di pacchetto Identification il CPA non si calcola perche' non essendo
            //ancora nota l'identita' del Server non si conosce ancora la chiave per cifrare
            if (packet.byFunct != (byte)CtrFunctions.IDENTIF_V8)
            {
                byte[] dataCPA = CalcolaCPA(packetInfo);
                packet.byCPA3 = dataCPA[0];
                packet.byCPA2 = dataCPA[1];
                packet.byCPA1 = dataCPA[2];
                packet.byCPA0 = dataCPA[3];
            }

            //Costruisce dal pacchetto il byte array con i dati da trasmettere
            byte[] packedData = packet.StructToByteArray();

            if (packedData == null)
                return;

            if (bCrittografiaOn)
            {
                byte[] counter = new byte[16];
                counter[0] = counter[4] = counter[8] = counter[12] = packet.byCPA3;
                counter[1] = counter[5] = counter[9] = counter[13] = packet.byCPA2;
                counter[2] = counter[6] = counter[10] = counter[14] = packet.byCPA1;
                counter[3] = counter[7] = counter[11] = counter[15] = packet.byCPA0;

                byte[] ciph = AESCryptoHelper.AesCtrTransform(packedData.Skip(ixStruct).Take(130), AesCtr, counter);
                Array.Copy(ciph, 0, packedData, ixStruct, 130);
            }
            //Calcola e memorizza il CRC complessivo del pacchetto da inviare (va fatto
            //dopo l'eventuale encryption del pacchetto)
            WriteChecksum(packedData, packetSize);


            //Invia il pacchetto
            _device.Send(packedData);
            IncrementMessageSentCounter(packedData.Length);
        }

        public override void PackSendTramaLunga(CtrPacket packetInfo, bool bCrittografiaOn)
        {
            if (bCrittografiaOn)
            {
                packetInfo.ByFunct |= 0x40;     //Imposta il flag di pacchetto crittografato
            }

            CtrV8DataPacketTL packet = new CtrV8DataPacketTL();
            int packetSize = packet.SizeOf();
            LoggerManager.Debug("ID {0} -  *XX* packetSize = {1}", _device.sHeaderLog, packetSize);

            packet.byStx = BEGFRAME;
            packet.byEtx = ENDFRAME;
            packet.byAdd1 = (byte)((packetInfo.Address & 0xff00) >> 8);
            packet.byAdd0 = (byte)(packetInfo.Address & 0xff);
            packet.byProfi = packetInfo.ByProfi;
            packet.byFunct = packetInfo.ByFunct;
            packet.byStruct = packetInfo.ByStruct;
            packet.byChan = packetInfo.ByChan;
            packet.packetData = packetInfo.PacketData;

            //Nel caso di pacchetto Identification il CPA non si calcola perche' non essendo
            //ancora nota l'identita' del Server non si conosce ancora la chiave per cifrare
            if (packet.byFunct != (byte)CtrFunctions.IDENTIF_V8)
            {
                byte[] dataCPA = CalcolaCpaForTL(packetInfo);
                packet.byCPA3 = dataCPA[0];
                packet.byCPA2 = dataCPA[1];
                packet.byCPA1 = dataCPA[2];
                packet.byCPA0 = dataCPA[3];
            }

            //Costruisce dal pacchetto il byte array con i dati da trasmettere
            byte[] packedData = packet.StructToByteArray();

            if (packedData == null)
                return;

            LoggerManager.Debug($"ID {_device.sHeaderLog} - packedData.Length: {packedData.Length}");
            string sTraceUncrypted = HexFormat(packedData);
            LoggerManager.Debug($"ID {_device.sHeaderLog} - sTraceUncrypted (Sock): {sTraceUncrypted}");

            if (bCrittografiaOn)
            {
                //63 * 16 + 2 = 1010
                byte[] counter = new byte[16];
                counter[0] = counter[4] = counter[8] = counter[12] = packet.byCPA3;
                counter[1] = counter[5] = counter[9] = counter[13] = packet.byCPA2;
                counter[2] = counter[6] = counter[10] = counter[14] = packet.byCPA1;
                counter[3] = counter[7] = counter[11] = counter[15] = packet.byCPA0;
                byte[] ciph = AESCryptoHelper.AesCtrTransform(packedData.Skip(ixStruct).Take(1010), AesCtr, counter);
                Array.Copy(ciph, 0, packedData, ixStruct, 1010);
            }
            //Calcola e memorizza il CRC complessivo del pacchetto da inviare (va fatto
            //dopo l'eventuale encryption del pacchetto)
            WriteChecksum(packedData, packetSize);

            //Invia il pacchetto
            _device.Send(packedData);
            IncrementMessageSentCounter(packedData.Length);
        }

        //Il caso CTRAckNackCodes.O_S_INCOMP: non è correttissimo in V8 perchè il tale versione assume significato solo per il download.
        //Ho ridefinito il metodo per il CTRV8 e qui O_S_INCOMP non è contemplato.
        public override bool IsATemporaryNack(CtrAckNackCodes nackCode)
        {
            bool retVal = false;

            switch (nackCode)
            {
                case CtrAckNackCodes.OVERFLOW: //Numero di informazioni richieste superiore al massimo consentito
                //case CTRAckNackCodes.DATA_ERR: //Campo dati errato nel pacchetto ricevuto
                case CtrAckNackCodes.UNAVAIL: //Indisponibilità temporanea
                    retVal = true;
                    break;
            }

            return retVal;
        }

        #region metodi usati nella ReceiveUnpack

        protected override bool VerifyChecksum(byte[] packedData, int packetSize)
        {
            ushort totCRC = CRC16_DNP_l.Crc.Calculate(packedData, 1, packetSize - 4);
            bool match = (packedData[packetSize - 2] == (byte)((totCRC & 0xff00) >> 8) &&
                packedData[packetSize - 3] == (byte)(totCRC & 0xff));

            if (!match)
                LoggerManager.Debug($"CRC mismatch: Calculated CRC: 0x{totCRC:X4}  Received CRC: 0x{packedData[packetSize - 2]:X2}{packedData[packetSize - 3]:X2}");

            return match;
        }

        protected override bool IsEncrypted(byte[] packedData)
        {
            return (packedData[ixFunct] & 0x40) != 0;
        }

        protected override void PacketDecrypt(byte[] packedData)
        {
            byte[] counter = new byte[16];
            for (int i = 0; i < 4; i++)
            {
                counter[0 + i] = counter[4 + i] = counter[8 + i] = counter[12 + i] = packedData[ixCPA + i];
            }
            byte[] ciph = AESCryptoHelper.AesCtrTransform(packedData.Skip(ixStruct).Take(130), AesCtr, counter);
            Array.Copy(ciph, 0, packedData, ixStruct, 130);
        }

        protected override int CreateCtrPacketFromBytes(out CtrPacket packetInfo, byte[] packedData, bool encryptionOn)
        {
            packetInfo = null;
            CtrV8DataPacket packet = new CtrV8DataPacket();
            //Ricostruisce il pacchetto dal byte array ricevuto
            try
            {
                packet.ByteArrayToStruct(packedData);
            }
            catch (Exception)
            {
                return -4;
            }


            //Trasferisce i risultati in packetInfo
            packetInfo = new CtrPacket();
            packetInfo.Address = (uint)((ushort)(packet.byAdd1) << 8 | (ushort)(packet.byAdd0));
            packetInfo.ByProfi = packet.byProfi;
            packetInfo.ByFunct = packet.byFunct;
            packetInfo.ByStruct = packet.byStruct;
            packetInfo.ByChan = packet.byChan;
            packetInfo.PacketData = packet.GetPacketDataCopy();

            //Calcola e verifica il Codice di Protezione Aggiuntivo dei dati, a meno che non si
            //tratti di un pacchetto di Identification Answer, nel qual caso si limita a copiare
            //il CPA in packetInfo in modo che possa essere verificato successivamente, dopo
            //aver ottenuto il valore di KEY_MANAGEMENT da usare in base al profilo e all'identita' del
            //Server nota solo dopo aver interpretato i dati ricevuti in questo pacchetto.
            byte normalizedFunct = (byte)(packetInfo.ByFunct & 0x3F);
            if (normalizedFunct != (byte)CtrFunctions.IDENT_ANSW_V8 && normalizedFunct != (byte)CtrFunctions.APP_ACK_V8
                && normalizedFunct != (byte)CtrFunctions.APP_NACK_V8)
            {
                byte[] dataCPA = CalcolaCPA(packetInfo);
                if (packet.byCPA3 != dataCPA[0] || packet.byCPA2 != dataCPA[1] ||
                    packet.byCPA1 != dataCPA[2] || packet.byCPA0 != dataCPA[3])
                {
                    return -3;          // -3 = CPA errato
                }
            }
            else
            {
                packetInfo.Cpa = new byte[4];
                packetInfo.Cpa[0] = packet.byCPA3;
                packetInfo.Cpa[1] = packet.byCPA2;
                packetInfo.Cpa[2] = packet.byCPA1;
                packetInfo.Cpa[3] = packet.byCPA0;
            }

            if (encryptionOn)
                packetInfo.ByFunct &= 0x3f;         //Rimuove il flag di pacchetto crittografato

            return packetSize;
        }

        #endregion metodi usati nella ReceiveUnpack


        protected void WriteChecksum(byte[] packedData, int packetSize)
        {
            ushort totCRC = CRC16_DNP_l.Crc.Calculate(packedData, 1, packetSize - 4);
            packedData[packetSize - 2] = (byte)((totCRC & 0xff00) >> 8);
            packedData[packetSize - 3] = (byte)(totCRC & 0xff);
        }

        #region preparazione dei pacchetti

        //TMBL [CTR_SAC] prepare generic write packet
        public override CtrBaseWriteRegisterData PrepareWriteRegisterData(byte messageNumber)
        {
            CtrV8WriteRegisterData reqData = new CtrV8WriteRegisterData
            {
                byPSES = messageNumber,
                byWDB = GetNextSessionWriteDataBlock(),
                byNrObj = 0,
                byTypeAttw = 3
            };
            return reqData;
        }

        public CtrV8ExecuteData PrepareExecutePacket(byte[] passw, CtrObj ctrObject)
        {
            CtrV8ExecuteData reqData = new CtrV8ExecuteData();
            DateTime validityDate = DateTime.Now;
            byte[] bytesValidityDate = new byte[] { (byte)(validityDate.Year - 2000), (byte)validityDate.Month, (byte)validityDate.Day };

            reqData.byPASSW = passw;
            reqData.byDV = bytesValidityDate;
            reqData.byWDB = GetNextSessionWriteDataBlock();
            reqData.wIdObj = UintHelper.SwapUshort((ushort)ctrObject);
            return reqData;
        }


        //TMBL [CTR_SAC] packet for set clock
        public CtrV8ExecuteData PrepareFsyncPacket(byte[] passw, ClockValue desiredClock, byte clockMode)
        {
            CtrV8ExecuteData reqData = PrepareExecutePacket(passw, CtrObj.SetClock);

            DateTime desiredTime = desiredClock.When;

            byte[] fdata = new byte[10];
            //fdata[0] = SET_CLOCK_MODE;
            fdata[0] = clockMode;
            fdata[1] = (byte)(desiredTime.Year - 2000);
            fdata[2] = (byte)desiredTime.Month;
            fdata[3] = (byte)desiredTime.Day;
            fdata[4] = desiredTime.DayOfWeek != DayOfWeek.Sunday ? (byte)desiredTime.DayOfWeek : (byte)7;
            fdata[5] = (byte)desiredTime.Hour;
            fdata[6] = (byte)desiredTime.Minute;
            fdata[7] = (byte)desiredTime.Second;
            fdata[8] = (byte)desiredClock.Gmt; //ATTENZIONE A QUESTO CAST
            fdata[9] = (byte)(desiredClock.IsLegal ? 1 : 0);  //0 ora SOLARE  1: ora LEGALE

            reqData.SetFData(fdata);

            LoggerManager.Debug("ID {0}: Set data ed ora: anno:{1} mese:{2} giorno:{3} giorno della settimana:{4} (1:lun - 7:dom) ora:{5} minuti:{6} secondi:{7} GMT:{8} Period:{9} (0:solare - 1:legale)",
                anagrafica.IDTLT, fdata[1], fdata[2], fdata[3], fdata[4], fdata[5], fdata[6], fdata[7], fdata[8], fdata[9]);

            return reqData;
        }


        public CtrV8ExecuteData PrepareFdsigPacket(byte[] passw, Sigilli idSigillo)
        {
            CtrV8ExecuteData reqData = PrepareExecutePacket(passw, CtrObj.DisattivaSigilli);

            byte[] fdata = new byte[2];
            fdata[0] = (byte)idSigillo;
            //Era 1, portato a 6 perchè alcuni vecchi IGS lo interpretano come numero di minuti e non numero di ore.
            fdata[1] = 6;
            reqData.SetFData(fdata);

            return reqData;
        }


        public CtrV8ExecuteData PrepareFasigPacket(byte[] passw, Sigilli idSigillo)
        {
            CtrV8ExecuteData reqData = PrepareExecutePacket(passw, CtrObj.AttivaSigilli);

            byte[] fdata = new byte[1];
            fdata[0] = (byte)idSigillo;
            reqData.SetFData(fdata);

            return reqData;
        }


        public CtrV8ExecuteData PrepareFpdlPacket(byte[] passw, byte[] identify, byte[] durata, byte[] Key, byte[] MAC)
        {
            CtrV8ExecuteData reqData = PrepareExecutePacket(passw, CtrObj.F_PDL);
            MemoryStream ms = new MemoryStream();
            byte[] tmp;

            //Inserisco l'identify
            ms.Write(identify, 0, 4);


            //Se la durata è presente la inserisco
            //Se la durata non è presente metto 2 bytes pari a 0xFF per indicare la durata illimitata
            if (durata != null)
            {
                ms.Write(durata, 0, 2);
            }
            else
            {
                tmp = new byte[] { 0xFF, 0xFF };
                ms.Write(tmp, 0, tmp.Length);
            }

            //Se la chiave è presente la inserisco
            //Se la chiave non è presente metto 16 bytes pari a 0xFF per indicare di usare la chiave KeyC0
            if (Key != null)
            {
                ms.Write(Key, 0, 16);
            }
            else
            {
                tmp = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF };
                ms.Write(tmp, 0, tmp.Length);
            }

            //Inserisco il MAC
            ms.Write(MAC, 0, 16);

            reqData.SetFData(ms.ToArray());

            return reqData;
        }

        public virtual CtrV8ExecuteData PrepareFprintPacket(byte[] passw, byte[] value)
        {
            CtrV8ExecuteData reqData = PrepareExecutePacket(passw, CtrObj.VisualizzaStampaMessaggio);

            reqData.wIdObj = UintHelper.SwapUshort((ushort)CtrObj.VisualizzaStampaMessaggio);
            reqData.SetFData(value);

            return reqData;
        }

        #region Metodi per il mobile


        public CtrV8ExecuteData PrepareFrcePacket(byte[] passw)
        {
            CtrV8ExecuteData reqData = PrepareExecutePacket(passw, CtrObj.ResetCodaEventi);
            byte[] fdata = new byte[2] { 0xFF, 0xFF };
            reqData.SetFData(fdata);

            return reqData;
        }

        public CtrV8ExecuteData PrepareFsmodPacket(byte[] passw, CtrConfigurationChange modo)
        {
            CtrV8ExecuteData reqData = PrepareExecutePacket(passw, CtrObj.SetConfigurationStatus);

            byte[] fdata = new byte[1];
            fdata[0] = (byte)modo;
            reqData.SetFData(fdata);

            return reqData;
        }

        public CtrV8ExecuteData PrepareFcallPacket(byte[] passw, byte dceNumber, CtrFcallMode modo)
        {
            CtrV8ExecuteData reqData = PrepareExecutePacket(passw, CtrObj.ForceCall);

            byte[] fdata = new byte[2];
            fdata[0] = dceNumber;
            fdata[1] = (byte)modo;
            reqData.SetFData(fdata);

            return reqData;
        }

        public CtrV8ExecuteData PrepareFSostBatPacket(byte[] passw, byte[] bytes)
        {
            CtrV8ExecuteData reqData = PrepareExecutePacket(passw, CtrObj.SostBat);
            reqData.SetFData(bytes);

            return reqData;
        }

        //Valido solo per i FIORENTINI_HM perchè usa un ggetto custom: il 9133
        public CtrV8ExecuteData PrepareFSostSensPacket(byte[] passw, byte minutes)
        {
            CtrV8ExecuteData reqData = PrepareExecutePacket(passw, CtrObj.Custom9133Object);
            return reqData;
        }

        #endregion Metodi per il mobile


        #endregion preparazione dei pacchetti

    }
}
