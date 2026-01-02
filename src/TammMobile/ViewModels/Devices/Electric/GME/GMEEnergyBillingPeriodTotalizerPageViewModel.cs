using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.MVVM.Navigation;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.ViewModels.Devices.Electric.GME
{
    public class GMEEnergyBillingPeriodTotalizerPageViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public GMEEnergyBillingPeriodTotalizerPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            CreateCommands();
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            Title = "EnergyBillingPeriodTotalizers".GetClientResource();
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

                var readings = device.Historical.BillingPeriodTotalizersSearchResult?.Data ?? new List<DeviceMeasure>();
                Bind(readings);
            });
        }

        private void Bind(IEnumerable<DeviceMeasure> readings)
        {
            var traceBillingProfileItems = readings.Select(x => ToTraceBilingProfileItem(x));

            Traces = new List<TraceBillingProfileItem>(traceBillingProfileItems);
            RaisePropertyChanged(nameof(Traces));

            StatusBarMessage = $"{Traces?.Count} {"ElementiLetti".GetClientResource()}";
            RaisePropertyChanged(nameof(StatusBarMessage));
        }

        private TraceBillingProfileItem ToTraceBilingProfileItem(DeviceMeasure reading)
        {
            string description = string.Join(Environment.NewLine, reading.Data.Select(x =>
            $"{ClientResources.GetLocalizedDBDescription(x.Kind)} : {x.Value?.FormatAsUINumeric()} [{x.UnitMeasure}]"));

            return new TraceBillingProfileItem
            {
                Description = description,
                LocalTimeDescription = reading.Timestamp.AsFormattedDateTimeString()
            };
        }

        public List<TraceBillingProfileItem> Traces { get; set; }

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

    public class TraceBillingProfileItem
    {
        public string Description { get; set; }

        public string LocalTimeDescription { get; set; }
    }
}
