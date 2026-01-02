using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPlmnAttribute : IEC21StringAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PLMN };

        public IEC21MetersitPlmnAttribute(ITMDevice device)
            : base("4270", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPlmnAttribute), SupportedModelParams);
        }

        public override IEC21TypedValue TypedValue => new IEC21TypedValue() { { Register, Value } };

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.PLMN.Value.ToString());
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PLMN.SetValue(Value.TryParseAsUInt() ?? 0);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.PLMN.SetValue(valuesForWriting.PLMN.Value, valuesForWriting.PLMN.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PLMN.Invalidate(exInvalidate);
        }
    }
}
