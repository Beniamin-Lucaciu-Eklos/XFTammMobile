using System;
using TammMobile.Comm.Ctr.HAL.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TammMobile.Comm.Ctr.HAL.Protocols
{
    // ----- Function Codes -----

    public enum CTRFunction
    {
        FIgnore = '\0',
        AppAck = 'K',
        AppNack = 'N',
        Identif = 'I',
        IdentAnsw = 'J',
        Autenth = 'H',
        AutenthAnsw = 'Y',
        Query = 'Q',
        Answer = 'A',
        Voluntary = 'V',
        VoluntCnf = 'G',
        Execute = 'F',
        Write = 'W',
        EndSess = 'E',

        //V8
        AppAckV8 = 0x2B,
        AppNackV8 = 0x2D,
        IdentifV8 = 0x28,
        IdentAnswV8 = 0x29,
        VoluntaryV8 = 0x3B,
        ExecuteV8 = 0x26,
        WriteV8 = 0x2F,
        EndSessV8 = 0x25,
        QueryV8 = 0x3f,
        AnswerV8 = 0x21,
        DownloadV8 = '$',
    }
    // ----- Structure Codes -----

    public enum CTRStruct
    {
        SIgnore = '\0',
        Identif = 0x30,
        Authent = 0x31,
        TableDE0 = 0x32,
        TableDEC = 0x33,
        TableDECF = 0x34,
        TableDECF1 = 0x35,
        TableDECF2 = 0x36,
        Register = 0x50,
        Array = 0x51,
        Trace = 0x52,
        TraceC = 0x53,
        Optional = 0x54,
        Trama = 0x55,
        ArrayEV = 0x56,
        None = 0
    }

    // ----- ACK/NACK -----

    public enum CTRAckNackCode
    {
        Ack = 0x30,         // Ack generico
        Nack = 0x40,        // Nack generico
        AccDen = 0x41,     // Accesso negato (password errata)
        FNotImpl = 0x42,  // Funzione non implementata
        WrError = 0x43,    // Scrittura su oggetto/attrib. non supportato
        SNotImpl = 0x44,  // Struttura dati non implementata
        Overflow = 0x45,    // Troppi dati in risposta ad una query
        DataErr = 0x46,    // Errore in un campo dati del comando ricevuto
        FNotAll = 0x47,   // Funzione richiesta non ammessa
        OSIncomp = 0x48,  // Struttura e oggetto richiesti non compatibili
        Unavail = 0x49,     // Client momentanemente non disponibile
        WrFail = 0x4A,     // Scrittura fallita (errore di sessione)
        ExFail = 0x4B,     // La funzione Execute richiesta non puo' essere eseguita
        CpaErr = 0x4C,     // Codice CPA errato (cifratura errata)
        DwlFail = 0x4D,    // Download non riuscito
        WrExpired = 0x4E,  // Write rifiutata perche' scaduta
        ExExpired = 0x4F,  // Execute rifiutata perche' scaduta
        Mainten = 0x50      // Write/Exec rifiutata perche' in manutenzione
    }

    //Modifica per serializzazione con COMPACT FRAMEWORK
    public class GeneralPacket
    {
        //Il buffer di dati
        private byte[] data;

        //Costruttori
        public GeneralPacket(int arrayLength)
        {
            data = new byte[arrayLength];
        }

        public GeneralPacket(int arrayLength, byte[] byteArray)
        {
            //data = new byte[arrayLength];
            //if (byteArray.Length == data.Length)
            //{
            //    Array.Copy(byteArray, data, byteArray.Length);
            //}
            //else
            //{
            //    throw( new Exception("Impossibile creare la struct: array di dimensioni diverse"));
            //}


            if (arrayLength == byteArray.Length)
            {
                data = new byte[arrayLength];
                Array.Copy(byteArray, data, byteArray.Length);
            }
            else
            {
                throw (new Exception("Impossibile creare la struct: array di dimensioni diverse: " + byteArray.Length + " e non " + arrayLength));
                //Forse e' il caso di lanciare questa?
                //throw new IndexOutOfRangeException();
            }
        }


        //Funzioni di get e di set di un singolo byte
        protected byte getByte(int indexInDataArray)
        {
            return data[indexInDataArray];
        }

        protected void setByte(byte value, int indexInDataArray)
        {
            data[indexInDataArray] = value;
        }

        //Funzioni di get e set di un ushort
        protected ushort getUshort(int indexInDataArray)
        {
            return BitConverter.ToUInt16(data, indexInDataArray);
        }

        protected void setUshort(ushort value, int indexInDataArray)
        {
            byte[] ushortByteArray = BitConverter.GetBytes(value);
            Array.Copy(ushortByteArray, 0, data, indexInDataArray, 2);
        }

        //Funzioni di get e set di un uint
        protected uint getUint(int indexInDataArray)
        {
            return BitConverter.ToUInt32(data, indexInDataArray);
        }

        protected void setUint(uint value, int indexInDataArray)
        {
            byte[] uintByteArray = BitConverter.GetBytes(value);
            Array.Copy(uintByteArray, 0, data, indexInDataArray, 4);
        }

        //Funzioni di get e set di array di bytes
        protected byte[] getByteArray(int indexInDataArray, int length)
        {
            byte[] byteArray = new byte[length];
            Array.Copy(data, indexInDataArray, byteArray, 0, length);
            return byteArray;
        }


        protected void setByteArray(byte[] value, int indexInDataArray, int length)
        {
            Array.Copy(value, 0, data, indexInDataArray, length);
        }

        protected ushort[] getUshortArray(int indexInDataArray, int ushortArrayLength)
        {
            ushort[] ushortArray = new ushort[ushortArrayLength];
            for (int i = 0; i < ushortArrayLength; i++)
            {
                ushortArray[i] = BitConverter.ToUInt16(data, indexInDataArray + i * 2);
            }
            return ushortArray;
        }

        protected void setUshortArray(ushort[] value, int indexInDataArray, int ushortArrayLength)
        {
            byte[] ushortByteArray;
            for (int i = 0; i < ushortArrayLength; i++)
            {
                ushortByteArray = BitConverter.GetBytes(value[i]);
                Array.Copy(ushortByteArray, 0, data, indexInDataArray + i * 2, 2);
            }
        }

        //protected ushort getUshortInArray(int indexInDataArray, int indexInUshortarray)
        //{
        //    return BitConverter.ToUInt16(data, indexInDataArray + indexInUshortarray*2);
        //}

        protected void setUshortInArray(ushort value, int indexInDataArray, int indexInUshortarray)
        {
            //System.Console.WriteLine("inserisco ushort " + indexInUshortarray + "-esimo: value = " + value);
            byte[] ushortByteArray = BitConverter.GetBytes(value);
            Array.Copy(ushortByteArray, 0, data, indexInDataArray + indexInUshortarray * 2, 2);
        }


        //Funzioni di utilita'
        public int sizeOf()
        {
            return data.Length;
        }

        public void byteArrayToStruct(byte[] byteArray)
        {
            if (byteArray.Length == data.Length)
            {
                Array.Copy(byteArray, data, byteArray.Length);
            }
            else
            {
                throw (new Exception("Impossibile creare la struct: array di dimensioni diverse"));
                //Forse e' il caso di lanciare questa?
                //throw new IndexOutOfRangeException();
            }
        }

        public byte[] structToByteArray()
        {
            byte[] byteArray = new byte[data.Length];
            Array.Copy(data, byteArray, data.Length);
            return byteArray;
        }
    }


    public class CTRAckNackData : GeneralPacket
    {

        public CTRAckNackData()
            : base(128)
        {
        }

        public byte byAckNackCode { get { return getByte(0); } set { setByte(value, 0); } }
        public byte byFncCode { get { return getByte(1); } set { setByte(value, 1); } }

    }


    public class CTRV2AckNackData : GeneralPacket
    {

        public CTRV2AckNackData()
            : base(130)
        {
        }

        public byte byAckCode { get { return getByte(0); } set { setByte(value, 0); } }
        public byte byFncCode { get { return getByte(1); } set { setByte(value, 1); } }
    }

    // Classe con le informazioni di istanziazione di un pacchetto Ack
    public class CTRAckPacket : CtrPacket
    {
        public CTRAckPacket(uint address, byte byProfi, byte byChan, byte[] ackData)
        {
            this.address = address;
            this.byProfi = byProfi;
            this.byChan = byChan;
            this.byFunct = (byte)(CTRFunction.AppAck);
            this.byStruct = (byte)(CTRStruct.None);
            this.packetData = ackData;
        }
    }

    // Classe con le informazioni di istanziazione di un pacchetto Nack
    public class CTRNackPacket : CtrPacket
    {
        public CTRNackPacket(uint address, byte byProfi, byte byChan, byte[] nackData)
        {
            this.address = address;
            this.byProfi = byProfi;
            this.byChan = byChan;
            this.byFunct = (byte)(CTRFunction.AppNack);
            this.byStruct = (byte)(CTRStruct.None);
            this.packetData = nackData;
        }
    }

    // ----- Identification / Identification Answer -----

    public enum CTRSACTermFlag
    {
        Undef = 0,          // Non definito
        SAC = 0x01,         // SAC
        Term = 0x02         // Terminale
    }

    public class CTRIdentifData : GeneralPacket
    {

        public CTRIdentifData()
            : base(128)
        {
        }

        public byte[] byPUK_S { /* get { return getByteArray(0, 16); } */ set { setByteArray(value, 0, 16); } }

        public byte bySACTerm { get { return getByte(16); } set { setByte(value, 16); } }

        public ushort wSTId { get { return getUshort(17); } set { setUshort(value, 17); } }

        //Non ho messo la proprieta' relativa all'array di 109 bytes
        //public byte[] byReserved
    }


    public class CTRV2IdentifData : GeneralPacket// campo dati funzione Identification (Vers. 8)
    {

        public CTRV2IdentifData()
            : base(130)
        {
        }

        public byte[] byPUK_S { /* get { return getByteArray(0, 16); } */ set { setByteArray(value, 0, 16); } }
        // 8 byte pseudocasuali

        public byte byProfilo { get { return getByte(16); } set { setByte(value, 16); } }  // Profilo (bit 0-3: profilo, 4-7: operator id)

        //Non metto la property reserved perche' non serve
    }


    public class CTRV8IdentifData : GeneralPacket// campo dati funzione Identification (Vers. 8)
    {

        public CTRV8IdentifData()
            : base(128)
        {
        }


        //Aggiunto per il Sac simulator
        public CTRV8IdentifData(byte[] byteArray)
            : base(128, byteArray)
        {
        }

        //Aggiunta la get per il Sac simulator
        //public byte[] byPUK_S { /* get { return getByteArray(0, 8); } */  set { setByteArray(value, 0, 8); } } // 8 byte pseudocasuali
        public byte[] byPUK_S { get { return getByteArray(0, 8); } set { setByteArray(value, 0, 8); } } // 8 byte pseudocasuali

        public byte bySACTerm { get { return getByte(8); } set { setByte(value, 8); } }           // 0 = non definito; 1= Client remoto; 2 = Terminale

        public ushort wSTId { get { return getUshort(9); } set { setUshort(value, 9); } }        //Identificativo del Client remoto o del Terminale (=0 non esplicitato)

        //public byte[] byReserved { /* get { return getByteArray(11, 117); } */ set { setByteArray(value, 11, 117); } }  // 31 byte riservati + 86 liberi
    }


    public class CTRIdentifAnsw : GeneralPacket// campo dati funzione Identification (Vers. 8)
    {

        public CTRIdentifAnsw()
            : base(128)
        {
        }

        public CTRIdentifAnsw(byte[] byteArray)
            : base(128, byteArray)
        {
        }

        public byte[] byPDR { /* get { return getByteArray(0, 7); } */ set { setByteArray(value, 0, 7); } }
        public byte[] byParams { /* get { return getByteArray(7, 35); } */ set { setByteArray(value, 7, 35); } }

        public byte byNCG { get { return getByte(42); } set { setByte(value, 42); } }
        public byte byEmSize2 { get { return getByte(43); } set { setByte(value, 43); } }
        public byte byEmSize1 { get { return getByte(44); } set { setByte(value, 44); } }
        public byte byEmSize0 { get { return getByte(45); } set { setByte(value, 45); } }

        public byte[] byVIS { /* get { return getByteArray(46, 4); } */ set { setByteArray(value, 46, 4); } }
        public byte[] byDatiCont { /* get { return getByteArray(50, 20); } */ set { setByteArray(value, 50, 20); } }

        public ushort wNEM { get { return getUshort(60); } set { setUshort(value, 60); } }
        public ushort wNEA { get { return getUshort(62); } set { setUshort(value, 62); } }

        public byte byNET { get { return getByte(63); } set { setByte(value, 63); } }
        public byte bySD { get { return getByte(64); } set { setByte(value, 64); } }

        //Non metto la propieta' public byte[] bySpare;      // 10 byte riservati + 42 liberi

        public byte[] getByPDRCopy()
        {
            return getByteArray(0, 7);
        }

        public byte[] getParamsCopy()
        {
            return getByteArray(7, 35);
        }

        public byte getByVISAtIndex(int index)
        {
            return getByte(46 + index);
        }
    }


    public class CTRV2IdentifAnsw : GeneralPacket// campo dati funzione Identification (Vers. 8)
    {

        public CTRV2IdentifAnsw()
            : base(130)
        {
        }

        public CTRV2IdentifAnsw(byte[] byteArray)
            : base(130, byteArray)
        {
        }

        public byte[] byPDR { get { return getByteArray(0, 7); } set { setByteArray(value, 0, 7); } }
        public byte[] byParams { get { return getByteArray(7, 35); } set { setByteArray(value, 7, 35); } }

        public byte byNCG { get { return getByte(42); } set { setByte(value, 42); } }
        public byte byEmSize2 { get { return getByte(43); } set { setByte(value, 43); } }
        public byte byEmSize1 { get { return getByte(44); } set { setByte(value, 44); } }
        public byte byEmSize0 { get { return getByte(45); } set { setByte(value, 45); } }

        public byte[] byPUK_S { get { return getByteArray(46, 16); } set { setByteArray(value, 46, 16); } }
        public byte[] byMAC { get { return getByteArray(62, 4); } set { setByteArray(value, 62, 4); } }
        public byte[] byDatiCont { get { return getByteArray(66, 23); } set { setByteArray(value, 66, 23); } }

        //Non metto la propieta' public byte[] bySpare;

        public byte[] getByPDRCopy()
        {
            return getByteArray(0, 7);
        }

        public byte[] getParamsCopy()
        {
            return getByteArray(7, 35);
        }

        public byte[] getByPUKSCopy()
        {
            return getByteArray(46, 16);
        }

        public byte[] getMatricolaCopy()
        {
            return getByteArray(73, 16);
        }

        public byte getByMACAtIndex(int index)
        {
            return getByte(62 + index);
        }
    }


    public class CTRV8IdentifAnsw : GeneralPacket// campo dati funzione Identification (Vers. 8)
    {

        public CTRV8IdentifAnsw()
            : base(128)
        {
        }

        public CTRV8IdentifAnsw(byte[] byteArray)
            : base(128, byteArray)
        {
        }

        //Aggiunto tutti per il Sac simulator
        public byte[] byPDR { /*get { return getByteArray(0, 7); }*/ set { setByteArray(value, 0, 7); } }
        public byte[] byParams { /*get { return getByteArray(7, 35); }*/ set { setByteArray(value, 7, 35); } }

        public byte byNCG { get { return getByte(42); } set { setByte(value, 42); } }
        //public byte byEmSize2 { get { return getByte(43); } set { setByte(value, 43); } }
        //public byte byEmSize1 { get { return getByte(44); } set { setByte(value, 44); } }
        //public byte byEmSize0 { get { return getByte(45); } set { setByte(value, 45); } }

        //public byte[] byDatiCont { /*get { return getByteArray(46, 20); }*/ set { setByteArray(value, 46, 20); } }

        //public ushort wNEM { get { return getUshort(66); } set { setUshort(value, 66); } }
        //public ushort wNEA { get { return getUshort(68); } set { setUshort(value, 68); } }

        //public byte byNET { get { return getByte(70); } set { setByte(value, 70); } }
        //public byte bySD { get { return getByte(71); } set { setByte(value, 71); } }

        public byte[] puk { /* get { return getByteArray(72, 8); } */ set { setByteArray(value, 72, 8); } }
        //public byte[] idPT { /* get { return getByteArray(80, 9); } */ set { setByteArray(value, 80, 9); } }
        //public byte[] idSFTW { /* get { return getByteArray(89, 11); } */ set { setByteArray(value, 89, 11); } }

        //non metto la propertie Riservati
        //non metto la propertie Liberi

        public byte[] getByPDRCopy()
        {
            return getByteArray(0, 7);
        }

        public byte[] getParamsCopy()
        {
            return getByteArray(7, 35);
        }

        public byte[] getMatricolaCopy()
        {
            return getByteArray(53, 13);
        }

        public byte[] getPukCopy()
        {
            return getByteArray(72, 8);
        }
    }


    // Classe con le informazioni di istanziazione di un pacchetto Identification
    public class CTRIdentifPacket : CtrPacket
    {
        public CTRIdentifPacket(uint address, byte byProfi, byte[] idData)
        {
            this.address = address;
            this.byProfi = byProfi;
            this.byChan = 0;
            this.byFunct = (byte)(CTRFunction.Identif);
            this.byStruct = (byte)(CTRStruct.Identif);
            this.packetData = idData;
        }
    }


    public class CTRV2AuthentData : GeneralPacket
    {
        public CTRV2AuthentData()
            : base(130)
        {
        }

        public byte[] byMAC { /* get { return getByteArray(0, 4); }*/ set { setByteArray(value, 0, 4); } }

        public byte byProfilo { get { return getByte(4); } set { setByte(value, 4); } }  // Profilo (bit 0-3: profilo, 4-7: operator id)

        //Non ho messo la proprieta' relativa all'array di 109 bytes
        //public byte[] byReserved
    }


    public class CTRV2AuthentAnsw : GeneralPacket
    {
        public CTRV2AuthentAnsw()
            : base(130)
        {
        }

        public CTRV2AuthentAnsw(byte[] byteArray)
            : base(130, byteArray)
        {
        }

        public byte[] byPDR { get { return getByteArray(0, 6); } set { setByteArray(value, 0, 6); } }
        public byte[] byDataOraS { get { return getByteArray(7, 9); } set { setByteArray(value, 7, 9); } }

        public byte byOLAbil { get { return getByte(16); } set { setByte(value, 16); } }
        public byte byOLMeseStart { get { return getByte(17); } set { setByte(value, 17); } }
        public byte byOLGiorStart { get { return getByte(18); } set { setByte(value, 18); } }
        public byte byOLMeseEnd { get { return getByte(19); } set { setByte(value, 19); } }
        public byte byOLGiorEnd { get { return getByte(20); } set { setByte(value, 20); } }

        public ushort wShift { get { return getUshort(21); } set { setUshort(value, 21); } }

        public uint dwDiagn { get { return getUint(23); } set { setUint(value, 23); } }

        public byte byOFG { get { return getByte(27); } set { setByte(value, 27); } }

        public ushort wNEM { get { return getUshort(28); } set { setUshort(value, 28); } }

        public byte byStD { get { return getByte(30); } set { setByte(value, 30); } }
        public byte byNCG { get { return getByte(31); } set { setByte(value, 31); } }
        public byte byEmSize2 { get { return getByte(32); } set { setByte(value, 32); } }
        public byte byEmSize1 { get { return getByte(33); } set { setByte(value, 33); } }
        public byte byEmSize0 { get { return getByte(34); } set { setByte(value, 34); } }

        public byte[] byID_PT { /*get { return getByteArray(35, 9); }*/  set { setByteArray(value, 35, 9); } }
        public byte[] byID_SFTW { /*get { return getByteArray(44, 11); }*/  set { setByteArray(value, 44, 11); } }
        public byte[] bySpare { /*get { return getByteArray(55, 11); }*/  set { setByteArray(value, 55, 75); } }
    }

    // Classe con le informazioni di istanziazione di un pacchetto Authentication
    public class CTRAuthentPacket : CtrPacket
    {
        public CTRAuthentPacket(uint address, byte[] idData)
        {
            this.address = address;
            this.byChan = 0;
            this.byFunct = (byte)(CTRFunction.Autenth);
            this.byStruct = (byte)(CTRStruct.Authent);
            this.packetData = idData;
        }
    }

    // ----- End of Session -----

    // Classe con le informazioni di istanziazione di un pacchetto End Of Session
    public class CTREosPacket : CtrPacket
    {
        public CTREosPacket(uint address, byte byProfi)
        {
            this.address = address;
            this.byProfi = byProfi;
            this.byChan = 0;
            this.byFunct = (byte)(CTRFunction.EndSess);
            this.byStruct = (byte)(CTRStruct.None);
            this.packetData = new byte[128];
        }
    }

    public class CTRV2EosPacket : CtrPacket
    {
        public CTRV2EosPacket(uint address, byte byProfi)
        {
            this.address = address;
            this.byProfi = byProfi;
            this.byChan = 0;
            this.byFunct = (byte)(CTRFunction.EndSess);
            this.byStruct = (byte)(CTRStruct.None);
            this.packetData = new byte[130];
        }
    }

    //public class CTRV8EosPacket : CtrPacket
    //{
    //    public CTRV8EosPacket(uint address, byte byProfi)
    //    {
    //        this.address = address;
    //        this.byProfi = byProfi;
    //        this.byChan = 0;
    //        this.byFunct = (byte)(CTRFunctions.END_SESS_V8);
    //        this.byStruct = (byte)(CTRStructs.NONE);
    //        this.packetData = new byte[128];
    //    }
    //}

    // ----- Query / Answer -----

    public enum CTRTypeAttr
    {
        Invalid = 0,        // Non valido
        Qlf = 0x01,         // Qualificatore
        Val = 0x02,         // Valore
        Acc = 0x04,         // Descrittore accessi
        Def = 0x08          // Valore di default
    }

    public enum CTRTrPeriod
    {
        Undef = 0,          // Non definito
        Quarto = 1,         // 15 minuti
        Ora = 2,            // 1 ora
        Giorno = 3,         // 1 giorno
        Mese = 4,           // 1 mese
        Anno = 5            // 1 anno
    }


    public class CTRQ_RegisterData : GeneralPacket
    {
        public CTRQ_RegisterData()
            : base(128)
        {
        }

        //Aggiunto per il Sac simulator
        public CTRQ_RegisterData(byte[] byteArray)
            : base(128, byteArray)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { setByteArray(value, 0, 6); } }
        // 6 byte password utente/profilo correnti

        public byte byNObjs { get { return getByte(6); } set { setByte(value, 6); } } // numero oggetti da leggere
        public byte byTypeAttr { get { return getByte(7); } set { setByte(value, 7); } }  // attributi da leggere (costanti CTRTypeAttr Or-ed)

        //public ushort[] wIdObj { /* get{ return getUshortArray(8, 60); } */ set { setUshortArray(value, 8, 60); } }

        public ushort[] getWIdObjCopy()
        {
            return getUshortArray(8, 60);
        }

        public void setWIdObjElementAtIndex(ushort value, int indexInWIdObjArray)
        {
            setUshortInArray(value, 8, indexInWIdObjArray);
        }
        // 60 word con gli id degli obj da leggere
    }


    public class CTRV2Q_RegisterData : GeneralPacket
    {
        public CTRV2Q_RegisterData()
            : base(130)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { setByteArray(value, 0, 6); } }

        public byte byNObjs { get { return getByte(6); } set { setByte(value, 6); } } // numero oggetti da leggere
        public byte byTypeAttr { get { return getByte(7); } set { setByte(value, 7); } }  // attributi da leggere (costanti CTRTypeAttr Or-ed)

        //public ushort[] wIdObj { /* get{ return getUshortArray(8, 60); } */ set { setUshortArray(value, 8, 60); } }

        //public ushort[] getWIdObjArray()
        //{
        //    return getUshortArray(8, 60);
        //}

        public void setWIdObjElementAtIndex(ushort value, int indexInWIdObjArray)
        {
            setUshortInArray(value, 8, indexInWIdObjArray);
        }
    }


    public class CTRQ_RegAnsw : GeneralPacket
    {
        public CTRQ_RegAnsw()
            : base(128)
        {
        }

        public CTRQ_RegAnsw(byte[] byteArray)
            : base(128, byteArray)
        {
        }

        public byte byNObjs { get { return getByte(0); } set { setByte(value, 0); } } // numero oggetti da leggere
        public byte byTypeAttr { get { return getByte(1); } set { setByte(value, 1); } }  // attributi da leggere (costanti CTRTypeAttr Or-ed)
        public byte[] byObjsInfo { /* get { return getByteArray(2, 126); } */ set { setByteArray(value, 2, 126); } }

        public byte[] getByObjsInfoCopy()
        {
            return getByteArray(2, 126);
        }
    }

    public class CTRV2Q_RegAnsw : GeneralPacket
    {
        public CTRV2Q_RegAnsw()
            : base(130)
        {
        }

        public CTRV2Q_RegAnsw(byte[] byteArray)
            : base(130, byteArray)
        {
        }

        public byte byNObjs { get { return getByte(0); } set { setByte(value, 0); } } // numero oggetti da leggere
        public byte byTypeAttr { get { return getByte(1); } set { setByte(value, 1); } }  // attributi da leggere (costanti CTRTypeAttr Or-ed)
        //public byte[] byObjsInfo { /* get { return getByteArray(2, 128); } */ set { setByteArray(value, 2, 128); } }

        public byte[] getByObjsInfoCopy()
        {
            return getByteArray(2, 128);
        }
    }

    // Classe con le informazioni di istanziazione di un pacchetto Query Register
    public class CTRQ_RegisterPacket : CtrPacket
    {
        public CTRQ_RegisterPacket(uint address, byte byProfi, byte byChan, byte[] query_data)
        {
            this.address = address;
            this.byProfi = byProfi;
            this.byChan = byChan;
            this.byFunct = (byte)(CTRFunction.Query);
            this.byStruct = (byte)(CTRStruct.Register);
            this.packetData = query_data;
        }
    }

    //public class CTRV8Q_RegisterPacket : CtrPacket
    //{
    //    public CTRV8Q_RegisterPacket(uint address, byte byProfi, byte byChan, byte[] query_data)
    //    {
    //        this.address = address;
    //        this.byProfi = byProfi;
    //        this.byChan = byChan;
    //        this.byFunct = (byte)(CTRFunctions.QUERY_V8);
    //        this.byStruct = (byte)(CTRStructs.REGISTER);
    //        this.packetData = query_data;
    //    }
    //}


    public class CTRV2Q_ArrayData : GeneralPacket
    {
        public CTRV2Q_ArrayData()
            : base(130)
        {
        }

        public CTRV2Q_ArrayData(byte[] byteArray)
            : base(130, byteArray)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { setByteArray(value, 0, 6); } }

        public ushort wIdObj { get { return getUshort(6); } set { setUshort(value, 6); } }
        public ushort wIndexQ { get { return getUshort(8); } set { setUshort(value, 8); } }

        public byte byCountQ { get { return getByte(10); } set { setByte(value, 10); } }

        //public byte[] reserved { /* get { return getByteArray(11, 119); } */ set { setByteArray(value, 11, 119); } }
    }

    public class CTRQV2_ArrayAnsw : GeneralPacket
    {
        public CTRQV2_ArrayAnsw()
            : base(130)
        {
        }

        public CTRQV2_ArrayAnsw(byte[] byteArray)
            : base(130, byteArray)
        {
        }

        public ushort wIdObj { get { return getUshort(0); } set { setUshort(value, 0); } }
        public ushort wIndexA { get { return getUshort(2); } set { setUshort(value, 2); } }

        public byte byCountA { get { return getByte(4); } set { setByte(value, 4); } }

        public ushort wCoda { get { return getUshort(5); } set { setUshort(value, 5); } }

        //public byte[] byObjsInfo { /* get { return getByteArray(7, 123); } */ set { setByteArray(value, 7, 123); } }

        public byte[] getByObjsInfoCopy()
        {
            return getByteArray(7, 123);
        }
    }


    public class CTRQ_ArrayAnsw : GeneralPacket
    {
        public CTRQ_ArrayAnsw()
            : base(128)
        {
        }

        public CTRQ_ArrayAnsw(byte[] byteArray)
            : base(128, byteArray)
        {
        }

        public ushort wIdObj { get { return getUshort(0); } set { setUshort(value, 0); } }
        public ushort wIndexA { get { return getUshort(2); } set { setUshort(value, 2); } }

        public byte byCountA { get { return getByte(4); } set { setByte(value, 4); } }

        public ushort wCoda { get { return getUshort(5); } set { setUshort(value, 5); } }

        //public byte[] byObjsInfo { /* get { return getByteArray(7, 121); } */ set { setByteArray(value, 7, 121); } }

        public byte[] getByObjsInfoCopy()
        {
            return getByteArray(7, 121);
        }
    }

    // Classe con le informazioni di istanziazione di un pacchetto Query Array
    public class CTRQ_ArrayPacket : CtrPacket
    {
        public CTRQ_ArrayPacket(uint address, byte byProfi, byte byChan, byte[] query_data)
        {
            this.address = address;
            this.byProfi = byProfi;
            this.byChan = byChan;
            this.byFunct = (byte)(CTRFunction.Query);
            this.byStruct = (byte)(CTRStruct.Array);
            this.packetData = query_data;
        }
    }

    //public class CTRV8Q_ArrayPacket : CtrPacket
    //{
    //    public CTRV8Q_ArrayPacket(uint address, byte byProfi, byte byChan, byte[] query_data)
    //    {
    //        this.address = address;
    //        this.byProfi = byProfi;
    //        this.byChan = byChan;
    //        this.byFunct = (byte)(CTRFunctions.QUERY_V8);
    //        this.byStruct = (byte)(CTRStructs.ARRAY);
    //        this.packetData = query_data;
    //    }
    //}

    // Classe con le informazioni di istanziazione di un pacchetto Query Array EV
    public class CTRQ_ArrayEventiPacket : CtrPacket
    {
        public CTRQ_ArrayEventiPacket(uint address, byte byProfi, byte byChan, byte[] query_data)
        {
            this.address = address;
            this.byProfi = byProfi;
            this.byChan = byChan;
            this.byFunct = (byte)(CTRFunction.Query);
            this.byStruct = (byte)(CTRStruct.ArrayEV);
            this.packetData = query_data;
        }
    }

    //public class CTRV8Q_ArrayEventPacket : CtrPacket
    //{
    //    public CTRV8Q_ArrayEventPacket(uint address, byte byProfi, byte byChan, byte[] query_data)
    //    {
    //        this.address = address;
    //        this.byProfi = byProfi;
    //        this.byChan = byChan;
    //        this.byFunct = (byte)(CTRFunctions.QUERY_V8);
    //        this.byStruct = (byte)(CTRStructs.ARRAY_EV);
    //        this.packetData = query_data;
    //    }
    //}



    //Modifica per serializzazione con COMPACT FRAMEWORK
    public class CTRQ_TraceData : GeneralPacket
    {

        public CTRQ_TraceData()
            : base(128)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { setByteArray(value, 0, 6); } }

        public ushort wIdObj { get { return getUshort(6); } set { setUshort(value, 6); } }

        public byte byPeriod { get { return getByte(8); } set { setByte(value, 8); } }       // periodicita' del Trace (CTRTrPeriod)
        public byte byDataStartA { get { return getByte(9); } set { setByte(value, 9); } }   // data inizio (anno)
        public byte byDataStartM { get { return getByte(10); } set { setByte(value, 10); } }   // data inizio (mese)
        public byte byDataStartG { get { return getByte(11); } set { setByte(value, 11); } }   // data inizio (giorno)
        public byte byDataStartHQ { get { return getByte(12); } set { setByte(value, 12); } } // data inizio (ora o quarto)
        public byte byCountQ { get { return getByte(13); } set { setByte(value, 13); } }       // numero di elementi richiesti

        //public byte[] reserved { /* get { return getByteArray(14, 114); } */ set { setByteArray(value, 14, 114); } } // 114 byte riservati (a 0)
    }


    //L'unica differenza tra questo e CTRV_TraceData e' che qui ci sono 2 bytes in piu' nel campo reserved
    public class CTRV2Q_TraceData : GeneralPacket
    {
        public CTRV2Q_TraceData()
            : base(130)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { setByteArray(value, 0, 6); } }

        public ushort wIdObj { get { return getUshort(6); } set { setUshort(value, 6); } }

        public byte byPeriod { get { return getByte(8); } set { setByte(value, 8); } }       // periodicita' del Trace (CTRTrPeriod)
        public byte byDataStartA { get { return getByte(9); } set { setByte(value, 9); } }   // data inizio (anno)
        public byte byDataStartM { get { return getByte(10); } set { setByte(value, 10); } }   // data inizio (mese)
        public byte byDataStartG { get { return getByte(11); } set { setByte(value, 11); } }   // data inizio (giorno)
        public byte byDataStartHQ { get { return getByte(12); } set { setByte(value, 12); } } // data inizio (ora o quarto)
        public byte byCountQ { get { return getByte(13); } set { setByte(value, 13); } }       // numero di elementi richiesti

        //public byte[] reserved { /* get { return getByteArray(14, 114); } */ set { setByteArray(value, 14, 114); } } // 114 byte riservati (a 0)
    }


    public class CTRQ_TraceAnsw : GeneralPacket
    {
        public CTRQ_TraceAnsw()
            : base(128)
        {
        }

        public CTRQ_TraceAnsw(byte[] byteArray)
            : base(128, byteArray)
        {
        }

        public ushort wIdObj { get { return getUshort(0); } set { setUshort(value, 0); } }

        public byte byPeriod { get { return getByte(2); } set { setByte(value, 2); } }
        public byte byDataStartA { get { return getByte(3); } set { setByte(value, 3); } }
        public byte byDataStartM { get { return getByte(4); } set { setByte(value, 4); } }
        public byte byDataStartG { get { return getByte(5); } set { setByte(value, 5); } }
        public byte byDataStartHQ { get { return getByte(6); } set { setByte(value, 6); } }
        public byte byNRecords { get { return getByte(7); } set { setByte(value, 7); } }

        //public byte[] byObjsInfo { /* get { return getByteArray(08, 120); } */ set { setByteArray(value, 08, 120); } }

        public byte[] getByObjsInfoCopy()
        {
            return getByteArray(8, 120);
        }
    }

    //Differisce da CTRQ_TraceAnsw solo per il fatto che l'ultimo campo ga 2 bytes in piu'
    public class CTRV2Q_TraceAnsw : GeneralPacket
    {
        public CTRV2Q_TraceAnsw()
            : base(130)
        {
        }

        public CTRV2Q_TraceAnsw(byte[] byteArray)
            : base(130, byteArray)
        {
        }

        public ushort wIdObj { get { return getUshort(0); } set { setUshort(value, 0); } }

        public byte byPeriod { get { return getByte(2); } set { setByte(value, 2); } }
        public byte byDataStartA { get { return getByte(3); } set { setByte(value, 3); } }
        public byte byDataStartM { get { return getByte(4); } set { setByte(value, 4); } }
        public byte byDataStartG { get { return getByte(5); } set { setByte(value, 5); } }
        public byte byDataStartHQ { get { return getByte(6); } set { setByte(value, 6); } }
        public byte byNRecords { get { return getByte(7); } set { setByte(value, 7); } }

        //public byte[] byObjsInfo { /* get { return getByteArray(08, 122); } */ set { setByteArray(value, 08, 122); } }

        public byte[] getByObjsInfoCopy()
        {
            return getByteArray(8, 122);
        }
    }

    // Classe con le informazioni di istanziazione di un pacchetto Query Trace
    public class CTRQ_TracePacket : CtrPacket
    {
        public CTRQ_TracePacket(uint address, byte byProfi, byte byChan, byte[] query_data)
        {
            this.address = address;
            this.byProfi = byProfi;
            this.byChan = byChan;
            this.byFunct = (byte)(CTRFunction.Query);
            this.byStruct = (byte)(CTRStruct.Trace);
            this.packetData = query_data;
        }
    }

    //public class CTRV8Q_TracePacket : CtrPacket
    //{
    //    public CTRV8Q_TracePacket(uint address, byte byProfi, byte byChan, byte[] query_data)
    //    {
    //        this.address = address;
    //        this.byProfi = byProfi;
    //        this.byChan = byChan;
    //        this.byFunct = (byte)(CTRFunctions.QUERY_V8);
    //        this.byStruct = (byte)(CTRStructs.TRACE);
    //        this.packetData = query_data;
    //    }
    //}

    public class CTRQ_TraceCData : GeneralPacket
    {
        public CTRQ_TraceCData()
            : base(128)
        {
        }

        //Aggiunto per il Sac simulator
        public CTRQ_TraceCData(byte[] byteArray)
            : base(128, byteArray)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { setByteArray(value, 0, 6); } }

        public ushort wIdObj { get { return getUshort(6); } set { setUshort(value, 6); } }

        public byte byPeriod { get { return getByte(8); } set { setByte(value, 8); } }       // periodicita' del Trace (CTRTrPeriod)
        public byte byDataRifA { get { return getByte(9); } set { setByte(value, 9); } }   // data inizio (anno)
        public byte byDataRifM { get { return getByte(10); } set { setByte(value, 10); } }   // data inizio (mese)
        public byte byDataRifG { get { return getByte(11); } set { setByte(value, 11); } }   // data inizio (giorno)

        //public byte[] reserved { /* get { return getByteArray(12, 116); } */ set { setByteArray(value, 12, 116); } } // 116 byte riservati (a 0)
    }


    public class CTRV2Q_TraceCData : GeneralPacket
    {
        public CTRV2Q_TraceCData()
            : base(130)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { setByteArray(value, 0, 6); } }

        public ushort wIdObj { get { return getUshort(6); } set { setUshort(value, 6); } }

        public byte byDataRifA { get { return getByte(8); } set { setByte(value, 8); } }   // data inizio (anno)
        public byte byDataRifM { get { return getByte(9); } set { setByte(value, 9); } }   // data inizio (mese)
        public byte byDataRifG { get { return getByte(10); } set { setByte(value, 10); } }   // data inizio (giorno)

        //public byte[] reserved { /* get { return getByteArray(11, 119); } */ set { setByteArray(value, 11, 119); } } // 119 byte riservati (a 0)
    }


    //Modifica per serializzazione con COMPACT FRAMEWORK
    public class CTRQ_TraceCAnsw : GeneralPacket  // campo dati funzione Query Trace_C Answer
    {

        public CTRQ_TraceCAnsw()
            : base(128)
        {
        }

        public CTRQ_TraceCAnsw(byte[] byteArray)
            : base(128, byteArray)
        {
        }

        public byte[] byPDR { /* get { return getByteArray(0, 7); } */ set { setByteArray(value, 0, 7); } } // 7 byte PDR (identificativo Server)

        public byte byDataServA { get { return getByte(7); } set { setByte(value, 7); } }   // data server (anno)
        public byte byDataServM { get { return getByte(8); } set { setByte(value, 8); } }    // data server (mese)
        public byte byDataServG { get { return getByte(9); } set { setByte(value, 9); } }    // data server (giorno)
        public byte byDataServH { get { return getByte(10); } set { setByte(value, 10); } }   // data server (ora)
        public byte byDataServm { get { return getByte(11); } set { setByte(value, 11); } }   // data server (minuti)
        public byte byOFG { get { return getByte(12); } set { setByte(value, 12); } }          // Ora fine giorno gas

        public ushort wDiagRG { get { return getUshort(13); } set { setUshort(value, 13); } } // Val. Diagnostica Ridotta nella data di riferim.
        public ushort wNEM { get { return getUshort(15); } set { setUshort(value, 15); } } // Numero eventi Metrologici in coda

        public byte byPeriod { get { return getByte(17); } set { setByte(value, 17); } }       // periodicita' del Trace (CTRTrPeriod)

        public ushort wIdObj { get { return getUshort(18); } set { setUshort(value, 18); } }  // id oggetti contenuti nel Trace ritornato

        public byte byDataRifA { get { return getByte(20); } set { setByte(value, 20); } }     // data riferimento (anno)
        public byte byDataRifM { get { return getByte(21); } set { setByte(value, 21); } }    // data riferimento (mese)
        public byte byDataRifG { get { return getByte(22); } set { setByte(value, 22); } }     // data riferimento (giorno)
        public byte byQlfTot { get { return getByte(23); } set { setByte(value, 23); } }      // qualificatore del Totalizzatore

        public uint dwTotalizz { get { return getUint(24); } set { setUint(value, 24); } }  // valore del Totalizzatore

        //Aggiunto per il Sac simulator
        public byte[] byObjsInfo { /* get { return getByteArray(28, 100); } */ set { setByteArray(value, 28, 100); } }   // 100 byte con i dati ritornati

        public byte[] getByObjsInfoCopy()
        {
            return getByteArray(28, 100);
        }
    }


    public class CTRV2Q_TraceCAnsw : GeneralPacket  // campo dati funzione Query Trace_C Answer
    {

        public CTRV2Q_TraceCAnsw()
            : base(130)
        {
        }

        public CTRV2Q_TraceCAnsw(byte[] byteArray)
            : base(130, byteArray)
        {
        }

        public byte[] byPDR { /* get { return getByteArray(0, 7); } */ set { setByteArray(value, 0, 7); } } // 7 byte PDR (identificativo Server)

        public byte byDataServA { get { return getByte(7); } set { setByte(value, 7); } }   // data server (anno)
        public byte byDataServM { get { return getByte(8); } set { setByte(value, 8); } }    // data server (mese)
        public byte byDataServG { get { return getByte(9); } set { setByte(value, 9); } }    // data server (giorno)
        public byte byDataServH { get { return getByte(10); } set { setByte(value, 10); } }   // data server (ora)
        public byte byDataServm { get { return getByte(11); } set { setByte(value, 11); } }   // data server (minuti)
        public byte byOFG { get { return getByte(12); } set { setByte(value, 12); } }          // Ora fine giorno gas

        public ushort wDiagR { get { return getUshort(13); } set { setUshort(value, 13); } } // Val. Diagnostica Ridotta nella data di riferim.
        public ushort wNEM { get { return getUshort(15); } set { setUshort(value, 15); } } // Numero eventi Metrologici in coda
        public ushort wIdObj { get { return getUshort(17); } set { setUshort(value, 17); } }  // id oggetti contenuti nel Trace ritornato

        public byte byDataRifA { get { return getByte(19); } set { setByte(value, 19); } }     // data riferimento (anno)
        public byte byDataRifM { get { return getByte(20); } set { setByte(value, 20); } }    // data riferimento (mese)
        public byte byDataRifG { get { return getByte(21); } set { setByte(value, 21); } }     // data riferimento (giorno)
        public byte byQlfTot { get { return getByte(22); } set { setByte(value, 22); } }      // qualificatore del Totalizzatore

        public uint dwTotalizz { get { return getUint(23); } set { setUint(value, 23); } }  // valore del Totalizzatore

        //public byte[] byObjsInfo { /* get { return getByteArray(27, 103); } */ set { setByteArray(value, 27, 103); } }   // 103 byte con i dati ritornati

        public byte[] getByObjsInfoCopy()
        {
            return getByteArray(27, 103);
        }
    }

    // Classe con le informazioni di istanziazione di un pacchetto Query Trace_C
    public class CTRQ_TraceCPacket : CtrPacket
    {
        public CTRQ_TraceCPacket(uint address, byte byProfi, byte byChan, byte[] query_data)
        {
            this.address = address;
            this.byProfi = byProfi;
            this.byChan = byChan;
            this.byFunct = (byte)(CTRFunction.Query);
            this.byStruct = (byte)(CTRStruct.TraceC);
            this.packetData = query_data;
        }
    }

    //public class CTRV8Q_TraceCPacket : CtrPacket
    //{
    //    public CTRV8Q_TraceCPacket(uint address, byte byProfi, byte byChan, byte[] query_data)
    //    {
    //        this.address = address;
    //        this.byProfi = byProfi;
    //        this.byChan = byChan;
    //        this.byFunct = (byte)(CTRFunctions.QUERY_V8);
    //        this.byStruct = (byte)(CTRStructs.TRACE_C);
    //        this.packetData = query_data;
    //    }
    //}


    public class CTRQ_TableData : GeneralPacket  // campo dati funzione Query Trace_C Answer
    {

        public CTRQ_TableData()
            : base(128)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { setByteArray(value, 0, 6); } }

        //public byte[] reserved { /* get { return getByteArray(6, 122); } */ set { setByteArray(value, 6, 122); } }
    }

    public class CTRV2Q_TableData : GeneralPacket  // campo dati funzione Query Trace_C Answer
    {

        public CTRV2Q_TableData()
            : base(130)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { setByteArray(value, 0, 6); } }

        //public byte[] reserved { /* get { return getByteArray(6, 124); } */ set { setByteArray(value, 6, 124); } } 
    }


    public class CTRQ_TableAnsw : GeneralPacket  // campo dati funzione Query Trace_C Answer
    {

        public CTRQ_TableAnsw()
            : base(128)
        {
        }

        public CTRQ_TableAnsw(byte[] byteArray)
            : base(128, byteArray)
        {
        }

        //public byte[] byTableInfo { /* get { return getByteArray(0, 128); } */ set { setByteArray(value, 0, 128); } } 
        public byte[] getByTableInfoCopy()
        {
            return getByteArray(0, 128);
        }
    }


    public class CTRV2Q_TableAnsw : GeneralPacket  // campo dati funzione Query Trace_C Answer
    {

        public CTRV2Q_TableAnsw()
            : base(130)
        {
        }

        public CTRV2Q_TableAnsw(byte[] byteArray)
            : base(130, byteArray)
        {
        }

        //public byte[] byTableInfo { /* get { return getByteArray(0, 130); } */ set { setByteArray(value, 0, 130); } } 
        public byte[] getByTableInfoCopy()
        {
            return getByteArray(0, 130);
        }
    }

    // Classe con le informazioni di istanziazione di un pacchetto Query Table
    public class CTRQ_TablePacket : CtrPacket
    {
        public CTRQ_TablePacket(uint address, byte byProfi, byte byChan, byte tableId, byte[] query_data)
        {
            this.address = address;
            this.byProfi = byProfi;
            this.byChan = byChan;
            this.byFunct = (byte)(CTRFunction.Query);
            this.byStruct = tableId;
            this.packetData = query_data;
        }
    }

    //public class CTRV8Q_TablePacket : CtrPacket
    //{
    //    public CTRV8Q_TablePacket(uint address, byte byProfi, byte byChan, byte tableId, byte[] query_data)
    //    {
    //        this.address = address;
    //        this.byProfi = byProfi;
    //        this.byChan = byChan;
    //        this.byFunct = (byte)(CTRFunctions.QUERY_V8);
    //        this.byStruct = tableId;
    //        this.packetData = query_data;
    //    }
    //}


    public class CTRQ_ArrayEventData : GeneralPacket
    {

        public CTRQ_ArrayEventData()
            : base(128)
        {
        }

        public CTRQ_ArrayEventData(byte[] byteArray)
            : base(128, byteArray)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { setByteArray(value, 0, 6); } }
        public ushort wIndexQ { get { return getUshort(6); } set { setUshort(value, 6); } }
        //public byte[] reserved { /* get { return getByteArray(8, 120); } */ set { setByteArray(value, 8, 120); } } 

    }


    public class CTRQ_ArrayEventAnsw : GeneralPacket
    {

        public CTRQ_ArrayEventAnsw()
            : base(128)
        {
        }

        public CTRQ_ArrayEventAnsw(byte[] byteArray)
            : base(128, byteArray)
        {
        }

        //public byte[] byPDR { /* get { return getByteArray(0, 7); } */ set { setByteArray(value, 0, 7); } }
        //public byte byQlfTotAF { get { return getByte(7); } set { setByte(value, 7); } }

        //public uint dwTotAntif { get { return getUint(8); } set { setUint(value, 8); } }

        public ushort wIndexA { get { return getUshort(12); } set { setUshort(value, 12); } }
        public ushort wNEM { get { return getUshort(14); } set { setUshort(value, 14); } }

        ////public byte[] byEvtsInfo { /* get { return getByteArray(16, 112); } */ set { setByteArray(value, 16, 112); } } 

        public byte[] getByPDRCopy()
        {
            return getByteArray(0, 7);
        }

        public byte[] getByEvtsInfoCopy()
        {
            return getByteArray(16, 112);
        }
    }


    public class CTRQ_ArrayEventAnswElement : GeneralPacket
    {

        public CTRQ_ArrayEventAnswElement()
            : base(17)
        {
        }

        public byte byDataEvA { get { return getByte(0); } set { setByte(value, 0); } }       // data evento (anno)
        public byte byDataEvM { get { return getByte(1); } set { setByte(value, 1); } }       // data evento (mese)
        public byte byDataEvG { get { return getByte(2); } set { setByte(value, 2); } }       // data evento (giorno)
        public byte byDataEvH { get { return getByte(3); } set { setByte(value, 3); } }       // data evento (ora)
        public byte byDataEvm { get { return getByte(4); } set { setByte(value, 4); } }       // data evento (minuti)

        public ushort wProgressivo { get { return getUshort(5); } set { setUshort(value, 5); } }        // numero progressivo evento

        public byte byType { get { return getByte(7); } set { setByte(value, 7); } }          // tipo evento
        public byte byCodice { get { return getByte(8); } set { setByte(value, 8); } }       // codice evento

        public uint dwField1 { get { return getUint(9); } set { setUint(value, 9); } }        // valore del campo Add_Field1
        public uint dwField3 { get { return getUint(13); } set { setUint(value, 13); } }        // valore del campo Add_Field3
    }


    public class CTRV8_ArrayEventAnswElement : GeneralPacket // campo dati di un elemnto Event funzione Query Array_Eventi Answer
    {

        public CTRV8_ArrayEventAnswElement()
            : base(18)
        {
        }

        public byte byDataEvA { get { return getByte(0); } set { setByte(value, 0); } }       // data evento (anno)
        public byte byDataEvM { get { return getByte(1); } set { setByte(value, 1); } }       // data evento (mese)
        public byte byDataEvG { get { return getByte(2); } set { setByte(value, 2); } }       // data evento (giorno)
        public byte byDataEvH { get { return getByte(3); } set { setByte(value, 3); } }       // data evento (ora)
        public byte byDataEvm { get { return getByte(4); } set { setByte(value, 4); } }       // data evento (minuti)

        public ushort wProgressivo { get { return getUshort(5); } set { setUshort(value, 5); } }        // numero progressivo evento

        public byte byType { get { return getByte(7); } set { setByte(value, 7); } }          // tipo evento
        public byte byCodice { get { return getByte(8); } set { setByte(value, 8); } }       // codice evento
        public byte byTotalizerQualifier { get { return getByte(9); } set { setByte(value, 9); } }

        public uint dwField1 { get { return getUint(10); } set { setUint(value, 10); } }        // valore del campo Add_Field1
        public uint dwField3 { get { return getUint(14); } set { setUint(value, 14); } }        // valore del campo Add_Field3
    }


    public class CTRVolTrace : GeneralPacket
    {

        public CTRVolTrace()
            : base(128)
        {
        }

        public CTRVolTrace(byte[] byteArray)
            : base(128, byteArray)
        {
        }

        //public byte[] byPDR { /* get { return getByteArray(0, 7); } */ set { setByteArray(value, 0, 7); } } // 7 byte PDR (identificativo Server)

        public byte byDataServA { get { return getByte(7); } set { setByte(value, 7); } }   // data server (anno)
        public byte byDataServM { get { return getByte(8); } set { setByte(value, 8); } }    // data server (mese)
        public byte byDataServG { get { return getByte(9); } set { setByte(value, 9); } }    // data server (giorno)
        public byte byDataServH { get { return getByte(10); } set { setByte(value, 10); } }   // data server (ora)
        public byte byDataServm { get { return getByte(11); } set { setByte(value, 11); } }   // data server (minuti)
        public byte byOFG { get { return getByte(12); } set { setByte(value, 12); } }          // Ora fine giorno gas

        public ushort wDiagR { get { return getUshort(13); } set { setUshort(value, 13); } } // Val. Diagnostica Ridotta nella data di riferim.
        public ushort wNEM { get { return getUshort(15); } set { setUshort(value, 15); } } // Numero eventi Metrologici in coda
        public ushort wIdObj { get { return getUshort(17); } set { setUshort(value, 17); } }  // id oggetti contenuti nel Trace ritornato

        public byte byPeriod { get { return getByte(19); } set { setByte(value, 19); } }       // periodicita' del Trace (CTRTrPeriod)        
        public byte byDataRifA { get { return getByte(20); } set { setByte(value, 20); } }     // data riferimento (anno)
        public byte byDataRifM { get { return getByte(21); } set { setByte(value, 21); } }    // data riferimento (mese)
        public byte byDataRifG { get { return getByte(22); } set { setByte(value, 22); } }     // data riferimento (giorno)
                                                                                               //public byte byQlfTot { get { return getByte(23); } set { setByte(value, 23); } }      // qualificatore del Totalizzatore

        ////public byte[] byObjsInfo { /* get { return getByteArray(24, 104); } */ set { setByteArray(value, 24, 104); } }   // 100 byte con i dati ritornati

        public byte[] getByObjsInfoCopy()
        {
            return getByteArray(24, 104);
        }
    }

    public class CTRV2VolTrace : GeneralPacket
    {

        public CTRV2VolTrace()
            : base(130)
        {
        }

        public CTRV2VolTrace(byte[] byteArray)
            : base(130, byteArray)
        {
        }

        //public byte[] byPDR { /* get { return getByteArray(0, 7); } */ set { setByteArray(value, 0, 7); } } // 7 byte PDR (identificativo Server)

        public byte byDataServA { get { return getByte(7); } set { setByte(value, 7); } }   // data server (anno)
        public byte byDataServM { get { return getByte(8); } set { setByte(value, 8); } }    // data server (mese)
        public byte byDataServG { get { return getByte(9); } set { setByte(value, 9); } }    // data server (giorno)
        public byte byDataServH { get { return getByte(10); } set { setByte(value, 10); } }   // data server (ora)
        public byte byDataServm { get { return getByte(11); } set { setByte(value, 11); } }   // data server (minuti)
        public byte byOFG { get { return getByte(12); } set { setByte(value, 12); } }          // Ora fine giorno gas

        public ushort wDiagR { get { return getUshort(13); } set { setUshort(value, 13); } } // Val. Diagnostica Ridotta nella data di riferim.
        public ushort wNEM { get { return getUshort(15); } set { setUshort(value, 15); } } // Numero eventi Metrologici in coda
        public ushort wIdObj { get { return getUshort(17); } set { setUshort(value, 17); } }  // id oggetti contenuti nel Trace ritornato

        public byte byPeriod { get { return getByte(19); } set { setByte(value, 19); } }       // periodicita' del Trace (CTRTrPeriod)        
        public byte byDataRifA { get { return getByte(20); } set { setByte(value, 20); } }     // data riferimento (anno)
        public byte byDataRifM { get { return getByte(21); } set { setByte(value, 21); } }    // data riferimento (mese)
        public byte byDataRifG { get { return getByte(22); } set { setByte(value, 22); } }     // data riferimento (giorno)

        //public byte[] byObjsInfo { /* get { return getByteArray(23, 107); } */ set { setByteArray(value, 23, 107); } }   // 100 byte con i dati ritornati

        public byte[] getByObjsInfoCopy()
        {
            return getByteArray(23, 107);
        }
    }

    public class CTRQV2_WriteRegisterData : GeneralPacket
    {

        public CTRQV2_WriteRegisterData()
            : base(130)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { setByteArray(value, 0, 6); } }

        public byte byPSES { get { return getByte(6); } set { setByte(value, 6); } }
        public byte byNrObj { get { return getByte(7); } set { setByte(value, 7); } }
        public byte byTypeAttw { get { return getByte(8); } set { setByte(value, 8); } }

        //public byte[] wObjects { /* get { return getByteArray(9, 120); } */ set { setByteArray(value, 9, 120); } }
        //public byte byAWCKS { get { return getByte(129); } set { setByte(value, 129); } }

        public int getWObjectsLength()
        {
            return 120;
        }

        public void setWObjectsElementAtIndex(byte value, int indexInWObjectsArray)
        {
            setByte(value, 9 + indexInWObjectsArray);
        }

        public void setObj(CTRObj obj)
        {
            int id = (int)obj;
            setWObjectsElementAtIndex((byte)((id >> 8) & 0xff), 0);
            setWObjectsElementAtIndex((byte)(id & 0xff), 1);
        }
    }

    public class CTRV8Q_Command
    {
        //Object commandData;
        public CTRFunction dataType;
        public GeneralPacket packetData;
    }


    public class CTRQ_WriteRegisterData : GeneralPacket
    {

        public CTRQ_WriteRegisterData()
            : base(128)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { setByteArray(value, 0, 6); } }
        public byte[] byDV { /* get { return getByteArray(6, 3); } */ set { setByteArray(value, 6, 3); } }

        public byte byWDB { get { return getByte(9); } set { setByte(value, 9); } }
        public byte byPSES { get { return getByte(10); } set { setByte(value, 10); } }
        public byte byNrObj { get { return getByte(11); } set { setByte(value, 11); } }
        public byte byTypeAttw { get { return getByte(12); } set { setByte(value, 12); } }

        //public byte[] wObjects { /* get { return getByteArray(13, 115); } */ set { setByteArray(value, 13, 115); } }

        public int getWObjectsLength()
        {
            return 115;
        }

        public void setWObjectsElementAtIndex(byte value, int indexInWObjectsArray)
        {
            setByte(value, 13 + indexInWObjectsArray);
        }

        public void setObj(CTRObj obj)
        {
            int id = (int) obj;
            setWObjectsElementAtIndex((byte)((id >> 8) & 0xff), 0);
            setWObjectsElementAtIndex((byte)(id & 0xff), 1);
        }

        public void setObjQlf(int obj)
        {
            int id = (int)obj;
            setWObjectsElementAtIndex((byte)(id & 0xff), 2);
        }

    }

    public class CTRQ_WriteRegisterPacket : CtrPacket
    {
        public CTRQ_WriteRegisterPacket(uint address, byte byProfi, byte byChan, byte[] query_data)
        {
            this.address = address;
            this.byProfi = byProfi;
            this.byChan = byChan;
            this.byFunct = (byte)(CTRFunction.Write);
            this.byStruct = (byte)(CTRStruct.Register);
            this.packetData = query_data;
        }
    }

    //public class CTRV8Q_WriteRegisterPacket : CtrPacket
    //{
    //    public CTRV8Q_WriteRegisterPacket(uint address, byte byProfi, byte byChan, byte[] query_data)
    //    {
    //        this.address = address;
    //        this.byProfi = byProfi;
    //        this.byChan = byChan;
    //        this.byFunct = (byte)(CTRFunctions.WRITE_V8);
    //        this.byStruct = (byte)(CTRStructs.REGISTER);
    //        this.packetData = query_data;
    //    }
    //}


    //public class CTRQ_WriteTablePacket : CtrPacket
    //{
    //    public CTRQ_WriteTablePacket(uint address, byte byProfi, byte byChan, byte tableId, byte[] query_data)
    //    {
    //        this.address = address;
    //        this.byProfi = byProfi;
    //        this.byChan = byChan;
    //        this.byFunct = (byte)(CTRFunctions.WRITE);
    //        this.byStruct = tableId;
    //        this.packetData = query_data;
    //    }
    //}


    //Qui una dimensione non combacia
    public class CTRV8Q_ExecuteData : GeneralPacket
    {

        public CTRV8Q_ExecuteData()
            : base(128)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { setByteArray(value, 0, 6); } }
        public byte[] byDV { /* get { return getByteArray(6, 3); } */ set { setByteArray(value, 6, 3); } }

        public byte byWDB { get { return getByte(9); } set { setByte(value, 9); } }

        public ushort wIdObj { get { return getUshort(10); } set { setUshort(value, 10); } }

        //public byte[] byFData { /* get { return getByteArray(12, 114); } */ set { setByteArray(value, 12, 114); } }

        public byte byPad1 { get { return getByte(126); } set { setByte(value, 126); } }
        public byte byPad2 { get { return getByte(127); } set { setByte(value, 127); } }

        public void setByFDataElementAtIndex(byte value, int indexInByFDataArray)
        {
            setByte(value, 12 + indexInByFDataArray);
        }

        public byte getByFDataElementAtIndex(int indexInByFDataArray)
        {
            return getByte(12 + indexInByFDataArray);
        }
    }


    public class CTRV2Q_ExecuteData : GeneralPacket
    {

        public CTRV2Q_ExecuteData()
            : base(130)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { setByteArray(value, 0, 6); } }

        public byte byPSES { get { return getByte(6); } set { setByte(value, 6); } }

        public ushort wIdObj { get { return getUshort(7); } set { setUshort(value, 7); } }

        //public byte[] byFData { /* get { return getByteArray(9, 120); } */ set { setByteArray(value, 9, 120); } }

        //public byte byAWCKS { get { return getByte(129); } set { setByte(value, 129); } }

        public void setByFDataElementAtIndex(byte value, int indexInByFDataArray)
        {
            setByte(value, 9 + indexInByFDataArray);
        }
    }


    public class CTRQ_ExecuteData : GeneralPacket
    {

        public CTRQ_ExecuteData()
            : base(128)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { setByteArray(value, 0, 6); } }

        public byte byPSES { get { return getByte(6); } set { setByte(value, 6); } }

        public ushort wIdObj { get { return getUshort(7); } set { setUshort(value, 7); } }

        //public byte[] byFData { /* get { return getByteArray(9, 118); } */ set { setByteArray(value, 9, 118); } }

        //public byte byAWCKS { get { return getByte(127); } set { setByte(value, 127); } }

        public void setByFDataElementAtIndex(byte value, int indexInByFDataArray)
        {
            setByte(value, 9 + indexInByFDataArray);
        }
    }

    public class CTRQ_ExecutePacket : CtrPacket
    {
        public CTRQ_ExecutePacket(uint address, byte byProfi, byte byChan, byte[] query_data)
        {
            this.address = address;
            this.byProfi = byProfi;
            this.byChan = byChan;
            this.byFunct = (byte)(CTRFunction.Execute);
            this.byStruct = (byte)(CTRStruct.None);
            this.packetData = query_data;
        }
    }

    //public class CTRV8Q_ExecutePacket : CtrPacket
    //{
    //    public CTRV8Q_ExecutePacket(uint address, byte byProfi, byte byChan, byte[] query_data)
    //    {
    //        this.address = address;
    //        this.byProfi = byProfi;
    //        this.byChan = byChan;
    //        this.byFunct = (byte)(CTRFunctions.EXECUTE_V8);
    //        this.byStruct = (byte)(CTRStructs.NONE);
    //        this.packetData = query_data;
    //    }
    //}

    //public class CTR_DownloadPacket : CtrPacket
    //{
    //    public CTR_DownloadPacket(uint address, byte byProfi, byte byChan, byte[] downloadData)
    //    {
    //        this.address = address;
    //        this.byProfi = byProfi;
    //        this.byChan = byChan;
    //        this.byFunct = (byte)(CTRFunctions.DOWNLOAD_V8);
    //        this.byStruct = (byte)(CTRStructs.NONE);
    //        this.packetData = downloadData;
    //    }
    //}


    public class CTR_DownloadData_TC : GeneralPacket
    {

        public CTR_DownloadData_TC()
            : base(128)
        {
        }

        public byte[] byDV { /* get { return getByteArray(0, 3); } */ set { setByteArray(value, 0, 3); } }

        public byte byWDB { get { return getByte(3); } set { setByte(value, 3); } }

        public byte[] byIdentify { /* get { return getByteArray(4, 4); } */ set { setByteArray(value, 4, 4); } }

        public byte byGruppoS { get { return getByte(8); } set { setByte(value, 8); } }

        public byte byGruppoC { get { return getByte(9); } set { setByte(value, 9); } }

        public ushort wSegmento { get { return getUshort(10); } set { setUshort(value, 10); } }

        public byte[] byCodice { /* get { return getByteArray(12, 116); } */ set { setByteArray(value, 12, 116); } }

        public void setByDVElementAtIndex(byte value, int indexInByDVArray)
        {
            setByte(value, 0 + indexInByDVArray);
        }

        public byte getByDVElementAtIndex(int indexInByDVArray)
        {
            return getByte(0 + indexInByDVArray);
        }


        public void setByIdentifyElementAtIndex(byte value, int indexInByIdentifyArray)
        {
            setByte(value, 4 + indexInByIdentifyArray);
        }

        public byte getByIdentifyElementAtIndex(int indexInByIdentifyArray)
        {
            return getByte(4 + indexInByIdentifyArray);
        }


        public void setByCodiceElementAtIndex(byte value, int indexInByCodiceArray)
        {
            setByte(value, 12 + indexInByCodiceArray);
        }

        public void setByCodiceArray(byte[] segmentArray)
        {
            //setByteArray(segmentArray, 12, 116);
            if (segmentArray.Length <= 116)
            {
                setByteArray(segmentArray, 12, segmentArray.Length);
            }
            else
            {
                throw (new Exception("Impossibile copiare il segmento: dimensioni del segmento troppo grandi: " + segmentArray.Length + " e non 116"));
            }
        }
    }


    public class CTR_DownloadData_TL : GeneralPacket
    {

        public CTR_DownloadData_TL()
            : base(1012)
        {
        }

        public byte[] byDV { /* get { return getByteArray(0, 3); } */ set { setByteArray(value, 0, 3); } }

        public byte byWDB { get { return getByte(3); } set { setByte(value, 3); } }

        public byte[] byIdentify { /* get { return getByteArray(4, 4); } */ set { setByteArray(value, 4, 4); } }

        public byte byGruppoS { get { return getByte(8); } set { setByte(value, 8); } }

        public byte byGruppoC { get { return getByte(9); } set { setByte(value, 9); } }

        public ushort wSegmento { get { return getUshort(10); } set { setUshort(value, 10); } }

        public byte[] byCodice { /* get { return getByteArray(12, 1000); } */ set { setByteArray(value, 12, 1000); } }

        public void setByDVElementAtIndex(byte value, int indexInByDVArray)
        {
            setByte(value, 0 + indexInByDVArray);
        }

        public void setByIdentifyElementAtIndex(byte value, int indexInByIdentifyArray)
        {
            setByte(value, 4 + indexInByIdentifyArray);
        }

        public void setByCodiceElementAtIndex(byte value, int indexInByCodiceArray)
        {
            setByte(value, 12 + indexInByCodiceArray);
        }

        public void setByCodiceArray(byte[] segmentArray)
        {
            //setByteArray(segmentArray, 12, 1000);
            if (segmentArray.Length <= 1000)
            {
                setByteArray(segmentArray, 12, segmentArray.Length);
            }
            else
            {
                throw (new Exception("Impossibile copiare il segmento: dimensioni del segmento troppo grandi: " + segmentArray.Length + " e non 1000"));
            }
        }
    }


    public class CTRQ_AckDwldPkt : GeneralPacket
    {

        public CTRQ_AckDwldPkt()
            : base(128)
        {
        }

        public CTRQ_AckDwldPkt(byte[] byteArray)
            : base(128, byteArray)
        {
        }

        public byte ackCode { get { return getByte(0); } set { setByte(value, 0); } }
        public byte functCode { get { return getByte(1); } set { setByte(value, 1); } }

        public byte[] byIdentify { /* get { return getByteArray(2, 4); } */ set { setByteArray(value, 2, 4); } }

        public byte byGruppoS { get { return getByte(6); } set { setByte(value, 6); } }
        public byte byGruppoR { get { return getByte(7); } set { setByte(value, 7); } }

        //public ushort wSegmento { get { return getUshort(8); } set { setUshort(value, 8); } }

        //public ushort wSegmento { get { return getUshort(8); } set { setUshort(value, 8); } }
        //public ushort[] wSegmenti { /* get{ return getUshortArray(8, 16); } */ set { setUshortArray(value, 8, 16); } }

        public byte[] data { /* get { return getByteArray(24, 104); } */ set { setByteArray(value, 24, 104); } }

        public byte getByIdentifyElementAtIndex(int indexInByIdentifyArray)
        {
            return getByte(2 + indexInByIdentifyArray);
        }

        public ushort getWSegmentiElementAtIndex(int indexInWSegmentiElement)
        {
            if ((indexInWSegmentiElement >= 0) && (indexInWSegmentiElement < 8))
            {
                return getUshort(8 + 2 * indexInWSegmentiElement);
            }
            else
            {
                throw new IndexOutOfRangeException();
            }
        }
    }

    public class SegmItem
    {
        public ushort orderNumber;
        public bool correctlyReceived;
        public byte[] segmData;

        public SegmItem(byte[] segmData, ushort orderNumber)
        {
            correctlyReceived = false;
            if ((segmData.Length == 1000) || (segmData.Length == 116))
            {
                this.segmData = new byte[segmData.Length];
                Array.Copy(segmData, this.segmData, segmData.Length);
                this.orderNumber = orderNumber;
            }
            else
            {
                throw (new Exception("Lunghezza errata " + segmData.Length + ". Valori possibili: 116 per trama corta e 1000 per trama lunga"));
            }
        }
    }

    public class dwldGroupAckResult
    {
        public byte byGruppoR; //numero di segmenti correttamente ricevuti
        public ushort wLastSegmReceived;
        public ushort[] wSegments;

        public dwldGroupAckResult()
        {
            byGruppoR = 0;
            wLastSegmReceived = 0;
            wSegments = new ushort[8];
        }

        public bool isSegmCorrectlyReceived(ushort segmOrderNumber)
        {
            for (int i = 0; i < 8; i++)
            {
                if (wSegments[i] == segmOrderNumber)
                {
                    return true;
                }
            }
            return false;
        }

    }
}
