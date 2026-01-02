using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class CtrV8SmsProtocol : CtrSmsBaseProtocol
    {
        protected const int ixFunct = 3;          // indice byte iniziale campo Funct
        protected const int ixStruct = 4;         // indice byte iniziale campo Struct
        protected const int ixData = 6;           // indice byte iniziale campo packetData
        protected const int ixCPA = 134;            // indice byte iniziale campo CPA

        public class CtrSmsPacket : GeneralPacket
        {

            public CtrSmsPacket()
                : base(140)
            {
            }

            public byte byAdd1 { get { return GetByte(0); } set { SetByte(value, 0); } }
            public byte byAdd0 { get { return GetByte(1); } set { SetByte(value, 1); } }
            public byte byProfi { get { return GetByte(2); } set { SetByte(value, 2); } }
            public byte byFunct { get { return GetByte(3); } set { SetByte(value, 3); } }
            public byte byStruct { get { return GetByte(4); } set { SetByte(value, 4); } }
            public byte byChan { get { return GetByte(5); } set { SetByte(value, 5); } }

            public byte[] packetData { /* get { return getByteArray(6, 128); } */ set { SetByteArray(value, 6, 128); } }

            public byte byCPA3 { get { return GetByte(134); } set { SetByte(value, 134); } }
            public byte byCPA2 { get { return GetByte(135); } set { SetByte(value, 135); } }
            public byte byCPA1 { get { return GetByte(136); } set { SetByte(value, 136); } }
            public byte byCPA0 { get { return GetByte(137); } set { SetByte(value, 137); } }
            //public byte byCRC1 { get { return getByte(138); } set { setByte(value, 138); } }
            //public byte byCRC0 { get { return getByte(139); } set { setByte(value, 139); } }

            public byte[] GetPacketDataCopy()
            {
                return GetByteArray(6, 128);
            }
        }

        public CtrV8SmsProtocol(ISMSDevice smsDev)
        {
            packetSize = 140;
            protoc = Protocolli.CTRV8;
            if (smsDev == null)
                cmod = StrategyMode.SMS_Outbound;
            else
            {
                _device = smsDev;
                cmod = StrategyMode.SMS_Inbound;
            }
        }

        public override CtrPacket CreateCtrPacket(uint address, byte byProfi, byte byChan, GeneralPacket genPkt)
        {
            CtrPacket packet = new CtrPacket(address, byProfi, byChan, genPkt.StructToByteArray());
            Type dataType = genPkt.GetType();
            LoggerManager.Debug("Data type is {0}", dataType.ToString());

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
            if (dataType == typeof(CtrBaseWriteRegisterData))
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
            //Questo non dovrebbe esserci ma è usato in SMS Elster
            //Controllare se è veramente necessario
            if (dataType == typeof(CtrSmsExecuteData))
            {
                packet.ByFunct = (byte)(CtrFunctions.EXECUTE);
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

        protected void WriteChecksum(byte[] packedData, int packetSize)
        {
            ushort totCRC = CRC16_DNP_l.Crc.Calculate(packedData, 0, packetSize - 2);
            packedData[packetSize - 1] = (byte)((totCRC & 0xff00) >> 8);
            packedData[packetSize - 2] = (byte)(totCRC & 0xff);
        }

        /// <summary>
        /// Calcolo CPA V8
        /// </summary>
        /// <param name="packetInfo"></param>
        /// <returns></returns>
        public override byte[] CalcolaCPA(CtrPacket packetInfo) //TODO: suppress this method when IGS will fix firmware
        {
            AuxForCPANoSpare work = new AuxForCPANoSpare();

            // valorizza la struttura di lavoro per il calcolo del CPA
            work.Add0 = (byte)((packetInfo.Address & 0xff00) >> 8);
            work.Add1 = (byte)(packetInfo.Address & 0xff);
            work.ByProfi = packetInfo.ByProfi;
            work.ByFunct = packetInfo.ByFunct;
            work.ByStruct = packetInfo.ByStruct;
            work.ByChan = packetInfo.ByChan;
            work.PacketData = packetInfo.PacketData;

            byte[] workArea = work.StructToByteArray();

            // calcola AES 128 in modo CMAC sull'area di lavoro (utilizzando la chiave KEY_MANAGEMENT e 
            // aggiustando la lunghezza dell'area di lavoro per ottenere 9 blocchi da 16 byte 
            // con un padding secondo le regole di AES-CMAC)
            //il CPA è costituito dai primi 4 byte dell'array risultato
            return AesCmac.CalcolaAesCmac(workArea).Take(4).ToArray();
        }


        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            identifData = new IdentifyData(PersistentStoreGlobals.UNKNOWN_IDENTIFIER);

            MeterCommunicationResult commResult = MeterCommunicationResult.OK_OK;

            try
            {
                if (_device.HasInitMessage())    // comunicazione inbound (il Server chiama il Client)
                {
                    string sPdrByAnagr = string.Empty;
                    // se ho il numero di telefono del chiamante, cerco nel dizionario nella Cache
                    // le informazioni di minima (key e password) necessarie per decrittare l'sms
                    // se ricevuto in formato criptato
                    if (_device.RemoteAddress.Length > 0)
                    {
                        identifData.idtlt = _device.RemoteAddress;

                        //byte profilo = ((SMSDevice)_device).GetProfileFromPdu();
                        //if (!PDRCache.GetKeysByNumTel(_device.RemoteAddress, profilo, out sPdrByAnagr, out byte[] encKey, out byte[] macKey, out byte[] passw))
                        if (!CtrKeyHelper.GetKeysByNumTel(_device.RemoteAddress, out sPdrByAnagr, out byte[] encKey, out byte[] macKey, out byte[] passw))
                            return (string.IsNullOrEmpty(sPdrByAnagr)) ? MeterCommunicationResult.KO_SecurityMissing : MeterCommunicationResult.KO_AmbiguousID;

                        SetEncryptionKey(encKey);
                    }

                    // legge direttamente il pacchetto (SMS) gia' ricevuto e lo interpreta
                    CtrPacket smsPack;
                    int nRx = ReceiveUnpack(out smsPack, 10);
                    if (nRx <= 0)
                    {
                        LoggerManager.Warn($"Arrivata una risposta non valida: ReceiveUnpack ha restituito {nRx}");
                        return MapReceiveError(nRx, true);
                    }

                    StatoPacchetto pktStatus = ValidaPacchettoRx(smsPack, CtrFunctions.F_IGNORE, CtrStructs.S_IGNORE);
                    //Qui faccio una distinzione rispetto alle precedenti versioni di CTR: non metto il controllo sul 
                    //NACK perche' se in risposta ad un comando arriva il NACK, questo va gestito per vedere i motivi 

                    //if (pktStatus == StatoPacchetto.Pacchetto_NACK)     /*Non può arrivare Inatteso perchè c'è F_IGNORE*/
                    //{
                    //    LoggerManager.Warn("Arrivata una risposta non valida");
                    //    commResult = MeterCommunicationResult.NOK_MalformedPacket;
                    //    return commResult;
                    //}


                    // salva il pacchetto preelaborato, che dovra' essere successivamente utilizzato anche
                    // per estrarne le altre informazioni
                    lastPacket = smsPack;
                    // il CRC e' gia' stato controllato da ReceiveUnpack,
                    // per cui e' possibile estrarre il PDR (primi 7 byte del campo dati)
                    byte[] byPdr = new byte[7];
                    for (int ix = 0; ix < 7; ++ix)
                        byPdr[ix] = smsPack.PacketData[ix];
                    string sPdr = StringByteHelper.ByteArrayToString(byPdr);
                    LoggerManager.Debug($"Pacchetto valido per misuratore {sPdr}");
                    if (sPdrByAnagr.Length > 0 && sPdrByAnagr != sPdr)
                    {
                        LoggerManager.Warn("PDR in SMS ({0}) diverso da PDR in Cache ({1})", sPdr, sPdrByAnagr);
                        sPdr = sPdrByAnagr;     // in caso di conflitto usa il PDR ricavato dal numero di telefono
                        commResult = MeterCommunicationResult.OK_WarningUserCode;
                    }

                    identifData.idtlt = sPdr;
                }
                else                            // comunicazione outbound (il Client chiama il Server)
                {
                    LoggerManager.Warn("HasInitMessage ha restituito false");
                    // @@@@@@@@@@@@@@@@@@@@@@@ se non c'e' init message si tratta di una comunicazione outbound
                    // @@@@@@@@@@@@@@@@@@@@@@@ iniziata dal Client che quindi dovrebbe mandare una richiesta Iden-
                    // @@@@@@@@@@@@@@@@@@@@@@@ tification e gestire la relativa risposta (o fidarsi del numero di
                    // @@@@@@@@@@@@@@@@@@@@@@@ telefono a cui ha inviato l'SMS per decidere l'identita' del Server)
                }
                return commResult;
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Errore: " + ex.Message, ex);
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
            CloseCommunication();
        }

        public string GetIdentificationExtendedData()
        {
            throw new NotImplementedException();
        }

        public virtual byte[] PackMessage(CtrPacket packetInfo, bool bCrittografiaOn)
        {
            if (bCrittografiaOn)
            {
                packetInfo.ByFunct |= 0x40;     // imposta il flag di pacchetto crittografato
            }

            CtrSmsPacket packet = new CtrSmsPacket();
            int packetSize = packet.SizeOf();

            packet.byAdd1 = (byte)((packetInfo.Address & 0xff00) >> 8);
            packet.byAdd0 = (byte)(packetInfo.Address & 0xff);
            packet.byProfi = packetInfo.ByProfi;
            packet.byFunct = packetInfo.ByFunct;
            packet.byStruct = packetInfo.ByStruct;
            packet.byChan = packetInfo.ByChan;
            packet.packetData = packetInfo.PacketData;

            // nel caso di pacchetto Identification il CPA non si calcola perche' non essendo
            // ancora nota l'identita' del Server non si conosce ancora la chiave per cifrare
            if (packet.byFunct != (byte)CtrFunctions.IDENTIF_V8)
            {
                byte[] dataCPA = CalcolaCPA(packetInfo);
                packet.byCPA3 = dataCPA[0];
                packet.byCPA2 = dataCPA[1];
                packet.byCPA1 = dataCPA[2];
                packet.byCPA0 = dataCPA[3];
            }

            // costruisce dal pacchetto il byte array con i dati da trasmettere
            byte[] packedData = packet.StructToByteArray();

            if (packedData == null)         // fallito marshalling, impossibile proseguire
                return null;

            LoggerManager.Debug("sTrace (Uncrypted): " + HexFormat(packedData));

            if (bCrittografiaOn)
            {
                //8 * 16 + 2 = 130
                byte[] counter = new byte[16];
                counter[0] = counter[4] = counter[8] = counter[12] = packet.byCPA3;
                counter[1] = counter[5] = counter[9] = counter[13] = packet.byCPA2;
                counter[2] = counter[6] = counter[10] = counter[14] = packet.byCPA1;
                counter[3] = counter[7] = counter[11] = counter[15] = packet.byCPA0;
                //byte[] ciph = AESCryptoHelper.AesCtrTransform(packedData.Skip(ixStruct).Take(130), EncryptionKey, counter);
                byte[] ciph = AESCryptoHelper.AesCtrTransform(packedData.Skip(ixStruct).Take(130), AesCtr, counter);
                Array.Copy(ciph, 0, packedData, ixStruct, 130);
            }
            // calcola e memorizza il CRC complessivo del pacchetto da inviare (va fatto
            // dopo l'eventuale encryption del pacchetto)
            WriteChecksum(packedData, packetSize);

            LoggerManager.Debug("sTrace (Final): " + HexFormat(packedData));
            return packedData;
        }

        public override void PackSend(CtrPacket packetInfo, bool bCrittografiaOn)
        {
            byte[] packedData = PackMessage(packetInfo, bCrittografiaOn);
            if (packedData != null)
            {
                EnqueueSmsToSend(packedData);
                IncrementMessageSentCounter(packedData.Length);
            }
        }


        #region metodi usati nella ReceiveUnpack

        protected override bool VerifyChecksum(byte[] packedData, int packetSize)
        {
            ushort totCRC = CRC16_DNP_l.Crc.Calculate(packedData, 0, packetSize - 2);
            bool match = (packedData[packetSize - 1] == (byte)((totCRC & 0xff00) >> 8) &&
                packedData[packetSize - 2] == (byte)(totCRC & 0xff));

            if (!match)
                LoggerManager.Debug($"CRC mismatch: Calculated CRC: 0x{totCRC:X2}  Received CRC: 0x{packedData[packetSize - 1]:X2}{packedData[packetSize - 2]:X2}");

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
                counter[0 + i] = counter[4 + i] = counter[8 + i] = counter[12 + i] = packedData[ixCPA + i];
            byte[] ciph = AESCryptoHelper.AesCtrTransform(packedData.Skip(ixStruct).Take(130), AesCtr, counter);
            Array.Copy(ciph, 0, packedData, ixStruct, 130);
        }

        protected override int CreateCtrPacketFromBytes(out CtrPacket packetInfo, byte[] packedData, bool encryptionOn)
        {
            packetInfo = null;
            CtrSmsPacket packet = new CtrSmsPacket();
            // ricostruisce il pacchetto dal byte array ricevuto
            try
            {
                packet.ByteArrayToStruct(packedData);
            }
            catch (Exception)
            {
                return -4;
            }

            // trasferisce i risultati in packetInfo
            packetInfo = new CtrPacket();
            packetInfo.Address = (uint)((ushort)(packet.byAdd1) << 8 | (ushort)(packet.byAdd0));
            packetInfo.ByProfi = packet.byProfi;
            packetInfo.ByFunct = packet.byFunct;
            packetInfo.ByStruct = packet.byStruct;
            packetInfo.ByChan = packet.byChan;
            packetInfo.PacketData = packet.GetPacketDataCopy();

            // calcola e verifica il Codice di Protezione Aggiuntivo dei dati, a meno che non si
            // tratti di un pacchetto di Identification Answer, nel qual caso si limita a copia-
            // re il CPA in packetInfo in modo che possa essere verificato successivamente, dopo
            // aver ottenuto il valore di KEY_MANAGEMENT da usare in base al profilo e all'identita' del
            // Server nota solo dopo aver interpretato i dati ricevuti in questo pacchetto
            byte normalizedFunct = (byte)(packetInfo.ByFunct & 0x3F);
            if (normalizedFunct != (byte)CtrFunctions.IDENT_ANSW_V8 && normalizedFunct != (byte)CtrFunctions.APP_ACK_V8
                && normalizedFunct != (byte)CtrFunctions.APP_NACK_V8)
            {
                byte[] dataCPA = CalcolaCPA(packetInfo);
                if (packet.byCPA3 != dataCPA[0] || packet.byCPA2 != dataCPA[1] ||
                    packet.byCPA1 != dataCPA[2] || packet.byCPA0 != dataCPA[3])
                {
                    return -3;          // @@@@@@ -3 = CPA errato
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
                packetInfo.ByFunct &= 0x3f;         // rimuove il flag di pacchetto crittografato

            return packetSize;
        }

        #endregion metodi usati nella ReceiveUnpack

        #region preparazione dei pacchetti

        public override CtrBaseWriteRegisterData PrepareWriteRegisterData(byte messageNumber)
        {
            CtrV8WriteRegisterData reqData = new CtrV8WriteRegisterData
            {
                byPSES = messageNumber,
                byWDB = 0,
                byNrObj = 0,
                byTypeAttw = 3
            };
            return reqData;
        }

        #endregion preparazione dei pacchetti
    }
}