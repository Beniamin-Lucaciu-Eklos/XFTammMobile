using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Fiorentini.Nfc.Attributes;
using TammMobile.Comm.Fiorentini.Nfc.Exceptions;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Fiorentini.Nfc.Layers
{
    public abstract class FiorentiniNfcAttributeOperationTask : TrnTask<List<FiorentiniNfcDeviceField>>
    {
        protected readonly FiorentiniNfcLayer _nfcLayer;

        public FiorentiniNfcAttributeOperationTask(FiorentiniNfcLayer nfcLayer, string taskName, List<FiorentiniNfcDeviceField> attributes, CancellationToken cancellationToken, ITrnLogger logger)
            : base(taskName, cancellationToken, logger)
        {
            _nfcLayer = nfcLayer;
            Attributes = attributes;
        }

        protected override async Task<TrnTaskOutcome<List<FiorentiniNfcDeviceField>>> DoWorkAsync()
        {
            try
            {
                foreach (var attribute in Attributes)
                {
                    CancellationToken.ThrowIfCancellationRequested();

                    await PerformAttributeActionAsync(attribute).ConfigureAwait(false);
                }

                return new TrnTaskOutcome<List<FiorentiniNfcDeviceField>>(Attributes);
            }
            catch (OperationCanceledException ex)
            {
                Logger.WriteTrace(b => b.Add($"Read Task Canceled").AddTag(TMLogTag.DeviceCommFlow));

                return new TrnTaskOutcome<List<FiorentiniNfcDeviceField>>(ex);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, b => b.AddTag(TMLogTag.DeviceCommFlow));

                ThrowIfConnectionError(ex);

                return new TrnTaskOutcome<List<FiorentiniNfcDeviceField>>(ex);
            }
        }

        protected abstract Task<TrnTaskOutcome<List<FiorentiniNfcDeviceField>>> PerformAttributeActionAsync(FiorentiniNfcDeviceField attribute);

        protected void ThrowIfConnectionError(Exception ex)
        {
            if (ex.Message.Contains("Permission Denial: Tag", StringComparison.InvariantCultureIgnoreCase))
                throw new TagException("Nfc connection lost, please retry the operation");

            if (ex.Message.Contains("st25Dv", StringComparison.InvariantCultureIgnoreCase))
                throw new NfcChannelException("An error occurred while establishing a connection, please retry the operation");
        }

        protected override List<FiorentiniNfcDeviceField> DefaultResult => Attributes;

        public List<FiorentiniNfcDeviceField> Attributes { get; protected set; }
    }
}