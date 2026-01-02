using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes.Fiorentini
{
    public class ICCID2FiotecAttribute : CtrDeviceField<CCIDParameters>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CCID2_FIOTEC };

        private const string NullICCID = "00000000000000000000";

        public ICCID2FiotecAttribute(ITMDevice device)
            : base(CtrObj.CustomA007Object, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ICCID2FiotecAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            Value = new CCIDParameters
            {
                ICCID2 = value.InternalInfo.CCID_DCE2.Replace('\0', ' ').Trim() == NullICCID ? "" : value.InternalInfo.CCID_DCE2.Replace('\0', ' ').Trim(),
                IsSimOnChip = value.InternalInfo.SimOnChip,
            };

            SetValue(Value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            CCIDParameters newValue = new CCIDParameters();
            newValue.IsSimOnChip = valuesForWriting.IsSimOnChip.Value;

            if (newValue.IsSimOnChip)
            {
                valuesForWriting.ICCIDExternalSim.SetValue(NullICCID);
            }

            newValue.ICCID2 = valuesForWriting.ICCIDExternalSim.Value;

            SetValue(newValue);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ICCIDExternalSim.SetValue(Value.ICCID2, ValueException);
            valuesForReading.IsSimOnChip.SetValue(Value.IsSimOnChip, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ICCIDExternalSim.SetValue(valuesForWriting.ICCIDExternalSim.Value, valuesForWriting.ICCIDExternalSim.ValueException);
            valuesForReading.IsSimOnChip.SetValue(valuesForWriting.IsSimOnChip.Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ICCIDExternalSim.Invalidate(exInvalidate);
            valuesForReading.IsSimOnChip.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return values.ICCIDExternalSim.Value;
        }

        public override CCIDParameters Value { get; protected set; }

        public override object GetTypedValue(ICtrLayer layer)
        {
            ICtrBaseStrategy strategy = layer.GetStrategy();

            string valueToWrite = Value.ICCID2;
            byte[] ctrValue = strategy.DataManager.FormatValue(ObjId, valueToWrite);
            return ctrValue;
        }

    }
}
