using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Meters
{
    /// <summary>
    /// Filters of the supply Point
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MeterV1Filters
    {
        public TrnStringFilter Id { get; set; }
        public TrnStringFilter CompanyId { get; set; }
        public TrnEnumFilter<MdmServiceKind> ServiceKind { get; set; }
    }
}