using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Valve;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSiconia.Valve
{
    public class ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSSiconiaAttribute : ValveDisconnectControlSingleActionScheduleExecutionTimeBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME_SICONIA };

        public ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSSiconiaAttribute(ITMDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSSiconiaAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsArray(
                    new Tsm.Dlms.Type.DlmsStruct(
                        new Tsm.Dlms.Type.DlmsOctetString(DefaultTime),
                        new Tsm.Dlms.Type.DlmsOctetString(DefaultDate)));
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(new DateTime(2022, 1, 1, 0, 0, 1));
        }

        protected byte[] DefaultDate => new byte[] { 0x07, (byte)0xE6, 0x1, 0x1, 0x4 }; //2022-01-01

        protected byte[] DefaultTime => new byte[] { 0, 0, 0, 1 };//00:01

        protected int DefaultYear => 2022;
    }
}
