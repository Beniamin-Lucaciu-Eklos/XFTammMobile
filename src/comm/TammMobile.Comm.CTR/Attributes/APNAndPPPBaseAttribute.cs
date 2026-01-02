using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using SharedDataStore;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes
{
    public abstract class APNAndPPPBaseAttribute : CtrDeviceField<ApnParameters>
    {
        protected APNAndPPPBaseAttribute(CtrObj objID, ITMDevice device, MicroOperationParam supportedMicroOpeParam, TammDeviceFieldModelParam[] supportedModelParams)
            : base(objID, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        protected abstract IDeviceValue<string> ValueForReadingApn(IDeviceValues valuesForReading);
        protected abstract IDeviceValue<string> ValueForWritingApn(IDeviceValues valuesForWriting);

        protected abstract IDeviceValue<string> ValueForReadingUsername(IDeviceValues valuesForReading);
        protected abstract IDeviceValue<string> ValueForWritingUsername(IDeviceValues valuesForWriting);

        protected abstract IDeviceValue<string> ValueForReadingPassword(IDeviceValues valuesForReading);
        protected abstract IDeviceValue<string> ValueForWritingPassword(IDeviceValues valuesForWriting);

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            DeviceConfiguration apnInfo = value.CurrentDeviceConfiguration;
            Value = new ApnParameters
            {
                APN = apnInfo.SimData.APN,
                Username = apnInfo.SimData.Username,
                Password = apnInfo.SimData.Password,
            };
            SetValue(Value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ApnParameters newValue = new ApnParameters();
            newValue.APN = ValueForWritingApn(valuesForWriting).Value;
            newValue.Username = ValueForWritingUsername(valuesForWriting).Value;
            newValue.Password = ValueForWritingPassword(valuesForWriting).Value;
            SetValue(newValue);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            try
            {
                ValueForReadingApn(valuesForReading).SetValue(Value.APN, ValueException);
                ValueForReadingUsername(valuesForReading).SetValue(Value.Username, ValueException);
                ValueForReadingPassword(valuesForReading).SetValue(Value.Password, ValueException);
            }
            catch (TammDeviceValueException ex)
            {
                InvalidateReading(ex, valuesForReading);
            }
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ValueForReadingApn(valuesForReading).SetValue(ValueForWritingApn(valuesForWriting).Value, ValueForWritingApn(valuesForWriting).ValueException);
            ValueForReadingUsername(valuesForReading).SetValue(ValueForWritingUsername(valuesForWriting).Value, ValueForWritingUsername(valuesForWriting).ValueException);
            ValueForReadingPassword(valuesForReading).SetValue(ValueForWritingPassword(valuesForWriting).Value, ValueForWritingPassword(valuesForWriting).ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            ValueForReadingApn(valuesForReading).Invalidate(exInvalidate);
            ValueForReadingUsername(valuesForReading).Invalidate(exInvalidate);
            ValueForReadingPassword(valuesForReading).Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return string.Format("Apn={0} Username={1} Password={2}", values.Apn, values.Username, values.Password); // TODO verify format
        }

        public override object GetTypedValue(ICtrLayer layer)
        {
            ICtrBaseStrategy strategy = layer.GetStrategy();
            string stringValue = Value.APN + ";" + Value.Username + ";" + Value.Password;
            byte[] ctrValue = strategy.DataManager.FormatValue(ObjId, stringValue);
            return ctrValue;
        }

    }
}