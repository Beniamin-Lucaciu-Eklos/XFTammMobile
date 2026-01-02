using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPM1AffiliationStatusAttribute : IEC21StringAttribute
    {
        private const string _affiliationValue = "1";
        private const string _notAffiliationValue = "0";

        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_AFFILIATION };

        public IEC21MetersitPM1AffiliationStatusAttribute(ITMDevice device)
            : base("7003", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPM1AffiliationStatusAttribute), SupportedModelParams);
        }

        public override IEC21TypedValue TypedValue => new IEC21TypedValue() { { Register, Value } };

        protected override void OnAcquireValue(string[] value)
        {
            base.OnAcquireValue(value);

            SetValue(Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            var networkFlags = new UniTSPM1NetworkStatusModeFlags();
            bool RFMode = valuesForReading.PM1NetworkStatus.Value?.GetFlag(DLMSPM1NetworkStatusMode.RFMode) ?? false;
            networkFlags.SetFlag(DLMSPM1NetworkStatusMode.RFMode, RFMode);
            networkFlags.SetFlag(DLMSPM1NetworkStatusMode.InAffilazione, _affiliationValue.Equals(Value, StringComparison.InvariantCultureIgnoreCase));
            valuesForReading.PM1NetworkStatus.SetValue(networkFlags);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            if (valuesForWriting.PM1NetworkStatus.Value is null)
                valuesForWriting.PM1NetworkStatus.SetValue(new UniTSPM1NetworkStatusModeFlags());

            SetValue(valuesForWriting.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.InAffilazione) ? _affiliationValue : _notAffiliationValue);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            UniTSPM1NetworkStatusModeFlags mode = valuesForReading.PM1NetworkStatus.Value;
            if (mode is null)
                mode = new UniTSPM1NetworkStatusModeFlags();
            mode.SetFlag(DLMSPM1NetworkStatusMode.InAffilazione, valuesForWriting.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.InAffilazione));
            valuesForReading.PM1NetworkStatus.SetValue(mode, ValueException);
        }
    }
}
