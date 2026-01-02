using SACObjects.Communications.Protocols;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Methods.MeterItalia
{
    public class MeterItaliaEcor4F4BatteryChangeMethod : BatteryChangeMethod
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.BATTERY_CHANGE_METERITALIA_ECOR4_F4 };

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MeterItaliaEcor4F4BatteryChangeMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public MeterItaliaEcor4F4BatteryChangeMethod(ITMDevice device)
            : base(CtrObj.SostituzioneBatterie, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            WriteMode = TammDeviceFieldWriteMode.ExecuteByPreparing;
            Value = new BatteryChangeSettings();
        }

        protected override int M1Number
        {
            get
            {
                return 2;
            }
        }

        protected override int M1Type
        {
            get
            {
                return 6;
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
                return BATTERY_NOT_IMPLEMENTED;
            }
        }

        protected override int M4Type
        {
            get
            {
                return BATTERY_NOT_IMPLEMENTED;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            BatteryChangeSettings newValue = new BatteryChangeSettings();
            newValue.Add(DeviceBattery.M1, new BatteryInfo(true));
            SetValue(newValue);
        }
    }
}
