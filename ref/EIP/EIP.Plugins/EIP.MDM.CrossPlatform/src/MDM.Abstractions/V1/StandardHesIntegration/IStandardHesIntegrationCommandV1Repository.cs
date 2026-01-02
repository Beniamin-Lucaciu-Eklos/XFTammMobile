using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration
{
    public interface IStandardHesIntegrationCommandV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        QueueRequestInfoV1 ParseRequest(string queueName, string xmlMessage);
        InternalCommandV1 ParseResponse(string queueName, string xmlMessage);
        List<InternalQuarterHourLoadProfileRawDataV1> ParsePublishLoadProfile(string xmlMessage);
        List<InternalReadingRawDataV1> ParsePublishReading(string xmlMessage);
        InternalCommandV1 ParsePublishCommissioningForInternalCommand(string xmlMessage);
        List<DeviceRawDataV1> ParsePublishCommissioningForDeviceData(string xmlMessage);
        InternalCommandV1 ParsePublishCustomerManagementOrderForInternalCommand(string xmlMessage);
        List<InternalReadingRawDataV1> ParsePublishCustomerManagementOrderForReadings(string xmlMessage);
        List<InternalQuarterHourLoadProfileRawDataV1> ParsePublishCustomerManagementOrderForLoadProfiles(string xmlMessage);
        List<InternalReadingRawDataV1> ParsePublishReadingOrderForReadings(string xmlMessage);
        InternalCommandV1 ParsePublishReadingOrderForInternalCommand(string xmlMessage);
        InternalCommandRawDataV1 ParsePublishReadingOrderForInternalCommandRawData(string xmlMessage);
        InternalCommandV1 ParseLowVoltageNetworkInventoryResponseForInternalCommand(string xmlMessage);
        InternalCommandV1 ParseMeterResponseForInternalCommand(string xmlMessage);
        InternalCommandV1 ParseSupplyPointResponseForInternalCommand(string xmlMessage);
        InternalCommandV1 ParseSupplyPointMeterInventoryResponseForInternalCommand(string xmlMessage);
        InternalCommandV1 ParseOperatorResponseForInternalCommand(string xmlMessage);
        InternalCommandV1 ParseOperationalUnitResponseForInternalCommand(string xmlMessage);
        List<InternalReadingRawDataV1> ParseUnplannedOrderRequestForReadings(string xmlMessage);
        WorkForceCommandOutcomeContentV1 ParsePublishCustomerManagementOrderForWorkForceOutcome(string xmlMessage);
        WorkForceCommandOutcomeContentV1 ParseUnplannedOrderRequestForWorkForceOutcome(string xmlMessage);
        UnplannedWorkOrderRequestV1 ParseUnplannedOrderRequest(string xmlMessage);
        InternalCommandV1 ParseCustomerManagementOrderResponseForInternalCommand(string xmlMessage);
        InternalCommandV1 ParseReadingOrderResponseForInternalCommand(string xmlMessage);
        CommandOutcomeContentV1 ParseResponseForCancellationOutcomeContent(string queueName, string xmlMessage);
    }
}
