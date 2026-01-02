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
    public class QmAttribute : CtrDeviceField<double>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.QM_INSTANTANEOUS };

        public QmAttribute(ITMDevice device)
            : base(CtrObj.Qm, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(QmAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            MeterReading mr = value.Readings[0];
            Value = Convert.ToDouble(mr.Value.Value);
            SetValue(Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.QM.SetValue(Value, ValueException);
            valuesForReading.QM.UnitMeasure = UnitMeasure.Mc;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.QM.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.QM.ValueToString(false);
            return descriptiveValue;
        }

        public override double Value { get; protected set; }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.QM.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.QM.SetValue(valuesForWriting.QM.Value, valuesForWriting.QM.ValueException);
        }
    }
}