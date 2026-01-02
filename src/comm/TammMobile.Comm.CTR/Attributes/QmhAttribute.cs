using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class QmhAttribute : CtrDeviceField<double>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.QM_AVERAGE };

        public QmhAttribute(ITMDevice device)
            : base(CtrObj.Qm_1h, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(QmhAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            MeterReading mr = value.Readings[0];
            Value = Convert.ToDouble(mr.Value.Value);
            SetValue(Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.AverageHourNotConvertedFlow.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.AverageHourNotConvertedFlow.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.AverageHourNotConvertedFlow.ValueToString(false);
            return descriptiveValue;
        }

        public override double Value { get; protected set; }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.AverageHourNotConvertedFlow.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.AverageHourNotConvertedFlow.SetValue(valuesForWriting.AverageHourNotConvertedFlow.Value, valuesForWriting.AverageHourNotConvertedFlow.ValueException);
        }
    }
}