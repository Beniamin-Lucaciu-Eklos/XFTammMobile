using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    [ExcludeFromCodeCoverage]
    public class TammMobileDeviceEventRawDataV1 : DeviceEventRawDataV1
    {
        [TrnMap(MdmProperty.CompanyId)]
        public string CompanyId { get; set; }

        [TrnMap(MdmProperty.Service)]
        public MdmServiceKind Service {  get; set; }

        [TrnMap(MdmProperty.SupplyPointCode)]
        public string SupplyPointCode { get; set; }
    }
}
