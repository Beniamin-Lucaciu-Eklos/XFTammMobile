using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    public interface IDeviceCommunicationSessionStatisticsV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        DeviceCommunicationSessionStatisticsV1 Load(string id);
        DeviceCommunicationSessionStatisticsExtendedV1 LoadForExtended(string id);
        DeviceCommunicationTestV1 LoadTest(string id);

        List<DeviceCommunicationSessionStatisticsV1> Search(DeviceCommunicationSessionStatisticsV1Constraints constraints, DeviceCommunicationSessionStatisticsV1Filters filters, TrnSearchSettingsV1 settings);
        List<DeviceCommunicationSessionStatisticsExtendedV1> SearchForExtended(DeviceCommunicationSessionStatisticsV1Constraints constraints, DeviceCommunicationSessionStatisticsExtendedV1Filters filters, TrnSearchSettingsV1 settings);
        List<DeviceCommunicationTestV1> SearchForTests(DeviceCommunicationSessionStatisticsTestV1Constraints constraints, DeviceCommunicationTestV1Filters filters, TrnSearchSettingsV1 settings);
        DeviceCommunicationTestV1 Create(InternalDeviceCommunicationTestV1 communicationTestRequest);
        int UpdateCommunicationTestByCommunicationInfo(string hesTicket, MdmDeviceCommunicationTestStatus requestedStatus, DateTime receivingDate, IDeviceCommunicationSessionStatisticsInfoRawDataV1 communicationInfo);
        int MarkAsFailedPendingCommunicationTests(uint pendingDaysThreshold, int maxItems);
    }
}
