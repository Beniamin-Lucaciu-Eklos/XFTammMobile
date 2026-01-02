using System;
using System.Threading.Tasks;
using TammMobile.Comm.Ctr;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Ctr
{
    public class VolumesAlignmentForMeterItaliaEcor4ActivityTask : DeviceActivityTaskForCtr
    {
        public VolumesAlignmentForMeterItaliaEcor4ActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();
                IDeviceValues valuesForWriting = Activity.ValuesForWriting;
                ITMDevice device = Activity.Device;

                if (valuesForWriting.VM.IsValid && device.VM.Value != valuesForWriting.VM.Value
                    || valuesForWriting.VB.IsValid && device.VB.Value != valuesForWriting.VB.Value)
                {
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

                    if (!CanPerform(ClientResources.GetLocalizedDBDescription(DeviceOperationKind.TVM_S), 20))
                        throw new TaskCanceledException();

                    IDeviceSequence sequence = CreateTemporarySequence();

                    IDeviceOperation ope = sequence.Add(DeviceOperationKind.E41_A);
                    if (!CanPerform(ope.Description, 30))
                    {
                        throw new TaskCanceledException();
                    }
                    await PerformOperationAsync(ope).ConfigureAwait(false);

                    if (!CanPerform(ope.Description, 50))
                        throw new TaskCanceledException();


                    if (valuesForWriting.VM.IsValid)
                    {
                        await WaitWithProgressAsync(10, ClientResources.GetLocalizedDBDescription(DeviceOperationKind.TVM_S)).ConfigureAwait(false);
                        PreparePendingOperation(DeviceOperationKind.TVM_S, device.VM.Value != valuesForWriting.VM.Value);
                    }
                    if (valuesForWriting.VB.IsValid)
                    {
                        await WaitWithProgressAsync(10, ClientResources.GetLocalizedDBDescription(DeviceOperationKind.TVB_S)).ConfigureAwait(false);
                        PreparePendingOperation(DeviceOperationKind.TVB_S, device.VB.Value != valuesForWriting.VB.Value);
                    }
                    await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);

                    IDeviceOperation ope1 = sequence.Add(DeviceOperationKind.E42_A);
                    await PerformOperationAsync(ope1).ConfigureAwait(false);

                    await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);
                }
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

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }

    }
}
