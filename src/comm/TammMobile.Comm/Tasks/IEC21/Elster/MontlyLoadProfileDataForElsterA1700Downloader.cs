using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Attributes.Elster.Readings;
using TammMobile.Comm.IEC21.Attributes.IEC21Base.Readings;
using TammMobile.Comm.Shared.Historical;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21.Elster
{
    public abstract class MontlyLoadProfileDataForElsterA1700Downloader
    {
        private DeviceSearchCriteria<DateTime> SearchCriteria;
        protected DeviceMeasuresSearchResult Store;

        protected int DownloadedItemsCount;

        protected int _currentRegisterNumber;
        protected const int MaxNumberOfCumulativeRegisters = 2;
        protected const int LastRegisterForMUNL = 12;
        protected const int LastRegisterForFNL = 14;

        protected string CumulativeResponse;

        public MontlyLoadProfileDataForElsterA1700Downloader(DeviceActivityTaskForIEC21 task, IDeviceOperation ope)
        {
            this.Task = task;
            this.ReadOperation = ope;

            SearchCriteria = new DeviceSearchCriteria<DateTime>();

            _currentRegisterNumber = 0;
        }

        protected int NumberOfAttribute { get; set; }

        public async Task DoItAsync()
        {
            SetupSearchCriteria();

            DownloadedItemsCount = 0;

            for (int i = 0; i < NumberOfAttribute; i++)
            {
                int percentage = i * 100 / NumberOfAttribute;

                if (!Task.CanPerform(string.Format(ClientResources.GetResourceString("TrasferringImageBlockMask"), i, MaxNumberOfCumulativeRegisters), percentage))
                    throw new TaskCanceledException();

                await Task.PerformOperationAsync(ReadOperation, CaptureObjectsAttribute).ConfigureAwait(false);
                if (ReadOperation.Result != DeviceOperationResult.Successful)
                    throw new InvalidOperationException(ReadOperation.ResultDescription);

                CollectItems();

                _currentRegisterNumber++;

                DownloadedItemsCount++;
            }

            Store.ApplyDescendingOrderByTimestamp();
        }

        protected void SetupSearchCriteria()
        {
            SearchCriteria.Acquire(GetSearchCriteria());

            Store = GetDeviceValue();

        }

        protected void CollectItems()
        {
            CumulativeResponse += CaptureObjectsAttribute.Value;

            if ((CaptureObjectsAttribute as MonthlyBillingProfileCaptureObjectsForElsterRegisterAttribute).IsLast)
            {
                IEC62056_Elster_DataManager DataManager;

                if (Task.Activity.Device.HistoricalScheme.Value == Core.Devices.Values.Historical.DeviceHistoricalScheme.ElsterFNL34WB)
                    DataManager = new IEC62056_Elster_DataManager_FNL(null, Costruttore.ELSTER_A1700, DateTime.MinValue);
                else
                    DataManager = new IEC62056_Elster_DataManager_MUNL(null, Costruttore.ELSTER_A1700, DateTime.MinValue);

                DataManager.ExtractBillingReadings(CumulativeResponse, out MeterReading[] mr, out string sError);

                var readings = CumulativeResponse.BillingPeriodMeterReadingsToDeviceReadingsSearchResult(0.001d, mr, Task.Logger).Data;
                Store.Data.AddRange(readings);

                CumulativeResponse = string.Empty;
            }

        }

        public int ResultNumber { get { return Store.Data.Count; } }

        protected abstract uint ToDownloadItemsCount { get; }
        protected abstract DeviceSearchCriteria<DateTime> GetSearchCriteria();
        protected abstract DeviceMeasuresSearchResult GetDeviceValue();
        //protected abstract void SetSelector(DeviceSearchCriteria searchCriteria);
        protected DeviceActivityTaskForIEC21 Task { get; private set; }
        protected IDeviceOperation ReadOperation { get; private set; }
        protected abstract Task PerformPreLoadSequenceAsync();
        protected abstract string ReadOperationDescriptionMask { get; set; }
        protected abstract IECHistoricalDataAttribute CaptureObjectsAttribute { get; }
    }
}
