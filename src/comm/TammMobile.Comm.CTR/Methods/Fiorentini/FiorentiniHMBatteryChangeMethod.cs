using SACObjects.Communications.Protocols;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Methods.Fiorentini
{
    public class FiorentiniHMBatteryChangeMethod : BatteryChangeMethod
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.BATTERY_CHANGE_FIORENTINI_HM };

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniHMBatteryChangeMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public FiorentiniHMBatteryChangeMethod(ITMDevice device)
            : base(CtrObj.SostituzioneBatterie, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            WriteMode = TammDeviceFieldWriteMode.ExecuteByPreparing;
            Value = new BatteryChangeSettings();
        }

        protected override int M1Number
        {
            get
            {
                return Value.ContainsKey(DeviceBattery.M1) && Value[DeviceBattery.M1] != null ? 1 : 0;
            }
        }

        protected override int M1Type
        {
            get
            {
                return Value.ContainsKey(DeviceBattery.M1) && Value[DeviceBattery.M1] != null ? 1 : 0;
            }
        }

        protected override int M2Number
        {
            get
            {
                return BATTERY_NOT_IMPLEMENTED;
            }
        }

        protected override int M2Type
        {
            get
            {
                return BATTERY_NOT_IMPLEMENTED;
            }
        }

        protected override int M3Number
        {
            get
            {
                return BATTERY_NOT_IMPLEMENTED;
            }
        }

        protected override int M3Type
        {
            get
            {
                return BATTERY_NOT_IMPLEMENTED;
            }
        }

        protected override int M4Number
        {
            get
            {
                return Value.ContainsKey(DeviceBattery.M4) && Value[DeviceBattery.M4] != null ? 1 : 0;
            }
        }

        protected override int M4Type
        {
            get
            {
                return Value.ContainsKey(DeviceBattery.M4) && Value[DeviceBattery.M4] != null ? 1 : 0;
            }
        }

    }
}
