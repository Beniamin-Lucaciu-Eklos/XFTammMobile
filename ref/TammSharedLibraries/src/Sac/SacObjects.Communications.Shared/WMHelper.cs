using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SACObjects.Communications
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
