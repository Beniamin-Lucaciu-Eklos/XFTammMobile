using SACObjects.Abstractions;
using System;
using System.Linq;

namespace SACObjects.Communications
{
    public class MBusDataInformationBlock
    {
        public int STORAGE_NUMBER { get; set; }
        public int TARRIF { get; set; }      //X usi futuri
        public int DEVICE_SUB_UNIT { get; set; }         //X usi futuri
        public FunctionField FUNCTION_FIELD;
        public object DATA_FIELD { get; set; }
        public int DataLenght { get; protected set; }

        public MBusDataInformationBlock(MBusDataRecord DataRecord)
        {
            STORAGE_NUMBER = GetStorageNumber(DataRecord.Dib);
            TARRIF = GetTariff(DataRecord.Dib);
            DEVICE_SUB_UNIT = GetSubUnit(DataRecord.Dib);
            FUNCTION_FIELD = GetFunctionField(DataRecord.Dif);
            DATA_FIELD = GetData(DataRecord.DataType, DataRecord.DataBlock);
            DataLenght = DataRecord.DataBlock.Length;
        }

        private static int GetStorageNumber(byte[] DIB)
        {
            int result = 0;
            for (int i = 1; i < DIB.Length; i++)
                result = (result << 4) + (DIB[i] & 0x0F);
            result = (result << 1);
            if (MBusHelper.IsBitSet(DIB[0], 6))
                result++;
            return result;
        }
        private static int GetTariff(byte[] DIB)
        {
            int result = 0;
            for (int i = 1; i < DIB.Length; i++)
                result = (result << 2) + (DIB[i] & 0x30 >> 4);
            return result;
        }
        private static int GetSubUnit(byte[] DIB)
        {
            int result = 0;
            for (int i = 1; i < DIB.Length; i++)
                result = (result << 1) + (MBusHelper.IsBitSet(DIB[i], 6) ? 1 : 0);
            return result;
        }
        private static FunctionField GetFunctionField(byte DIF)
        {
            return (FunctionField)((DIF & 0x30) >> 4);
        }
        public static object GetData(MBusDataCodingType Type, byte[] DataBlock)
        {
            switch (Type)
            {
                case MBusDataCodingType.None:
                    return null;    //Verificare che vada bene
                case MBusDataCodingType.Integer:
                    return GetIntegerValue(DataBlock);
                case MBusDataCodingType.Real:
                    return GetRealValue(DataBlock);
                case MBusDataCodingType.BCD:
                    return GetBCDValue(DataBlock);
                case MBusDataCodingType.String:
                    return StringByteHelper.ByteArrayToString(DataBlock);
                case MBusDataCodingType.NBCD:
                    return GetNBCDValue(DataBlock);
                case MBusDataCodingType.Array:
                    return DataBlock.Reverse().ToArray();
                case MBusDataCodingType.Temp:
                    throw new ArgumentException("Non dovrei passare mai di qui");
                case MBusDataCodingType.Custom:
                    return DataBlock;
            }
            return null;
        }
        private static object GetIntegerValue(byte[] DataBlock)
        {
            int n = DataBlock.Length;
            if (n == 1)
                return GetInt8Value(DataBlock);
            if (n == 2)
                return GetInt16Value(DataBlock, 0);
            if (n == 3)
                return GetInt24Value(DataBlock);
            if (n == 4)
                return GetInt32Value(DataBlock, n);
            if (n > 4 && n <= 8)
                return GetInt64Value(DataBlock, n);
            throw new OverflowException("Too many bytes for an Integer number");
        }

        private static int GetInt8Value(byte[] DataBlock)
        {
            return (int)DataBlock[0];
        }

        private static int GetInt16Value(byte[] DataBlock, int n)
        {
            return (int)BitConverter.ToInt16(DataBlock, n);
        }

        private static int GetInt24Value(byte[] DataBlock)
        {
            return ((DataBlock[2] << 16) | (DataBlock[1] << 8) | DataBlock[0]);
        }


        private static int GetInt32Value(byte[] DataBlock, int n)
        {
            int result = 0;
            for (int i = (n - 1); i >= 0; i--)
                result = (result << 8) | DataBlock[i];
            return result;
        }


        private static Int64 GetInt64Value(byte[] DataBlock, int n)
        {
            Int64 result = 0;
            for (int i = 0; i < n; i++)
                result = (result << 8) | DataBlock[i];
            return result;
        }
        private static double GetRealValue(byte[] DataBlock)
        {
            if (DataBlock.Length == 4)
                return (double)BitConverter.ToSingle(DataBlock, 0); // 32 bit real Info
            throw new OverflowException("Wrong number of bytes for real number");
        }
        private static object GetBCDValue(byte[] DataBlock)
        {
            int n = DataBlock.Length;
            if (n < 9)
                return BcdHelper.MBus.LongUnpack(DataBlock);
            else
                return BcdHelper.MBus.Unpack(DataBlock);

        }
        private static object GetNBCDValue(byte[] DataBlock)
        {
            if (DataBlock.Length < 6)
                return -BcdHelper.MBus.Unpack(DataBlock);
            else
                return -BcdHelper.MBus.LongUnpack(DataBlock);
        }

        /*---------------------------------------------*/

        public enum StorageNumberInfo
        {
            ACTUAL = 0,      // --> Actual
            UNDEFINED_2 = 2,   // --> Undefined
            UNDEFINED_3 = 3,   // .....
            UNDEFINED_4 = 4,   // .....
            UNDEFINED_5 = 5,   // .....
            UNDEFINED_6 = 6,   // .....
            UNDEFINED_7 = 7,   // .....
            HISTORICAL = 8,  // --> Historical
            BILING = 9,      // --> Billing caso Madd
        }
    }
    public enum FunctionField
    {
        Istantaneaous = 0,
        Max = 1,
        Min = 2,
        Error = 3,
        SpecialW = 22,
    }

}


