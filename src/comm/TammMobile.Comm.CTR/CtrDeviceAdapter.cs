using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Tsm.Comm;

namespace TammMobile.Comm.Ctr;

public class CtrDeviceAdapter : DeviceAdapter<ICtrIdentityData, CtrDeviceField, CtrSettings>
{
    public CtrDeviceAdapter(ITMDevice device, ITMContext context)
        : base(device, context)
    {
        Initialize();
    }

    protected virtual void Initialize()
    {
        var identityData = new CtrIdentityData(Device);

        InitializeWdbManager();

        CtrLayer = new CtrLayer(identityData, Settings, PhysicalLayer, Logger);
    }

    private void InitializeWdbManager()
    {
        var sacRedis = Context.Application.SacRedis;
        sacRedis.WdbManager.SetDevice(() => Device, Context.Application.FileStorageOptions);
    }

    public override void SetDevice(ITMDevice device)
    {
        base.SetDevice(device);

        InitializeWdbManager();
    }

    public virtual async Task ConnectAsync(DeviceAssociationKind associationKind,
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
            PrepareLayersSettings(associationKind, Device.Keys.KeyC, Device.Keys.KeyGarante, Device.Keys.User0Password, baudRate, stopBits, PhysicalConnectionSettings.DefaultHardFlowControlMode, openTimeout, responseTimeout, closeTimeout, retries, false);

            cancellationToken.ThrowIfCancellationRequested();

            await PhysicalLayer.ConnectAsync(cancellationToken).ConfigureAwait(false);

            cancellationToken.ThrowIfCancellationRequested();

            await CtrLayer.ConnectAsync(cancellationToken).ConfigureAwait(false);

            Logger.WriteTrace(b => b.Add($"Connecting with {associationKind} profile").AddTag(TMLogTag.DeviceCommFlow));
        }
        catch (Exception ex)
        {
            _ = ex;
            await DisconnectAsync(force: true, cancellationToken).ConfigureAwait(false);
            throw;
        }
    }

    private void PrepareLayersSettings(DeviceAssociationKind associationKind,
                                        string keyC,
                                        string keyGarante,
                                        string password,
                                        uint baudRate,
                                        StopBits stopBits,
                                        bool hardFlowControlMode,
                                        TimeSpan openTimeout,
                                        TimeSpan responseTimeout,
                                        TimeSpan closeTimeout,
                                        int retries,
                                        bool sessionDataQueryOmitted)
    {
        PhysicalLayer.Settings.Initialize(AppOptions.SerializedCommDevice, Device.Model, baudRate);

        PhysicalLayer.Settings.StopBits = stopBits;
        PhysicalLayer.Settings.HardFlowControlMode = hardFlowControlMode;

        Settings.KeyC = keyC;
        Settings.KeyGarante = keyGarante;
        Settings.Password = password;

        Settings.OpenTimeout = openTimeout;
        Settings.ResponseTimeout = responseTimeout;
        Settings.CloseTimeout = closeTimeout;
        Settings.Retries = retries;
        Settings.SessionDataQueryOmitted = sessionDataQueryOmitted;
    }

    public override async Task<TrnTaskOutcome<List<CtrDeviceField>>> ReadAsync(List<CtrDeviceField> attributes, CancellationToken cancellationToken)
    {
        using (var taskRead = new CtrReadTask(CtrLayer, attributes, cancellationToken, Logger))
        {
            var outcome = await taskRead.RunAsync().ConfigureAwait(false);
            return outcome;
        }
    }

    public override async Task<TrnTaskOutcome<List<CtrDeviceField>>> WriteAsync(List<CtrDeviceField> attributes, CancellationToken cancellationToken)
    {
        using (var taskWrite = new CtrWriteTask(CtrLayer, attributes, cancellationToken, Logger))
        {
            var outcome = await taskWrite.RunAsync().ConfigureAwait(false);
            return outcome;
        }
    }

    public override async Task DisconnectAsync(bool force, CancellationToken cancellationToken)
    {
        try
        {
            await CtrLayer.DisconnectAsync(force, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            Logger.WriteError(ex);
        }

        try
        {
            await PhysicalLayer.DisconnectAsync(force, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            Logger.WriteError(ex);
        }
    }

    public override string GetDetailedOutcomeDescription(IDeviceOperation deviceOperation, CtrDeviceField taskProperty, IDeviceValues values)
    {
        string detailedDescription = null;
        return detailedDescription;
    }

    public override TammMobileDeviceProtocolKind Protocol { get { return TammMobileDeviceProtocolKind.Ctr; } }

    public ICtrLayer CtrLayer { get; private set; }

    protected override async ValueTask DisposeCoreAsync()
    {
        try
        {
            var sacRedis = Context.Application.SacRedis;
            sacRedis.WdbManager.ResetDevice();
        }
        catch (Exception ex)
        {
            Logger.WriteError(ex);
        }
        finally
        {
            await base.DisposeCoreAsync().ConfigureAwait(false);
        }
    }
}