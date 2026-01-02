using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Reading;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP.Landis
{
    public abstract class MonthlyLoadProfileForLandisDownloader
    {
        private DeviceSearchCriteria<DateTime> SearchCriteria;
        protected DeviceMeasuresSearchResult Store;

        protected int DownloadedItemsCount;

        public MonthlyLoadProfileForLandisDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
        {
            Task = task;
            ReadOperation = ope;

            SearchCriteria = new DeviceSearchCriteria<DateTime>();
        }

        //TMBL [TRACE] download day by day?
        public async Task DoItAsync()
        {
            SetupSearchCriteria();

            if (!Task.CanPerform(ClientResources.GetResourceString("StartCommunication")))
                throw new TaskCanceledException();

            DownloadedItemsCount = 0;

            await Task.PerformOperationAsync(ReadOperation, CaptureObjectsAttribute).ConfigureAwait(false);
            if (ReadOperation.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(ReadOperation.ResultDescription);

            CollectItems();

            DownloadedItemsCount += ResultNumber;
        }

        protected void SetupSearchCriteria()
        {
            SearchCriteria.Acquire(GetSearchCriteria());

            Store = GetDeviceValue();

            SetSelector(SearchCriteria);
        }

        protected void CollectItems()
        {
            var result = CaptureObjectsAttribute.GetSearchResult();
            result.ApplyDescendingOrderByTimestamp();

            Store.Data.AddRange(result.Data);
        }

        public int ResultNumber { get { return Store.Data.Count; } }

        protected abstract uint ToDownloadItemsCount { get; }
        protected abstract DeviceSearchCriteria<DateTime> GetSearchCriteria();
        protected abstract DeviceMeasuresSearchResult GetDeviceValue();
        protected abstract void SetSelector(DeviceSearchCriteria<DateTime> searchCriteria);
        protected DeviceActivityTaskForDlms Task { get; private set; }
        protected IDeviceOperation ReadOperation { get; private set; }
        protected abstract Task PerformPreLoadSequenceAsync();
        protected abstract string ReadOperationDescriptionMask { get; set; }
        protected abstract LoadProfileCaptureObjectsBaseForLandisAttribute CaptureObjectsAttribute { get; }
    }
}
