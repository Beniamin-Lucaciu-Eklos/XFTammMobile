using SACObjects.Communications.DataManagers;
using System.Collections.Generic;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class BatteryChangeInfoAttribute : CtrStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.BATTERY_CHANGE };
        //TODO InfoSostituzioneBatterie è commentato in StrategyResultInternalInfo
        public BatteryChangeInfoAttribute(ITMDevice device)
            : base(CtrObj.SostituzioneBatterie, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(BatteryChangeInfoAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            if (value.InternalInfo.InfoSostituzioneBatteria != null)
                this.Value = string.Empty; // EX999: what is this?
            else
                this.Value = null;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            // TODO this.SetValue(valuesForWriting.SerialNumber.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            // TODO valuesForReading.SerialNumber.SetValue(this.Value, this.ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            // TODO valuesForReading.SerialNumber.SetValue(valuesForWriting.SerialNumber.Value, valuesForWriting.SerialNumber.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            // TODO valuesForReading.SerialNumber.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = null; // TODO
            return descriptiveValue;
        }

        public override string Value { get; protected set; }
    }
}