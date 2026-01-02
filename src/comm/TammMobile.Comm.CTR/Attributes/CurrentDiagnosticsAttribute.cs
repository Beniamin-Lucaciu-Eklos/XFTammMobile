using PersistentStore;
using SACObjects.Communications.Protocols;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class CurrentDiagnosticsAttribute : CtrDeviceField<CurrentDiagnosticsFlags>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS };

        public CurrentDiagnosticsAttribute(ITMDevice device)
            : base(CtrObj.DiagCorrente, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentDiagnosticsAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            ushort? content;

            //switch (Device.Model.ProtocolVersion)
            //{
            //    case ProtocolVersion.CTR_V2:
            //        CPLExtraInfo cplei = (CPLExtraInfo)value.InternalInfo;
            //        content = cplei.diagnosticaCorrente;
            //        break;

            //    default:
                    TerminaleExtraInfo tei = (TerminaleExtraInfo)value.InternalInfo;
                    content = tei.DiagCorrente;
                //    break;
            //}

            Value = new CurrentDiagnosticsFlags();

            Value.SetFlag(CurrentDiagnosticsValue.PowerMainPowerOutage, (content & PowerMainPowerOutage) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.BatteryLevelCritical, (content & BatteryLevelCritical) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.MetrologicalEventLogEqualOrMoreThan90Percent, (content & MetrologicalEventLogEqualOrMoreThan90Percent) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.GeneralAlarm, (content & GeneralAlarm) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.NoConnectionWithConverter, (content & NoConnectionWithConverter) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.MetrologicalEventLogComplete, (content & MetrologicalEventLogComplete) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.MisalignedClock, (content & MisalignedClock) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.ConverterAlarm, (content & ConverterAlarm) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.TempOutOfRange, (content & TempOutOfRange) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.PressureOutOfRange, (content & PressureOutOfRange) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.FlowOutOfRange, (content & FlowOutOfRange) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.ValveErrorClosing, (content & ValveErrorClosing) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.ValveErrorOpening, (content & ValveErrorOpening) != 0);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.CurrentDiagnostics.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentDiagnostics.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.CurrentDiagnostics.SetValue(valuesForWriting.CurrentDiagnostics.Value, valuesForWriting.CurrentDiagnostics.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentDiagnostics.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.CurrentDiagnostics.ValueToString(false);
            return descriptiveValue;
        }

        public override CurrentDiagnosticsFlags Value { get; protected set; }

        private const ushort PowerMainPowerOutage = (ushort)(1 << 0);
        private const ushort BatteryLevelCritical = (ushort)(1 << 1);
        private const ushort MetrologicalEventLogEqualOrMoreThan90Percent = (ushort)(1 << 2);
        private const ushort GeneralAlarm = (ushort)(1 << 3);
        private const ushort NoConnectionWithConverter = (ushort)(1 << 4);
        private const ushort MetrologicalEventLogComplete = (ushort)(1 << 5);
        private const ushort MisalignedClock = (ushort)(1 << 6);
        private const ushort ConverterAlarm = (ushort)(1 << 7);
        private const ushort TempOutOfRange = (ushort)(1 << 8);
        private const ushort PressureOutOfRange = (ushort)(1 << 9);
        private const ushort FlowOutOfRange = (ushort)(1 << 10);
        private const ushort ValveErrorClosing = (ushort)(1 << 11);
        private const ushort ValveErrorOpening = (ushort)(1 << 12);
    }
}