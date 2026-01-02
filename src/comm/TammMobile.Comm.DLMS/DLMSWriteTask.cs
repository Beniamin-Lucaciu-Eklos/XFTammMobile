using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms.Layers;
using TammMobile.Core.Devices;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Dlms
{
    public class DLMSWriteTask : DLMSAttributeOperationTask
    {
        private readonly IDLMSLayer _dlmsLayer;

        public DLMSWriteTask(IDLMSLayer dlmsLayer, List<DLMSFieldBase> attributes, CancellationToken cancellationToken, ITrnLogger logger)
            : base(nameof(DLMSWriteTask), attributes, cancellationToken, logger)
        {
            _dlmsLayer = dlmsLayer;
        }

        protected override async Task<TrnTaskOutcome<List<DLMSFieldBase>>> PerformAttributeActionAsync(DLMSFieldBase attribute)
        {
            if (attribute.IsSkipWriting)
            {
                Logger.WriteTrace(b => b.Add($"Writing skipped for {attribute} - value:{attribute.Value.ValueToString()}")
                                    .AddTag(TMLogTag.DeviceCommFlow));
                return new TrnTaskOutcome<List<DLMSFieldBase>>();
            }

            if (attribute.WriteMode == TammDeviceFieldWriteMode.Program)
            {
                try
                {
                    if (attribute.Device.Model.SupportsShortName)
                    {
                        await _dlmsLayer.WriteAsync(attribute.TSMAttribute.ShortName, attribute.TypedValue, CancellationToken)
                                .ConfigureAwait(false);
                    }
                    else
                    {
                        await _dlmsLayer.SetAsync(attribute.TSMAttribute, attribute.TypedValue, null, CancellationToken)
                                .ConfigureAwait(false);
                    }

                    Logger.WriteTrace(b => b.Add("Successfully written", attribute)
                                            .Add("Value", attribute.Value.ValueToString())
                                            .AddTag(TMLogTag.DeviceCommFlow));
                }
                catch (OperationCanceledException)
                {
                    Logger.WriteTrace(b => b.Add($"Write Task Canceled while processing: {attribute}").AddTag(TMLogTag.DeviceCommFlow));
                    throw;
                }
                catch (Exception ex)
                {
                    Logger.WriteError(ex, b => b.Add($"Fail on write:{attribute} - value:{attribute.Value.ValueToString()}")
                                                .AddTag(TMLogTag.DeviceCommFlow));
                    attribute.AcquireValue(ex);
                }
            }
            else if (attribute.WriteMode == TammDeviceFieldWriteMode.Exec)
            {
                try
                {
                    var outcome = await _dlmsLayer.ExecAsync(attribute.TSMAttribute, attribute.TypedValue, CancellationToken)
                                        .ConfigureAwait(false);

                    attribute.AcquireValue(outcome);

                    Logger.WriteTrace(b => b.Add($"Successfully executed:{attribute}").AddTag(TMLogTag.DeviceCommFlow));
                }
                catch (OperationCanceledException)
                {
                    Logger.WriteTrace(b => b.Add($"Write Task Canceled on:{attribute}").AddTag(TMLogTag.DeviceCommFlow));
                    throw;
                }
                catch (Exception ex)
                {
                    Logger.WriteError(b => b.Add($"Fail on write:{attribute} - value:{attribute.Value.ValueToString()} - Error:{ex.Message}")
                                            .AddTag(TMLogTag.DeviceCommFlow));
                    attribute.AcquireValue(ex);
                }
            }
            else
            {
                attribute.AcquireValue(new InvalidOperationException("Unknown Write mode"));
            }

            return new TrnTaskOutcome<List<DLMSFieldBase>>();
        }
    }
}
