using System;
using System.Threading.Tasks;
using TammMobile.Comm.Ctr;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Ctr
{
    public class CommunicationManagementForCtrActivityTask : DeviceActivityTaskForCtr
    {
        public CommunicationManagementForCtrActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();

                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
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

            PreparePendingOperation(DeviceOperationKind.CAL_S, valuesForWriting.IsSacCommunicationEnabled.Value != device.IsSacCommunicationEnabled.Value
                                                                 || valuesForWriting.AwakeningTime1.Value.TryPackTimeHHmm() != device.AwakeningTime1.Value.TryPackTimeHHmm()
                                                                 || valuesForWriting.AwakeningTime2.Value.TryPackTimeHHmm() != device.AwakeningTime2.Value.TryPackTimeHHmm()
                                                                 || valuesForWriting.AwakeningTime3.Value.TryPackTimeHHmm() != device.AwakeningTime3.Value.TryPackTimeHHmm()
                                                                 || valuesForWriting.AwakeningTime4.Value.TryPackTimeHHmm() != device.AwakeningTime4.Value.TryPackTimeHHmm());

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
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
