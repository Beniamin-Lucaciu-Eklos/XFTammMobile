using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders
{
    [ExcludeFromCodeCoverage]
    public class WfmWorkForceDataReadingOrderV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        [TrnMap(MdmProperty.MassiveWorkForceDataReadingOrderId)]
        public string MassiveWorkForceDataReadingOrderId { get; set; }

        [TrnMap(MdmProperty.DeviceSerialNumber)]
        public string DeviceSerialNumber { get; set; }

        [TrnMap(MdmProperty.SupplyPointCode)]
        public string SupplyPointCode { get; set; }

        [TrnMap(MdmProperty.DeviceSecurityKey)]
        public string DeviceSecurityKey { get; set; }

        [TrnMap(MdmProperty.PositionAddress)]
        public string PositionAddress { get; set; }

        [TrnMap(MdmProperty.PositionMunicipality)]
        public string PositionMunicipality { get; set; }
    }
}