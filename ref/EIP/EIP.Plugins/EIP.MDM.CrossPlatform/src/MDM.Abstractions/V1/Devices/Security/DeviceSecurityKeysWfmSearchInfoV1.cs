using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security
{
    /// <summary>
    /// Wfm Search Info for Device Security Keys
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceSecurityKeysWfmSearchInfoV1 : ITrnDto
    {
        public MdmServiceKind Service { get; set; }
        public DeviceSecurityKeysV1WfmFilters Filters { get; set; }
        public TammMobileDeviceSecurityKeysRequestExtendedV1 Request { get; set; }
        public DeviceSecurityKeysSearchOnHesOutcomeV1 HesOutcome { get; set; }
    }
}