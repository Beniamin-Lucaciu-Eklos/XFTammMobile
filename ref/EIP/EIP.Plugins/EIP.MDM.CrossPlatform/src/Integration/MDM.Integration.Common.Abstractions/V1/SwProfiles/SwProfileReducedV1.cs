using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles
{
    /// <summary>
    /// A sw profile
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwProfileReducedV1 : ITrnDto
    {
        /// <summary>
        /// Id of sw profile
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Description of sw profile
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Application of sw profile
        /// </summary>
        [TrnMap(MdmProperty.Application)]
        public TrnEnum<TrnApplicationKind> Application { get; set; }

        /// <summary>
        /// Kind of sw profile
        /// </summary>
        [TrnMap(MdmProperty.Kind)]
        public TrnEnum<MdmSwProfileKind> Kind { get; set; }

        /// <summary>
        /// Company of sw profile <see cref="CompanyMainInfoV1"/> (TODO RIVEDERE)
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id).Add(nameof(Description), Description);
        }
    }
}