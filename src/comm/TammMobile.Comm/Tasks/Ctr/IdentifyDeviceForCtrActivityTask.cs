using Microsoft.Extensions.DependencyInjection;
using SACObjects.Communications;
using SACObjects.Communications.Strategies;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Ctr;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Ctr.Maps;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Ctr;

public class IdentifyDeviceForCtrActivityTask : DeviceActivityTaskForCtr
{
    public IdentifyDeviceForCtrActivityTask(CtrDeviceAdapter adapter)
        : base(adapter, null)
    {
    }

    protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
    {
        try
        {
            if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                throw new TaskCanceledException();

            await IdentifyDeviceAsync(CancellationToken).ConfigureAwait(false);

            return new TrnTaskOutcome<Exception>(null);
        }
        catch (Exception ex)
        {
            Logger.WriteError(ex);
            await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
            return new TrnTaskOutcome<Exception>(ex);
        }
    }

    protected override void PreparePendingOperations()
    {
        //nothing to do here
    }

    private async Task IdentifyDeviceAsync(CancellationToken cancellationToken)
    {
        ICtrIdentityData identityData = Adapter.CtrLayer.IdentityData;
        try
        {
            if (Adapter.Device.Model.CommParameters.BaudRates.Any(x => x == Adapter.Device.CommSessionData.CurrentBaudRate))
            {
                await PerformIdentificationByBaudRateAsync(identityData, Adapter.Device.CommSessionData.CurrentBaudRate, cancellationToken).ConfigureAwait(false);
                return;
            }
            else
            {
                foreach (uint baudRate in Adapter.Device.Model.CommParameters.BaudRates)
                {
                    try
                    {
                        await PerformIdentificationByBaudRateAsync(identityData, baudRate, cancellationToken).ConfigureAwait(false);
                        Adapter.Device.CommSessionData.CurrentBaudRate = baudRate;
                        return;
                    }
                    catch (Exception ex)
                    {
                        _ = ex;
                        continue;
                    }
                }

                if (MultipleBaudRate())
                {
                    throw new NoDeviceDetectedOrBaudRateException();
                }
                else
                {
                    throw new NoDeviceDetectedException();
                }
            }
        }
        catch (Exception ex)
        {
            await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);

            identityData.IsIdentified = false;

            Logger.WriteError(ex);

            throw;
        }
    }

    private async Task PerformIdentificationByBaudRateAsync(ICtrIdentityData identityData, uint baudRate, CancellationToken cancellationToken)
    {
        try
        {
            const string SacUndefinedPdr = "Undefined";

            identityData.IsIdentified = false;

            await Adapter.ConnectAsync(DeviceAssociationKind.Public,
                                        baudRate,
                                        CtrSettings.DefaultStopBits,
                                        CtrSettings.DefaultOpenTimeout,
                                        CtrSettings.DefaultResponseTimeout,
                                        CtrSettings.DefaultCloseTimeout,
                                        CtrSettings.DefaultRetries,
                                        false,
                                        cancellationToken)
                            .ConfigureAwait(false);

            ICtrBaseStrategy strategy = Adapter.CtrLayer.GetStrategy();

            var infoSourceEx = Adapter.Services.GetRequiredService<ITMPdrInfoSourceEx>();

            infoSourceEx.LoadAnagrafica(strategy.Protocol.Anagrafica);

            MeterCommunicationResult meterCommunicationResult = strategy.Protocol.Identification(out IdentifyData identifData);

            if (meterCommunicationResult == MeterCommunicationResult.NOK_HostNotResponding)
            {
                if (MultipleBaudRate())
                {
                    throw new NoDeviceDetectedOrBaudRateException();
                }
                else
                {
                    throw new NoDeviceDetectedException();
                }
            }

            if (identifData.idtlt == SacUndefinedPdr)
            {
                Adapter.Device.SupplyPointCode.Value = null;
            }
            else
            {
                Adapter.Device.SupplyPointCode.Value = identifData.idtlt;
            }

            List<CtrDeviceField> attributesToRead = new List<CtrDeviceField>();

            if (identityData.IsMeterInfoSupported)
                attributesToRead.Add(identityData.MeterInfo);

            await Adapter.ReadAsync(attributesToRead, cancellationToken).ConfigureAwait(false);

            foreach (var attribute in attributesToRead)
            {
                if (attribute.ValueException is not null)
                    throw attribute.ValueException;

                attribute.AcknowledgeReading(Adapter.Device, null);
            }

            Adapter.Device.Model.Attach(CtrOperationMapResolver.DoIt(Adapter.Device.Model.Kind, Adapter.Device.Model.ModelVersion));

            identityData.IsIdentified = true;

            await Adapter.DisconnectAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _ = ex;
            throw;
        }
    }

    private bool MultipleBaudRate()
    {
        return Adapter.Device.Model.CommParameters.BaudRates.Count() > 1;
    }


    protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
}