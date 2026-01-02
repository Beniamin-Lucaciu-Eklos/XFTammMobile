#if DEBUG_TEST_FEATURES
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms.Layers;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Dlms
{
    public class DLMSWriteTaskFake : DLMSAttributeOperationTask
    {
        public DLMSWriteTaskFake(IDLMSLayer dlmsLayer, List<DLMSFieldBase> attributes, CancellationToken cancellationToken, ITrnLogger logger)
            : base(nameof(DLMSWriteTaskFake), attributes, cancellationToken, logger)
        {
        }

        protected override async Task<TrnTaskOutcome<List<DLMSFieldBase>>> PerformAttributeActionAsync(DLMSFieldBase attribute)
        {
            await Task.Delay(1).ConfigureAwait(false);

            if (attribute.IsSkipWriting)
            {
                Logger.WriteTrace(b => b.Add($"Writing skipped for {attribute} - value:{attribute.Value.ValueToString()}")
                                        .AddTag(TMLogTag.DeviceCommFlow));
                return new TrnTaskOutcome<List<DLMSFieldBase>>();
            }
            else
            {
                Logger.WriteTrace(b => b.Add($"Successfully written :{attribute} - typedvalue:{attribute.Value.ValueToString()}")
                                            .AddTag(TMLogTag.DeviceCommFlow));

                attribute.AcknowledgeReading(attribute.Device, null);
            }

            return new TrnTaskOutcome<List<DLMSFieldBase>>();
        }
    }
}
#endif