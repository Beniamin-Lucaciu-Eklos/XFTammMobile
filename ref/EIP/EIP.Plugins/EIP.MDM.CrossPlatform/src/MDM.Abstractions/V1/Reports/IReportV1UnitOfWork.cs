using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports
{
    public interface IReportV1UnitOfWork<TConstraints, TFilters> : IMdmUnitOfWork
        where TConstraints : ITrnConstraints
        where TFilters : ITrnFilters
    {
        TrnDataOutcome<SwMassiveOperationInfoV1> CreateReport(string pluginCode,
                                                                    TConstraints constraints,
                                                                    TFilters filters,
                                                                    TrnReportSettingsV1 settings,
                                                                    ISwMassiveOperationBroadcasterV1 brdReport,
                                                                    IGeneralNotificationV1Broadcaster brdNotification,
                                                                    bool isAsync);
    }
}
