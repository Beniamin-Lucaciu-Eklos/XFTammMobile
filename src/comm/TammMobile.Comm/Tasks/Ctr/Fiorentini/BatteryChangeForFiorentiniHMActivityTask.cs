using System;
using System.Threading.Tasks;
using TammMobile.Comm.Ctr;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Ctr.Methods;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Ctr
{
    public class BatteryChangeForFiorentiniHMActivityTask : DeviceActivityTaskForCtr
    {
        public BatteryChangeForFiorentiniHMActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        IDeviceOperation opeSetStatus = null;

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

                switch (Activity.CurrentSequence.Id)
                {
                    case SequenceModelParam.SEQUENCE_ID_FIORENTINI_HM_COMM_MODULE_BATTERY_CHANGE_START:
                        await PerformFiorentiniHMCommModuleBatteryChangeAsync().ConfigureAwait(false);
                        if (opeSetStatus != null && opeSetStatus.Result != DeviceOperationResult.Successful)
                            throw new InvalidOperationException(opeSetStatus.ResultDescription);
                        break;

                    case SequenceModelParam.SEQUENCE_ID_FIORENTINI_HM_COMM_MODULE_BATTERY_CHANGE_INITIALIZE:
                        await PerformFiorentiniHMCommModuleBatteryChangeInitialize().ConfigureAwait(false);
                        break;

                    default:
                        throw new InvalidOperationException();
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

        private async Task PerformFiorentiniHMCommModuleBatteryChangeAsync()
        {
            CheckDeviceStatusToMaintenanceOperationIfNeeded();
            await PerformOperationAsync(opeSetStatus).ConfigureAwait(false);
        }

        private async Task PerformFiorentiniHMCommModuleBatteryChangeInitialize()
        {
            IDeviceOperation opeChangeBattery = PreparePendingOperation(DeviceOperationKind.BTC_A, true);
            try
            {
                await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);
                if (opeChangeBattery.Result == DeviceOperationResult.Successful)
                {
                    IDeviceOperation opeGetStatus = await PerformReadDeviceStatusOperationAsync(true).ConfigureAwait(false);
                    if (opeGetStatus.Result != DeviceOperationResult.Successful)
                        throw new InvalidOperationException(opeGetStatus.ResultDescription);

                    CheckDeviceStatusToNormalOperationIfNeeded();
                    await PerformOperationAsync(opeSetStatus).ConfigureAwait(false);
                    if (opeSetStatus != null && opeSetStatus.Result != DeviceOperationResult.Successful)
                        throw new InvalidOperationException(opeSetStatus.ResultDescription);
                }
            }
            catch (Exception ex)
            {
                opeChangeBattery.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
            }
        }

        private async Task<IDeviceOperation> PerformReadDeviceStatusOperationAsync(bool useTemporarySequence)
        {
            IDeviceOperation opeGetStatus = null;

            if (useTemporarySequence)
            {
                opeGetStatus = CreateTemporarySequence().Add(DeviceOperationKind.STA_G);

                if (!CanPerform(opeGetStatus.Description, 100))
                {
                    throw new TaskCanceledException();
                }

                await PerformOperationAsync(opeGetStatus).ConfigureAwait(false);
            }
            else
            {
                opeGetStatus = PreparePendingOperation(DeviceOperationKind.STA_G, true);
                if (!CanPerform(opeGetStatus.Description, 100))
                {
                    throw new TaskCanceledException();
                }
                await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);
            }

            return opeGetStatus;
        }

        private void CheckDeviceStatusToMaintenanceOperationIfNeeded()
        {
            
            IDeviceValues valuesForReading = Activity.Device;

            if (!valuesForReading.Status.IsValid || valuesForReading.Status.Value != DeviceStatus.Maintenance)
            {

                if (valuesForReading.Status.Value == DeviceStatus.Normal)
                    opeSetStatus = Activity.CurrentSequence.Add(DeviceOperationKind.SNM_A);
                else if (valuesForReading.Status.Value == DeviceStatus.NotConfigured)
                    opeSetStatus = Activity.CurrentSequence.Add(DeviceOperationKind.SCM_A);
                else
                    throw new InvalidOperationException("Unable to change actual device status");

                Activity.ValuesForWriting.Status.SetValue(DeviceStatus.Maintenance);
            }
        }

        private void CheckDeviceStatusToNormalOperationIfNeeded()
        {
            opeSetStatus = null;
            IDeviceValues valuesForReading = Activity.Device;

            if (!valuesForReading.Status.IsValid || valuesForReading.Status.Value != DeviceStatus.Normal)
            {
                if (valuesForReading.Status.Value == DeviceStatus.NotConfigured)
                    opeSetStatus = Activity.CurrentSequence.Add(DeviceOperationKind.SCN_A);
                else if (valuesForReading.Status.Value == DeviceStatus.Maintenance)
                    opeSetStatus = Activity.CurrentSequence.Add(DeviceOperationKind.SMN_A);
                else
                    throw new InvalidOperationException("Unable to change actual device status");

                Activity.ValuesForWriting.Status.SetValue(DeviceStatus.Normal);
            }
        }

        protected override void PreparePendingOperations()
        {
            //nothing to do here
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }

    }
}
