using System;
using System.Collections.Generic;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.VirtualServiceConfiguration;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmSetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.SwMassiveOperation
{
    public partial class SwMassiveOperationVirtualServiceUnitOfWork : MdmV1UnitOfWork
    {
        private TimeSpan QueueCycleTimeIntervalForManagePendingRequests = TimeSpan.FromMilliseconds(20000);
        private TimeSpan QueueCycleTimeIntervalForProcessDataRequests = TimeSpan.FromMilliseconds(20000);

        private int MaxItemsPerIterationForManagePendingRequests = 500;
        private int MaxIterationsForProcessDataRequests = 1000;
        private int MaxItemsPerIterationForProcessDataRequests = 500;
        private static readonly TimeSpan PauseAfterConnectionFailInterval = TimeSpan.FromMilliseconds(10000);
        private const int MaxValidityDays = 3;

        private const string TimeoutOperationMessage = "Timeout operation";

        private readonly Lazy<IMdmSettingV1Service> _svcVirtualServiceConfiguration;

        public IMdmSettingV1Service VirtualServiceConfigurationV1Service
        {
            get
            {
                return _svcVirtualServiceConfiguration.Value;
            }
        }

        public SwMassiveOperationVirtualServiceUnitOfWork(IMdmContext context) : base(context)
        {
            _svcVirtualServiceConfiguration = new Lazy<IMdmSettingV1Service>(() =>
            {
                var repo = new MdmSettingV1DbRepository() { UnitOfWork = this };

                var service = new MdmSettingV1Service(repo) { UnitOfWork = this };
                return service;
            });
        }

        public SwMassiveOperationVirtualServiceConfiguration GetConfiguration()
        {
            SwMassiveOperationVirtualServiceConfiguration result = new SwMassiveOperationVirtualServiceConfiguration();
            result.ManagePendingRequests = new TaskVirtualServiceConfiguration();
            result.ManagePendingRequests.Enabled = true;
            result.ManagePendingRequests.Delay = (int)(QueueCycleTimeIntervalForManagePendingRequests.TotalMilliseconds);
            result.ManagePendingRequests.MaxItemsPerIteration = MaxItemsPerIterationForManagePendingRequests;
            //result.ManagePendingRequests.MaxIterations = 1000;  //not used

            result.ProcessDataRequests = new TaskVirtualServiceConfiguration();
            result.ProcessDataRequests.Enabled = true;
            result.ProcessDataRequests.Delay = (int)QueueCycleTimeIntervalForProcessDataRequests.TotalMilliseconds;
            result.ProcessDataRequests.MaxItemsPerIteration = MaxItemsPerIterationForProcessDataRequests;
            result.ProcessDataRequests.MaxIterations = MaxIterationsForProcessDataRequests;
            return result;
        }

        public void SetConfiguration(SwMassiveOperationVirtualServiceConfiguration configuration)
        {
            try
            {
                if (configuration.ManagePendingRequests != null)
                {
                    if (configuration.ManagePendingRequests.Delay.HasValue)
                        QueueCycleTimeIntervalForManagePendingRequests = TimeSpan.FromMilliseconds((double)configuration.ManagePendingRequests.Delay);

                    if (configuration.ManagePendingRequests.MaxItemsPerIteration.HasValue)
                        MaxItemsPerIterationForManagePendingRequests = configuration.ManagePendingRequests.MaxItemsPerIteration.Value;
                }

                if (configuration.ProcessDataRequests != null)
                {
                    if (configuration.ProcessDataRequests.Delay.HasValue)
                        QueueCycleTimeIntervalForProcessDataRequests = TimeSpan.FromMilliseconds((double)configuration.ProcessDataRequests.Delay);

                    if (configuration.ProcessDataRequests.MaxItemsPerIteration.HasValue)
                        MaxItemsPerIterationForProcessDataRequests = configuration.ProcessDataRequests.MaxItemsPerIteration.Value;

                    if (configuration.ProcessDataRequests.MaxIterations.HasValue)
                        MaxIterationsForProcessDataRequests = configuration.ProcessDataRequests.MaxIterations.Value;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteWarning(ex);
            }
        }

        private IMdmUser GetMdmUser(string userId, IMdmContext context)
        {
            string token = this.Framework.GetEipAuthToken();

            Context.User.Acquire(new MdmUser() { Token = token });

            var userOutcome = Framework.SearchUsers(false, new UserV1Filters() { Id = new TrnStringArrayFilter(new string[] { userId }) }, new WebApi.Query.V1.TrnSearchSettingsV1());

            if (userOutcome == null || userOutcome.Count == 0)
            {
                throw new UnauthorizedAccessException(userId);
            }

            UserV1 user = userOutcome[0];

            var mdmUser = UserV1MappingHelper.MapMdmUser(user, null, context);
            mdmUser.Token = token;

            return mdmUser;
        }

        private IMdmContext CreateMdmContext(string userId)
        {
            var fileOperationcontext = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
            fileOperationcontext.User.Acquire(GetMdmUser(userId, fileOperationcontext));
            return fileOperationcontext;
        }

        public void ProcessInProgressOperation(InternalSwMassiveOperationInfoV1 massiveOperation, ISwMassiveOperationV1UnitOfWork uowFile,
            Action<InternalSwMassiveOperationInfoV1, List<InternalSwMassiveOperationInfoImportItemV1>, SwMassiveOperationsPreProcessData> appendPreProcessData,
            Func<InternalSwMassiveOperationInfoV1, InternalSwMassiveOperationInfoImportItemV1, SwMassiveOperationsPreProcessData, InternalSwMassiveOperationInfoImportItemV1> process,
            int maxIterations, int maxItemsPerIteration, CancellationToken token)
        {
            if (maxItemsPerIteration <= 0)
                throw new ArgumentException($"Invalid {nameof(maxItemsPerIteration)} value: {maxItemsPerIteration}");

            if (maxIterations <= 0)
                throw new ArgumentException($"Invalid {nameof(maxIterations)} value: {maxIterations}");

            bool toContinueIteration = true;
            int iterationsCount = 0;

            SwMassiveOperationsPreProcessData preProcessData = new SwMassiveOperationsPreProcessData();

            while (toContinueIteration)
            {
                token.ThrowIfCancellationRequested();

                List<InternalSwMassiveOperationInfoImportItemV1> operationItems = uowFile.SwMassiveOperationV1Service.MarkProcessingItems(massiveOperation, MdmMassiveOperationImportDataFileStatusKind.Waiting, maxItemsPerIteration);

                try
                {
                    appendPreProcessData(massiveOperation, operationItems, preProcessData);
                }
                catch (Exception ex)
                {
                    Logger.WriteError(ex);

                    for (int i = 0; i < operationItems.Count; i++)
                    {
                        var operationItem = operationItems[i];
                        uowFile.SwMassiveOperationV1Service.ChangeStatusItemInfo(operationItem.Id, MdmMassiveOperationImportDataFileStatusKind.Error, ex.Message);
                    }

                    operationItems = new List<InternalSwMassiveOperationInfoImportItemV1>();
                }

                for (int i = 0; i < operationItems.Count; i++)
                {
                    var operationItem = operationItems[i];
                    try
                    {
                        InternalSwMassiveOperationInfoImportItemV1 result = process(massiveOperation, operationItem, preProcessData);

                        uowFile.SwMassiveOperationV1Service.ChangeStatusItemInfo(operationItem.Id, result.Status, result.ErrorMessage);
                    }
                    catch (Exception ex)
                    {
                        if (uowFile.ConnectionState != TrnConnectionState.Open)
                            throw;

                        Logger.WriteError(ex);
                        uowFile.SwMassiveOperationV1Service.ChangeStatusItemInfo(operationItem.Id, MdmMassiveOperationImportDataFileStatusKind.Error, ex.Message);
                    }
                    token.ThrowIfCancellationRequested();
                }

                uowFile.SwMassiveOperationV1Service.MassiveOperationUpdateProgress(massiveOperation.Id);

                iterationsCount += 1;
                toContinueIteration = iterationsCount < maxIterations && (operationItems.Count >= maxItemsPerIteration);
            }
        }

        public NotificationInfoV1 MassiveOperationBroadcastClient(IMdmUnitOfWork uow, InternalSwMassiveOperationInfoV1 operation)
        {
            var operationBroadcaster = new SwMassiveOperationBroadcaster();
            var notificationBroadcaster = new NotificationBroadcaster();
            var dispatchOperation = new SwMassiveOperationInfoV1();
            dispatchOperation.Status = operation.Status.Wrap();
            dispatchOperation.ProgressPercentage = operation.ProcessedNumberRow ?? 1 / operation.ProcessedNumberRow ?? 0 * 100;
            operationBroadcaster?.BroadcastUser(dispatchOperation, TrnDtoSettings.Default, operation.UserId);
            string operationInfo = Context.Resources.GetConstantResource(MdmOperationDataType.ResourcePrefix, operation.DataType, Context.User.GetCultureInfo());

            NotificationInfoV1 notification = null;
            switch (operation.Status.Value)
            {
                case TrnOperationStatus.Waiting:
                    break;

                case TrnOperationStatus.Processing:
                    break;

                case TrnOperationStatus.ProcessedWithError:
                    notification = new NotificationInfoV1();
                    notification.Detail = TrnNotificationDetail.OperationCompletedWithError.Wrap();
                    notification.Message = string.Format(Context.Resources.GetResource("NotificationMessagemassiveImportFail", Context.User.GetCultureInfo()), operationInfo);
                    notification.Timestamp = DateTime.Now;
                    notification.PluginCode = operation.PluginCode;
                    notification.Area = TrnNotificationArea.Import.Wrap(Context);
                    break;

                case TrnOperationStatus.ProcessedWithSuccess:
                    notification = new NotificationInfoV1();
                    notification.ResourceId = operation.Id;
                    notification.AttachmentUrl = MdmRoutes.BuildRoute(operation.PluginCode, ApiVersions.ApiVersion1, $"{MdmRoutes.WebFrameworkSwMassiveOperationDownloadAttachment}/{operation.Id}");
                    notification.ResourceUrl = MdmRoutes.BuildRoute(operation.PluginCode, ApiVersions.ApiVersion1, $"{MdmRoutes.WebFrameworkSwMassiveOperation}/{operation.Id}");
                    notification.Detail = TrnNotificationDetail.OperationCompletedWithSuccess.Wrap();
                    notification.Message = string.Format(Context.Resources.GetResource("NotificationMessagemassiveImportSuccess", Context.User.GetCultureInfo()), operationInfo);
                    notification.Timestamp = DateTime.Now;
                    notification.PluginCode = operation.PluginCode;
                    notification.Area = TrnNotificationArea.Import.Wrap(Context);
                    break;

                case TrnOperationStatus.Canceled:
                    break;

                default:
                    break;
            }

            if (notification != null)
            {
                notificationBroadcaster?.BroadcastUser(notification, TrnDtoSettings.Default, operation.UserId);
                uow.AccountNotification.CreateSwNotification(notification);
            }
            return notification;
        }
    }
}