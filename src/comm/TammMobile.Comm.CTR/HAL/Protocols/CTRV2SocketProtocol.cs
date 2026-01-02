using System;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.Devices;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.Types;

namespace TammMobile.Comm.Ctr.HAL.Protocols
{
    public class CTRV2SocketProtocol : CTRBaseProtocol
    {
        protected new const int AnswerTimeout = 60000;

        const byte begFrame = 0x0a;     // carattere di inizio trama
        const byte endFrame = 0x0d;     // carattere di fine trama
        const int ixFunct = 5;          // indice byte iniziale campo Funct
        const int ixAleo = 6;           // indice byte iniziale campo Aleo
        const int ixStruct = 7;         // indice byte iniziale campo Struct
        const int ixData = 9;           // indice byte iniziale campo packetData

        public CtrPacket authenticationAnswer;

        public class CTRDataPacket : GeneralPacket
        {

            public CTRDataPacket()
                : base(142)
            {
            }

            public byte byStx { get { return getByte(0); } set { setByte(value, 0); } }
            public byte byAdd3 { get { return getByte(1); } set { setByte(value, 1); } }
            public byte byAdd2 { get { return getByte(2); } set { setByte(value, 2); } }
            public byte byAdd1 { get { return getByte(3); } set { setByte(value, 3); } }
            public byte byAdd0 { get { return getByte(4); } set { setByte(value, 4); } }
            public byte byFunct { get { return getByte(5); } set { setByte(value, 5); } }
            public byte byAleo { get { return getByte(6); } set { setByte(value, 6); } }
            public byte byStruct { get { return getByte(7); } set { setByte(value, 7); } }
            public byte byChan { get { return getByte(8); } set { setByte(value, 8); } }

            public byte[] packetData { /* get { return getByteArray(9, 130); } */ set { setByteArray(value, 9, 130); } }

            //public byte byCRC1 { get { return getByte(139); } set { setByte(value, 139); } }
            //public byte byCRC0 { get { return getByte(140); } set { setByte(value, 140); } }
            public byte byEtx { get { return getByte(141); } set { setByte(value, 141); } }

            public byte[] getPacketDataCopy()
            {
                return getByteArray(9, 130);
            }
        }

        public CTRV2SocketProtocol(BaseDevice socketDev)
        {
            _device = socketDev;
            this.protoc = Protocolli.CTRV2;
            this.cmod = StrategyMode.GPRS_Inbound;
        }

        protected byte[] puk_s = new byte[16];

        public override CommunicationResult Identification(IdentifyData identifData)
        {
            this.identifData = identifData;
            identifData.meterId = UnknownIdentification;
            //In realtà ci sono due costruttori che usano questa strategia, ma non dno in grado di distinguerli uno dall'altro.
            //Finchè non sarò in grado di distinguere Costruttore.FIORENTINI_EXPLORER da Costruttore.TECNOSYSTEM_ECOCUBO non ha senso chiamare il metodo 
            //getCostruttoreByIdentificationAnswer quindi posso mettere identifData.cost = Costruttore.FIORENTINI_EXPLORER;
            identifData.cost = Costruttore.FiorentiniExplorer;

            LoggerManager.GetInstance().Write("Inizio metodo", LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                // genera un PUK pseudocasuale che il Server utilizzera', insieme a KEY(profilo),
                // per il calcolo del VIS che verra' inviato al Client nella risposta
                for (int ix = 0; ix < puk_s.Length; ++ix)
                    puk_s[ix] = (byte)autoRand.Next(255);
                LoggerManager.GetInstance().Write(string.Format("Generato PUK: {0}", HexFormat(puk_s)), LoggerLevel.Debug, LoggerTypes.TextFile);

                // prepara la struttura dati con il payload per il pacchetto di Identification
                CTRV2IdentifData idData = new CTRV2IdentifData();
                idData.byPUK_S = puk_s;
                idData.byProfilo = 0;

                // costruisce, impacchetta e trasmette il pacchetto di Identification
                CTRIdentifPacket pckI = new CTRIdentifPacket(broadcastAddress, 0, idData.structToByteArray());


                LoggerManager.GetInstance().Write("Preparato messaggio CTRIdentifPacket", LoggerLevel.Debug, LoggerTypes.TextFile);
                PackSend(pckI, false);
                LoggerManager.GetInstance().Write("Inviato messaggio CTRIdentifPacket; in attesa della risposta CTRV2IdentifAnsw", LoggerLevel.Debug, LoggerTypes.TextFile);

                // attende il pacchetto di Identification Answer e lo interpreta
                CtrPacket answPack = new CtrPacket();
                int nRx = ReceiveUnpack(ref answPack, AnswerTimeout);
                if (nRx <= 0)
                {
                    LoggerManager.GetInstance().Write(string.Format("Arrivata una risposta non valida: ReceiveUnpack ha restituito {0}", nRx), LoggerLevel.Warning, LoggerTypes.TextFile);
                    return mapReceiveError(nRx);
                }

                StatoPacchetto pktStatus = ValidaPacchettoRx(answPack, CTRFunction.IdentAnsw, CTRStruct.Identif);
                if (pktStatus != StatoPacchetto.Pacchetto_atteso)
                {
                    LoggerManager.GetInstance().Write("Arrivata una risposta non valida", LoggerLevel.Warning, LoggerTypes.TextFile);
                    return CommunicationResult.InvalidPacket;
                }

                CTRV2IdentifAnsw identifAnsw = new CTRV2IdentifAnsw(answPack.packetData);
                string sPDR = StringByteHelper.ByteArrayToString(identifAnsw.getByPDRCopy());

                identifData.meterId = sPDR;
                //Finchè non sarò in grado di distinguere Costruttore.FIORENTINI_EXPLORER da Costruttore.TECNOSYSTEM_ECOCUBO non ha senso chiamare il metodo 
                //getCostruttoreByIdentificationAnswer quindi posso mettere identifData.cost = Costruttore.FIORENTINI_EXPLORER;
                //identifData.cost = getCostruttoreByIdentificationAnswer(sPDR, identifAnsw.getParamsCopy());

                LoggerManager.Info("ID {0} - Numero di matricola: {1} ricavato dai bytes: {2}", sPDR, System.Text.Encoding.ASCII.GetString(StringByteHelper.StripNonVisibleChar(identifAnsw.getMatricolaCopy())), HexFormat(identifAnsw.getMatricolaCopy()));

                _device.sHeaderLog = sPDR;
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Arrivata risposta CTRV2IdentifAnsw", sPDR), LoggerLevel.Debug, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} identifAnsw.byPDR = {1}", sPDR, LogHelper.HexFormat(identifAnsw.byPDR)), LoggerLevel.Debug, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} identifAnsw.byParams = {1}", sPDR, LogHelper.HexFormat(identifAnsw.byParams)), LoggerLevel.Debug, LoggerTypes.TextFile);

                identificationAnswer = answPack;

                // accesso a cache con sPDR per ricavare KEY_MANAGEMENT usarla per ricalcolare il MAC
                // e di conseguenza validare l'identita' del misuratore
                //anagrafica = new StrategyRegistry();
                if (!PDRInfoSource.Instance.CopyRegistryByPDR(identifData, out anagrafica))
                {
                    // PDR non presente nel DB
                    LoggerManager.GetInstance().Write(string.Format("Dati misuratore {0} profilo {1} non presenti nel DB", sPDR, idData.byProfilo), LoggerLevel.Warning, LoggerTypes.TextFile);
                    return CommunicationResult.WrongPDR;
                }
                // calcola il MAC da confrontare con quello calcolato dal Server
                KEY_MANAGEMENT = StringByteHelper.StringToByteArray(anagrafica.Profiles[answPack.byProfi].KEY_MANAGEMENT);
                KEY_GARANTE = StringByteHelper.StringToByteArray(anagrafica.Profiles[answPack.byProfi].KEY_GARANTE);
                Passw = StringByteHelper.StringToByteArray(anagrafica.Profiles[answPack.byProfi].PSW0);
                byte[] computedMAC = CalcolaVIS(puk_s, KEY_GARANTE);

#if false
                string keyCString = string.Empty;
                foreach (byte b in KEY_MANAGEMENT)
                {
                    keyCString = keyCString + b.ToString();
                }

                string keyString = string.Empty;
                foreach (byte b in key)
                {
                    keyString = keyString + b.ToString();
                }

                string passwString = string.Empty;
                foreach (byte b in passw)
                {
                    passwString = passwString + b.ToString();
                }

                string computedMACString = string.Empty;
                foreach (byte b in computedMAC)
                {
                    computedMACString = computedMACString + b.ToString();
                }

                string byMACString = string.Empty;
                foreach (byte b in identifData.byMAC)
                {
                    byMACString = byMACString + b.ToString();
                }

                LoggerManager.GetInstance().Write(string.Format("keyCString = {0}", keyCString), LoggerLevel.Warning, LoggerType.TextFile);
                LoggerManager.GetInstance().Write(string.Format("keyString = {0}", keyString), LoggerLevel.Warning, LoggerType.TextFile);
                LoggerManager.GetInstance().Write(string.Format("passwString = {0}", passwString), LoggerLevel.Warning, LoggerType.TextFile);
                LoggerManager.GetInstance().Write(string.Format("computedMACString = {0}", computedMACString), LoggerLevel.Warning, LoggerType.TextFile);
                LoggerManager.GetInstance().Write(string.Format("byMACString = {0}", byMACString), LoggerLevel.Warning, LoggerType.TextFile);
#endif
                if (computedMAC[3] != identifAnsw.getByMACAtIndex(3) || computedMAC[2] != identifAnsw.getByMACAtIndex(2) ||
                    computedMAC[1] != identifAnsw.getByMACAtIndex(1) || computedMAC[0] != identifAnsw.getByMACAtIndex(0))
                {
                    // MAC errato
                    LoggerManager.GetInstance().Write(string.Format("Validazione misuratore {0} - MAC errato", sPDR), LoggerLevel.Warning, LoggerTypes.TextFile);
                    return CommunicationResult.WrongCPA;
                }
                // l'identita' ritornata dal Server e' stata validata e si puo' quindi procedere con
                // la successiva fase (Authentication del Client)

                CTRV2AuthentData authData = new CTRV2AuthentData();
                authData.byMAC = CalcolaVIS(identifAnsw.getByPUKSCopy(), KEY_GARANTE);

                authData.byProfilo = idData.byProfilo;

                // costruisce, impacchetta e trasmette il pacchetto di Authentication
                CTRAuthentPacket pckA = new CTRAuthentPacket(CTRBaseProtocol.broadcastAddress, authData.structToByteArray());

                LoggerManager.GetInstance().Write(string.Format("Preparato messaggio CTRAuthentPacket relativo al misuratore {0}", sPDR), LoggerLevel.Debug, LoggerTypes.TextFile);
                PackSend(pckA, false);
                LoggerManager.GetInstance().Write(string.Format("Inviato messaggio CTRAuthentPacket relativo al misuratore {0}; in attesa della risposta CTRV2AuthentAnsw", sPDR), LoggerLevel.Debug, LoggerTypes.TextFile);

                // attende il pacchetto di Authentication Answer e lo interpreta
                CtrPacket answP = new CtrPacket();
                nRx = ReceiveUnpack(ref answP, AnswerTimeout);
                if (nRx <= 0)
                {
                    LoggerManager.GetInstance().Write(string.Format("Arrivata una risposta non valida: ReceiveUnpack ha restituito {0}", nRx), LoggerLevel.Warning, LoggerTypes.TextFile);
                    return mapReceiveError(nRx);
                }

                pktStatus = ValidaPacchettoRx(answP, CTRFunction.AutenthAnsw, CTRStruct.Authent);
                if (pktStatus != StatoPacchetto.Pacchetto_atteso)
                {
                    LoggerManager.GetInstance().Write("Arrivata una risposta non valida (potrebbe essere un NACK in caso di autenticazione fallita)", LoggerLevel.Warning, LoggerTypes.TextFile);
                    // se Authentication fallisce il Server ritorna NACK anzichè Authentication Answer
                    return CommunicationResult.InvalidPacket;
                }

                CTRV2AuthentAnsw authentData = new CTRV2AuthentAnsw(answP.packetData);
                authenticationAnswer = answP;
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Arrivata risposta CTRV2AuthentAnsw", sPDR), LoggerLevel.Debug, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} NEM = {1}", sPDR, UintHelper.SwapUshort(authentData.wNEM)), LoggerLevel.Debug, LoggerTypes.TextFile);

                // Identification/Authentication riuscite: ritorna l'identificativo del misuratore
                return CommunicationResult.OK;
            }
            catch (Exception ex)
            {
                LoggerManager.GetInstance().Write(string.Format("Incontrato il seguente errore {0}: {1}", ex.GetType().FullName, ex.Message), LoggerLevel.Error, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write(ex.StackTrace, LoggerLevel.Error, LoggerTypes.TextFile);
                throw;
            }
            finally
            {
                LoggerManager.GetInstance().Write("Fine metodo", LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        public override void EndSession(bool waitForAnswer)
        {
            // costruisce, impacchetta e trasmette il pacchetto di End Of Session
            CTRV2EosPacket pck = new CTRV2EosPacket(broadcastAddress, 0);
            PackSend(pck, false);

            if (waitForAnswer)
            {
                // attende l'eventuale Ack (con timeout)
                CtrPacket answPack = new CtrPacket();
                int nRx = ReceiveUnpack(ref answPack, 5000);    // @@@@@@@@ 5 sec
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
            CTRDataPacket packet = new CTRDataPacket();
            int packetSize = packet.sizeOf();

            //packet.byStx = begFrame;
            //packet.byEtx = endFrame;
            //packet.byAdd3 = (byte)((packetInfo.address & 0xff000000) >> 24);
            //packet.byAdd2 = (byte)((packetInfo.address & 0xff0000) >> 16);
            //packet.byAdd1 = (byte)((packetInfo.address & 0xff00) >> 8);
            //packet.byAdd0 = (byte)(packetInfo.address & 0xff);
            //packet.byFunct = packetInfo.byFunct;
            //packet.byStruct = packetInfo.byStruct;
            //packet.byChan = packetInfo.byChan;
            //packet.packetData = packetInfo.packetData;
            //if (bCrittografiaOn)
            //{
            //    packet.byFunct |= 0x80;     // imposta il flag di pacchetto crittografato
            //    packet.byAleo = (byte)autoRand.Next(255);       // valorizza aleo
            //}

            //// costruisce dal pacchetto il byte array con i dati da trasmettere
            //byte[] packedData = packet.structToByteArray();

            //if (packedData == null)         // fallito marshalling, impossibile proseguire
            //    return;

            //string sTraceUncrypted = HexFormat(packedData);    // @@@@@@@@@@ condizionare
            //LoggerManager.GetInstance().Write(string.Format("sTraceUncrypted (Sock): {0}", sTraceUncrypted), LoggerLevel.Debug, LoggerTypes.TextFile);

            //if (bCrittografiaOn)
            //{
            //    // lavora direttamente su packedData, perche' deve fare operazioni che si
            //    // estendono su piu' di un campo (anche parzialmente)
            //    int ix;

            //    // addiziona un progressivo (da 1 a 130) al campo DATI
            //    for (ix = 0; ix < 130; ++ix)
            //        packedData[ixData + ix] += (byte)(ix + 1);

            //    // effettua lo xor logico con aleo di 127 byte a partire dal campo STRUCT
            //    for (ix = 0; ix < 127; ++ix)
            //        packedData[ixStruct + ix] ^= packet.byAleo;

            //    // crittografa mediante AES 8 blocchi di 16 byte ciascuno a partire da ALEO
            //    CrittografaBuffer(ref packedData, ixAleo, 8);
            //}
            //// calcola e memorizza il CRC complessivo del pacchetto da inviare (va fatto
            //// dopo l'eventuale encryption del pacchetto)
            //ushort totCRC = CRC16_DNP_l.Crc.Calculate(packedData, 1, packetSize - 4);
            //packedData[packetSize - 3] = (byte)((totCRC & 0xff00) >> 8);
            //packedData[packetSize - 2] = (byte)(totCRC & 0xff);

            //string sTraceToBeSent = HexFormat(packedData);    // @@@@@@@@@@ condizionare
            //LoggerManager.GetInstance().Write(string.Format("sTraceToBeSent  (Sock): {0}", sTraceToBeSent), LoggerLevel.Debug, LoggerTypes.TextFile);

            //// invia il pacchetto
            //_device.Send(packedData);
            //IncrementMessageSentCounter(packedData.Length);
        }

        public override byte[] BuildPackToSend(CtrPacket packetInfo, bool bCrittografiaOn)
        {
            CTRDataPacket packet = new CTRDataPacket();
            int packetSize = packet.sizeOf();

            packet.byStx = begFrame;
            packet.byEtx = endFrame;
            packet.byAdd3 = (byte)((packetInfo.address & 0xff000000) >> 24);
            packet.byAdd2 = (byte)((packetInfo.address & 0xff0000) >> 16);
            packet.byAdd1 = (byte)((packetInfo.address & 0xff00) >> 8);
            packet.byAdd0 = (byte)(packetInfo.address & 0xff);
            packet.byFunct = packetInfo.byFunct;
            packet.byStruct = packetInfo.byStruct;
            packet.byChan = packetInfo.byChan;
            packet.packetData = packetInfo.packetData;
            if (bCrittografiaOn)
            {
                packet.byFunct |= 0x80;     // imposta il flag di pacchetto crittografato
                packet.byAleo = (byte)autoRand.Next(255);       // valorizza aleo
            }

            // costruisce dal pacchetto il byte array con i dati da trasmettere
            byte[] packedData = packet.structToByteArray();

            if (packedData == null)         // fallito marshalling, impossibile proseguire
                return null;

            //string sTraceUncrypted = HexFormat(packedData);    // @@@@@@@@@@ condizionare
            //LoggerManager.GetInstance().Write(string.Format("sTraceUncrypted (Sock): {0}", sTraceUncrypted), LoggerLevel.Debug, LoggerTypes.TextFile);

            //if (bCrittografiaOn)
            //{
            //    // lavora direttamente su packedData, perche' deve fare operazioni che si
            //    // estendono su piu' di un campo (anche parzialmente)
            //    int ix;

            //    // addiziona un progressivo (da 1 a 130) al campo DATI
            //    for (ix = 0; ix < 130; ++ix)
            //        packedData[ixData + ix] += (byte)(ix + 1);

            //    // effettua lo xor logico con aleo di 127 byte a partire dal campo STRUCT
            //    for (ix = 0; ix < 127; ++ix)
            //        packedData[ixStruct + ix] ^= packet.byAleo;

            //    // crittografa mediante AES 8 blocchi di 16 byte ciascuno a partire da ALEO
            //    CrittografaBuffer(ref packedData, ixAleo, 8);
            //}
            //// calcola e memorizza il CRC complessivo del pacchetto da inviare (va fatto
            //// dopo l'eventuale encryption del pacchetto)
            //ushort totCRC = CRC16_DNP_l.Crc.Calculate(packedData, 1, packetSize - 4);
            //packedData[packetSize - 3] = (byte)((totCRC & 0xff00) >> 8);
            //packedData[packetSize - 2] = (byte)(totCRC & 0xff);

            //string sTraceToBeSent = HexFormat(packedData);    // @@@@@@@@@@ condizionare
            //LoggerManager.GetInstance().Write(string.Format("sTraceToBeSent  (Sock): {0}", sTraceToBeSent), LoggerLevel.Debug, LoggerTypes.TextFile);

            return packedData;
        }

        public override byte[] BuildPackToSendLongFrame(CtrPacket packetInfo, bool bCrittografiaOn)
        {
            return null;
        }

        public override int ReceiveUnpack(ref CtrPacket packetInfo, int timeOut)
        {
            CTRDataPacket packet = new CTRDataPacket();
            int packetSize = packet.sizeOf();
            byte[] packedData; // = new byte[packetSize];

            // riceve il pacchetto
            int nRxBytes = _device.Receive(out packedData, packetSize, timeOut);
            IncrementMessageReceivedCounter(nRxBytes);

            string sTraceReceived = HexFormat(packedData);    // @@@@@@@@@@ condizionare
            LoggerManager.GetInstance().Write(string.Format("sTraceReceived (Sock): {0}", sTraceReceived), LoggerLevel.Debug, LoggerTypes.TextFile);

            return Unpack(ref packetInfo, packedData, nRxBytes);
        }

        public override int Unpack(ref CtrPacket packetInfo, byte[] packedData, int nRxBytes)
        {
            bool bCrittografiaOn = false;
            CTRDataPacket packet = new CTRDataPacket();
            int packetSize = packet.sizeOf();

            //Verifica che non sia scaduto il timeout.
            if (nRxBytes <= 0)
            {
                return -6;
            }

            // verifica se sono stati ricevuti tutti i byte attesi
            //Gestisco questo tipo di pacchetto non valido come gli altri restituendo un valore minore di 0.
            if (nRxBytes != packetSize)
                //return nRxBytes;
                return -5;

            // controlla i caratteri di inizio/fine trama
            if (packedData[0] != begFrame || packedData[packetSize - 1] != endFrame)
                return -1;          // @@@@@@ -1 = formato trama errato

            // controlla il CRC del pacchetto
            //ushort totCRC = CRC16_DNP_l.Crc.Calculate(packedData, 1, packetSize - 4);
            //if (packedData[packetSize - 3] != (byte)((totCRC & 0xff00) >> 8) ||
            //    packedData[packetSize - 2] != (byte)(totCRC & 0xff))
            //    return -2;          // @@@@@@ -2 = CRC errato

            if ((packedData[ixFunct] & 0x80) != 0)
            {
                bCrittografiaOn = true;     // richiesta crittografia pacchetto

                // lavora direttamente su packedData, perche' deve fare operazioni che si
                // estendono su piu' di un campo (anche parzialmente)
                int ix;

                // decritta mediante AES 8 blocchi di 16 byte ciascuno a partire da ALEO
                DecrittaBuffer(ref packedData, ixAleo, 8);

                // effettua lo xor logico con aleo di 127 byte a partire dal campo STRUCT
                for (ix = 0; ix < 127; ++ix)
                    packedData[ixStruct + ix] ^= packedData[ixAleo];

                // sottrae un progressivo (da 1 a 130) al campo DATI
                for (ix = 0; ix < 130; ++ix)
                    packedData[ixData + ix] -= (byte)(ix + 1);
            }

            string sTraceUncrypted = HexFormat(packedData);    // @@@@@@@@@@ condizionare
            LoggerManager.GetInstance().Write(string.Format("sTraceUncrypted (Sock): {0}", sTraceUncrypted), LoggerLevel.Debug, LoggerTypes.TextFile);

            // ricostruisce il pacchetto dal byte array ricevuto
            packet.byteArrayToStruct(packedData);

            if (packet == null)                 // fallito marshalling, impossibile proseguire
                return -4;                      // @@@@@@ -4 = fallito marshalling

            if (bCrittografiaOn)
                packet.byFunct &= 0x7f;         // rimuove il flag di pacchetto crittografato

            // trasferisce i risultati in packetInfo
            packetInfo.address = (uint)(packet.byAdd3) << 24 | (uint)(packet.byAdd2) << 16 |
                                 (uint)(packet.byAdd1) << 8 | (uint)(packet.byAdd0);
            packetInfo.byFunct = packet.byFunct;
            packetInfo.byStruct = packet.byStruct;
            packetInfo.byChan = packet.byChan;
            packetInfo.packetData = packet.getPacketDataCopy();

            return packetSize;
        }
    }
}
