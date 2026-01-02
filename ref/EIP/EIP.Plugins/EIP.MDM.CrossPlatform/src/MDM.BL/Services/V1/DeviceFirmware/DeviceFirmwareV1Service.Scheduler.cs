using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Firmware.Hes;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceFirmware
{
    public partial class DeviceFirmwareV1Service
    {
        public async Task AlignOnHesAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"AlignOnHes: {message}";
            };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            CleanupMarkedItems();

            Func<int, CancellationToken, Task<MarkedData<InternalDeviceFirmwareV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedData = MarkDeviceFirmwareToAlign(searchSettings);

                return Task.FromResult(markedData);
            };

            Func<InternalDeviceFirmwareV1, CancellationToken, Task> onProcessItem = (firmware, ct) =>
            {
                var pluginList = _repoFirmware.SearchPluginByFirmware(firmware.CompanyId, firmware.FileName);
                bool isAllPluginAligned = true;

                pluginList.ForEach(plugin =>
                {
                    bool isAlignedOnHes = AlignOnHes(firmware, plugin);
                    if (isAlignedOnHes)
                        _repoFirmware.UpdateFirmwareInfoAfterSinglePluginAlignment(firmware, DateTime.Now, plugin);

                    isAllPluginAligned &= isAlignedOnHes;

                });

                if (isAllPluginAligned)
                    _repoFirmware.UpdateFirmwareInfoAfterCompletedPluginAlignment(firmware.Id, DateTime.Now);

                return Task.CompletedTask;
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No Firmware found for Hes"));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                Unmark(markers);
                return Task.CompletedTask;
            };

            await ApplyStandardProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessItem, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken)
                    .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        public bool AlignOnHes(InternalDeviceFirmwareV1 firmware, InternalHesPluginMainInfoV1 plugin)
        {
            bool operation = false;

            try
            {
                //DISPOSING TO BE TESTED
                using (IFirmwareV1HesProxy firmwareHesRepository = FirmwareV1HesResolver.LoadFirmwareV1HexProxy(plugin, UnitOfWork))
                {
                    operation = firmwareHesRepository.AlignFirmware(firmware);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to align firmware on Hes { plugin?.ToString() }. Error: {ex.Message}");
                operation = false;
            }

            return operation;
        }

        private MarkedData<InternalDeviceFirmwareV1> MarkDeviceFirmwareToAlign(TrnSearchSettingsV1 settings)
        {
            string processingMarker = GetNewProcessingMarker();

            var markedData = new MarkedData<InternalDeviceFirmwareV1>() { Marker = processingMarker };

            markedData.Items = _repoFirmware.MarkToAlign(processingMarker, settings);
            UnitOfWork.Logger.WriteDebug($"Marked with tag \"{processingMarker}\" {markedData.Items?.Count()} fw items to align");

            return markedData;
        }

        private void Unmark(List<string> markers)
        {
            _repoFirmware.Unmark(markers);
        }

        private void CleanupMarkedItems()
        {
            string cleanupTag = GetCleanupProcessingMarker();

            try
            {
                int cleanedUpFirmware = _repoFirmware.UnmarkForCleanup(cleanupTag);
                UnitOfWork.Logger.WriteDebug($"Removed processing markers older than \"{cleanupTag}\" for {cleanedUpFirmware} firmware");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed Removed processing markers older than \"{cleanupTag}\": {ex.Message} ");
            }
        }
    }
}