using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class CurrentDiagnosticsForUniTSGatewaysAttribute : CurrentDiagnosticsForUniTSAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_GATEWAY };

        public CurrentDiagnosticsForUniTSGatewaysAttribute(ITMDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected CurrentDiagnosticsForUniTSGatewaysAttribute(ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(device, microOpeParam, modelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentDiagnosticsForUniTSGatewaysAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte content = (byte)value;
            AcquireRawValue(content);
        }

        protected void AcquireRawValue(ushort rawValue)
        {
            this.Value = new CurrentDiagnosticsFlags();

            this.Value.SetFlag(CurrentDiagnosticsValue.ClockSynchronizationFailed, (rawValue & (1 << 0)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValue.Sync, (rawValue & (1 << 1)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValue.GenericFailureOrSevereSoftwareError, (rawValue & (1 << 2)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValue.MemoryError, (rawValue & (1 << 3)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValue.CopyOfLeastSignificantBitOfUNITSDeviceStatus, (rawValue & (1 << 4)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent, (rawValue & (1 << 5)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValue.TamperingDetected, (rawValue & (1 << 6)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValue.DaylightSavingsActive, (rawValue & (1 << 7)) != 0);
        }
    }
}