#if DEBUG_TEST_FEATURES
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Tsm.Comm;

namespace TammMobile.Comm.Ctr;

public class CtrDeviceAdapterFake : CtrDeviceAdapter
{
    public CtrDeviceAdapterFake(ITMDevice device, ITMContext context)
        : base(device, context)
    {
    }

    public override async Task ConnectAsync(DeviceAssociationKind associationKind,
                                            uint baudRate,
                                            StopBits stopBits,
                                            TimeSpan openTimeout,
                                            TimeSpan responseTimeout,
                                            TimeSpan closeTimeout,
                                            int retries,
                                            bool sessionDataQueryOmitted,
                                            CancellationToken cancellationToken)
    {
        try
        {
            ICtrIdentityData identityData = CtrLayer.IdentityData;

            switch (Device.Model.Kind)
            {
                case DeviceModelKind.FiorentiniExplorerMini:
                    identityData.Pdr.SetValue(KnownDeviceModels.PdrForFiorentiniExplorerMiniDemo);
                    break;

                case DeviceModelKind.ElgasPicoelcor:
                    identityData.Pdr.SetValue(KnownDeviceModels.PdrForDemo);
                    break;

                default:
                    throw new NotImplementedException("Demo for " + Device.Model.Kind + " not available");
            }

            await Task.Delay(1).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _ = ex;
            await DisconnectAsync(force: true, cancellationToken).ConfigureAwait(false);
            throw;
        }
    }

    public override async Task<TrnTaskOutcome<List<CtrDeviceField>>> ReadAsync(List<CtrDeviceField> attributes, CancellationToken cancellationToken)
    {
        using (var taskRead = new CtrReadTaskFake(CtrLayer, attributes, cancellationToken, Logger))
        {
            var outcome = await taskRead.RunAsync().ConfigureAwait(false);
            return outcome;
        }
    }

    public override async Task<TrnTaskOutcome<List<CtrDeviceField>>> WriteAsync(List<CtrDeviceField> attributes, CancellationToken cancellationToken)
    {
        using (var taskWrite = new CtrWriteTaskFake(CtrLayer, attributes, cancellationToken, Logger))
        {
            var outcome = await taskWrite.RunAsync().ConfigureAwait(false);
            return outcome;
        }
    }

    public override async Task DisconnectAsync(bool force, CancellationToken cancellationToken)
    {
        try
        {
            await PhysicalLayer.DisconnectAsync(force, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            Logger.WriteError(ex);
        }
    }
}
#endif