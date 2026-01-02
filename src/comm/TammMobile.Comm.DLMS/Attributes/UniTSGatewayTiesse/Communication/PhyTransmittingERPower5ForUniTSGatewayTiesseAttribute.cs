using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Communication
{
    public class PhyTransmittingERPower5ForUniTSGatewayTiesseAttribute : DLMSAttribute<PM1ERPower>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_TX_ER_POWER_5_TIESSE_GATEWAY };

        public PhyTransmittingERPower5ForUniTSGatewayTiesseAttribute(ITMDevice device)
            : base(new byte[] { 0, 4, 94, 39, 13, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PhyTransmittingERPower5ForUniTSGatewayTiesseAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value = new PM1ERPower((byte)((byte)value & 0x3F));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PM1TransmittingERPower5.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PM1TransmittingERPower5.Invalidate(exInvalidate);
        }

        public override PM1ERPower Value { get; protected set; }

        public override bool IsValid { get { return ValueException is null && Value is not null; } }
    }
}
