using System;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Attributes.Siemens.Readings;
using TammMobile.Comm.Shared.Traces;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21.Siemens
{
    public class QuarterHourlyForSiemensDownloader
    {
        private readonly DeviceActivityTaskForIEC21 _task;
        private readonly IDeviceOperation _readOperation;
        private readonly string _readOperationDescriptionMask;

        //TMBL [TRACE] QuarterHourlyLoadProfile
        public QuarterHourlyForSiemensDownloader(DeviceActivityTaskForIEC21 task, IDeviceOperation readOperation)
        {
            _task = task;
            _readOperation = readOperation;
            _readOperationDescriptionMask = ClientResources.GetResourceString("DownloadingTraceLoadMask");
        }

        public async Task DoItAsync()
        {
            try
            {
                _task.Activity.Device.Historical.QuarterHourlyTracesSearchResult.Clear();

                var taskSearchCriteria = _task.Activity.ValuesForWriting.Historical.QuarterHourlyTracesSearchResult.SearchCriteria;

                DateTime firstDayStartTime = new DateTime
                (
                    taskSearchCriteria.From.Value.Year,
                    taskSearchCriteria.From.Value.Month,
                    taskSearchCriteria.From.Value.Day,
                    taskSearchCriteria.From.Value.Hour,
                    taskSearchCriteria.From.Value.Minute,
                    taskSearchCriteria.From.Value.Second
                );

                TimeSpan interval = taskSearchCriteria.To.Value - taskSearchCriteria.From.Value;

                int days = interval.Days + 1;

                int downloadedItemsCount = 0;
                int toDownloadItemsCount = days;

                for (int day = 0; day < days; day++)
                {
                    int progressPercentage = downloadedItemsCount * 100 / toDownloadItemsCount;
                    string progressDescription = string.Format(_readOperationDescriptionMask, downloadedItemsCount, toDownloadItemsCount);

                    if (!_task.CanPerform(progressDescription, progressPercentage))
                    {
                        throw new TaskCanceledException();
                    }

                    DateTime from = firstDayStartTime.AddDays(day);

                    DeviceSearchCriteria<DateTime> searchCriteria = new DeviceSearchCriteria<DateTime>
                    {
                        From = TracesHelper.GetDayStartDateTimeForQuarterHoursDownload(from),
                        To = TracesHelper.GetDayEndDateTimeForQuarterHoursDownload(from)
                    };

                    var attribute = new QuarterHourlyForSiemensAttribute(_task.Activity.Device, searchCriteria);

                    IDeviceSequence daySequence = _task.CreateTemporarySequence();

                    IDeviceOperation opeReadDay = daySequence.Add(DeviceOperationKind.DTL_R);

                    await _task.PerformOperationAsync(opeReadDay, attribute)
                        .ConfigureAwait(false);

                    if (opeReadDay.Result != DeviceOperationResult.Successful)
                        throw new InvalidOperationException(opeReadDay.ResultDescription);

                    var dayData = attribute.GetSearchResult().Data;

                    Store.Data.AddRange(dayData);

                    downloadedItemsCount++;
                }

                Store.ApplyDescendingOrderByTimestamp();
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        private DeviceMeasuresSearchResult Store => _task.Activity.Device.Historical.QuarterHourlyTracesSearchResult;

        public int ResultNumber => Store.Data.Count;
    }
}
