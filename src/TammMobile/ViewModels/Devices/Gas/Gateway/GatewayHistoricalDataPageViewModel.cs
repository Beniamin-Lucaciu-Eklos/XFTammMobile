using System;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Values.Historical.Enrolling;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using TammMobile.Views;
using TammMobile.Views.Devices.Gas.Gateway;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Gas.Gateway
{
    public class GatewayHistoricalDataPageViewModel : DeviceActivityBaseViewModel
    {
        public GatewayHistoricalDataPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.DataReadings)
        {        
            ShowNotEnrolledListCommand = new TrnTaskDelegateCommand(
                () => NavigateToEnrollingDetectedListPage(Device.Historical.NotEnrolledDetectedSearchResult, "NotEnrolledDetectedList".GetClientResource()))
                .ObservesCanExecute(() => HasNotEnrolledListResults);
            ShowEnrolledListCommand = new TrnTaskDelegateCommand(
                () => NavigateToEnrollingDetectedListPage(Device.Historical.EnrolledDetectedSearchResult, "EnrolledDetectedList".GetClientResource()))
                .ObservesCanExecute(() => HasEnrolledListResults);
            ShowWhiteListCommand = new TrnTaskDelegateCommand(
                () => NavigateToEnrollingDetectedListPage(Device.Historical.WhiteListDetectedSearchResult, "WhiteList".GetClientResource()))
                .ObservesCanExecute(() => HasWhiteListResults);
            ShowBlackListCommand = new TrnTaskDelegateCommand(
                () => NavigateToEnrollingDetectedListPage(Device.Historical.BlackListDetectedSearchResult, "BlackList".GetClientResource()))
                .ObservesCanExecute(() => HasBlackListResults);

            NavigateToDataReadingsViewCommand = new TrnTaskDelegateCommand(NavigateToDataReadingsPage);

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
                if (UIDeviceRules.IsNotEnrolledDetectedListDownloadedRecordsSupported(Device.Model))
                {
                    var searchResult = Device.Historical.NotEnrolledDetectedSearchResult;

                    HasNotEnrolledListResults = searchResult.Data.Count > 0;
                    NotEnrolledListEntriesCount = searchResult.Data.Count.ToString();
                    dtLast = searchResult.SearchDate.AsFormattedDateTimeString();
                    NotEnrolledListLastDateTime = buildSubTitle(HasNotEnrolledListResults, dtLast);
                }

                if (UIDeviceRules.IsEnrolledDetectedListDownloadedRecordsSupported(Device.Model))
                {
                    var searchResult = Device.Historical.EnrolledDetectedSearchResult;

                    HasEnrolledListResults = searchResult.Data.Count > 0;
                    EnrolledListEntriesCount = searchResult.Data.Count.ToString();
                    dtLast = searchResult.SearchDate.AsFormattedDateTimeString();
                    EnrolledListLastDateTime = buildSubTitle(HasEnrolledListResults, dtLast);
                }

                if (UIDeviceRules.IsWhiteListDownloadedRecordsSupported(Device.Model))
                {
                    var searchResult = Device.Historical.WhiteListDetectedSearchResult;

                    HasWhiteListResults = searchResult.Data.Count > 0;
                    WhiteListEntriesCount = searchResult.Data.Count.ToString();
                    dtLast = searchResult.SearchDate.AsFormattedDateTimeString();
                    WhiteListLastDateTime = buildSubTitle(HasWhiteListResults, dtLast);
                }

                if (UIDeviceRules.IsBlackListDownloadedRecordsSupported(Device.Model))
                {
                    var searchResult = Device.Historical.BlackListDetectedSearchResult;

                    HasBlackListResults = searchResult.Data.Count > 0;
                    BlackListEntriesCount = searchResult.Data.Count.ToString();
                    dtLast = searchResult.SearchDate.AsFormattedDateTimeString();
                    BlackListLastDateTime = buildSubTitle(HasBlackListResults, dtLast);
                }
                HasNoResults = !AtLeastOneHasResults();
            }

            AssignIsProceedEnabled();
        }

        private bool AtLeastOneHasResults()
        {
            return HasNotEnrolledListResults
                || HasEnrolledListResults
                || HasWhiteListResults
                || HasBlackListResults;
        }

        private void AssignIsProceedEnabled()
        {
            IsProceedEnabled = IsNotEnrolledListToBeDownloaded
                || IsEnrolledListToBeDownloaded
                || IsBlackListToBeDownloaded
                || IsWhiteListToBeDownloaded;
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

            values.IsNotEnrolledListToBeDownloaded.SetValue(IsNotEnrolledListToBeDownloaded);
            values.IsEnrolledListToBeDownloaded.SetValue(IsEnrolledListToBeDownloaded);
            values.IsBlackListToBeDownloaded.SetValue(IsBlackListToBeDownloaded);
            values.IsWhiteListToBeDownloaded.SetValue(IsWhiteListToBeDownloaded);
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

        public async Task NavigateToDataReadingsPage()
        {
            try
            {
                var parameters = new TrnViewParameters();
                await Navigation.NavigateAsync(nameof(GatewayDataReadingsPage), parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private bool _isNotEnrolledListToBeDownloaded;
        public bool IsNotEnrolledListToBeDownloaded
        {
            get => _isNotEnrolledListToBeDownloaded;
            set
            {
                SetProperty(ref _isNotEnrolledListToBeDownloaded, value);
                AssignIsProceedEnabled();
            }
        }

        private string _notEnrolledListEntriesCount;
        public string NotEnrolledListEntriesCount
        {
            get => _notEnrolledListEntriesCount;
            set => SetProperty(ref _notEnrolledListEntriesCount, value);
        }

        private string _notEnrolledListLastDateTime;
        public string NotEnrolledListLastDateTime
        {
            get => _notEnrolledListLastDateTime;
            set => SetProperty(ref _notEnrolledListLastDateTime, value);
        }

        private bool _hasNotEnrolledListResults;
        public bool HasNotEnrolledListResults
        {
            get => _hasNotEnrolledListResults;
            set => SetProperty(ref _hasNotEnrolledListResults, value);
        }

        public TrnTaskDelegateCommand ShowNotEnrolledListCommand { get; }

        private bool _isEnrolledListToBeDownloaded;
        public bool IsEnrolledListToBeDownloaded
        {
            get => _isEnrolledListToBeDownloaded;
            set
            {
                SetProperty(ref _isEnrolledListToBeDownloaded, value);
                AssignIsProceedEnabled();
            }
        }

        private string _enrolledListEntriesCount;
        public string EnrolledListEntriesCount
        {
            get => _enrolledListEntriesCount;
            set => SetProperty(ref _enrolledListEntriesCount, value);
        }

        private string _enrolledListLastDateTime;
        public string EnrolledListLastDateTime
        {
            get => _enrolledListLastDateTime;
            set => SetProperty(ref _enrolledListLastDateTime, value);
        }

        private bool _hasEnrolledListResults;
        public bool HasEnrolledListResults
        {
            get => _hasEnrolledListResults;
            set => SetProperty(ref _hasEnrolledListResults, value);
        }

        public TrnTaskDelegateCommand ShowEnrolledListCommand { get; }

        private bool _isBlackListToBeDownloaded;
        public bool IsBlackListToBeDownloaded
        {
            get => _isBlackListToBeDownloaded;
            set
            {
                SetProperty(ref _isBlackListToBeDownloaded, value);
                AssignIsProceedEnabled();
            }
        }

        private string _blackListEntriesCount;
        public string BlackListEntriesCount
        {
            get => _blackListEntriesCount;
            set => SetProperty(ref _blackListEntriesCount, value);
        }

        private string _blackListLastDateTime;
        public string BlackListLastDateTime
        {
            get => _blackListLastDateTime;
            set => SetProperty(ref _blackListLastDateTime, value);
        }

        private bool _hasBlackListResults;
        public bool HasBlackListResults
        {
            get => _hasBlackListResults;
            set => SetProperty(ref _hasBlackListResults, value);
        }

        public TrnTaskDelegateCommand ShowBlackListCommand { get; }

        private bool _isWhiteListToBeDownloaded;
        public bool IsWhiteListToBeDownloaded
        {
            get => _isWhiteListToBeDownloaded;
            set
            {
                SetProperty(ref _isWhiteListToBeDownloaded, value);
                AssignIsProceedEnabled();
            }
        }

        private string _whiteListEntriesCount;
        public string WhiteListEntriesCount
        {
            get => _whiteListEntriesCount;
            set => SetProperty(ref _whiteListEntriesCount, value);
        }

        private string _whiteListLastDateTime;
        public string WhiteListLastDateTime
        {
            get => _whiteListLastDateTime;
            set => SetProperty(ref _whiteListLastDateTime, value);
        }

        private bool _hasWhiteListResults;
        public bool HasWhiteListResults
        {
            get => _hasWhiteListResults;
            set => SetProperty(ref _hasWhiteListResults, value);
        }

        public TrnTaskDelegateCommand ShowWhiteListCommand { get; }

        public async Task NavigateToEnrollingDetectedListPage(DeviceDetectionSearchResult searchResult, string detectedListPageTitle)
        {
            try
            {
                var parameters = new TrnViewParameters();
                parameters.Add(ViewsConstants.PageTitleKey, detectedListPageTitle);
                parameters.Add(ViewsConstants.PageContentKey, searchResult);
                await Navigation.NavigateAsync(nameof(GatewayEnrollingDetectedListPage), parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private bool _hasNoResults;
        public bool HasNoResults
        {
            get => _hasNoResults;
            set => SetProperty(ref _hasNoResults, value);
        }

        public TrnTaskDelegateCommand ShowReadingsDetailsCommand { get; }

        public TrnTaskDelegateCommand NavigateToDataReadingsViewCommand { get; }
    }
}