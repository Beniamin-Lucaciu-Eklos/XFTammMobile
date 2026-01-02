using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class PM1AffiliationParamsForUniTSAttribute : DLMSAttribute<DLMSPM1AffiliationParams>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_AFFILIATION_PARAMS };

        public PM1AffiliationParamsForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 94, 39, 19, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1AffiliationParamsForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[] {
                                                    new Tsm.Dlms.Type.DlmsUnsigned(Value.MaxDurationMinutes),
                                                    new Tsm.Dlms.Type.DlmsUnsigned(Value.InterPacketDelay),
                                                    new Tsm.Dlms.Type.DlmsLongUnsigned(Value.RFChannel)
                });
            }
        }

        protected override void OnAcquireValue(object value)
        {
            DLMSPM1AffiliationParams affiliationParams = new DLMSPM1AffiliationParams();

            object[] apStructure = (object[])value;
            affiliationParams.MaxDurationMinutes = ((DlmsUnsigned)apStructure[0]).Value;
            affiliationParams.InterPacketDelay = ((DlmsUnsigned)apStructure[1]).Value;
            affiliationParams.RFChannel = ((DlmsLongUnsigned)apStructure[2]).Value;

            this.Value = affiliationParams;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MaxDurationMinutes.SetValue(Value.MaxDurationMinutes, ValueException);
            valuesForReading.InterPacketDelay.SetValue(Value.InterPacketDelay, ValueException);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //Riscrivo i valori letti tranne per il canale che prendo quello del Ph. ch. plan
            DLMSPM1AffiliationParams affiliationSettings = new DLMSPM1AffiliationParams();
            affiliationSettings.MaxDurationMinutes = valuesForReading.MaxDurationMinutes.IsValid && valuesForReading.MaxDurationMinutes.Value > 0 ? valuesForReading.MaxDurationMinutes.Value : (byte)30;
            affiliationSettings.InterPacketDelay = valuesForReading.InterPacketDelay.IsValid && valuesForReading.InterPacketDelay.Value > 0 ? valuesForReading.InterPacketDelay.Value : (byte)5;
            affiliationSettings.RFChannel = valuesForWriting.PhysicalChannelInformationPlan.IsValid ? (ushort)valuesForWriting.PhysicalChannelInformationPlan.Value.Content : (ushort)valuesForReading.PhysicalChannelInformationPlan.Value.Content;
            SetValue(affiliationSettings);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.MaxDurationMinutes.SetValue(Value.MaxDurationMinutes, valuesForWriting.PhysicalChannelInformationPlan.ValueException);
            valuesForReading.InterPacketDelay.SetValue(Value.InterPacketDelay, valuesForWriting.PhysicalChannelInformationPlan.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MaxDurationMinutes.Invalidate(exInvalidate);
            valuesForReading.InterPacketDelay.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return string.Format("MaxDurationMinutes:{0},InterPacketDelay:{1}", values.MaxDurationMinutes, values.InterPacketDelay);
        }

        public override DLMSPM1AffiliationParams Value { get; protected set; }

        public override bool IsValid { get { return ValueException is null && Value is not null; } }
    }
}