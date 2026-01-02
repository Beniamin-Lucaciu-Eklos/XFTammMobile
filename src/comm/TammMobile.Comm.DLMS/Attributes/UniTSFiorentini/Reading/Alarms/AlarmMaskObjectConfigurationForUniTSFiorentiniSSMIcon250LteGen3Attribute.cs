using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.DLMS.Attributes.UniTSFiorentini.Reading.Alarms
{
    public class AlarmMaskObjectConfigurationForUniTSFiorentiniSSMIcon250LteGen3Attribute : DLMSAttribute<AlarmMaskFlags>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ALARM_MASK_CONFIGURATION_FIORENTINI_SSM_ICON250_LTE_GEN3 };

        public AlarmMaskObjectConfigurationForUniTSFiorentiniSSMIcon250LteGen3Attribute(ITMDevice device)
            : base(new byte[] { 7, 128, 93, 39, 255, 4 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AlarmMaskObjectConfigurationForUniTSFiorentiniSSMIcon250LteGen3Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(Value.ToUint());
            }
        }

        protected override void OnAcquireValue(object value)
        {
            uint content = (uint)value;

            var flags = new AlarmMaskFlags();

            flags.SetFlag(AlarmMaskKind.StartSensorErrorNotification, (content & (1 << 0)) != 0);
            flags.SetFlag(AlarmMaskKind.StartOutOfRangeIntermediatePressureNotification, (content & (1 << 1)) != 0);
            flags.SetFlag(AlarmMaskKind.StartInverseFlowDetected, (content & (1 << 2)) != 0);
            flags.SetFlag(AlarmMaskKind.StartFlowrateOverflowDetected, (content & (1 << 3)) != 0);
            flags.SetFlag(AlarmMaskKind.StartFlowrateOverloadDetected, (content & (1 << 4)) != 0);
            flags.SetFlag(AlarmMaskKind.StartTamperingEventDetected, (content & (1 << 5)) != 0);
            flags.SetFlag(AlarmMaskKind.StartLowBatteryNotification, (content & (1 << 6)) != 0);
            flags.SetFlag(AlarmMaskKind.StartCriticalBatteryLevelNotification, (content & (1 << 7)) != 0);
            flags.SetFlag(AlarmMaskKind.StartOutOfRangeTemperatureNotification, (content & (1 << 8)) != 0);
            flags.SetFlag(AlarmMaskKind.StartTemperatureReadNotification, (content & (1 << 9)) != 0);
            flags.SetFlag(AlarmMaskKind.FirmwareIntegrityErrorNotification, (content & (1 << 10)) != 0);
            flags.SetFlag(AlarmMaskKind.StartOutOfRangePressureNotification, (content & (1 << 11)) != 0);
            flags.SetFlag(AlarmMaskKind.EarthquakeNotification, (content & (1 << 12)) != 0);
            flags.SetFlag(AlarmMaskKind.ValveClosedAlarmNotification, (content & (1 << 13)) != 0);
            flags.SetFlag(AlarmMaskKind.StartAirDetectionNotification, (content & (1 << 14)) != 0);
            flags.SetFlag(AlarmMaskKind.StopSensorErrorNotification, (content & (1 << 15)) != 0);
            flags.SetFlag(AlarmMaskKind.StopInverseFlowDetected, (content & (1 << 16)) != 0);
            flags.SetFlag(AlarmMaskKind.StopFlowrateOverflowDetected, (content & (1 << 17)) != 0);
            flags.SetFlag(AlarmMaskKind.StopFlowrateOverloadDetected, (content & (1 << 18)) != 0);
            flags.SetFlag(AlarmMaskKind.StopTamperingEventDetected, (content & (1 << 19)) != 0);
            flags.SetFlag(AlarmMaskKind.StopLowBatteryNotification, (content & (1 << 20)) != 0);
            flags.SetFlag(AlarmMaskKind.StopCriticalBatteryLevelNotification, (content & (1 << 21)) != 0);
            flags.SetFlag(AlarmMaskKind.StopOutOfRangeTemperatureNotification, (content & (1 << 22)) != 0);
            flags.SetFlag(AlarmMaskKind.StopTemperatureReadNotification, (content & (1 << 23)) != 0);
            flags.SetFlag(AlarmMaskKind.StopOutOfRangePressureNotification, (content & (1 << 24)) != 0);
            flags.SetFlag(AlarmMaskKind.StopAirDetectionNotification, (content & (1 << 25)) != 0);
            flags.SetFlag(AlarmMaskKind.StopOutOfRangeIntermediatePressureNotification, (content & (1 << 26)) != 0);
            flags.SetFlag(AlarmMaskKind.FirmwareResetNotification, (content & (1 << 27)) != 0);

            SetValue(flags);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.AlarmMask.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.AlarmMask.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.AlarmMask.SetValue(valuesForWriting.AlarmMask.Value, valuesForWriting.AlarmMask.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.AlarmMask.Invalidate(exInvalidate);
        }

        public override AlarmMaskFlags Value { get; protected set; }
    }
}
