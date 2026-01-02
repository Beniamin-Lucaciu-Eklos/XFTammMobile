using System;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Attributes.IEC21Base.Readings;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Tasks.IEC21
{
    public abstract class IEC21HistoricalDataDownloader<THistoricalDataAttribute>
        where THistoricalDataAttribute : IECHistoricalDataAttribute
    {
        public IEC21HistoricalDataDownloader(DeviceActivityTaskForIEC21 task,
                                                IDeviceOperation readOperation,
                                                string readOperationDescriptionMask,
                                                DeviceSearchCriteria<DateTime> searchCriteria,
                                                DeviceMeasuresSearchResult searchResults)
        {
            Task = task;
            ReadOperation = readOperation;
            ReadOperationDescriptionMask = readOperationDescriptionMask;
            SearchCriteria = searchCriteria;
            SearchResults = searchResults;
        }

        public Task DoItAsync()
        {
            SearchResults.Clear();

            return OnDoItAsync();
        }

        protected abstract Task OnDoItAsync();

        protected DeviceActivityTaskForIEC21 Task { get; }

        protected IDeviceOperation ReadOperation { get; }

        protected string ReadOperationDescriptionMask { get; }

        protected abstract THistoricalDataAttribute BuildHistoricalDataAttribute(DeviceSearchCriteria<DateTime> searchCriteria);

        protected DeviceSearchCriteria<DateTime> SearchCriteria { get; }

        public DeviceMeasuresSearchResult SearchResults { get; }
    }
}
