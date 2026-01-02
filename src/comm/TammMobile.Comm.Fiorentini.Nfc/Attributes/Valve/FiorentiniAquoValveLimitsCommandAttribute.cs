using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Types;
using TammMobile.Comm.Fiorentini.Nfc.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Valve
{
    public class FiorentiniAquoValveLimitsCommandAttribute : FiorentiniAquoAttribute<WaterValveConfigurationForFiorentiniAquo>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_LIMITS_FIORENTINI_AQUO };

        public FiorentiniAquoValveLimitsCommandAttribute(ITMDevice device)
            : base(0x6F, device, SupportedModelParams)
        {
            Value = new WaterValveConfigurationForFiorentiniAquo();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoValveLimitsCommandAttribute), SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var valveConfiguration = new WaterValveConfigurationForFiorentiniAquo()
            {
                CurrentDecalitersLimit = valuesForWriting.Water.ValveDecalitersLimit.Value,
                CurrentRemainingDaysLimit = valuesForWriting.Water.ValveRemainingDaysLimit.Value
            };

            SetValue(valveConfiguration);
        }

        public override SsmAquoTypedValue TypedValue
        {
            get
            {
                byte[] dt = new byte[2];
                dt[0] = (byte)Value.CurrentDecalitersLimit;
                dt[1] = (byte)Value.CurrentRemainingDaysLimit;

                var tv = new SsmAquoTypedValue
                {
                    { Command, dt }
                };

                return tv;
            }
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Water.ValveDecalitersLimit.SetValue(valuesForWriting.Water.ValveDecalitersLimit.Value, ValueException);
            valuesForReading.Water.ValveRemainingDaysLimit.SetValue(valuesForWriting.Water.ValveRemainingDaysLimit.Value, ValueException);
        }

        protected override void OnAcquireValue(object value)
        {
            throw new System.NotImplementedException();
        }

        public override WaterValveConfigurationForFiorentiniAquo Value { get; protected set; }
    }
}
