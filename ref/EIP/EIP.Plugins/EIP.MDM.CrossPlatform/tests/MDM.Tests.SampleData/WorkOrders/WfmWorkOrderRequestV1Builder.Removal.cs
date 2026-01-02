using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.WorkOrders
{
    public partial class WfmWorkOrderRequestV1Builder
    {
        public WfmWorkOrderRequestV1Builder RemovalElectricService()
        {
            var content = new WorkOrderRemovalElectricContentV1()
            {
                NumberOfTokenValidityDays = 30,
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.Removal;

            return this;
        }
    }
}