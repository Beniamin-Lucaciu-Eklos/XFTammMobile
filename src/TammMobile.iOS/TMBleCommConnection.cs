using CoreBluetooth;
using Foundation;
using System;
using System.Threading;
using System.Threading.Tasks;
using Tsm;
using Tsm.Comm;
using Tsm.Utils;

namespace TammMobile.iOS
{
    public class TMBleCommConnection : UartConnection<TMBleCommDevice>
    {
        private CBCentralManager manager;
        private BleCentralManagerDelegate _bleCentralManagerDelegate;
        private static readonly string TAG = "BLE";
        private const uint _nRetries = 10;
        private const int _msWait = 50;

        private class BleCentralManagerDelegate : NSObject, ICBCentralManagerDelegate, IAsyncDisposable
        {
            private CBCentralManager _cbConnectionCentralManager;
            public Action<object, ConnectionStatusEventArgs> OnConnectionStatusChanged;
            private Tsm.Buffer _inputBuffer;
            private CBPeripheral _blePeripheral;
            private CBService _cbSerialPortProfileService;
            private CBCharacteristic _cbSerialPortProfileCharacteristic;
            private Action<object, Tsm.DataEventArgs> _onDataReceivedEvent;
            private Status _channelStatus;
            private static CBUUID _serialPortProfileService = CBUUID.FromString("55755030-9866-11eb-a8b3-0242ac130003");
            private static CBUUID _serialPortProfileCharacteristic = CBUUID.FromString("55755031-9866-11eb-a8b3-0242ac130003");
            private Exception _lastException;

            private enum Status
            {
                Closed,
                Connecting,
                Discovering,
                Opened,
                Writing
            }

            public void UpdatedState(CBCentralManager central)
            {
                Tsm.TsmFactory.Logger.Debug("Bluetooth State: " + central.State);
                switch (central.State)
                {
                    case CBCentralManagerState.PoweredOn:
                        OnConnectionStatusChanged(this, new ConnectionStatusEventArgs(true));
                        break;
                    case CBCentralManagerState.PoweredOff:
                        _channelStatus = Status.Closed;
                        OnConnectionStatusChanged(this, new ConnectionStatusEventArgs(false));
                        break;
                }
            }

            [Export("centralManager:didConnectPeripheral:")]
            public void ConnectedPeripheral(CBCentralManager central, CBPeripheral peripheral)
            {
                TsmFactory.Logger.Debug("{0} connected to peripheral", TAG);
                peripheral.DiscoverServices();
            }

            [Export("centralManager:didFailToConnectPeripheral:error:")]
            public void FailedToConnectPeripheral(CBCentralManager central, CBPeripheral peripheral, NSError error)
            {
                TsmFactory.Logger.Debug("{0} failed to connect to peripheral", TAG);
                _channelStatus = Status.Closed;
            }

            [Export("peripheral:didDiscoverServices:")]
            public void DiscoveredServices(CBPeripheral peripheral, NSError error)
            {
                TsmFactory.Logger.Debug("{0} peripheral services discovered", TAG);

                foreach (CBService service in peripheral.Services)
                {
                    if (service.UUID.Equals(_serialPortProfileService))
                    {
                        _cbSerialPortProfileService = service;
                        break;
                    }
                }

                if (_cbSerialPortProfileService is null)
                {
                    _lastException = new InvalidOperationException("Serial port service not found");
                    _channelStatus = Status.Closed;
                    return;
                }

                peripheral.DiscoverCharacteristics(_cbSerialPortProfileService);
            }

            [Export("peripheral:didDiscoverCharacteristicsForService:error:")]
            public void DiscoveredCharacteristicsForService(CBPeripheral peripheral, CBService service, NSError error)
            {
                foreach (CBCharacteristic characteristic in service.Characteristics)
                {
                    if (characteristic.UUID.Equals(_serialPortProfileCharacteristic))
                    {
                        _cbSerialPortProfileCharacteristic = characteristic;
                        break;
                    }
                }

                if (_cbSerialPortProfileCharacteristic is null)
                {
                    _lastException = new InvalidOperationException("Serial port characteristic not found");
                    _channelStatus = Status.Closed;
                    return;
                }

                peripheral.SetNotifyValue(true, _cbSerialPortProfileCharacteristic);
                _channelStatus = Status.Opened;
            }

            [Export("peripheral:didUpdateValueForCharacteristic:error:")]
            public void UpdatedCharacterteristicValue(CBPeripheral peripheral, CBCharacteristic characteristic, NSError error)
            {
                byte[] bufferData = characteristic.Value.ToArray();

                int available = (int)(_inputBuffer.MaxLength - _inputBuffer.Position);
                if (available < bufferData.Length)
                {
                    // Buffer full. Flush it.
                    TsmFactory.Logger.Info("{0} Flush full rx buffer", TAG);

                    _inputBuffer.Flush();
                    available = (int)_inputBuffer.MaxLength;
                }

                _inputBuffer.Write(bufferData, 0, bufferData.Length);

                _inputBuffer.Flip();

                TsmFactory.Logger.Info("{0} rx: {1}", TAG, _inputBuffer.ToHexString());

                _onDataReceivedEvent?.Invoke(this, new DataEventArgs(_inputBuffer));

                _inputBuffer.Compact();
            }

            public Task SendAsync(byte[] value, CancellationToken cancellationToken)
            {
                if (_channelStatus != Status.Opened)
                    // Status has changed from outside
                    throw new TsmException(Result.UnexpectedError, $"Channel closed from remote device, status {_channelStatus}");
                TsmFactory.Logger.Debug("BleCentralManagerDelegate sendAsync invoked");

                _blePeripheral.WriteValue(NSData.FromArray(value), _cbSerialPortProfileCharacteristic, CBCharacteristicWriteType.WithoutResponse);

                TsmFactory.Logger.Debug("{0}: Characteristic wrote", TAG);
                return Task.CompletedTask;
            }

            public ValueTask DisposeAsync()
            {
                TsmFactory.Logger.Debug("{0}: Ble central manager disposing", TAG);

                if (_channelStatus != Status.Closed)
                {
                    /* Invoke first this to avoid the task completion source invocation on status changed*/
                    _channelStatus = Status.Closed;
                    _cbConnectionCentralManager.CancelPeripheralConnection(_blePeripheral);
                    _cbSerialPortProfileService = null;
                    _cbSerialPortProfileCharacteristic = null;
                    _onDataReceivedEvent = null;
                    _cbConnectionCentralManager = null;

                    TsmFactory.Logger.Debug("{0}: Ble central manager disposed", TAG);
                }
                return default;
            }

            public BleCentralManagerDelegate(CBCentralManager manager, TMBleCommDevice bleCommDevice, Action<object, ConnectionStatusEventArgs> onConnectionStatusChanged,
                                             Action<object, DataEventArgs> onDataReceivedEvent, CancellationToken timedToken, CancellationToken cancellationToken)
            {
                //CBPeripheral[] possiblePeripherals;

                _inputBuffer = new Tsm.Buffer(4096);
                OnConnectionStatusChanged = onConnectionStatusChanged;
                _onDataReceivedEvent = onDataReceivedEvent;
                manager.Delegate = null;
                manager.Delegate = this;
                _cbConnectionCentralManager = manager;
#if false
                do
                {
                    if (timedToken.IsCancellationRequested)
                        throw new TsmFixupException();
                    cancellationToken.ThrowIfCancellationRequested();
                    /* This needs to establish a "connection" between the central manager and the peripheral */
                    possiblePeripherals = _cbConnectionCentralManager.RetrievePeripheralsWithIdentifiers(new NSUuid(bleCommDevice.Id));
                } while (possiblePeripherals.Length < 1);
#endif
                bleCommDevice._realDevice.WeakDelegate = this;
                /* Re-assign the peripheral with the new one because the "connection" must be established */
                _blePeripheral = bleCommDevice._realDevice;
                _blePeripheral.DiscoverServices();
                manager.ConnectPeripheral(_blePeripheral, new PeripheralConnectionOptions { NotifyOnConnection = true, NotifyOnDisconnection = true, NotifyOnNotification = true });

                _channelStatus = Status.Connecting;

                while (true)
                {
                    Thread.Sleep(500);
                    if (timedToken.IsCancellationRequested)
                        throw new TsmFixupException();
                    cancellationToken.ThrowIfCancellationRequested();
                    if (_channelStatus == Status.Opened)
                        return;
                    else if (_channelStatus == Status.Closed)
                        break;
                }

                _cbSerialPortProfileService = null;
                _cbSerialPortProfileCharacteristic = null;
                _cbConnectionCentralManager.CancelPeripheralConnection(_blePeripheral);

                throw _lastException;
            }
        }

        public override async Task ChangeUARTModeAsync(uint baudRate, byte dataBits, Parity parity, StopBits stopBits, bool isHardFlowControlMode, CancellationToken cancellationToken)
        {
            await SetModeAsync(baudRate, dataBits, parity, stopBits, isHardFlowControlMode, cancellationToken).ConfigureAwait(false);
        }

        public override async Task CloseAsync(TimeSpan closeTimeout, CancellationToken cancellationToken)
        {
            TsmFactory.Logger.Debug("{0}: channel is closing", TAG);
            await _bleCentralManagerDelegate.DisposeAsync().ConfigureAwait(false);
        }

        public override Task OpenAsync(TimeSpan openTimeout, CancellationToken cancellationToken)
        {
            Exception lastException = null;
            TsmFactory.Logger.Debug("{0}: openAsync invoked", TAG);

            using (CancellationTokenSource timedCts = new CancellationTokenSource(openTimeout))
            {
                Action cancellationOp = () =>
                {
                    _bleCentralManagerDelegate?.DisposeAsync().AsTask().Wait();
                    _bleCentralManagerDelegate = null;
                };

                timedCts.Token.Register(cancellationOp);
                cancellationToken.Register(cancellationOp);

                for (int i = 0; i < _nRetries; i++)
                {
                    Thread.Sleep(_msWait);

                    try
                    {
                        _bleCentralManagerDelegate = new BleCentralManagerDelegate(manager, Device, OnConnectionStatusChanged, OnDataReceived,
                                                                                   timedCts.Token, cancellationToken);

                        return Task.CompletedTask;
                    }
                    catch (TsmFixupException)
                    {
                        /* Timeout expires */
                        throw;
                    }
                    catch (OperationCanceledException)
                    {
                        /* User requests for cancellation */
                        throw;
                    }
                    catch (Exception ex)
                    {
                        lastException = ex;
                        /* Try again */
                    }
                }
                throw lastException;
            }
        }

        protected override Task SetModeAsync(uint baudRate, byte dataBits, Parity parity, StopBits stopBits, bool isHardFlowControlMode, CancellationToken cancellationToken)
        {
            BaudRate = baudRate;
            Parity = parity;
            StopBits = StopBits;
            IsHardFlowControlMode = isHardFlowControlMode;
            return Task.CompletedTask;
        }

        public override async Task<Result> SendAsync(Tsm.Buffer buf, CancellationToken cancellationToken)
        {
            if (buf.Length - buf.Position > 0)
            {
                TsmFactory.Logger.Info("{0} tx: {1}", TAG, buf.ToHexString());

                byte[] data = buf.ReadBytes(checked((int)(buf.Length - buf.Position)));

                await _bleCentralManagerDelegate.SendAsync(data, cancellationToken).ConfigureAwait(false);
            }

            return Result.Success;
        }

        public override Task SendBreakAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public TMBleCommConnection(CBCentralManager manager, TMBleCommDevice device, TimeSpan closeTimeout) : base(device, closeTimeout)
        {
            this.manager = manager;
        }
    }
}