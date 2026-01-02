using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSGatewayTiesse.Communication
{
    public class PhysicalChannelInformationPlan4ForUniTSGatewayTiesseAttribute : DLMSAttribute<PhysicalChannelInformationPlan>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_CHANNEL_PLAN_4_TIESSE_GATEWAY };

        public PhysicalChannelInformationPlan4ForUniTSGatewayTiesseAttribute(ITMDevice device)
            : base(new byte[] { 0, 3, 94, 39, 15, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PhysicalChannelInformationPlan4ForUniTSGatewayTiesseAttribute), SupportedMicroOpeParam, SupportedModelParams);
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
            SetValue(new PhysicalChannelInformationPlan(valuesForWriting.PhysicalChannelInformationPlan4.Value.Content));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PhysicalChannelInformationPlan4.SetValue(new PhysicalChannelInformationPlan(Value.Content), ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.PhysicalChannelInformationPlan4.SetValue(valuesForWriting.PhysicalChannelInformationPlan4.Value, valuesForWriting.PhysicalChannelInformationPlan4.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PhysicalChannelInformationPlan4.Invalidate(exInvalidate);
        }

        public string ComputeDescriptiveValue(IDeviceValues values)
        {
            PhysicalChannelInformationPlan plan = values.PhysicalChannelInformationPlan4.Value;
            return ComputeDescriptiveValue(plan);
        }

        protected string ComputeDescriptiveValue(PhysicalChannelInformationPlan plan)
        {
            return plan is not null ? plan.ComputeDescriptiveValue() : null;
        }

        public override bool IsValid { get { return ValueException is null && Value is not null; } }
    }
}