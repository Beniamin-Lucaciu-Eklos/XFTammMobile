#if DEBUG_TEST_FEATURES
using PersistentStore;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Strategies;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.App.Sac.Communications;
using TammMobile.Core.Devices;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Ctr;

public class CtrWriteTaskFake : CtrWriteTask
{
    public CtrWriteTaskFake(ICtrLayer CtrLayer, List<CtrDeviceField> attributes, CancellationToken cancellationToken, ITrnLogger logger)
        : base(CtrLayer, attributes, cancellationToken, logger)
    {
    }

    protected override async Task<TrnTaskOutcome<List<CtrDeviceField>>> DoWorkAsync()
    {
        try
        {
            foreach (var attribute in Attributes)
            {
                try
                {
                    CancellationToken.ThrowIfCancellationRequested();

                    await Task.Delay(1).ConfigureAwait(false);

                    if (attribute.IsSkipWriting)
                    {
                        Logger.WriteTrace(b => b.Add($"Writing skipped for {attribute} - value:{attribute.Value.ValueToString()}")
                                                .AddTag(TMLogTag.DeviceCommFlow));
                        return new TrnTaskOutcome<List<CtrDeviceField>>();
                    }
                    else
                    {
                        Logger.WriteTrace(b => b.Add($"Successfully written :{attribute} - typedvalue:{attribute.Value.ValueToString()}")
                                                    .AddTag(TMLogTag.DeviceCommFlow));

                        attribute.AcknowledgeReading(attribute.Device, null);
                    }
                }
                catch (Exception ex)
                {
                    Logger.WriteError(ex, b => b.Add($"Fail on write:{attribute}").AddTag(TMLogTag.DeviceCommFlow));
                    attribute.AcquireValue(ex);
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