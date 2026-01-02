using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security
{
    /// <summary>
    /// Filters for Device Security Keys
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceSecurityKeysV1Filters
    {
        /// <summary>
        /// Filter Device Serial Number: only Equal mode is supported
        /// </summary>
        public TrnStringFilter DeviceSerialNumber { get; set; }
        /// <summary>
        /// Filter Supply Point code: only Equal mode is supported
        /// </summary>
        public TrnStringFilter SupplyPointCode { get; set; }
        /// <summary>
        /// Filter Kind: only Equal mode is supported
        /// </summary>
        public TrnEnumArrayFilter<MdmSecurityKeyKind> Kind { get; set; }
        /// <summary>
        /// Filter Remote reading Id: only Equal mode is supported
        /// </summary>
        public TrnStringFilter RemoteReadingId { get; set; }
    }
}