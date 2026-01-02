using System;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.Devices;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.Types;

namespace TammMobile.Comm.Ctr.HAL.Protocols
{
    public class CTRV8SocketProtocol : CTRBaseProtocol
    {

        const byte begFrame = 0x0a;     // carattere di inizio trama
        const byte endFrame = 0x0d;     // carattere di fine trama
        const int ixFunct = 4;          // indice byte iniziale campo Funct
        const int ixStruct = 5;         // indice byte iniziale campo Struct
        const int ixData = 7;           // indice byte iniziale campo packetData
        const int ixCPA = 135;            // indice byte iniziale campo CPA


        public class CTRDataPacket : GeneralPacket
        {

            public CTRDataPacket()
                : base(142)
            {
            }

            public byte byStx { get { return getByte(0); } set { setByte(value, 0); } }
            public byte byAdd1 { get { return getByte(1); } set { setByte(value, 1); } }
            public byte byAdd0 { get { return getByte(2); } set { setByte(value, 2); } }
            public byte byProfi { get { return getByte(3); } set { setByte(value, 3); } }
            public byte byFunct { get { return getByte(4); } set { setByte(value, 4); } }
            public byte byStruct { get { return getByte(5); } set { setByte(value, 5); } }
            public byte byChan { get { return getByte(6); } set { setByte(value, 6); } }

            public byte[] packetData { /* get { return getByteArray(7, 128); } */ set { setByteArray(value, 7, 128); } }

            public byte byCPA3 { get { return getByte(135); } set { setByte(value, 135); } }
            public byte byCPA2 { get { return getByte(136); } set { setByte(value, 136); } }
            public byte byCPA1 { get { return getByte(137); } set { setByte(value, 137); } }
            public byte byCPA0 { get { return getByte(138); } set { setByte(value, 138); } }
            //public byte byCRC1 { get { return getByte(139); } set { setByte(value, 139); } }
            //public byte byCRC0 { get { return getByte(140); } set { setByte(value, 140); } }
            public byte byEtx { get { return getByte(141); } set { setByte(value, 141); } }

            public byte[] getPacketDataCopy()
            {
                return getByteArray(7, 128);
            }
        }


        public class CTRDataPacket_TL : GeneralPacket
        {

            public CTRDataPacket_TL()
                : base(1026)
            {
            }

            public byte byStx { get { return getByte(0); } set { setByte(value, 0); } }
            public byte byAdd1 { get { return getByte(1); } set { setByte(value, 1); } }
            public byte byAdd0 { get { return getByte(2); } set { setByte(value, 2); } }
            public byte byProfi { get { return getByte(3); } set { setByte(value, 3); } }
            public byte byFunct { get { return getByte(4); } set { setByte(value, 4); } }
            public byte byStruct { get { return getByte(5); } set { setByte(value, 5); } }
            public byte byChan { get { return getByte(6); } set { setByte(value, 6); } }

            public byte[] packetData { /* get { return getByteArray(7, 1012); } */ set { setByteArray(value, 7, 1012); } }

            public byte byCPA3 { get { return getByte(1019); } set { setByte(value, 1019); } }
            public byte byCPA2 { get { return getByte(1020); } set { setByte(value, 1020); } }
            public byte byCPA1 { get { return getByte(1021); } set { setByte(value, 1021); } }
            public byte byCPA0 { get { return getByte(1022); } set { setByte(value, 1022); } }
            //public byte byCRC1 { get { return getByte(1023); } set { setByte(value, 1023); } }
            //public byte byCRC0 { get { return getByte(1024); } set { setByte(value, 1024); } }
            public byte byEtx { get { return getByte(1025); } set { setByte(value, 1025); } }

            public byte[] getPacketDataCopy()
            {
                return getByteArray(7, 1012);
            }
        }


        public CTRV8SocketProtocol(BaseDevice socketDev)
        {
            _device = socketDev;
            protoc = Protocolli.CTRV8;
            cmod = StrategyMode.GPRS_Inbound;
        }

        public CTRV8SocketProtocol()
        {
            protoc = Protocolli.CTRV8;
            cmod = StrategyMode.GPRS_Inbound;
        }

        private byte[] puk_s = new byte[8];


        public override CtrPacket CreateCtrPacket(uint address, byte byProfi, byte byChan, GeneralPacket genPkt)
        {
            CtrPacket packet = new CtrPacket(address, byProfi, byChan, genPkt.structToByteArray());
            Type dataType = genPkt.GetType();
            //LoggerManager.GetInstance().Write(string.Format("Data type is {0}", dataType.ToString()), LoggerLevel.Debug, LoggerType.TextFile);

            if (dataType == typeof(CTRV8IdentifData))
            {
                packet.byFunct = (byte)(CTRFunction.IdentifV8);
                packet.byStruct = (byte)(CTRStruct.Identif);
            }
            if (dataType == typeof(CTRQ_RegisterData))
            {
                packet.byFunct = (byte)(CTRFunction.QueryV8);
                packet.byStruct = (byte)(CTRStruct.Register);
            }
            if (dataType == typeof(CTRQ_WriteRegisterData))
            {
                packet.byFunct = (byte)(CTRFunction.WriteV8);
                packet.byStruct = (byte)(CTRStruct.Register);
            }
            if (dataType == typeof(CTRQ_TraceData))
            {
                packet.byFunct = (byte)(CTRFunction.QueryV8);
                packet.byStruct = (byte)(CTRStruct.Trace);
            }
            if (dataType == typeof(CTRQ_TraceCData))
            {
                packet.byFunct = (byte)(CTRFunction.QueryV8);
                packet.byStruct = (byte)(CTRStruct.TraceC);
            }
            if (dataType == typeof(CTRQ_TableData))
            {
                packet.byFunct = (byte)(CTRFunction.QueryV8);
            }
            if (dataType == typeof(CTRQ_ArrayEventData))
            {
                packet.byFunct = (byte)(CTRFunction.QueryV8);
                packet.byStruct = (byte)(CTRStruct.ArrayEV);
            }
            if (dataType == typeof(CTRV8Q_ExecuteData))
            {
                packet.byFunct = (byte)(CTRFunction.ExecuteV8);
                packet.byStruct = (byte)(CTRStruct.None);
            }
            //if(dataType == typeof(CTRQ_ExecuteData))
            if (dataType == typeof(CTR_DownloadData_TC))
            {
                packet.byFunct = (byte)(CTRFunction.DownloadV8);
                packet.byStruct = (byte)(CTRStruct.None);
            }
            if (dataType == typeof(CTR_DownloadData_TL))
            {
                packet.byFunct = (byte)(CTRFunction.DownloadV8);
                packet.byStruct = (byte)(CTRStruct.None);
            }

            return packet;
        }

        protected bool VerifyChecksum(byte[] packedData, int packetSize)
        {
            throw new NotImplementedException();
            //ushort totCRC = CRC16_DNP_l.Crc.Calculate(packedData, 1, packetSize - 4);
            //return (packedData[packetSize - 2] == (byte)((totCRC & 0xff00) >> 8) &&
            //    packedData[packetSize - 3] == (byte)(totCRC & 0xff));
        }

        protected void WriteChecksum(byte[] packedData, int packetSize)
        {
            throw new NotImplementedException();
            //ushort totCRC = CRC16_DNP_l.Crc.Calculate(packedData, 1, packetSize - 4);
            //packedData[packetSize - 2] = (byte)((totCRC & 0xff00) >> 8);
            //packedData[packetSize - 3] = (byte)(totCRC & 0xff);
        }

        /// <summary>
        /// Calcolo CPA V8
        /// </summary>
        /// <param name="packetInfo"></param>
        /// <returns></returns>
        public override byte[] CalcolaCPA(CtrPacket packetInfo) //TODO: suppress this method when IGS will fix firmware
        {
            auxForCPANoSpare work = new auxForCPANoSpare();

            // valorizza la struttura di lavoro per il calcolo del CPA
            work.add0 = (byte)((packetInfo.address & 0xff00) >> 8);
            work.add1 = (byte)(packetInfo.address & 0xff);
            work.byProfi = packetInfo.byProfi;
            work.byFunct = packetInfo.byFunct;
            work.byStruct = packetInfo.byStruct;
            work.byChan = packetInfo.byChan;
            work.packetData = packetInfo.packetData;

            byte[] workArea = work.structToByteArray();

            // calcola AES 128 in modo CMAC sull'area di lavoro (utilizzando la chiave KEY_MANAGEMENT e 
            // aggiustando la lunghezza dell'area di lavoro per ottenere 9 blocchi da 16 byte 
            // con un padding secondo le regole di AES-CMAC)
            byte[] result = new byte[16];
            aes.CalcolaAES(KEY_MANAGEMENT, workArea, result);

            // il CPA e' costituito dagli ultimi 4 byte dell'array risultato
            byte[] cpa = new byte[4];
            cpa[0] = result[0];
            cpa[1] = result[1];
            cpa[2] = result[2];
            cpa[3] = result[3];
            return cpa;
        }

        public byte[] CalcolaCPA_TL(CtrPacket packetInfo) //TODO: suppress this method when IGS will fix firmware
        {
            auxForCPANoSpareTL work = new auxForCPANoSpareTL();

            // valorizza la struttura di lavoro per il calcolo del CPA
            work.add0 = (byte)((packetInfo.address & 0xff00) >> 8);
            work.add1 = (byte)(packetInfo.address & 0xff);
            work.byProfi = packetInfo.byProfi;
            work.byFunct = packetInfo.byFunct;
            work.byStruct = packetInfo.byStruct;
            work.byChan = packetInfo.byChan;
            work.packetData = packetInfo.packetData;

            byte[] workArea = work.structToByteArray();

            // calcola AES 128 in modo CMAC sull'area di lavoro (utilizzando la chiave KEY_MANAGEMENT e 
            // aggiustando la lunghezza dell'area di lavoro per ottenere 9 blocchi da 16 byte 
            // con un padding secondo le regole di AES-CMAC)
            byte[] result = new byte[16];
            aes.CalcolaAES(KEY_MANAGEMENT, workArea, result);

            // il CPA e' costituito dagli ultimi 4 byte dell'array risultato
            byte[] cpa = new byte[4];
            cpa[0] = result[0];
            cpa[1] = result[1];
            cpa[2] = result[2];
            cpa[3] = result[3];
            return cpa;
        }


        public override CommunicationResult Identification(IdentifyData identifData)
        {
            this.identifData = identifData;
            identifData.meterId = UnknownIdentification;

            //LoggerManager.Debug("Inizio metodo");
            try
            {
                // genera un PUK pseudocasuale che il Server utilizzera', insieme a KEY(profilo),
                // per il calcolo del VIS che verra' inviato al Client nella risposta
                for (int ix = 0; ix < puk_s.Length; ++ix)
                    puk_s[ix] = (byte)autoRand.Next(255);
                //LoggerManager.Debug("Generato PUK: {0}", HexFormat(puk_s));

                // prepara la struttura dati con il payload per il pacchetto di Identification
                CTRV8IdentifData idData = new CTRV8IdentifData();
                idData.bySACTerm = (byte)(CTRSACTermFlag.SAC);
                idData.wSTId = UintHelper.SwapUshort(0);
                idData.byPUK_S = puk_s;

                // costruisce, impacchetta e trasmette il pacchetto di Identification                
                CtrPacket pckI = CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, 0, idData);

                //LoggerManager.Debug("Preparato messaggio CTRV8IdentifPacket");
                PackSend(pckI, false);
                return CommunicationResult.OK;
                ////LoggerManager.Debug("Inviato messaggio CTRV8IdentifPacket; in attesa della risposta CTRV8IdentifAnsw");

                //// attende il pacchetto di Identification Answer e lo interpreta
                //CtrPacket answPack = new CtrPacket();
                //int nRx = ReceiveUnpack(ref answPack, AnswerTimeout);
                //if (nRx <= 0)
                //{
                //    //LoggerManager.Warn("Arrivata una risposta non valida: ReceiveUnpack ha restituito {0}", nRx);                   
                //    return mapReceiveError(nRx);
                //}

                //StatoPacchetto pktStatus = ValidaPacchettoRx(answPack, CTRFunctions.IDENT_ANSW_V8, CTRStructs.IDENTIF);
                //if (pktStatus != StatoPacchetto.Pacchetto_atteso)
                //{
                //    //LoggerManager.Warn("Arrivata una risposta non valida");
                //    return CommunicationResult.InvalidPacket;
                //}

                //CTRV8IdentifAnsw identifAnswer = new CTRV8IdentifAnsw(answPack.packetData);
                //string sPDR = StringByteHelper.ByteArrayToString(identifAnswer.getByPDRCopy());
                //identificationAnswer = answPack;
                ////LoggerManager.Info("ID {0} - Numero di matricola: {1} ricavato dai bytes: {2}", sPDR, System.Text.Encoding.ASCII.GetString(StringByteHelper.StripNonVisibleChar(identifAnswer.getMatricolaCopy())), HexFormat(identifAnswer.getMatricolaCopy()));

                //identifData.meterId = sPDR;
                //identifData.cost = getCostruttoreByIdentificationAnswer(sPDR, identifAnswer.getParamsCopy());

                //_device.sHeaderLog = sPDR;
                //////LoggerManager.GetInstance().Write(string.Format("Arrivata risposta CTRV8IdentifAnsw relativa al misuratore {0}", sPDR), LoggerLevel.Debug, LoggerType.TextFile);

                ////LoggerManager.Debug("ID {0} - Arrivata risposta CTRV8IdentifAnsw con puk {1}", sPDR, HexFormat(identifAnswer.getPukCopy()));
                //// accesso a cache con sPDR per ricavare KEY_MANAGEMENT e key e usarli per ricalcolare il CPA e il VIS
                //// e di conseguenza validare l'identita' del misuratore
                //bool samePuk = true;
                //byte[] pukCopy = identifAnswer.getPukCopy();
                //for (int i = 0; i < 8; i++)
                //{
                //    if (puk_s[i] != pukCopy[i])
                //    {
                //        samePuk = false;
                //        break;
                //    }
                //}
                //if (samePuk == false)
                //{
                //    //LoggerManager.Debug("ID {0} - Ricevuto puk {1} diverso da quello inviato {2}", sPDR, HexFormat(pukCopy), HexFormat(puk_s));
                //}
                ////LoggerManager.Debug("ID {0} - profilo={1}", sPDR, answPack.byProfi);

                ////anagrafica = new StrategyRegistry();
                //if (!PDRInfoSource.Instance.CopyRegistryByPDR(identifData, out anagrafica))
                //{
                //    // PDR non presente nel DB
                //    //LoggerManager.Warn("ID {0} - Dati misuratore term {1} profilo={2} non presenti nel DB", sPDR, idData.bySACTerm, answPack.byProfi);
                //    return CommunicationResult.WrongPDR;                    
                //}
                //else
                //{
                //    //LoggerManager.Debug("ID {0} - Trovate chiavi profilo {1}", sPDR, answPack.byProfi);
                //}
                //// imposta la chiave per la criptatura corrispondente al misuratore/profilo
                //// e calcola il CPA per il pacchetto ricevuto e il VIS da confrontare con 
                //// quello calcolato dal Server
                //KEY_MANAGEMENT = StringByteHelper.StringToByteArray(anagrafica.Profiles[answPack.byProfi].KEY_MANAGEMENT);
                //Passw = StringByteHelper.StringToByteArray(anagrafica.Profiles[answPack.byProfi].PSW0);
                //byte[] computedCPA = CalcolaCPA(answPack);
                //if (computedCPA[3] != answPack.cpa[3] || computedCPA[2] != answPack.cpa[2] ||
                //    computedCPA[1] != answPack.cpa[1] || computedCPA[0] != answPack.cpa[0])
                //{
                //    // CPA errato
                //   /*LoggerManager.Warn("ID {0} - Validazione: CPA errato (CPA ricevuto: {1}, CPA atteso: {2})",
                //                sPDR,
                //                StringByteHelper.ByteArrayToString(new byte[] { answPack.cpa[0], answPack.cpa[1], answPack.cpa[2], answPack.cpa[3] }),
                //                StringByteHelper.ByteArrayToString(new byte[] { computedCPA[0], computedCPA[1], computedCPA[2], computedCPA[3] })); */                   
                //    return CommunicationResult.WrongCPA;
                //}
                //return CommunicationResult.OK;
            }
            catch (Exception)
            {
                //LoggerManager.Error("ID {0} - incontrato un errore {1}", _device.sHeaderLog, ex.Message, ex);
                throw;
            }
            finally
            {
                //LoggerManager.GetInstance().Write("Fine metodo", LoggerLevel.Debug, LoggerType.TextFile);
            }
        }


        public byte[] GetIdentificationPacket(IdentifyData identifData)
        {
            this.identifData = identifData;
            identifData.meterId = UnknownIdentification;

            //LoggerManager.Debug("Inizio metodo");
            try
            {
                // genera un PUK pseudocasuale che il Server utilizzera', insieme a KEY(profilo),
                // per il calcolo del VIS che verra' inviato al Client nella risposta
                for (int ix = 0; ix < puk_s.Length; ++ix)
                    puk_s[ix] = (byte)autoRand.Next(255);
                //LoggerManager.Debug("Generato PUK: {0}", HexFormat(puk_s));

                // prepara la struttura dati con il payload per il pacchetto di Identification
                CTRV8IdentifData idData = new CTRV8IdentifData();
                idData.bySACTerm = (byte)(CTRSACTermFlag.SAC);
                idData.wSTId = UintHelper.SwapUshort(0);
                idData.byPUK_S = puk_s;

                // costruisce, impacchetta e trasmette il pacchetto di Identification                
                CtrPacket pckI = CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, 0, idData);

                //LoggerManager.Debug("Preparato messaggio CTRV8IdentifPacket");
                return GetPacketToBeSend(pckI, false);
                //return CommunicationResult.OK;
                ////LoggerManager.Debug("Inviato messaggio CTRV8IdentifPacket; in attesa della risposta CTRV8IdentifAnsw");

                //// attende il pacchetto di Identification Answer e lo interpreta
                //CtrPacket answPack = new CtrPacket();
                //int nRx = ReceiveUnpack(ref answPack, AnswerTimeout);
                //if (nRx <= 0)
                //{
                //    //LoggerManager.Warn("Arrivata una risposta non valida: ReceiveUnpack ha restituito {0}", nRx);                   
                //    return mapReceiveError(nRx);
                //}

                //StatoPacchetto pktStatus = ValidaPacchettoRx(answPack, CTRFunctions.IDENT_ANSW_V8, CTRStructs.IDENTIF);
                //if (pktStatus != StatoPacchetto.Pacchetto_atteso)
                //{
                //    //LoggerManager.Warn("Arrivata una risposta non valida");
                //    return CommunicationResult.InvalidPacket;
                //}

                //CTRV8IdentifAnsw identifAnswer = new CTRV8IdentifAnsw(answPack.packetData);
                //string sPDR = StringByteHelper.ByteArrayToString(identifAnswer.getByPDRCopy());
                //identificationAnswer = answPack;
                ////LoggerManager.Info("ID {0} - Numero di matricola: {1} ricavato dai bytes: {2}", sPDR, System.Text.Encoding.ASCII.GetString(StringByteHelper.StripNonVisibleChar(identifAnswer.getMatricolaCopy())), HexFormat(identifAnswer.getMatricolaCopy()));

                //identifData.meterId = sPDR;
                //identifData.cost = getCostruttoreByIdentificationAnswer(sPDR, identifAnswer.getParamsCopy());

                //_device.sHeaderLog = sPDR;
                //////LoggerManager.GetInstance().Write(string.Format("Arrivata risposta CTRV8IdentifAnsw relativa al misuratore {0}", sPDR), LoggerLevel.Debug, LoggerType.TextFile);

                ////LoggerManager.Debug("ID {0} - Arrivata risposta CTRV8IdentifAnsw con puk {1}", sPDR, HexFormat(identifAnswer.getPukCopy()));
                //// accesso a cache con sPDR per ricavare KEY_MANAGEMENT e key e usarli per ricalcolare il CPA e il VIS
                //// e di conseguenza validare l'identita' del misuratore
                //bool samePuk = true;
                //byte[] pukCopy = identifAnswer.getPukCopy();
                //for (int i = 0; i < 8; i++)
                //{
                //    if (puk_s[i] != pukCopy[i])
                //    {
                //        samePuk = false;
                //        break;
                //    }
                //}
                //if (samePuk == false)
                //{
                //    //LoggerManager.Debug("ID {0} - Ricevuto puk {1} diverso da quello inviato {2}", sPDR, HexFormat(pukCopy), HexFormat(puk_s));
                //}
                ////LoggerManager.Debug("ID {0} - profilo={1}", sPDR, answPack.byProfi);

                ////anagrafica = new StrategyRegistry();
                //if (!PDRInfoSource.Instance.CopyRegistryByPDR(identifData, out anagrafica))
                //{
                //    // PDR non presente nel DB
                //    //LoggerManager.Warn("ID {0} - Dati misuratore term {1} profilo={2} non presenti nel DB", sPDR, idData.bySACTerm, answPack.byProfi);
                //    return CommunicationResult.WrongPDR;                    
                //}
                //else
                //{
                //    //LoggerManager.Debug("ID {0} - Trovate chiavi profilo {1}", sPDR, answPack.byProfi);
                //}
                //// imposta la chiave per la criptatura corrispondente al misuratore/profilo
                //// e calcola il CPA per il pacchetto ricevuto e il VIS da confrontare con 
                //// quello calcolato dal Server
                //KEY_MANAGEMENT = StringByteHelper.StringToByteArray(anagrafica.Profiles[answPack.byProfi].KEY_MANAGEMENT);
                //Passw = StringByteHelper.StringToByteArray(anagrafica.Profiles[answPack.byProfi].PSW0);
                //byte[] computedCPA = CalcolaCPA(answPack);
                //if (computedCPA[3] != answPack.cpa[3] || computedCPA[2] != answPack.cpa[2] ||
                //    computedCPA[1] != answPack.cpa[1] || computedCPA[0] != answPack.cpa[0])
                //{
                //    // CPA errato
                //   /*LoggerManager.Warn("ID {0} - Validazione: CPA errato (CPA ricevuto: {1}, CPA atteso: {2})",
                //                sPDR,
                //                StringByteHelper.ByteArrayToString(new byte[] { answPack.cpa[0], answPack.cpa[1], answPack.cpa[2], answPack.cpa[3] }),
                //                StringByteHelper.ByteArrayToString(new byte[] { computedCPA[0], computedCPA[1], computedCPA[2], computedCPA[3] })); */                   
                //    return CommunicationResult.WrongCPA;
                //}
                //return CommunicationResult.OK;
            }
            catch (Exception)
            {
                //LoggerManager.Error("ID {0} - incontrato un errore {1}", _device.sHeaderLog, ex.Message, ex);
                throw;
            }
            finally
            {
                //LoggerManager.GetInstance().Write("Fine metodo", LoggerLevel.Debug, LoggerType.TextFile);
            }
        }

        public override void EndSession(bool waitForAnswer)
        {
            // costruisce, impacchetta e trasmette il pacchetto di End Of Session
            //CTRV8EosPacket pck = new CTRV8EosPacket(broadcastAddress, 0);
            CtrPacket pck = new CtrPacket(broadcastAddress, 0, 0, new byte[128]);
            pck.byFunct = (byte)(CTRFunction.EndSessV8);
            pck.byStruct = (byte)(CTRStruct.None);

            PackSend(pck, false);

            if (waitForAnswer)
            {
                // attende l'eventuale Ack (con timeout)
                CtrPacket answPack = new CtrPacket();
                int nRx = ReceiveUnpack(ref answPack, AnswerTimeout);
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
            if (bCrittografiaOn)
            {
                packetInfo.byFunct |= 0x40;     // imposta il flag di pacchetto crittografato
            }

            CTRDataPacket packet = new CTRDataPacket();
            int packetSize = packet.sizeOf();

            packet.byStx = begFrame;
            packet.byEtx = endFrame;
            packet.byAdd1 = (byte)((packetInfo.address & 0xff00) >> 8);
            packet.byAdd0 = (byte)(packetInfo.address & 0xff);
            packet.byProfi = packetInfo.byProfi;
            packet.byFunct = packetInfo.byFunct;
            packet.byStruct = packetInfo.byStruct;
            packet.byChan = packetInfo.byChan;
            packet.packetData = packetInfo.packetData;

            // nel caso di pacchetto Identification il CPA non si calcola perche' non essendo
            // ancora nota l'identita' del Server non si conosce ancora la chiave per cifrare
            if (packet.byFunct != (byte)CTRFunction.IdentifV8)
            {
                byte[] dataCPA = CalcolaCPA(packetInfo);
                packet.byCPA3 = dataCPA[0];
                packet.byCPA2 = dataCPA[1];
                packet.byCPA1 = dataCPA[2];
                packet.byCPA0 = dataCPA[3];
            }

            // costruisce dal pacchetto il byte array con i dati da trasmettere
            byte[] packedData = packet.structToByteArray();

            if (packedData == null)         // fallito marshalling, impossibile proseguire
                return;

            string sTraceUncrypted = HexFormat(packedData);    // @@@@@@@@@@ condizionare
            //LoggerManager.GetInstance().Write(string.Format("ID {0} - sTraceUncrypted (Sock): {1}", _device.sHeaderLog,  sTraceUncrypted), LoggerLevel.Debug, LoggerType.TextFile);

            if (bCrittografiaOn)
            {
                int ix, nb, j;
                byte[] cryptedCounter = new byte[16];
                int ixStart = ixStruct;
                int nBlocks = 8;
                byte[] counter = new byte[16];
                counter[0] = counter[4] = counter[8] = counter[12] = packet.byCPA3;
                counter[1] = counter[5] = counter[9] = counter[13] = packet.byCPA2;
                counter[2] = counter[6] = counter[10] = counter[14] = packet.byCPA1;
                counter[3] = counter[7] = counter[11] = counter[15] = packet.byCPA0;
                for (nb = 0, ix = ixStart; nb < nBlocks; ++nb)
                {
                    aes.AES128Crypt(KEY_MANAGEMENT, counter, ref cryptedCounter);
                    for (j = 0; j < 16; ++j)
                        packedData[ix + j] = (byte)(packedData[ix + j] ^ cryptedCounter[j]);
                    ix += 16;

                    unchecked
                    {
                        counter[15]++;
                        if (counter[15] == 0)
                        {
                            counter[14]++;
                            if (counter[14] == 0)
                            {
                                counter[13]++;
                                if (counter[13] == 0)
                                    counter[12]++;
                            }
                        }
                    }
                }
                aes.AES128Crypt(KEY_MANAGEMENT, counter, ref cryptedCounter);
                for (j = 0; j < 2; ++j)
                    packedData[ix + j] = (byte)(packedData[ix + j] ^ cryptedCounter[j]);
            }
            // calcola e memorizza il CRC complessivo del pacchetto da inviare (va fatto
            // dopo l'eventuale encryption del pacchetto)
            WriteChecksum(packedData, packetSize);
           
            //string sTraceToBeSent = HexFormat(packedData);    // @@@@@@@@@@ condizionare
            //LoggerManager.GetInstance().Write(string.Format("ID {0} - sTraceToBeSent  (Sock): {1}", _device.sHeaderLog, sTraceToBeSent), LoggerLevel.Debug, LoggerType.TextFile);

            // invia il pacchetto
            //_device.Send(packedData);
            //IncrementMessageSentCounter(packedData.Length);
        }

        public override byte[] BuildPackToSend(CtrPacket packetInfo, bool bCrittografiaOn)
        {
            if (bCrittografiaOn)
            {
                packetInfo.byFunct |= 0x40;     // imposta il flag di pacchetto crittografato
            }

            CTRDataPacket packet = new CTRDataPacket();
            int packetSize = packet.sizeOf();

            packet.byStx = begFrame;
            packet.byEtx = endFrame;
            packet.byAdd1 = (byte)((packetInfo.address & 0xff00) >> 8);
            packet.byAdd0 = (byte)(packetInfo.address & 0xff);
            packet.byProfi = packetInfo.byProfi;
            packet.byFunct = packetInfo.byFunct;
            packet.byStruct = packetInfo.byStruct;
            packet.byChan = packetInfo.byChan;
            packet.packetData = packetInfo.packetData;

            // nel caso di pacchetto Identification il CPA non si calcola perche' non essendo
            // ancora nota l'identita' del Server non si conosce ancora la chiave per cifrare
            if (packet.byFunct != (byte)CTRFunction.IdentifV8)
            {
                byte[] dataCPA = CalcolaCPA(packetInfo);
                packet.byCPA3 = dataCPA[0];
                packet.byCPA2 = dataCPA[1];
                packet.byCPA1 = dataCPA[2];
                packet.byCPA0 = dataCPA[3];
            }

            // costruisce dal pacchetto il byte array con i dati da trasmettere
            byte[] packedData = packet.structToByteArray();

            if (packedData == null)         // fallito marshalling, impossibile proseguire
                return null;

            string sTraceUncrypted = HexFormat(packedData);    // @@@@@@@@@@ condizionare
            //LoggerManager.GetInstance().Write(string.Format("ID {0} - sTraceUncrypted (Sock): {1}", _device.sHeaderLog,  sTraceUncrypted), LoggerLevel.Debug, LoggerType.TextFile);

            if (bCrittografiaOn)
            {
                int ix, nb, j;
                byte[] cryptedCounter = new byte[16];
                int ixStart = ixStruct;
                int nBlocks = 8;
                byte[] counter = new byte[16];
                counter[0] = counter[4] = counter[8] = counter[12] = packet.byCPA3;
                counter[1] = counter[5] = counter[9] = counter[13] = packet.byCPA2;
                counter[2] = counter[6] = counter[10] = counter[14] = packet.byCPA1;
                counter[3] = counter[7] = counter[11] = counter[15] = packet.byCPA0;
                for (nb = 0, ix = ixStart; nb < nBlocks; ++nb)
                {
                    aes.AES128Crypt(KEY_MANAGEMENT, counter, ref cryptedCounter);
                    for (j = 0; j < 16; ++j)
                        packedData[ix + j] = (byte)(packedData[ix + j] ^ cryptedCounter[j]);
                    ix += 16;

                    unchecked
                    {
                        counter[15]++;
                        if (counter[15] == 0)
                        {
                            counter[14]++;
                            if (counter[14] == 0)
                            {
                                counter[13]++;
                                if (counter[13] == 0)
                                    counter[12]++;
                            }
                        }
                    }
                }
                aes.AES128Crypt(KEY_MANAGEMENT, counter, ref cryptedCounter);
                for (j = 0; j < 2; ++j)
                    packedData[ix + j] = (byte)(packedData[ix + j] ^ cryptedCounter[j]);
            }
            // calcola e memorizza il CRC complessivo del pacchetto da inviare (va fatto
            // dopo l'eventuale encryption del pacchetto)
            WriteChecksum(packedData, packetSize);

            return packedData;
        }

        public override byte[] BuildPackToSendLongFrame(CtrPacket packetInfo, bool bCrittografiaOn)
        {
            if (bCrittografiaOn)
            {
                packetInfo.byFunct |= 0x40;     // imposta il flag di pacchetto crittografato
            }

            CTRDataPacket_TL packet = new CTRDataPacket_TL();
            int packetSize = packet.sizeOf();
            //LoggerManager.GetInstance().Write(string.Format("ID {0} -  *XX* packetSize = {1}", _device.sHeaderLog, packetSize), LoggerLevel.Debug, LoggerType.TextFile);

            packet.byStx = begFrame;
            packet.byEtx = endFrame;
            packet.byAdd1 = (byte)((packetInfo.address & 0xff00) >> 8);
            packet.byAdd0 = (byte)(packetInfo.address & 0xff);
            packet.byProfi = packetInfo.byProfi;
            packet.byFunct = packetInfo.byFunct;
            packet.byStruct = packetInfo.byStruct;
            packet.byChan = packetInfo.byChan;
            packet.packetData = packetInfo.packetData;

            // nel caso di pacchetto Identification il CPA non si calcola perche' non essendo
            // ancora nota l'identita' del Server non si conosce ancora la chiave per cifrare
            if (packet.byFunct != (byte)CTRFunction.IdentifV8)
            {
                byte[] dataCPA = CalcolaCPA_TL(packetInfo);
                packet.byCPA3 = dataCPA[0];
                packet.byCPA2 = dataCPA[1];
                packet.byCPA1 = dataCPA[2];
                packet.byCPA0 = dataCPA[3];
            }

            // costruisce dal pacchetto il byte array con i dati da trasmettere
            byte[] packedData = packet.structToByteArray();

            if (packedData == null)
                return null;

            //LoggerManager.GetInstance().Write(string.Format("ID {0} - packedData.Length = {1}", _device.sHeaderLog, packedData.Length), LoggerLevel.Debug, LoggerType.TextFile);
            string sTraceUncrypted = HexFormat(packedData);    // @@@@@@@@@@ condizionare
            //LoggerManager.GetInstance().Write(string.Format("ID {0} - sTraceUncrypted (Sock): {1}", _device.sHeaderLog, sTraceUncrypted), LoggerLevel.Debug, LoggerType.TextFile);

            if (bCrittografiaOn)
            {
                int ix, nb, j;
                byte[] cryptedCounter = new byte[16];
                int ixStart = ixStruct;
                int nBlocks = 63;
                byte[] counter = new byte[16];
                counter[0] = counter[4] = counter[8] = counter[12] = packet.byCPA3;
                counter[1] = counter[5] = counter[9] = counter[13] = packet.byCPA2;
                counter[2] = counter[6] = counter[10] = counter[14] = packet.byCPA1;
                counter[3] = counter[7] = counter[11] = counter[15] = packet.byCPA0;
                for (nb = 0, ix = ixStart; nb < nBlocks; ++nb)
                {
                    aes.AES128Crypt(KEY_MANAGEMENT, counter, ref cryptedCounter);
                    for (j = 0; j < 16; ++j)
                        packedData[ix + j] = (byte)(packedData[ix + j] ^ cryptedCounter[j]);
                    ix += 16;

                    unchecked
                    {
                        counter[15]++;
                        if (counter[15] == 0)
                        {
                            counter[14]++;
                            if (counter[14] == 0)
                            {
                                counter[13]++;
                                if (counter[13] == 0)
                                    counter[12]++;
                            }
                        }
                    }
                }
                aes.AES128Crypt(KEY_MANAGEMENT, counter, ref cryptedCounter);
                for (j = 0; j < 2; ++j)
                    packedData[ix + j] = (byte)(packedData[ix + j] ^ cryptedCounter[j]);
            }
            // calcola e memorizza il CRC complessivo del pacchetto da inviare (va fatto
            // dopo l'eventuale encryption del pacchetto)
            WriteChecksum(packedData, packetSize);

            return packedData;
        }

        public byte[] GetPacketToBeSend(CtrPacket packetInfo, bool bCrittografiaOn)
        {
            if (bCrittografiaOn)
            {
                packetInfo.byFunct |= 0x40;     // imposta il flag di pacchetto crittografato
            }

            CTRDataPacket packet = new CTRDataPacket();
            int packetSize = packet.sizeOf();

            packet.byStx = begFrame;
            packet.byEtx = endFrame;
            packet.byAdd1 = (byte)((packetInfo.address & 0xff00) >> 8);
            packet.byAdd0 = (byte)(packetInfo.address & 0xff);
            packet.byProfi = packetInfo.byProfi;
            packet.byFunct = packetInfo.byFunct;
            packet.byStruct = packetInfo.byStruct;
            packet.byChan = packetInfo.byChan;
            packet.packetData = packetInfo.packetData;

            // nel caso di pacchetto Identification il CPA non si calcola perche' non essendo
            // ancora nota l'identita' del Server non si conosce ancora la chiave per cifrare
            if (packet.byFunct != (byte)CTRFunction.IdentifV8)
            {
                byte[] dataCPA = CalcolaCPA(packetInfo);
                packet.byCPA3 = dataCPA[0];
                packet.byCPA2 = dataCPA[1];
                packet.byCPA1 = dataCPA[2];
                packet.byCPA0 = dataCPA[3];
            }

            // costruisce dal pacchetto il byte array con i dati da trasmettere
            byte[] packedData = packet.structToByteArray();

            if (packedData == null)         // fallito marshalling, impossibile proseguire
                return null;

            string sTraceUncrypted = HexFormat(packedData);    // @@@@@@@@@@ condizionare
            //LoggerManager.GetInstance().Write(string.Format("ID {0} - sTraceUncrypted (Sock): {1}", _device.sHeaderLog,  sTraceUncrypted), LoggerLevel.Debug, LoggerType.TextFile);

            if (bCrittografiaOn)
            {
                int ix, nb, j;
                byte[] cryptedCounter = new byte[16];
                int ixStart = ixStruct;
                int nBlocks = 8;
                byte[] counter = new byte[16];
                counter[0] = counter[4] = counter[8] = counter[12] = packet.byCPA3;
                counter[1] = counter[5] = counter[9] = counter[13] = packet.byCPA2;
                counter[2] = counter[6] = counter[10] = counter[14] = packet.byCPA1;
                counter[3] = counter[7] = counter[11] = counter[15] = packet.byCPA0;
                for (nb = 0, ix = ixStart; nb < nBlocks; ++nb)
                {
                    aes.AES128Crypt(KEY_MANAGEMENT, counter, ref cryptedCounter);
                    for (j = 0; j < 16; ++j)
                        packedData[ix + j] = (byte)(packedData[ix + j] ^ cryptedCounter[j]);
                    ix += 16;

                    unchecked
                    {
                        counter[15]++;
                        if (counter[15] == 0)
                        {
                            counter[14]++;
                            if (counter[14] == 0)
                            {
                                counter[13]++;
                                if (counter[13] == 0)
                                    counter[12]++;
                            }
                        }
                    }
                }
                aes.AES128Crypt(KEY_MANAGEMENT, counter, ref cryptedCounter);
                for (j = 0; j < 2; ++j)
                    packedData[ix + j] = (byte)(packedData[ix + j] ^ cryptedCounter[j]);
            }
            // calcola e memorizza il CRC complessivo del pacchetto da inviare (va fatto
            // dopo l'eventuale encryption del pacchetto)
            WriteChecksum(packedData, packetSize);

            //System.IO.Ports.SerialPort sp = new System.IO.Ports.SerialPort("COM4", 9600, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One);
            //sp.Handshake = System.IO.Ports.Handshake.None;
            //sp.Open();

            return packedData;
        }

        public override void PackSendTramaLunga(CtrPacket packetInfo, bool bCrittografiaOn)
        {
            if (bCrittografiaOn)
            {
                packetInfo.byFunct |= 0x40;     // imposta il flag di pacchetto crittografato
            }

            CTRDataPacket_TL packet = new CTRDataPacket_TL();
            int packetSize = packet.sizeOf();
            //LoggerManager.GetInstance().Write(string.Format("ID {0} -  *XX* packetSize = {1}", _device.sHeaderLog, packetSize), LoggerLevel.Debug, LoggerType.TextFile);

            packet.byStx = begFrame;
            packet.byEtx = endFrame;
            packet.byAdd1 = (byte)((packetInfo.address & 0xff00) >> 8);
            packet.byAdd0 = (byte)(packetInfo.address & 0xff);
            packet.byProfi = packetInfo.byProfi;
            packet.byFunct = packetInfo.byFunct;
            packet.byStruct = packetInfo.byStruct;
            packet.byChan = packetInfo.byChan;
            packet.packetData = packetInfo.packetData;

            // nel caso di pacchetto Identification il CPA non si calcola perche' non essendo
            // ancora nota l'identita' del Server non si conosce ancora la chiave per cifrare
            if (packet.byFunct != (byte)CTRFunction.IdentifV8)
            {
                byte[] dataCPA = CalcolaCPA_TL(packetInfo);
                packet.byCPA3 = dataCPA[0];
                packet.byCPA2 = dataCPA[1];
                packet.byCPA1 = dataCPA[2];
                packet.byCPA0 = dataCPA[3];
            }

            // costruisce dal pacchetto il byte array con i dati da trasmettere
            byte[] packedData = packet.structToByteArray();

            if (packedData == null)
                return;

            //LoggerManager.GetInstance().Write(string.Format("ID {0} - packedData.Length = {1}", _device.sHeaderLog, packedData.Length), LoggerLevel.Debug, LoggerType.TextFile);
            string sTraceUncrypted = HexFormat(packedData);    // @@@@@@@@@@ condizionare
            //LoggerManager.GetInstance().Write(string.Format("ID {0} - sTraceUncrypted (Sock): {1}", _device.sHeaderLog, sTraceUncrypted), LoggerLevel.Debug, LoggerType.TextFile);

            if (bCrittografiaOn)
            {
                int ix, nb, j;
                byte[] cryptedCounter = new byte[16];
                int ixStart = ixStruct;
                int nBlocks = 63;
                byte[] counter = new byte[16];
                counter[0] = counter[4] = counter[8] = counter[12] = packet.byCPA3;
                counter[1] = counter[5] = counter[9] = counter[13] = packet.byCPA2;
                counter[2] = counter[6] = counter[10] = counter[14] = packet.byCPA1;
                counter[3] = counter[7] = counter[11] = counter[15] = packet.byCPA0;
                for (nb = 0, ix = ixStart; nb < nBlocks; ++nb)
                {
                    aes.AES128Crypt(KEY_MANAGEMENT, counter, ref cryptedCounter);
                    for (j = 0; j < 16; ++j)
                        packedData[ix + j] = (byte)(packedData[ix + j] ^ cryptedCounter[j]);
                    ix += 16;

                    unchecked
                    {
                        counter[15]++;
                        if (counter[15] == 0)
                        {
                            counter[14]++;
                            if (counter[14] == 0)
                            {
                                counter[13]++;
                                if (counter[13] == 0)
                                    counter[12]++;
                            }
                        }
                    }
                }
                aes.AES128Crypt(KEY_MANAGEMENT, counter, ref cryptedCounter);
                for (j = 0; j < 2; ++j)
                    packedData[ix + j] = (byte)(packedData[ix + j] ^ cryptedCounter[j]);
            }
            // calcola e memorizza il CRC complessivo del pacchetto da inviare (va fatto
            // dopo l'eventuale encryption del pacchetto)
            WriteChecksum(packedData, packetSize);

            string sTraceToBeSent = HexFormat(packedData);    // @@@@@@@@@@ condizionare
            //LoggerManager.GetInstance().Write(string.Format("ID {0} - sTraceToBeSent  (Sock): {1}", _device.sHeaderLog, sTraceToBeSent), LoggerLevel.Debug, LoggerType.TextFile);

            // invia il pacchetto
            _device.Send(packedData);
            IncrementMessageSentCounter(packedData.Length);
        }

        public override int ReceiveUnpack(ref CtrPacket packetInfo, int timeOut)
        {
            CTRDataPacket packet = new CTRDataPacket();
            int packetSize = packet.sizeOf();

            byte[] packedData = new byte[packetSize];

            // riceve il pacchetto
            int nRxBytes = _device.Receive(out packedData, packetSize, timeOut);
            IncrementMessageReceivedCounter(nRxBytes);

            string sTraceReceived = HexFormat(packedData);    // @@@@@@@@@@ condizionare
                                                              //LoggerManager.GetInstance().Write(string.Format("ID {0} - sTraceReceived  (Sock): {1}", _device.sHeaderLog, sTraceReceived), LoggerLevel.Debug, LoggerType.TextFile);
            return Unpack(ref packetInfo, packedData, nRxBytes);
        }

        public override int Unpack(ref CtrPacket packetInfo, byte[] packedData, int nRxBytes)
        {
            bool bCrittografiaOn = false;
            CTRDataPacket packet = new CTRDataPacket();
            int packetSize = packet.sizeOf();

            //Verifica che non sia scaduto il timeout.
            if (nRxBytes == 0)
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
            if (!VerifyChecksum(packedData, packetSize))
                return -2;          // @@@@@@ -2 = CRC errato

            if ((packedData[ixFunct] & 0x40) != 0)
            {
                bCrittografiaOn = true;     // richiesta crittografia pacchetto
                byte[] counter = new byte[16];
                for (int i = 0; i < 4; i++)
                {
                    counter[0 + i] = counter[4 + i] = counter[8 + i] = counter[12 + i] = packedData[ixCPA + i];
                }

                int ix, nb;
                int ixStart = ixStruct;
                int nBlocks = 8;
                byte[] cryptedCounter = new byte[16];
                for (nb = 0, ix = ixStart; nb < nBlocks; ++nb)
                {
                    aes.AES128Crypt(KEY_MANAGEMENT, counter, ref cryptedCounter);
                    for (int j = 0; j < 16; ++j)
                        packedData[ix + j] = (byte)(packedData[ix + j] ^ cryptedCounter[j]);
                    ix += 16;

                    unchecked
                    {
                        counter[15]++;
                        if (counter[15] == 0)
                        {
                            counter[14]++;
                            if (counter[14] == 0)
                            {
                                counter[13]++;
                                if (counter[13] == 0)
                                    counter[12]++;
                            }
                        }
                    }
                }
                aes.AES128Crypt(KEY_MANAGEMENT, counter, ref cryptedCounter);
                for (int j = 0; j < 2; ++j)
                    packedData[ix + j] = (byte)(packedData[ix + j] ^ cryptedCounter[j]);
            }

            string sTraceUncrypted = HexFormat(packedData);    // @@@@@@@@@@ condizionare
            //LoggerManager.GetInstance().Write(string.Format("ID {0} - sTraceUncrypted (Sock): {1}", _device.sHeaderLog, sTraceUncrypted), LoggerLevel.Debug, LoggerType.TextFile);

            // ricostruisce il pacchetto dal byte array ricevuto
            packet.byteArrayToStruct(packedData);

            if (packet == null)
                return -4;


            // trasferisce i risultati in packetInfo
            packetInfo.address = (uint)((ushort)(packet.byAdd1) << 8 | (ushort)(packet.byAdd0));
            packetInfo.byProfi = packet.byProfi;
            packetInfo.byFunct = packet.byFunct;
            packetInfo.byStruct = packet.byStruct;
            packetInfo.byChan = packet.byChan;
            packetInfo.packetData = packet.getPacketDataCopy();

            // calcola e verifica il Codice di Protezione Aggiuntivo dei dati, a meno che non si
            // tratti di un pacchetto di Identification Answer, nel qual caso si limita a copia-
            // re il CPA in packetInfo in modo che possa essere verificato successivamente, dopo
            // aver ottenuto il valore di KEY_MANAGEMENT da usare in base al profilo e all'identita' del
            // Server nota solo dopo aver interpretato i dati ricevuti in questo pacchetto
            byte normalizedFunct = (byte)(packetInfo.byFunct & 0x3F);
            if (normalizedFunct != (byte)CTRFunction.IdentAnswV8 && normalizedFunct != (byte)CTRFunction.AppAckV8
                && normalizedFunct != (byte)CTRFunction.AppNackV8)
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
                packetInfo.cpa = new byte[4];
                packetInfo.cpa[0] = packet.byCPA3;
                packetInfo.cpa[1] = packet.byCPA2;
                packetInfo.cpa[2] = packet.byCPA1;
                packetInfo.cpa[3] = packet.byCPA0;
            }

            if (bCrittografiaOn)
                packetInfo.byFunct &= 0x3f;         // rimuove il flag di pacchetto crittografato

            return packetSize;
        }

        //Il caso CTRAckNackCodes.O_S_INCOMP: non è correttissimo in V8 perchè il tale versione assume significato solo per il download.
        //Ho ridefinito il metodo per il CTRV8 e qui O_S_INCOMP non è contemplato.
        public override bool isATemporaryNack(CTRAckNackCode nackCode)
        {
            bool retVal = false;

            switch (nackCode)
            {
                case CTRAckNackCode.Overflow: //Numero di informazioni richieste superiore al massimo consentito
                //case CTRAckNackCodes.DATA_ERR: //Campo dati errato nel pacchetto ricevuto
                case CTRAckNackCode.Unavail: //Indisponibilità temporanea
                    retVal = true;
                    break;
            }

            return retVal;
        }

    }
}
