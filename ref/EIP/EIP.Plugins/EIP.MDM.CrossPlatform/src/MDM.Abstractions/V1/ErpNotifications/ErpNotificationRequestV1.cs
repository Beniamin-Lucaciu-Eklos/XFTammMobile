using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications
{
    [ExcludeFromCodeCoverage]
    public class ErpNotificationRequestV1 : ITrnDto
    {
        public string Code { get; set; }

        public string CompanyId { get; set; }

        public string SupplyPointMeterId { get; set; }

        public string DeviceId { get; set; }

        public string Raw { get; set; }

        public DateTime CreationDate { get; protected set; }

        public ErpNotificationRequestV1()
        {
            CreationDate = DateTime.Now;
        }

        public static implicit operator InternalErpNotificationV1(ErpNotificationRequestV1 request)
        {
            return new InternalErpNotificationV1
            {
                CompanyId = request.CompanyId,
                CreationDate = request.CreationDate,
                Kind = request.Code,
                Raw = request.Raw,
                Status = MdmErpNotificationStatus.Processed,
                SupplyPointMeterId = request.SupplyPointMeterId,
                DeviceId = request.DeviceId,
            };
        }
    }
}
