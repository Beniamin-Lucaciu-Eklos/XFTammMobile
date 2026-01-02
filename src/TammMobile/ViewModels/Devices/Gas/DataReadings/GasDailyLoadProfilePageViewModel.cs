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
    public class GasDailyLoadProfilePageViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public GasDailyLoadProfilePageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            CreateCommands();
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            Title = "ConsumiGiornalieri".GetClientResource();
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

                IEnumerable<UIDailyLoadProfile> totalizers;

                if (device.Historical.DailyTotalizersSearchResult.Data.Count > 0)
                {
                    totalizers = device.Historical.DailyTotalizersSearchResult.Data.Select(x => BuildUIDailyProfile(x));
                }
                else
                {
                    totalizers = new List<UIDailyLoadProfile>();
                }

                Bind(totalizers);
            });
        }

        private void Bind(IEnumerable<UIDailyLoadProfile> totalizers)
        {
            Totalizers = totalizers.ToList();
            RaisePropertyChanged(nameof(Totalizers));

            StatusBarMessage = $"{Totalizers?.Count} {"ElementiLetti".GetClientResource()}";
            RaisePropertyChanged(nameof(StatusBarMessage));
        }

        private UIDailyLoadProfile BuildUIDailyProfile(DeviceMeasure measure)
        {
            var dailyLoadProfile = new UIDailyLoadProfile();

            dailyLoadProfile.LocalDateTime = measure.Timestamp;

            foreach (var sample in measure.Data)
            {
                switch (sample.Kind)
                {
                    case DeviceMeasureKind.MeasuredVolume:
                        dailyLoadProfile.TotalVolume = sample.Value ?? 0;
                        dailyLoadProfile.SetTotalVolumeDescription("VmValueWithUnitMeasureMask");
                        break;

                    case DeviceMeasureKind.MeasuredVolumeInError:
                        dailyLoadProfile.TotalVolumeUnderAlarm = sample.Value ?? 0;
                        dailyLoadProfile.SetTotalVolumeUnderAlarmDescription("VmeValueWithUnitMeasureMask");
                        break;

                    case DeviceMeasureKind.CompensatedVolume:
                        dailyLoadProfile.TotalVolume = sample.Value ?? 0;
                        dailyLoadProfile.SetTotalVolumeDescription("VbValueWithUnitMeasureMask");
                        break;

                    case DeviceMeasureKind.CompensatedVolumeInError:
                        dailyLoadProfile.TotalVolumeUnderAlarm = sample.Value ?? 0;
                        dailyLoadProfile.SetTotalVolumeUnderAlarmDescription("VeValueWithUnitMeasureMask");
                        break;

                }
            }

            return dailyLoadProfile;
        }

        public List<UIDailyLoadProfile> Totalizers { get; set; }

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
    }
}