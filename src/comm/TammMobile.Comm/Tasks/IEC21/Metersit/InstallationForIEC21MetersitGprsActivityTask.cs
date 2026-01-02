using System;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21;
using TammMobile.Comm.IEC21.Attributes.Metersit.General;
using TammMobile.Comm.IEC21.Methods;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21.Metersit
{
    public class InstallationForIEC21MetersitGprsActivityTask : DeviceActivityTaskForIEC21
    {
        public const int MajorMetersitFirmwareVersion191 = 191;

        public InstallationForIEC21MetersitGprsActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity)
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

                bool sacCommunicationEnabled = false;

                if (Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable)
                {
                    if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                        throw new TaskCanceledException();
                   
                    IDeviceOperation opeSetStatus = await PerformChangeDeviceStatusOperationAsync().ConfigureAwait(false);
                    sacCommunicationEnabled = opeSetStatus.Result == DeviceOperationResult.Successful;
                }

                if (sacCommunicationEnabled)
                {
                    await PerformSacCommunicationEnabledOperationAsync().ConfigureAwait(false);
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

            IDeviceOperation opeCas = PreparePendingOperation(DeviceOperationKind.CAS_S, true);
            if (opeCas != null)
                opeCas.IsCritical = false;



            PreparePendingOperation(DeviceOperationKind.APN_S, true);
            PreparePendingOperation(DeviceOperationKind.PPP_S, true);

            PreparePendingOperation(DeviceOperationKind.SAC_S, true);
            PreparePendingOperation(DeviceOperationKind.PIN_S, true);
            PreparePendingOperation(DeviceOperationKind.APG_A, true);

            PreparePendingOperation(DeviceOperationKind.CAL_S,
                (valuesForWriting.AwakeningTime1.Value.TryPackTimeHHmm() != device.AwakeningTime1.Value.TryPackTimeHHmm() ||
                valuesForWriting.AwakeningTime2.Value.TryPackTimeHHmm() != device.AwakeningTime2.Value.TryPackTimeHHmm() ||
                valuesForWriting.AwakeningTime3.Value.TryPackTimeHHmm() != device.AwakeningTime3.Value.TryPackTimeHHmm() ||
                valuesForWriting.AwakeningTime4.Value.TryPackTimeHHmm() != device.AwakeningTime4.Value.TryPackTimeHHmm()) ||
                valuesForWriting.WakeUpDurationMinutes.Value != device.WakeUpDurationMinutes.Value);


        }

        private async Task<IDeviceOperation> PerformChangeDeviceStatusOperationAsync()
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
            return opeSetStatus;
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }


        private async Task PerformSacCommunicationEnabledOperationAsync()
        {
            IDeviceOperation opeCas = Activity.CurrentSequence.Add(DeviceOperationKind.CAS_G);

            if (!Activity.Device.IsSacCommunicationEnabled.Value)
            {
                Activity.ValuesForWriting.IsSacCommunicationEnabled.SetValue(true);
                IEC21MetersitAutoConnectModeAttribute methSacComm = new IEC21MetersitAutoConnectModeAttribute(Activity.Device);
                await PerformOperationAsync(opeCas, methSacComm).ConfigureAwait(false);
            }
            else
            {
                opeCas.SetResultAsSkipped();
            }
        }
    }
}
