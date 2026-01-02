using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class PM1PushScheduler2ForDLMSUniTSSamgasWithFiorentiniFwAttribute : PushScheduler2ForUniTSAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_WAKE_UP2_SAMGAS_WITH_FIORENTINI_FW };

        public PM1PushScheduler2ForDLMSUniTSSamgasWithFiorentiniFwAttribute(ITMDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1PushScheduler2ForDLMSUniTSSamgasWithFiorentiniFwAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}