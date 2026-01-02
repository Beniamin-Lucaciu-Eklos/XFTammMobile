using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Values.Historical.Logbooks.Events;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.MVVM.Navigation;
using Terranova.Tamm.Abstractions;

namespace TammMobile.ViewModels.Devices.MultiService.Historical.Events
{
    public class MultiServiceEventsPageViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private MdmDeviceEventQueue Queue { get; set; }

        public MultiServiceEventsPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            CreateCommands();
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            Title = "Eventi".GetClientResource();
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

                Queue = parameters.GetValue<MdmDeviceEventQueue>(nameof(MdmDeviceEventQueue));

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

                List<DeviceEvent> events;
                switch (Queue)
                {
                    case MdmDeviceEventQueue.NonMetrological:
                        events = device.Historical.NonMetrologicalEventsSearchResult.Data;
                        Title = "NonMetrologicalEvents".GetClientResource();
                        break;

                    case MdmDeviceEventQueue.Metrological:
                        events = device.Historical.MetrologicalEventsSearchResult.Data;
                        Title = "MetrologicalEvents".GetClientResource();
                        break;

                    case MdmDeviceEventQueue.Alarm:
                        events = device.Historical.AlarmEventsSearchResult.Data;
                        Title = "AlarmEvents".GetClientResource();
                        break;

                    case MdmDeviceEventQueue.Earthquake:
                        events = device.Historical.EarthquakeEventsSearchResult.Data;
                        Title = "EarthquakeEvents".GetClientResource();
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported event queue {Queue}");
                }

                IEnumerable<UIEvent> uiEvents = events.Select(x => new UIEvent(x, device.Model.Kind.GetHesProtocolCode(), device.Model.Kind));

                Bind(uiEvents);
            });
        }

        private void Bind(IEnumerable<UIEvent> eventlogs)
        {
            EventLogs = new List<UIEvent>(eventlogs);
            RaisePropertyChanged(nameof(EventLogs));

            StatusBarMessage = $"{EventLogs?.Count} {"ElementiLetti".GetClientResource()}";
            RaisePropertyChanged(nameof(StatusBarMessage));
        }

        public List<UIEvent> EventLogs { get; set; }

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