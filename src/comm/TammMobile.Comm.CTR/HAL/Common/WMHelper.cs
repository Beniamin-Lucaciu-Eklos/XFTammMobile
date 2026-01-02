using System;

namespace TammMobile.Comm.Ctr.HAL.Common
{
    public static class WMHelper
    {
        public static double Truncate(double d)
        {
            return Math.Truncate(d);
        }

        public static Array GetValues(Type enumType)
        {
            return Enum.GetValues(enumType);
        }
    }
}
