using TammMobile.Comm.Fiorentini.Nfc.Layers;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Tasks.Nfc.Fiorentini
{
    public class InstallationForFiorentiniAquoActivityTask : DeviceActivityTaskForNfc
    {
        public InstallationForFiorentiniAquoActivityTask(FiorentiniNfcDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void PreparePendingOperations()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            ITMDevice device = Activity.Device;

            PreparePendingOperation(DeviceOperationKind.CLO_S, isNeeded: 
                valuesForWriting.LocalDateTime.Value != device.LocalDateTime.Value
                || valuesForWriting.Water.DstOffset != device.Water.DstOffset
                || valuesForWriting.Water.GmtOffset != device.Water.GmtOffset);

            PreparePendingOperation(DeviceOperationKind.WT_S, isNeeded: 
                valuesForWriting.Water.LeakageThreshold.Value != device.Water.LeakageThreshold.Value
                || valuesForWriting.Water.InverseFluxThreshold.Value != device.Water.InverseFluxThreshold.Value);

            PreparePendingOperation(DeviceOperationKind.DV_S, isNeeded: valuesForWriting.Water.DisplayDataVisualization.Value != device.Water.DisplayDataVisualization.Value);

            PreparePendingOperation(DeviceOperationKind.APN_S, valuesForWriting.Apn.Value != device.Apn.Value);

            PreparePendingOperation(DeviceOperationKind.SAC_S, (valuesForWriting.IPAddress.Value != device.IPAddress.Value
                || valuesForWriting.Port.Value != device.Port.Value));

            PreparePendingOperation(DeviceOperationKind.PLM_S, valuesForWriting.PLMN.Value != device.PLMN.Value);

            PreparePendingOperation(DeviceOperationKind.NCS_S, valuesForWriting.Water.NightConsumptionThreshold.Value != device.Water.NightConsumptionThreshold.Value
                || valuesForWriting.Water.NightConsumptionStartHour.Value != device.Water.NightConsumptionStartHour.Value
                || valuesForWriting.Water.NightConsumptionEndHour.Value != device.Water.NightConsumptionEndHour.Value
                || valuesForWriting.Water.NightConsumptionRemainingDaysOfLimitation.Value != device.Water.NightConsumptionRemainingDaysOfLimitation.Value);

            PreparePendingOperation(DeviceOperationKind.WCS_S, valuesForWriting.Water.HourlyConsumptionThreshold.Value != device.Water.HourlyConsumptionThreshold.Value
                || valuesForWriting.Water.ZeroConsumptionThreshold.Value != device.Water.ZeroConsumptionThreshold.Value
                || valuesForWriting.Water.ZeroConsumptionDays.Value != device.Water.ZeroConsumptionDays.Value);
        }
    }
}
