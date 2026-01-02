using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.WorkOrders
{
    public partial class WfmWorkOrderRequestV1Builder
    {
        public WfmWorkOrderRequestV1Builder AccountTransferForSecondGenerationDeviceOfElectricService()
        {
            var content = new WorkOrderAccountTransferElectricContentV1()
            {
                ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.AccountTransfer;

            return this;
        }

        public WfmWorkOrderRequestV1Builder AccountTransferForFirstGenerationDeviceOfElectricService()
        {
            var content = new WorkOrderAccountTransferElectricContentV1()
            {
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.AccountTransfer;

            return this;
        }
    }
}