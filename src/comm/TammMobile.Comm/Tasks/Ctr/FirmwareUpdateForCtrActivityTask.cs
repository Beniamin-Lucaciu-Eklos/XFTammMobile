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
    public class FirmwareUpdateForCtrActivityTask : DeviceActivityTaskForCtr
    {
        private IDeviceOperation _opeFW;

        public FirmwareUpdateForCtrActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity)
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

                await PerformReadClockOperationAsync().ConfigureAwait(false);
                PreparePendingOperations();

                await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                if (Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable)
                {
                    _opeFW.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));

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

                    await PerformReadDeviceStatusOperationAsync().ConfigureAwait(false);
                    await PerformChangeDeviceStatusOperationAsync().ConfigureAwait(false);

                    await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);
                }

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(ex);
            }
        }

        private async Task PerformReadClockOperationAsync()
        {
            IDeviceOperation opeClock = CreateTemporarySequence().Add(DeviceOperationKind.CLO_G);
            await PerformOperationAsync(opeClock).ConfigureAwait(false);
        }

        protected override void PreparePendingOperations()
        {
            _opeFW = PreparePendingOperation(DeviceOperationKind.FBT_T, true);
            _opeFW.IsMandatory = true;
        }

        private async Task PerformReadDeviceStatusOperationAsync()
        {
            IDeviceOperation opeStatus = CreateTemporarySequence().Add(DeviceOperationKind.STA_G);
            await PerformOperationAsync(opeStatus).ConfigureAwait(false);
        }

        private async Task PerformChangeDeviceStatusOperationAsync()
        {
            ITMDevice device = Activity.Device;
            if (device.Status.Value != DeviceStatus.Normal)
            {
                IDeviceValues valuesForWriting = Activity.ValuesForWriting;
                valuesForWriting.Status.SetValue(DeviceStatus.Normal);
                IDeviceOperation opeSetStatus = CreateTemporarySequence().Add(DeviceOperationKind.SMN_A);
                await PerformOperationAsync(opeSetStatus).ConfigureAwait(false);
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
