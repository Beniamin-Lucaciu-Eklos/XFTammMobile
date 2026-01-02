using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Firmware
{
    public abstract class FirmwareVersionAttribute : DLMSOctetStringAttribute
    {
        public FirmwareVersionAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] bytes = (byte[])value;
            SetValue(string.Format("{0:00}{1:00}", bytes[0], bytes[1]));
        }
    }
}
