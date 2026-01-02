using System;
using System.Globalization;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes
{
    public class DLMSTimeAttribute : DLMSAttribute<TimeSpan>
    {
        public DLMSTimeAttribute(DLMSDateTimeProtocolMode protocolMode, byte[] obis, ushort classId, byte id, ITMDevice device)
            : this(protocolMode, obis, classId, id, device, MicroOperationParam.Unassigned)
        {
        }

        public DLMSTimeAttribute(DLMSDateTimeProtocolMode protocolMode, byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
            ProtocolMode = protocolMode;
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                switch (ProtocolMode)
                {
                    case DLMSDateTimeProtocolMode.AsDateTimeFormat:
                        return new Tsm.Dlms.Type.DlmsTime((byte)Value.Hours, (byte)Value.Minutes, (byte)Value.Seconds, 0);

                    case DLMSDateTimeProtocolMode.AsOctetString:
                        return new DLMSDateTime(Value, DLMSDateTimeFormat.Time).GetBytes().ToOctetString();

                    case DLMSDateTimeProtocolMode.AsSecondsInUShort:
                        return new Tsm.Dlms.Type.DlmsLongUnsigned(Convert.ToUInt16(Value.TotalSeconds, CultureInfo.InvariantCulture));

                    case DLMSDateTimeProtocolMode.AsSecondsInUInt:
                        return new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(Convert.ToUInt32(Value.TotalSeconds, CultureInfo.InvariantCulture));

                    case DLMSDateTimeProtocolMode.AsHourTimeFormat:
                        return new Tsm.Dlms.Type.DlmsTime((byte)Value.Hours, 0, 0, 0);

                    case DLMSDateTimeProtocolMode.AsHourOctectsTimeFormat:
                        return new DLMSDateTime(Value, DLMSDateTimeFormat.Time).GetBytes().ToOctetString();

                    default:
                        throw new ArgumentException("ProtocolMode " + ProtocolMode.ToString());
                }
            }
        }

        protected override void OnAcquireValue(object value)
        {
            if (ReadMode != TammDeviceFieldReadMode.None)
            {
                switch (ProtocolMode)
                {
                    case DLMSDateTimeProtocolMode.AsDateTimeFormat:
                    case DLMSDateTimeProtocolMode.AsOctetString:
                        Tsm.Dlms.Type.DlmsTimeValue dlmsTimeValue = (Tsm.Dlms.Type.DlmsTimeValue)value;
                        SetValue(new TimeSpan(dlmsTimeValue.Hour, dlmsTimeValue.Minute, dlmsTimeValue.Second));
                        break;

                    case DLMSDateTimeProtocolMode.AsSecondsInUShort:
                        SetValue(TimeSpan.FromSeconds((ushort)value));
                        break;

                    case DLMSDateTimeProtocolMode.AsHourTimeFormat:
                        SetValue(TimeSpan.FromHours((byte)value));
                        break;

                    case DLMSDateTimeProtocolMode.AsHourOctectsTimeFormat:
                        byte[] timeArrayValue = (byte[])value;
                        SetValue(TimeSpan.FromHours(timeArrayValue[0]));

                        break;

                    default:
                        throw new ArgumentException("ProtocolMode " + ProtocolMode.ToString());
                }
            }
            else
            {
                throw new InvalidOperationException();
            }
        }

        public override TimeSpan Value { get; protected set; }

        public DLMSDateTimeProtocolMode ProtocolMode { get; protected set; }
    }
}
