using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices
{
    /// <summary>
    /// Wfm Filters for Device Security Keys
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class DeviceSecurityKeysV1WfmFilters : ITrnFilters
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
        /// Filter for force default keys
        /// </summary>
        public TrnBooleanFilter ForceDefaultKeys { get; set; }
        /// <summary>
        /// Filter for search specific security keys
        /// </summary>
        public TrnEnumArrayFilter<MdmSecurityKeyKind> Kind { get; set; }
        /// <summary>
        /// Filter Remote reading Id: only Equal mode is supported
        /// </summary>
        public TrnStringFilter RemoteReadingId { get; set; }
        /// <summary>
        /// Hes protocol code
        /// </summary>
        public string HesProtocolCode { get; set; }
        /// <summary>
        /// Profile
        /// </summary>
        public string Profile { get; set; }

    }
}
