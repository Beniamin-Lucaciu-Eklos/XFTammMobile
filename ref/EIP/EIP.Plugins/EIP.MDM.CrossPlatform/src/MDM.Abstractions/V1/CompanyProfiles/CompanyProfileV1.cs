using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles
{
    /// <summary>
    /// A company profile
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CompanyProfileV1 : CompanyProfileReducedV1
    {
        public CompanyProfileV1() { }

        public CompanyProfileV1(CompanyProfileReducedV1 companyProfileMainInfoV1)
        {
            Id = companyProfileMainInfoV1.Id;
            Description = companyProfileMainInfoV1.Description;
            Kind = companyProfileMainInfoV1.Kind;
            LinkedCompaniesSize = companyProfileMainInfoV1.LinkedCompaniesSize;
        }

        [TrnMap(MdmProperty.LinkedCompanies)]
        public IEnumerable<CompanyV1> LinkedCompanies { get; set; }
    }
}
