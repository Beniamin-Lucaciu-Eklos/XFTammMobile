using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.Readings.DailyLoadProfile;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP.ItronCorus
{
    public class DailyLoadProfileForItronCorusDownloader
    {
        private readonly DeviceActivityTaskForDlms _task;
        private readonly IDeviceOperation _readOperation;
        private readonly string _readOperationDescriptionMask;
        private readonly DeviceMeasuresSearchResult _store;
        private readonly DeviceMeasuresSearchResult _storeLast;

        public DailyLoadProfileForItronCorusDownloader(DeviceActivityTaskForDlms task, IDeviceOperation readOperation)
        {
            _readOperationDescriptionMask = ClientResources.GetResourceString("DownloadingDailyLoadProfileReadingsMask");
            _task = task;
            _readOperation = readOperation;

            _store = _task.Activity.Device.Historical.DailyTotalizersSearchResult;
            _storeLast = _task.Activity.Device.Historical.LastDailyTotalizersSearchResult;
        }

        public async Task DoItAsync()
        {
            try
            {
                _store.Clear();
                _storeLast.Clear();

                const int maxDays = 70;

                DateTime now = DateTime.UtcNow;
                now = now.Date.AddDays(-1);

                DateTime firstDayStartTime = now.AddDays(-maxDays);

                if (!_task.CanPerform(string.Format(_readOperationDescriptionMask, firstDayStartTime, now)))
                {
                    throw new TaskCanceledException();
                }

                int days = maxDays;

                int downloadedItemsCount = 0;
                int toDownloadItemsCount = days;

                DeviceSearchCriteria<DateTime> searchCriteria = new DeviceSearchCriteria<DateTime>
                {
                    From = firstDayStartTime,
                    To = now
                };

                int progressPercentage = downloadedItemsCount * 100 / toDownloadItemsCount;
                string progressDescription = string.Format(_readOperationDescriptionMask, searchCriteria.From.Value, searchCriteria.To.Value);

                if (!_task.CanPerform(progressDescription, progressPercentage))
                {
                    throw new TaskCanceledException();
                }

                var attribute = new DailyLoadProfileCaptureObjectsForItronCorusAttribute(_task.Activity.Device, searchCriteria);

                IDeviceSequence daySequence = _task.CreateTemporarySequence();

                IDeviceOperation opeReadDay = daySequence.Add(DeviceOperationKind.DLP_G);

                await _task.PerformOperationAsync(opeReadDay, attribute)
                    .ConfigureAwait(false);

                if (opeReadDay.Result != DeviceOperationResult.Successful)
                {
                    if (opeReadDay.ResultDescription != "res=0x0032")
                        throw new InvalidOperationException(opeReadDay.ResultDescription);
                }

                var dayData = attribute.GetSearchResult();
                if (dayData is not null)
                {
                    _store.Data.AddRange(dayData.Data);
                    _storeLast.Data.AddRange(dayData.Data);
                }

                downloadedItemsCount++;

                _store.ApplyDescendingOrderByTimestamp();
                _storeLast.ApplyDescendingOrderByTimestamp();
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        public int ResultNumber => _store.Data.Count;
    }
}