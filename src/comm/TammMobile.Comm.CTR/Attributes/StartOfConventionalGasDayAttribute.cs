using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using System;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class StartOfConventionalGasDayAttribute : CtrDeviceField<TimeSpan?>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.GAS_HOD }; //{ ModelParam.GasHod };

        public StartOfConventionalGasDayAttribute(ITMDevice device)
            : base(CtrObj.OFG, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(StartOfConventionalGasDayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {

            int parsedValue = (int)value.CurrentDeviceConfiguration.StartOfMetrologicDayHour;

            SetValue(new TimeSpan(parsedValue, 0, 0));
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.StartOfConventionalGasDay.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.StartOfConventionalGasDay.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.StartOfConventionalGasDay.SetValue(valuesForWriting.StartOfConventionalGasDay.Value, valuesForWriting.StartOfConventionalGasDay.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.StartOfConventionalGasDay.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.StartOfConventionalGasDay.ValueToString(false);
            return descriptiveValue;
        }

        public override TimeSpan? Value { get; protected set; }

        public override object GetTypedValue(ICtrLayer layer)
        {
            ICtrBaseStrategy strategy = layer.GetStrategy();
            int stringValue = Value.HasValue ? Value.Value.Hours : 0;
            byte[] ctrValue = strategy.DataManager.FormatValue(ObjId, "" + stringValue);
            return ctrValue;
        }

    }
}