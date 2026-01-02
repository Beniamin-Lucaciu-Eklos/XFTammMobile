using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwCustomReports
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwCustomReportV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        [TrnMap(MdmProperty.SupportedFilters)]
        public TrnEnumCollection<MdmCustomReportFilter> SupportedFilters { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id).Add(nameof(Description), Description);
        }
    }
}