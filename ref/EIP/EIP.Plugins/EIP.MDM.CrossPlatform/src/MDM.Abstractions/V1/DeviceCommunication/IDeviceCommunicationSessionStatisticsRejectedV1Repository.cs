using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    public interface IDeviceCommunicationSessionStatisticsRejectedV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        List<DeviceCommunicationSessionStatisticsRejectedExtendedV1> SearchForExtended(DeviceCommunicationSessionStatisticsRejectedV1Constraints constraints, DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
