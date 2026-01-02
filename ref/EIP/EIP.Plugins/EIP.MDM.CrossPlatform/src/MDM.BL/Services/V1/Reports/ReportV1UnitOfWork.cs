using System;
using System.Diagnostics;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwMassiveOperation;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwNotifications;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports
{
    public abstract class ReportV1UnitOfWork<TConstraints, TFilters> : MdmV1UnitOfWork, IReportV1UnitOfWork<TConstraints, TFilters>
        where TConstraints : ITrnConstraints
        where TFilters : ITrnFilters
    {
        private bool _isBackgroundReportInProgress;

        private Lazy<IReportV1Service<IReportV1UnitOfWork<TConstraints, TFilters>>> _svcReport;

        public ReportV1UnitOfWork(IMdmUnitOfWork parent)
            : this(null, parent)
        {
        }

        public ReportV1UnitOfWork(IMdmContext context)
            : this(null, context)
        {
        }

        protected ReportV1UnitOfWork(IReportV1Service<IReportV1UnitOfWork<TConstraints, TFilters>> svcReport, IMdmUnitOfWork parent)
            : base(parent)
        {
            Initialize(svcReport);
        }

        protected ReportV1UnitOfWork(IReportV1Service<IReportV1UnitOfWork<TConstraints, TFilters>> svcReport, IMdmContext context)
            : base(context)
        {
            Initialize(svcReport);
        }

        private void Initialize(IReportV1Service<IReportV1UnitOfWork<TConstraints, TFilters>> svcReport)
        {
            _svcReport = new Lazy<IReportV1Service<IReportV1UnitOfWork<TConstraints, TFilters>>>(() =>
            {
                var svc = svcReport;

                if (svc == null)
                {
                    var repoOperations = new SwMassiveOperationV1DbRepository() { UnitOfWork = this };
                    var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                    var repoNotifications = new SwNotificationV1DbRepository() { UnitOfWork = this };
                    svc = new ReportV1Service<IReportV1UnitOfWork<TConstraints, TFilters>>(repoOperations, repoFileStorage, repoNotifications)
                    { UnitOfWork = this };
                }

                return svc;
            });
        }

        protected abstract void ValidateSearchConstraints(TConstraints constraints);
        protected abstract void ValidateSearchFilters(TFilters filters);

        protected abstract ITrnReportContentInfo GetReportContentInfo(TConstraints constraints, TFilters filters, TrnReportSettingsV1 settings);

        public TrnDataOutcome<SwMassiveOperationInfoV1> CreateReport(string pluginCode,
                                                                        TConstraints constraints,
                                                                        TFilters filters,
                                                                        TrnReportSettingsV1 settings,
                                                                        ISwMassiveOperationBroadcasterV1 brdReport,
                                                                        IGeneralNotificationV1Broadcaster brdNotification,
                                                                        bool isAsync)
        {
            try
            {
                ReportService.CheckCanCreateNewReport();

                ReportService.ValidateReportSettings(settings);

                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                var contentInfo = GetReportContentInfo(constraints, filters, settings);
                contentInfo.Settings.FileNameWithoutExtension = string.Empty.BuildUniqueFileName();

                InternalSwMassiveOperationInfoV1 internalOperationInfo = ReportService.CreateReportOperation(pluginCode, contentInfo);
                SwMassiveOperationInfoV1 operationInfo = internalOperationInfo;

                if (isAsync)
                {
                    Thread thReport = this.CreateLocalizedBackgroundThread(() =>
                    {
                        try
                        {
                            operationInfo = ReportService.CreateReport(internalOperationInfo, contentInfo, brdReport, brdNotification);
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine(ex.Message);
                            //intentionally not rethrown
                        }
                        finally
                        {
                            try
                            {
                                _isBackgroundReportInProgress = false;
                                Dispose(true);
                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine(ex.Message);
                                //intentionally not rethrown
                            }
                        }
                    },
                    name: $"Report {contentInfo.Settings.FileNameWithoutExtension}, {contentInfo.Settings.Target}, {contentInfo.Settings.FileKind}" + $" for UserId:{Context.User.Id}, OperatorId: {Context.User.OperatorId}");

                    thReport.Start();
                    _isBackgroundReportInProgress = true;
                }
                else
                {
                    operationInfo = ReportService.CreateReport(internalOperationInfo, contentInfo, brdReport, brdNotification);
                }

                return operationInfo.AsCompleted();
            }
            catch
            {
                _isBackgroundReportInProgress = false;
                throw;
            }
        }

        public IReportV1Service<IReportV1UnitOfWork<TConstraints, TFilters>> ReportService => _svcReport.Value;

        public override void Dispose()
        {
            if (!_isBackgroundReportInProgress)
            {
                base.Dispose();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                try
                {
                    if (!_isBackgroundReportInProgress)
                    {
                        base.Dispose(disposing);
                    }
                }
                catch
                {
                    //nothing to do here
                }
            }
        }
    }
}