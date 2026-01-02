using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class CtrV2SocketProtocol : CtrBaseProtocol
    {
        const int ixFunct = 5;          // indice byte iniziale campo Funct
        const int ixAleo = 6;           // indice byte iniziale campo Aleo
        const int ixStruct = 7;         // indice byte iniziale campo Struct
        const int ixData = 9;           // indice byte iniziale campo packetData

        public CtrPacket authenticationAnswer;

        public class CtrV2DataPacket : GeneralPacket
        {

            public CtrV2DataPacket()
                : base(142)
            {
            }

            public byte byStx { get { return GetByte(0); } set { SetByte(value, 0); } }
            public byte byAdd3 { get { return GetByte(1); } set { SetByte(value, 1); } }
            public byte byAdd2 { get { return GetByte(2); } set { SetByte(value, 2); } }
            public byte byAdd1 { get { return GetByte(3); } set { SetByte(value, 3); } }
            public byte byAdd0 { get { return GetByte(4); } set { SetByte(value, 4); } }
            public byte byFunct { get { return GetByte(5); } set { SetByte(value, 5); } }
            public byte byAleo { get { return GetByte(6); } set { SetByte(value, 6); } }
            public byte byStruct { get { return GetByte(7); } set { SetByte(value, 7); } }
            public byte byChan { get { return GetByte(8); } set { SetByte(value, 8); } }

            public byte[] packetData { get { return GetByteArray(9, 130); } set { SetByteArray(value, 9, 130); } }

            //public byte byCRC1 { get { return getByte(139); } set { setByte(value, 139); } }
            //public byte byCRC0 { get { return getByte(140); } set { setByte(value, 140); } }
            public byte byEtx { get { return GetByte(141); } set { SetByte(value, 141); } }
        }

        public CtrV2SocketProtocol(IBaseDevice socketDev)
            : base(socketDev)
        {
            this.protoc = Protocolli.CTRV2;
            this.cmod = StrategyMode.GPRS_Inbound;
        }

        protected byte[] puk_s = new byte[16];
        protected byte byProfilo = 0;

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            identifData = new IdentifyData(_device.RemoteAddress);

            //In realtà ci sono due costruttori che usano questa strategia, ma non sono in grado di distinguerli uno dall'altro.
            //Finchè non sarò in grado di distinguere Costruttore.FIORENTINI_EXPLORER da Costruttore.TECNOSYSTEM_ECOCUBO non ha senso chiamare il metodo 
            //getCostruttoreByIdentificationAnswer quindi posso mettere identifData.cost = Costruttore.FIORENTINI_EXPLORER;
            identifData.cost = Costruttore.FIORENTINI_EXPLORER;

            try
            {
                // genera un PUK pseudocasuale che il Server utilizzera', insieme a KEY(profilo),
                // per il calcolo del VIS che verra' inviato al Client nella risposta
                for (int ix = 0; ix < puk_s.Length; ++ix)
                    puk_s[ix] = (byte)RandomGenerator.Next(255);
                LoggerManager.Debug($"ID {_device.sHeaderLog} Generated PUK: {HexFormat(puk_s)}");

                // prepara la struttura dati con il payload per il pacchetto di Identification
                CtrV2IdentifData idData = new CtrV2IdentifData();
                idData.byPUK_S = puk_s;
                idData.byProfilo = byProfilo;

                // costruisce, impacchetta e trasmette il pacchetto di Identification
                CtrIdentifPacket pckI = new CtrIdentifPacket(BROADCASTADDRESS, 0, idData.StructToByteArray());

                PackSend(pckI, false);

                // attende il pacchetto di Identification Answer e lo interpreta
                CtrPacket answPack;
                int nRx = ReceiveUnpack(out answPack, AnswerTimeout);
                if (nRx <= 0)
                {
                    LoggerManager.Warn($"ID {_device.sHeaderLog} Invalid response received: ReceiveUnpack returned {nRx}");
                    return MapReceiveError(nRx, true);
                }
                answPack.ByProfi = byProfilo;  //In CTRV2 il profilo non è presente nella risposta alla identification.

                StatoPacchetto pktStatus = ValidaPacchettoRx(answPack, CtrFunctions.IDENT_ANSW, CtrStructs.IDENTIF);
                if (pktStatus != StatoPacchetto.Pacchetto_atteso)
                {
                    LoggerManager.Warn($"ID {_device.sHeaderLog} Invalid response received");
                    return MeterCommunicationResult.NOK_MalformedPacket;
                }

                CtrV2IdentifAnsw identifAnsw = new CtrV2IdentifAnsw(answPack.PacketData);
                string sPDR = StringByteHelper.ByteArrayToString(identifAnsw.GetByPDRCopy());

                identifData.idtlt = sPDR;
                //Finchè non sarò in grado di distinguere Costruttore.FIORENTINI_EXPLORER da Costruttore.TECNOSYSTEM_ECOCUBO non ha senso chiamare il metodo 
                //getCostruttoreByIdentificationAnswer quindi posso mettere identifData.cost = Costruttore.FIORENTINI_EXPLORER;
                //identifData.cost = getCostruttoreByIdentificationAnswer(sPDR, identifAnsw.getParamsCopy());

                LoggerManager.Info($"ID {sPDR} Serial number: {System.Text.Encoding.ASCII.GetString(StringByteHelper.StripNonVisibleChar(identifAnsw.GetMatricolaCopy()))} ricavato dai bytes: {HexFormat(identifAnsw.GetMatricolaCopy())}");

                _device.sHeaderLog = sPDR;
                LoggerManager.Debug($"ID {sPDR} Received response CTRV2IdentifAnsw");
                LoggerManager.Debug($"ID {sPDR} identifAnsw.byPDR: {LogHelper.HexFormat(identifAnsw.byPDR)}");
                LoggerManager.Debug($"ID {sPDR} identifAnsw.byParams: {LogHelper.HexFormat(identifAnsw.byParams)}");

                identificationAnswer = answPack;

                IPdrInfoSource pdrInfoSource = SacApplication.Current.GetLimitedPdrInfoSource();

                //Recupero anagrafica per trovare le chiavi
                if (!pdrInfoSource.GetRegistryByIDTLT(identifData, out anagrafica))
                {
                    //PDR non presente nel DB
                    LoggerManager.Warn($"ID {sPDR} Meter's data not present");
                    return MeterCommunicationResult.KO_UnknownDevice;
                }
                string strEncKey = CtrKeyHelper.GetEncryptionKey(anagrafica);
                string strMacKey = CtrKeyHelper.GetMacKey(anagrafica);
                if (string.IsNullOrEmpty(strEncKey) || string.IsNullOrEmpty(strMacKey))
                {
                    //Chiavi non presenti in anagrafica
                    LoggerManager.Warn($"ID {sPDR} Meter's keys for profile {idData.byProfilo} not found");
                    return MeterCommunicationResult.KO_UnknownDevice;
                }

                SetEncryptionKey(StringByteHelper.StringToByteArray(strEncKey));
                byte[] MacKey = StringByteHelper.StringToByteArray(strMacKey);

                //Calcola il MAC da confrontare con quello calcolato dal Server
                byte[] computedMAC = CalcolaVIS(puk_s, MacKey);

                if (computedMAC[3] != identifAnsw.GetByMACAtIndex(3) || computedMAC[2] != identifAnsw.GetByMACAtIndex(2) ||
                    computedMAC[1] != identifAnsw.GetByMACAtIndex(1) || computedMAC[0] != identifAnsw.GetByMACAtIndex(0))
                {
                    //MAC errato
                    string computedMacString = StringByteHelper.ByteArrayToString(computedMAC);
                    string receivedMacString = StringByteHelper.ByteArrayToString(identifAnsw.byMAC);
                    LoggerManager.Warn($"ID {sPDR} MAC error. Computed: {computedMacString} Received: {receivedMacString}");
                    return MeterCommunicationResult.KO_SecurityError;
                }
                // l'identita' ritornata dal Server e' stata validata e si puo' quindi procedere con
                // la successiva fase (Authentication del Client)

                CtrV2AuthentData authData = new CtrV2AuthentData();
                authData.byMAC = CalcolaVIS(identifAnsw.GetByPUKSCopy(), MacKey);

                authData.byProfilo = byProfilo;

                // costruisce, impacchetta e trasmette il pacchetto di Authentication
                CtrAuthentPacket pckA = new CtrAuthentPacket(BROADCASTADDRESS, authData.StructToByteArray());

                PackSend(pckA, false);

                // attende il pacchetto di Authentication Answer e lo interpreta
                CtrPacket answP;
                nRx = ReceiveUnpack(out answP, AnswerTimeout);
                if (nRx <= 0)
                {
                    LoggerManager.Warn($"ID {sPDR} Invalid response received: ReceiveUnpack returned {nRx}");
                    return MapReceiveError(nRx, true);
                }

                pktStatus = ValidaPacchettoRx(answP, CtrFunctions.AUTENTH_ANSW, CtrStructs.AUTHENT);
                if (pktStatus != StatoPacchetto.Pacchetto_atteso)
                {
                    LoggerManager.Warn($"ID {sPDR} Invalid response received (could be NACK in case of authentication failure)");
                    // se Authentication fallisce il Server ritorna NACK anzichè Authentication Answer
                    return MeterCommunicationResult.NOK_MalformedPacket;
                }

                CtrV2AuthentAnsw authentData = new CtrV2AuthentAnsw(answP.PacketData);
                authenticationAnswer = answP;
                LoggerManager.Debug($"ID {sPDR} - Received response CTRV2AuthentAnsw");
                LoggerManager.Debug($"ID {sPDR} - NEM: {UintHelper.SwapUshort(authentData.wNEM)}");

                // Identification/Authentication riuscite: ritorna l'identificativo del misuratore
                return MeterCommunicationResult.OK_OK;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {_device.sHeaderLog} Error: " + ex.Message + Environment.NewLine + ex.StackTrace, ex);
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
            // costruisce, impacchetta e trasmette il pacchetto di End Of Session
            CtrV2EosPacket pck = new CtrV2EosPacket(BROADCASTADDRESS, 0);
            PackSend(pck, false);

            if (waitForAnswer)
            {
                // attende l'eventuale Ack (con timeout)
                CtrPacket answPack;
                ReceiveUnpack(out answPack, 5000);
            }
            // comunque sia andata, chiude il socket
            CloseCommunication();
        }

        public string GetIdentificationExtendedData()
        {
            throw new NotImplementedException();
        }

        public override void PackSend(CtrPacket packetInfo, bool bCrittografiaOn)
        {
            CtrV2DataPacket packet = new CtrV2DataPacket();
            int packetSize = packet.SizeOf();

            packet.byStx = BEGFRAME;
            packet.byEtx = ENDFRAME;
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

            // costruisce dal pacchetto il byte array con i dati da trasmettere
            byte[] packedData = packet.StructToByteArray();

            if (packedData == null)         // fallito marshalling, impossibile proseguire
                return;

            string sTraceUncrypted = HexFormat(packedData);    // @@@@@@@@@@ condizionare
            LoggerManager.Debug($"ID {_device.sHeaderLog} sTraceUncrypted (Sock): {sTraceUncrypted}");

            if (bCrittografiaOn)
            {
                // lavora direttamente su packedData, perche' deve fare operazioni che si
                // estendono su piu' di un campo (anche parzialmente)
                int ix;

                // addiziona un progressivo (da 1 a 130) al campo DATI
                for (ix = 0; ix < 130; ++ix)
                    packedData[ixData + ix] += (byte)(ix + 1);

                // effettua lo xor logico con aleo di 127 byte a partire dal campo STRUCT
                for (ix = 0; ix < 127; ++ix)
                    packedData[ixStruct + ix] ^= packet.byAleo;

                // crittografa mediante AES 8 blocchi di 16 byte ciascuno a partire da ALEO
                AesCtr.InPlaceEncrypt(packedData, ixAleo, 8 * 16, new byte[16]);
            }
            // calcola e memorizza il CRC complessivo del pacchetto da inviare (va fatto
            // dopo l'eventuale encryption del pacchetto)
            ushort totCRC = CRC16_DNP_l.Crc.Calculate(packedData, 1, packetSize - 4);
            packedData[packetSize - 3] = (byte)((totCRC & 0xff00) >> 8);
            packedData[packetSize - 2] = (byte)(totCRC & 0xff);

            string sTraceToBeSent = HexFormat(packedData);    // @@@@@@@@@@ condizionare
            LoggerManager.Debug($"ID {_device.sHeaderLog} sTraceToBeSent  (Sock): {sTraceToBeSent}");

            // invia il pacchetto
            _device.Send(packedData);
            IncrementMessageSentCounter(packedData.Length);
        }


        #region metodi usati nella ReceiveUnpack

        protected override bool VerifyChecksum(byte[] packedData, int packetSize)
        {
            ushort totCRC = CRC16_DNP_l.Crc.Calculate(packedData, 1, packetSize - 4);
            bool match = (packedData[packetSize - 3] == (byte)((totCRC & 0xff00) >> 8) &&
                packedData[packetSize - 2] == (byte)(totCRC & 0xff));

            if (!match)
                LoggerManager.Debug($"ID {_device.sHeaderLog} CRC mismatch: Calculated CRC: 0x{totCRC:X2}  Received CRC: 0x{packedData[packetSize - 3]:X}{packedData[packetSize - 2]:X}");

            return match;
        }

        protected override bool IsEncrypted(byte[] packedData)
        {
            return (packedData[ixFunct] & 0x80) != 0;
        }


        protected override void PacketDecrypt(byte[] packedData)
        {
            // lavora direttamente su packedData, perche' deve fare operazioni che si
            // estendono su piu' di un campo (anche parzialmente)
            int ix;

            // decritta mediante AES 8 blocchi di 16 byte ciascuno a partire da ALEO
            AesCtr.InPlaceDecrypt(packedData, ixAleo, 8 * 16, new byte[16]);

            // effettua lo xor logico con aleo di 127 byte a partire dal campo STRUCT
            for (ix = 0; ix < 127; ++ix)
                packedData[ixStruct + ix] ^= packedData[ixAleo];

            // sottrae un progressivo (da 1 a 130) al campo DATI
            for (ix = 0; ix < 130; ++ix)
                packedData[ixData + ix] -= (byte)(ix + 1);
        }

        protected override int CreateCtrPacketFromBytes(out CtrPacket packetInfo, byte[] packedData, bool encryptionOn)
        {
            packetInfo = null;
            CtrV2DataPacket packet = new CtrV2DataPacket();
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

            // trasferisce i risultati in packetInfo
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

        protected CtrV2ExecuteData PrepareExecutePacket(byte[] passw, CtrObj ctrObject)
        {
            CtrV2ExecuteData reqData = new CtrV2ExecuteData
            {
                byPASSW = passw,
                byPSES = 0,
                wIdObj = UintHelper.SwapUshort((ushort)ctrObject)
            };
            return reqData;
        }

        public CtrV2ExecuteData PrepareFsyncPacket(byte[] passw, ClockValue desiredClock, byte clockMode)
        {
            CtrV2ExecuteData reqData = PrepareExecutePacket(passw, CtrObj.SetClock);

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

            LoggerManager.Debug("ID {0}: Set date and time: year:{1} month:{2} day:{3} week day:{4} (1:Mon - 7:Sun) hour:{5} minutes:{6} seconds:{7} GMT:{8} Period:{9} (0:WinterTime - 1:SummerTime)",
                anagrafica.IDTLT, fdata[1], fdata[2], fdata[3], fdata[4], fdata[5], fdata[6], fdata[7], fdata[8], fdata[9]);

            return reqData;
        }


        #region Metodi per il mobile


        /// <summary>
        /// Preparazione del pacchetto di reset diagnostica. Presente solo nel CTRV2.
        /// </summary>
        /// <param name="passw"></param>
        /// <returns></returns>
        public CtrV2ExecuteData PrepareFrdiagPacket(byte[] passw)
        {
            CtrV2ExecuteData reqData = PrepareExecutePacket(passw, CtrObj.ResetDiag);
            return reqData;
        }

        public CtrV2ExecuteData PrepareFrcePacket(byte[] passw)
        {
            CtrV2ExecuteData reqData = PrepareExecutePacket(passw, CtrObj.ResetCodaEventi);
            return reqData;
        }

        public CtrV2ExecuteData PrepareFcallPacket(byte[] passw, byte dceNumber, CtrFcallMode modo)
        {
            CtrV2ExecuteData reqData = PrepareExecutePacket(passw, CtrObj.ForceCall);

            byte[] fdata = new byte[2];
            fdata[0] = dceNumber;
            fdata[1] = (byte)modo;
            reqData.SetFData(fdata);

            return reqData;
        }

        public CtrV2ExecuteData PrepareFdsigPacket(byte[] passw, Sigilli idSigillo)
        {
            CtrV2ExecuteData reqData = PrepareExecutePacket(passw, CtrObj.DisattivaSigilli);

            byte[] fdata = new byte[2];
            fdata[0] = (byte)idSigillo;
            //Era 1, portato a 6 perchè alcuni vecchi IGS lo interpretano come numero di minuti e non numero di ore.
            fdata[1] = 6;
            reqData.SetFData(fdata);

            return reqData;
        }


        public CtrV2ExecuteData PrepareFasigPacket(byte[] passw, Sigilli idSigillo)
        {
            CtrV2ExecuteData reqData = PrepareExecutePacket(passw, CtrObj.AttivaSigilli);

            byte[] fdata = new byte[1];
            fdata[0] = (byte)idSigillo;
            reqData.SetFData(fdata);

            return reqData;
        }

        #endregion Metodi per il mobile


        #endregion preparazione dei pacchetti

    }
}
