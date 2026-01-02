using SACObjects.Communications.Protocols;
using System;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes.Fiorentini
{
    public class GsmSignalFiorentiniExplorerAttribute : CtrDeviceField<double>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.GSM_SIGNAL_DBM_INSTANT_FIORENTINI_EXPLORER };

        public GsmSignalFiorentiniExplorerAttribute(ITMDevice device)
            : base(CtrObj.GSM1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(GsmSignalFiorentiniExplorerAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            var parsedValue = value.MeterInfo.RadioSignal1;
            SetValue(parsedValue ?? 0);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            Double lastSignal = valuesForReading.InstantGSMSignalDB != null ? valuesForReading.InstantGSMSignalDB.Value : 0;

            if (Value != 0 && (lastSignal == 0 || lastSignal < Value))
                valuesForReading.InstantGSMSignalDB.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.InstantGSMSignalDB.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = null;
            return descriptiveValue;
        }

        public override double Value { get; protected set; }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.InstantGSMSignalDB.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.InstantGSMSignalDB.SetValue(valuesForWriting.InstantGSMSignalDB.Value, valuesForWriting.InstantGSMSignalDB.ValueException);
        }
    }
}