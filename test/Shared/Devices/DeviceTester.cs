using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm;
//using TammMobile.Comm.Physical;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Tsm.Comm;

namespace TammMobile.Tests.Core.Devices
{
    public abstract class DeviceTester
    {
        protected const string Com3PortName = "COM3";
        protected const string WBRWalkbyComPortName = "WBR Walkby";
        protected const string KMKComPortName = "KMK";
        protected const string USBKMK116ComPortName = "USB KMK116";
        protected const string USBKMK216ComPortName = "USB KMK216";
        protected const string TeamWareUsbComPortName = "USB TW";
        protected const string MBWBluetoothComPortName = "MBWBLUE";
        protected const string SSMUsaComPortName = "SSM-USA";

        public DeviceTester(string portName, byte[] keyT, byte[] keyC, string password, char passwordTypeId,
                            TimeSpan? openTimeout = null, TimeSpan? responseTimeout = null, TimeSpan? closeTimeout = null)
        {
            PortName = portName;
            KeyT = keyT;
            KeyC = keyC;
            Password = password;
            PasswordTypeId = passwordTypeId;
            OpenTimeout = openTimeout ?? TimeSpan.FromSeconds(60);
            ResponseTimeout = responseTimeout ?? TimeSpan.FromSeconds(60);
            CloseTimeout = closeTimeout ?? TimeSpan.FromSeconds(60);
            Retries = 3;
        }

        protected async Task<ICommDevice> GetCommPortAsync(CancellationToken cancellationToken)
        {
            ICommDevice device = null;

            for (int i = 1; i <= 10; i++)
            {
                try
                {
                    using (var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, new CancellationTokenSource(OpenTimeout).Token))
                    {
                        var tcsDevice = new TaskCompletionSource<ICommDevice>();

                        cts.Token.Register(() => tcsDevice.TrySetCanceled());

                        await using (var deviceDiscover = new TMCommDevicesDiscover())
                        {
                            deviceDiscover.Changed += (s, e) =>
                            {
                                IEnumerable<ICommDevice> devices = e.Devices.Where(device => device.Name.StartsWith(PortName, StringComparison.OrdinalIgnoreCase));
                                if (devices.Count() > 0)
                                    tcsDevice.TrySetResult(devices.First());
                            };

                            await deviceDiscover.StartAsync();

                            device = deviceDiscover.GetDiscoveredDevices().Where(device => device.Name.StartsWith(PortName, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();

                            if (device is null)
                                device = await tcsDevice.Task.ConfigureAwait(false);

                            if (device is not null)
                                break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Device not found: {ex.Message} - retry {i}");
                }
            }

            if (device is null)
                throw new TimeoutException();

            return device;
        }

        protected TrnTimedCancellationTokenSource BuildTimedCancellationTokenSource()
        {
            return BuildTimedCancellationTokenSource(ResponseTimeout);
        }

        protected TrnTimedCancellationTokenSource BuildTimedCancellationTokenSource(TimeSpan timeout)
        {
            return new TrnTimedCancellationTokenSource(timeout);
        }

        protected string PortName { get; }

        protected TimeSpan OpenTimeout { get; }

        protected TimeSpan ResponseTimeout { get; }

        protected TimeSpan CloseTimeout { get; }
        
        protected int Retries { get; }

        protected byte[] KeyT { get; }

        protected byte[] KeyC { get; }

        protected string Password { get; }

        protected char PasswordTypeId { get; }
    }
}
