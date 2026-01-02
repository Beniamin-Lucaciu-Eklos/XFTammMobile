using SACObjects.Communications.Protocols;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class MeterInfoAttribute : CtrDeviceField<MeterInfoExtended>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CTR_ALL_PAR };

        public MeterInfoAttribute(ITMDevice device)
            : base(CtrObj.ALL_PA, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MeterInfoAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            if (Value is not null)
            {
                valuesForReading.FirmwareVersion.SetValue(Value.MeterInfo.VF, ValueException);
                valuesForReading.DeviceId.SetValue(Value.MeterInfo.CIA, ValueException);
                valuesForReading.ManufacturerID.SetValue(Value.MeterInfo.CCA, ValueException);
                valuesForReading.DeviceClass.SetValue(Value.MeterInfo.CAP, ValueException);
                valuesForReading.DeviceCode.SetValue(Value.CCode, ValueException);
            }
            else
            {
                valuesForReading.FirmwareVersion.SetValue(null, null);
                valuesForReading.DeviceId.SetValue(null, null);
                valuesForReading.ManufacturerID.SetValue(null, null);
                valuesForReading.DeviceClass.SetValue(null, null);
                valuesForReading.DeviceCode.SetValue(null, null);
            }
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.FirmwareVersion.Invalidate(exInvalidate);
            valuesForReading.DeviceId.Invalidate(exInvalidate);
            valuesForReading.ManufacturerID.Invalidate(exInvalidate);
            valuesForReading.DeviceClass.Invalidate(exInvalidate);
            valuesForReading.DeviceCode.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return string.Empty;
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            var parsedValue = new MeterInfoExtended { MeterInfo = value.MeterInfo, CCode = value.InternalInfo.CCODE };

            SetValue(parsedValue);
        }

        public override MeterInfoExtended Value { get; protected set; }
    }
}