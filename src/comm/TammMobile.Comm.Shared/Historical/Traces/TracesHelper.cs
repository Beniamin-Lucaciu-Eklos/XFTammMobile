using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace TammMobile.Comm.Shared.Traces
{
    public static class TracesHelper
    {
        public static DateTime GetDayStartDateTimeForQuarterHoursDownload(DateTime dt)
        {
            int minutes;

            if (dt.Minute <= 15)
                minutes = 15;
            else if (dt.Minute > 15 && dt.Minute <= 30)
                minutes = 30;
            else if (dt.Minute > 30 && dt.Minute <= 45)
                minutes = 45;
            else
                minutes = 60;

            var startTime = dt.Date.AddHours(dt.Hour).AddMinutes(minutes);//.AddMinutes(15);
            return startTime;
        }

        public static DateTime GetDayEndDateTimeForQuarterHoursDownload(DateTime dt)
        {
            var endTime = dt.Date.AddDays(1).AddMinutes(15).AddSeconds(-1);
            return endTime;
        }
    }
}
