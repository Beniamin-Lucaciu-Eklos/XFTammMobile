using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class NonMetrologicalFirmwareVersionAttribute : CtrStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW_NM };

        public NonMetrologicalFirmwareVersionAttribute(ITMDevice device)
            : base(CtrObj.VFA, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalFirmwareVersionAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            var parsedValue = value.InternalInfo.internalSoftware.VFA;

            SetValue(parsedValue);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.NonMetrologicalFirmwareVersion.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.NonMetrologicalFirmwareVersion.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.NonMetrologicalFirmwareVersion.Value;
            return descriptiveValue;
        }

        public override string Value { get; protected set; }

        public override object GetTypedValue(ICtrLayer layer)
        {
            ICtrBaseStrategy strategy = layer.GetStrategy();

            byte[] ctrValue = strategy.DataManager.FormatValue(ObjId, Value);
            return ctrValue;
        }

    }
}