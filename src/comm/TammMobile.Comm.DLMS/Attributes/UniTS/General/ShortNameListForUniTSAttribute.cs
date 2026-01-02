using TammMobile.Comm.Dlms.Maps;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    //TMBL [GME_CODE_REVIEW] [ShortName] Read map from device
    public class ShortNameListForUniTSAttribute : DLMSAttribute<bool>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SHORT_NAME_MAP };

        public ShortNameListForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 40, 0, 0, 255 }, 2, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ShortNameListForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        //TMBL [GME_CODE_REVIEW] [ShortName] 
        protected override DlmsAttributeDescriptor OnAttributeCreation(byte[] obis, ushort classId, byte id)
        {
            ushort dlmsShortName = DLMSShortNameMap.MapShortName;
            return new DlmsAttributeDescriptor(classId, id, dlmsShortName, obis);
        }

        protected override void OnAcquireValue(object value)
        {
            DlmsData[] data = (DlmsData[])value;

            //TMBL [GME_CODE_REVIEW] [ShortName] Save map
            DLMSShortNameMap.Instance.StoreMapIfNeeded(Device, data);
        }

        public override bool Value { get; protected set; }
    }
}
