using EIP.Plugin.MDM.Tests.SampleData.NET46.WorkOrders;
using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46
{
    public static partial class SampleStorage
    {
        public static partial class WorkOrders
        {
            public static WorkOrderRequestV1Builder Request(TrnDtoSettings dtoSettings) => new WorkOrderRequestV1Builder(dtoSettings);

            public static WorkOrderRequestV1Builder Request(MdmServiceKind service, string supplyPointCode, string serialNumber, TrnDtoSettings dtoSettings)
            {
                return new WorkOrderRequestV1Builder(service, supplyPointCode, serialNumber, dtoSettings);
            }

            public static WfmWorkOrderRequestV1Builder WfmRequest(MdmServiceKind service, string supplyPointCode, string serialNumber, string externalCompanyCode, TrnDtoSettings dtoSettings)
            {
                return new WfmWorkOrderRequestV1Builder(service, supplyPointCode, serialNumber, externalCompanyCode, dtoSettings);
            }
        }
    }
}