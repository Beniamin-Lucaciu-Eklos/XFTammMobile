using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TammMobile.Core;

namespace TammMobile.Comm.Dlms.Types.General
{
    public class IskraMT880DateTimeHelper
    {
        public static Tsm.Dlms.Type.DlmsData getNeverDateTimeIntervalTypedValue()
        {
            byte[] dlmsOctString = BitConverter.GetBytes(getNeverDateTime().Ticks);

            return new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsOctetString(dlmsOctString),
                                                new Tsm.Dlms.Type.DlmsOctetString(dlmsOctString));
        }

        public static DateTime getNeverDateTime()
        {
            //TODO: DateTimeKind.Unspecified che numero darà? boh...
            DateTime never = new DateTime(2184, 8, 8, 8, 8, 8, 0, DateTimeKind.Unspecified);

            return never;
        }

        public static string dateTimeToLongDateTimeString(byte[] byDate)
        {
            DateTime dtDLMS = new DateTime(byDate[0], byDate[1], byDate[2], byDate[3], byDate[4], byDate[5]);
            DateTime dt = new DateTime(dtDLMS.Year, dtDLMS.Month-1, dtDLMS.Day, dtDLMS.Hour, dtDLMS.Minute, dtDLMS.Second);

			return dt.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);

		}

		public static string dateTimeToShortTimeString(byte[] byDate)
		{

			DateTime dtDLMS = new DateTime(byDate[0], byDate[1], byDate[2], byDate[3], byDate[4], byDate[5]);
			DateTime dt = new DateTime(dtDLMS.Year, dtDLMS.Month - 1, dtDLMS.Day, dtDLMS.Hour, dtDLMS.Minute, dtDLMS.Second);

			return dt.ToString("HHmm");
		}

		public static string timeToShortTimeString(byte[] byTime)
		{
            
			DateTime dtDLMS = new DateTime(1970, 1, 1, byTime[0], byTime[1], byTime[2]);
			String tDB = timeToShortTimeString(dtDLMS);
			return tDB;
		}

		public static string timeToShortTimeString(DateTime tDLMS)
		{
			if (tDLMS.Minute < 0)
				tDLMS = new DateTime(1970, 1, 1, tDLMS.Hour, 0, tDLMS.Second);
			String tDB = timeToShortTimeString(tDLMS.Hour, tDLMS.Minute);
			return tDB;
		}

		public static string timeToShortTimeString(byte hour, byte minute)
		{
			DateTime dt = new DateTime(1970, 1, 1, hour, minute, 0);

			return dt.ToString("HHmm");
		}

		public static string timeToShortTimeString(int hour, int minute)
		{
			DateTime dt = new DateTime(1970, 1, 1, hour, minute, 0);

			return dt.ToString("HHmm");
		}
	}
}
