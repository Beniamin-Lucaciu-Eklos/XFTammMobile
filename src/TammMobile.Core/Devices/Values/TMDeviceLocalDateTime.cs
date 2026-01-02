using System;

namespace TammMobile.Core.Devices
{
    public interface IDeviceLocalDateTime : IDeviceValue<DateTime>
    {
        DateTime ActualLocalDateTimeValue { get; }
    }

    public class DeviceLocalDateTime : TMDeviceValue<DateTime>, IDeviceLocalDateTime
    {
        private long _systemTicksWhenLocalTimeWasRead;

        public DeviceLocalDateTime(IDeviceValues parent)
            : base("LocalDateTime", true)
        {
        }

        protected override void OnValueChanged(object sender, EventArgs e)
        {
            base.OnValueChanged(sender, e);

            _systemTicksWhenLocalTimeWasRead = DateTime.Now.Ticks;
        }

        public DateTime ActualLocalDateTimeValue
        {
            get
            {
                DateTime dtActual = Value.AddTicks(DateTime.Now.Ticks - _systemTicksWhenLocalTimeWasRead);
                return dtActual;
            }
        }
    }
}
