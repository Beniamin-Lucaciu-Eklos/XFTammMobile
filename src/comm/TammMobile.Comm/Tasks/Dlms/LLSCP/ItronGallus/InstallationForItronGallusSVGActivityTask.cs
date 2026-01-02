using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Methods.UniTS.General;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP.ItronGallus
{
    public class InstallationForItronGallusSVGActivityTask : DeviceActivityTaskForDlms
    {
        private bool _itronR2;

        public InstallationForItronGallusSVGActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();
                _itronR2 = Activity.Adapter.Device.Model.ModelVersion == DeviceModelVersionKind.ItronGallusSVGR2;
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                await Adapter.ConnectAsync(Adapter.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(), CancellationToken)
                    .ConfigureAwait(false);

                PrepareDeviceStatusIndependentPendingOperations();
                PrepareClockOperation();
                await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);

                await PerformHiddenOperationAsync().ConfigureAwait(false);

                bool areDeviceStatusDependentOperationsToBePerformed = false;
                if (Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable)
                {
                    if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                        throw new TaskCanceledException();

                    IDeviceOperation opeSetStatus = await PerformChangeDeviceStatusOperation().ConfigureAwait(false);
                    areDeviceStatusDependentOperationsToBePerformed = opeSetStatus.Result != DeviceOperationResult.Unsuccessful;
                }

                if (areDeviceStatusDependentOperationsToBePerformed)
                {
                    PrepareDeviceStatusDependentPendingOperations();
                    await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);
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

        private async Task PerformHiddenOperationAsync()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            ITMDevice device = Activity.Device;

            if ((valuesForWriting.DaylightSavingsEnabled.Value != device.DaylightSavingsEnabled.Value
                    || valuesForWriting.TimeZone.Value != device.TimeZone.Value)
                && valuesForWriting.TimeZone.Value is not null && valuesForWriting.TimeZone.Value.SupportsDLSBeginEndSettings())
            {
                //Da accesso negato ma sembra funzinare, bug Itron: non lo visualizziamo a video
                IDeviceOperation opeDSS = CreateTemporarySequence().Add(DeviceOperationKind.DSS_S);
                if (opeDSS is not null)
                {
                    opeDSS.IsCritical = false;
                    await PerformOperationAsync(opeDSS).ConfigureAwait(false);
                }
            }
        }

        private void PrepareDeviceStatusDependentPendingOperations()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            ITMDevice device = Activity.Device;

            valuesForWriting.IsSacCommunicationEnabled.SetValue(true);
            IDeviceOperation opeSacComm = PreparePendingOperation(DeviceOperationKind.CAS_S, true);

            bool wakeUpNeeded = valuesForWriting.AwakeningTime1.Value.TryPackTimeHHmm() != device.AwakeningTime1.Value.TryPackTimeHHmm()
                || valuesForWriting.AwakeningTime2.Value.TryPackTimeHHmm() != device.AwakeningTime2.Value.TryPackTimeHHmm()
                || valuesForWriting.AwakeningTime3.Value.TryPackTimeHHmm() != device.AwakeningTime3.Value.TryPackTimeHHmm()
                || valuesForWriting.AwakeningTime4.Value.TryPackTimeHHmm() != device.AwakeningTime4.Value.TryPackTimeHHmm()
                || valuesForWriting.WakeUpDurationMinutes.Value != device.WakeUpDurationMinutes.Value;

            IDeviceOperation opeCAL = PreparePendingOperation(DeviceOperationKind.CAL_S, wakeUpNeeded || opeSacComm == null);
            if (opeCAL != null)
                opeCAL.IsCritical = !IsMaintenanceOrNormalStatus();

            IDeviceOperation opeSAC = PreparePendingOperation(DeviceOperationKind.SAC_S, valuesForWriting.IPAddress.Value != device.IPAddress.Value
                                            || valuesForWriting.Port.Value != device.Port.Value);
            if (opeSAC != null)
                opeSAC.IsCritical = !IsMaintenanceOrNormalStatus();

            IDeviceOperation opeAPN = PreparePendingOperation(DeviceOperationKind.APN_S, valuesForWriting.Apn.Value != device.Apn.Value);
            if (opeAPN != null)
                opeAPN.IsCritical = IsMaintenanceOrNormalStatus();

            IDeviceOperation opePPP = PreparePendingOperation(DeviceOperationKind.PPP_S, valuesForWriting.Username.Value != device.Username.Value
                                                   || valuesForWriting.Password.Value != device.Password.Value);
            if (opePPP != null)
                opePPP.IsCritical = !IsMaintenanceOrNormalStatus();

            IDeviceOperation opePIN = PreparePendingOperation(DeviceOperationKind.PIN_S, valuesForWriting.SimPin.Value != device.SimPin.Value);
            if (opePIN != null)
                opePIN.IsCritical = !IsMaintenanceOrNormalStatus();
        }

        private void PrepareDeviceStatusIndependentPendingOperations()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            ITMDevice device = Activity.Device;

            IDeviceOperation opePDR = PreparePendingOperation(DeviceOperationKind.PDR_S, valuesForWriting.SupplyPointCode.Value != device.SupplyPointCode.Value);
            if (opePDR != null)
                opePDR.IsCritical = !IsNotConfiguredOrMaintenanceStatus();

            IDeviceOperation opeTZO = PreparePendingOperation(DeviceOperationKind.TZO_S, valuesForWriting.TimeZone.Value != device.TimeZone.Value);
            if (opeTZO != null)
            {
                if (_itronR2)
                    opeTZO.IsCritical = !IsNotConfiguredStatus();
                else
                    opeTZO.IsCritical = !IsNotConfiguredOrMaintenanceStatus();
            }

            IDeviceOperation opeDST = PreparePendingOperation(DeviceOperationKind.DST_S, true);
            if (opeDST != null)
            {
                if (_itronR2)
                    opeDST.IsCritical = !IsNotConfiguredStatus();
                else
                    opeDST.IsCritical = !IsNotConfiguredOrMaintenanceStatus();
            }

            IDeviceOperation opeGAS = PreparePendingOperation(DeviceOperationKind.GAS_S, valuesForWriting.StartOfConventionalGasDay.Value.TryPackTimeHHmm() != device.StartOfConventionalGasDay.Value.TryPackTimeHHmm());
            if (opeGAS != null)
            {
                if (_itronR2)
                    opeGAS.IsCritical = !IsNotConfiguredStatus();
                else
                    opeGAS.IsCritical = !IsNotConfiguredOrMaintenanceStatus();
            }

            IDeviceOperation opePIN = PreparePendingOperation(DeviceOperationKind.PIN_S, valuesForWriting.SimPin.Value != device.SimPin.Value);
            if (opePIN != null)
            {
                if (_itronR2)
                    opePIN.IsCritical = !IsNotConfiguredStatus();
                else
                    opePIN.IsCritical = !IsNotConfiguredOrMaintenanceStatus();
            }

            IDeviceOperation opePPP = PreparePendingOperation(DeviceOperationKind.PPP_S, valuesForWriting.Username.Value != device.Username.Value
                                                               || valuesForWriting.Password.Value != device.Password.Value);
            if (opePPP != null)
            {
                if (_itronR2)
                    opePPP.IsCritical = !IsNotConfiguredStatus();
                else
                    opePPP.IsCritical = !IsNotConfiguredOrMaintenanceStatus();

            }

            IDeviceOperation opeSAC = PreparePendingOperation(DeviceOperationKind.SAC_S, valuesForWriting.IPAddress.Value != device.IPAddress.Value
                                                        || valuesForWriting.Port.Value != device.Port.Value);
            if (opeSAC != null)
            {
                if (_itronR2)
                    opeSAC.IsCritical = !IsNotConfiguredStatus();
                else
                    opeSAC.IsCritical = !IsNotConfiguredOrMaintenanceStatus();
            }
        }


        private void PrepareClockOperation()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            ITMDevice device = Activity.Device;
            IDeviceOperation opeClock = PreparePendingOperation(DeviceOperationKind.CLO_S, true);
            if (opeClock is not null)
            {
                if (_itronR2)
                    opeClock.IsCritical = !IsNotConfiguredStatus();
                else
                    opeClock.IsCritical = !IsNotConfiguredOrMaintenanceStatus();
            }
        }

        protected override void PreparePendingOperations()
        {
            /*     
            IDeviceReadingData valuesForWriting = Activity.ValuesForWriting;
            IDevice device = Activity.Device;

            PreparePendingOperation(DeviceOperationKind.PDR_S, valuesForWriting.Pdr.Value != device.Pdr.Value);

            //Codice esempio
            valuesForWriting.TimeZone.SetValue(device.TimeZone.Value != Contracts.KnownTimeZoneValue.GMTStandardTime ? Contracts.KnownTimeZoneValue.GMTStandardTime : Contracts.KnownTimeZoneValue.WEuropeStandardTime);
            valuesForWriting.DaylightSavingsEnabled.SetValue(!device.DaylightSavingsEnabled.Value);

            PreparePendingOperation(DeviceOperationKind.TZO_S, valuesForWriting.TimeZone.Value != device.TimeZone.Value);
            PreparePendingOperation(DeviceOperationKind.DST_S, valuesForWriting.DaylightSavingsEnabled.Value != device.DaylightSavingsEnabled.Value);

            IDeviceOperation opeClock = PreparePendingOperation(DeviceOperationKind.CLO_S, true);
            if (opeClock is not null)
                opeClock.IsCritical = device.Status.Value == DeviceStatus.NotConfigured;

            PreparePendingOperation(DeviceOperationKind.GAS_S, valuesForWriting.StartOfConventionalGasDay.Value.PackTimeHHmm() != device.StartOfConventionalGasDay.Value.PackTimeHHmm());

            valuesForWriting.SACCommunicationEnabled.SetValue(true);
            IDeviceOperation opeSacComm = PreparePendingOperation(DeviceOperationKind.CAS_S, true);

            bool wakeUpNeeded = valuesForWriting.AwakeningTime1.Value.PackTimeHHmm() != device.AwakeningTime1.Value.PackTimeHHmm()
                || valuesForWriting.AwakeningTime2.Value.PackTimeHHmm() != device.AwakeningTime2.Value.PackTimeHHmm()
                || valuesForWriting.AwakeningTime3.Value.PackTimeHHmm() != device.AwakeningTime3.Value.PackTimeHHmm()
                || valuesForWriting.AwakeningTime4.Value.PackTimeHHmm() != device.AwakeningTime4.Value.PackTimeHHmm()
                || valuesForWriting.WakeUpDurationMinutes.Value != device.WakeUpDurationMinutes.Value;

            PreparePendingOperation(DeviceOperationKind.CAL_S, wakeUpNeeded || opeSacComm is null);            
            
            PreparePendingOperation(DeviceOperationKind.SAC_S, valuesForWriting.IPAddress.Value != device.IPAddress.Value
                                                                || valuesForWriting.Port.Value != device.Port.Value);            

            PreparePendingOperation(DeviceOperationKind.APN_S, valuesForWriting.Apn.Value != device.Apn.Value);
            PreparePendingOperation(DeviceOperationKind.PPP_S, valuesForWriting.Username.Value != device.Username.Value
                                                               || valuesForWriting.Password.Value != device.Password.Value);

            PreparePendingOperation(DeviceOperationKind.PIN_S, valuesForWriting.Pin.Value != device.Pin.Value);

            IDeviceOperation opeDiag = PreparePendingOperation(DeviceOperationKind.DCO_G, true);
            opeDiag.IsCritical = false;*/
        }

        private async Task<IDeviceOperation> PerformChangeDeviceStatusOperation()
        {
            IDeviceOperation opeSetStatus = Activity.CurrentSequence.Add(DeviceOperationKind.SCN_A);

            if (!CanPerform(opeSetStatus.Description))
                throw new TaskCanceledException();

            if (Activity.Device.Status.Value != DeviceStatus.Normal)
            {
                Activity.ValuesForWriting.Status.SetValue(DeviceStatus.Normal);
                DeviceStatusForUniTSMethod methDeviceStatus = new DeviceStatusForUniTSMethod(Adapter.Device);
                await PerformOperationAsync(opeSetStatus, methDeviceStatus).ConfigureAwait(false);
            }
            else
            {
                opeSetStatus.SetResultAsSkipped();
            }

            return opeSetStatus;
        }

        private bool IsNotConfiguredOrMaintenanceStatus()
        {
            return Activity.Device.Status.Value == DeviceStatus.NotConfigured || Activity.Device.Status.Value == DeviceStatus.Maintenance;
        }

        private bool IsMaintenanceOrNormalStatus()
        {
            return Activity.Device.Status.Value == DeviceStatus.Normal || Activity.Device.Status.Value == DeviceStatus.Maintenance;
        }

        private bool IsNotConfiguredStatus()
        {
            return Activity.Device.Status.Value == DeviceStatus.NotConfigured;
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}