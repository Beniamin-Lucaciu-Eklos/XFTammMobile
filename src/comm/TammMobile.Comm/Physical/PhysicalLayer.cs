using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Core;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Diagnostics;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Diagnostics;
using Tsm;
using Tsm.Comm;

namespace TammMobile.Comm
{
    public class PhysicalLayer : IPhysicalLayer
    {
        public event EventHandler<DataEventArgs> DataReceived;

        public PhysicalLayer(PhysicalConnectionSettings settings, ITMContext context)
        {
            Settings = settings;
            Context = context;
        }

        private void UartConnection_DataReceived(object sender, DataEventArgs e)
        {
            DataReceived?.Invoke(this, e);
        }

        public async Task ConnectAsync(CancellationToken cancellationToken)
        {
            using var trace = Logger.WriteTraceMethodExecution(b => b.Add($"{nameof(Settings.BaudRate)}:{Settings.BaudRate}").AddTag(TMLogTag.DeviceCommFlow));

            if (IsConnected)
            {
                Logger.WriteWarning("Connection is already opened.", TMLogTag.DeviceCommFlow);
                return;
            }

            try
            {
                CommDevice = await DiscoverCommDeviceAsync(cancellationToken).ConfigureAwait(false);

                UartConnection = await CommDevice.OpenAsync(Settings.OpenTimeout, Settings.CloseTimeout, cancellationToken).ConfigureAwait(false);

                UartConnection.WaitForTxBufferDraining = 125;// (int)Options.AfterWritingDelay.TotalMilliseconds;

                UartConnection.DataReceived += UartConnection_DataReceived;

                await Task.Delay(Settings.Model.CommParameters.BeforeBaudRateSwitchDelay).ConfigureAwait(false);

                await UartConnection.ChangeUARTModeAsync
                (
                    Settings.BaudRate, Settings.DataBits, Settings.Parity, Settings.StopBits, Settings.HardFlowControlMode, cancellationToken
                )
                .ConfigureAwait(false);

                await WakeUpOpticalPortIfNeededAsync().ConfigureAwait(false);

                await Task.Delay(Settings.Model.CommParameters.AfterConnectionDelay).ConfigureAwait(false);
            }
            catch (TsmException ex)
            {
                if (ex.Result == Result.InterfaceError)
                {
                    throw new DeviceComPortIOException(ex, CommDevice?.Name);
                }
                throw;
            }
            catch (Exception ex)
            {
                if (ex.IsDeviceTimeoutException())
                    throw new DeviceComPortIOException(ex, CommDevice?.Name);

                throw;
            }
        }

        private async Task WakeUpOpticalPortIfNeededAsync()
        {
            if (Settings.Model.CommParameters.WakeUpOpticalPort)
            {
                switch (Settings.Model.Kind)
                {
                    case DeviceModelKind.AemEusGsm:
                    case DeviceModelKind.AemEus169:
                    case DeviceModelKind.AemEus2169:
                        await AemEusHelper.WakeUpOpticalPortForAemEusDevice(UartConnection).ConfigureAwait(false);
                        break;
                }
            }
        }

        protected virtual async Task<ICommDevice> DiscoverCommDeviceAsync(CancellationToken cancellationToken)
        {
            ICommDevice deserializedCommDevice = CommHelper.TryDeserializeICommDevice(Settings.SerializedCommDevice);

            if (deserializedCommDevice is null)
                throw new DeviceComPortIOException();

            if (deserializedCommDevice.Interface == CommInterface.Ble || deserializedCommDevice.Interface == CommInterface.BlueTooth)
            {
                bool isBluetoothEnabled = await Context.Application.PlatformService.IsBluetoothEnabledAsync().ConfigureAwait(false);
                if (!isBluetoothEnabled)
                {
                    throw new InvalidOperationException("EnableBluetoothMessage".GetClientResource());
                }
            }
            else if (deserializedCommDevice.Interface == CommInterface.NFC)
            {
                bool isNfcEnabled = await Context.Application.PlatformService.IsNfcEnabledAsync().ConfigureAwait(false);

                if (!isNfcEnabled)
                    throw new InvalidOperationException("EnableNfcMessage".GetClientResource());
            }

            TaskCompletionSource<ICommDevice> tcs = new TaskCompletionSource<ICommDevice>();

            using TrnTimedCancellationTokenSource cts = new TrnTimedCancellationTokenSource(Settings.OpenTimeout, cancellationToken);

            cts.Token.Register(() => tcs.SetCanceled());

            await using var devicesDiscover = new TMCommDevicesDiscover();

            EventHandler<CommDevicesDiscoverEventArgs> discoverChanged = (s, e) =>
            {
                if (e.Devices.Count() > 0)
                {
                    try
                    {
                        ICommDevice foundDevice = null;

                        switch (deserializedCommDevice.Interface)
                        {
                            case CommInterface.Ble:
                                {
                                    string deviceNamePrefix = "SSM-USA";//TMBL [CR] get this field from Options.DeviceModel.NamePrefixForIdentification

                                    var bleVirtualDevice = (TMBleVirtualCommDevice)deserializedCommDevice;
                                    foundDevice = devicesDiscover.GetDiscoveredDevices().FirstOrDefault(x => x.Interface == CommInterface.Ble
                                                                                                        && (x?.Name?.StartsWith(deviceNamePrefix, StringComparison.InvariantCultureIgnoreCase) ?? false));
                                    if (foundDevice is not null)
                                    {
                                        foundDevice = new TMBleVirtualCommDevice(foundDevice);
                                    }
                                }
                                break;

                            case CommInterface.NFC:
                                {
                                    string deviceNamePrefix = "???";

                                    var nfcVirtualDevice = (TMNfcVirtualCommDevice)deserializedCommDevice;

                                    foundDevice = devicesDiscover.GetDiscoveredDevices().FirstOrDefault(x => x.Interface == CommInterface.NFC
                                                                                                        && (x?.Name?.StartsWith(deviceNamePrefix, StringComparison.InvariantCultureIgnoreCase) ?? false));
                                    //foundDevice = Context.Application.PlatformService.AcquireNfcDevice(cancellationToken);

                                    if (foundDevice is not null)
                                    {
                                        foundDevice = new TMNfcVirtualCommDevice(foundDevice);
                                    }
                                }
                                break;

                            default:
                                {
                                    foundDevice = devicesDiscover.GetDiscoveredDevices().FirstOrDefault(x => x.Id == deserializedCommDevice.Id);
                                }
                                break;
                        }

                        if (foundDevice is not null)
                        {
                            tcs.SetResult(foundDevice);
                        }
                    }
                    catch (Exception ex)
                    {
                        tcs.TrySetException(ex);
                    }
                }
            };

            try
            {
                devicesDiscover.Changed += discoverChanged;
                await devicesDiscover.StartAsync().ConfigureAwait(false);

                var foundDevice = await tcs.Task.ConfigureAwait(false);

                if (foundDevice is null)
                {
                    throw UnableToFindComPortException.Create(deserializedCommDevice.Name);
                }

                return foundDevice;
            }
            catch (Exception ex)
            {
                throw new DeviceComPortIOException(ex, deserializedCommDevice?.Name);
            }
            finally
            {
                devicesDiscover.Changed -= discoverChanged;
                await devicesDiscover.StopAsync().ConfigureAwait(false);
            }
        }

        public Task ChangeUARTModeAsync(uint baudRate, byte dataBits, Parity parity, StopBits stopBits, bool isHardFlowControlMode, CancellationToken cancellationToken)
        {
            return UartConnection.ChangeUARTModeAsync
            (
                baudRate,
                dataBits,
                parity,
                stopBits,
                isHardFlowControlMode,
                cancellationToken
            );
        }

        public Task<Result> SendAsync(Tsm.Buffer buf, CancellationToken cancellationToken)
        {
            return UartConnection.SendAsync(buf, cancellationToken);
        }

        public async Task DisconnectAsync(bool forced, CancellationToken cancellationToken)
        {
            using var trace = Logger.WriteTraceMethodExecution(b => b.AddTag(TMLogTag.DeviceCommFlow));

            if (IsConnected && (forced || !Settings.KeepConnectionOpened))
            {
                try
                {
                    try
                    {
                        await UartConnection.CloseAsync(Settings.CloseTimeout, cancellationToken).ConfigureAwait(false);
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteError(ex);
                    }

                    UartConnection.DataReceived -= UartConnection_DataReceived;

                    try
                    {
                        await UartConnection.DisposeAsync().ConfigureAwait(false);
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteError(ex);
                    }
                    finally
                    {
                        UartConnection = null;
                    }
                }
                catch (Exception ex)
                {
                    Logger.WriteError(ex);
                }
            }
            else
            {
                Logger.WriteWarning("Connection is kept opened.", TMLogTag.DeviceCommFlow);
            }
        }

        public ICommDevice CommDevice { get; private set; }

        public bool IsConnected => UartConnection is not null;

        public PhysicalConnectionSettings Settings { get; }

        public ILowerLayer LowerLayer => UartConnection;

        protected IUartConnection UartConnection { get; private set; }

        protected ITMContext Context { get; }

        public ITrnLogger Logger => Context.Logger;

        public async ValueTask DisposeAsync()
        {
            try
            {
                await DisposeCoreAsync().ConfigureAwait(false);

#pragma warning disable CA1816 // Dispose methods should call SuppressFinalize
                GC.SuppressFinalize(this);
#pragma warning restore CA1816 // Dispose methods should call SuppressFinalize
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        protected virtual async ValueTask DisposeCoreAsync()
        {
            try
            {
                using (var cts = new CancellationTokenSource(Settings.CloseTimeout))
                {
                    await DisconnectAsync(true, cts.Token).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }
    }
}
