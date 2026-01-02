using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CompanySettingV1Filters
    {
        public TrnStringFilter CompanyId { get; set; }

        public TrnStringFilter CompanyInternalId { get; set; }

        public TrnStringArrayFilter Param { get; set; }
    }
}