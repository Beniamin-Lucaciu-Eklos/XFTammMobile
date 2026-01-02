using SACObjects.Communications.DataManagers;
using System;
using System.Diagnostics;
using System.Globalization;
using TammMobile.Core;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms;
using Tsm.Dlms.Type;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace TammMobile.Comm.Dlms.Helpers
{
    public static class DLMSHelper
    {
        public static byte[] SwapItronGallusNetHSystemTitle(byte[] remoteAddress)
        {
            byte[] swapped = new byte[remoteAddress.Length];
            Array.Copy(remoteAddress, swapped, remoteAddress.Length);

            byte tmp = swapped[0];
            swapped[0] = swapped[1];
            swapped[1] = tmp;

            for (int i = 0; i < 2; ++i)
            {
                tmp = swapped[i + 2];
                swapped[i + 2] = swapped[5 - i];
                swapped[5 - i] = tmp;
            }

            return swapped;
        }

        public static DlmsDateTime GetTSMDateTimeForSafeDateTimeConversion(byte[] content)
        {
            DlmsDateTime dtSafe = null;

            try
            {
                dtSafe = new DlmsDateTime(content);
            }
            catch (Exception ex)
            {
                Trace.WriteLine(DateTime.Now.ToString("yyyyMMdd hh:mm:ss") + " " + ex.Message);
                return null;
            }

            return dtSafe;
        }

        public static byte[] ComposeDestination(string ipAddress, string port)
        {
            byte[] newArray = new byte[9];
            string[] dest = null;

            newArray[0] = newArray[1] = 1;
            newArray[2] = 0;

            if (!string.IsNullOrEmpty(ipAddress))
                dest = ipAddress.Split('.');

            int i = 3;

            foreach (string item in dest)
                newArray[i++] = (byte)((Convert.ToInt32(item, CultureInfo.InvariantCulture)) & 0xFF);

            if (!port.IsNullOrWhiteSpace())
            {
                newArray[i++] = (byte)(Convert.ToInt32(port, CultureInfo.InvariantCulture) % 256);
                newArray[i++] = (byte)(Convert.ToInt32(port, CultureInfo.InvariantCulture) / 256);
            }
            return newArray;
        }

        public static byte[] ComposeNBioTDestinationForSamgasGen2(string ipAddress, string port)
        {
            byte[] newArray = new byte[9];
            string[] dest = null;

            newArray[0] = newArray[1] = 1;
            newArray[2] = 0;

            if (!string.IsNullOrEmpty(ipAddress))
                dest = ipAddress.Split('.');

            int i = 3;

            foreach (string item in dest)
                newArray[i++] = (byte)((Convert.ToInt32(item, CultureInfo.InvariantCulture)) & 0xFF);

            if (!port.IsNullOrWhiteSpace())
            {
                newArray[i++] = (byte)(Convert.ToInt32(port, CultureInfo.InvariantCulture) / 256);
                newArray[i++] = (byte)(Convert.ToInt32(port, CultureInfo.InvariantCulture) % 256);
            }
            return newArray;
        }

        public static DlmsDateTime ConvertRawClockDataToTSMDateTime(object value)
        {
            byte[] content = (byte[])value;
            return new DlmsDateTime(content);
        }

        public static DateTime? ConvertRawClockDataToDateTime(object value)
        {
            try
            {
                return ConvertRawClockDataToTSMDateTime(value).Value.ToDateTime();
            }
            catch
            {
                return null;
            };
        }

        public static DlmsSelectiveAccessDescriptor GetDateTimeSelectiveAccessDescriptor(DateTime from, DateTime to)
        {
            const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

            DlmsData classID = new DlmsLongUnsigned(8);
            DlmsData logicalName = new DlmsOctetString(DlmsObject.LogicalNameByteArray(DlmsObjectId.Date_Time));
            DlmsData attrIndex = new DlmsInteger(2);
            DlmsData dataIndex = new DlmsLongUnsigned(0);
            DlmsData restrictObj = new DlmsStruct(classID, logicalName, attrIndex, dataIndex);

            DlmsData startValue = DlmsDateTimeHelper.DateTimeToDlmsOctetString(from);
            DlmsData endValue = DlmsDateTimeHelper.DateTimeToDlmsOctetString(to);

            DlmsData selectValue = new DlmsArray();
            DlmsStruct parameter = new DlmsStruct(restrictObj, startValue, endValue, selectValue);

            return new DlmsSelectiveAccessDescriptor(selector, parameter);
        }

        public static DlmsSelectiveAccessDescriptor GetIndexSelectiveAccessDescriptor(DlmsObjectId objectId, ushort from, ushort to)
        {
            //TMBL [CR_EMANUELE] TBD check if works and if RANGE_DESCRIPTOR should be ENTRY
            const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

            DlmsData eventLogbookCounterDef = new DlmsStruct(new DlmsData[] {
                                                                new DlmsLongUnsigned(1),
                                                                new DlmsOctetString(DlmsObject.LogicalNameByteArray(objectId)),
                                                                new DlmsInteger(2),
                                                                new DlmsLongUnsigned(0) });

            DlmsData parameter = new DlmsStruct(new DlmsData[] {eventLogbookCounterDef,
                                                   new DlmsLongUnsigned(from),
                                                   new DlmsLongUnsigned(to),
                                                   new DlmsArray() });

            return new DlmsSelectiveAccessDescriptor(selector, parameter);
        }
    }
}
