#if DEBUG_TEST_FEATURES
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Attributes;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Tsm.Comm;

namespace TammMobile.Comm.IEC21
{
    public class IEC21DeviceAdapterFake : IEC21DeviceAdapter
    {
        public IEC21DeviceAdapterFake(ITMDevice device, ITMContext context)
            : base(device, context)
        {
        }

        public override Task ConnectAsync(string password, char passwordTypeId, bool withAuthentication, StopBits stopBits, bool hardFlowControlMode, TimeSpan openTimeout, TimeSpan responseTimeout, TimeSpan closeTimeout, int retries, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public override Task<TrnTaskOutcome<string>> ReadOutAsync(CancellationToken cancellationToken)
        {
            string readoutText = Device.Model.Kind switch
            {
                DeviceModelKind.ElsterA1700 => null,

                _ => throw new NotSupportedException($"Readout for {Device.Model.Kind}"),
            };

            var outcome = new TrnTaskOutcome<string>(readoutText);
            return Task.FromResult(outcome);
        }

        public override Task<TrnTaskOutcome<List<IEC21TMDeviceField>>> ReadAsync(List<IEC21TMDeviceField> attributes, CancellationToken cancellationToken)
        {
            var tRead = new IEC21ReadTaskFake(Iec21Layer, attributes, Logger, cancellationToken);
            return tRead.RunAsync();
        }

        public override Task<TrnTaskOutcome<List<IEC21TMDeviceField>>> WriteAsync(List<IEC21TMDeviceField> attributes, CancellationToken cancellationToken)
        {
            var tWrite = new IEC21WriteTaskFake(Iec21Layer, attributes, Logger, cancellationToken);
            return tWrite.RunAsync();
        }
    }
}
#endif