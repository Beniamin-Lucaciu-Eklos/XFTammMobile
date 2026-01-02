using SACObjects.Communications.DataManagers;
using System.Collections.Generic;
using Tsm.Dlms.Type;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Helper
{
    public static class DlmsConversions
    {
        public static DlmsReceivedData CreateDlmsReceivedData(DlmsDataType tmpDlmsDataType, DlmsData[] dlmsDataValue)
        {
            DlmsValueAndType Val = ParseDlmsData(tmpDlmsDataType, dlmsDataValue);
            return new DlmsReceivedData(Val);
        }

        public static DlmsReceivedData CreateDlmsReceivedData(DlmsData dlmsDataValue)
        {
            DlmsValueAndType Val = ParseDlmsData(dlmsDataValue);
            return new DlmsReceivedData(Val);
        }

        private static DlmsDataType mapDataType(TsmType tsmType)
        {
            DlmsDataType retVal = DlmsDataType.DontCare;

            if (!System.Enum.TryParse(tsmType.ToString(), out retVal))
            {
                switch (tsmType)
                {
                    case TsmType.Null:
                        retVal = DlmsDataType.NullData;
                        break;

                    case TsmType.OctectString:
                        retVal = DlmsDataType.OctetString;
                        break;

                    case TsmType.Utf8String:
                        break;

                    case TsmType.Struct:
                        retVal = DlmsDataType.Structure;
                        break;
                }
            }
            return retVal;
        }

        private static DlmsValueAndType ParseDlmsData(DlmsDataType tmpDlmsDataType, DlmsData[] dlmsDataValue)
        {
            List<DlmsValueAndType> valueList = new List<DlmsValueAndType>();
            foreach (DlmsData ddata in dlmsDataValue)
            {
                valueList.Add(ParseDlmsData(ddata));
            }
            return new DlmsValueAndType(tmpDlmsDataType, valueList.ToArray());
        }

        private static DlmsValueAndType ParseDlmsData(DlmsData dlmsData)
        {
            DlmsDataType tmpDlmsDataType = mapDataType(dlmsData.Type);
            object tmpVal = dlmsData.Value;

            if ((tmpDlmsDataType == DlmsDataType.Array) ||
                (tmpDlmsDataType == DlmsDataType.Structure) ||
                (tmpDlmsDataType == DlmsDataType.CompactArray))
            {
                DlmsData[] multiVal = dlmsData.Value as DlmsData[];
                List<DlmsValueAndType> valueList = new List<DlmsValueAndType>();
                foreach (DlmsData ddata in multiVal)
                {
                    valueList.Add(ParseDlmsData(ddata));
                }
                tmpVal = valueList.ToArray();
            }

            return new DlmsValueAndType(tmpDlmsDataType, tmpVal);
        }
    }
}
