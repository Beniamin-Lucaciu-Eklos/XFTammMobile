using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CommandInfoV1 : CommandBaseInfoV1
    {
        /// <summary>
        /// Resource Id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Code
        /// </summary>
        [TrnMap(MdmProperty.Code)]
        public string Code { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Supply point code
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointCode)]
        public string SupplyPointCode { get; set; }

        /// <summary>
        /// Device serial number
        /// </summary>
        [TrnMap(MdmProperty.DeviceSerialNumber)]
        [Obsolete("Use ExternalId of Target property")]
        public string DeviceSerialNumber { get; set; }

        /// <summary>
        /// E.g. Installed device serial number for all Substituion commands
        /// </summary>
        [TrnMap(MdmProperty.AdditionalDeviceSerialNumber)]
        public string AdditionalDeviceSerialNumber { get; set; }

        /// <summary>
        /// E.g. Installed device id for all Substituion commands
        /// </summary>
        [TrnMap(MdmProperty.AdditionalDeviceId)]
        public string AdditionalDeviceId { get; set; }

        /// <summary>
        /// Target of command
        /// </summary>
        [TrnMap(MdmProperty.Target)]
        public CommandTargetV1 Target { get; set; }
    }
}
