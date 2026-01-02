using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class TammMobileDeviceV1
    {
        public MdmServiceKind Service { get; set; }

        public string ModelCode { get; set; }

        public string SerialNumber { get; set; }

        public string HesProtocolCode { get; set; }

        public string RemoteReadingId { get; set; }
    }
}
