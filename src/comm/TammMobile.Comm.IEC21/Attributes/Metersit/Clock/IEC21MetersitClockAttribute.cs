using System;
using System.Globalization;
using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Clock
{
    public class IEC21MetersitClockAttribute : IEC21TMDeviceField<DateTime>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CLOCK_DATE_TIME };

        public IEC21MetersitClockAttribute(ITMDevice device)
            : base("6", 2, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitClockAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            int secondsFromMidnight = Convert.ToInt32(value[0], CultureInfo.InvariantCulture);
            int daysFromGenesis = Convert.ToInt32(value[1], CultureInfo.InvariantCulture);

            DateTime dtValue = Constants.MetersitDomusNextGenesisDateTime.AddDays(daysFromGenesis).Date.AddSeconds(secondsFromMidnight);

            SetValue(dtValue);
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                DateTime dtGenesis = Constants.MetersitDomusNextGenesisDateTime;
                DateTime dtValue = Value;

                string secondsFromMidnight = string.Format(CultureInfo.InvariantCulture, "{0}", dtValue.ToTotalSecondsFromMidnight());
                string daysFrom2010 = string.Format(CultureInfo.InvariantCulture, "{0}", (dtValue.Date - dtGenesis.Date).TotalDays);

                var reg = int.Parse(Register, CultureInfo.InvariantCulture);

                IEC21TypedValue tv = new IEC21TypedValue();
                tv.Add($"{reg + 1}", daysFrom2010);
                tv.Add(Register, secondsFromMidnight);

                return tv;
            }
        }

        public override DateTime Value { get; protected set; }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.LocalDateTime.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LocalDateTime.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.LocalDateTime.SetValue(valuesForWriting.LocalDateTime.Value, valuesForWriting.LocalDateTime.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LocalDateTime.Invalidate(exInvalidate);
        }
    }
}