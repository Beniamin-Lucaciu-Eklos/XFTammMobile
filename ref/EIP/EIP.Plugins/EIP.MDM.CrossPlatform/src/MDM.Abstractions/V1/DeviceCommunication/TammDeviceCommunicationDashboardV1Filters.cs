using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class TammDeviceCommunicationDashboardV1Filters : ITrnFilters
    {
        public TrnEnumArrayFilter<TammDeviceCommunicationChartType> ChartType { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
