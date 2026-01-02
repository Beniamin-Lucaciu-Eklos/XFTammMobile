using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class ClockDaylightSavingsEnabledAttribute : CtrDeviceField<bool?>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.AUTO_DLS };

        public ClockDaylightSavingsEnabledAttribute(ITMDevice device)
            : base(CtrObj.DayLightSaving, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ClockDaylightSavingsEnabledAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            var parsedValue = value.InternalInfo.gestioneAutomaticaOraLegale;

            SetValue(parsedValue);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.DaylightSavingsEnabled.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.DaylightSavingsEnabled.SetValue(Value.Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.DaylightSavingsEnabled.SetValue(valuesForWriting.DaylightSavingsEnabled.Value, valuesForWriting.DaylightSavingsEnabled.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.DaylightSavingsEnabled.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.DaylightSavingsEnabled.ValueToString(false);
            return descriptiveValue;
        }

        public override bool? Value { get; protected set; }

        public override object GetTypedValue(ICtrLayer layer)
        {
            ICtrBaseStrategy strategy = layer.GetStrategy();
            string stringValue = ((Value.HasValue && Value.Value) ? 1 : 0) + ";0000;0000";
            byte[] ctrValue = strategy.DataManager.FormatValue(ObjId, stringValue);
            return ctrValue;
        }
    }
}