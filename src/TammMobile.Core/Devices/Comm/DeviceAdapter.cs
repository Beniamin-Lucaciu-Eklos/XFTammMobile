using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.App;
using TammMobile.Core.Comm;
using TammMobile.Core.IO;
using TammMobile.Core.SoftwareOptions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Mobile.Core.Users;

namespace TammMobile.Core.Devices.Comm;

public interface IDeviceAdapter : ICommAdapter
{
    TammMobileDeviceProtocolKind Protocol { get; }

    ITMDevice Device { get; }

    void SetDevice(ITMDevice device);

    void UpdateSerializedCommDevice(string serializedCommDevice);

    ITMAppOptionsService AppOptions { get; }

    ITMFileStorageOptionsService FileStorageOptions { get; }

    ITMSoftwareOptionsService SoftwareOptions { get; }

    ITMPlatformService PlatformService { get; }

    ITrnMobileUser User { get; }

    ITrnLogger Logger { get; }

    IServiceProvider Services { get; }
}

public interface IDeviceAdapter<TDeviceIdentityData, TField, TSettings> : IDeviceAdapter
    where TDeviceIdentityData : IDeviceIdentityData
    where TField : ITMDeviceField
    where TSettings : ICommLayerSettings
{
    Task<TrnTaskOutcome<List<TField>>> ReadAsync(List<TField> attributes, CancellationToken cancellationToken);

    Task<TrnTaskOutcome<List<TField>>> WriteAsync(List<TField> attributes, CancellationToken cancellationToken);

    string GetDetailedOutcomeDescription(IDeviceOperation deviceOperation, TField taskProperty, IDeviceValues values);

    TSettings Settings { get; }
}

public abstract class DeviceAdapter<TDeviceIdentityData, TField, TSettings> : IDeviceAdapter<TDeviceIdentityData, TField, TSettings>
    where TDeviceIdentityData : IDeviceIdentityData
    where TField : ITMDeviceField
    where TSettings : ICommLayerSettings, new()
{
    protected ITMContext Context { get; }

    protected DeviceAdapter(ITMDevice device, ITMContext context)
    {
        Device = device;
        Context = context;
        Settings = new TSettings();
    }

    public ITMAppOptionsService AppOptions => Context.Application.Options;

    public ITMFileStorageOptionsService FileStorageOptions => Context.Application.FileStorageOptions;

    public ITMSoftwareOptionsService SoftwareOptions => Context.Application.SoftwareOptions;

    public ITMPlatformService PlatformService => Context.Application.PlatformService;

    public ITrnMobileUser User => Context.User;

    public ITrnLogger Logger => Context.Logger;

    public IPhysicalLayer PhysicalLayer => Context.Comm.PhysicalLayer;

    public TSettings Settings { get; }

    public IServiceProvider Services => Context.Services;

    public abstract TammMobileDeviceProtocolKind Protocol { get; }

    public ITMDevice Device { get; private set; }

    public virtual void SetDevice(ITMDevice device)
    {
        Device = device ?? throw new ArgumentNullException(nameof(device));
    }

    public void UpdateSerializedCommDevice(string serializedCommDevice) => PhysicalLayer.Settings.SerializedCommDevice = serializedCommDevice;

    public abstract Task<TrnTaskOutcome<List<TField>>> ReadAsync(List<TField> attributes, CancellationToken cancellationToken);

    public abstract Task<TrnTaskOutcome<List<TField>>> WriteAsync(List<TField> attributes, CancellationToken cancellationToken);

    public Task DisconnectAsync(CancellationToken cancellationToken)
    {
        return DisconnectAsync(false, cancellationToken);
    }

    public abstract Task DisconnectAsync(bool force, CancellationToken cancellationToken);

    public abstract string GetDetailedOutcomeDescription(IDeviceOperation deviceOperation, TField taskProperty, IDeviceValues values);

    public async ValueTask DisposeAsync()
    {
        try
        {
            await DisposeCoreAsync().ConfigureAwait(false);

#pragma warning disable CA1816 // Dispose methods should call SuppressFinalize
            GC.SuppressFinalize(this);
#pragma warning restore CA1816 // Dispose methods should call SuppressFinalize
        }
        catch
        {
            //nothing to do here
        }
    }

    protected virtual async ValueTask DisposeCoreAsync()
    {
        try
        {
            using (var cts = new CancellationTokenSource(Settings.CloseTimeout))
            {
                await DisconnectAsync(force: true, cts.Token).ConfigureAwait(false);
            }
        }
        catch (Exception ex)
        {
            Logger.WriteError(ex);
        }
    }
}