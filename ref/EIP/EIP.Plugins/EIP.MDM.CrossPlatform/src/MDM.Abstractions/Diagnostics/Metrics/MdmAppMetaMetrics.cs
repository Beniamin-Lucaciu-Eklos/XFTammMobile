using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    public interface IMdmAppMetaMetrics
    {
        IMdmMetricCounter<int> AppInfo { get; }
    }

    [ExcludeFromCodeCoverage]
    public class MdmAppMetaMetrics : IMdmAppMetaMetrics
    {
        public const string MetaMetricsScopeName = "x-info-app-";
        public const string MetaMetricsScopeVersion = "1.0";
        public const string AppInfoMetricName = "MDM";

        public IMdmMetricCounter<int> AppInfo { get; set; }
    }
}
