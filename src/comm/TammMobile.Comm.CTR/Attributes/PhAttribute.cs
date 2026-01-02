using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class PhAttribute : CtrDeviceField<double>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PRESSURE_TRACE_DOWNLOAD_RECORDS };

        public PhAttribute(ITMDevice device)
            : base(CtrObj.P_h, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PhAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {

            MeterReading mr = value.Readings[0];
            Value = Convert.ToDouble(mr.Value.Value);
            SetValue(Value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.AverageHourPressure.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.AverageHourPressure.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.AverageHourPressure.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.AverageHourPressure.ValueToString(false);
            return descriptiveValue;
        }

        public override double Value { get; protected set; }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.AverageHourPressure.SetValue(valuesForWriting.AverageHourPressure.Value, valuesForWriting.AverageHourPressure.ValueException);
        }
    }
}