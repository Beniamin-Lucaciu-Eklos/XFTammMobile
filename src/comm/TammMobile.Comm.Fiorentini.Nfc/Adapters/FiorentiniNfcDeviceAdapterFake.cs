#if DEBUG_TEST_FEATURES
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Fiorentini.Nfc.Attributes;
using TammMobile.Comm.Fiorentini.Nfc.Comm;
using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;

namespace TammMobile.Comm.Fiorentini.Nfc.Layers
{
    public class FiorentiniNfcDeviceAdapterFake : FiorentiniNfcDeviceAdapter
    {
        public FiorentiniNfcDeviceAdapterFake(ITMDevice device, ITMContext context)
            : base(device, context)
        {
        }


        public override async Task ConnectAsync(CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        public override Task DisconnectAsync(bool force, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public override async Task<TrnTaskOutcome<List<FiorentiniNfcDeviceField>>> ReadAsync(List<FiorentiniNfcDeviceField> attributes, CancellationToken cancellationToken)
        {
            using (var taskRead = new FiorentiniNfcReadTaskFake(FiorentiniNfcLayer, attributes, cancellationToken, Logger))
            {
                var outcome = await taskRead.RunAsync().ConfigureAwait(false);
                return outcome;
            }
        }

        public override async Task<TrnTaskOutcome<List<FiorentiniNfcDeviceField>>> WriteAsync(List<FiorentiniNfcDeviceField> attributes, CancellationToken cancellationToken)
        {
            using (var taskRead = new FiorentiniNfcWriteTaskFake(FiorentiniNfcLayer, attributes, cancellationToken, Logger))
            {
                var outcome = await taskRead.RunAsync().ConfigureAwait(false);
                return outcome;
            }
        }
    }
}
#endif