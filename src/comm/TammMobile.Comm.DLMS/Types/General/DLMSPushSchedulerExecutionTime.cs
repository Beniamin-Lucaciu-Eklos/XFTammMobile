using System;
using System.Collections.Generic;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.General
{
    public class DLMSPushSchedulerExecutionTime
    {
        protected static readonly byte[] DefaultDateUnspecified = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF };
        protected static readonly byte[] DefaultTimeUnspecified = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF };
        protected const byte NotSpecifiedValue = 0xFF;

        protected virtual byte[] DateUnspecified => DefaultDateUnspecified;
        protected virtual byte[] TimeUnspecified => DefaultTimeUnspecified;


        public DLMSPushSchedulerExecutionTime(PushSchedulerExecutionTime et)
        {
            if (et is not null && et.IsValid())
            {
                Initialize(et);
            }
            else
            {
                Initialize(DateUnspecified, TimeUnspecified);
            }
        }

        public DLMSPushSchedulerExecutionTime(byte[] date, byte[] time)
        {
            if (date != null && time != null && date.Length == 5 && time.Length == 4)
            {
                Initialize(date, time);
            }
            else
            {
                Initialize(DateUnspecified, TimeUnspecified);
            }
        }

        private void Initialize(PushSchedulerExecutionTime et)
        {
            Value = et;

            BytesDate = new byte[]
            {
                (byte)(et.Year ?? NotSpecifiedValue),
                (byte)(et.Month ?? NotSpecifiedValue),
                (byte)(et.DayOfMonth ?? NotSpecifiedValue),
                (byte)(et.DayOfWeek ?? NotSpecifiedValue)
            };

            BytesTime = new byte[]
            {
                (byte)(et.AwakeningTime?.Hours ?? NotSpecifiedValue),
                (byte)(et.AwakeningTime?.Minutes ?? NotSpecifiedValue),
                0x00, // Assuming seconds and hundredths of a second are not specified
                0x00
            };
        }

        private void Initialize(byte[] date, byte[] time)
        {
            Value = new PushSchedulerExecutionTime();

            BytesDate = date;
            BytesTime = time;

            DlmsOctetString dDLMS;

            if (date[0] == 0 && date[1] == 0 && date[2] == 0 && date[3] == 0 && date[4] == 0)
            {
                dDLMS = new DlmsOctetString(DateUnspecified);
            }
            else
            {
                var month = date[2];
                var dayOfMonth = date[3];
                var dayOfWeek = date[4];

                dDLMS = new DlmsOctetString(date[0], date[1], month, dayOfMonth, dayOfWeek);
            }

            var tDLMS = new DlmsTime(time);

            Value.Year = 0;
            if (date[0] != NotSpecifiedValue && date[1] != NotSpecifiedValue)
                Value.Year = (uint)(dDLMS.Value[0] << 8 | dDLMS.Value[1]);

            switch (dDLMS.Value[2])
            {
                case 0xFD:
                    Value.Month = 14;
                    break;

                case 0xFE:
                    Value.Month = 13;
                    break;

                case NotSpecifiedValue:
                    Value.Month = 0;
                    break;

                default:
                    Value.Month = dDLMS.Value[2];
                    break;
            }

            switch (dDLMS.Value[3])
            {
                case 0xFD:
                    Value.DayOfMonth = 32;
                    break;

                case 0xFE:
                    Value.DayOfMonth = 33;
                    break;

                case NotSpecifiedValue:
                    Value.DayOfMonth = 0;
                    break;

                default:
                    Value.DayOfMonth = dDLMS.Value[3];
                    break;
            }

            switch (dDLMS.Value[4])
            {
                case 0xD8:
                    Value.DayOfWeek = 8;
                    break;

                case 0xD7:
                    Value.DayOfWeek = 9;
                    break;

                case 0xD6:
                    Value.DayOfWeek = 10;
                    break;

                case 0xDC:
                    Value.DayOfWeek = 11;
                    break;

                case 0xDE:
                    Value.DayOfWeek = 12;
                    break;

                case NotSpecifiedValue:
                    Value.DayOfWeek = 0;
                    break;

                default:
                    Value.DayOfWeek = dDLMS.Value[4];
                    break;
            }

            if (tDLMS.Value.Hour == NotSpecifiedValue && tDLMS.Value.Minute == NotSpecifiedValue)
                Value.AwakeningTime = new TimeSpan(0, 0, 0);
            else
                Value.AwakeningTime = new TimeSpan(tDLMS.Value.Hour, tDLMS.Value.Minute, 0);
        }

        public virtual DlmsStruct GetTypedValue()
        {
            DlmsData typedTime = GetTsmTime().ToOctetString();
            DlmsData typedDate = GetTsmDate().ToOctetString();

            DlmsStruct typedStructure = new DlmsStruct(typedTime, typedDate);

            return typedStructure;
        }

        private byte[] GetTsmTime()
        {
            if (BytesTime == TimeUnspecified)
            {
                return new DlmsTime(TimeUnspecified).ToDlmsByteArray();
            }
            else if (Value is not null && Value.AwakeningTime is not null)
            {
                return new DlmsTime((byte)Value.AwakeningTime.Value.Hours, (byte)Value.AwakeningTime.Value.Minutes, 0, 0).ToDlmsByteArray();
            }
            else
                return null;
        }

        private byte[] GetTsmDate()
        {
            byte[] year = new byte[] { NotSpecifiedValue, NotSpecifiedValue };
            byte month = NotSpecifiedValue;
            byte dayOfMonth = NotSpecifiedValue;
            byte dayOfWeek = NotSpecifiedValue;

            if (Value is not null)
            {
                if (Value.Year != 0)
                {
                    year = BitConverter.GetBytes((ushort)Value.Year.Value);
                }

                if (Value.Month != 0)
                {
                    if (Value.Month == 14)
                        month = (byte)DlmsDateTimeConstants.Month.DaylightSavingsEnd;
                    else if (Value.Month == 13)
                        month = (byte)DlmsDateTimeConstants.Month.DaylightSavingsBegin;
                    else
                        month = (byte)(DlmsDateTimeConstants.Month)Value.Month;
                }

                if (Value.DayOfMonth != 0)
                {
                    if (Value.DayOfMonth == 32)
                        dayOfMonth = 0xFD;
                    else if (Value.DayOfMonth == 33)
                        dayOfMonth = 0xFE;
                    else
                        dayOfMonth = (byte)Value.DayOfMonth;
                }

                if (Value.DayOfWeek != 0)
                {
                    if (Value.DayOfWeek == 8)
                        dayOfWeek = (byte)(DlmsDateTimeConstants.DayOfWeek)0xD8;
                    else if (Value.DayOfWeek == 9)
                        dayOfWeek = (byte)(DlmsDateTimeConstants.DayOfWeek)0xD7;
                    else if (Value.DayOfWeek == 10)
                        dayOfWeek = (byte)(DlmsDateTimeConstants.DayOfWeek)0xD6;
                    else if (Value.DayOfWeek == 11)
                        dayOfWeek = (byte)(DlmsDateTimeConstants.DayOfWeek)0xDC;
                    else if (Value.DayOfWeek == 12)
                        dayOfWeek = (byte)(DlmsDateTimeConstants.DayOfWeek)0xDE;
                    else
                        dayOfWeek = (byte)(DlmsDateTimeConstants.DayOfWeek)Value.DayOfWeek;
                }
            }

            return new byte[] { year[0], year[1], month, dayOfMonth, dayOfWeek };
        }

        public PushSchedulerExecutionTime Value { get; protected set; }

        public IEnumerable<byte> BytesDate { get; protected set; }
        public IEnumerable<byte> BytesTime { get; protected set; }

        public bool IsSpecified()
        {
            bool isValidForBaseCheck = Value is not null && Value.IsValid() && BytesDate is not null &&
                BytesTime is not null;

            if (!isValidForBaseCheck)
                return false;

            int i = 0;
            bool isSpecified = false;
            foreach (byte b in BytesDate)
            {
                if (b != DateUnspecified[i])
                {
                    isSpecified = true;
                    break;
                }
                i += 1;
            }

            if (!isSpecified)
            {
                i = 0;
                foreach (byte b in BytesTime)
                {
                    if (b != TimeUnspecified[i])
                    {
                        isSpecified = true;
                        break;
                    }
                    i += 1;
                }
            }

            return isSpecified;
        }

        public override string ToString()
        {
            var dtBytes = BytesDate;
            if (dtBytes is null)
            {
                byte[] tsmDate = GetTsmDate();
                dtBytes = tsmDate is not null ? tsmDate : null;
            }

            var timeBytes = BytesTime;
            if (timeBytes is null)
            {
                byte[] tsmTime = GetTsmTime();
                timeBytes = tsmTime is not null ? tsmTime : null;
            }

            return string.Format("DLMSPushSchedulerExecutionTime : Date:{0}, Time:{1}", dtBytes.ValueToString(), timeBytes.ValueToString());
        }
    }
}
