using SACObjects.Communications.Protocols;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes.Fiorentini
{
    public class ICCIDFiotecAttribute : CtrStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CCID_FIOTEC };

        public ICCIDFiotecAttribute(ITMDevice device)
            : base(CtrObj.CustomA006Object, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ICCIDFiotecAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            string parsedValue = value.InternalInfo.CCID_DCE1;
            SetValue(parsedValue);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ICCIDEmbeddedSim.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            base.InvalidateReading(exInvalidate, valuesForReading);
            
            valuesForReading.ICCIDEmbeddedSim.Invalidate(exInvalidate);
        }
    }
}
