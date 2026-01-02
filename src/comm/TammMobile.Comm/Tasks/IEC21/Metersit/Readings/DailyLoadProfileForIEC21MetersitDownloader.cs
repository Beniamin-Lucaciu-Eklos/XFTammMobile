using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Attributes.Metersit.Readings;
using TammMobile.Comm.Shared.Historical;
using TammMobile.Comm.Tasks.Historical;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Diagnostics;
using ClientResources = TammMobile.Resources.ResourcesHelper;


namespace TammMobile.Comm.Tasks.IEC21.Metersit.Readings
{
    public class DailyLoadProfileForIEC21MetersitDownloader
    {
        private int _toDownloadItemsCount;

        protected DeviceActivityTaskForIEC21 Task;

        protected IDeviceOperation ReadOperation;

        protected static readonly string ResultDescriptionMask = ClientResources.GetResourceString("ResultNumber");

        protected int DownloadedItemsCount;

        protected ITrnLogger Logger { get; }

        public int ResultNumber { get { return DownloadedItemsCount; } }

        public DailyLoadProfileForIEC21MetersitDownloader(DeviceActivityTaskForIEC21 task, IDeviceOperation ope)
        {
            Task = task;
            ReadOperation = ope;
            Logger = task.Logger;

            _toDownloadItemsCount = Task.Adapter.Device.Model.DailyLoadProfileEntriesMaxCount;
        }

        public async Task DoItAsync()
        {
            if (!Task.CanPerform(ClientResources.GetResourceString("StartCommunication")))
                throw new TaskCanceledException();

            var items = new List<DailyLoadProfileCaptureObjects>();

            DownloadedItemsCount = 0;

            try
            {
                while (DownloadedItemsCount < _toDownloadItemsCount)
                {

                    int progressPercentage = (int)(DownloadedItemsCount * 100 / _toDownloadItemsCount);
                    string progressDescription = string.Format(ClientResources.GetResourceString("DownloadingDailyLoad"), DownloadedItemsCount, _toDownloadItemsCount);

                    if (!Task.CanPerform(progressDescription, progressPercentage))
                    {
                        throw new TaskCanceledException();
                    }

                    var attribute = new IEC21MetersitDailyLoadProfileAttribute(registerArgument: $"{DownloadedItemsCount}", device: Task.Adapter.Device);
                    attribute.MustSaveOnDeviceValues = false;

                    var outcome = await Task.PerformOperationAsync(ReadOperation, attribute).ConfigureAwait(false);

                    if (ReadOperation.Result != DeviceOperationResult.Successful)
                        throw new InvalidOperationException(ReadOperation.ResultDescription);

                    if (attribute.Value is null)
                        break;

                    items.AddRange(attribute.Value);

                    DownloadedItemsCount++;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }

            Task.Activity.Device.Historical.DailyTotalizersSearchResult.BuildDailyMeasureOutcome(Task.Activity.Device.Model, items);
            Task.Activity.Device.Historical.LastDailyTotalizersSearchResult.BuildDailyMeasureOutcome(Task.Activity.Device.Model, items);

            bool isExecuted = DownloadedItemsCount > 0;

            DeviceOperationResult result = isExecuted ? DeviceOperationResult.Successful : DeviceOperationResult.Unsuccessful;

            string resultDescription = string.Format(ResultDescriptionMask, DownloadedItemsCount);

            ReadOperation.SetResult(result, isExecuted, resultDescription);
        }
    }
}
