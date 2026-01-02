using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.MVVM.Navigation;
namespace TammMobile.ViewModels.Devices.Gas.DataReadings
{
    public class GasHourlyTracePageViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public GasHourlyTracePageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
        }

        DeviceMeasureKind _measureKind;
        int?  _volumeIntegerDigits;
        int? _volumeFractionDigits;

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);
            _measureKind = parameters.TryGetValue<DeviceMeasureKind>("DeviceMeasureKind");
            _volumeIntegerDigits = parameters.TryGetValue<int?>("VolumeIntegerDigits");
            _volumeFractionDigits = parameters.TryGetValue<int?>("VolumeFractionDigits");
            Title = GetTitle(_measureKind).GetClientResource();
        }

        protected void CreateCommands()
        {
            CancelCommand = new TrnTaskDelegateCommand(PerformCancelAsync);
        }

        protected override async void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnNavigatedTo(parameters);

                if (parameters.GetNavigationMode() != NavigationMode.Back)
                {
                    await BindAsync();
                    Validate();
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public Task BindAsync()
        {
            return StartInvokeOnMainThreadAsync(() =>
            {
                var device = UnitOfWork.Context.Stage.Device;

                IEnumerable<UIHourlyLoadProfile> traces = new List<UIHourlyLoadProfile>();

                switch (_measureKind)
                {
                    case DeviceMeasureKind.MeasuredFlow:
                        {
                            if (device.Historical.HourlyQmTracesSearchResult.Data.Count > 0)
                            {
                                traces = device.Historical.HourlyQmTracesSearchResult.Data.Select(x => BuildHourlyLoadProfile(x));
                            }
                        }
                        break;

                    case DeviceMeasureKind.CompensatedFlow:
                        {
                            if (device.Historical.HourlyQbTracesSearchResult.Data.Count > 0)
                            {
                                traces = device.Historical.HourlyQbTracesSearchResult.Data.Select(x => BuildHourlyLoadProfile(x));
                            }
                        }
                        break;

                    case DeviceMeasureKind.Pressure:
                        {
                            if (device.Historical.HourlyPressureTracesSearchResult.Data.Count > 0)
                            {
                                traces = device.Historical.HourlyPressureTracesSearchResult.Data.Select(x => BuildHourlyLoadProfile(x));
                            }
                        }
                        break;

                    case DeviceMeasureKind.Temperature:
                        {
                            if (device.Historical.HourlyTemperatureTracesSearchResult.Data.Count > 0)
                            {
                                traces = device.Historical.HourlyTemperatureTracesSearchResult.Data.Select(x => BuildHourlyLoadProfile(x));
                            }
                        }
                        break;

                    default:
                        break;
                }
                Bind(traces);
            });
        }

        private void Bind(IEnumerable<UIHourlyLoadProfile> traces)
        {
            var groupedItems = traces.GroupBy(e => e.LocalDate);

            List<HourlyLoadProfileGroup> groups = new List<HourlyLoadProfileGroup>();

            foreach (var groupedItem in groupedItems)
            {
                var group = new HourlyLoadProfileGroup(groupedItem.Key);
                group.SetSampleGroupDescription(groupedItem);
                groups.Add(group);
            }

            HourlyLoadProfiles = groups;
            RaisePropertyChanged(nameof(HourlyLoadProfiles));

            StatusBarMessage = $"{HourlyLoadProfiles.Count()} {"ElementiLetti".GetClientResource()}";
            RaisePropertyChanged(nameof(StatusBarMessage));
        }

        private UIHourlyLoadProfile BuildHourlyLoadProfile(DeviceMeasure measure)
        {
            var uiItem = new UIHourlyLoadProfile();

            uiItem.LocalDateTime = measure.Timestamp;
            foreach (var sample in measure.Data)
            {
                uiItem.Sample = sample.Value ?? 0;
                uiItem.Totalizer = measure.DataKind == DeviceDataKind.Totalizer;
                uiItem.VolumeIntegerDigits = (int)_volumeIntegerDigits;
                uiItem.VolumeFractionDigits = (int)_volumeFractionDigits;
                uiItem.SetSampleDescription(measure);
            }

            return uiItem;
        }

        public IEnumerable<HourlyLoadProfileGroup> HourlyLoadProfiles { get; set; }

        public string StatusBarMessage { get; set; }

        private async Task PerformCancelAsync()
        {
            try
            {
                OnRequestClose(new TrnDialogParameters());
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public TrnTaskDelegateCommand CancelCommand { get; protected set; }

        private static string GetTitle(DeviceMeasureKind deviceMeasureKind)
        {
            string title = string.Empty;
            switch (deviceMeasureKind)
            {
                case DeviceMeasureKind.CompensatedFlow:
                    title = "TraceHourlyQB";
                    break;

                case DeviceMeasureKind.MeasuredFlow:
                    title = "TraceHourlyQM";
                    break;

                case DeviceMeasureKind.Pressure:
                    title = "TraceHourlyPressure";
                    break;

                case DeviceMeasureKind.Temperature:
                    title = "TraceHourlyTemperature";
                    break;
                default:
                    break;
            }

            return title;
        }
    }
}
