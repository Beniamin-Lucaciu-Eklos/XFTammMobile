using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.WorkOrders
{
    public partial class WebWorkOrderRequestV1Builder
    {
        private IOutboundCallingSlotsConfigurationElectricCommandContentV1 BuildSampleWorkOrderOutboundCallingSlotsConfigurationElectricContentV1()
        {
            var content = new WorkOrderOutboundCallingSlotsConfigurationElectricContentV1()
            {
                StartTime = 6,
                EndTime = 12,
                AttemptCallWindow = 1,
                InterruptWindow = 0,
            };

            return content;
        }

        public WebWorkOrderRequestV1Builder OutboundCallingSlotsConfigurationForElectricService(IOutboundCallingSlotsConfigurationElectricCommandContentV1 commandContent = null)
        {
            var content = commandContent == null ? BuildSampleWorkOrderOutboundCallingSlotsConfigurationElectricContentV1() : commandContent;

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.OutboundCallingSlotsConfiguration;

            return this;
        }
    }
}