using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Methods.UniTS.General
{
    public class PM1CommutationForUniTSMethod : DLMSMethod<DLMSPM1CommutationScripts>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RADIO_MODULE };

        public PM1CommutationForUniTSMethod(ITMDevice device)
            : base(new byte[] { 0, 0, 10, 0, 0, 255 }, 9, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1CommutationForUniTSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return new Tsm.Dlms.Type.DlmsLongUnsigned((ushort)Value); } }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            if (valuesForWriting.PM1NetworkStatus.Value is null)
                valuesForWriting.PM1NetworkStatus.SetValue(new UniTSPM1NetworkStatusModeFlags());

            SetValue(valuesForWriting.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode) ? DLMSPM1CommutationScripts.FromNonActiveToActive : DLMSPM1CommutationScripts.FromActiveToNonActive);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            UniTSPM1NetworkStatusModeFlags mode = valuesForReading.PM1NetworkStatus.Value ?? new UniTSPM1NetworkStatusModeFlags();
            mode.SetFlag(DLMSPM1NetworkStatusMode.RFMode, valuesForWriting.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode));
            valuesForReading.PM1NetworkStatus.SetValue(mode, ValueException);
        }
    }
}
