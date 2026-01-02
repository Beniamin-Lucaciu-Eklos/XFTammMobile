using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Enigma.Types;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Enigma.Attributes.EnigmaBase
{
    public class DeviceDiagnosticsAttribute : EnigmaFieldBase<DiagnosticsStructure>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[]
        {
            ModelParam.EnigmaNext,
            ModelParam.EnigmaDroneKompact,
        };

        public DeviceDiagnosticsAttribute()
            : this(null)
        {
        }

        public DeviceDiagnosticsAttribute(IDevice device)
            : base(0x61, TMDeviceFieldWriteMode.None, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DiagnosticsStructure();
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(DeviceDiagnosticsAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            var enigmaForReading = valuesForReading.Enigma;

            DoSafe(() => valuesForReading.Status.SetValue(ExtractDeviceStatus(), ValueException),
                   ex => valuesForReading.Status.Invalidate(ex));

            DoSafe(() => valuesForReading.CurrentDiagnostics.SetValue(ExtractDiagnosticsFlags(), ValueException),
                ex => valuesForReading.CurrentDiagnostics.Invalidate(ex));

            //EX999DK Actually not implemented for DK
            //DoSafe(() => dkValues.CumulativeDiagnosticsForCurrentMetrologicalDay.SetValue(ExtractDiagnosticsFlags(QCumulativeDiagnosticsForCurrentMetrologicalDay.Value), ValueException),
            //        ex => dkValues.CumulativeDiagnosticsForCurrentMetrologicalDay.Invalidate(ex));

            //EX999DK Actually not implemented for DK
            //DoSafe(() => dkValues.ExecLastID.SetValue(QExecLastID.Value, ValueException),
            //        ex => dkValues.ExecLastID.Invalidate(ex));

            //EX999DK Actually not implemented for DK
            //DoSafe(() => dkValues.LastPostCardReason.SetValue(EnigmaParseHelper.ToPostCardReasonValues(QLastPostCardReason.Value), ValueException),
            //        ex => dkValues.LastPostCardReason.Invalidate(ex));

            DoSafe(() => enigmaForReading.BatteryPercent.SetValue(ExtractBatteryPercent(), ValueException),
                ex => enigmaForReading.BatteryPercent.Invalidate(ex));
        }

        private TMDeviceStatus ExtractDeviceStatus()
        {
            byte content = Value.QDeviceStatus.Value;

            if (content == 0x0)
                return TMDeviceStatus.NotConfigured;
            else if (content == 0x1)
                return TMDeviceStatus.Normal;
            else if (content == 0x2)
                return TMDeviceStatus.Maintenance;
            else
                return TMDeviceStatus.InError;
        }

        private int ExtractBatteryPercent()
        {
            int remainingBatteryStatus = 100 - Value.QBatteryPercent.Value;
            return remainingBatteryStatus;
        }

        private CurrentDiagnosticsFlags ExtractDiagnosticsFlags()
        {
            CurrentDiagnosticsFlags flags = new CurrentDiagnosticsFlags();

            ushort content = Value.QCurrentDeviceDiagnostics.Value;

            flags.SetFlag(CurrentDiagnosticsValue.AlarmCh1Dc, (content & (1 << 0)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.AlarmCh2Dc, (content & (1 << 1)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.AlarmCh3Dc, (content & (1 << 2)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.AlarmCh4Dc, (content & (1 << 3)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.AlarmCh1Ac, (content & (1 << 4)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.AlarmCh2Ac, (content & (1 << 5)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.AlarmCh3Ac, (content & (1 << 6)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.AlarmCh4Ac, (content & (1 << 7)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.AlarmChOff, (content & (1 << 8)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.AlarmChFreq, (content & (1 << 9)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.AlarmDiagnostics, (content & (1 << 10)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.AlarmBattery, (content & (1 << 11)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.AlarmExtPowerline, (content & (1 << 12)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.AlarmPermanentData, (content & (1 << 13)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.HardwareFailure, (content & (1 << 14)) != 0);
            flags.SetFlag(CurrentDiagnosticsValue.Alarm16, (content & (1 << 15)) != 0);

            return flags;
        }

        public override DiagnosticsStructure Value { get; protected set; }
    }
}