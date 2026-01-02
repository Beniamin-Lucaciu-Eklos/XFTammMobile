using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Work order execution strategy code
    /// </summary>
    [ExcludeFromCodeCoverage]
    public abstract class MdmWorkOrderExecutionStrategyCode
    {
        public const string ResourcePrefix = nameof(MdmWorkOrderExecutionStrategyCode);

        public const string FirstGenerationElectricDevice = "FirstGenerationElectricDevice";

        public const string SecondGenerationElectricDevice = "SecondGenerationElectricDevice";

        public const string RetrieveDataFromStorageOrDefault = "RetrieveDataFromStorageOrDefault";

        public const string RetrieveDataFromDeviceOnly = "RetrieveDataFromDeviceOnly";

        public const string SecondGenerationMeasurementReprogrammingForFirstGenerationElectricDevice = "SecondGenerationMeasurementReprogrammingForFirstGenerationElectricDevice";
    }

    public static class MdmWorkOrderExecutionStrategyCodeExtensions
    {
        public static string GetWorkOrderExecutionStrategyCodeResource(this string executionStrategyCode, ITrnResourcesService manager, CultureInfo culture)
        {
            string executionStrategyCodeResource = manager.GetConstantResource(MdmWorkOrderExecutionStrategyCode.ResourcePrefix, executionStrategyCode, culture);
            return executionStrategyCodeResource;
        }
    }
}