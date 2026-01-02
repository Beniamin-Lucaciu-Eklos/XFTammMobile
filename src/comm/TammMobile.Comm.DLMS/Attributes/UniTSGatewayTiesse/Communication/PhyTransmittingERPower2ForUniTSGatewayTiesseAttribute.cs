using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Communication
{
    public class PhyTransmittingERPower2ForUniTSGatewayTiesseAttribute : DLMSAttribute<PM1ERPower>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_TX_ER_POWER_2_TIESSE_GATEWAY };

        public PhyTransmittingERPower2ForUniTSGatewayTiesseAttribute(ITMDevice device)
            : base(new byte[] { 0, 1, 94, 39, 13, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PhyTransmittingERPower2ForUniTSGatewayTiesseAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value = new PM1ERPower((byte)((byte)value & 0x3F));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PM1TransmittingERPower2.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PM1TransmittingERPower2.Invalidate(exInvalidate);
        }

        public override PM1ERPower Value { get; protected set; }

        public override bool IsValid { get { return ValueException is null && Value is not null; } }
    }
}
