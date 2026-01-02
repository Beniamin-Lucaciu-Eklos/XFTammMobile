using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using CommResources = TammMobile.Resources.Comm.ResourcesHelper;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Valve
{
    public class IEC21MetersitValveControlStateAttribute : IEC21TMDeviceField<ValveControlStateValue>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_CONTROL_STATE };

        public IEC21MetersitValveControlStateAttribute(ITMDevice device)
            : base("3000", "1", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitValveControlStateAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            int iValue = value[0].TryParseAsInt() ?? 0;
            switch (iValue)
            {
                case 1:
                    Value = ValveControlStateValue.Connected;
                    break;

                case 2:
                    Value = ValveControlStateValue.ReadyForReconnection;
                    break;

                default:
                    Value = ValveControlStateValue.Disconnected;
                    break;
            }
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveControlState.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveControlState.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return CommResources.GetLocalizedDBDescription(values.ValveControlState.Value);
        }

        public override ValveControlStateValue Value { get; protected set; }
    }
}