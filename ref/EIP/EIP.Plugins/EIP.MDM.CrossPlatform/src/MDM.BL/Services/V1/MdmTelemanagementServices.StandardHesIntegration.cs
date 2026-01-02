using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1
{
    public partial class MdmTelemanagementServices : IMdmTelemanagementServices
    {        
        public List<QueueCommandV1> BuildQueueCommandsForStandardHesIntegrationSingleSendStrategy(MdmHesPluginKind hesPlugin, List<InternalCommandHesV1> commands)
        {
            return _svcCommandV1.Value.BuildQueueCommandsForStandardHesIntegrationSingleSendStrategy(hesPlugin, commands);
        }

        public List<QueueCommandV1> MarkAndBuildCustomerManagementOrderRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            return _svcWorkOrderV1.Value.MarkAndBuildCustomerManagementOrderRequestsForStandardHesIntegration(hesPlugin, maxItemsPerIteration, companyInternalId);
        }

        public List<QueueCommandV1> MarkAndBuildGroupedReadingOrderRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            return _svcWorkOrderV1.Value.MarkAndBuildGroupedReadingOrderRequestsForStandardHesIntegration(hesPlugin, maxItemsPerIteration, companyInternalId);
        }

        public List<QueueCommandV1> MarkAndBuildUnplannedOrderResponsesForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            return _svcWorkOrderV1.Value.MarkAndBuildUnplannedOrderResponsesForStandardHesIntegration(hesPlugin, maxItemsPerIteration, companyInternalId);
        }

        public List<QueueCommandV1> MarkAndBuildLowVoltageNetworkInventoryRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            return _svcCommandV1.Value.MarkAndBuildLowVoltageNetworkInventoryRequestsForStandardHesIntegration(hesPlugin, maxItemsPerIteration, companyInternalId);
        }

        public List<QueueCommandV1> MarkAndBuildMasterfileMeterRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            return _svcCommandV1.Value.MarkAndBuildMasterfileMeterRequestsForStandardHesIntegration(hesPlugin, maxItemsPerIteration, companyInternalId);
        }

        public List<QueueCommandV1> MarkAndBuildMasterfileOperationalUnitRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            return _svcCommandV1.Value.MarkAndBuildMasterfileOperationalUnitRequestsForStandardHesIntegration(hesPlugin, maxItemsPerIteration, companyInternalId);
        }

        public List<QueueCommandV1> MarkAndBuildMasterfileOperatorRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            return _svcCommandV1.Value.MarkAndBuildMasterfileOperatorRequestsForStandardHesIntegration(hesPlugin, maxItemsPerIteration, companyInternalId);
        }

        public List<QueueCommandV1> MarkAndBuildMasterfileSupplyPointMeterInventoryRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            return _svcCommandV1.Value.MarkAndBuildMasterfileSupplyPointMeterInventoryRequestsForStandardHesIntegration(hesPlugin, maxItemsPerIteration, companyInternalId);
        }

        public List<QueueCommandV1> MarkAndBuildMasterfileSupplyPointRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            return _svcCommandV1.Value.MarkAndBuildMasterfileSupplyPointRequestsForStandardHesIntegration(hesPlugin, maxItemsPerIteration, companyInternalId);
        }
    }
}
