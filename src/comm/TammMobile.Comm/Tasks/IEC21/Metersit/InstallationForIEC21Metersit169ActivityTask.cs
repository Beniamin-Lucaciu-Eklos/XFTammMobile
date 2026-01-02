using System;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21;
using TammMobile.Comm.IEC21.Attributes.Metersit.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21.Metersit
{
    public class InstallationForIEC21Metersit169ActivityTask : DeviceActivityTaskForIEC21
    {

        public InstallationForIEC21Metersit169ActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity)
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

                await Adapter.ConnectAsync(Adapter.Device.Model.User0Password, Adapter.Device.Model.User0PasswordTypeId,
                                            withAuthentication: true, CancellationToken)
                                .ConfigureAwait(false);

                PreparePendingOperations();

                await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);

                if (Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable)
                {
                    if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                        throw new TaskCanceledException();

                    await PerformChangeDeviceStatusOperationAsync().ConfigureAwait(false);
                }

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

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
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            ITMDevice device = Activity.Device;

            PreparePendingOperation(DeviceOperationKind.PDR_S, valuesForWriting.SupplyPointCode.Value != device.SupplyPointCode.Value);

            IDeviceOperation opeDst = PreparePendingOperation(DeviceOperationKind.DST_S, true);
            if (opeDst != null)
                opeDst.IsCritical = false;

            valuesForWriting.LocalDateTime.SetValue(DateTime.Now);
            PreparePendingOperation(DeviceOperationKind.CLO_S, true);
            PreparePendingOperation(DeviceOperationKind.CHP_S, true);

            //Tutto ciò che è orario va messo dopo la set del clock sennò li calcola male il device

            PreparePendingOperation(DeviceOperationKind.PS1_S, valuesForWriting.AwakeningTime1.Value.TryPackTimeHHmm() != device.AwakeningTime1.Value.TryPackTimeHHmm()
                        || valuesForWriting.AwakeningTime2.Value.TryPackTimeHHmm() != device.AwakeningTime2.Value.TryPackTimeHHmm()
                        || valuesForWriting.AwakeningTime3.Value.TryPackTimeHHmm() != device.AwakeningTime3.Value.TryPackTimeHHmm()
                        || valuesForWriting.AwakeningTime4.Value.TryPackTimeHHmm() != device.AwakeningTime4.Value.TryPackTimeHHmm()
                        || valuesForWriting.PM1RandomAwakeningTime.Value.TryPackTimeHHmm() != device.PM1RandomAwakeningTime.Value.TryPackTimeHHmm());

        }

        private async Task PerformChangeDeviceStatusOperationAsync()
        {
            IDeviceOperation opeSetStatus = Activity.CurrentSequence.Add(DeviceOperationKind.SCN_A);

            if (!CanPerform(opeSetStatus.Description, 100))
                throw new TaskCanceledException();

            if (Activity.Device.Status.Value != DeviceStatus.Normal)
            {
                Activity.ValuesForWriting.Status.SetValue(DeviceStatus.Normal);
                IEC21MetersitDeviceStatusAttribute methDeviceStatus = new IEC21MetersitDeviceStatusAttribute(Activity.Device);
                await PerformOperationAsync(opeSetStatus, methDeviceStatus).ConfigureAwait(false);
            }
            else
            {
                opeSetStatus.SetResultAsSkipped();
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
