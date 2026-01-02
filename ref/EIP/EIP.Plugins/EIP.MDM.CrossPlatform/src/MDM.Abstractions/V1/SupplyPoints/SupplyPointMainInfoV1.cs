using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyPointMainInfoV1 : ITrnDto
    {
        /// <summary>
        /// Resource Id.
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// PdM code.
        /// Mandatory in POST and PUT.
        /// Length lower than 16 digits.
        /// </summary>
        [TrnMap(MdmProperty.Code)]
        public string Code { get; set; }

        /// <summary>
        /// Master PdM code (equal to Code field if the resource is a master PdM).
        /// Mandatory in POST and PUT.
        /// Length lower than 16 digits.
        /// </summary>
        [TrnMap(MdmProperty.MasterCode)]
        public string MasterCode { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id).Add(nameof(Code), Code).Add(nameof(MasterCode), MasterCode);
        }
    }
}