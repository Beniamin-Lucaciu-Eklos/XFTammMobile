using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports
{
    public interface IReportV1Service : IMdmService
    {
        ISwMassiveOperationV1Repository OperationsRepository { get; }

        void CheckCanCreateNewReport();

        void ValidateReportSettings(TrnReportSettingsV1 settings);

        InternalSwMassiveOperationInfoV1 CreateReportOperation(string pluginCode, ITrnReportContentInfo contentInfo);

        SwMassiveOperationInfoV1 CreateReport(InternalSwMassiveOperationInfoV1 operation, ITrnReportContentInfo contentInfo,
                                                ISwMassiveOperationBroadcasterV1 brdReport, IGeneralNotificationV1Broadcaster brdNotification);
    }

    public interface IReportV1Service<TUnitOfWork> : IReportV1Service, IMdmService<TUnitOfWork>
    where TUnitOfWork : class, IMdmUnitOfWork
    {
    }
}