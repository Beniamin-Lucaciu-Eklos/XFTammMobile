using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.General
{
    public class GasPressureForUniTSFiorentiniSSMIcon250LteAttribute : DLMSIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PRESSURE_INSTANTANEOUS_FIORENTINI_SSM_ICON250_LTE };

        public GasPressureForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : this(new byte[] { 7, 0, 42, 0, 0, 255 }, 3, 2, device)
        {
        }

        public GasPressureForUniTSFiorentiniSSMIcon250LteAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(GasPressureForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentPressure.SetValue(Value, ValueException);
            valuesForReading.CurrentPressure.Value /= 1000; //Scaler = -3
            valuesForReading.CurrentPressure.UnitMeasure = UnitMeasure.psi;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentPressure.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.CurrentPressure.ValueToString(false);
            return descriptiveValue;
        }
    }
}
