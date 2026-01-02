using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Device;

public class DeviceCommContext : IDeviceCommContext
{
    private readonly ITrnDILazy<IPhysicalLayer> _physicalLayer;
    private readonly CommDeviceAliveKeeperEx _keeper;
    private readonly ITrnLogger _logger;
    private readonly IServiceProvider _serviceProvider;

    public DeviceCommContext(ITrnDILazy<IPhysicalLayer> physicalLayer, ITrnLogger logger, IServiceProvider serviceProvider)
    {
        _physicalLayer = physicalLayer;
        Communicator = new DeviceCommunicatorEx(this, logger);
        _keeper = new CommDeviceAliveKeeperEx(logger);
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    public Task ForgetAdaptersAndProxiesAsync()
    {
        _logger.WriteTrace(nameof(ForgetAdaptersAndProxiesAsync), TMLogTag.DeviceActivity);
        return DisposeAdapterAndServiceAsync();
    }

    public async Task UseDeviceAsync(ITMDevice device)
    {
        _logger.WriteTrace(b => b.Add(nameof(UseDeviceAsync), device.Model.Kind)
                                            .AddIf(() => nameof(device.SerialNumber), device.SerialNumber.Value)
                                            .AddTag(TMLogTag.DeviceActivity));

        if (device.Model.Kind != Adapter?.Device?.Model?.Kind)
        {
            await ForgetAdaptersAndProxiesAsync().ConfigureAwait(false);
            Adapter = _serviceProvider.GetRequiredService<IDeviceAdapterFactory>().Create(device);
        }
        else
        {
            Adapter.SetDevice(device);
        }
    }

    public async Task StartOrResumeBackgroundWorksAsync()
    {
        if (Adapter?.Device?.Model?.Supports(TammDeviceFieldModelParam.KEEP_COMMUNICATION_ALIVE) ?? false)
        {
            _logger.WriteTrace(nameof(StartOrResumeBackgroundWorksAsync), TMLogTag.DeviceActivity);

            await _keeper.StartOrResumeJobAsync(Adapter, Communicator).ConfigureAwait(false);
        }
    }

    public async Task PauseBackgroundWorksAsync(TimeSpan? timeout, IDeviceActivityPerformer activityPerformer)
    {
        if (Adapter?.Device?.Model?.Supports(TammDeviceFieldModelParam.KEEP_COMMUNICATION_ALIVE) ?? false)
        {
            _logger.WriteTrace(nameof(PauseBackgroundWorksAsync), TMLogTag.DeviceActivity);

            await _keeper.PauseJobAsync().ConfigureAwait(false);
        }
    }

    public async Task StopBackgroundWorksAsync()
    {
        if (Adapter?.Device?.Model?.Supports(TammDeviceFieldModelParam.KEEP_COMMUNICATION_ALIVE) ?? false)
        {
            _logger.WriteTrace(nameof(StopBackgroundWorksAsync), TMLogTag.DeviceActivity);

            await _keeper.DeleteJobAsync().ConfigureAwait(false);
        }
    }

    private async Task DisposeAdapterAndServiceAsync()
    {
        try
        {
            // once shut down, the scheduler cannot be restarted
            await _keeper.ShutDownSchedulerAsync().ConfigureAwait(false);

            if (Adapter is not null)
                await Adapter.DisposeAsync().ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.WriteError(ex);
        }
        finally
        {
            Adapter = null;
        }
    }

    public IPhysicalLayer PhysicalLayer => _physicalLayer.Value;

    public IDeviceCommunicator Communicator { get; }

    public IDeviceAdapter Adapter { get; private set; }
}
