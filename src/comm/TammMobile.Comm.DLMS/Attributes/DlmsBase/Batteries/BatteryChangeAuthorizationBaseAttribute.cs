using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Batteries
{
    public abstract class BatteryChangeAuthorizationBaseAttribute : DLMSAttribute<DLMSBatteryChangeAuthorization>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.BATTERY_CHANGE };
        private const byte Battery0AuthFlag = 1;
        private const byte Battery1AuthFlag = 2;

        public BatteryChangeAuthorizationBaseAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 94, 39, 14, 255 }, 3, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            object[] values = (object[])value;

            var authorization = new DLMSBatteryChangeAuthorization();
            authorization.AuthorizationFlags = (byte)values[0];
            authorization.Duration = (ushort)values[1];

            SetValue(authorization);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            DLMSBatteryChangeAuthorization newValue = new DLMSBatteryChangeAuthorization();

            BatteryChangeSettings settingsToWrite = valuesForWriting.BatteryChangeSettings.Value;

            if (settingsToWrite.ContainsKey(DeviceBattery.Battery0) && settingsToWrite[DeviceBattery.Battery0].Authorization)
                newValue.AuthorizationFlags += Battery0AuthFlag;
            else if (settingsToWrite.ContainsKey(DeviceBattery.Battery1) && settingsToWrite[DeviceBattery.Battery1].Authorization)
                newValue.AuthorizationFlags += Battery1AuthFlag;

            newValue.Duration = settingsToWrite.OperationDurationTotalMinutes;

            SetValue(newValue);
        }

        public override abstract Tsm.Dlms.Type.DlmsData TypedValue { get; }

        public override DLMSBatteryChangeAuthorization Value { get; protected set; }
    }
}