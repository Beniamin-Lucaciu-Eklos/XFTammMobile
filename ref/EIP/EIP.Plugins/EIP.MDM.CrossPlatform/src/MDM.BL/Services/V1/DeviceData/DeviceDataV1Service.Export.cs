using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData
{
    public partial class DeviceDataV1Service
    {
        public async Task SendDeviceDataToRetiEnergiaV1Async(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(SendDeviceDataToRetiEnergiaV1Async)}: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            CleanupMarkedItemsForExport();

            await ExportDeviceDataAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                    .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        private async Task ExportDeviceDataAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(ExportDeviceDataAsync)} : {message}"; };

            Func<int, CancellationToken, Task<MarkedData<InternalDeviceRawDataToExportV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };
                var markedItemsToExport = MarkForExport(searchSettings);

                return Task.FromResult(markedItemsToExport);
            };

            Func<MarkedData<InternalDeviceRawDataToExportV1>, CancellationToken, Task> onProcessData = async (markedData, ct) =>
            {
                List<InternalSentErpDeviceDataV1> sentDeviceData;
                UnitOfWork.Logger.WriteDebug($"Exporting items with marker {markedData?.Marker}");

                var token = UnitOfWork.Framework.GetEipAuthToken();

                var deviceDataToExport = markedData?.Items?.ToList();
                if (deviceDataToExport.IsNullOrEmpty())
                {
                    UnitOfWork.Logger.WriteWarning("No item to export provided");
                    return;
                }

                var destinations = deviceDataToExport.Select(x => x.Destination)?.Distinct();
                if (destinations.IsNullOrEmpty())
                {
                    UnitOfWork.Logger.WriteWarning("No item to export provided");
                    return;
                }

                foreach (var destination in destinations)
                {
                    sentDeviceData = null;
                    switch (destination)
                    {
                        case MdmDeviceDataDestinationType.MDMM:
                            var terranovaReadingsCommParams = BuildCommunicationParametersDictionary(MdmErpCode.TerranovaReadings);
                            if (terranovaReadingsCommParams == null)
                            {
                                string message = $"Could not find plugin parameters for Erp code {MdmErpCode.TerranovaReadings}";
                                UnitOfWork.Logger.WriteError(GetCompleteLogMessage(message));
                                continue;
                            }
                            var mdmmExportItems = deviceDataToExport.Where(x => x.Destination == MdmDeviceDataDestinationType.MDMM).ToList();
                            sentDeviceData = await ExportDeviceDataToTerranovaReadings(mdmmExportItems, terranovaReadingsCommParams, token, ct);

                            break;
                        case MdmDeviceDataDestinationType.MDMW:
                        default:
                            var terranovaWorkForceCommParams = BuildCommunicationParametersDictionary(MdmErpCode.TerranovaWorkForce);
                            if (terranovaWorkForceCommParams == null)
                            {
                                string message = $"Could not find plugin parameters for Erp code {MdmErpCode.TerranovaWorkForce}";
                                UnitOfWork.Logger.WriteError(GetCompleteLogMessage(message));
                                continue;
                            }
                            var mdmwExportItems = deviceDataToExport.Where(x => x.Destination == MdmDeviceDataDestinationType.MDMW).ToList();
                            sentDeviceData = await ExportDeviceDataToTerranovaWorkForce(mdmwExportItems, terranovaWorkForceCommParams, token, ct);

                            break;
                    }

                    if (sentDeviceData != null)
                    {
                        _repo.BulkInsertForExportedItems(sentDeviceData);
                        UnitOfWork.Logger.WriteInfo(GetCompleteLogMessage($"Inserted {sentDeviceData.Count} sent items in exported device data table for {destination}"));

                        int deletedItems = _repo.DeleteItemsToExport(sentDeviceData);
                        UnitOfWork.Logger.WriteInfo(GetCompleteLogMessage($"Deleted {deletedItems} items from the table of device data to export for {destination}"));
                    }
                    else
                    {
                        UnitOfWork.Logger.WriteWarning(GetCompleteLogMessage($"No device data exported to {destination}"));
                    }
                }
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"No items found! Exiting..."));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                Unmark(markers, GetCompleteLogMessage);
                return Task.CompletedTask;
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessData, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken)
                    .ConfigureAwait(false);
        }

        private async Task<List<InternalSentErpDeviceDataV1>> ExportDeviceDataToTerranovaReadings(List<InternalDeviceRawDataToExportV1> deviceDataToExport, Dictionary<string, PluginCommunicationParameters> companiesCommParameters, string token, CancellationToken ct)
        {
            UnitOfWork.Logger.WriteDebug($"Exporting {deviceDataToExport.Count()} items to MDMM");
            var sentDeviceData = new List<InternalSentErpDeviceDataV1>();

            if (deviceDataToExport.IsNullOrEmpty())
            {
                UnitOfWork.Logger.WriteDebug("No item provided to export to MDMM");
                return null;
            }

            DateTime dtNow = DateTime.Now;
            var idnsToExport = deviceDataToExport.Select(x => x.Idn).Distinct();
            foreach (var currIdn in idnsToExport)
            {
                if (!companiesCommParameters.ContainsKey(currIdn))
                {
                    UnitOfWork.Logger.WriteError($"No communication parameter found for MDMM with IDN {currIdn}");
                    continue;
                }
                var pluginCommunicationParameters = companiesCommParameters[currIdn];
                if (pluginCommunicationParameters == null)
                {
                    UnitOfWork.Logger.WriteError($"Null communication parameters found for MDMM with IDN {currIdn}");
                    continue;
                }

                var deviceDataForIdn = deviceDataToExport.Where(x => x.Idn == currIdn).ToList();

                var processedItems = await _repoTerranovaReadings.SendReachabilityStatusInfoAsync(pluginCommunicationParameters.ApiUrl, pluginCommunicationParameters.EIPMode, token, deviceDataForIdn, ct).ConfigureAwait(false);
                var sentItems = processedItems.Where(x => x.CommunicationOutcome?.Result != MdmErpNotificationCommunicationResult.AskForRetry).ToList();

                AddSentItems(sentItems, deviceDataForIdn, sentDeviceData);
            }

            return sentDeviceData;
        }

        private async Task<List<InternalSentErpDeviceDataV1>> ExportDeviceDataToTerranovaWorkForce(List<InternalDeviceRawDataToExportV1> deviceDataToExport, Dictionary<string, PluginCommunicationParameters> companiesCommParameters, string token, CancellationToken ct)
        {
            UnitOfWork.Logger.WriteDebug($"Exporting {deviceDataToExport.Count()} items to MDMW");
            var sentDeviceData = new List<InternalSentErpDeviceDataV1>();

            if (deviceDataToExport.IsNullOrEmpty())
            {
                UnitOfWork.Logger.WriteDebug("No item provided to export to MDMW");
                return null;
            }

            var idnsToExport = deviceDataToExport.Select(x => x.Idn).Distinct();
            foreach (var currIdn in idnsToExport)
            {
                if (!companiesCommParameters.ContainsKey(currIdn))
                {
                    UnitOfWork.Logger.WriteError($"No communication parameter found for MDMW with IDN {currIdn}");
                    continue;
                }
                var pluginCommunicationParameters = companiesCommParameters[currIdn];
                if (pluginCommunicationParameters == null)
                {
                    UnitOfWork.Logger.WriteError($"Null communication parameters found for MDMW with IDN {currIdn}");
                    continue;
                }

                var deviceDataForIdn = deviceDataToExport.Where(x => x.Idn == currIdn).ToList();

                var processedItems = await _repoTerranovaWorkForce.SendCommissioningInfoAsync(pluginCommunicationParameters.ApiUrl, pluginCommunicationParameters.EIPMode, token, deviceDataForIdn, ct).ConfigureAwait(false);
                var sentItems = processedItems.Where(item => item.CommunicationOutcome?.Result != MdmErpNotificationCommunicationResult.AskForRetry).ToList();

                AddSentItems(sentItems, deviceDataForIdn, sentDeviceData);
            }

            return sentDeviceData;
        }

        private void AddSentItems(List<InternalErpNotificationCommunicationOutcomeV1> sentItems, List<InternalDeviceRawDataToExportV1> deviceDataToExport, List<InternalSentErpDeviceDataV1> sentDeviceData)
        {
            DateTime dtNow = DateTime.Now;

            if (!sentItems.IsNullOrEmpty())
            {
                sentItems.ForEach(sentItem =>
                {
                    var exportedData = deviceDataToExport.Where(dataToExport => dataToExport.Id == sentItem.Id).FirstOrDefault();
                    if (exportedData != null)
                    {
                        sentDeviceData.Add(new InternalSentErpDeviceDataV1
                        {
                            DeviceData = exportedData,
                            OutcomeReceived = sentItem.Details ?? string.Empty,
                            SendDate = dtNow,
                        });
                    }
                });
            }
        }

        private void AddSentItems(List<InternalErpNotificationCommunicationInfoV1> communicationItemInfo, List<InternalDeviceRawDataToExportV1> deviceDataToExport, List<InternalSentErpDeviceDataV1> sentDeviceData)
        {
            DateTime dtNow = DateTime.Now;

            if (!communicationItemInfo.IsNullOrEmpty())
            {
                communicationItemInfo.ForEach(sentItem =>
                {
                    var exportedData = deviceDataToExport.Where(dataToExport => dataToExport.Id == sentItem?.CommunicationOutcome.Id).FirstOrDefault();
                    if (exportedData != null)
                    {
                        sentDeviceData.Add(new InternalSentErpDeviceDataV1
                        {
                            DeviceData = exportedData,
                            RequestSent = sentItem.RequestSent,
                            OutcomeReceived = sentItem?.CommunicationOutcome.Details ?? string.Empty,
                            SendDate = dtNow,
                        });
                    }
                });
            }
        }        

        /// <param name="erpCode">The ERP to get the parameters for.</param>
        /// <returns>A dictionary of communication parameters divided by IDN for the specified ERP code</returns>
        private Dictionary<string, PluginCommunicationParameters> BuildCommunicationParametersDictionary(string erpCode)
        {
            var res = new Dictionary<string, PluginCommunicationParameters>();

            CleanPluginCommunicationParametersContextCache();

            var companies = UnitOfWork.Framework.SearchCompanies(false, null, null);

            foreach (var company in companies)
            {
                SINFOKEY key = TrnModelKey.FromId<SINFOKEY>(company.Id, UnitOfWork.Encryptor);
                var commParams = GetPluginCommunicationParameters(company.Id, erpCode);

                res.Add(key.IDN, commParams);
            }

            return res;
        }

        private MarkedData<InternalDeviceRawDataToExportV1> MarkForExport(TrnSearchSettingsV1 settings)
        {
            var exportMarker = GetNewNumericProcessingMarker();

            var markedItems = new MarkedData<InternalDeviceRawDataToExportV1>() { Marker = $"{exportMarker}" };
            markedItems.Items = _repo.MarkForExport(exportMarker, settings);

            UnitOfWork.Logger.WriteDebug($"Marked with tag {exportMarker} for export {markedItems.Items?.Count()} device data ");

            return markedItems;
        }

        private void Unmark(List<string> tags, Func<string, string> logMessage)
        {
            if (tags.IsNullOrEmpty())
                return;

            int unmarkedItems = _repo.UnmarkExport(tags);

            if (unmarkedItems > 0)
                UnitOfWork.Logger.WriteDebug(logMessage($"Removed {tags.Count} processing markers for {unmarkedItems} erp notifications"));
        }
        
        private void CleanupMarkedItemsForExport()
        {
            string cleanupTag = GetCleanupProcessingMarker();

            int cleanedUpCommands = _repo.UnmarkExportForCleanup(cleanupTag);

            if (cleanedUpCommands > 0)
                UnitOfWork.Logger.WriteDebug($"Removed processing markers older than \"{cleanupTag}\" for {cleanedUpCommands} device data export");
        }
    }
}
