using SACObjects.Abstractions.SharedHelpers;
using TammMobile.Core;

namespace TammMobile.Comm.Shared.Helpers
{
    public static class SacHelper
    {
        public const int DefaultCtrPacketSize = 142;

        public static TimeZoneHelper.Zone KnownTimeZoneValueToSacZone(KnownTimeZoneValue knownTimeZone)
        {
            short deviation = knownTimeZone.GetTimeZoneDeviation();
            switch (deviation)
            {
                case -360:
                    return TimeZoneHelper.Zone.Central_Standard_Time_Mexico;
                case -240:
                    return TimeZoneHelper.Zone.SA_Western_Standard_Time;
                case -180:
                    return TimeZoneHelper.Zone.Argentina_Standard_Time;
                case -120:
                    return TimeZoneHelper.Zone.UTC;
                case 0:
                    return TimeZoneHelper.Zone.GMT_Standard_Time;
                case 60:
                    return TimeZoneHelper.Zone.Central_Europe_Standard_Time;
                case 120:
                    return TimeZoneHelper.Zone.East_Europe_Standard_Time;
                case 180:
                    return TimeZoneHelper.Zone.Russian_Standard_Time;
                case 210:
                    return TimeZoneHelper.Zone.Iran_Standard_Time;
                case 300:
                    return TimeZoneHelper.Zone.West_Asia_Standard_Time;
                case 420:
                    return TimeZoneHelper.Zone.SE_Asia_Standard_Time;
                case 480:
                    return TimeZoneHelper.Zone.China_Standard_Time;
                default:
                    return TimeZoneHelper.Zone.West_Europe_Standard_Time;
            }

        }
    }
}
