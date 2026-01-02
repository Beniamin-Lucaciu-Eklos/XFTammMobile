using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    public interface IWorkOrderMainInfoV1 : ITrnDto
    {
        string Id { get; set; }
        string RequestId { get; set; }
        string ExternalId { get; set; }
    }
}