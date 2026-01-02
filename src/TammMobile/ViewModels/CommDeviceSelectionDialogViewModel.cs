using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Tsm.Comm;

namespace TammMobile.ViewModels
{
    public class CommDeviceSelectionDialogViewModel : TMViewModel<ITMUnitOfWork>
    {
        private TMCommDevicesDiscover _deviceDiscover;
        private readonly TaskCompletionSource<bool> _tcsStartedDiscover;
        private readonly CancellationTokenSource _ctsDiscovering;

        public CommDeviceSelectionDialogViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<ITMUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            _tcsStartedDiscover = new TaskCompletionSource<bool>();
            _ctsDiscovering = new CancellationTokenSource();
            SelectCommDeviceCommand = new TrnTaskDelegateCommand<TrnUIValue<ICommDevice>>(OnSelectedDeviceExecuteAsync);
            DialogCanBeCanceled = true;
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            Title = "CommDeviceSelectionDialog_Header".GetClientResource();
        }

        public override void OnDialogOpened(ITrnNavigationParameters parameters)
        {
            base.OnDialogOpened(parameters);

            Devices = new TrnUIObservableCollection<ICommDevice>();

            BindDiscoveredAndDefaultDevices(new List<ICommDevice>());

            if (_deviceDiscover is null)
            {
                _deviceDiscover = new TMCommDevicesDiscover();
                _deviceDiscover.Changed += OnDevicesDiscovered;

                Task.Run(async () =>
                {
                    await Task.Delay(3000, _ctsDiscovering.Token).ConfigureAwait(false);
                    try
                    {
                        if (!_ctsDiscovering.IsCancellationRequested)
                        {
                            await _deviceDiscover.StartAsync().ConfigureAwait(false);
                        }
                    }
                    finally
                    {
                        _tcsStartedDiscover.TrySetResult(true);
                    }
                }, _ctsDiscovering.Token);
            }
            else
                _tcsStartedDiscover.TrySetResult(true);
        }

        private void BindDiscoveredAndDefaultDevices(List<ICommDevice> discoveredDevices)
        {
            if (!MaskedChanges)
            {
                BeginInvokeOnMainThread(() =>
                {
                    var bindableDevices = new List<ICommDevice>(discoveredDevices.Where(x => x.Interface != CommInterface.Ble).ToList());

                    bindableDevices.Add(new TMBleVirtualCommDevice(null));

                    Devices.ClearAndAddRange(bindableDevices, x => x.Name);
                });
            }
        }

        private void OnDevicesDiscovered(object sender, CommDevicesDiscoverEventArgs e)
        {
            BeginInvokeOnMainThread(() =>
            {
                try
                {
                    var discoveredDevices = e.Devices.Where(x => x.Interface != CommInterface.Ble).ToList();
                    var currentDevices = Devices.Select(x => x.Value).Where(x => x.Interface != CommInterface.Ble).ToList();

                    if (discoveredDevices.Except(currentDevices).Count() > 0 || currentDevices.Except(discoveredDevices).Count() > 0)
                    {
                        BindDiscoveredAndDefaultDevices(discoveredDevices);
                    }
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                }
            });
        }

        protected override void ExecuteCancelCommand()
        {
            StartInvokeOnMainThreadAsync(() =>
            {
                var dialogResult = new TrnDialogOutcome<string>((string)null);
                OnRequestClose(dialogResult);
            });
        }

        private Task OnSelectedDeviceExecuteAsync(TrnUIValue<ICommDevice> selectedCommDevice)
        {
            return StartInvokeOnMainThreadAsync(async () =>
            {
                try
                {
                    if (selectedCommDevice?.Value is not null)
                    {
                        ICommDevice foundDevice = null;

                        switch (selectedCommDevice.Value.Interface)
                        {
                            case CommInterface.Ble:
                                foundDevice = new TMBleVirtualCommDevice(selectedCommDevice.Value);
                                break;

                            default:
                                foundDevice = selectedCommDevice.Value;
                                break;
                        }


                        string serializedCommDevice = CommHelper.SerializeICommDevice(selectedCommDevice.Value);

                        var dialogResult = new TrnDialogOutcome<string>(serializedCommDevice);
                        OnRequestClose(dialogResult);
                    }
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    await Navigation.ShowErrorAsync(ex);
                }
            });
        }

        private TrnUIObservableCollection<ICommDevice> _devices;
        public TrnUIObservableCollection<ICommDevice> Devices
        {
            get => _devices;
            set => SetProperty(ref _devices, value);
        }

        public override async void OnDialogClosed()
        {
            try
            {
                base.OnDialogClosed();

                await StopDeviceDiscoverAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task StopDeviceDiscoverAsync()
        {
            if (_deviceDiscover is not null)
            {
                _ctsDiscovering.Cancel();
                await _tcsStartedDiscover.Task;
                _deviceDiscover.Changed -= OnDevicesDiscovered;
                await _deviceDiscover.StopAsync();
                _deviceDiscover = null;
            }
        }

        public TrnTaskDelegateCommand<TrnUIValue<ICommDevice>> SelectCommDeviceCommand { get; set; }
    }
}
