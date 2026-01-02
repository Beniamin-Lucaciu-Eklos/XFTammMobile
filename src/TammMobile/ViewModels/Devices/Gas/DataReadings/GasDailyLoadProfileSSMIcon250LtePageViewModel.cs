using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.MVVM.Navigation;

namespace TammMobile.ViewModels.Devices.Gas.DataReadings
{
    public class GasDailyLoadProfileSSMIcon250LtePageViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public GasDailyLoadProfileSSMIcon250LtePageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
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

                IEnumerable<GasDailyLoadProfileSSMIcon250LteItemViewModel> items =
                device.Historical.DailyTotalizersSearchResult.Data.Select(x => BuildDailyReading(x));

                Bind(items);
            });
        }

        private void Bind(IEnumerable<GasDailyLoadProfileSSMIcon250LteItemViewModel> dailyLoadProfileReading)
        {
            DailyLoadProfiles = new List<GasDailyLoadProfileSSMIcon250LteItemViewModel>(dailyLoadProfileReading);
            RaisePropertyChanged(nameof(DailyLoadProfiles));

            StatusBarMessage = $"{DailyLoadProfiles?.Count} {"ElementiLetti".GetClientResource()}";
            RaisePropertyChanged(nameof(StatusBarMessage));
        }

        public List<GasDailyLoadProfileSSMIcon250LteItemViewModel> DailyLoadProfiles { get; set; }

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

        private GasDailyLoadProfileSSMIcon250LteItemViewModel BuildDailyReading(DeviceMeasure measure)
        {
            var reading = new GasDailyLoadProfileSSMIcon250LteItemViewModel();

            reading.LocalDateTime = measure.Timestamp;

            reading.VBDescription = string.Format("DailyLoadProfileSSMIcon250LteVBMask".GetClientResource(),
                measure.Data.FirstOrDefault(x => x.Kind == DeviceMeasureKind.CompensatedVolume)?.Value?.FormatAsUINumeric());

            reading.VEDescription = string.Format("DailyLoadProfileSSMIcon250LteVEMask".GetClientResource(),
                measure.Data.FirstOrDefault(x => x.Kind == DeviceMeasureKind.CompensatedVolumeInError)?.Value?.FormatAsUINumeric());

            reading.SetCurrentDiagnosticsFlags(measure.Diagnostics);

            reading.SetDailyStatistics(measure.Statistics);

            return reading;
        }

        public TrnTaskDelegateCommand CancelCommand { get; protected set; }
    }
}