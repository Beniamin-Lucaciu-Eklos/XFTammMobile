using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CommandTargetV1 : ITrnDto
    {
        /// <summary>
        /// External Id of the command target (e.g. device serial number for meter) 
        /// </summary>
        [TrnMap(MdmProperty.ExternalId)]
        public string ExternalId { get; set; }

        /// <summary>
        /// Target Id (e.g. device id for meter) 
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Kin of target (e.g. meter, see <see cref="MdmCommandTargetKind"/> for managed items)
        /// </summary>
        [TrnMap(MdmProperty.Kind)]
        public TrnEnum<MdmCommandTargetKind> Kind { get; set; }
    }
}
