using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Events
{
    public class FiorentiniAquoCurrentDiagnosticsAttribute : FiorentiniAquoAttribute<CurrentDiagnosticsFlags>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS };

        public FiorentiniAquoCurrentDiagnosticsAttribute(ITMDevice device)
            : base(0x27, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoCurrentDiagnosticsAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            var values = (byte[])value;

            short visualizedFlags = BitConverter.ToInt16(values, 0);

            short hiddenFlags = BitConverter.ToInt16(values, 2); // not yet displayed

            var flags = new CurrentDiagnosticsFlags();

            flags.SetFlag(CurrentDiagnosticsValue.Leak, (visualizedFlags & (1 << 0)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.Burst, (visualizedFlags & (1 << 1)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.Overflow, (visualizedFlags & (1 << 2)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.InverseFlux, (visualizedFlags & (1 << 3)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.TamperingDetected, (visualizedFlags & (1 << 4)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.ReverseFlow, (visualizedFlags & (1 << 5)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent, (visualizedFlags & (1 << 6)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.MBComm, (visualizedFlags & (1 << 7)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.IceError, (visualizedFlags & (1 << 8)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.NoWaterError, (visualizedFlags & (1 << 9)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.ValveClosed, (visualizedFlags & (1 << 10)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.NightConsumptionActivated, (visualizedFlags & (1 << 11)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.NightCheckAlarm, (visualizedFlags & (1 << 12)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.HourlyConsumption, (visualizedFlags & (1 << 13)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.ZeroConsumption, (visualizedFlags & (1 << 14)) != 0);

            //flags.SetFlag(CurrentDiagnosticsValue.Eeprom, (hiddenFlags & (1 << 0)) != 0);
            //flags.SetFlag(CurrentDiagnosticsValue.RadioComm, (hiddenFlags & (1 << 1)) != 0);
            //flags.SetFlag(CurrentDiagnosticsValue.RadioTx, (hiddenFlags & (1 << 2)) != 0);
            //flags.SetFlag(CurrentDiagnosticsValue.NFC, (hiddenFlags & (1 << 3)) != 0);
            //flags.SetFlag(CurrentDiagnosticsValue.GP30, (hiddenFlags & (1 << 4)) != 0);
            //flags.SetFlag(CurrentDiagnosticsValue.Unlocked, (hiddenFlags & (1 << 5)) != 0);
            //flags.SetFlag(CurrentDiagnosticsValue.IeslabChange, (hiddenFlags & (1 << 6)) != 0);
            //flags.SetFlag(CurrentDiagnosticsValue.Intersil, (hiddenFlags & (1 << 7)) != 0);
            //flags.SetFlag(CurrentDiagnosticsValue.LeakSolved, (hiddenFlags & (1 << 8)) != 0);
            //flags.SetFlag(CurrentDiagnosticsValue.BurstSolved, (hiddenFlags & (1 << 9)) != 0);
            //flags.SetFlag(CurrentDiagnosticsValue.H2OTempError, (hiddenFlags & (1 << 10)) != 0);
            //flags.SetFlag(CurrentDiagnosticsValue.LostLitersInMb, (hiddenFlags & (1 << 11)) != 0);
            //flags.SetFlag(CurrentDiagnosticsValue.ClearEepromError, (hiddenFlags & (1 << 12)) != 0);

            SetValue(flags);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentDiagnostics.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentDiagnostics.Invalidate(exInvalidate);
        }
    }
}
