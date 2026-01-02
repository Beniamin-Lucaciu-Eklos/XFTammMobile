using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class TammMobileDeviceCommunicationV1
    {
        public TammMobileDeviceCommunicationStringRawContentV1 RequestRawContent { get; set; }
        public TammMobileDeviceCommunicationStringRawContentV1 ResponseRawContent { get; set; }
        public TammMobileOperationInfoV1 OperationInfo { get; set; }
    }
}