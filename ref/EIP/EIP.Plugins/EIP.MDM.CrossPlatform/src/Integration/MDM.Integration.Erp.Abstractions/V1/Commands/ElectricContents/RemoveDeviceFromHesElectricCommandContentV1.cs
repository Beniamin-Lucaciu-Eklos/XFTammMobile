using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    /// <summary>
    /// Content about command request of type "Remove device from hes", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class RemoveDeviceFromHesElectricCommandContentV1 : IRemoveDeviceFromHesCommandContentV1
    {
        /// <summary>
        /// Device serial number
        /// </summary>
        public string DeviceSerialNumber { get; set; }

        /// <summary>
        /// Execution date
        /// </summary>
        public DateTime? WorkForceExecutionTimestamp { get; set; }

        /// <summary>
        /// Company Code
        /// </summary>
        public string CompanyCode { get; set; }

        /// <summary>
        /// Device Status word
        /// </summary>
        public string StatusWord { get; set; }

        /// <summary>
        /// Device Extended Status word
        /// </summary>
        public string ExtendedStatusWord { get; set; }

        /// <summary>
        /// Device Extended Status word 2
        /// </summary>
        public string ExtendedStatusWord2 { get; set; }

        /// <summary>
        /// Device Extended Status word 3
        /// </summary>
        public string ExtendedStatusWord3 { get; set; }
    }
}
