using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class CurrentIndexOfConvertedVolumeUnderAlarmAttribute : CtrDeviceField<double>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VE_TOTALIZER };

        public CurrentIndexOfConvertedVolumeUnderAlarmAttribute(ITMDevice device)
            : base(CtrObj.Tot_Vbe, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentIndexOfConvertedVolumeUnderAlarmAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            if (value.Readings.Count > 0)
            {
                MeterReading mr = value.Readings[0];
                Value = Convert.ToDouble(mr.Value.Value);
                SetValue(Value);
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.VE.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.VE.SetValue(Value, ValueException);
            valuesForReading.VE.UnitMeasure = UnitMeasure.SMc;
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.VE.SetValue(valuesForWriting.VE.Value, valuesForWriting.VE.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.VE.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.VE.ValueToString(false);
            return descriptiveValue;
        }

        public override double Value { get; protected set; }
    }
}