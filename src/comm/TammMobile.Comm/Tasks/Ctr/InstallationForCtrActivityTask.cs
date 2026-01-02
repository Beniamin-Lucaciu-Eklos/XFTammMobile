using System;
using System.Threading.Tasks;
using TammMobile.Comm.Ctr;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Ctr.Methods;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Ctr;

public class InstallationForCtrActivityTask : DeviceActivityTaskForCtr
{
    public InstallationForCtrActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity)
        : base(adapter, activity)
    {
    }

    protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
    {
        try
        {
            Activity.CurrentSequence.RemoveAll();

            if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                throw new TaskCanceledException();

            await Adapter.ConnectAsync(DeviceAssociationKind.Public,
                                        Adapter.Device.CommSessionData.CurrentBaudRate,
                                        CtrSettings.DefaultStopBits,
                                        CtrSettings.DefaultOpenTimeout,
                                        CtrSettings.DefaultResponseTimeout,
                                        CtrSettings.DefaultCloseTimeout,
                                        CtrSettings.DefaultRetries,
                                        false,
                                        CancellationToken)
                            .ConfigureAwait(false);

            PreparePendingOperations();

            await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);

            if (Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable)
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                await PerformChangeDeviceStatusToNormalOperationAsync().ConfigureAwait(false);
            }

            await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

            return new TrnTaskOutcome<Exception>(null);
        }
        catch (Exception ex)
        {
            Logger.WriteError(ex);
            try
            {
                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
            }
            catch
            {
                //intentionally empty
            }
            return new TrnTaskOutcome<Exception>(ex);
        }
    }

    protected override void PreparePendingOperations()
    {
        IDeviceValues valuesForWriting = Activity.ValuesForWriting;
        ITMDevice device = Activity.Device;

        PreparePendingOperation(DeviceOperationKind.PDR_S, valuesForWriting.SupplyPointCode.Value != device.SupplyPointCode.Value);

        if (valuesForWriting.AssociatedMeterSerialNumber.IsValid)
            PreparePendingOperation(DeviceOperationKind.SRC_S, valuesForWriting.AssociatedMeterSerialNumber.Value != device.AssociatedMeterSerialNumber.Value
                                    || valuesForWriting.AssociatedMeterSize.Value != device.AssociatedMeterSize.Value);

        PreparePendingOperation(DeviceOperationKind.PIV_S, valuesForWriting.PulseWeightVM.Value != device.PulseWeightVM.Value);

        PreparePendingOperation(DeviceOperationKind.DIS_S, valuesForWriting.Disco.Value != device.Disco.Value);
        PreparePendingOperation(DeviceOperationKind.DST_S, true);

        PreparePendingOperation(DeviceOperationKind.GAS_S, valuesForWriting.StartOfConventionalGasDay.Value.TryPackTimeHHmm() != device.StartOfConventionalGasDay.Value.TryPackTimeHHmm());

        valuesForWriting.IsSacCommunicationEnabled.SetValue(true);
        PreparePendingOperation(DeviceOperationKind.CAL_S, true);

        if (Activity.Device.Model.Supports(TammDeviceFieldModelParam.SIM_ON_CHIP))
        {
            if (!valuesForWriting.IsSimOnChip.Value)
            {
                bool IsICCID2Needed = (valuesForWriting.ICCIDExternalSim.IsValid && valuesForWriting.ICCIDExternalSim.Value != device.ICCIDExternalSim.Value);
                PreparePendingOperation(DeviceOperationKind.ICC_S, IsICCID2Needed);

                PreparePendingOperation(DeviceOperationKind.TEL_S, valuesForWriting.SimTelephoneNumber.IsValid && valuesForWriting.SimTelephoneNumber.Value != device.SimTelephoneNumber2.Value);

                PreparePendingOperation(DeviceOperationKind.PIN_S, valuesForWriting.SimPin.Value != device.SimPin2.Value);

                PreparePendingOperation(DeviceOperationKind.APN_S, valuesForWriting.Apn.Value != device.Apn2.Value
                                                                    || valuesForWriting.Username.Value != device.Username2.Value
                                                                    || valuesForWriting.Password.Value != device.Password2.Value);
            }
            else
            {
                bool IsICCNeeded = valuesForWriting.IsSimOnChip.IsValid && valuesForWriting.IsSimOnChip.Value != device.IsSimOnChip.Value;
                PreparePendingOperation(DeviceOperationKind.ICC_S, IsICCNeeded);

                PreparePendingOperation(DeviceOperationKind.TEL_S, valuesForWriting.SimTelephoneNumber.IsValid && valuesForWriting.SimTelephoneNumber.Value != device.SimTelephoneNumber.Value);

                PreparePendingOperation(DeviceOperationKind.PIN_S, valuesForWriting.SimPin.Value != device.SimPin.Value);

                PreparePendingOperation(DeviceOperationKind.APN_S, valuesForWriting.Apn.Value != device.Apn.Value
                                                                    || valuesForWriting.Username.Value != device.Username.Value
                                                                    || valuesForWriting.Password.Value != device.Password.Value);
            }
        }
        else
        {
            PreparePendingOperation(DeviceOperationKind.TEL_S, valuesForWriting.SimTelephoneNumber.IsValid && valuesForWriting.SimTelephoneNumber.Value != device.SimTelephoneNumber.Value);

            PreparePendingOperation(DeviceOperationKind.PIN_S, valuesForWriting.SimPin.Value != device.SimPin.Value);

            PreparePendingOperation(DeviceOperationKind.APN_S, valuesForWriting.Apn.Value != device.Apn.Value
                                                                || valuesForWriting.Username.Value != device.Username.Value
                                                                || valuesForWriting.Password.Value != device.Password.Value);
        }
        PreparePendingOperation(DeviceOperationKind.RCR_S, valuesForWriting.Client1.Value != device.Client1.Value
                                                            || valuesForWriting.Client2.Value != device.Client2.Value);

        PreparePendingOperation(DeviceOperationKind.RSD_A, true);
        PreparePendingOperation(DeviceOperationKind.CLO_A, true);

        PreparePendingOperation(DeviceOperationKind.DAN_S, valuesForWriting.CO2CTR.Value != device.CO2CTR.Value
                                                          || valuesForWriting.H2CTR.Value != device.H2CTR.Value
                                                          || valuesForWriting.PCSCTR.Value != device.PCSCTR.Value
                                                          || valuesForWriting.DGasCTR.Value != device.DGasCTR.Value);
    }

    private async Task PerformChangeDeviceStatusToNormalOperationAsync()
    {
        IDeviceOperation opeSetStatus = Activity.CurrentSequence.Add(DeviceOperationKind.CST_A);

        if (!CanPerform(opeSetStatus.Description))
            throw new TaskCanceledException();

        if (Activity.Device.Status.Value != DeviceStatus.Normal)
        {
            Activity.ValuesForWriting.Status.SetValue(DeviceStatus.Normal);
            DeviceStatusMethod methDeviceStatus = new DeviceStatusMethod(Adapter.Device);

            await PerformOperationAsync(opeSetStatus, methDeviceStatus).ConfigureAwait(false);

        }
        else
        {
            opeSetStatus.SetResultAsSkipped();
        }
    }

    protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
}

