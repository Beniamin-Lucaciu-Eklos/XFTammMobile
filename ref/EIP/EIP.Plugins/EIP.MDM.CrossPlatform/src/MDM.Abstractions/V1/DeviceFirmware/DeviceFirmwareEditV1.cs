using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceFirmwareEditV1 : ITrnDto
    {
        /// <summary>
        /// Resource Id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Protocol used by Hes for the communication (manufacturer)
        /// </summary>
        [TrnMap(MdmProperty.HesProtocolCode)]
        public string HesProtocolCode { get; set; }

        /// <summary>
        /// Additional Information
        /// </summary>
        [TrnMap(MdmProperty.AdditionalInfo)]
        public DeviceFirmwareAdditionalInfoV1 AdditionalInfo { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id).Add(nameof(Description), Description).Add(nameof(HesProtocolCode), HesProtocolCode);
        }
    }
}
