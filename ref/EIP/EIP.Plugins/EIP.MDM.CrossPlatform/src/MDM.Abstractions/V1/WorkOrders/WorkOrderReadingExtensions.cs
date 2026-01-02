using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public static class WorkOrderReadingExtensions
    {
        public static double ComputeReadingValueTotal(this WorkOrderReadingElectricContentV1 woContent)
        {
            double tot = ReadingsExtensions.ComputeTotalValue(woContent.ValueRate1, woContent.ValueRate2, woContent.ValueRate3, woContent.ValueRate4, woContent.ValueRate5, woContent.ValueRate6);
            return tot;
        }

        public static double ComputeMaxReadingValue(this WorkOrderReadingElectricContentV1 woContent)
        {
            double max = ReadingsExtensions.ComputeMaxValue(woContent.ValueRate1, woContent.ValueRate2, woContent.ValueRate3, woContent.ValueRate4, woContent.ValueRate5, woContent.ValueRate6);
            return max;
        }
    }
}
