using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class CtrV3SmsProtocol : CtrSmsBaseProtocol
    {
        const int IXFUNCT = 4;          // indice byte iniziale campo Funct
        const int IXALEO = 5;           // indice byte iniziale campo Aleo
        const int IXSTRUCT = 6;         // indice byte iniziale campo Struct
        const int IXCPA = 8;            // indice byte iniziale campo CPA

        public class CtrSmsPacket : GeneralPacket
        {

            public CtrSmsPacket()
                : base(140)
            {
            }

            public byte byAdd2 { get { return GetByte(0); } set { SetByte(value, 0); } }
            public byte byAdd1 { get { return GetByte(1); } set { SetByte(value, 1); } }
            public byte byAdd0 { get { return GetByte(2); } set { SetByte(value, 2); } }
            public byte byProfi { get { return GetByte(3); } set { SetByte(value, 3); } }
            public byte byFunct { get { return GetByte(4); } set { SetByte(value, 4); } }
            public byte byAleo { get { return GetByte(5); } set { SetByte(value, 5); } }
            public byte byStruct { get { return GetByte(6); } set { SetByte(value, 6); } }
            public byte byChan { get { return GetByte(7); } set { SetByte(value, 7); } }
            public byte byCPA1 { get { return GetByte(8); } set { SetByte(value, 8); } }
            public byte byCPA0 { get { return GetByte(9); } set { SetByte(value, 9); } }

            public byte[] packetData { /* get { return getByteArray(10, 128); } */ set { SetByteArray(value, 10, 128); } }

            //public byte byCRC1 { get { return getByte(138); } set { setByte(value, 138); } }
            //public byte byCRC0 { get { return getByte(139); } set { setByte(value, 139); } }

            public byte[] GetPacketDataCopy()
            {
                return GetByteArray(10, 128);
            }
        }

        public CtrV3SmsProtocol(ISMSDevice smsDev)
        {
            packetSize = 140;
            protoc = Protocolli.CTRV3;
            if (smsDev == null)
                cmod = StrategyMode.SMS_Outbound;
            else
            {
                _device = smsDev;
                cmod = StrategyMode.SMS_Inbound;
            }
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            identifData = new IdentifyData(PersistentStoreGlobals.UNKNOWN_IDENTIFIER);

            MeterCommunicationResult commResult = MeterCommunicationResult.OK_OK;

            try
            {
                string sPdr = string.Empty;
                string sPdrByAnagr = string.Empty;

                if (_device.HasInitMessage())    // comunicazione inbound (il Server chiama il Client)
                {
                    //Se ho il numero di telefono del chiamante, cerco nel dizionario nella Cache
                    //le informazioni di minima (key e password) necessarie per decifrare l'sms
                    //se ricevuto in formato cifrato
                    if (_device.RemoteAddress.Length > 0)
                    {
                        identifData.idtlt = _device.RemoteAddress;

                        if (!PDRCache.GetKeysByNumTel(_device.RemoteAddress, out sPdrByAnagr, out byte[] encKey, out byte[] macKey, out byte[] passw))
                            return (string.IsNullOrEmpty(sPdrByAnagr)) ? MeterCommunicationResult.KO_SecurityMissing : MeterCommunicationResult.KO_AmbiguousID;

                        SetEncryptionKey(encKey);
                    }

                    // legge direttamente il pacchetto (SMS) gia' ricevuto e lo interpreta
                    CtrPacket smsPack;
                    int nRx = ReceiveUnpack(out smsPack, 10);
                    if (nRx <= 0)
                    {
                        LoggerManager.Warn("Arrivata una risposta non valida: ReceiveUnpack ha restituito {0}", nRx);
                        return MapReceiveError(nRx, true);
                    }

                    StatoPacchetto pktStatus = ValidaPacchettoRx(smsPack, CtrFunctions.F_IGNORE, CtrStructs.S_IGNORE);
                    if (pktStatus == StatoPacchetto.Pacchetto_NACK)     /*Non può arrivare Inatteso perchè c'è F_IGNORE*/
                    {
                        LoggerManager.Warn("Arrivata una risposta non valida");
                        commResult = MeterCommunicationResult.NOK_MalformedPacket;
                        return commResult;
                    }

                    LoggerManager.Debug("pacchetto SMS valido");
                    // salva il pacchetto preelaborato, che dovra' essere successivamente utilizzato anche
                    // per estrarne le altre informazioni
                    lastPacket = smsPack;
                    // il CRC complessivo e il CPA dei dati sono gia' stati controllati da ReceiveUnpack,
                    // per cui e' possibile estrarre il PDR (primi 7 byte del campo dati)
                    byte[] byPdr = new byte[7];
                    for (int ix = 0; ix < 7; ++ix)
                        byPdr[ix] = smsPack.PacketData[ix];
                    sPdr = StringByteHelper.ByteArrayToString(byPdr);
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
                    LoggerManager.Warn("Ricevuto pacchetto non di tipo Voluntary!");
                    //Se non c'e' init message si tratta di una comunicazione outbound iniziata dal Client
                    //che quindi dovrebbe mandare una richiesta Identification e gestire la relativa risposta
                    //(o fidarsi del numero di telefono a cui ha inviato l'SMS per decidere l'identita' del Server)
                }
                return commResult;
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Errore: " + ex.Message + Environment.NewLine + ex.StackTrace, ex);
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
            // non va fatta la smsDev.CloseCom() (che comunque e' vuota)
        }

        public string GetIdentificationExtendedData()
        {
            throw new NotImplementedException();
        }

        public byte[] PackMessage(CtrPacket packetInfo, bool bCrittografiaOn)
        {
            CtrSmsPacket packet = new CtrSmsPacket();
            int packetSize = packet.SizeOf();

            packet.byAdd2 = (byte)((packetInfo.Address & 0xff0000) >> 16);
            packet.byAdd1 = (byte)((packetInfo.Address & 0xff00) >> 8);
            packet.byAdd0 = (byte)(packetInfo.Address & 0xff);
            packet.byProfi = packetInfo.ByProfi;
            packet.byFunct = packetInfo.ByFunct;
            packet.byStruct = packetInfo.ByStruct;
            packet.byChan = packetInfo.ByChan;
            packet.packetData = packetInfo.PacketData;
            ushort dataCRC = CRC16_DNP_l.Crc.Calculate(packetInfo.PacketData, 0, packetInfo.PacketData.Length);
            // ATTENZIONE: memorizzato low endian (erroneamente)
            packet.byCPA0 = (byte)((dataCRC & 0xff00) >> 8);
            packet.byCPA1 = (byte)(dataCRC & 0xff);
            if (bCrittografiaOn)
            {
                packet.byFunct |= 0x80;     // imposta il flag di pacchetto crittografato
                packet.byAleo = (byte)RandomGenerator.Next(255);       // valorizza aleo
            }

            // costruisce dal pacchetto il byte array con i dati da trasmettere
            byte[] packedData = packet.StructToByteArray();

            if (packedData == null)         // fallito marshalling, impossibile proseguire
                return null;

            string sTraceUncrypted = HexFormat(packedData);    // @@@@@@@@@@ condizionare
            LoggerManager.Debug("sTraceUncrypted (SMS): {0}", sTraceUncrypted);

            if (bCrittografiaOn)
            {
                // lavora direttamente su packedData, perche' deve fare operazioni che si
                // estendono su piu' di un campo (anche parzialmente)
                int ix;

                // addiziona un progressivo (da 1 a 132) ai campi CPA e DATI
                for (ix = 0; ix < 130; ++ix)
                    packedData[IXCPA + ix] += (byte)(ix + 1);

                // effettua lo xor logico con aleo di 127 byte a partire dal campo STRUCT
                for (ix = 0; ix < 127; ++ix)
                    packedData[IXSTRUCT + ix] ^= packet.byAleo;

                // crittografa mediante AES 8 blocchi di 16 byte ciascuno a partire da Struct
                AesCtr.InPlaceEncrypt(packedData, IXSTRUCT, 8 * 16, new byte[16]);
            }
            // calcola e memorizza il CRC complessivo del pacchetto da inviare (va fatto
            // dopo l'eventuale encryption del pacchetto)
            // ATTENZIONE: memorizzato low endian (erroneamente)
            ushort totCRC = CRC16_DNP_l.Crc.Calculate(packedData, 0, packetSize - 2);
            packedData[packetSize - 1] = (byte)((totCRC & 0xff00) >> 8);
            packedData[packetSize - 2] = (byte)(totCRC & 0xff);

            string sTraceToBeSent = HexFormat(packedData);
            LoggerManager.Debug("sTraceToBeSent (SMS): {0}", sTraceToBeSent);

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
            return (packedData[IXFUNCT] & 0x80) != 0;
        }


        protected override void PacketDecrypt(byte[] packedData)
        {
            // lavora direttamente su packedData, perche' deve fare operazioni che si
            // estendono su piu' di un campo (anche parzialmente)
            int ix;

            // decritta mediante AES 8 blocchi di 16 byte ciascuno a partire da Struct
            AesCtr.InPlaceDecrypt(packedData, IXSTRUCT, 8 * 16, new byte[16]);

            // effettua lo xor logico con aleo di 127 byte a partire dal campo STRUCT
            for (ix = 0; ix < 127; ++ix)
                packedData[IXSTRUCT + ix] ^= packedData[IXALEO];

            // sottrae un progressivo (da 1 a 132) ai campi CPA e DATI
            for (ix = 0; ix < 132; ++ix)
                packedData[IXCPA + ix] -= (byte)(ix + 1);
        }

        protected override int CreateCtrPacketFromBytes(out CtrPacket packetInfo, byte[] packedData, bool encryptionOn)
        {
            packetInfo = null;
            CtrSmsPacket packet = new CtrSmsPacket();
            try
            {
                packet.ByteArrayToStruct(packedData);
            }
            catch (Exception)
            {
                return -4;
            }

            // verifica la validita' del CPA
            // ATTENZIONE: memorizzato low endian (erroneamente)
            //ushort dataCRC = CTRCrcDnp.CalcolaCRC(packet.packetData, 0, packet.packetData.Length);
            ushort dataCRC = CRC16_DNP_l.Crc.Calculate(packet.GetPacketDataCopy(), 0, packet.GetPacketDataCopy().Length);
            if (packet.byCPA0 != (byte)((dataCRC & 0xff00) >> 8) || packet.byCPA1 != (byte)(dataCRC & 0xff))
                return -3;                      //-3 = CPA errato

            if (encryptionOn)
                packet.byFunct &= 0x7f;

            // trasferisce i risultati in packetInfo
            packetInfo = new CtrPacket();
            packetInfo.Address = (uint)((ushort)(packet.byAdd1) << 8 | (ushort)(packet.byAdd0));
            packetInfo.ByProfi = packet.byProfi;
            packetInfo.ByFunct = packet.byFunct;
            packetInfo.ByStruct = packet.byStruct;
            packetInfo.ByChan = packet.byChan;
            packetInfo.PacketData = packet.GetPacketDataCopy();

            return packetSize;
        }

        #endregion metodi usati nella ReceiveUnpack

        public override CtrBaseWriteRegisterData PrepareWriteRegisterData(byte messageNumber)
        {
            throw new NotImplementedException();
        }
    }

}
