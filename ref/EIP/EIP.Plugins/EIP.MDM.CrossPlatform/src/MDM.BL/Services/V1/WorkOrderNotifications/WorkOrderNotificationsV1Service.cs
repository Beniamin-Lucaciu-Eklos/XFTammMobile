using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.PerformanceNotification;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrderNotifications
{
    public partial class WorkOrderNotificationsV1Service : MdmV1Service<IMdmUnitOfWork>, IWorkOrderNotificationsV1Service
    {
        private readonly IErpNotificationV1Repository _repoErpNotifications;
        private readonly ICompanySettingV1Repository _repoCompanySettings;
        private readonly IWorkOrdersPerfomanceNotificationV1Repository _repoWorkOrderPerformanceRetiNotifcations;

        public WorkOrderNotificationsV1Service(IErpNotificationV1Repository repoErpNotifications, ICompanySettingV1Repository repoCompanySettings, IWorkOrdersPerfomanceNotificationV1Repository repoWorkOrderPerformanceRetiNotifcations)
        {
            _repoErpNotifications = repoErpNotifications;
            _repoCompanySettings = repoCompanySettings;
            _repoWorkOrderPerformanceRetiNotifcations = repoWorkOrderPerformanceRetiNotifcations;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoErpNotifications.UnitOfWork = UnitOfWork;
            _repoCompanySettings.UnitOfWork = UnitOfWork;
            _repoWorkOrderPerformanceRetiNotifcations.UnitOfWork = UnitOfWork;
        }

        public async Task ComputePerformanceAndNotifyForRetiEnergiaAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"WorkOrderNotifications:ComputePerformanceAndNotifyForRetiEnergia: {message}";
            };

            UnitOfWork.Logger.WriteInfo(GetCompleteLogMessage("START Scheduler Instance"));

            CleanupMarkedNotifications(cancellationToken, new TrnStringArrayFilter(new string[] { MdmErpNotificationCode.WorkOrdersPerformance }));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            if (maxItemsPerIteration > MdmConstants.DefaultMaxBulkUpdateItems)
                maxItemsPerIteration = MdmConstants.DefaultMaxBulkUpdateItems;

            List<string> companyIdItemsEnabledForRetiEnergia = LoadCompanyIdItemsForRetiEnergiaInterface();

            CreateMissingRows(companyIdItemsEnabledForRetiEnergia);

            await ProcessAsync(companyIdItemsEnabledForRetiEnergia, maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            await NotifyAsync(companyIdItemsEnabledForRetiEnergia, MdmErpNotificationCode.WorkOrdersPerformance, maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            UnitOfWork.Logger.WriteInfo(GetCompleteLogMessage("END Scheduler Instance"));
        }

        private void CreateMissingRows(List<string> companyIdItems)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"WorkOrderNotifications:ComputePerformanceAndNotifyForRetiEnergia:CreateMissingRows: {message}";
            };

            var moduleCON9 = MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem;

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Creating missing rows for IDN with module '{moduleCON9}' enabled on CFGNEG..."));

            int createdRows = _repoErpNotifications.CreateMissingRowsForRetiEnergiaWorkOrdersPerformance(companyIdItems);

            if (createdRows > 0)
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Created {createdRows} missing rows for IDN with module '{moduleCON9}' enabled on CFGNEG"));
            }
            else
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"No missing rows found for IDN with module '{moduleCON9}' enabled on CFGNEG"));
            }
        }

        private Task ProcessAsync(List<string> companyIdItemsEnabledForRetiEnergia, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"WorkOrderNotifications:ComputePerformanceAndNotifyForRetiEnergia:Process: {message}";
            };

            Func<int, CancellationToken, Task<MarkedData<InternalErpNotificationV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var notificationKindForWorkOrdersPerformance = new TrnStringArrayFilter(MdmErpNotificationCode.WorkOrdersPerformance);

                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedErpNotifications = MarkErpNotificationsForProcessing(companyIdItemsEnabledForRetiEnergia, notificationKindForWorkOrdersPerformance, searchSettings);

                return Task.FromResult(markedErpNotifications);
            };

            Func<MarkedData<InternalErpNotificationV1>, CancellationToken, Task> onProcessData = (markedData, ct) =>
            {
                var processedErpNotications = ProcessForRetiEnergiaWorkOrdersPerformance(markedData.Marker);

                int updatedProcessedItems = 0;

                if (processedErpNotications.Count > 0)
                {
                    updatedProcessedItems = _repoErpNotifications.BulkUpdateForProcessedItems(processedErpNotications);

                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Updated {updatedProcessedItems} rows"));

                    if (updatedProcessedItems != processedErpNotications.Count)
                        UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Something went wrong on BulkUpdateForProcessedItems: updated {updatedProcessedItems} rows, expected {processedErpNotications.Count}"));
                }

                return Task.CompletedTask;
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No WorkOrderPerformance items for Processing found! Exiting..."));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                Unmark(markers, GetCompleteLogMessage);
                return Task.CompletedTask;
            };

            return ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessData, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }

        private MarkedData<InternalErpNotificationV1> MarkErpNotificationsForProcessing(List<string> companyIdItemsEnabledForRetiEnergia, TrnStringArrayFilter notificationType, TrnSearchSettingsV1 settings)
        {
            string processingMarker = GetNewProcessingMarker();

            var markedNotifications = new MarkedData<InternalErpNotificationV1>() { Marker = processingMarker };

            try
            {
                markedNotifications.Items = _repoErpNotifications.MarkForProcessing(companyIdItemsEnabledForRetiEnergia, processingMarker, notificationType, settings);
                UnitOfWork.Logger.WriteDebug($"Marked for processing with tag \"{processingMarker}\" {markedNotifications.Items?.Count()} Erp notifications for Work Order Performance");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Failed mark Erp notifications with tag \"{processingMarker}\": {ex.Message}");
            }

            return markedNotifications;
        }

        private List<InternalProcessedErpNotificationV1> ProcessForRetiEnergiaWorkOrdersPerformance(string marker)
        {
            try
            {
                List<InternalProcessedErpNotificationV1> items = new List<InternalProcessedErpNotificationV1>();

                items = _repoWorkOrderPerformanceRetiNotifcations.ProcessForRetiEnergiaWorkOrdersPerformance(marker);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private Task NotifyAsync(List<string> companyIdItemsEnabledForRetiEnergia,
                                    string notificationKind,
                                    int maxItemsPerIteration,
                                    int maxIterations,
                                    CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"WorkOrderNotifications:ComputePerformanceAndNotifyForRetiEnergia:NotifyForRetiEnergia: {message}";
            };

            Func<int, CancellationToken, Task<MarkedData<InternalErpNotificationV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var fltNotificationKind = new TrnStringArrayFilter(notificationKind);

                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedErpNotifications = MarkErpNotificationsForNotification(companyIdItemsEnabledForRetiEnergia, fltNotificationKind, searchSettings);

                return Task.FromResult(markedErpNotifications);
            };

            Func<MarkedData<InternalErpNotificationV1>, CancellationToken, Task> onProcessData = async (markedData, ct) =>
            {
                List<InternalSentErpNotificationV1> sentErpNotifications = new List<InternalSentErpNotificationV1>();

                //DISPOSING TO BE TESTED 
                sentErpNotifications = await NotifyToRetiEnergiaAsync(markedData.Items.ToList(), ct).ConfigureAwait(false);

                int updatedSentItems = 0;

                if (sentErpNotifications.Count > 0)
                {
                    updatedSentItems = _repoErpNotifications.BulkUpdateForSentItems(sentErpNotifications);
                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Updated {updatedSentItems} sent items"));

                    if (updatedSentItems != sentErpNotifications.Count)
                        UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Something went wrong on BulkUpdateForSentItems: updated {updatedSentItems} sent items, expected {sentErpNotifications.Count}: continue anyway..."));
                }
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No items for Notification found! Exiting..."));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                Unmark(markers, GetCompleteLogMessage);
                return Task.CompletedTask;
            };

            return ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessData, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }

        private MarkedData<InternalErpNotificationV1> MarkErpNotificationsForNotification(List<string> companyIdItemsEnabledForRetiEnergia, TrnStringArrayFilter notificationKind, TrnSearchSettingsV1 settings)
        {
            string processingMarker = GetNewProcessingMarker();

            var markedNotifications = new MarkedData<InternalErpNotificationV1>() { Marker = processingMarker };

            try
            {
                markedNotifications.Items = _repoErpNotifications.MarkForNotification(companyIdItemsEnabledForRetiEnergia, processingMarker, notificationKind, settings);
                UnitOfWork.Logger.WriteDebug($"Marked for notification with tag \"{processingMarker}\" {markedNotifications.Items?.Count()} Erp notifications for WorkOrderPerformance");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Failed mark Erp notifications with tag \"{processingMarker}\": {ex.Message}");
            }

            return markedNotifications;
        }


        private async Task<List<InternalSentErpNotificationV1>> NotifyToRetiEnergiaAsync(List<InternalErpNotificationV1> erpNotifications,
                                                                                            CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"WorkOrderNotifications:ComputePerformanceAndNotifyForRetiEnergia:{nameof(NotifyToRetiEnergiaAsync)}: {message}";
            };

            List<InternalSentErpNotificationV1> overallSentItems = new List<InternalSentErpNotificationV1>();

            string token = UnitOfWork.Framework.GetEipAuthToken();

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Got Token: {token}"));

            // group by CompanyId
            IEnumerable<IGrouping<string, InternalErpNotificationV1>> erpNotificationsGroupedByCompanyId = erpNotifications.GroupBy(x => x.CompanyId);

            // for each CompanyId: 
            foreach (IGrouping<string, InternalErpNotificationV1> erpNotificationsOfCompanyId in erpNotificationsGroupedByCompanyId)
            {
                try
                {
                    string companyId = erpNotificationsOfCompanyId.Key;

                    // 1. load communication parameters
                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Load communication parameters for CompanyId: {erpNotificationsOfCompanyId.Key}"));
                    var pluginParameters = LoadCommunicationParameters(companyId);

                    if (!pluginParameters.IsValid())
                    {
                        throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmErrorCode.InvalidConfiguration, $"Could not retrieve plugin settings for CompanyId: {companyId}, ErpCode: {MdmErpCode.TerranovaWorkForce}{Environment.NewLine}{pluginParameters.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}", null);
                    }

                    // 2. send to TerranovaWorkForce
                    UnitOfWork.Logger.WriteDebug($"Start sending a block of {erpNotificationsOfCompanyId?.Count() ?? 0} WorkOrderPerformance items to EIP.RETI");

                    List<InternalSentErpNotificationV1> sentItemsForCompanyId = new List<InternalSentErpNotificationV1>();

                    foreach (InternalErpNotificationV1 erpNotification in erpNotificationsOfCompanyId)
                    {
                        var workOrderPerformanceItem = erpNotification.Raw.DeserializeJson<WorkOrderPerformanceV1>(UnitOfWork.Context);

                        //DISPOSING TO BE TESTED 
                        InternalErpNotificationCommunicationOutcomeV1 outcome = await _repoWorkOrderPerformanceRetiNotifcations.SendWorkOrderPerformanceAsync(pluginParameters.ApiUrl, pluginParameters.EIPMode, token, workOrderPerformanceItem, cancellationToken)
                                            .ConfigureAwait(false);

                        switch (outcome.Result)
                        {
                            case MdmErpNotificationCommunicationResult.Success:
                            case MdmErpNotificationCommunicationResult.Failed:
                                sentItemsForCompanyId.Add(new InternalSentErpNotificationV1()
                                {
                                    Id = erpNotification.Id,
                                    SendDate = DateTime.Now,
                                    OutcomeReceived = outcome.Details
                                });
                                break;
                        }
                    }

                    overallSentItems.AddRange(sentItemsForCompanyId);

                    UnitOfWork.Logger.WriteDebug($"End sending a block of {erpNotificationsOfCompanyId?.Count() ?? 0} WorkOrderPerformance items to EIP.RETI");
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Failed to send WorkOrderPerformance items to EIP.RETI: {ex.Message}");
                }
            }

            return overallSentItems;
        }

        /// <summary>
        /// retrive companyIds ONLY for companies having at least one module enabled among CON9, CN61, CN21
        /// </summary>
        /// <returns></returns>
        private List<string> LoadCompanyIdItemsForRetiEnergiaInterface()
        {
            string[] modulesToSearch = {
                MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem,
                MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem,
                MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem,
                MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem,
            };

            List<string> companyIdItems = UnitOfWork.Framework.SearchForCompanyIdsWithModulesEnabled(modulesToSearch, new TrnSearchSettingsV1());

            return companyIdItems;
        }

        private void CleanupMarkedNotifications(CancellationToken cancellationToken, TrnStringArrayFilter code)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string cleanupTag = GetCleanupProcessingMarker();

            cancellationToken.ThrowIfCancellationRequested();

            int cleanedUpNotifications = _repoErpNotifications.UnmarkForCleanup(cleanupTag, code);
            if (cleanedUpNotifications > 0)
                UnitOfWork.Logger.WriteDebug($"Removed processing markers older than \"{cleanupTag}\" for {cleanedUpNotifications} Erp Notifications ({code.Value.SafeJoin(TrnSeparators.ValuesSeparator)})");
        }

        private void Unmark(List<string> tags, Func<string, string> logMessage)
        {
            try
            {
                int unmarkedNotifications = _repoErpNotifications.Unmark(tags);
                UnitOfWork.Logger.WriteDebug(logMessage($"Removed processing markers \"{tags.SafeJoin(TrnSeparators.PropertiesSeparator)}\" for {unmarkedNotifications} Erp notifications"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(logMessage($"Failed Removed processing markers \"{tags.SafeJoin(TrnSeparators.PropertiesSeparator)}\": {ex.Message} "));
            }
        }
    }
}