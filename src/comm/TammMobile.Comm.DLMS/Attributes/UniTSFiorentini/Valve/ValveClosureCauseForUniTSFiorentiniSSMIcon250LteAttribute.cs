using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Valve
{
    public class ValveClosureCauseForUniTSFiorentiniSSMIcon250LteAttribute : DLMSAttribute<DLMSValveClosureCauseFiorentiniSSMIcon250LTECodes>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_CLOSURE_CAUSE_FIORENTINI_SSM_ICON250_LTE };

        public ValveClosureCauseForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 94, 39, 7, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveClosureCauseForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            SetValue((DLMSValveClosureCauseFiorentiniSSMIcon250LTECodes)(byte)value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveLastClosureCauseSsmIcon250Lte.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveLastClosureCauseSsmIcon250Lte.Invalidate(exInvalidate);
        }

        public override DLMSValveClosureCauseFiorentiniSSMIcon250LTECodes Value { get; protected set; }
    }
}
