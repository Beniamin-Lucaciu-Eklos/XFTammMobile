using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders
{
    public interface IMassiveWorkForceDataReadingOrderMainInfoV1 : ITrnDto
    {
        string Id { get; set; }

        string ExternalId { get; set; }

        string ExternalCode { get; set; }
    }
}