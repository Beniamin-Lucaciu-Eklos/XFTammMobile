using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronGallus.Valve
{
    public class ValveDisconnectControlSingleActionScheduleExecutionTimeForItronGallusMethod : DLMSAttribute<DateTime>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_CLOSING };

        private static readonly DateTime ExecutionTime = new DateTime(2000, 1, 1, 0, 0, 1);

        public ValveDisconnectControlSingleActionScheduleExecutionTimeForItronGallusMethod(ITMDevice device)
            : base(new byte[] { 0, 0, 15, 0, 1, 255 }, 22, 4, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveDisconnectControlSingleActionScheduleExecutionTimeForItronGallusMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsArray(
                    new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{
                        new Tsm.Dlms.Type.DlmsOctetString(new byte[] { 0, 0, 0, 0 }), //00:00
                        new Tsm.Dlms.Type.DlmsOctetString(new byte[] { 0x07, 0xD0, 0x1, 0x1, 0xFF}) })); //2000-01-01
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
            SetValue(new DateTime(2000, 1, 1, 0, 0, 0));
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            // nothing to do here
        }

        public override DateTime Value { get; protected set; }
    }
}
