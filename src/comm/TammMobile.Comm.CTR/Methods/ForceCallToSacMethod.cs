using SACObjects.Communications.Protocols;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Methods
{
    public class ForceCallToSacMethod : CtrDeviceField<string>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SAC_COMMUNICATION_TEST };

        public ForceCallToSacMethod(ITMDevice device)
            : base(CtrObj.ForceCall, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            WriteMode = TammDeviceFieldWriteMode.ExecuteByPreparing;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ForceCallToSacMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(string.Empty);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = string.Empty;
            return descriptiveValue;
        }

        public override string Value { get; protected set; }

        public override object GetTypedValue(ICtrLayer layer)
        {
            return Value;
        }

    }
}