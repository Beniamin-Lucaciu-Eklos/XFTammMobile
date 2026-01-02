using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Reading;
using TammMobile.Comm.Shared.Traces;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP.Landis
{
    public class QuarterHourlyLoadProfileForLandisGyrZMDDownloader
    {
        private readonly DeviceActivityTaskForDlms _task;
        private readonly IDeviceOperation _readOperation;
        private readonly string _readOperationDescriptionMask;

        public QuarterHourlyLoadProfileForLandisGyrZMDDownloader(DeviceActivityTaskForDlms task, IDeviceOperation readOperation)
        {
            _task = task;
            _readOperation = readOperation;
            //TMBL [TRACE] QuarterHourlyLoadProfile
            _readOperationDescriptionMask = ClientResources.GetResourceString("DownloadingTraceLoadMask");
        }

        public async Task DoItAsync()
        {
            try
            {
                Store.Clear();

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

                if (!_task.CanPerform(string.Format(_readOperationDescriptionMask, taskSearchCriteria.From.Value, taskSearchCriteria.To.Value)))
                {
                    throw new TaskCanceledException();
                }

                int days = interval.Days + 1;

                int downloadedItemsCount = 0;
                int toDownloadItemsCount = days;

                for (int day = 0; day < days; day++)
                {
                    DateTime from = firstDayStartTime.AddDays(day);

                    DeviceSearchCriteria<DateTime> searchCriteria = new DeviceSearchCriteria<DateTime>
                    {
                        From = TracesHelper.GetDayStartDateTimeForQuarterHoursDownload(from),
                        To = TracesHelper.GetDayEndDateTimeForQuarterHoursDownload(from)
                    };

                    int progressPercentage = downloadedItemsCount * 100 / toDownloadItemsCount;
                    string progressDescription = string.Format(_readOperationDescriptionMask, searchCriteria.From.Value, searchCriteria.To.Value);

                    if (!_task.CanPerform(progressDescription, progressPercentage))
                    {
                        throw new TaskCanceledException();
                    }

                    var attribute = new QuarterHourlyLoadProfileCaptureObjectsForLandisGyrZMDAttribute(_task.Activity.Device, _task.Activity.ValuesForWriting, searchCriteria);

                    IDeviceSequence daySequence = _task.CreateTemporarySequence();

                    IDeviceOperation opeReadDay = daySequence.Add(DeviceOperationKind.DTL_R);

                    await _task.PerformOperationAsync(opeReadDay, attribute)
                        .ConfigureAwait(false);

                    if (opeReadDay.Result != DeviceOperationResult.Successful)
                        throw new InvalidOperationException(opeReadDay.ResultDescription);

                    var dayData = attribute.GetSearchResult();

                    Store.Data.AddRange(dayData.Data);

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
