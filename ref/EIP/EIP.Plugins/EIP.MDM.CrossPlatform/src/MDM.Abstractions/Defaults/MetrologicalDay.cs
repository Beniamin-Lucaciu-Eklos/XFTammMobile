using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Defaults
{
    public static class MetrologicalDay
    {
        public static int DefaultEndOfConventionalMetrologicalElectricDayHour = 0;
        public static int DefaultEndOfConventionalMetrologicalGasDayHour = 6;
        public static int DefaultEndOfConventionalMetrologicalWaterDayHour = 0;

        public static int GetEndOfConventionalMetrologicalDayHour(MdmServiceKind serviceKind, CompanyV1 company)
        {
            switch (serviceKind)
            {
                case MdmServiceKind.Electric:
                    return (int)(company?.EndOfElectricDay?.TotalHours ?? DefaultEndOfConventionalMetrologicalElectricDayHour);
                case MdmServiceKind.Gas:
                    return (int)(company?.EndOfGasDay?.TotalHours ?? DefaultEndOfConventionalMetrologicalGasDayHour);
                case MdmServiceKind.Water:
                    return (int)(company?.EndOfWaterDay?.TotalHours ?? DefaultEndOfConventionalMetrologicalWaterDayHour);
                default:
                    return 0;
            }
        }
    }
}
