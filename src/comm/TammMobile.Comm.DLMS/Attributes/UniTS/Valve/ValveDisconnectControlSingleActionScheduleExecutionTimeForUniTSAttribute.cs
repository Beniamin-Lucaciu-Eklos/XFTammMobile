using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Valve;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Valve
{
    public class ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSAttribute : ValveDisconnectControlSingleActionScheduleExecutionTimeBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME };

        public ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSAttribute(ITMDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsArray(
                    new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{
                        new Tsm.Dlms.Type.DlmsOctetString(new byte[] { 8, 0, 0, 0 }), //08:00
                        new Tsm.Dlms.Type.DlmsOctetString(new byte[] { 0x07, 0xE7, 0x1, 0x1, 0xFF}) })); //2023-01-01
            }
        }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            if (valuesForWriting.ValveState.Value)
            {
                valuesForReading.ValveControlState.SetValue(ValveControlStateValue.ReadyForReconnection);
            }
            else
            {
                valuesForReading.ValveState.SetValue(false);
                valuesForReading.ValveControlState.SetValue(ValveControlStateValue.Disconnected);
            }

        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(new DateTime(2023, 1, 1, 0, 0, 0));
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            // nothing to do here
        }

        public override DateTime Value { get; protected set; }
    }
}
