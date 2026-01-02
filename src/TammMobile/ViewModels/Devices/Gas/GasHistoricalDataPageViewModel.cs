using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using TammMobile.Views.Devices.Gas;
using TammMobile.Views.Devices.Gas.DataReadings;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.Tamm.Abstractions;

namespace TammMobile.ViewModels.Devices.Gas
{
    public class GasHistoricalDataPageViewModel : DeviceActivityBaseViewModel
    {
        public GasHistoricalDataPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.DataReadings)
        {
            ShowMetrologicalEventViewCommand = new TrnTaskDelegateCommand(NavigateToMetrologicalEventLogPage)
                .ObservesCanExecute(() => HasMetrologicalEventSearchResults);
            ShowNonMetrologicalEventViewCommand = new TrnTaskDelegateCommand(NavigateToNonMetrologicalEventLogPage)
                .ObservesCanExecute(() => HasNonMetrologicalEventSearchResults);
            ShowDailyTotalizerViewCommand = new TrnTaskDelegateCommand(NavigateToDailyTotalizerPage)
                .ObservesCanExecute(() => HasDailyTotalizerSearchResults);
            ShowDailyTotalizerTemplateFiorentiniSsmIcon250LteViewCommand = new TrnTaskDelegateCommand(NavigateToDailyTotalizerTemplateFiorentiniSsmIcon250LtePage)
                .ObservesCanExecute(() => HasDailyTotalizerSearchResults);
            ShowHourlyPressureTraceViewCommand = new TrnTaskDelegateCommand(NavigateToHourlyPressureTracePage)
                .ObservesCanExecute(() => HasHourlyPressureTraceResults);
            ShowHourlyTemperatureTraceViewCommand = new TrnTaskDelegateCommand(NavigateToHourlyTemperatureTracePage)
                .ObservesCanExecute(() => HasHourlyTemperatureTraceResults);
            ShowHourlyQmTraceViewCommand = new TrnTaskDelegateCommand(NavigateToHourlyQmTracePage)
                .ObservesCanExecute(() => HasHourlyNonConvertedFlowTraceResults);
            ShowHourlyQbTraceViewCommand = new TrnTaskDelegateCommand(NavigateToHourlyQbTracePage)
                .ObservesCanExecute(() => HasHourlyConvertedFlowTraceResults);
            ShowAlarmEventViewCommand = new TrnTaskDelegateCommand(NavigateToAlarmEventPage)
                .ObservesCanExecute(() => HasAlarmEventSearchResults);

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
                if (UIDeviceRules.IsMetrologicalEventDownloadRecordsSupported(Device.Model))
                {
                    var searchResult = Device.Historical.MetrologicalEventsSearchResult;

                    HasMetrologicalEventSearchResults = searchResult.Data.Count > 0;
                    MetrologicalEventCount = searchResult.Data.Count.ToString();
                    dtLast = searchResult.SearchDate.AsFormattedDateTimeString();
                    MetrologicalEventLastDateTime = buildSubTitle(HasMetrologicalEventSearchResults, dtLast);
                }

                if (UIDeviceRules.IsNonMetrologicalEventDownloadRecordsSupported(Device.Model))
                {
                    var searchResult = Device.Historical.NonMetrologicalEventsSearchResult;

                    HasNonMetrologicalEventSearchResults = searchResult.Data.Count > 0;
                    NonMetrologicalEventCount = searchResult.Data.Count.ToString();
                    dtLast = searchResult.SearchDate.AsFormattedDateTimeString();
                    NonMetrologicalEventLastDateTime = buildSubTitle(HasNonMetrologicalEventSearchResults, dtLast);
                }

                if (UIDeviceRules.IsAlarmEventDownloadRecordsSupported(Device.Model))
                {
                    var searchResult = Device.Historical.AlarmEventsSearchResult;

                    HasAlarmEventSearchResults = searchResult.Data.Count > 0;
                    AlarmEventCount = searchResult.Data.Count.ToString();
                    dtLast = searchResult.SearchDate.AsFormattedDateTimeString();
                    AlarmEventLastDateTime = buildSubTitle(HasAlarmEventSearchResults, dtLast);
                }

                if (UIDeviceRules.IsDailyTotalizerDownloadRecordsSupported(Device.Model))
                {
                    var searchResult = Device.Historical.DailyTotalizersSearchResult;

                    HasDailyTotalizerSearchResults = searchResult.Data.Count > 0;
                    DailyTotalizerCount = searchResult.Data.Count.ToString();
                    dtLast = searchResult.SearchDate.AsFormattedDateTimeString();
                    DailyTotalizerLastDateTime = buildSubTitle(HasDailyTotalizerSearchResults, dtLast);
                }

                if (UIDeviceRules.IsHourlyTraceDownloadRecordsSupported(Device.Model))
                {
                    var searchResult = Device.Historical.HourlyQbTracesSearchResult;

                    HasHourlyConvertedFlowTraceResults = searchResult.Data.Count > 0;
                    TraceHourConvertedFlowEntriesCount = searchResult.Data.Count.ToString();
                    dtLast = searchResult.SearchDate.AsFormattedDateTimeString();
                    TraceHourConvertedFlowLastDateTime = buildSubTitle(HasHourlyConvertedFlowTraceResults, dtLast);
                }

                if (UIDeviceRules.IsTracePHDownloadRecordsSupported(Device.Model))
                {
                    var searchResult = Device.Historical.HourlyPressureTracesSearchResult;

                    HasHourlyPressureTraceResults = searchResult.Data.Count > 0;
                    TraceHourPressureEntriesCount = searchResult.Data.GroupBy(e => e.Timestamp.Date).Count().ToString();
                    dtLast = searchResult.SearchDate.AsFormattedDateTimeString();
                    TraceHourPressureLastDateTime = buildSubTitle(HasHourlyPressureTraceResults, dtLast);
                }

                if (UIDeviceRules.IsTraceTHDownloadRecordsSupported(Device.Model))
                {
                    var searchResult = Device.Historical.HourlyTemperatureTracesSearchResult;

                    HasHourlyTemperatureTraceResults = searchResult.Data.Count > 0;
                    TraceHourTemperatureEntriesCount = searchResult.Data.GroupBy(e => e.Timestamp.Date).Count().ToString();
                    dtLast = searchResult.SearchDate.AsFormattedDateTimeString();
                    TraceHourTemperatureLastDateTime = buildSubTitle(HasHourlyTemperatureTraceResults, dtLast);
                }

                if (UIDeviceRules.IsTraceQBHDownloadRecordsSupported(Device.Model))
                {
                    var searchResult = Device.Historical.HourlyQbTracesSearchResult;

                    HasHourlyConvertedFlowTraceResults = searchResult.Data.Count > 0;
                    TraceHourConvertedFlowEntriesCount = searchResult.Data.GroupBy(e => e.Timestamp.Date).Count().ToString();
                    dtLast = searchResult.SearchDate.AsFormattedDateTimeString();
                    TraceHourConvertedFlowLastDateTime = buildSubTitle(HasHourlyConvertedFlowTraceResults, dtLast);
                }

                if (UIDeviceRules.IsTraceQMHDownloadRecordsSupported(Device.Model))
                {
                    var searchResult = Device.Historical.HourlyQmTracesSearchResult;

                    HasHourlyNonConvertedFlowTraceResults = searchResult.Data.Count > 0;
                    TraceHourNonConvertedFlowEntriesCount = searchResult.Data.GroupBy(e => e.Timestamp.Date).Count().ToString();
                    dtLast = searchResult.SearchDate.AsFormattedDateTimeString();
                    TraceHourNonConvertedFlowLastDateTime = buildSubTitle(HasHourlyNonConvertedFlowTraceResults, dtLast);
                }


                HasNoResults = !AtLeastOneHasResults();
            }

            AssignIsProceedEnabled();
        }

        private bool AtLeastOneHasResults()
        {
            return HasMetrologicalEventSearchResults
                || HasNonMetrologicalEventSearchResults
                || HasAlarmEventSearchResults
                || HasDailyTotalizerSearchResults
                || HasHourlyPressureTraceResults
                || HasHourlyTemperatureTraceResults
                || HasHourlyConvertedFlowTraceResults
                || HasHourlyNonConvertedFlowTraceResults;
        }

        private void AssignIsProceedEnabled()
        {
            IsProceedEnabled = IsDailyLoadProfileToBeRead
                || IsNonMetrologicalEventsToBeDownloaded
                || IsMetrologicalEventsToBeDownloaded
                || IsAlarmEventsToBeDownloaded
                || IsTraceHourPressureToBeRead
                || IsTraceHourTemperatureToBeRead
                || IsTraceHourNonConvertedFlowToBeRead
                || IsTraceHourConvertedFlowToBeRead;
        }

        public override bool InterestedToPartialResults()
        {
            return true;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = this.Activity.ValuesForWriting;

            values.IsMetrologicalEventsToBeDownloaded.SetValue(IsMetrologicalEventsToBeDownloaded);
            values.IsAlarmEventsToBeDownloaded.SetValue(IsAlarmEventsToBeDownloaded);
            values.IsNonMetrologicalEventsToBeDownloaded.SetValue(IsNonMetrologicalEventsToBeDownloaded);
            values.IsTraceHourPressureToBeDownloaded.SetValue(IsTraceHourPressureToBeRead);
            values.IsTraceHourTemperatureToBeDownloaded.SetValue(IsTraceHourTemperatureToBeRead);
            values.IsTraceHourNonConvertedFlowToBeDownloaded.SetValue(IsTraceHourNonConvertedFlowToBeRead);
            values.IsTraceHourConvertedFlowToBeDownloaded.SetValue(IsTraceHourConvertedFlowToBeRead);

            values.IsDailyTotalizersToBeDownloaded.SetValue(IsDailyLoadProfileToBeRead);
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

        public async Task NavigateToMetrologicalEventLogPage()
        {
            try
            {
                await Navigation.NavigateToMultiServiceEventLogAsync(MdmDeviceEventQueue.Metrological);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public async Task NavigateToNonMetrologicalEventLogPage()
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

        public async Task NavigateToAlarmEventPage()
        {
            try
            {
                await Navigation.NavigateToMultiServiceEventLogAsync(MdmDeviceEventQueue.Alarm);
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
                await Navigation.NavigateAsync(nameof(GasDataReadingsPage), parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public async Task NavigateToDataReadingsTotalizerPage()
        {
            try
            {
                var parameters = new TrnViewParameters();
                await Navigation.NavigateAsync(nameof(GasTotalizersReadingsPage), parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public async Task NavigateToDailyTotalizerPage()
        {
            try
            {
                var parameters = new TrnViewParameters();
                await Navigation.NavigateAsync(nameof(GasDailyLoadProfilePage), parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public async Task NavigateToDailyTotalizerTemplateFiorentiniSsmIcon250LtePage()
        {
            try
            {
                var parameters = new TrnViewParameters();
                await Navigation.NavigateAsync(nameof(GasDailyTotalizerTemplateFiorentiniSsmIcon250LtePage), parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public async Task NavigateToHourlyPressureTracePage()
        {
            try
            {
                var parameters = new TrnViewParameters();
                parameters.Add("DeviceMeasureKind", DeviceMeasureKind.Pressure);
                parameters.Add("VolumeFractionDigits", Device.Model.VolumeFractionDigits is not null ? Device.Model.VolumeFractionDigits : 3);
                parameters.Add("VolumeIntegerDigits", Device.Model.VolumeIntegerDigits is not null ? Device.Model.VolumeIntegerDigits : 7);
                await Navigation.NavigateAsync(nameof(GasHourlyTracePage), parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public async Task NavigateToHourlyTemperatureTracePage()
        {
            try
            {
                var parameters = new TrnViewParameters();
                parameters.Add("DeviceMeasureKind", DeviceMeasureKind.Temperature);
                parameters.Add("VolumeFractionDigits", Device.Model.VolumeFractionDigits is not null ? Device.Model.VolumeFractionDigits : 3);
                parameters.Add("VolumeIntegerDigits", Device.Model.VolumeIntegerDigits is not null ? Device.Model.VolumeIntegerDigits : 7);
                await Navigation.NavigateAsync(nameof(GasHourlyTracePage), parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public async Task NavigateToHourlyQbTracePage()
        {
            try
            {
                var parameters = new TrnViewParameters();
                parameters.Add("DeviceMeasureKind", DeviceMeasureKind.CompensatedFlow);
                parameters.Add("VolumeFractionDigits", Device.Model.VolumeFractionDigits is not null ? Device.Model.VolumeFractionDigits : 3);
                parameters.Add("VolumeIntegerDigits", Device.Model.VolumeIntegerDigits is not null ? Device.Model.VolumeIntegerDigits : 7);
                await Navigation.NavigateAsync(nameof(GasHourlyTracePage), parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public async Task NavigateToHourlyQmTracePage()
        {
            try
            {
                var parameters = new TrnViewParameters();
                parameters.Add("DeviceMeasureKind", DeviceMeasureKind.MeasuredFlow);
                parameters.Add("VolumeFractionDigits", Device.Model.VolumeFractionDigits is not null ? Device.Model.VolumeFractionDigits : 3);
                parameters.Add("VolumeIntegerDigits", Device.Model.VolumeIntegerDigits is not null ? Device.Model.VolumeIntegerDigits : 7);
                await Navigation.NavigateAsync(nameof(GasHourlyTracePage), parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private bool _isMetrologicalEventsToBeDownloaded;
        public bool IsMetrologicalEventsToBeDownloaded
        {
            get => _isMetrologicalEventsToBeDownloaded;
            set
            {
                SetProperty(ref _isMetrologicalEventsToBeDownloaded, value);
                AssignIsProceedEnabled();
            }
        }

        private bool _hasMetrologicalEventLogResults;
        public bool HasMetrologicalEventSearchResults
        {
            get => _hasMetrologicalEventLogResults;
            set => SetProperty(ref _hasMetrologicalEventLogResults, value);
        }

        private string _metrologicalEventLogbookEntriesCount;
        public string MetrologicalEventCount
        {
            get => _metrologicalEventLogbookEntriesCount;
            set => SetProperty(ref _metrologicalEventLogbookEntriesCount, value);
        }

        private string _metrologicalEventLastDateTime;
        public string MetrologicalEventLastDateTime
        {
            get => _metrologicalEventLastDateTime;
            set => SetProperty(ref _metrologicalEventLastDateTime, value);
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

        private bool _hasEventLogbookSearchResults;
        public bool HasNonMetrologicalEventSearchResults
        {
            get => _hasEventLogbookSearchResults;
            set => SetProperty(ref _hasEventLogbookSearchResults, value);
        }

        private string _eventLogbookEntriesCount;
        public string NonMetrologicalEventCount
        {
            get => _eventLogbookEntriesCount;
            set => SetProperty(ref _eventLogbookEntriesCount, value);
        }

        private string _eventLogLastDateTime;
        public string EventLogLastDateTime
        {
            get => _eventLogLastDateTime;
            set => SetProperty(ref _eventLogLastDateTime, value);
        }

        private bool _isAlarmEventsToBeDownloaded;
        public bool IsAlarmEventsToBeDownloaded
        {
            get => _isAlarmEventsToBeDownloaded;
            set
            {
                SetProperty(ref _isAlarmEventsToBeDownloaded, value);
                AssignIsProceedEnabled();
            }
        }

        private bool _hasAlarmEventSearchResults;
        public bool HasAlarmEventSearchResults
        {
            get => _hasAlarmEventSearchResults;
            set => SetProperty(ref _hasAlarmEventSearchResults, value);
        }

        private string _alarmEventCount;
        public string AlarmEventCount
        {
            get => _alarmEventCount;
            set => SetProperty(ref _alarmEventCount, value);
        }

        private string _alarmLogLastDateTime;
        public string AlarmEventLastDateTime
        {
            get => _alarmLogLastDateTime;
            set => SetProperty(ref _alarmLogLastDateTime, value);
        }

        private bool _isDailyLoadProfileToBeRead;
        public bool IsDailyLoadProfileToBeRead
        {
            get => _isDailyLoadProfileToBeRead;
            set
            {
                SetProperty(ref _isDailyLoadProfileToBeRead, value);
                AssignIsProceedEnabled();
            }
        }

        private bool _hasDailyLoadProfileResults;
        public bool HasDailyTotalizerSearchResults
        {
            get => _hasDailyLoadProfileResults;
            set => SetProperty(ref _hasDailyLoadProfileResults, value);
        }

        private bool _hasHourlyPressureTraceResults;
        public bool HasHourlyPressureTraceResults
        {
            get => _hasHourlyPressureTraceResults;
            set => SetProperty(ref _hasHourlyPressureTraceResults, value);
        }

        private bool _hasHourlyTemperatureTraceResults;
        public bool HasHourlyTemperatureTraceResults
        {
            get => _hasHourlyTemperatureTraceResults;
            set => SetProperty(ref _hasHourlyTemperatureTraceResults, value);
        }

        private string _billingLoadProfileEntriesCount;
        public string BillingLoadProfileEntriesCount
        {
            get => _billingLoadProfileEntriesCount;
            set => SetProperty(ref _billingLoadProfileEntriesCount, value);
        }

        private string _dailyLoadProfileEntriesCount;
        public string DailyTotalizerCount
        {
            get => _dailyLoadProfileEntriesCount;
            set => SetProperty(ref _dailyLoadProfileEntriesCount, value);
        }

        private string _billingLoadProfileLastDateTime;
        public string BillingLoadProfileLastDateTime
        {
            get => _billingLoadProfileLastDateTime;
            set => SetProperty(ref _billingLoadProfileLastDateTime, value);
        }

        private string _dailyLoadProfileLastDateTime;
        public string DailyTotalizerLastDateTime
        {
            get => _dailyLoadProfileLastDateTime;
            set => SetProperty(ref _dailyLoadProfileLastDateTime, value);
        }

        private bool _isTraceHourPressureToBeRead;
        public bool IsTraceHourPressureToBeRead
        {
            get => _isTraceHourPressureToBeRead;
            set
            {
                SetProperty(ref _isTraceHourPressureToBeRead, value);
                AssignIsProceedEnabled();
            }
        }

        private string _traceHourPressureEntriesCount;
        public string TraceHourPressureEntriesCount
        {
            get => _traceHourPressureEntriesCount;
            set => SetProperty(ref _traceHourPressureEntriesCount, value);
        }

        private string _traceHourPressureLastDateTime;
        public string TraceHourPressureLastDateTime
        {
            get => _traceHourPressureLastDateTime;
            set => SetProperty(ref _traceHourPressureLastDateTime, value);
        }
        public TrnTaskDelegateCommand ShowTraceHourPressureCommand { get; }

        private bool _isTraceHourTemperatureToBeRead;
        public bool IsTraceHourTemperatureToBeRead
        {
            get => _isTraceHourTemperatureToBeRead;
            set
            {
                SetProperty(ref _isTraceHourTemperatureToBeRead, value);
                AssignIsProceedEnabled();
            }
        }

        private string _traceHourTemperatureEntriesCount;
        public string TraceHourTemperatureEntriesCount
        {
            get => _traceHourTemperatureEntriesCount;
            set => SetProperty(ref _traceHourTemperatureEntriesCount, value);
        }

        private string _traceHourTemperatureLastDateTime;
        public string TraceHourTemperatureLastDateTime
        {
            get => _traceHourTemperatureLastDateTime;
            set => SetProperty(ref _traceHourTemperatureLastDateTime, value);
        }
        public TrnTaskDelegateCommand ShowTraceHourTempCommand { get; }

        private bool _isTraceHourConvertedFlowToBeRead;
        public bool IsTraceHourConvertedFlowToBeRead
        {
            get => _isTraceHourConvertedFlowToBeRead;
            set
            {
                SetProperty(ref _isTraceHourConvertedFlowToBeRead, value);
                AssignIsProceedEnabled();
            }
        }

        private string _traceHourConvertedFlowEntriesCount;
        public string TraceHourConvertedFlowEntriesCount
        {
            get => _traceHourConvertedFlowEntriesCount;
            set => SetProperty(ref _traceHourConvertedFlowEntriesCount, value);
        }

        private string _traceHourConvertedFlowLastDateTime;
        public string TraceHourConvertedFlowLastDateTime
        {
            get => _traceHourConvertedFlowLastDateTime;
            set => SetProperty(ref _traceHourConvertedFlowLastDateTime, value);
        }

        private bool _hasHourlyConvertedFlowTraceResults;
        public bool HasHourlyConvertedFlowTraceResults
        {
            get => _hasHourlyConvertedFlowTraceResults;
            set => SetProperty(ref _hasHourlyConvertedFlowTraceResults, value);
        }

        private bool _isTraceHourNonConvertedFlowToBeRead;
        public bool IsTraceHourNonConvertedFlowToBeRead
        {
            get => _isTraceHourNonConvertedFlowToBeRead;
            set
            {
                SetProperty(ref _isTraceHourNonConvertedFlowToBeRead, value);
                AssignIsProceedEnabled();
            }
        }

        private string _traceHourNonConvertedFlowEntriesCount;
        public string TraceHourNonConvertedFlowEntriesCount
        {
            get => _traceHourNonConvertedFlowEntriesCount;
            set => SetProperty(ref _traceHourNonConvertedFlowEntriesCount, value);
        }

        private string _traceHourNonConvertedFlowLastDateTime;
        public string TraceHourNonConvertedFlowLastDateTime
        {
            get => _traceHourNonConvertedFlowLastDateTime;
            set => SetProperty(ref _traceHourNonConvertedFlowLastDateTime, value);
        }

        private bool _hasHourlyNonConvertedFlowTraceResults;
        public bool HasHourlyNonConvertedFlowTraceResults
        {
            get => _hasHourlyNonConvertedFlowTraceResults;
            set => SetProperty(ref _hasHourlyNonConvertedFlowTraceResults, value);
        }

        public TrnTaskDelegateCommand ShowTraceHourConvertedFlowCommand { get; }

        private string _eventLogbookLastDateTime;
        public string NonMetrologicalEventLastDateTime
        {
            get => _eventLogbookLastDateTime;
            set => SetProperty(ref _eventLogbookLastDateTime, value);
        }

        private bool _hasNoResults;
        public bool HasNoResults
        {
            get => _hasNoResults;
            set => SetProperty(ref _hasNoResults, value);
        }

        public TrnTaskDelegateCommand ShowDailyTotalizerViewCommand { get; }
        public TrnTaskDelegateCommand ShowDailyTotalizerTemplateFiorentiniSsmIcon250LteViewCommand { get; }

        public TrnTaskDelegateCommand ShowHourlyTemperatureTraceViewCommand { get; }
        public TrnTaskDelegateCommand ShowHourlyPressureTraceViewCommand { get; }
        public TrnTaskDelegateCommand ShowHourlyQbTraceViewCommand { get; }
        public TrnTaskDelegateCommand ShowHourlyQmTraceViewCommand { get; }

        public TrnTaskDelegateCommand ShowMetrologicalEventViewCommand { get; }

        public TrnTaskDelegateCommand ShowNonMetrologicalEventViewCommand { get; }

        public TrnTaskDelegateCommand ShowAlarmEventViewCommand { get; }

        public TrnTaskDelegateCommand ShowReadingsDetailsCommand { get; }

        public TrnTaskDelegateCommand NavigateToDataReadingsViewCommand { get; }
    }
}
