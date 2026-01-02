using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSGatewayTiesse.Communication
{
    public class PhysicalChannelInformationPlan5ForUniTSGatewayTiesseAttribute : DLMSAttribute<PhysicalChannelInformationPlan>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_CHANNEL_PLAN_5_TIESSE_GATEWAY };

        public PhysicalChannelInformationPlan5ForUniTSGatewayTiesseAttribute(ITMDevice device)
            : base(new byte[] { 0, 4, 94, 39, 15, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PhysicalChannelInformationPlan5ForUniTSGatewayTiesseAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return new Tsm.Dlms.Type.DlmsLongUnsigned((ushort)this.Value.Content); } }

        protected override void OnAcquireValue(object value)
        {
            var informationPlan = new PhysicalChannelInformationPlan();

            informationPlan.Content = (PhysicalChannelInformationPlanFlags)value;

            SetValue(informationPlan);
        }

        public override PhysicalChannelInformationPlan Value { get; protected set; }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(new PhysicalChannelInformationPlan(valuesForWriting.PhysicalChannelInformationPlan5.Value.Content));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PhysicalChannelInformationPlan5.SetValue(new PhysicalChannelInformationPlan(Value.Content), ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.PhysicalChannelInformationPlan5.SetValue(valuesForWriting.PhysicalChannelInformationPlan5.Value, valuesForWriting.PhysicalChannelInformationPlan5.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PhysicalChannelInformationPlan5.Invalidate(exInvalidate);
        }

        public string ComputeDescriptiveValue(IDeviceValues values)
        {
            PhysicalChannelInformationPlan plan = values.PhysicalChannelInformationPlan5.Value;
            return ComputeDescriptiveValue(plan);
        }

        protected string ComputeDescriptiveValue(PhysicalChannelInformationPlan plan)
        {
            return plan is not null ? plan.ComputeDescriptiveValue() : null;
        }

        public override bool IsValid { get { return ValueException is null && Value is not null; } }
    }
}