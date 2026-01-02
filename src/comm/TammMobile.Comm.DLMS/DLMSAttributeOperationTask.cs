using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Dlms
{
    //TMBL !!!!!!!!!!!!!!!!!!!!!
    public abstract class DLMSAttributeOperationTask : TrnTask<List<DLMSFieldBase>>
    {
        public DLMSAttributeOperationTask(string taskName, List<DLMSFieldBase> attributes, CancellationToken cancellationToken, ITrnLogger logger)
            : base(taskName, cancellationToken, logger)
        {
            Attributes = attributes;
        }

        protected override async Task<TrnTaskOutcome<List<DLMSFieldBase>>> DoWorkAsync()
        {
            try
            {
                foreach (var attribute in Attributes)
                {
                    CancellationToken.ThrowIfCancellationRequested();

                    await PerformAttributeActionAsync(attribute).ConfigureAwait(false);
                }

                return new TrnTaskOutcome<List<DLMSFieldBase>>(Attributes);
            }
            catch (OperationCanceledException ex)
            {
                Logger.WriteTrace(b => b.Add($"Read Task Canceled").AddTag(TMLogTag.DeviceCommFlow));
                return new TrnTaskOutcome<List<DLMSFieldBase>>(ex);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, b => b.AddTag(TMLogTag.DeviceCommFlow));
                return new TrnTaskOutcome<List<DLMSFieldBase>>(ex);
            }
        }

        protected abstract Task<TrnTaskOutcome<List<DLMSFieldBase>>> PerformAttributeActionAsync(DLMSFieldBase attribute);

        public List<DLMSFieldBase> Attributes { get; protected set; }

        protected override List<DLMSFieldBase> DefaultResult => Attributes;
    }
}
