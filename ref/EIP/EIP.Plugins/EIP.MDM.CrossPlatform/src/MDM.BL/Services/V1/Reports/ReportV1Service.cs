using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwNotifications;
using Terranova.WebApi;
using Terranova.WebApi.IO;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports
{
    public class ReportV1Service<TUnitOfWork> : MdmV1Service<TUnitOfWork>, IReportV1Service<TUnitOfWork>
        where TUnitOfWork : class, IMdmUnitOfWork
    {
        public ReportV1Service(ISwMassiveOperationV1Repository repoOperations,
                                IFileStorageV1Repository repoFileStorage,
                                ISwNotificationV1Repository repoNotifications)
        {
            OperationsRepository = repoOperations;
            FileStorageRepository = repoFileStorage;
            NotificationsRepository = repoNotifications;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            OperationsRepository.UnitOfWork = UnitOfWork;
            FileStorageRepository.UnitOfWork = UnitOfWork;
            NotificationsRepository.UnitOfWork = UnitOfWork;
        }

        public ISwMassiveOperationV1Repository OperationsRepository { get; }

        public IFileStorageV1Repository FileStorageRepository { get; }

        public ISwNotificationV1Repository NotificationsRepository { get; }

        public void CheckCanCreateNewReport()
        {
            try
            {
                bool canEnqueue = OperationsRepository.InternalSearch(UnitOfWork.Context.User.Id,
                                            new TrnEnumArrayFilter<TrnOperationStatus>(TrnOperationStatus.Waiting, TrnOperationStatus.Processing),
                                                                TrnReportsConstants.MaxConcurrentReportsByUser)
                                                        .Count < TrnReportsConstants.MaxConcurrentReportsByUser;
                if (!canEnqueue)
                    throw new TrnUnauthorizeException(UnitOfWork.Resources, $"Too many concurrent report requests (max: {TrnReportsConstants.MaxConcurrentReportsByUser})");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateReportSettings(TrnReportSettingsV1 settings)
        {
            if (!settings.FileKind.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Kind);

            if (!settings.Target.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Target);
        }

        public InternalSwMassiveOperationInfoV1 CreateReportOperation(string pluginCode, ITrnReportContentInfo contentInfo)
        {
            InternalSwMassiveOperationInfoV1 operation = BuildOperation(pluginCode, contentInfo);
            operation = OperationsRepository.Create(operation);
            return operation;
        }

        private InternalSwMassiveOperationInfoV1 BuildOperation(string pluginCode, ITrnReportContentInfo contentInfo)
        {
            string userId = UnitOfWork.Context.User.Id;
            string operatorId = UnitOfWork.Context.User.OperatorId;
            DateTime dtCreation = DateTime.Now;

            var operation = new InternalSwMassiveOperationInfoV1
            {
                Id = OperationsRepository.GetId(userId, dtCreation, UnitOfWork.Context),
                PluginCode = pluginCode,
                UserId = userId,
                OperatorId = operatorId,
                Kind = TrnOperationKind.Export.Wrap(UnitOfWork.Context),
                DataType = contentInfo.DataType,
                Target = contentInfo.Settings.Target.Wrap(UnitOfWork.Context),
                Status = TrnOperationStatus.Waiting.Wrap(UnitOfWork.Context),
                ProgressPercentage = null,
                File = new TrnWebApiFileInfo() { Name = null, Kind = contentInfo.Settings.FileKind.Value },
                Filters = contentInfo.GetFilters().SerializeAsJson(UnitOfWork.Context),
                Settings = contentInfo.Settings.SerializeAsJson(UnitOfWork.Context),
                ErrorCode = null,
                ErrorMessage = null,
                CreationDate = dtCreation,
                Elapsed = new TimeSpan(0, 0, 0)
            };

            return operation;
        }

        public SwMassiveOperationInfoV1 CreateReport(InternalSwMassiveOperationInfoV1 operation, ITrnReportContentInfo contentInfo,
                                                        ISwMassiveOperationBroadcasterV1 brdReport, IGeneralNotificationV1Broadcaster brdNotification)
        {
            operation = BuildDispatchAndNotifyReport(operation, contentInfo, brdReport, brdNotification);

            SwMassiveOperationInfoV1 operationInfo = operation;
            return operationInfo;
        }

        private InternalSwMassiveOperationInfoV1 BuildDispatchAndNotifyReport(InternalSwMassiveOperationInfoV1 operation,
                                                                                ITrnReportContentInfo contentInfo,
                                                                                ISwMassiveOperationBroadcasterV1 brdReport,
                                                                                IGeneralNotificationV1Broadcaster brdNotification)
        {
            try
            {
                operation.Status = TrnOperationStatus.Processing.Wrap(UnitOfWork.Context);
                operation = UpdateAndNotifyOperation(operation, brdReport);
                TrnWebApiFile file = BuildReport(operation, contentInfo);
                operation.File.Name = file.Name;
                operation.File.Kind = file.Kind;

                DispatchReport(file, operation);

                operation.Status = TrnOperationStatus.ProcessedWithSuccess.Wrap(UnitOfWork.Context);
                operation = UpdateAndNotifyOperation(operation, brdReport);

                UpdateAndNotifySuccessfulReport(operation.PluginCode, operation.Id, contentInfo, brdNotification);

                return operation;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);

                try
                {
                    operation.Status = TrnOperationStatus.ProcessedWithError.Wrap(UnitOfWork.Context);
                    operation = UpdateAndNotifyOperation(operation, brdReport);

                    UpdateAndNotifyErrorGeneratingReport(ex, operation.PluginCode, contentInfo, brdNotification);
                }
                catch (Exception exNotifyError)
                {
                    UnitOfWork.Logger.WriteError(exNotifyError);
                }

                throw;
            }
        }

        private InternalSwMassiveOperationInfoV1 UpdateAndNotifyOperation(InternalSwMassiveOperationInfoV1 operation,
                                                                            ISwMassiveOperationBroadcasterV1 brdReport)
        {
            operation.Elapsed = DateTime.Now - operation.CreationDate;
            operation = OperationsRepository.Update(operation);

            SwMassiveOperationInfoV1 operationInfo = operation;
            brdReport?.BroadcastUser(operationInfo, UnitOfWork.Context.Data.Settings.Dto, operation.UserId);

            return operation;
        }

        private void UpdateAndNotifySuccessfulReport(string pluginCode, string resourceId, ITrnReportContentInfo contentInfo,
                                                            IGeneralNotificationV1Broadcaster brdNotification)
        {
            var context = UnitOfWork.Context;
            var userCultureInfo = context.User.GetCultureInfo();

            string reportDescription = contentInfo.Settings.Description;

            if (reportDescription.IsNullOrEmpty())
                reportDescription = context.Resources.GetConstantResource("MdmOperationDataType", contentInfo.DataType, userCultureInfo);

            string messageMask = context.Resources.GetResource("NotificationMessageExportWithSuccessMask", userCultureInfo);
            string message = string.Format(messageMask, reportDescription);

            NotificationInfoV1 ni = new NotificationInfoV1()
            {
                PluginCode = pluginCode,
                Area = TrnNotificationArea.Export.Wrap(context),
                Detail = TrnNotificationDetail.OperationCompletedWithSuccess.Wrap(context),
                Message = message,
                ResourceId = resourceId,
                ResourceUrl = MdmRoutes.BuildRoute(pluginCode, ApiVersions.ApiVersion1, $"{MdmRoutes.WebFrameworkSwMassiveOperation}/{resourceId}"),
                AttachmentUrl = MdmRoutes.BuildRoute(pluginCode, ApiVersions.ApiVersion1, $"{MdmRoutes.WebFrameworkSwMassiveOperationDownloadAttachment}/{resourceId}"),
                Timestamp = DateTime.Now
            };

            NotificationsRepository.Create(ni);
            brdNotification?.BroadcastUser(ni, context.Data.Settings.Dto, context.User.Id);
        }

        private void UpdateAndNotifyErrorGeneratingReport(Exception ex, string pluginCode, ITrnReportContentInfo contentInfo,
                                                            IGeneralNotificationV1Broadcaster brdNotification)
        {
            var context = UnitOfWork.Context;
            var userCultureInfo = context.User.GetCultureInfo();

            string reportDescription = contentInfo.Settings.Description;

            if (reportDescription.IsNullOrEmpty())
                reportDescription = context.Resources.GetConstantResource("MdmOperationDataType", contentInfo.DataType, userCultureInfo);

            string messageMask = context.Resources.GetResource("NotificationMessageExportWithFailMask", userCultureInfo);
            string message = string.Format(messageMask, reportDescription, context.Encryptor.RemoveSensitiveData(ex.Message, context));

            NotificationInfoV1 ni = new NotificationInfoV1()
            {
                PluginCode = pluginCode,
                Area = TrnNotificationArea.Export.Wrap(UnitOfWork.Context),
                Detail = TrnNotificationDetail.OperationCompletedWithError.Wrap(UnitOfWork.Context),
                Message = message,
                ResourceId = null,
                ResourceUrl = null,
                Timestamp = DateTime.Now
            };

            NotificationsRepository.Create(ni);
            brdNotification?.BroadcastUser(ni, UnitOfWork.Context.Data.Settings.Dto, UnitOfWork.Context.User.Id);
        }

        private TrnWebApiFile BuildReport(InternalSwMassiveOperationInfoV1 operation, ITrnReportContentInfo contentInfo)
        {
            TrnReportBuilder reportBuilder;

            switch (operation.File.Kind)
            {
                case TrnWebApiFileKind.Excel:
                    reportBuilder = new TrnExcelReportBuilder(UnitOfWork.Context, contentInfo);
                    break;

                case TrnWebApiFileKind.Pdf:
                    reportBuilder = new TrnPdfReportBuilder(UnitOfWork.Context, contentInfo);
                    break;

                case TrnWebApiFileKind.Csv:
                    reportBuilder = new TrnCsvReportBuilder(UnitOfWork.Context, contentInfo);
                    break;

                case TrnWebApiFileKind.Xml:
                    reportBuilder = new TrnXmlReportBuilder(UnitOfWork.Context, contentInfo);
                    break;

                default:
                    throw new ArgumentException($"ExportFormat:{operation.File.Kind}");
            }

            TrnWebApiFile report = reportBuilder.CreateReport();
            return report;
        }

        private void DispatchReport(TrnWebApiFile file, InternalSwMassiveOperationInfoV1 operation)
        {
            switch (operation?.Target ?? TrnOperationTarget.ReportForDownload)
            {
                case TrnOperationTarget.ReportForDownload:
                    FileStorageRepository.Create(file);
                    break;

                default:
                    throw new TrnNotSupportedException($"Unsupported report target: {operation?.Target}");
            }
        }
    }
}