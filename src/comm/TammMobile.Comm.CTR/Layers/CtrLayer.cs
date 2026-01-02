using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Shared.App.Sac.Communications;
using TammMobile.Core;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Diagnostics;
using Tsm;

namespace TammMobile.Comm.Ctr.Layers;

public interface ICtrLayer : IConnectableLayer<ICtrIdentityData, CtrSettings>
{
    Task ConnectAsync(CancellationToken cancellationToken);

    Task<Result> SendAsync(Tsm.Buffer buf, CancellationToken cancellationToken);

    event EventHandler<DataEventArgs> DataReceived;

    TMSacSerialDevice Device { get; }
}

public class CtrLayer : ConnectableLayer<ICtrIdentityData, CtrSettings>, ICtrLayer
{
    public event EventHandler<DataEventArgs> DataReceived;

    private bool _isConnected = false;

    public TMSacSerialDevice Device { get; private set; }

    public CtrLayer(ICtrIdentityData identityData, CtrSettings settings, IPhysicalLayer physicalLayer, ITrnLogger logger)
        : base(identityData, settings, physicalLayer, logger)
    {
        _ = DataReceived;
    }

    public async Task ConnectAsync(CancellationToken cancellationToken)
    {
        if (_isConnected)
            return;

        using var trace = Logger.WriteTraceMethodExecution(b => b.AddTag(TMLogTag.DeviceCommFlow));

        try
        {
            await CommHelper.ConnectRetryAsync((Func<CancellationToken, Task>)(async ct =>
            {
                await DisconnectAsync(true, ct).ConfigureAwait(false);

                await ConnectCoreAsync(ct).ConfigureAwait(false);
            }),
            Settings.Retries, IdentityData.Model.CommParameters.FirstHdlcConnectionTimeout, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            Logger.WriteError(ex);

            await DisconnectAsync(true, cancellationToken).ConfigureAwait(false);

            throw;
        }
    }

    private void RegenerateDevice()
    {
        Device?.CloseComm();
        Device = null;
        Device = new TMSacSerialDevice(PhysicalLayer, Settings);
    }

    private Task ConnectCoreAsync(CancellationToken cancellationToken)
    {
        try
        {
            RegenerateDevice();

            Device.OpenComm();

            _isConnected = true;

            return Task.CompletedTask;
        }
        catch (Exception ex) when (ex.IsDeviceTimeoutException())
        {
            _isConnected = false;

            throw new DeviceAuthenticationFailException(ex);
        }
        catch (Exception ex)
        {
            _isConnected = false;

            _ = ex;
            throw;
        }
    }

    public Task<Result> SendAsync(Tsm.Buffer buf, CancellationToken cancellationToken)
    {
        return PhysicalLayer.SendAsync(buf, cancellationToken);
    }

    public override Task DisconnectAsync(bool forced, CancellationToken cancellationToken)
    {
        if (forced || !Settings.KeepConnectionOpened)
        {
            using var trace = Logger.WriteTraceMethodExecution(b => b.AddTag(TMLogTag.DeviceCommFlow));

            RegenerateDevice();

            _isConnected = false;
        }

        return Task.CompletedTask;
    }
}