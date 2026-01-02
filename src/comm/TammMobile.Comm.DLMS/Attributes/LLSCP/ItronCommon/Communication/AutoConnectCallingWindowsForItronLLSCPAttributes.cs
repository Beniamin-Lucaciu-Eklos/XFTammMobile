using System;
using System.Globalization;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCommon.Communication
{
    public abstract class AutoConnectCallingWindowBaseForItronLLSCPAttribute : DLMSAttribute<DLMSWindowElement>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WAKE_UP1 };

        public AutoConnectCallingWindowBaseForItronLLSCPAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected abstract IDeviceValue<TimeSpan?> GetManagedAwakeningTime(IDeviceValues values);

        protected override void OnAcquireValue(object value)
        {
            DlmsData[] dlmsData = (DlmsData[])value;

            DLMSDateTime dtStart = new DLMSDateTime(((DlmsOctetString)dlmsData[0]).Value);
            DLMSDateTime dtEnd = new DLMSDateTime(((DlmsOctetString)dlmsData[1]).Value);

            if (IsAwakeningTimeSpecified(dtStart) && IsAwakeningTimeSpecified(dtEnd))
                SetValue(new DLMSWindowElement(dtStart, dtEnd));
            else
                SetValue(null);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            Duration = valuesForWriting.WakeUpDurationMinutes.Value ?? valuesForWriting.Model.WakeUpDurationMinutesOrDefault;
            SetValue(Duration, GetManagedAwakeningTime(valuesForWriting).Value);
        }

        protected void SetValue(int wakeUpDurationMinutes, TimeSpan? time)
        {
            DLMSWindowElement we;

            if (time is not null)
                we = DLMSWindowElement.CreateForEveryDay(time.Value, wakeUpDurationMinutes);
            else
                we = CreateDisabledWindow();

            base.SetValue(we);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                Tsm.Dlms.Type.DlmsData startTimeOctets = Value.StartTime.GetBytes().ToOctetString();
                Tsm.Dlms.Type.DlmsData endTimeOctets = Value.EndTime.GetBytes().ToOctetString();
                Tsm.Dlms.Type.DlmsData weStructure = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[] { startTimeOctets, endTimeOctets });
                return weStructure;
            }
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            GetManagedAwakeningTime(valuesForReading).SetValue(IsValid ? Value.IfNotNull(x => x.AsTimeSpan) : null);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            GetManagedAwakeningTime(valuesForReading).SetValue(GetManagedAwakeningTime(valuesForWriting).Value, GetManagedAwakeningTime(valuesForWriting).ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            GetManagedAwakeningTime(valuesForReading).Invalidate(exInvalidate);
        }

        private bool IsAwakeningTimeSpecified(DLMSDateTime dt)
        {
            bool isSpecified = !dt.Missing.HasFlag(DLMSDateTimesMissing.Hour)
                                && !dt.Missing.HasFlag(DLMSDateTimesMissing.Minute);
            return isSpecified;
        }

        private DLMSWindowElement CreateDisabledWindow()
        {
            DLMSDateTime startTime = new DLMSDateTime(null, null, null, null, null, null, 0, false, ClockStatuses.NotSpecified);
            DLMSDateTime endTime = new DLMSDateTime(null, null, null, null, null, null, 0, false, ClockStatuses.NotSpecified);
            DLMSWindowElement windowElement = new DLMSWindowElement(startTime, endTime);
            return windowElement;
        }

        private TimeSpan? WindowStartValue
        {
            get
            {
                TimeSpan? firstValue = Value.IfNotNull(x => new TimeSpan(x.StartTime.Value.Hour, x.StartTime.Value.Minute, x.StartTime.Value.Second));
                return firstValue;
            }
        }

        private TimeSpan? WindowEndValue
        {
            get
            {
                TimeSpan? endValue = Value.IfNotNull(x => new TimeSpan(x.EndTime.Value.Hour, x.EndTime.Value.Minute, x.EndTime.Value.Second));
                return endValue;
            }
        }

        protected int WindowDurationOrDefault(IDeviceModel model)
        {
            int duration;

            TimeSpan? startValue = WindowStartValue;
            TimeSpan? endValue = WindowEndValue;

            if (startValue is not null && endValue is not null)
                duration = Convert.ToInt32((endValue.Value - startValue.Value).TotalMinutes, CultureInfo.InvariantCulture);
            else
                duration = model.WakeUpDurationMinutesOrDefault;

            return duration;
        }

        public override DLMSWindowElement Value { get; protected set; }

        protected int Duration { get; private set; }
    }

    public class AutoConnectCallingWindow1ForItronLLSCPAttribute : AutoConnectCallingWindowBaseForItronLLSCPAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WAKE_UP1 };

        public AutoConnectCallingWindow1ForItronLLSCPAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 25, 11, 128, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectCallingWindow1ForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<TimeSpan?> GetManagedAwakeningTime(IDeviceValues values)
        {
            return values.AwakeningTime1;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            bool sacCommunicationEnabled = valuesForWriting.IsSacCommunicationEnabled.Value;

            if (sacCommunicationEnabled)
                base.SetValue(valuesForReading, valuesForWriting);
            else
                SetValue(Duration, null);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            base.OnAcknowledgeReading(valuesForReading);
            valuesForReading.WakeUpDurationMinutes.SetValue(IsValid ? WindowDurationOrDefault(valuesForReading.Model) : (int?)null, ValueException);

            bool isItronAutoConnectModeEnabled = Value is not null;
            bool isAutoConnectModeEnabled = valuesForReading.IsSacCommunicationEnabled.IsValid ? valuesForReading.IsSacCommunicationEnabled.Value : true;
            valuesForReading.IsSacCommunicationEnabled.SetValue(isItronAutoConnectModeEnabled && isAutoConnectModeEnabled);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            base.OnAcknowledgeWriting(valuesForReading, valuesForWriting);
            valuesForReading.WakeUpDurationMinutes.SetValue(Duration, ValueException);
            valuesForReading.IsSacCommunicationEnabled.SetValue(valuesForWriting.IsSacCommunicationEnabled.Value, valuesForWriting.IsSacCommunicationEnabled.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            base.InvalidateReading(exInvalidate, valuesForReading);
            valuesForReading.WakeUpDurationMinutes.Invalidate(exInvalidate);
            valuesForReading.IsSacCommunicationEnabled.Invalidate(exInvalidate);
        }
    }

    public class AutoConnectCallingWindow2ForItronLLSCPAttribute : AutoConnectCallingWindowBaseForItronLLSCPAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WAKE_UP2 };

        public AutoConnectCallingWindow2ForItronLLSCPAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 25, 12, 128, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectCallingWindow2ForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<TimeSpan?> GetManagedAwakeningTime(IDeviceValues values)
        {
            return values.AwakeningTime2;
        }
    }

    public class AutoConnectCallingWindow3ForItronLLSCPAttribute : AutoConnectCallingWindowBaseForItronLLSCPAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WAKE_UP3 };

        public AutoConnectCallingWindow3ForItronLLSCPAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 25, 13, 128, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectCallingWindow3ForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<TimeSpan?> GetManagedAwakeningTime(IDeviceValues values)
        {
            return values.AwakeningTime3;
        }
    }

    public class AutoConnectCallingWindow4ForItronLLSCPAttribute : AutoConnectCallingWindowBaseForItronLLSCPAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WAKE_UP4 };

        public AutoConnectCallingWindow4ForItronLLSCPAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 25, 14, 128, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectCallingWindow4ForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<TimeSpan?> GetManagedAwakeningTime(IDeviceValues values)
        {
            return values.AwakeningTime4;
        }
    }

    public class AutoConnectCallingWindow5ForItronLLSCPAttribute : AutoConnectCallingWindowBaseForItronLLSCPAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WAKE_UP5 };

        public AutoConnectCallingWindow5ForItronLLSCPAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 25, 15, 128, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectCallingWindow5ForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<TimeSpan?> GetManagedAwakeningTime(IDeviceValues values)
        {
            return values.AwakeningTime5;
        }
    }
}