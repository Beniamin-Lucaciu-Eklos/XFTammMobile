using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod
{
    public interface IDeviceCommunicationPeriodInfoV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        List<WebDeviceCommunicationPeriodInfoV1> Search(MdmServiceKind service, WebDeviceCommunicationPeriodInfoV1Filters filters, TrnSearchSettingsV1 settings);
        WebDailyDeviceCommunicationInfoV1 Load(MdmServiceKind service, string day, string deviceId, TrnSearchSettingsV1 settings);
        List<TammDeviceCommunicationDashboardV1> SearchForDashboard(MdmServiceKind service, string companyId, TammDeviceCommunicationDashboardV1Filters filters, TrnSearchSettingsV1 settings);
    }
}