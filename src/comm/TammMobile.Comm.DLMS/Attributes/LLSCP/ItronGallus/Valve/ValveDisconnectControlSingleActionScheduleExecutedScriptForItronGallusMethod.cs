using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronGallus.Valve
{
    public class ValveDisconnectControlSingleActionScheduleExecutedScriptForItronGallusMethod : DLMSUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_CLOSING };

        private static readonly ushort CloseValveScriptID = 3;
        private static readonly ushort OpenValveScriptID = 2;
        private static readonly byte[] Obis = new byte[] { 0, 0, 10, 0, 106, 255 };

        public ValveDisconnectControlSingleActionScheduleExecutedScriptForItronGallusMethod(ITMDevice device)
            : base(new byte[] { 0, 0, 15, 0, 1, 255 }, 22, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveDisconnectControlSingleActionScheduleExecutedScriptForItronGallusMethod), SupportedMicroOpeParam, SupportedModelParams);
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
            // nothing to do here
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
