using System;
using System.Collections.Generic;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.General
{
    public class IEC21MetersitCurrentDiagnosticsAttribute : IEC21StringAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS };

        private static readonly int NoExternalBattery = 1;
        private static readonly int LowBattery = 2;
        private static readonly int EventLogEqualOrMoreThan90Percent = 3;
        private static readonly int EventLogFull = 5;
        private static readonly int ClockMisalignment = 6;
        private static readonly int CorruptedDatabase = 8;
        private static readonly int GasPassageDetectedWithValveClosed = 9;
        private static readonly int ValveOpeningTestFailed = 10;
        private static readonly int ClockSynchronizationFailed = 16;
        private static readonly int ReverseFlow = 18;
        private static readonly int OverflowsDo = 19;
        private static readonly int WrongValveMovement = 22;
        private static readonly int LivelloDiBatteriaResidua10perc = 23;
        private static readonly int StatoValvolaNonNoto = 26;
        private static readonly int BatteriaEsternaScarica = 39;
        private static readonly int AttivazioneDLS = 56;

        private CurrentDiagnosticsFlags _flags;


        public IEC21MetersitCurrentDiagnosticsAttribute(ITMDevice device)
            : base("9001", device, SupportedModelParams)
        {
            _flags = new CurrentDiagnosticsFlags();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitCurrentDiagnosticsAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            base.OnAcquireValue(value);

            string invertedHexValue = Value.ToInvertedHexString();

            byte[] bytes = invertedHexValue.ParseHexStringAsByteArray();

            Array.Reverse(bytes);

            SetCurrentDiagnosticsFlags(_flags, bytes);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            PreviousDescriptiveValue = ComputeDescriptiveValue(valuesForReading.CurrentDiagnostics.Value);

            valuesForReading.CurrentDiagnostics.SetValue(_flags);

            DescriptiveValue = ComputeDescriptiveValue(valuesForReading.CurrentDiagnostics.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            base.OnAcknowledgeWriting(valuesForReading, valuesForWriting);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentDiagnostics.Invalidate(exInvalidate);
        }

        private static int ComputeByteIndex(int eventIndex)
        {
            int byteIndex = (int)Math.Floor(((double)eventIndex - 1) / 8);

            return byteIndex;
        }

        private static int ComputeBitIndex(int eventIndex, int byteIndex)
        {
            int bitIndex = eventIndex - byteIndex * 8 - 1;

            return bitIndex;
        }

        private static bool GetFlag(int eventIndex, byte[] bytes)
        {
            int byteIndex = ComputeByteIndex(eventIndex);

            int bitIndex = ComputeBitIndex(eventIndex, byteIndex);

            byte bytevalue = bytes[byteIndex];

            byte bitValue = getBit(bytevalue, bitIndex);

            return bitValue == 1;
        }


        private static byte getBit(byte myByte, int position)
        {
            if (position >= 8)
                return myByte;

            return (byte)((myByte >> position) & 1);
        }

        private static void SetCurrentDiagnosticsFlags(CurrentDiagnosticsFlags flags, byte[] bytes)
        {

            flags.Clear();

            flags.SetFlag(CurrentDiagnosticsValue.ClockSynchronizationFailed, GetFlag(ClockSynchronizationFailed, bytes) || GetFlag(ClockMisalignment, bytes));
            flags.SetFlag(CurrentDiagnosticsValue.EventLogComplete, GetFlag(EventLogFull, bytes));
            flags.SetFlag(CurrentDiagnosticsValue.EventLogEqualOrMoreThan90Percent, GetFlag(EventLogEqualOrMoreThan90Percent, bytes));
            flags.SetFlag(CurrentDiagnosticsValue.BatteryLevelCritical, GetFlag(NoExternalBattery, bytes) || GetFlag(LowBattery, bytes) || GetFlag(BatteriaEsternaScarica, bytes));
            flags.SetFlag(CurrentDiagnosticsValue.MemoryError, GetFlag(CorruptedDatabase, bytes));
            flags.SetFlag(CurrentDiagnosticsValue.OverOrReverseFlow, GetFlag(GasPassageDetectedWithValveClosed, bytes) || GetFlag(ReverseFlow, bytes) || GetFlag(OverflowsDo, bytes));
            flags.SetFlag(CurrentDiagnosticsValue.ValveError, GetFlag(ValveOpeningTestFailed, bytes) || GetFlag(WrongValveMovement, bytes) || GetFlag(StatoValvolaNonNoto, bytes));
            flags.SetFlag(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent, GetFlag(LivelloDiBatteriaResidua10perc, bytes));
            flags.SetFlag(CurrentDiagnosticsValue.DaylightSavingsActive, GetFlag(AttivazioneDLS, bytes));

            flags.SetFlag(CurrentDiagnosticsValue.Reserved1, GetFlag(4, bytes)
                    || GetFlag(7, bytes)
                    || GetFlag(11, bytes)
                    || GetFlag(12, bytes)
                    || GetFlag(13, bytes)
                    || GetFlag(14, bytes)
                    || GetFlag(15, bytes)
                    || GetFlag(17, bytes)
                    || GetFlag(20, bytes)
                    || GetFlag(21, bytes)
                    || GetFlag(24, bytes)
                    || GetFlag(25, bytes)
                    || GetFlag(27, bytes)
                    || GetFlag(28, bytes)
                    || GetFlag(29, bytes)
                    || GetFlag(30, bytes)
                    || GetFlag(31, bytes)
                    || GetFlag(32, bytes)
                    || GetFlag(33, bytes)
                    || GetFlag(34, bytes)
                    || GetFlag(35, bytes)
                    || GetFlag(36, bytes)
                    || GetFlag(37, bytes)
                    || GetFlag(38, bytes)
                    || GetFlag(40, bytes)
                    || GetFlag(41, bytes)
                    || GetFlag(42, bytes)
                    || GetFlag(43, bytes)
                    || GetFlag(44, bytes)
                    || GetFlag(45, bytes)
                    || GetFlag(46, bytes)
                    || GetFlag(47, bytes)
                    || GetFlag(48, bytes)
                    || GetFlag(49, bytes)
                    || GetFlag(50, bytes)
                    || GetFlag(51, bytes)
                    || GetFlag(52, bytes)
                    || GetFlag(53, bytes)
                    || GetFlag(54, bytes)
                    || GetFlag(55, bytes)
                    || GetFlag(57, bytes)
                    || GetFlag(58, bytes)
                    || GetFlag(59, bytes)
                    || GetFlag(60, bytes)
                    || GetFlag(61, bytes)
                    || GetFlag(62, bytes)
                    || GetFlag(63, bytes)
                    || GetFlag(64, bytes)
                    );
        }

        private string ComputeDescriptiveValue(CurrentDiagnosticsFlags flags)
        {
            try
            {
                List<string> descriptiveValues = new List<string>();

                foreach (CurrentDiagnosticsValue currentDiagnosticsValue in flags.Keys)
                {
                    if (flags.GetFlag(currentDiagnosticsValue))
                        descriptiveValues.Add(currentDiagnosticsValue.ToString());
                }

                return descriptiveValues.SafeJoin(",");
            }
            catch (Exception ex)
            {
                _ = ex;

                //intentionally not rethrown
                return string.Empty;
            }
        }
    }
}
