using SACObjects.Communications.Protocols;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Methods.Tecnosystem
{
    public class BatteryChangeTecnosystemPitagoraMethod : BatteryChangeMethod
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.BATTERY_CHANGE_TECNOSYSTEM_PITAGORA };

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(BatteryChangeTecnosystemPitagoraMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public BatteryChangeTecnosystemPitagoraMethod(ITMDevice device)
            : base(CtrObj.SostituzioneBatterie, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            WriteMode = TammDeviceFieldWriteMode.ExecuteByPreparing;
            Value = new BatteryChangeSettings();
        }

        protected override int M1Number
        {
            get
            {
                return 1;
            }
        }

        protected override int M1Type
        {
            get
            {
                return 1;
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
                return 1;
            }
        }

        protected override int M4Type
        {
            get
            {
                return 1;
            }
        }

    }
}
