using System;

namespace SACObjects.Communications
{
    //Vedi anche https://derekwill.com/2017/03/29/crc-algorithm-implementation-in-c/

    /// <summary>
    /// Cyclic Redundancy Check
    /// Contiene le informazioni per 'costruire' le tabelle necessarie ed i metodi per un rapido calcolo del CRC.
    /// Per il corretto calcolo del CRC desiderato occorre fornire degli specifici parametri al metodo CrcProperties.
    /// Le classi derivate si occupano in sostanza di fornire i parametri corretti per il metodo di calcolo che si vuole implementare.
    /// Le classi derivate sono dei Singleton per avere una sola tabella per ciascun tipo di calcolo utilizzato.
    /// </summary>
    public abstract class CrcHelper
    {
        protected UInt16[] table;
        protected UInt16 usSeed, usPostXOR;
        public CrcHelper(UInt16 directPolynomial, UInt16 seed, UInt16 post)
        {
            this.usSeed = seed;
            this.usPostXOR = post;
            BuildTable(directPolynomial);
        }
        /// <summary>
        /// Costruzione di una tabella per agevolare il successivo calcolo del CRC
        /// </summary>
        /// <param name="polynomial">Polinomio a 16 bit su cui basare il CRC. Diversi metodi di calcolo richiedono diversi valori.</param>
        protected abstract void BuildTable(UInt16 polynomial);
        /// <summary>
        /// Metodo di calcolo del CRC basato sulle tabelle precedentemente preparate e senza XOR terminale
        /// </summary>
        /// <param name="seed">Seme di partenza per il calcolo del CRC</param>
        /// <param name="data">Vettore di byte contenente la sequenza di byte di cui calcolare il CRC</param>
        /// <param name="offset">Offset del primo byte utile rispetto alla base del vettore</param>
        /// <param name="len">Numero di byte di cui calcolare il CRC</param>
        /// <returns>Il CRC calcolato privo dello XOR terminale</returns>
        protected abstract UInt16 CalculateCore(UInt16 seed, byte[] data, int offset, int len);
        /// <summary>
        /// Metodo aggiuntivo per proseguire il calcolo del CRC di una sequenza di byte aggiuntiva
        /// </summary>
        /// <param name="seed">Valore del CRC calcolato per la precedente sucessione di byte</param>
        /// <param name="data">Vettore di byte contenente la sequenza aggiuntiva di byte di cui calcolare il CRC</param>
        /// <param name="offset">Offset primo byte utile rispetto alla base del vettore</param>
        /// <param name="len">Numero di byte aggiuntivi di cui calcolare il CRC</param>
        /// <returns>Nuovo CRC calcolato privo dello XOR terminale</returns>
        public UInt16 CalculateContinue(UInt16 seed, byte[] data, int offset, int len)
        {
            UInt16 usTmp = (UInt16)(seed ^ usPostXOR);          //annullamente precedente XOR di chiusura
            usTmp = CalculateCore(usTmp, data, offset, len);
            return (UInt16)(usTmp ^ usPostXOR);                 //ripristino nuovo XOR di chiusura
        }
        public UInt16 CalculateContinue(UInt16 seed, byte[] data)
        {
            return CalculateContinue(seed, data, 0, data.Length);
        }
        public UInt16 Calculate(byte[] data, int offset, int len)
        {
            //Il metodo ProseguiCalcola si aspetta in ingresso un valore calcolato in precedenza e quindi già chiuso con lo
            //XOR di terminazione: per prima cosa quindi esegue un altro XOR identico per ritornare ad un risultato intermedio
            //prima di proseguire con i calcoli.
            //La prima volta che viene invocato occorre quindi usare lo XOR del seme di partenza
            UInt16 seed = (UInt16)(usSeed ^ usPostXOR);
            return CalculateContinue(seed, data, offset, len);
        }
        public UInt16 Calculate(byte[] data)
        {
            return Calculate(data, 0, data.Length);
        }
    }

    /// <summary>
    /// Implementazione dei metodi per il calcolo e per la creazione della tabella secondo l'endianess: MOST Significant Bit first
    /// </summary>
    public abstract class CrcHelperMSB : CrcHelper
    {
        public CrcHelperMSB(UInt16 directPolynomial, UInt16 seed, UInt16 post) : base(directPolynomial, seed, post) {}
        protected override UInt16 CalculateCore(UInt16 seed, byte[] data, int offset, int len)
        {
            for (int i = offset; i < offset + len; ++i)
            {
                seed = (UInt16)((seed << 8) ^ table[((seed >> 8) ^ data[i])]);
            }
            return seed;
        }
        protected override void BuildTable(UInt16 polynomial)
        {
            table = new UInt16[256];
            UInt16 usC1, usC2;
            for (int i = 0; i < table.Length; ++i)
            {
                usC1 = 0;
                usC2 = (UInt16)(i << 8);
                for (int j = 0; j < 8; ++j)
                {
                    if (((usC1 ^ usC2) & 0x8000) != 0)
                    {
                        usC1 = (UInt16)((usC1 << 1) ^ polynomial);
                    }
                    else
                    {
                        usC1 <<= 1;
                    }
                    usC2 <<= 1;
                }
                table[i] = usC1;
            }
        }
    }

    /// <summary>
    /// Implementazione dei metodi per il calcolo e per la creazione della tabella secondo l'endianess: LESS Significant Bit first
    /// </summary>
    public abstract class CrcHelperLSB : CrcHelper
    {
        public CrcHelperLSB(UInt16 directPolynomial, UInt16 seed, UInt16 post) : base(directPolynomial, seed, post) {}
        protected override UInt16 CalculateCore(UInt16 seed, byte[] data, int offset, int len)
        {
            for (int i = offset; i < offset + len; ++i)
            {
                seed = (UInt16)((seed >> 8) ^ table[(seed ^ data[i]) & 0xff]);
            }
            return seed;
        }
        protected override void BuildTable(UInt16 polynomial)
        {
            //Per il calcolo della tabella da usare con il LSB first inverto il polinomio (attenzione NON è il vero inverso che si trova in letteratura,
            //è shiftato di un posto ma per la tabella va bene così)
            polynomial = BitReverse(polynomial);
            table = new UInt16[256];
            UInt16 usC1, usC2;
            for (int i = 0; i < table.Length; ++i)
            {
                usC1 = 0;
                usC2 = (UInt16)i;
                for (int j = 0; j < 8; ++j)
                {
                    if (((usC1 ^ usC2) & 0x0001) != 0)
                    {
                        usC1 = (UInt16)((usC1 >> 1) ^ polynomial);
                    }
                    else
                    {
                        usC1 >>= 1;
                    }
                    usC2 >>= 1;
                }
                table[i] = usC1;
            }
        }
        private UInt16 BitReverse(UInt16 value)
        {
            UInt16 result = value; // r will be reversed bits of v; first get LSB of v
            int s = 15;            //sizeof(UInt16) * 8 - 1    (extra shift needed at end)

            for (value >>= 1; value != 0; value >>= 1)
            {
                result <<= 1;
                result |= (UInt16)(value & 1);
                s--;
            }
            return (UInt16)(result << s); // shift when v's highest bits are zero
        }
    }

    /// <summary>
    /// Singleton per il calcolo del CRC16-DNP codificato per Most Significant Bit first
    /// </summary>
    public sealed class CRC16_M : CrcHelperMSB
    {
        private static volatile CRC16_M instance;
        private static object syncRoot = new Object();
        public static CRC16_M Crc
        {
            get
            {
                if (instance == null)
                {
                    lock (syncRoot)
                    {
                        if (instance == null)
                            instance = new CRC16_M();
                    }
                }
                return instance;
            }
        }
        private CRC16_M()
            : base(0x3D65, 0xFFFF, 0xFFFF) { }
    }

    /// <summary>
    /// Singleton per il calcolo del CRC16-DNP codificato per Less Significant Bit first
    /// </summary>
    public sealed class CRC16_DNP_l : CrcHelperLSB
    {
        private static volatile CRC16_DNP_l instance;
        private static object syncRoot = new Object();
        public static CRC16_DNP_l Crc
        {
            get
            {
                if (instance == null)
                {
                    lock (syncRoot)
                    {
                        if (instance == null)
                            instance = new CRC16_DNP_l();
                    }
                }
                return instance;
            }
        }
        private CRC16_DNP_l()
            : base(0x3D65, 0x0000, 0xFFFF) { }
    }

    /// <summary>
    /// Singleton per il calcolo del CRC16-EN-13757
    /// </summary>
    public sealed class CRC16_EN_13757 : CrcHelperMSB
    {
        private static volatile CRC16_EN_13757 instance;
        private static object syncRoot = new Object();
        public static CRC16_EN_13757 Crc
        {
            get
            {
                if (instance == null)
                {
                    lock (syncRoot)
                    {
                        if (instance == null)
                            instance = new CRC16_EN_13757();
                    }
                }
                return instance;
            }
        }
        private CRC16_EN_13757()
            : base(0x3D65, 0x0000, 0xFFFF) { }
    }

    /// <summary>
    /// Singleton per il calcolo del CRC16-MODBUS codificato per Less Significant Bit first
    /// </summary>
    public sealed class CRC16_MODBUS_l : CrcHelperLSB
    {
        private static volatile CRC16_MODBUS_l instance;
        private static object syncRoot = new Object();
        public static CRC16_MODBUS_l Crc
        {
            get
            {
                if (instance == null)
                {
                    lock (syncRoot)
                    {
                        if (instance == null)
                            instance = new CRC16_MODBUS_l();
                    }
                }
                return instance;
            }
        }
        private CRC16_MODBUS_l()
            : base(0x8005, 0xFFFF, 0x0000) { }
    }

    /// <summary>
    /// Singleton per il calcolo del CRC16-HDLC codificato per Less Significant Bit first
    /// </summary>
    public sealed class CRC16_HDLC : CrcHelperLSB
    {
        private static volatile CRC16_HDLC instance;
        private static object syncRoot = new Object();
        public static CRC16_HDLC Crc
        {
            get
            {
                if (instance == null)
                {
                    lock (syncRoot)
                    {
                        if (instance == null)
                            instance = new CRC16_HDLC();
                    }
                }
                return instance;
            }
        }
        private CRC16_HDLC()
            : base(0x1021, 0xFFFF, 0xFFFF) { }
    }

    public sealed class CRC16_CCITT : CrcHelperLSB
    {
        private static volatile CRC16_CCITT instance;
        private static object syncRoot = new Object();
        public static CRC16_CCITT Crc
        {
            get
            {
                if (instance == null)
                {
                    lock (syncRoot)
                    {
                        if (instance == null)
                            instance = new CRC16_CCITT();
                    }
                }
                return instance;
            }
        }
        private CRC16_CCITT()
            : base(0x1021, 0x0000, 0x0000) { }
    }

    public sealed class CRC16_CCITT_MSB : CrcHelperMSB
    {
        private static volatile CRC16_CCITT_MSB instance;
        private static object syncRoot = new Object();
        public static CRC16_CCITT_MSB Crc
        {
            get
            {
                if (instance == null)
                {
                    lock (syncRoot)
                    {
                        if (instance == null)
                            instance = new CRC16_CCITT_MSB();
                    }
                }
                return instance;
            }
        }
        private CRC16_CCITT_MSB()
            : base(0x1021, 0x0000, 0x0000) { }
    }

    /// <summary>
    /// Longitudinal Redundancy Check
    /// Raccolta di metodi di calcolo per l'LRC
    /// </summary>
    public class LrcHelper
    {
        public static byte CalcolaSUM(byte[] data, int offset)
        {
            return CalcolaSUM(data, offset, data.Length - offset);
        }
        public static byte CalcolaSUM(byte[] data, int offset, int len)
        {
            byte byLRC = 0;
            for (int i = 0; i < len; i++)
                byLRC += data[offset + i];
            byLRC ^= 0xFF;   //Complemento
            byLRC += 1;      //a due
            return byLRC;
        }
        public static byte CalcolaSUM(byte[] data)
        {
            return CalcolaSUM(data, 0, data.Length);
        }
        public static byte CalcolaXOR(byte[] data, int offset)
        {
            return CalcolaXOR(data, offset, data.Length - offset);
        }
        public static byte CalcolaXOR(byte[] data, int offset, int len)
        {
            byte byLRC = 0;
            for (int i = 0; i < len; i++)
                byLRC ^= data[offset + i];
            return byLRC;
        }
        public static byte CalcolaXOR(byte[] data)
        {
            return CalcolaXOR(data, 0, data.Length);
        }
        //FletcherSimplified usa un modulo 256 anziché il più efficace ma meno performante 255
        public static UInt16 Fletcher16Simplified(byte[] data, int offset, int len)
        {
            Tuple<UInt32, UInt32> result = FletcherSimplified(data, offset, len);
            return (UInt16)(((byte)result.Item2 << 8) + (byte)result.Item1);
        }
        public static UInt16 Fletcher16Simplified(byte[] data, int offset)
        {
            return Fletcher16Simplified(data, offset, data.Length - offset);
        }
        public static UInt16 Fletcher16Simplified(byte[] data)
        {
            return Fletcher16Simplified(data, 0, data.Length);
        }
        private static Tuple<UInt32,UInt32> FletcherSimplified(byte[] data, int offset, int len)
        {
            UInt32 sum1 = 0;
            UInt32 sum2 = 0;
            for (int index = offset; index < len; ++index)
            {
                sum1 += data[index];
                sum2 += sum1;
            }
            return new Tuple<UInt32, UInt32>(sum2, sum1);
        }
        public static UInt32 Fletcher32Simplified(byte[] data, int offset, int len)
        {
            Tuple<UInt32, UInt32> result = FletcherSimplified(data, offset, len);
            return (UInt32)(((UInt16)result.Item2 << 16) + (UInt16)result.Item1);
        }
        public static UInt32 Fletcher32Simplified(byte[] data, int offset)
        {
            return Fletcher32Simplified(data, offset, data.Length - offset);
        }
        public static UInt32 Fletcher32Simplified(byte[] data)
        {
            return Fletcher32Simplified(data, 0, data.Length);
        }

    }

}
