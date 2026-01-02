using System;
using System.Linq;
using System.Text;

namespace SACObjects.Communications
{
    public class MBusDataRecord
    {
        public bool Valid { get; private set; }
        public byte Dif { get { return (byte)(DIB[0] & 0x7F); } }
        public byte[] Dib { get { return DIB; } }
        public byte Vif { get { return (byte)(VIB[0] & 0x7F); } }
        public byte[] Vib { get { return VIB; } }
        public byte[] DataBlock { get { return Data; } }

        //A rigore non è il posto giusto per queste informazioni ma qui servono per leggere il blocco dati, quindi le tengo
        public MBusDataCodingType DataType { get { return DataCode.Type; } }
        public string AsciiVif { get; protected set; }
        //------------------------------------------------------------------------------------------------------------------

        protected byte[] DIB;
        protected byte[] VIB;
        protected byte[] Data;
        protected MBusDataCode DataCode;

        public string InfoReport { get; protected set; }

        public static MBusDataRecord ExtractRecord(byte[] buffer, ref int index)
        {
            //I codici 0x2F sono placeholder che devono essere skippati
            while (index < buffer.Length && buffer[index] == 0x2F)
                index++;
            MBusDataRecord result = new();
            if (index >= buffer.Length)
            {
                result.InfoReport = "End of buffer.";
                return result;
            }
            result.ReadRecord(buffer, ref index);
            return result;
        }

        public MBusDataRecord()
        {
            Valid = false;
        }

        private void ReadRecord(byte[] buffer, ref int index)
        {
            try
            {
                DIB = GetExtendedBytes(buffer, ref index);
                if (IsManufacturerSpecificUnstructuredData(Dif))
                {
                    DataCode = new MBusDataCode(MBusDataCodingType.Custom, buffer.Length - index);    //Tutto quello che segue
                }
                else
                {
                    VIB = GetExtendedBytes(buffer, ref index);
                    AsciiVif = GetAsciiVif(buffer, ref index);
                    DataCode = GetDataBlockInfo(Dif, buffer, ref index);
                }
                Data = MBusHelper.CopyPart(buffer, index, DataCode.Lenght);
                index += DataCode.Lenght;
                Valid = true;
            }
            catch (Exception ex)
            {
                InfoReport = "Error reading MBus Data Record: " + ex.Message;
                index++;
            }
        }

        #region Private static methods

        private static byte[] GetExtendedBytes(byte[] buffer, ref int index)
        {
            int cursor = 0;
            while (MBusHelper.IsBitSet(buffer[index + cursor], 7))
                cursor++;
            byte[] result = MBusHelper.CopyPart(buffer, index, cursor + 1);
            index += cursor + 1;
            return result;
        }

        private string GetAsciiVif(byte[] buffer, ref int index)
        {
            string result = null;
            if (Vif == 0x7C)
            {
                int len = buffer[index++];
                result = Encoding.ASCII.GetString(buffer, index, len).Reverse().ToString();
                index += len;
            }
            return result;
        }

        private static MBusDataCode GetDataBlockInfo(byte dif, byte[] buffer, ref int index)
        {
            MBusDataCode result;
            Tuple<string, MBusDataCodingType, int> difCode = DIFCoding[dif & 0x0F];
            //m_CODING_MEANING = difCode.Item1;
            if (difCode.Item2 != MBusDataCodingType.Temp)
                result = new MBusDataCode(difCode.Item2, difCode.Item3);
            else
            {
                int LVAR = buffer[index++];
                if (LVAR <= 0xBF)
                    result = new MBusDataCode(MBusDataCodingType.String, LVAR);
                else if (LVAR <= 0xC9)
                    result = new MBusDataCode(MBusDataCodingType.BCD, LVAR - 0xC0);
                else if (LVAR <= 0xD9)
                    result = new MBusDataCode(MBusDataCodingType.NBCD, LVAR - 0xD0);
                else if (LVAR <= 0xEF)
                    result = new MBusDataCode(MBusDataCodingType.Array, LVAR - 0xE0);
                else if (LVAR <= 0xF4)
                    result = new MBusDataCode(MBusDataCodingType.Array, (LVAR - 0xEC) * 4);
                else if (LVAR == 0xF5)
                    result = new MBusDataCode(MBusDataCodingType.Array, 48);
                else if (LVAR == 0xF6)
                    result = new MBusDataCode(MBusDataCodingType.Array, 64);
                else
                    throw new Exception("Reserved LVAR value use");
            }
            return result;
        }

        //Per ora gestiamo solo il caso 0x0F. Il valore 0x1F indicherebbe che il messaggio non è completo (risposta a blocchi)
        private bool IsManufacturerSpecificUnstructuredData(byte dif)
        {
            return (dif & 0x0F) == 0x0F;
        }


        public static readonly Tuple<string, MBusDataCodingType, int>[] DIFCoding = new Tuple<string, MBusDataCodingType, int>[]
        {
            new Tuple<string, MBusDataCodingType, int>("No Data", MBusDataCodingType.None, 0 ),
            new Tuple<string, MBusDataCodingType, int>("8 Bit Integer", MBusDataCodingType.Integer, 1),
            new Tuple<string, MBusDataCodingType, int>("16 Bit Integer", MBusDataCodingType.Integer, 2),
            new Tuple<string, MBusDataCodingType, int>("24 Bit Integer", MBusDataCodingType.Integer, 3),
            new Tuple<string, MBusDataCodingType, int>("32 Bit Integer", MBusDataCodingType.Integer, 4),
            new Tuple<string, MBusDataCodingType, int>("32 Bit Real (Double)", MBusDataCodingType.Real, 4),
            new Tuple<string, MBusDataCodingType, int>("48 Bit Integer", MBusDataCodingType.Integer, 6),
            new Tuple<string, MBusDataCodingType, int>("64 Bit Integer", MBusDataCodingType.Integer, 8),
            new Tuple<string, MBusDataCodingType, int>("Selection For Readout", MBusDataCodingType.None, 0),
            new Tuple<string, MBusDataCodingType, int>("2 BCD", MBusDataCodingType.BCD, 1),
            new Tuple<string, MBusDataCodingType, int>("4 BCD", MBusDataCodingType.BCD, 2),
            new Tuple<string, MBusDataCodingType, int>("6 BCD", MBusDataCodingType.BCD, 3),
            new Tuple<string, MBusDataCodingType, int>("8 BCD", MBusDataCodingType.BCD, 4),
            new Tuple<string, MBusDataCodingType, int>("Variable Length", MBusDataCodingType.Temp, 0),
            new Tuple<string, MBusDataCodingType, int>("12 BCD", MBusDataCodingType.BCD, 6),
            new Tuple<string, MBusDataCodingType, int>("Special Function", MBusDataCodingType.Temp, -1)
        };

        #endregion
        public class MBusDataCode
        {
            public readonly MBusDataCodingType Type;
            public readonly int Lenght;

            public MBusDataCode(MBusDataCodingType Type, int Lenght)
            {
                this.Type = Type;
                this.Lenght = Lenght;
            }
        }
    }

    public enum MBusDataCodingType
    {
        None,
        Integer,
        Real,
        BCD,
        String,
        NBCD,
        Array,  //Binary number che non entrano inun Int64
        Temp,   //Informazione da ricavare dalla LVAR (Table 5)
        Custom  //Manufactured Unstructured Data
    }
}
