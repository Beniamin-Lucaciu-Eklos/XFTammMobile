#if DEBUG_TEST_FEATURES
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Fiorentini.Nfc.Attributes;
using TammMobile.Comm.Fiorentini.Nfc.Layers;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Fiorentini.Nfc.Comm
{
    public class FiorentiniNfcWriteTaskFake : FiorentiniNfcAttributeOperationTask
    {
        public FiorentiniNfcWriteTaskFake(FiorentiniNfcLayer nfcLayer, List<FiorentiniNfcDeviceField> attributes, CancellationToken cancellationToken, ITrnLogger logger)
            : base(nfcLayer, nameof(FiorentiniNfcWriteTaskFake), attributes, cancellationToken, logger)
        {
        }

        protected override async Task<TrnTaskOutcome<List<FiorentiniNfcDeviceField>>> PerformAttributeActionAsync(FiorentiniNfcDeviceField attribute)
        {
            await Task.Delay(1).ConfigureAwait(false);

            if (attribute.IsSkipWriting)
            {
                Logger.WriteTrace(b => b.Add($"Writing skipped for {attribute}").AddTag(TMLogTag.DeviceCommFlow));

                return new TrnTaskOutcome<List<FiorentiniNfcDeviceField>>();
            }

            try
            {
                Logger.WriteTrace(b => b.Add("Successfully written", attribute).AddTag(TMLogTag.DeviceCommFlow));

                attribute.AcknowledgeReading(attribute.Device, null);
            }
            catch (OperationCanceledException)
            {
                Logger.WriteTrace(b => b.Add($"Write Task Canceled while processing: {attribute}").AddTag(TMLogTag.DeviceCommFlow));

                throw;
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, b => b.Add($"Fail on writing: {attribute}").AddTag(TMLogTag.DeviceCommFlow));

                ThrowIfConnectionError(ex);

                attribute.AcquireValue(ex);
            }

            return new TrnTaskOutcome<List<FiorentiniNfcDeviceField>>();
        }
    }
}
#endif