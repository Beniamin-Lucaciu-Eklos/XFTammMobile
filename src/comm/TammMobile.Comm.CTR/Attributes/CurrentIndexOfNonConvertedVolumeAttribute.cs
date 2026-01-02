using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using SharedDataStore;
using System;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class CurrentIndexOfNonConvertedVolumeAttribute : CtrDeviceField<double>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VM_TOTALIZER };

        public CurrentIndexOfNonConvertedVolumeAttribute(ITMDevice device)
            : base(CtrObj.Tot_Vm, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            WriteMode = TammDeviceFieldWriteMode.Register;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentIndexOfNonConvertedVolumeAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            MeterReading mr = value.Readings[0];
            Value = Convert.ToDouble(mr.Value.Value);
            SetValue(Value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.VM.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.VM.SetValue(Value, ValueException);
            valuesForReading.VM.UnitMeasure = UnitMeasure.Mc;
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.VM.SetValue(valuesForWriting.VM.Value, valuesForWriting.VM.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.VM.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.VM.ValueToString(false);
            return descriptiveValue;
        }

        public override double Value { get; protected set; }

        public override object GetTypedValue(ICtrLayer layer)
        {
            ICtrBaseStrategy strategy = layer.GetStrategy();
            string stringValue = Value.ToString();
            byte[] ctrValue = strategy.DataManager.FormatValue(ObjId, stringValue);
            return ctrValue;
        }
    }
}