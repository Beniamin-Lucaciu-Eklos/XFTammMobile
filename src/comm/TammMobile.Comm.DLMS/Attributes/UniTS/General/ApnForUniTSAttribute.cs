using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class ApnForUniTSAttribute : ApnBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN };

        public ApnForUniTSAttribute(ITMDevice device)
            : this(new byte[] { 0, 0, 25, 4, 0, 255 }, 45, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public ApnForUniTSAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            ModelParams = modelParams;
        }

        public TammDeviceFieldModelParam[] ModelParams { get; }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ApnForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
