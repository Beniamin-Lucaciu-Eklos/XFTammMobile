using System;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using TammMobile.Views.Devices.Electric.GME;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.Tamm.Abstractions;

namespace TammMobile.ViewModels.Devices.Electric.GME
{
    public class GMECurrentSessionDownloadedDataPageViewModel : DeviceActivityBaseViewModel
    {
        public GMECurrentSessionDownloadedDataPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.DataReadings)
        {
            //TODO: GME
            ShowEnergyTraceViewCommand = new TrnTaskDelegateCommand(NavigateToEnergyTracePage)
                .ObservesCanExecute(() => HasEnergyTraceSearchResults);
            ShowBillingPeriodTotalizerViewCommand = new TrnTaskDelegateCommand(NavigateToEnergyBillingPeriodTotalizerPage)
                .ObservesCanExecute(() => HasBillingPeriodTotalizerSearchResults);
            ShowNonMetrologicalEventViewCommand = new TrnTaskDelegateCommand(NavigateToNonMetrologicalEventPage)
                .ObservesCanExecute(() => HasNonMetrologicalEventSearchResults);

            NavigateToDataReadingsViewCommand = new TrnTaskDelegateCommand(NavigateToGMEDataReadingsPage);

            ShowReadingsDetailsCommand = new TrnTaskDelegateCommand(ShowReadingsDetailsAsync);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "DataReadingsPageTitle".GetClientResource();
                base.OnInitialize(parameters);
                LoadDemographicsData();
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

        protected override void AddRules()
        {
            base.AddRules();
        }

        public Task OnBindAsync() => BindAsync();

        protected override async Task BindAsync()
        {
            await base.BindAsync();

            Func<bool, string, string> buildSubTitle = (hasResults, lastDateTimeString) =>
                                                        hasResults ? string.Format("{0} {1}", "UpTo".GetClientResource(), lastDateTimeString)
                                                        : "NoResultsFound".GetClientResource();
            string dtLast;

            using (MaskChanges())
            {
                if (UIDeviceRules.IsNonMetrologicalEventDownloadedRecordsSupported(Device.Model))
                {
                    HasNonMetrologicalEventSearchResults = Device.Historical.NonMetrologicalEventsSearchResult?.Data?.Count > 0;
                    NonMetrologicalEventCount = Device.Historical.NonMetrologicalEventsSearchResult?.Data?.Count.ToString();
                    dtLast = Device.Historical.NonMetrologicalEventsSearchResult?.Data?.OrderBy(x => x.Timestamp).LastOrDefault()?.Timestamp.AsFormattedDateTimeString();
                    NonMetrologicalEventLastDateTime = buildSubTitle(HasNonMetrologicalEventSearchResults, dtLast);
                }

                if (UIDeviceRules.IsEnergyBillingPeriodTotalizerDownloadedRecordsSupported(Device.Model))
                {
                    HasBillingPeriodTotalizerSearchResults = Device.Historical.BillingPeriodTotalizersSearchResult?.Data?.Count > 0;
                    BillingPeriodTotalizerCount = Device.Historical.BillingPeriodTotalizersSearchResult?.Data?.Count.ToString();
                    dtLast = Device.Historical.BillingPeriodTotalizersSearchResult?.Data?.LastOrDefault()?.Timestamp.AsFormattedDateTimeString();
                    BillingPeriodTotalizerLastDateTime = buildSubTitle(HasBillingPeriodTotalizerSearchResults, dtLast);
                }

                if (UIDeviceRules.IsEnergyTraceDownloadedRecordsSupported(Device.Model))
                {
                    HasEnergyTraceSearchResults = Device.Historical.QuarterHourlyTracesSearchResult?.Data?.Count > 0;
                    EnergyTraceCount = Device.Historical.QuarterHourlyTracesSearchResult?.Data?.Count.ToString();
                    dtLast = Device.Historical.QuarterHourlyTracesSearchResult?.Data?.LastOrDefault()?.Timestamp.AsFormattedDateTimeString();
                    EnergyTraceLastDateTime = buildSubTitle(HasEnergyTraceSearchResults, dtLast);
                }

                HasNoResults = !AtLeastOneHasResults();
            }

            AssignIsProceedEnabled();
        }

        private bool AtLeastOneHasResults()
        {
            return HasNonMetrologicalEventSearchResults
                || HasEnergyTraceSearchResults
                || HasBillingPeriodTotalizerSearchResults;
        }

        private void AssignIsProceedEnabled()
        {
            IsProceedEnabled = IsNonMetrologicalEventsToBeDownloaded
                || IsBillingPeriodTotalizersToBeDownloaded
                || IsEnergyTracesToBeDownloaded;
        }

        public override bool InterestedToPartialResults()
        {
            return true;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = this.Activity.ValuesForWriting;
            ITMDevice device = Stage.Device;

            values.IsNonMetrologicalEventsToBeDownloaded.SetValue(IsNonMetrologicalEventsToBeDownloaded);
            values.IsQuarterHourlyTracesToBeDownloaded.SetValue(IsEnergyTracesToBeDownloaded);
            values.IsBillingPeriodTotalizersToBeDownloaded.SetValue(IsBillingPeriodTotalizersToBeDownloaded);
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

        public async Task ShowReadingsDetailsAsync()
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

        public async Task NavigateToGMEDataReadingsPage()
        {
            try
            {
                var parameters = new TrnViewParameters();
                await Navigation.NavigateAsync(nameof(GMEDataReadingsPage), parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public async Task NavigateToEnergyTracePage()
        {
            try
            {
                var parameters = new TrnViewParameters();
                await Navigation.NavigateAsync(nameof(GMEEnergyTracePage), parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public async Task NavigateToEnergyBillingPeriodTotalizerPage()
        {
            try
            {
                var parameters = new TrnViewParameters();
                await Navigation.NavigateAsync(nameof(GMEEnergyBillingPeriodTotalizerPage), parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public async Task NavigateToNonMetrologicalEventPage()
        {
            try
            {
                await Navigation.NavigateToMultiServiceEventLogAsync(MdmDeviceEventQueue.NonMetrological);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private bool _isNonMetrologicalEventsToBeDownloaded;
        public bool IsNonMetrologicalEventsToBeDownloaded
        {
            get => _isNonMetrologicalEventsToBeDownloaded;
            set
            {
                SetProperty(ref _isNonMetrologicalEventsToBeDownloaded, value);
                AssignIsProceedEnabled();
            }
        }

        private bool _hasNonMetrologicalEventSearchResults;
        public bool HasNonMetrologicalEventSearchResults
        {
            get => _hasNonMetrologicalEventSearchResults;
            set => SetProperty(ref _hasNonMetrologicalEventSearchResults, value);
        }

        private string _nonMetrologicalEventCount;
        public string NonMetrologicalEventCount
        {
            get => _nonMetrologicalEventCount;
            set => SetProperty(ref _nonMetrologicalEventCount, value);
        }

        private string _nonMetrologicalEventLastDateTime;
        public string NonMetrologicalEventLastDateTime
        {
            get => _nonMetrologicalEventLastDateTime;
            set => SetProperty(ref _nonMetrologicalEventLastDateTime, value);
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

        private bool _hasEnergyTraceSearchResults;
        public bool HasEnergyTraceSearchResults
        {
            get => _hasEnergyTraceSearchResults;
            set => SetProperty(ref _hasEnergyTraceSearchResults, value);
        }

        private string _energyTraceCount;
        public string EnergyTraceCount
        {
            get => _energyTraceCount;
            set => SetProperty(ref _energyTraceCount, value);
        }

        private string _energyTraceLastDateTime;
        public string EnergyTraceLastDateTime
        {
            get => _energyTraceLastDateTime;
            set => SetProperty(ref _energyTraceLastDateTime, value);
        }

        private bool _isBillingPeriodTotalizersToBeDownloaded;
        public bool IsBillingPeriodTotalizersToBeDownloaded
        {
            get => _isBillingPeriodTotalizersToBeDownloaded;
            set
            {
                SetProperty(ref _isBillingPeriodTotalizersToBeDownloaded, value);
                AssignIsProceedEnabled();
            }
        }

        private string _billingPeriodTotalizerCount;
        public string BillingPeriodTotalizerCount
        {
            get => _billingPeriodTotalizerCount;
            set => SetProperty(ref _billingPeriodTotalizerCount, value);
        }

        private string _billingPeriodTotalizerLastDateTime;
        public string BillingPeriodTotalizerLastDateTime
        {
            get => _billingPeriodTotalizerLastDateTime;
            set => SetProperty(ref _billingPeriodTotalizerLastDateTime, value);
        }

        private bool _hasBillingPeriodTotalizerSearchResults;
        public bool HasBillingPeriodTotalizerSearchResults
        {
            get => _hasBillingPeriodTotalizerSearchResults;
            set => SetProperty(ref _hasBillingPeriodTotalizerSearchResults, value);
        }

        private bool _hasNoResults;
        public bool HasNoResults
        {
            get => _hasNoResults;
            set => SetProperty(ref _hasNoResults, value);
        }

        public TrnTaskDelegateCommand ShowReadingsDetailsCommand { get; }

        public TrnTaskDelegateCommand NavigateToDataReadingsViewCommand { get; }

        public TrnTaskDelegateCommand ShowEnergyTraceViewCommand { get; }

        public TrnTaskDelegateCommand ShowBillingPeriodTotalizerViewCommand { get; }

        public TrnTaskDelegateCommand ShowNonMetrologicalEventViewCommand { get; }
    }
}
