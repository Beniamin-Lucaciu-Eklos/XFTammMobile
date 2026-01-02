using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Dashboard
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class TammDashboardV1
    {
        public List<TammDashboardAttributeInfoV1> Rows { get; set; }
        public List<TammDashboardAttributeInfoV1> Columns { get; set; }
        public List<TammDashboardAttributeInfoV1> Filters { get; set; }
        public List<TammDashboardRowV1> Data { get; set; }
    }

}
