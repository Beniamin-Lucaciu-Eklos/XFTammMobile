using System;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Electric.GME
{
    public class GMEDataReadingPageViewModel : DeviceActivityBaseViewModel
    {
        public GMEDataReadingPageViewModel(ITrnNavigationService navigationService,
                                            ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.DataReadings)
        {
            ShowDownloadDataCommand = new TrnTaskDelegateCommand(ExecuteShowDownloadData);

            EnergyTraceDateTimeRange = new GMESwitchDateTimeRangeViewModel(Navigation, uowFactory, nameof(IDeviceValues.IsQuarterHourlyTracesToBeDownloaded));
            BillingPeriodTotalizerDateTimeRange = new GMESwitchDateTimeRangeViewModel(Navigation, uowFactory, nameof(IDeviceValues.IsBillingPeriodTotalizersToBeDownloaded));
            NonMetrologicalEventDateTimeRange = new GMESwitchDateTimeRangeViewModel(Navigation, uowFactory, nameof(IDeviceValues.IsNonMetrologicalEventsToBeDownloaded));
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "DataReadingsPageTitle".GetClientResource();

                EnergyTraceDateTimeRange.OnToggleChanged += (s, e) => AssignIsProceedEnabled();
                EnergyTraceDateTimeRange.Initialize(parameters);

                BillingPeriodTotalizerDateTimeRange.OnToggleChanged += (s, e) => AssignIsProceedEnabled();
                BillingPeriodTotalizerDateTimeRange.Initialize(parameters);

                NonMetrologicalEventDateTimeRange.OnToggleChanged += (s, e) => AssignIsProceedEnabled();
                NonMetrologicalEventDateTimeRange.Initialize(parameters);

                LoadDemographicsData();

                base.OnInitialize(parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void LoadDemographicsData()
        {
        }

        public override bool HasResults
        {
            get
            {
                return base.HasResults
                    || EnergyTraceDateTimeRange.HasResults
                    || BillingPeriodTotalizerDateTimeRange.HasResults
                    || NonMetrologicalEventDateTimeRange.HasResults;
            }
        }

        protected override void AddRules()
        {
            base.AddRules();
        }

        public Task OnBindAsync() => BindAsync();

        protected override async Task BindAsync()
        {
            await base.BindAsync();

            using (MaskChanges())
            {
                var traceEnergySearchCriteria = Device.Historical.QuarterHourlyTracesSearchResult?.SearchCriteria;
                EnergyTraceDateTimeRange.Bind(Device.IsQuarterHourlyTracesToBeDownloaded.Value, traceEnergySearchCriteria?.From, traceEnergySearchCriteria?.To);

                var billingPeriodTotalizerSearchCriteria = Device.Historical.BillingPeriodTotalizersSearchResult?.SearchCriteria;
                BillingPeriodTotalizerDateTimeRange.Bind(Device.IsBillingPeriodTotalizersToBeDownloaded.Value, billingPeriodTotalizerSearchCriteria?.From, billingPeriodTotalizerSearchCriteria?.To);

                var NonMetrologicalEventSearchCriteria = Device.Historical.NonMetrologicalEventsSearchResult?.SearchCriteria;
                NonMetrologicalEventDateTimeRange.Bind(Device.IsNonMetrologicalEventsToBeDownloaded.Value, NonMetrologicalEventSearchCriteria?.From, NonMetrologicalEventSearchCriteria?.To);

#if DEBUG_TEST_FEATURES
                var svcDebugOptions = UnitOfWork.Context.Application.DebugOptions;
                if (svcDebugOptions.IsPreBind)
                {
                    EnergyTraceDateTimeRange.Bind(svcDebugOptions.TraceEnergyDownloadInfo.Enabled, svcDebugOptions.TraceEnergyDownloadInfo.StartDateTime, svcDebugOptions.TraceEnergyDownloadInfo.EndDateTime);
                    BillingPeriodTotalizerDateTimeRange.Bind(svcDebugOptions.BillingProfileDownloadInfo.Enabled, svcDebugOptions.BillingProfileDownloadInfo.StartDateTime, svcDebugOptions.BillingProfileDownloadInfo.EndDateTime);
                }
#endif
            }

            AssignIsProceedEnabled();

            Validate();
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            ITMDevice device = Stage.Device;

            values.DemandActiveEnergyImportScaler.SetValue(device.DemandActiveEnergyImportScaler.Value, device.DemandActiveEnergyImportScaler.ValueException);
            values.TotalActiveEnergyImportScaler.SetValue(device.TotalActiveEnergyImportScaler.Value, device.TotalActiveEnergyImportScaler.ValueException);
            values.MaxActiveEnergyImportScaler.SetValue(device.MaxActiveEnergyImportScaler.Value, device.MaxActiveEnergyImportScaler.ValueException);

            values.LoggedMaxDemand1.SetValue(device.LoggedMaxDemand1.Value, device.LoggedMaxDemand1.ValueException);
            values.LoggedMaxDemand2.SetValue(device.LoggedMaxDemand2.Value, device.LoggedMaxDemand2.ValueException);
            values.LoggedMaxDemand3.SetValue(device.LoggedMaxDemand3.Value, device.LoggedMaxDemand3.ValueException);
            values.LoggedMaxDemand4.SetValue(device.LoggedMaxDemand4.Value, device.LoggedMaxDemand4.ValueException);
            values.LoggedMaxDemand5.SetValue(device.LoggedMaxDemand5.Value, device.LoggedMaxDemand5.ValueException);
            values.LoggedMaxDemand6.SetValue(device.LoggedMaxDemand6.Value, device.LoggedMaxDemand6.ValueException);

            if (EnergyTraceDateTimeRange.IsToggled && UIDeviceRules.IsEnergyTraceDownloadRecordsWithRangeSupported(device.Model))
            {
                values.IsQuarterHourlyTracesToBeDownloaded.SetValue(true);
                values.Historical.QuarterHourlyTracesSearchResult.Clear();
                values.Historical.QuarterHourlyTracesSearchResult.SearchCriteria.From = EnergyTraceDateTimeRange.StartDateTime;
                values.Historical.QuarterHourlyTracesSearchResult.SearchCriteria.To = EnergyTraceDateTimeRange.EndDateTime;
            }
            else if (IsEnergyTracesToBeDownloaded && UIDeviceRules.IsEnergyTraceDownloadRecordsSupported(device.Model))
            {
                values.IsQuarterHourlyTracesToBeDownloaded.SetValue(true);
                values.Historical.QuarterHourlyTracesSearchResult.Clear();
                values.Historical.QuarterHourlyTracesSearchResult.SearchCriteria.From = null;
                values.Historical.QuarterHourlyTracesSearchResult.SearchCriteria.To = null;
            }

            if (BillingPeriodTotalizerDateTimeRange.IsToggled && UIDeviceRules.IsEnergyBillingPeriodTotalizerDownloadRecordsWithRangeSupported(device.Model))
            {
                values.IsBillingPeriodTotalizersToBeDownloaded.SetValue(true);
                values.Historical.BillingPeriodTotalizersSearchResult.Clear();
                values.Historical.BillingPeriodTotalizersSearchResult.SearchCriteria.From = BillingPeriodTotalizerDateTimeRange.StartDateTime;
                values.Historical.BillingPeriodTotalizersSearchResult.SearchCriteria.To = BillingPeriodTotalizerDateTimeRange.EndDateTime;
            }
            else if (IsBillingPeriodTotalizerToBeDownloaded && UIDeviceRules.IsEnergyBillingPeriodTotalizerDownloadRecordsSupported(device.Model))
            {
                values.IsBillingPeriodTotalizersToBeDownloaded.SetValue(true);
                values.Historical.BillingPeriodTotalizersSearchResult.Clear();
                values.Historical.BillingPeriodTotalizersSearchResult.SearchCriteria.From = null;
                values.Historical.BillingPeriodTotalizersSearchResult.SearchCriteria.To = null;
            }

            if (NonMetrologicalEventDateTimeRange.IsToggled && UIDeviceRules.IsNonMetrologicalEventDownloadRecordsWithRangeSupported(device.Model))
            {
                values.IsNonMetrologicalEventsToBeDownloaded.SetValue(true);
                values.Historical.NonMetrologicalEventsSearchResult.Clear();
                values.Historical.NonMetrologicalEventsSearchResult.SearchCriteria.From = NonMetrologicalEventDateTimeRange.StartDateTime;
                values.Historical.NonMetrologicalEventsSearchResult.SearchCriteria.To = NonMetrologicalEventDateTimeRange.EndDateTime;
            }
            else if (IsNonMetrologicalEventToBeRead && UIDeviceRules.IsNonMetrologicalEventDownloadRecordsSupported(device.Model))
            {
                values.IsNonMetrologicalEventsToBeDownloaded.SetValue(true);
                values.Historical.NonMetrologicalEventsSearchResult.Clear();
                values.Historical.NonMetrologicalEventsSearchResult.SearchCriteria.From = null;
                values.Historical.NonMetrologicalEventsSearchResult.SearchCriteria.To = null;
            }
        }

        protected async override Task OnDeviceContentChangedAsync()
        {
            try
            {
                await StartInvokeOnMainThreadAsync(BindAsync);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task ExecuteShowDownloadData()
        {
            try
            {
                var parameters = new TrnViewParameters();
                parameters.Add(nameof(StandAloneMainPageViewModel.IsArchiveTabSelected), true);
                await Navigation.GoBackAsync(parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        //TMBL [CR] check if all the following items are supported by GME models
        private void AssignIsProceedEnabled()
        {
            IsProceedEnabled = IsEnergyTracesToBeDownloaded
                               || EnergyTraceDateTimeRange.IsToggled
                               || IsBillingPeriodTotalizerToBeDownloaded
                               || BillingPeriodTotalizerDateTimeRange.IsToggled
                               || IsNonMetrologicalEventToBeRead
                               || NonMetrologicalEventDateTimeRange.IsToggled;
        }

        private bool _isNonMetrologicalEventToBeRead;
        public bool IsNonMetrologicalEventToBeRead
        {
            get => _isNonMetrologicalEventToBeRead;
            set
            {
                SetProperty(ref _isNonMetrologicalEventToBeRead, value);
                AssignIsProceedEnabled();
            }
        }

        private bool _isEnergyTracesToBeDownloaded;
        public bool IsEnergyTracesToBeDownloaded
        {
            get => _isEnergyTracesToBeDownloaded;
            set
            {
                SetProperty(ref _isEnergyTracesToBeDownloaded, value);
                AssignIsProceedEnabled();
            }
        }

        private bool _isBillingProfileToBeRead;
        public bool IsBillingPeriodTotalizerToBeDownloaded
        {
            get => _isBillingProfileToBeRead;
            set
            {
                SetProperty(ref _isBillingProfileToBeRead, value);
                AssignIsProceedEnabled();
            }
        }

        public GMESwitchDateTimeRangeViewModel EnergyTraceDateTimeRange { get; set; }

        public GMESwitchDateTimeRangeViewModel BillingPeriodTotalizerDateTimeRange { get; set; }

        public GMESwitchDateTimeRangeViewModel NonMetrologicalEventDateTimeRange { get; set; }

        public TrnTaskDelegateCommand ShowDownloadDataCommand { get; set; }
    }
}
