#if DEBUG_TEST_FEATURES
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Ctr.Attributes;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Ctr;

public class CtrReadTaskFake : CtrReadTask
{
    public CtrReadTaskFake(ICtrLayer ctrLayer, List<CtrDeviceField> attributes, CancellationToken cancellationToken, ITrnLogger logger)
        : base(ctrLayer, attributes, cancellationToken, logger)
    {
    }

    protected override async Task<TrnTaskOutcome<List<CtrDeviceField>>> DoWorkAsync()
    {
        try
        {
            foreach (var attribute in Attributes)
            {
                CancellationToken.ThrowIfCancellationRequested();

                await Task.Delay(1).ConfigureAwait(false);

                Logger.WriteTrace(b => b.Add($"Reading: {attribute}").AddTag(TMLogTag.DeviceCommFlow));

                var strategyResult = new TMSacStrategyResult();

                if (attribute is PdrAttribute)
                {
                    switch (attribute.Device.Model.Kind)
                    {
                        case DeviceModelKind.FiorentiniExplorerMini:
                            strategyResult.CurrentDeviceConfiguration.PDR = KnownDeviceModels.PdrForFiorentiniExplorerMiniDemo;
                            attribute.AcquireValue(strategyResult);
                            break;
                    }
                }
            }

            return new TrnTaskOutcome<List<CtrDeviceField>>(Attributes);
        }
        catch (Exception ex)
        {
            Logger.WriteError(ex, b => b.AddTag(TMLogTag.DeviceCommFlow));
            return new TrnTaskOutcome<List<CtrDeviceField>>(ex);
        }
    }
}
#endif