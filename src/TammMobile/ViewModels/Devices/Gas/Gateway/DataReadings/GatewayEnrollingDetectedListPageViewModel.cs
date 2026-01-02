using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Values.Historical.Enrolling;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.Views;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.MVVM.Navigation;

namespace TammMobile.ViewModels.Devices.Gas.Gateway.DataReadings
{
    public class GatewayEnrollingDetectedListPageViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private DeviceDetectionSearchResult _searchResult;

        public GatewayEnrollingDetectedListPageViewModel(ITrnNavigationService navigationService,
            ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory) : base(navigationService, uowFactory)
        {
            CreateCommands();
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);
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
                    Title = parameters.TryGetValue<string>(ViewsConstants.PageTitleKey);
                    _searchResult = parameters.TryGetValue<DeviceDetectionSearchResult>(ViewsConstants.PageContentKey);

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
                IEnumerable<UIDeviceDetection> deviceDetections;

                if (_searchResult?.Data?.Count > 0)
                {
                    deviceDetections = _searchResult.Data.Select(x => new UIDeviceDetection(x.PeerLdn, x.Timestamp));
                }
                else
                {
                    deviceDetections = new List<UIDeviceDetection>();
                }

                Bind(deviceDetections);
            });
        }

        private void Bind(IEnumerable<UIDeviceDetection> deviceDetections)
        {
            DeviceDetections = deviceDetections.ToList();
            RaisePropertyChanged(nameof(DeviceDetections));

            StatusBarMessage = $"{DeviceDetections?.Count} {"ElementiLetti".GetClientResource()}";
            RaisePropertyChanged(nameof(StatusBarMessage));
        }

        public List<UIDeviceDetection> DeviceDetections { get; set; }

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
