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
    public class FiorentiniNfcReadTask : FiorentiniNfcAttributeOperationTask
    {
        public FiorentiniNfcReadTask(FiorentiniNfcLayer nfcLayer, List<FiorentiniNfcDeviceField> attributes, CancellationToken cancellationToken, ITrnLogger logger)
            : base(nfcLayer, nameof(FiorentiniNfcReadTask), attributes, cancellationToken, logger)
        {
        }

        protected override async Task<TrnTaskOutcome<List<FiorentiniNfcDeviceField>>> PerformAttributeActionAsync(FiorentiniNfcDeviceField attribute)
        {
            Logger.WriteTrace(b => b.Add($"Reading: {attribute}").AddTag(TMLogTag.DeviceCommFlow));

            try
            {
                CancellationToken.ThrowIfCancellationRequested();

                await _nfcLayer.ReadAsync(attribute).ConfigureAwait(false);

                Logger.WriteTrace(b => b.Add("Successfully read", attribute).AddTag(TMLogTag.DeviceCommFlow));

                return new TrnTaskOutcome<List<FiorentiniNfcDeviceField>>(Attributes);
            }
            catch (OperationCanceledException ex)
            {
                Logger.WriteTrace(b => b.Add($"Read Task Canceled").AddTag(TMLogTag.DeviceCommFlow));

                return new TrnTaskOutcome<List<FiorentiniNfcDeviceField>>(ex);
            }
            catch (Exception ex)
            {
                Logger.WriteError(b => b.Add($"Fail on reading: {attribute}").AddTag(TMLogTag.DeviceCommFlow));

                ThrowIfConnectionError(ex);

                attribute.AcquireValue(ex);
            }

            return new TrnTaskOutcome<List<FiorentiniNfcDeviceField>>();
        }
    }
}
