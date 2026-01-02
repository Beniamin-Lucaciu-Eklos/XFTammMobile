using System;
using System.Globalization;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.General
{
    public class ProverPulsesNumberForFiorentiniSSMIcon250LteAttribute : DLMSUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[]
        {
            TammDeviceFieldModelParam.PROVER_PULSES_NUMBER,
            TammDeviceFieldModelParam.PROVER_PULSES_NUMBER_WITH_KEYC
        };

        public ProverPulsesNumberForFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : base(new byte[] { 7, 128, 93, 39, 255, 37 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public ProverPulsesNumberForFiorentiniSSMIcon250LteAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ProverPulsesNumberForFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ProverPulsesNumber.SetValue(Value, ValueException);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ushort proverPulsesNumber = Convert.ToUInt16(valuesForWriting.ProverPulsesNumber.Value, CultureInfo.InvariantCulture);
            SetValue(proverPulsesNumber);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ProverPulsesNumber.SetValue(valuesForWriting.ProverPulsesNumber.Value, valuesForWriting.ProverPulsesNumber.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ProverPulsesNumber.Invalidate(exInvalidate);
        }
    }
}
