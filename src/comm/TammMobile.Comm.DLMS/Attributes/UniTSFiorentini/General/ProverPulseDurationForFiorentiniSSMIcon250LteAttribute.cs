using System;
using System.Globalization;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.General
{
    public class ProverPulseDurationForFiorentiniSSMIcon250LteAttribute : DLMSUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[]
        {
            TammDeviceFieldModelParam.PROVER_PULSE_DURATION,
            TammDeviceFieldModelParam.PROVER_PULSE_DURATION_WITH_KEYC
        };

        public ProverPulseDurationForFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : base(new byte[] { 0, 128, 0, 1, 255, 3 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public ProverPulseDurationForFiorentiniSSMIcon250LteAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ProverPulseDurationForFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ProverPulseDuration.SetValue(Value, ValueException);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ushort proverPulseDuration = Convert.ToUInt16(valuesForWriting.ProverPulseDuration.Value, CultureInfo.InvariantCulture);
            SetValue(proverPulseDuration);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ProverPulseDuration.SetValue(valuesForWriting.ProverPulseDuration.Value, valuesForWriting.ProverPulseDuration.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ProverPulseDuration.Invalidate(exInvalidate);
        }
    }
}