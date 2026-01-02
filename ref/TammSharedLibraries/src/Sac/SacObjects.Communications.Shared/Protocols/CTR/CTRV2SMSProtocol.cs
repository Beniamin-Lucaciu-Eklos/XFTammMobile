using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class CtrV2SmsProtocol : CtrSmsBaseProtocol
    {
        const int ixFunct = 4;          // indice byte iniziale campo Funct
        const int ixAleo = 5;           // indice byte iniziale campo Aleo
        const int ixStruct = 6;         // indice byte iniziale campo Struct
        const int ixData = 8;           // indice byte iniziale campo packetData

        public class CtrSmsPacket : GeneralPacket
        {

            public CtrSmsPacket()
                : base(140)
            {
            }

            public byte byAdd3 { get { return GetByte(0); } set { SetByte(value, 0); } }
            public byte byAdd2 { get { return GetByte(1); } set { SetByte(value, 1); } }
            public byte byAdd1 { get { return GetByte(2); } set { SetByte(value, 2); } }
            public byte byAdd0 { get { return GetByte(3); } set { SetByte(value, 3); } }
            public byte byFunct { get { return GetByte(4); } set { SetByte(value, 4); } }
            public byte byAleo { get { return GetByte(5); } set { SetByte(value, 5); } }
            public byte byStruct { get { return GetByte(6); } set { SetByte(value, 6); } }
            public byte byChan { get { return GetByte(7); } set { SetByte(value, 7); } }

            public byte[] packetData { get { return GetByteArray(8, 130); } set { SetByteArray(value, 8, 130); } }

            public byte byCRC1 { get { return GetByte(138); } set { SetByte(value, 138); } }
            public byte byCRC0 { get { return GetByte(139); } set { SetByte(value, 139); } }

            //public byte[] getPacketDataCopy()
            //{
            //    return getByteArray(8, 130);
            //}
        }

        public CtrV2SmsProtocol(ISMSDevice smsDev)
        {
            packetSize = 140;
            protoc = Protocolli.CTRV2;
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

                if (_device.HasInitMessage())
                {
                    //Se ho il numero di telefono del chiamante, cerco nel dizionario nella Cache
                    //le informazioni di minima (key e password) necessarie per decifrare l'sms
                    //se ricevuto in formato cifrato
                    if (_device.RemoteAddress.Length > 0)
                    {
                        identifData.idtlt = _device.RemoteAddress;

                        //if (!PDRCache.GetKeysByNumTel(_device.RemoteAddress, 0, out sPdrByAnagr,  out byte[] encKey, out byte[] macKey, out byte[] passw))
                        if (!CtrKeyHelper.GetKeysByNumTel(_device.RemoteAddress, out sPdrByAnagr, out byte[] encKey, out byte[] macKey, out byte[] passw))
                            return (string.IsNullOrEmpty(sPdrByAnagr)) ? MeterCommunicationResult.KO_SecurityMissing : MeterCommunicationResult.KO_AmbiguousID;

                        SetEncryptionKey(encKey);
                    }

                    //Legge direttamente il pacchetto (SMS) gia' ricevuto e lo interpreta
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
                    lastPacket = smsPack;

                    byte[] byPdr = new byte[7];
                    //N.B. Se la struttura contenuta nell'SMS è la struttura proprietaria CARTOLINA il PDR
                    //non è nei primi 7 bytes, ma nei bytes 1...8 perchè è preceduto dal campo "Causale"
                    if (smsPack.ByStruct == 0x80)
                    {
                        for (int ix = 1; ix < 8; ++ix)
                            byPdr[ix - 1] = smsPack.PacketData[ix];
                    }
                    else
                    {
                        for (int ix = 0; ix < 7; ++ix)
                            byPdr[ix] = smsPack.PacketData[ix];
                    }
                    sPdr = StringByteHelper.ByteArrayToString(byPdr);
                    if (sPdrByAnagr.Length > 0 && sPdrByAnagr != sPdr)
                    {
                        LoggerManager.Warn("PDR in SMS ({0}) diverso da PDR in Cache ({1})", sPdr, sPdrByAnagr);
                        sPdr = sPdrByAnagr;     // in caso di conflitto usa il PDR ricavato dal numero di telefono
                        commResult = MeterCommunicationResult.OK_WarningUserCode;
                    }

                    identifData.idtlt = sPdr;
                }
                else
                {
                    //Se non c'e' init message si tratta di una comunicazione outbound iniziata dal Client
                    //che quindi dovrebbe mandare una richiesta Identification e gestire la relativa risposta
                    //(o fidarsi del numero di telefono a cui ha inviato l'SMS per decidere l'identita' del Server)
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
        }

        public string GetIdentificationExtendedData()
        {
            throw new NotImplementedException();
        }

        public virtual byte[] PackMessage(CtrPacket packetInfo, bool bCrittografiaOn)
        {
            CtrSmsPacket packet = new CtrSmsPacket();
            int packetSize = packet.SizeOf();

            packet.byAdd3 = (byte)((packetInfo.Address & 0xff000000) >> 24);
            packet.byAdd2 = (byte)((packetInfo.Address & 0xff0000) >> 16);
            packet.byAdd1 = (byte)((packetInfo.Address & 0xff00) >> 8);
            packet.byAdd0 = (byte)(packetInfo.Address & 0xff);
            packet.byFunct = packetInfo.ByFunct;
            packet.byStruct = packetInfo.ByStruct;
            packet.byChan = packetInfo.ByChan;
            packet.packetData = packetInfo.PacketData;
            if (bCrittografiaOn)
            {
                packet.byFunct |= 0x80;     // imposta il flag di pacchetto crittografato
                packet.byAleo = (byte)RandomGenerator.Next(255);       // valorizza aleo
            }


            byte[] packedData = packet.StructToByteArray();

            if (packedData == null)
                return null;

            string sTraceUncrypted = HexFormat(packedData);
            LoggerManager.Debug($"sTraceUncrypted (SMS): {sTraceUncrypted}");

            if (bCrittografiaOn)
            {
                int ix;

                //Addiziona un progressivo (da 1 a 132) ai campi CPA e DATI
                for (ix = 0; ix < 130; ++ix)
                    packedData[ixData + ix] += (byte)(ix + 1);

                //Effettua lo xor logico con aleo di 127 byte a partire dal campo STRUCT
                for (ix = 0; ix < 127; ++ix)
                    packedData[ixStruct + ix] ^= packet.byAleo;

                //Cifra mediante AES 8 blocchi di 16 byte ciascuno a partire da Struct
                AesCtr.InPlaceEncrypt(packedData, ixAleo, 8 * 16, new byte[16]);
            }
            //Calcola e memorizza il CRC complessivo del pacchetto da inviare (va fatto
            //dopo l'eventuale cifratura del pacchetto)
            ushort totCRC = CRC16_DNP_l.Crc.Calculate(packedData, 0, packetSize - 2);
            packedData[packetSize - 2] = (byte)((totCRC & 0xff00) >> 8);
            packedData[packetSize - 1] = (byte)(totCRC & 0xff);

            string sTraceToBeSent = HexFormat(packedData);
            LoggerManager.Debug($"sTraceToBeSent (SMS): {sTraceToBeSent}");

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
            bool match = (packedData[packetSize - 2] == (byte)((totCRC & 0xff00) >> 8) &&
                packedData[packetSize - 1] == (byte)(totCRC & 0xff));
            if (!match)
                LoggerManager.Debug($"CRC mismatch: Calculated CRC: 0x{totCRC:X2}  Received CRC: 0x{packedData[packetSize - 1]:X2}{packedData[packetSize - 2]:X2}");

            return match;
        }

        protected override bool IsEncrypted(byte[] packedData)
        {
            return (packedData[ixFunct] & 0x80) != 0;
        }


        protected override void PacketDecrypt(byte[] packedData)
        {
            int ix;

            //Decifra mediante AES 8 blocchi di 16 byte ciascuno a partire da ALEO
            AesCtr.InPlaceDecrypt(packedData, ixAleo, 8 * 16, new byte[16]);

            //Effettua lo xor logico con aleo di 127 byte a partire dal campo STRUCT
            for (ix = 0; ix < 127; ++ix)
                packedData[ixStruct + ix] ^= packedData[ixAleo];

            //Sottrae un progressivo (da 1 a 130) al campo DATI
            for (ix = 0; ix < 130; ++ix)
                packedData[ixData + ix] -= (byte)(ix + 1);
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

            if (encryptionOn)
                packet.byFunct &= 0x7f;

            packetInfo = new CtrPacket();
            packetInfo.Address = (uint)(packet.byAdd3) << 24 | (uint)(packet.byAdd2) << 16 |
                                 (uint)(packet.byAdd1) << 8 | (uint)(packet.byAdd0);
            packetInfo.ByFunct = packet.byFunct;
            packetInfo.ByStruct = packet.byStruct;
            packetInfo.ByChan = packet.byChan;
            packetInfo.PacketData = packet.packetData;
            packetInfo.ByProfi = 0;

            return packetSize;
        }

        #endregion metodi usati nella ReceiveUnpack

        #region preparazione dei pacchetti
        //Identica a quella che si trova in CTRV2_Socket_PF_Rx_Strategy
        public override CtrBaseWriteRegisterData PrepareWriteRegisterData(byte messageNumber = 0)
        {
            CtrV2WriteRegisterData reqData = new CtrV2WriteRegisterData
            {
                byPSES = 0,
                byNrObj = 0,
                byTypeAttw = 3
            };
            return reqData;
        }

        #endregion preparazione dei pacchetti
    }

}
