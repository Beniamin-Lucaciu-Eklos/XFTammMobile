using System;
using System.Linq;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.Types;
using System.Collections.Generic;

namespace TammMobile.Comm.Ctr.HAL.Protocols
{
    /// <summary>
    /// Informazioni da utilizzare per la codifica/decodifica di un pacchetto
    /// </summary>
    public class CTRPacket
    {
        public uint address;       // indirizzo
        public byte byProfi;        // Ldt + Profilo del Client
        public byte byFunct;        // codice della funzione
        public byte byStruct;       // codice della struttura dati
        public byte byChan;         // canale di misura
        public byte[] packetData;   // dati del pacchetto
        public byte[] cpa;          // codice protez. aggiuntivo (4 byte)

        public CTRPacket()
        {
        }

        public CTRPacket(uint address, byte byProfi, byte byChan, byte[] query_data)
        {
            this.address = address;
            this.byProfi = byProfi;
            this.byChan = byChan;
            this.packetData = query_data;
        }
    }

    //public class AckNackPacket : CTRPacket
    //{
    //    public AckNackPacket (CtrPacket ctrPkt)
    //    {
    //        this.address = ctrPkt.address;
    //        this.byProfi = ctrPkt.byProfi;
    //        this.byFunct = ctrPkt.byFunct;
    //        this.byStruct = ctrPkt.byStruct;
    //        this.byChan = ctrPkt.byChan;
    //        this.packetData = ctrPkt.packetData;
    //        this.cpa = ctrPkt.cpa;
    //    }

    //    public byte byAckNackCode { get { return packetData[0]; } set { packetData[0] = value; } }
    //    public byte byFncCode { get { return packetData[1]; } set { packetData[1] = value; } }

    //    public CTRAckNackCodes AckNackCode { get { return (CTRAckNackCodes)packetData[0]; } set { packetData[0] = (byte)value; } }
    //}


    //Questa classe mi serve per trattare un CtrPacket come un pacchetto NACK una volta che ho stabilito che nella risposta arrivata
    //c'è effettivamente un NACK. Per recuperare il codice del NACK dalla risposta avrei potuto semplicemente prendere il primo byte
    //dell'array packetData contenuto nella risposta. Funzionava benissimo ma era decisamente poco elegante, soprattutto perchè nelle 
    //strategy avrei dovuto andare ad aprire il pacchetto dati ed usare delle conoscenze tipiche del DataManager o del protocollo.
    //Avevo provato a creare la classe AckNackPacket im modo che derivasse dalla classe CTRPacket, in questo modo tentavo di trattare 
    //la risposta (che è un CTRPacket) come un AckNackPacket, ma quando tentavo la seguente istruzione:
    //AckNackPacket nackPacket = answPacket as AckNackPacket
    //ottenevo un nackPacket nullo. Credo che dipendesse dal fatto che CtrPacket non ha un costruttore che ne valorizzi i campi.
    //Ho pensato allora di scrivere il costruttore della AckNackPacket in modo che facesse la copia dei campi del CtrPacket (versione
    //commentata poco sopra), ma in questo modo facevo una inutile copia del pacchetto.
    //Alla fine ho scritto questa versione con cui ottengo lo stesso risultato ma non faccio la copia del pacchetto.
    public class AckNackPacket
    {
        public AckNackPacket(CtrPacket ctrPkt)
        {
            CtrPacket = ctrPkt;
        }

        private CtrPacket ctrPacket;

        public uint address { get { return ctrPacket.address; } set { ctrPacket.address = value; } }
        public byte byProfi { get { return ctrPacket.byProfi; } set { ctrPacket.byProfi = value; } }
        public byte byFunct { get { return ctrPacket.byFunct; } set { ctrPacket.byFunct = value; } }
        public byte byStruct { get { return ctrPacket.byStruct; } set { ctrPacket.byStruct = value; } }
        public byte byChan { get { return ctrPacket.byChan; } set { ctrPacket.byChan = value; } }
        public byte[] packetData { get { return ctrPacket.packetData; } set { ctrPacket.packetData = value; } }
        public byte[] cpa { get { return ctrPacket.cpa; } set { ctrPacket.cpa = value; } }


        public byte byAckNackCode { get { return ctrPacket.packetData[0]; } set { ctrPacket.packetData[0] = value; } }
        public byte byFncCode { get { return ctrPacket.packetData[1]; } set { ctrPacket.packetData[1] = value; } }

        public CTRAckNackCode AckNackCode { get { return (CTRAckNackCode)ctrPacket.packetData[0]; } set { ctrPacket.packetData[0] = (byte)value; } }
    }

    //N.B. E' diventato identico a quello NoSpare Chiarire se e' giusto
    public class auxForCPA : GeneralPacket
    {

        public auxForCPA()
            : base(140)
        {
        }

        public byte add0 { get { return getByte(0); } set { setByte(value, 0); } }
        public byte add1 { get { return getByte(1); } set { setByte(value, 1); } }
        public byte byProfi { get { return getByte(2); } set { setByte(value, 2); } }
        public byte byFunct { get { return getByte(3); } set { setByte(value, 3); } }
        public byte byStruct { get { return getByte(4); } set { setByte(value, 4); } }
        public byte byChan { get { return getByte(5); } set { setByte(value, 5); } }

        public byte[] packetData { /* get { return getByteArray(6, 128); } */ set { setByteArray(value, 6, 128); } }
        //public byte[] spare { /* get { return getByteArray(134, 6); } */ set { setByteArray(value, 134, 6); } }
    }

    public class auxForCPANoSpare : GeneralPacket
    {

        public auxForCPANoSpare()
            : base(134)
        {
        }

        public byte add0 { get { return getByte(0); } set { setByte(value, 0); } }
        public byte add1 { get { return getByte(1); } set { setByte(value, 1); } }
        public byte byProfi { get { return getByte(2); } set { setByte(value, 2); } }
        public byte byFunct { get { return getByte(3); } set { setByte(value, 3); } }
        public byte byStruct { get { return getByte(4); } set { setByte(value, 4); } }
        public byte byChan { get { return getByte(5); } set { setByte(value, 5); } }

        public byte[] packetData { /* get { return getByteArray(6, 128); } */ set { setByteArray(value, 6, 128); } }
    }

    public class auxForCPANoSpareTL : GeneralPacket
    {

        public auxForCPANoSpareTL()
            : base(1018)
        {
        }

        public byte add0 { get { return getByte(0); } set { setByte(value, 0); } }
        public byte add1 { get { return getByte(1); } set { setByte(value, 1); } }
        public byte byProfi { get { return getByte(2); } set { setByte(value, 2); } }
        public byte byFunct { get { return getByte(3); } set { setByte(value, 3); } }
        public byte byStruct { get { return getByte(4); } set { setByte(value, 4); } }
        public byte byChan { get { return getByte(5); } set { setByte(value, 5); } }

        public byte[] packetData { /* get { return getByteArray(6, 1012); } */ set { setByteArray(value, 6, 1012); } }
    }


    /// <summary>
    /// Metodi comuni ai vari mezzi di comunicazione per il protocollo CTR
    /// </summary>
    public abstract class CTRBaseProtocol : BaseProtocol
    {
        public const uint broadcastAddress = 0xFFFFFFFF;
        public CtrPacket identificationAnswer;

        public Random autoRand = new Random();    // istanzia un generatore random con seed basato su timer

        protected AES_CMAC aes = new AES_CMAC();
        private byte[] Key_management = new byte[16];
        private byte[] Key_garante = new byte[16];

        private byte[] passw = new byte[6];

        // metodi per accedere alle chiavi di codifica e di fabbrica
        public byte[] KEY_MANAGEMENT { get { return Key_management; } set { value.CopyTo(Key_management, 0); } }
        public byte[] KEY_GARANTE { get { return Key_garante; } set { value.CopyTo(Key_garante, 0); } }
        public byte[] Passw { get { return passw; } set { value.CopyTo(passw, 0); } }
        protected const int AnswerTimeout = 60000;                  //5000

        // funzioni astratte per il pack + send / receive + unpack dei messaggi

        /// <summary>
        /// Impacchetta opportunamente le informazioni da trasmettere, in base alla
        /// specifica variante di protocollo implementata, e trasmette i dati
        /// </summary>
        /// <param name="packetInfo">Struttura con i dati da inserire nel pacchetto</param>
        /// <param name="bCrittografiaOn">true se il pacchetto va criptato</param>
        public abstract void PackSend(CtrPacket packetInfo, bool bCrittografiaOn);

        public abstract byte[] BuildPackToSend(CtrPacket packetInfo, bool bCrittografiaOn);
        public abstract byte[] BuildPackToSendLongFrame(CtrPacket packetInfo, bool bCrittografiaOn);

        //Non ho dichiarato questo metodo astratto altrimenti avrei dovuto metterene una impementazione 
        //in ogni classe di protocollo e almeno per il momento non e' necessario,
        //TODO: Vedere se spostare nella V8 e mettere astratta
        public virtual void PackSendTramaLunga(CtrPacket packetInfo, bool bCrittografiaOn)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
            return;
        }

        /// <summary>
        /// Riceve un pacchetto del protocollo, lo valida in base alla specifica variante
        /// di protocollo implementata e ne estrae e ritorna i dati
        /// </summary>
        /// <param name="packetInfo">Struttura in cui vengono ritornati i dati ricevuti</param>
        /// <param name="timeOut">Massimo tempo di attesa (mSec, 0 = infinito)</param>
        /// <returns>numero di byte ricevuti, se minore di 0 codice di errore</returns>
        public abstract int ReceiveUnpack(ref CtrPacket packetInfo, int timeOut);

        public abstract int Unpack(ref CtrPacket packetInfo, byte[] packedData, int nRxBytes);

        //public virtual CtrPacket CreateCtrPacket(uint address, byte byProfi, byte byChan, CTRFunctions byFunct, GeneralPacket genPkt)
        //{
        //    CtrPacket packet = new CTRPacket(address, byProfi, byChan, genPkt.structToByteArray());
        //    packet.byFunct = (byte)byFunct;
        //    if (byFunct == CTRFunctions.EXECUTE)
        //    {
        //        packet.byStruct = (byte)(CTRStructs.NONE);
        //    }
        //    else
        //    {
        //        packet.byStruct = (byte)(CTRStructs.REGISTER);
        //    }
        //    return packet;
        //}

        public virtual CtrPacket CreateCtrPacket(uint address, byte byProfi, byte byChan, GeneralPacket genPkt)
        {
            CtrPacket packet = new CTRPacket(address, byProfi, byChan, genPkt.structToByteArray());
            Type dataType = genPkt.GetType();
            LoggerManager.GetInstance().Write(string.Format("Data type is {0}", dataType.ToString()), LoggerLevel.Debug, LoggerTypes.TextFile);

            if (dataType == typeof(CTRV2AckNackData))
            {
                packet.byFunct = (byte)(CTRFunction.AppAck);
                packet.byStruct = (byte)(CTRStruct.None);
            }
            //if(dataType == typeof(CTRQ_RegisterData)
            //if(dataType == typeof(CTRV2Q_RegisterData)
            if (dataType == typeof(CTRQ_WriteRegisterData))
            {
                packet.byFunct = (byte)(CTRFunction.Write);
                packet.byStruct = (byte)(CTRStruct.Register);
            }
            //if(dataType == typeof(CTRQ_TraceData)
            //if(dataType == typeof(CTRV2Q_TraceData)
            //if(dataType == typeof(CTRQ_TracePacket)
            //if(dataType == typeof(CTRV8Q_TracePacket)
            //if(dataType == typeof(CTRQ_TraceCData)
            //if(dataType == typeof(CTRV2Q_TraceCData)
            //if(dataType == typeof(CTRQ_TableData)
            //if(dataType == typeof(CTRV2Q_TableData)
            //if(dataType == typeof(CTRQ_ArrayEventData)
            //if(dataType == typeof(CTRQV2_WriteRegisterData)
            //if(dataType == typeof(CTRQ_WriteRegisterData)

            //if(dataType == typeof(CTRV2Q_ExecuteData)
            //if(dataType == typeof(CTRQ_ExecuteData)
            //if (dataType == typeof(CTR_DownloadData_TC))
            //if(dataType == typeof(CTR_DownloadData_TL)

            return packet;
        }

        public static double? QLFConvertVal(byte qlf, uint baseVal, uint valL)
        {
            if (qlf == 0xFF)
                return null;

            uint shifter = baseVal;
            bool allFF = true;
            for (int i = 0; i < valL; ++i)
            {
                if ((shifter & 0xFF) != 0xFF)
                {
                    allFF = false;
                    break;
                }
                shifter >>= 8;
            }
            if (allFF)
                return null;

            return baseVal / Math.Pow(10, (qlf & 0x07));
        }

        public static byte QLFGetFascia(byte qlf)
        {
            if (qlf == 0xFF)
                return 0;
            return (byte)((qlf & 0xC0) >> 6);
        }

        public static byte QLFGetValidatore(byte qlf)
        {
            return (byte)((qlf & 0x18) >> 3);
        }

        ///// <summary>
        ///// Converte una sequenza di byte big endian nel corrispondente valore
        ///// </summary>
        ///// <param name="b">Byte array contenente i byte da convertire
        ///// <param name="off">Indice del byte piu' significativo</param>
        ///// <param name="nByte">Numero di byte da convertire (N.B. devono essere contenuti in b</param>
        ///// <returns>Valore convertito</returns>
        //public static uint ByteArrToUInt(byte[] b, uint off, uint nByte)
        //{
        //    uint i, val = 0;

        //    for (i = off; i < off + nByte; i++)
        //    {
        //        val *= 256;
        //        val += b[i];
        //    }
        //    return val;
        //}

        /// <summary>
        /// Effettua una validazione formale di base sul pacchetto ricevuto, controllando
        /// l'esito della ricezione (lunghezza pacchetto, CRC, etc) e i campi byFunct (in
        /// un range di possibili valori) e byStruct del pacchetto.
        /// In caso di errore logga un messaggio appropriato di categoria Fatal
        /// </summary>
        /// <param name="answPack">Pacchetto ricevuto</param>
        /// <param name="nRx">Valore ritornato da ReceiveUnpack()</param>
        /// <param name="codFnc">Codici Funzione (tipo pacchetto) attesi</param>
        /// <param name="codStruct">Codice Struttura atteso</param>
        /// <returns></returns>
        public StatoPacchetto ValidaPacchettoRx(CtrPacket answPack, CTRFunction[] codFnc, CTRStruct codStruct)
        {
            CTRFunction returnedFunction = (CTRFunction)answPack.byFunct;

            if (returnedFunction == CTRFunction.AppNack || returnedFunction == CTRFunction.AppNackV8)
            {
                LoggerManager.GetInstance().Write("Ricevuto pacchetto NACK", LoggerLevel.Debug, LoggerTypes.TextFile);
                return StatoPacchetto.Pacchetto_NACK;
            }

            if (codStruct != CTRStruct.SIgnore && answPack.byStruct != (byte)codStruct)
            {
                LoggerManager.GetInstance().Write(string.Format("Ricevuto pacchetto con struttura 0x{0:x2} anzichè 0x{1:x2}", answPack.byStruct, (byte)codStruct), LoggerLevel.Debug, LoggerTypes.TextFile);
                return StatoPacchetto.Pacchetto_inatteso;
            }

            if (codFnc.Contains(CTRFunction.FIgnore) || codFnc.Contains(returnedFunction))
            {
                LoggerManager.GetInstance().Write(string.Format("Ricevuto pacchetto atteso di tipo 0x{0:x2}", answPack.byFunct), LoggerLevel.Debug, LoggerTypes.TextFile);
                return StatoPacchetto.Pacchetto_atteso;
            }

            LoggerManager.GetInstance().Write(string.Format("Ricevuto pacchetto inatteso di tipo 0x{0:x2}", answPack.byFunct), LoggerLevel.Debug, LoggerTypes.TextFile);
            return StatoPacchetto.Pacchetto_inatteso;
        }


        /// <summary>
        /// Effettua una validazione formale di base sul pacchetto ricevuto, controllando
        /// l'esito della ricezione (lunghezza pacchetto, CRC, etc) e i campi byFunct e
        /// byStruct del pacchetto.
        /// In caso di errore logga un messaggio appropriato di categoria Fatal
        /// </summary>
        /// <param name="answPack">Pacchetto ricevuto</param>
        /// <param name="nRx">Valore ritornato da ReceiveUnpack()</param>
        /// <param name="codFnc">Codice Funzione (tipo pacchetto) atteso</param>
        /// <param name="codStruct">Codice Struttura atteso</param>
        /// <returns></returns>
        public StatoPacchetto ValidaPacchettoRx(CtrPacket answPack, CTRFunction codFnc, CTRStruct codStruct)
        {
            CTRFunction[] codF = new CTRFunction[] { codFnc };
            return ValidaPacchettoRx(answPack, codF, codStruct);
        }

        private CommunicationResult SendReceivePacket(CtrPacket packet, byte byChannel, string pdr, out CtrPacket answPack)
        {
            answPack = new CTRPacket();
            CommunicationResult comRes = CommunicationResult.OK;
            PackSend(packet, true);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inviato messaggio. In attesa della risposta", pdr), LoggerLevel.Debug, LoggerTypes.TextFile);
            int nRx = ReceiveUnpack(ref answPack, AnswerTimeout);
            if (nRx < 0)
            {
                comRes = mapReceiveError(nRx);
            }
            return comRes;
        }

        private CommunicationResult SendReceivePacket(CtrPacket packet, byte byChannel, string pdr,
            Action<CTRPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket, out CtrPacket answPack)
        {
            CommunicationResult comRes = CommunicationResult.OK;
            sendPacket(packet, true, this);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inviato messaggio. In attesa della risposta", pdr), LoggerLevel.Debug, LoggerTypes.TextFile);
            byte[] receivedArray = receivePacket();
            answPack = new CTRPacket();
            int nRx = Unpack(ref answPack, receivedArray, receivedArray.Length);
            if (nRx < 0)
            {
                comRes = mapReceiveError(nRx);
            }
            return comRes;
        }


        public virtual CommunicationResult SendReceivePacket(CtrPacket packet, byte byChannel, string pdr, out StatoPacchetto pktStatus)
        {
            CommunicationResult comRes = CommunicationResult.OK;
            CtrPacket answPack;
            comRes = SendReceivePacket(packet, byChannel, pdr, out answPack);
            if (comRes == CommunicationResult.OK)
            {
                //pktStatus = ValidaPacchettoRx(answPack, CTRFunctions.APP_ACK_V8, CTRStructs.NONE);
                pktStatus = ValidaPacchettoRx(answPack, new CTRFunction[] { CTRFunction.AppAck, CTRFunction.AppAckV8 }, CTRStruct.None);
                if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto ACK", pdr), LoggerLevel.Debug, LoggerTypes.TextFile);
                }
                else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto di tipo Nack", pdr), LoggerLevel.Debug, LoggerTypes.TextFile);
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto non di tipo Ack o Nack", pdr), LoggerLevel.Warning, LoggerTypes.TextFile);
                }
            }
            else
            {
                pktStatus = StatoPacchetto.Pacchetto_NACK;
            }
            return comRes;
        }

        public virtual CommunicationResult SendReceivePacket(CtrPacket packet, byte byChannel, string pdr,
            Action<CTRPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket, out StatoPacchetto pktStatus)
        {
            CommunicationResult comRes = CommunicationResult.OK;
            CtrPacket answPack;
            comRes = SendReceivePacket(packet, byChannel, pdr, sendPacket, receivePacket, out answPack);
            if (comRes == CommunicationResult.OK)
            {
                //pktStatus = ValidaPacchettoRx(answPack, CTRFunctions.APP_ACK_V8, CTRStructs.NONE);
                pktStatus = ValidaPacchettoRx(answPack, new CTRFunction[] { CTRFunction.AppAck, CTRFunction.AppAckV8 }, CTRStruct.None);
                if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto ACK", pdr), LoggerLevel.Debug, LoggerTypes.TextFile);
                }
                else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto di tipo Nack", pdr), LoggerLevel.Debug, LoggerTypes.TextFile);
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto non di tipo Ack o Nack", pdr), LoggerLevel.Warning, LoggerTypes.TextFile);
                }
            }
            else
            {
                pktStatus = StatoPacchetto.Pacchetto_NACK;
            }
            return comRes;
        }


        public virtual void CrittografaBuffer(ref byte[] data, int ixStart, int nBlocks)
        {
            int ix, nb, j;
            byte[] block = new byte[16];
            byte[] res = new byte[16];

            for (nb = 0, ix = ixStart; nb < nBlocks; ++nb)
            {
                // AES in place, blocco packedData[ix], lungh 16, chiave KEY_MANAGEMENT
                for (j = 0; j < 16; ++j)
                    block[j] = data[ix + j];
                aes.AES128Crypt(KEY_MANAGEMENT, block, ref res);
                for (j = 0; j < 16; ++j)
                    data[ix++] = res[j];
            }
        }

        public void DecrittaBuffer(ref byte[] data, int ixStart, int nBlocks)
        {
            int ix, nb, j;
            byte[] block = new byte[16];
            byte[] res = new byte[16];

            for (nb = 0, ix = ixStart; nb < nBlocks; ++nb)
            {
                // AES in place, blocco packedData[ix], lungh 16, chiave KEY_MANAGEMENT
                for (j = 0; j < 16; ++j)
                    block[j] = data[ix + j];
                aes.AES128Decrypt(KEY_MANAGEMENT, block, ref res);
                for (j = 0; j < 16; ++j)
                    data[ix++] = res[j];
            }
        }

        /// <summary>
        /// Calcola il valore del campo CPA (Codice Protezione Aggiuntivo), applicando
        /// l'algoritmo AES 128 in modo CMAC su un'area di lavoro costituita dai campi
        /// Profi, Funct, Struct, Chan e Dati seguiti da 12 byte spare a 0 per ottene-
        /// re nove blocchi da 16 byte.
        /// Il CPA e' costituito dagli ultimi 4 byte della codifica dell'ultimo blocco.
        /// </summary>
        /// <param name="packetInfo">Contenuto dei campi da utilizzare</param>
        /// <returns>Array di 4 byte contenenti il CPA</returns>
        public virtual byte[] CalcolaCPA(CtrPacket packetInfo)
        {
            auxForCPA work = new auxForCPA();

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

        /// <summary>
        /// Calcola il codice VIS (Verifica Identita' Server) in base al PUK
        /// (sequenza pseudocasuale di byte generata dal Client) e alla KEY
        /// corrispondente al profilo da cui proviene la richiesta
        /// </summary>
        /// <param name="puk">array di 16 byte pseudo casuali</param>
        /// <param name="key">chiave corrisp. al profilo (8 byte)</param>
        /// <returns>VIS calcolato (4 byte)</returns>
        public static byte[] CalcolaVIS(byte[] puk, byte[] key)
        {
            byte[] vis = new byte[4];
            byte[] a = new byte[8];
            int ix;

            for (ix = 0; ix < 8; ++ix)
                a[ix] = (byte)(puk[ix] ^ key[ix]);
            for (ix = 0; ix < 8; ++ix)
                a[ix] = (byte)((puk[ix + 8] + a[ix]) & 0xff);
            for (ix = 0; ix < 8; ++ix)
                a[ix] = (byte)(a[ix] ^ key[ix]);
            for (ix = 0; ix < 4; ++ix)
                vis[ix] = (byte)(a[ix] ^ a[ix + 4]);

            return vis;
        }

        public CommunicationResult mapReceiveError(int nRx)
        {
            LoggerManager.Warn(string.Format("ReceiveUnpack ha ritornato {0}", nRx));
            switch (nRx)
            {
                case -6:
                    LoggerManager.Debug("Timeout scaduto");
                    return CommunicationResult.TimeoutExpired;

                case -5:
                    LoggerManager.Debug("Pacchetto non valido");
                    return CommunicationResult.InvalidPacket;

                case -4:
                    LoggerManager.Debug("Pacchetto non valido");
                    return CommunicationResult.InvalidPacket;

                case -3:
                    LoggerManager.Debug("CPA Errato");
                    return CommunicationResult.WrongCPA;

                case -2:
                    LoggerManager.Debug("CRC Errato");
                    return CommunicationResult.InvalidPacket;

                default:
                    LoggerManager.Debug("Errore generico di ricezione");
                    return CommunicationResult.InvalidPacket;
            }
        }

        //Il caso CTRAckNackCodes.O_S_INCOMP: non è correttissimo in V8 perchè il tale versione assume significato solo per il download.
        //Per l'uso che attualmente faccio di questo metodo (chiamato solo nella traceC) questa cosa non crea problemi, ad ogni modo 
        //ridefinisco il metodo nel protocollo V8 in modo da non considerare il caso O_S_INCOMP
        public virtual bool isATemporaryNack(CTRAckNackCode nackCode)
        {
            bool retVal = false;

            switch (nackCode)
            {
                case CTRAckNackCode.Overflow: //Numero di informazioni richieste superiore al massimo consentito
                //case CTRAckNackCodes.DATA_ERR: //Campo dati errato nel pacchetto ricevuto
                case CTRAckNackCode.OSIncomp: //Incoerenza oggetto struttura
                case CTRAckNackCode.Unavail: //Indisponibilità temporanea
                    retVal = true;
                    break;
            }

            return retVal;
        }

        protected virtual Costruttore? getCostruttoreByIdentificationAnswer(string pdr, byte[] allPA)
        {
            byte ix = 0;
            //asciiOnly(ref byObjsInfo, ix, 12 + 5 + 4 + 6 + 3 + 4);
            string CCODE = System.Text.Encoding.ASCII.GetString(allPA, ix, 12).Replace('\0', ' ').Trim();
            ix += 12;
            string CIA = System.Text.Encoding.ASCII.GetString(allPA, ix, 5).Replace('\0', ' ').Trim();
            ix += 5;
            string CCA = System.Text.Encoding.ASCII.GetString(allPA, ix, 4).Replace('\0', ' ').Trim();
            ix += 4;
            string VF = System.Text.Encoding.ASCII.GetString(allPA, ix, 6).Replace('\0', ' ').Trim();
            ix += 6;
            string CAP = System.Text.Encoding.ASCII.GetString(allPA, ix, 3).Replace('\0', ' ').Trim();
            ix += 3;
            string VS_PRO = System.Text.Encoding.ASCII.GetString(allPA, ix, 4).Replace('\0', ' ').Trim();
            ix += 4;
            byte SYNCT = allPA[ix++];

            LoggerManager.Info("PDR:{0} CCODE:\"{1}\" CIA:\"{2}\" CCA:\"{3}\" VF:\"{4}\" CAP:\"{5}\" VS_PRO:\"{6}\"", pdr, CCODE, CIA, CCA, VF, CAP, VS_PRO);


            //Metto tutte la verifiche nel metodo del CTRBaseProtocol perchè altrimenti dovrei duplicare il codice tra  protocollo SMS e socket
            //al limite potrei fare unna classe base per ogni versione (ad es. CTRV8BaseProtocol in cui mettere questo metodo, ed eventuali altre 
            //cose a comune, da cui derivano tutti i protocolli CTRV8.

            Costruttore? foundConstructor = CTRCostruttoreFinder.getCostruttore(CIA, CCA);
            LoggerManager.Info("Costruttore = {0}", foundConstructor);
            return foundConstructor;
        }
    }
}
