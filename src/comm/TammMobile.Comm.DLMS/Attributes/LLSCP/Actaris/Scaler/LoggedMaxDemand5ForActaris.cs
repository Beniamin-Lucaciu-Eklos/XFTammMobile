using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris
{
    public class LoggedMaxDemand5ForActaris : LoggedMaxDemandAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.LOGGED_MAX_DEMAND };

        public LoggedMaxDemand5ForActaris(ITMDevice device)
            : base(new byte[] { 0, 0, 98, 133, 65, 255 }, 7, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LoggedMaxDemand5ForActaris), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LoggedMaxDemand5.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LoggedMaxDemand5.Invalidate(exInvalidate);
        }

    }
}