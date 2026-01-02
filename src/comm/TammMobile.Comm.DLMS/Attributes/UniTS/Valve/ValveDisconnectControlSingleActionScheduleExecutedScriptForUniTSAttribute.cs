using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Valve
{
    public class ValveDisconnectControlSingleActionScheduleExecutedScriptForUniTSAttribute : DLMSUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT };

        private static readonly ushort CloseValveScriptID = 3;
        private static readonly ushort OpenValveScriptID = 2;
        private static readonly byte[] Obis = new byte[] { 0, 0, 10, 0, 106, 255 };

        public ValveDisconnectControlSingleActionScheduleExecutedScriptForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 15, 0, 1, 255 }, 22, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveDisconnectControlSingleActionScheduleExecutedScriptForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{
                                                    new Tsm.Dlms.Type.DlmsOctetString(Obis),
                                                    new Tsm.Dlms.Type.DlmsLongUnsigned(Value)
                });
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
            SetValue(valuesForWriting.ValveState.Value ? OpenValveScriptID : CloseValveScriptID);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            // nothing to do here
        }
    }
}
