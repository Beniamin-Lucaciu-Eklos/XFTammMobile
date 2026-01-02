using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Attributes.IEC62056.Readings;
using TammMobile.Core.Activities;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21.IEC62056
{
    public abstract class IEC62056MonthlyBillingDownloader<TMonthlyBillingAttribute> : IEC62056HistoricalDataDownloader<TMonthlyBillingAttribute>
        where TMonthlyBillingAttribute : IEC62056MonthlyLoadProfileAttribute
    {
        public IEC62056MonthlyBillingDownloader(DeviceActivityTaskForIEC21 task, IDeviceOperation readOperation)
            : base(task, readOperation, ClientResources.GetResourceString("DownloadingMonthlyLoad"),
                   task.Activity.ValuesForWriting.Historical.BillingPeriodTotalizersSearchResult.SearchCriteria,
                   task.Activity.Device.Historical.BillingPeriodTotalizersSearchResult)
        {
        }

        protected override async Task OnDoItAsync()
        {
            SearchResults.Clear();

            var readOut = await Task.Adapter.ReadOutAsync(Task.CancellationToken).ConfigureAwait(false);
            if (!readOut.IsSuccess)
                throw readOut.Exception;

            var attribute = BuildHistoricalDataAttribute(SearchCriteria);
            attribute.AcquireValue(new string[] { readOut.Outcome });

            if (!attribute.IsValid)
            {
                throw attribute.ValueException;
            }

            var searchResult = attribute.GetSearchResult();
            var data = searchResult.Data;

            SearchResults.Data.AddRange(data);

            SearchResults.ApplyDescendingOrderByTimestamp();
        }
    }
}
