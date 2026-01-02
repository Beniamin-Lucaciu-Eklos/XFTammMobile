using System;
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
    public class DLMSReadTask : DLMSAttributeOperationTask
    {
        private readonly IDLMSLayer _dlmsLayer;

        public DLMSReadTask(IDLMSLayer dlmsLayer, List<DLMSFieldBase> attributes, CancellationToken cancellationToken, ITrnLogger logger)
            : base(nameof(DLMSReadTask), attributes, cancellationToken, logger)
        {
            _dlmsLayer = dlmsLayer;
        }

        protected override async Task<TrnTaskOutcome<List<DLMSFieldBase>>> PerformAttributeActionAsync(DLMSFieldBase attribute)
        {
            try
            {
                Logger.WriteTrace(b => b.Add($"Reading: {attribute}")
                                        .AddTag(TMLogTag.DeviceCommFlow));

                Tsm.Dlms.Type.DlmsData dlmsData;

                if (attribute.Device.Model.SupportsShortName)
                {
                    if (attribute.TSMSelector is not null)
                    {
                        if (attribute.TSMSelector.Selector != (byte)DLMSSelectorMode.NONE)
                            dlmsData = await _dlmsLayer.ReadAsync(attribute.TSMAttribute.ShortName, attribute.TSMSelector, CancellationToken).ConfigureAwait(false);
                        else
                            dlmsData = await _dlmsLayer.ReadAsync(attribute.TSMAttribute.ShortName, null, CancellationToken).ConfigureAwait(false);
                    }
                    else
                    {
                        dlmsData = await _dlmsLayer.ReadAsync(attribute.TSMAttribute.ShortName, CancellationToken).ConfigureAwait(false);
                    }
                }
                else
                {
                    if (attribute.TSMSelector is not null)
                    {
                        if (attribute.TSMSelector.Selector != (byte)DLMSSelectorMode.NONE)
                            dlmsData = await _dlmsLayer.GetAsync(attribute.TSMAttribute, attribute.TSMSelector, CancellationToken).ConfigureAwait(false);
                        else
                            dlmsData = await _dlmsLayer.GetAsync(attribute.TSMAttribute, null, CancellationToken).ConfigureAwait(false);
                    }
                    else
                    {
                        dlmsData = await _dlmsLayer.GetAsync(attribute.TSMAttribute, CancellationToken).ConfigureAwait(false);
                    }
                }

                Logger.WriteTrace(b => b.Add("Successfully read", attribute).Add(dlmsData.Value.ValueToString()).AddTag(TMLogTag.DeviceCommFlow));

                attribute.AcquireValue(dlmsData.Value);

                Logger.WriteTrace(b => b.Add("Successfully acquired", attribute.Value.ValueToString()).AddTag(TMLogTag.DeviceCommFlow));
            }
            catch (OperationCanceledException ex)
            {
                Logger.WriteTrace(b => b.Add($"Read Task Canceled while processing {attribute}").AddTag(TMLogTag.DeviceCommFlow));
                return new TrnTaskOutcome<List<DLMSFieldBase>>(ex);
            }
            catch (Exception ex)
            {
                Logger.WriteError(b => b.Add($"Fail on reading: {attribute} - value: {attribute.Value.ValueToString()}").AddTag(TMLogTag.DeviceCommFlow));
                attribute.AcquireValue(ex);
            }

            return new TrnTaskOutcome<List<DLMSFieldBase>>();
        }
    }
}