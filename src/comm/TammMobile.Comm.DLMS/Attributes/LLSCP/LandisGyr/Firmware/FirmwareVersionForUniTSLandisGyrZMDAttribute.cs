using TammMobile.Comm.Dlms.Maps;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Firmware
{
    public class FirmwareVersionForUniTSLandisGyrZMDAttribute : DLMSOctetStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW };

        public FirmwareVersionForUniTSLandisGyrZMDAttribute(ITMDevice device)
            : base(new byte[] { 1, 0, 0, 2, 0, 255 }, 1, 2, device)
        {
        }

        //TMBL [GME_CODE_REVIEW] [ShortName] FirmwareShortName is not safe
        protected override DlmsAttributeDescriptor OnAttributeCreation(byte[] obis, ushort classId, byte id)
        {
            ushort dlmsShortName = DLMSShortNameMap.FirmwareShortName;
            return new DlmsAttributeDescriptor(classId, id, dlmsShortName, obis);
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FirmwareVersionForUniTSLandisGyrZMDAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            base.OnAcquireValue(value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.FirmwareVersion.SetValue(Value, ValueException);
        }
    }
}
