using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles
{
    /// <summary>
    /// A company profile (main info)
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CompanyProfileReducedV1 : ITrnDto
    {
        /// <summary>
        /// Id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Kind
        /// </summary>
        [TrnMap(MdmProperty.Kind)]
        public TrnEnum<MdmCompanyProfileKind> Kind { get; set; }

        /// <summary>
        /// Number of linked companies
        /// </summary>
        [TrnMap(MdmProperty.LinkedCompaniesSize)]
        public int LinkedCompaniesSize { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id)
                .Add(nameof(Description), Description)
                .AddIf(() => nameof(Kind), Kind?.Value);
        }
    }
}