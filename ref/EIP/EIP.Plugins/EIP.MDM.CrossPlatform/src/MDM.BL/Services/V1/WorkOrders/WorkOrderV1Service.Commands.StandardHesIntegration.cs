using System.Collections.Generic;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        public InternalCommandV1 ParseMeterResponse(string raw)
        {
            var command = _repoStandardHesIntegrationXml.ParseMeterResponseForInternalCommand(raw);
            return command;
        }

        public InternalCommandV1 ParseSupplyPointResponse(string raw)
        {
            var command = _repoStandardHesIntegrationXml.ParseSupplyPointResponseForInternalCommand(raw);
            return command;
        }

        public InternalCommandV1 ParseSupplyPointMeterInventoryResponse(string raw)
        {
            var command = _repoStandardHesIntegrationXml.ParseSupplyPointMeterInventoryResponseForInternalCommand(raw);
            return command;
        }

        public InternalCommandV1 ParseOperatorResponse(string raw)
        {
            var command = _repoStandardHesIntegrationXml.ParseOperatorResponseForInternalCommand(raw);
            return command;
        }

        public InternalCommandV1 ParseOperationalUnitResponse(string raw)
        {
            var command = _repoStandardHesIntegrationXml.ParseOperationalUnitResponseForInternalCommand(raw);
            return command;
        }

        public InternalCommandV1 ParseStandardXmlHesIntegrationPublishReadingOrderForInternalCommand(string raw)
        {
            var command = _repoStandardHesIntegrationXml.ParsePublishReadingOrderForInternalCommand(raw);
            return command;
        }

        public InternalCommandV1 ParseStandardXmlHesIntegrationPublishCustomerManagementOrderForInternalCommand(string raw)
        {
            var command = _repoStandardHesIntegrationXml.ParsePublishCustomerManagementOrderForInternalCommand(raw);
            return command;
        }

        public List<InternalReadingRawDataV1> ParseStandardXmlHesIntegrationPublishReadingOrderForReadings(string raw)
        {
            var readings = _repoStandardHesIntegrationXml.ParsePublishReadingOrderForReadings(raw);
            return readings;
        }

        public List<InternalQuarterHourLoadProfileRawDataV1> ParseStandardXmlHesIntegrationPublishCustomerManagementOrderForLoadProfiles(string raw)
        {
            var loadProfiles = _repoStandardHesIntegrationXml.ParsePublishCustomerManagementOrderForLoadProfiles(raw);
            return loadProfiles;
        }

        public List<InternalReadingRawDataV1> ParseStandardXmlHesIntegrationPublishCustomerManagementOrderForReadings(string raw)
        {
            var readings = _repoStandardHesIntegrationXml.ParsePublishCustomerManagementOrderForReadings(raw);
            return readings;
        }

        public List<InternalReadingRawDataV1> ParseStandardXmlHesIntegrationUnplannedOrderRequestForReadings(string raw)
        {
            var readings = _repoStandardHesIntegrationXml.ParseUnplannedOrderRequestForReadings(raw);
            return readings;
        }

        public WorkForceCommandOutcomeContentV1 ParseStandardXmlHesIntegrationPublishCustomerManagementOrderForWorkForceOutcome(string raw)
        {
            var command = _repoStandardHesIntegrationXml.ParsePublishCustomerManagementOrderForWorkForceOutcome(raw);
            return command;
        }

        public WorkForceCommandOutcomeContentV1 ParseStandardXmlHesIntegrationUnplannedOrderRequestForWorkForceOutcome(string raw)
        {
            var command = _repoStandardHesIntegrationXml.ParseUnplannedOrderRequestForWorkForceOutcome(raw);
            return command;
        }

        public UnplannedWorkOrderRequestV1 ParseStandardXmlHesIntegrationUnplannedOrderRequest(string raw)
        {
            var request = _repoStandardHesIntegrationXml.ParseUnplannedOrderRequest(raw);
            return request;
        }

        public InternalCommandV1 ParseStandardXmlHesIntegrationCustomerManagementOrderResponseForInternalCommand(string raw)
        {
            var command = _repoStandardHesIntegrationXml.ParseCustomerManagementOrderResponseForInternalCommand(raw);
            return command;
        }

        public InternalCommandV1 ParseStandardXmlHesIntegrationReadingOrderResponseForInternalCommand(string raw)
        {
            var command = _repoStandardHesIntegrationXml.ParseReadingOrderResponseForInternalCommand(raw);
            return command;
        }
    }
}
