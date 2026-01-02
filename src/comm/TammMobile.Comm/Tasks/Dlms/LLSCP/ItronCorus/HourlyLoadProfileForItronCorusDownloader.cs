using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.Readings.HourlyLoadProfile;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP.ItronCorus
{
    public class HourlyLoadProfileForItronCorusDownloader
    {
        private readonly DeviceActivityTaskForDlms _task;
        private readonly IDeviceOperation _readOperation;
        private readonly string _readOperationDescriptionMask;

        public HourlyLoadProfileForItronCorusDownloader(DeviceActivityTaskForDlms task, IDeviceOperation readOperation)
        {
            _task = task;
            _readOperation = readOperation;
            _readOperationDescriptionMask = ClientResources.GetResourceString("DownloadingTraceLoadMask");
        }

        public async Task DoItAsync()
        {
            try
            {
                _task.Activity.Device.Historical.HourlyQbTracesSearchResult.Clear();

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

                var attribute = new HourlyLoadProfileCaptureObjectsForItronCorusAttribute(_task.Activity.Device, searchCriteria);

                IDeviceSequence daySequence = _task.CreateTemporarySequence();

                IDeviceOperation opeReadDay = daySequence.Add(DeviceOperationKind.DTL_R);

                await _task.PerformOperationAsync(opeReadDay, attribute)
                    .ConfigureAwait(false);

                if (opeReadDay.Result != DeviceOperationResult.Successful)
                {
                    if (opeReadDay.ResultDescription != "res=0x0032")
                        throw new InvalidOperationException(opeReadDay.ResultDescription);
                }

                var dayData = attribute.GetSearchResult();
                if (dayData is not null)
                    Store.Data.AddRange(dayData.Data);

                downloadedItemsCount++;


                Store.ApplyDescendingOrderByTimestamp();
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        private DeviceMeasuresSearchResult Store => _task.Activity.Device.Historical.HourlyQbTracesSearchResult;

        public int ResultNumber => Store.Data.Count;

    }
}

