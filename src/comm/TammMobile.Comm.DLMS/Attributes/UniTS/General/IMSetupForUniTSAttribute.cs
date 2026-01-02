using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Values;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class IMSetupForUniTSAttribute : DLMSAttribute<DLMSIMSetupInfo>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.IM_SETUP };

        public IMSetupForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 94, 39, 30, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DLMSIMSetupInfo();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IMSetupForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{
                        new Tsm.Dlms.Type.DlmsUnsigned((byte)Value.Permission),
                        new Tsm.Dlms.Type.DlmsDoubleLongUnsigned((uint)Value.ScheduledTime),
                        new Tsm.Dlms.Type.DlmsLongUnsigned((ushort)Value.PresetDuration) });
            }
        }

        protected override void OnAcquireValue(object value)
        {
            object[] imSetupStructure = (object[])value;

            DlmsUnsigned permissions = (DlmsUnsigned)imSetupStructure[0];
            DlmsDoubleLongUnsigned scheduledTime = (DlmsDoubleLongUnsigned)imSetupStructure[1];
            DlmsLongUnsigned presetDuration = (DlmsLongUnsigned)imSetupStructure[2];

            this.Value.Permission = (DLMSIMSetupPermissionFlags)permissions.Value;
            this.Value.ScheduledTime = scheduledTime.Value;
            this.Value.PresetDuration = presetDuration.Value;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.IMSetupPermissions.SetValue(this.Value);
        }

        public override DLMSIMSetupInfo Value { get; protected set; }
    }
}