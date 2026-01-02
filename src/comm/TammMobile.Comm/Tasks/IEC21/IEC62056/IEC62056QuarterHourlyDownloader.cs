using System;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Attributes.IEC62056.Readings;
using TammMobile.Comm.Shared.Traces;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.Tamm.Protocols.Iec.Iec62056;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21.IEC62056
{
    public abstract class IEC62056QuarterHourlyDownloader<TQuarterHourlyAttribute> : IEC62056HistoricalDataDownloader<TQuarterHourlyAttribute>
        where TQuarterHourlyAttribute : IEC62056QuarterHourlyAttribute
    {
        //TMBL [TRACE] QuarterHourlyLoadProfile
        public IEC62056QuarterHourlyDownloader(DeviceActivityTaskForIEC21 task, IDeviceOperation readOperation)
            : base(task, readOperation, ClientResources.GetResourceString("DownloadingTraceLoadMask"),
                    task.Activity.ValuesForWriting.Historical.QuarterHourlyTracesSearchResult.SearchCriteria,
                    task.Activity.Device.Historical.QuarterHourlyTracesSearchResult)
        {
        }

        protected override async Task OnDoItAsync()
        {
            SearchResults.Clear();

            DateTime firstDayStartTime = new DateTime
            (
                SearchCriteria.From.Value.Year,
                SearchCriteria.From.Value.Month,
                SearchCriteria.From.Value.Day,
                SearchCriteria.From.Value.Hour,
                SearchCriteria.From.Value.Minute,
                SearchCriteria.From.Value.Second
            );

            TimeSpan interval = SearchCriteria.To.Value - SearchCriteria.From.Value;

            int days = interval.Days + 1;

            int downloadedItemsCount = 0;
            int toDownloadItemsCount = days;

            for (int day = 0; day < days; day++)
            {
                int progressPercentage = downloadedItemsCount * 100 / toDownloadItemsCount;
                string progressDescription = string.Format(ReadOperationDescriptionMask, downloadedItemsCount, toDownloadItemsCount);

                if (!Task.CanPerform(progressDescription, progressPercentage))
                {
                    throw new TaskCanceledException();
                }

                DateTime from = firstDayStartTime.AddDays(day);

                DeviceSearchCriteria<DateTime> daySearchCriteria = new DeviceSearchCriteria<DateTime>
                {
                    From = TracesHelper.GetDayStartDateTimeForQuarterHoursDownload(from),
                    To = TracesHelper.GetDayEndDateTimeForQuarterHoursDownload(from)
                };

                var attribute = BuildHistoricalDataAttribute(daySearchCriteria);

                IDeviceSequence daySequence = Task.CreateTemporarySequence();

                IDeviceOperation opeReadDay = daySequence.Add(DeviceOperationKind.DTL_R);

                await Task.PerformOperationAsync(opeReadDay, attribute)
                    .ConfigureAwait(false);

                if (attribute.HasValueException)
                {
                    if (!Iec62056Helper.IsErrorDueToAbsentReadings(attribute.ValueException.RawValue))
                    {
                        if (attribute.ValueException.GetBaseException() is OperationCanceledException exCanceled)
                        {
                            throw exCanceled;
                        }

                        throw attribute.ValueException;
                    }
                }

                var dayData = attribute.GetSearchResult().Data;

                SearchResults.Data.AddRange(dayData);

                downloadedItemsCount++;
            }

            SearchResults.ApplyDescendingOrderByTimestamp();
        }
    }
}
