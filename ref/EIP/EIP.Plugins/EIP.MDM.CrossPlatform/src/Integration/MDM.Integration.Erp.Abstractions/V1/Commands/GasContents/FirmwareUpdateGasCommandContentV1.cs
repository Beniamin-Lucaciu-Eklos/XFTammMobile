using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.GasContents
{
    /// <summary>
    /// Content about command request of type "Firmware update", with Gas service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class FirmwareUpdateGasCommandContentV1
    {
        /// <summary>
        /// Firmware filename
        /// </summary>
        public string DeviceFirmwareFileName { get; set; }
        /// <summary>
        /// Activation Date
        /// </summary>
        public DateTime? ActivationDate { get; set; }
    }
}
