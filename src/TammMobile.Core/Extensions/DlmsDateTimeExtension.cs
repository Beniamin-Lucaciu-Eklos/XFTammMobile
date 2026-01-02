using System;
using Tsm.Dlms.Type;

namespace TammMobile.Core
{
    public static class DlmsDateTimeExtensionxtensions
    {
        public static DateTime ToDateTime(this DlmsDateTimeValue v)
        {
            if ((int)v.Hour != (int)DlmsDateTimeConstants.Hour_NotSpecified &&
                (int)v.Minute != (int)DlmsDateTimeConstants.Minute_NotSpecified &&
                (int)v.Second != (int)DlmsDateTimeConstants.Second_NotSpecified &&
                (int)v.Hundred != (int)DlmsDateTimeConstants.Hundred_NotSpecified &&
                (int)v.Deviation != (int)DlmsDateTimeConstants.Deviation_NotSpecified)
            {
                return new DateTime((int)v.Year, (int)v.Month, (int)v.DayOfMonth, (int)v.Hour, (int)v.Minute, (int)v.Second, (int)v.Hundred * 10, DateTimeKind.Local);
            }
            
            throw new IndexOutOfRangeException("Hour, Minute, Second, Hundredths, and/or Deviation are out of the allowed ranges for exact values");
        }
    }

}
