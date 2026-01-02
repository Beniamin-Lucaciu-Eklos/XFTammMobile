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
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications.Content;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeter2GEnabling;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeterCommissioning;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeterNotifications;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeterNotifications
{
    public partial class SupplyPointMeterNotificationsV1Service : MdmV1Service<IMdmUnitOfWork>, ISupplyPointMeterNotificationsV1Service
    {
        private readonly IErpNotificationV1Repository _repoErpNotifications;
        private readonly ISupplyPointMeterCommissioningV1Repository _repoSupplyPointMeterCommissioning;
        private readonly ISupplyPointMeter2GEnablingV1Repository _repoSupplyPointMeter2GEnabling;
        private readonly ICompanySettingV1Repository _repoCompanySettings;

        public SupplyPointMeterNotificationsV1Service(IErpNotificationV1Repository repoErpNotifications, ISupplyPointMeterCommissioningV1Repository repoSupplyPointMeterCommissioning, ICompanySettingV1Repository repoCompanySettings, ISupplyPointMeter2GEnablingV1Repository repoSupplyPointMeter2GEnabling)
        {
            _repoErpNotifications = repoErpNotifications;
            _repoSupplyPointMeterCommissioning = repoSupplyPointMeterCommissioning;
            _repoCompanySettings = repoCompanySettings;
            _repoSupplyPointMeter2GEnabling = repoSupplyPointMeter2GEnabling;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoErpNotifications.UnitOfWork = UnitOfWork;
            _repoSupplyPointMeterCommissioning.UnitOfWork = UnitOfWork;
            _repoCompanySettings.UnitOfWork = UnitOfWork;
            _repoSupplyPointMeter2GEnabling.UnitOfWork = UnitOfWork;
        }

        public async Task ApplyCommissioningAlghorithmAndNotifyToErpAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"SupplyPointMeterNotifications:ApplyCommissioningAlghorithmAndNotifyToErp: {message}";
            };

            UnitOfWork.Logger.WriteInfo(GetCompleteLogMessage("START Scheduler Instance"));

            CleanupMarkedNotifications(cancellationToken, new TrnStringArrayFilter(new string[] { MdmErpNotificationCode.Commissioning }));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            if (maxItemsPerIteration > MdmConstants.DefaultMaxBulkUpdateItems)
                maxItemsPerIteration = MdmConstants.DefaultMaxBulkUpdateItems;

            List<string> companyIdItemsEnabledForRetiEnergia = LoadCompanyIdItemsForRetiEnergiaInterface();

            cancellationToken.ThrowIfCancellationRequested();

            CreateMissingRowsForCommissioning(companyIdItemsEnabledForRetiEnergia);

            await ProcessForCommissioningAsync(companyIdItemsEnabledForRetiEnergia, maxItemsPerIteration, cancellationToken)
                .ConfigureAwait(false);

            await NotifyForRetiEnergiaAsync(companyIdItemsEnabledForRetiEnergia, MdmErpNotificationCode.Commissioning, maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            UnitOfWork.Logger.WriteInfo(GetCompleteLogMessage("END Scheduler Instance"));
        }

        public async Task Apply2GEnablingAlghorithmAndNotifyToErpAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"SupplyPointMeterNotifications:{nameof(Apply2GEnablingAlghorithmAndNotifyToErpAsync)}: {message}";
            };

            UnitOfWork.Logger.WriteInfo(GetCompleteLogMessage("START Scheduler Instance"));

            CleanupMarkedNotifications(cancellationToken, new TrnStringArrayFilter(new string[] { MdmErpNotificationCode._2GEnabling }));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            if (maxItemsPerIteration > MdmConstants.DefaultMaxBulkUpdateItems)
                maxItemsPerIteration = MdmConstants.DefaultMaxBulkUpdateItems;

            List<string> companyIdItemsEnabledForRetiEnergia = LoadCompanyIdItemsForRetiEnergiaInterface();

            CreateMissingRowsFor2GEnabling(companyIdItemsEnabledForRetiEnergia);

            await ProcessFor2GEnablingAsync(companyIdItemsEnabledForRetiEnergia, maxItemsPerIteration, cancellationToken)
                .ConfigureAwait(false);

            await NotifyForRetiEnergiaAsync(companyIdItemsEnabledForRetiEnergia, MdmErpNotificationCode._2GEnabling, maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            UnitOfWork.Logger.WriteInfo(GetCompleteLogMessage("END Scheduler Instance"));
        }

        /// <summary>
        /// retrive companyIds ONLY for companies having CON1 module enabled
        /// </summary>
        /// <returns></returns>
        private List<string> LoadCompanyIdItemsForRetiEnergiaInterface()
        {
            List<string> companyIdItems = new List<string>();

            List<CompanyMainInfoV1> companiesWithModuleEnabled = UnitOfWork.Framework.SearchForCompaniesWithModuleEnabled(MdmSwSettingConstants.ModuleCodeForRetiEnergiaMasterfilesAndMeasurementInterface, new TrnSearchSettingsV1());

            if (companiesWithModuleEnabled != null && companiesWithModuleEnabled.Count > 0)
            {
                companyIdItems = companiesWithModuleEnabled.Select(x => x.Id).ToList();
            }

            return companyIdItems;
        }

        private Task ProcessForCommissioningAsync(List<string> companyIdItemsEnabledForRetiEnergia, int maxItemsPerIteration, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"SupplyPointMeterNotifications:ApplyCommissioningAlghorithmAndNotifyToErp:ProcessForCommissioning: {message}";
            };

            Func<int, CancellationToken, Task<MarkedData<InternalErpNotificationV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var notificationKindForCommissioning = new TrnStringArrayFilter(MdmErpNotificationCode.Commissioning);

                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedErpNotifications = MarkErpNotificationsForProcessing(companyIdItemsEnabledForRetiEnergia, notificationKindForCommissioning, searchSettings);

                return Task.FromResult(markedErpNotifications);
            };

            Func<MarkedData<InternalErpNotificationV1>, CancellationToken, Task> onProcessData = (markedData, ct) =>
            {
                var processedErpNotications = ProcessForRetiEnergiaCommissioning(markedData.Marker);

                if (processedErpNotications.Count > 0)
                {
                    var updatedProcessedItems = _repoErpNotifications.BulkUpdateForProcessedItems(processedErpNotications);

                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Updated {updatedProcessedItems} rows"));

                    if (updatedProcessedItems != processedErpNotications.Count)
                        UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Something went wrong on BulkUpdateForProcessedItems: updated {updatedProcessedItems} rows, expected {processedErpNotications.Count}: continue anyway..."));
                }

                return Task.CompletedTask;
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No SupplyPoint Meter Commissioning items for Processing found! Exiting..."));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                Unmark(markers, GetCompleteLogMessage);
                return Task.CompletedTask;
            };

            return ApplyCompletedProcessingStrategyAsync(maxItemsPerIteration, getDataToBeProcessed, onProcessData, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }

        private Task ProcessFor2GEnablingAsync(List<string> companyIdItemsEnabledForRetiEnergia, int maxItemsPerIteration, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"SupplyPointMeterNotifications:{nameof(Apply2GEnablingAlghorithmAndNotifyToErpAsync)}:{nameof(ProcessFor2GEnablingAsync)}: {message}";
            };

            Func<int, CancellationToken, Task<MarkedData<InternalErpNotificationV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var notificationKindFor2G = new TrnStringArrayFilter(MdmErpNotificationCode._2GEnabling);

                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedErpNotifications = MarkErpNotificationsForProcessing(companyIdItemsEnabledForRetiEnergia, notificationKindFor2G, searchSettings);

                return Task.FromResult(markedErpNotifications);
            };

            Func<MarkedData<InternalErpNotificationV1>, CancellationToken, Task> onProcessData = (markedData, ct) =>
            {
                var processedErpNotications = ProcessForRetiEnergia2GEnabling(markedData.Marker);

                int updatedProcessedItems = 0;

                if (processedErpNotications.Count > 0)
                {
                    updatedProcessedItems = _repoErpNotifications.BulkUpdateForProcessedItems(processedErpNotications);

                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Updated {updatedProcessedItems} rows"));

                    if (updatedProcessedItems != processedErpNotications.Count)
                        UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Something went wrong on BulkUpdateForProcessedItems: updated {updatedProcessedItems} rows, expected {processedErpNotications.Count}: continue anyway..."));
                }

                return Task.CompletedTask;
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No SupplyPoint Meter 2G Enabling items for Processing found! Exiting..."));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                Unmark(markers, GetCompleteLogMessage);
                return Task.CompletedTask;
            };

            return ApplyCompletedProcessingStrategyAsync(maxItemsPerIteration, getDataToBeProcessed, onProcessData, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }

        private Task NotifyForRetiEnergiaAsync(List<string> companyIdItemsEnabledForRetiEnergia, string notificationKind, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"NotifyForRetiEnergia: {message}";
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

                var notifications = markedData.Items.ToList();

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Marked {notifications.Count()} items with marker {markedData.Marker}"));

                switch (notificationKind)
                {
                    case MdmErpNotificationCode.Commissioning:
                        sentErpNotifications = await NotifyCommissioningToTerranovaReadingsAsync(notifications, ct).ConfigureAwait(false);
                        break;

                    case MdmErpNotificationCode._2GEnabling:
                        sentErpNotifications = await Notify2GEnablingToTerranovaWorkForceAsync(notifications, ct).ConfigureAwait(false);
                        break;

                    default:
                        throw new NotImplementedException($"NotificationsCode {notificationKind} not supported yet!");
                }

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

        private void CreateMissingRowsForCommissioning(List<string> companyIdItems)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"SupplyPointMeterCommissioning:ApplyCommissioningAlghorithmAndNotifyToErp:CreateMissingRowsForCommissioning: {message}";
            };

            // create missing M_NTFE rows for IDNs having CFGNEG param "CON1" enabled

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Creating missing rows for IDN with module '{MdmSwSettingConstants.ModuleCodeForRetiEnergiaMasterfilesAndMeasurementInterface}' enabled on CFGNEG..."));

            int createdRows = _repoErpNotifications.CreateMissingRowsForRetiEnergiaCommissioning(companyIdItems);

            if (createdRows > 0)
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Created {createdRows} missing rows for IDN with module '{MdmSwSettingConstants.ModuleCodeForRetiEnergiaMasterfilesAndMeasurementInterface}' enabled on CFGNEG"));
            }
            else
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"No missing rows found for IDN with module '{MdmSwSettingConstants.ModuleCodeForRetiEnergiaMasterfilesAndMeasurementInterface}' enabled on CFGNEG"));
            }
        }

        private void CreateMissingRowsFor2GEnabling(List<string> companyIdItems)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"SupplyPointMeterCommissioning:Apply2GEnablingAlghorithmAndNotifyToErp:CreateMissingRowsFor2GEnabling: {message}";
            };

            // create missing M_NTFE rows for IDNs having CFGNEG param "CON1" enabled

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Creating missing rows for IDN with module '{MdmSwSettingConstants.ModuleCodeForRetiEnergiaMasterfilesAndMeasurementInterface}' enabled on CFGNEG..."));

            int createdRows = _repoErpNotifications.CreateMissingRowsForRetiEnergia2GEnabling(companyIdItems);

            if (createdRows > 0)
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Created {createdRows} missing rows for IDN with module '{MdmSwSettingConstants.ModuleCodeForRetiEnergiaMasterfilesAndMeasurementInterface}' enabled on CFGNEG"));
            }
            else
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"No missing rows found for IDN with module '{MdmSwSettingConstants.ModuleCodeForRetiEnergiaMasterfilesAndMeasurementInterface}' enabled on CFGNEG"));
            }
        }

        private MarkedData<InternalErpNotificationV1> MarkErpNotificationsForProcessing(List<string> companyIdItemsEnabledForRetiEnergia, TrnStringArrayFilter notificationType, TrnSearchSettingsV1 settings)
        {
            string processingMarker = GetNewProcessingMarker();

            var markedNotifications = new MarkedData<InternalErpNotificationV1>() { Marker = processingMarker };

            try
            {
                markedNotifications.Items = _repoErpNotifications.MarkForProcessing(companyIdItemsEnabledForRetiEnergia, processingMarker, notificationType, settings);
                UnitOfWork.Logger.WriteDebug($"Marked for processing with tag \"{processingMarker}\" {markedNotifications.Items?.Count()} {notificationType?.Value.SafeJoin()} Erp notifications");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Failed mark Erp notifications with tag \"{processingMarker}\": {ex.Message}");
            }

            return markedNotifications;
        }

        private MarkedData<InternalErpNotificationV1> MarkErpNotificationsForNotification(List<string> companyIdItemsEnabledForRetiEnergia, TrnStringArrayFilter notificationKind, TrnSearchSettingsV1 settings)
        {
            string processingMarker = GetNewProcessingMarker();

            var markedNotifications = new MarkedData<InternalErpNotificationV1>() { Marker = processingMarker };

            try
            {
                markedNotifications.Items = _repoErpNotifications.MarkForNotification(companyIdItemsEnabledForRetiEnergia, processingMarker, notificationKind, settings);
                UnitOfWork.Logger.WriteDebug($"Marked for notification with tag \"{processingMarker}\" {markedNotifications.Items?.Count()} Erp notifications for Commissioning");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Failed mark Erp notifications with tag \"{processingMarker}\": {ex.Message}");
            }

            return markedNotifications;
        }

        private async Task<List<InternalSentErpNotificationV1>> NotifyCommissioningToTerranovaReadingsAsync(List<InternalErpNotificationV1> erpNotifications, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"SupplyPointMeterCommissioning:NotifyToTerranovaReadings: {message}";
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
                    var pluginParameters = LoadCommunicationParameters(companyId, MdmErpCode.TerranovaReadings);

                    if (!pluginParameters.IsValid())
                    {
                        throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmErrorCode.InvalidConfiguration, $"Could not retrieve plugin settings for CompanyId: {companyId}, ErpCode: {MdmErpCode.TerranovaReadings}{Environment.NewLine}{pluginParameters.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}", null);
                    }

                    // 2. send to TerranovaReadings
                    UnitOfWork.Logger.WriteDebug($"Start sending a block of {erpNotificationsOfCompanyId?.Count() ?? 0} SupplyPointMeter Commissioning items to MDMM");

                    var supplyPointMeterCommissioningItems = erpNotificationsOfCompanyId.Select(x => x.Raw.DeserializeJson<ErpNotificationSupplyPointMeterCommissioningContentV1>(UnitOfWork.Context));

                    var outcome = await _repoSupplyPointMeterCommissioning.SendCommissioningInfoAsync(pluginParameters.ApiUrl,
                                                                                                        pluginParameters.EIPMode,
                                                                                                        token,
                                                                                                        supplyPointMeterCommissioningItems,
                                                                                                        cancellationToken)
                                    .ConfigureAwait(false);

                    UnitOfWork.Logger.WriteDebug($"End sending a block of {erpNotificationsOfCompanyId?.Count() ?? 0} SupplyPointMeter Commissioning items to MDMM");

                    var dtNow = DateTime.Now;

                    List<InternalSentErpNotificationV1> sentItemsForCompanyId = new List<InternalSentErpNotificationV1>();

                    // assuming if mdmMOutcome.IsSuccess == true all items were sent to MDMM

                    if (outcome.Result == MdmErpNotificationCommunicationResult.Success)
                    {
                        erpNotificationsOfCompanyId.ToList().ForEach(x =>
                        {
                            sentItemsForCompanyId.Add(new InternalSentErpNotificationV1()
                            {
                                Id = x.Id,
                                SendDate = dtNow,
                                OutcomeReceived = outcome.Details
                            });
                        });
                    }

                    overallSentItems.AddRange(sentItemsForCompanyId);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Failed to send SupplyPointMeter Comissioning items to MDMM: {ex.Message}");
                }
            }

            return overallSentItems;
        }

        private async Task<List<InternalSentErpNotificationV1>> Notify2GEnablingToTerranovaWorkForceAsync(List<InternalErpNotificationV1> erpNotifications, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"SupplyPoint2GEnabling:NotifyToTerranovaWorkForce: {message}";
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
                    var pluginParameters = LoadCommunicationParameters(companyId, MdmErpCode.TerranovaWorkForce);

                    if (!pluginParameters.IsValid())
                    {
                        throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmErrorCode.InvalidConfiguration, $"Could not retrieve plugin settings for CompanyId: {companyId}, ErpCode: {MdmErpCode.TerranovaWorkForce}{Environment.NewLine}{pluginParameters.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}", null);
                    }

                    // 2. send to TerranovaWorkForce
                    UnitOfWork.Logger.WriteDebug($"Start sending a block of {erpNotificationsOfCompanyId?.Count() ?? 0} SupplyPointMeter 2G Enabling items to MDMW");

                    List<InternalSentErpNotificationV1> sentItemsForCompanyId = new List<InternalSentErpNotificationV1>();

                    foreach (InternalErpNotificationV1 erpNotification in erpNotificationsOfCompanyId)
                    {
                        var supplyPointMeter2GEnablingItem = erpNotification.Raw.DeserializeJson<ErpNotificationSupplyPointMeter2GEnablingContentV1>(UnitOfWork.Context);

                        //DISPOSING TO BE TESTED
                        InternalErpNotificationCommunicationOutcomeV1 outcome = await _repoSupplyPointMeter2GEnabling.Send2GEnablingInfoAsync(pluginParameters.ApiUrl, pluginParameters.EIPMode, token, supplyPointMeter2GEnablingItem, cancellationToken)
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

                            case MdmErpNotificationCommunicationResult.AskForRetry:
                                UnitOfWork.Logger.WriteWarning(GetCompleteLogMessage($"Need to re-send ErpNotification: {supplyPointMeter2GEnablingItem}. Received outcome {outcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));
                                break;
                        }
                    }

                    overallSentItems.AddRange(sentItemsForCompanyId);

                    UnitOfWork.Logger.WriteDebug($"End sending a block of {erpNotificationsOfCompanyId?.Count() ?? 0} SupplyPointMeter 2G Enabling items to MDMW");
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Failed to send SupplyPointMeter 2G Enabling items to MDMW: {ex.Message}");
                }
            }

            return overallSentItems;
        }

        private void Unmark(List<string> tags, Func<string, string> logMessage)
        {
            try
            {
                int unmarkedCommands = _repoErpNotifications.Unmark(tags);
                UnitOfWork.Logger.WriteDebug(logMessage($"Removed processing markers \"{tags.SafeJoin(TrnSeparators.PropertiesSeparator)}\" for {unmarkedCommands} Erp notifications"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(logMessage($"Failed Removed processing markers \"{tags.SafeJoin(TrnSeparators.PropertiesSeparator)}\": {ex.Message} "));
            }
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

        private List<InternalProcessedErpNotificationV1> ProcessForRetiEnergiaCommissioning(string marker)
        {
            try
            {
                List<InternalProcessedErpNotificationV1> items = new List<InternalProcessedErpNotificationV1>();

                items = _repoSupplyPointMeterCommissioning.ProcessForRetiEnergiaCommissioning(marker);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<InternalProcessedErpNotificationV1> ProcessForRetiEnergia2GEnabling(string marker)
        {
            try
            {
                List<InternalProcessedErpNotificationV1> items = new List<InternalProcessedErpNotificationV1>();

                items = _repoSupplyPointMeter2GEnabling.ProcessForRetiEnergia2GEnabling(marker);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}