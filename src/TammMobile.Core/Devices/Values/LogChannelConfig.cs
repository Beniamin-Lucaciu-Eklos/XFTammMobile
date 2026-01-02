using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices.Values
{
    public class LogChannelConfig
    {
        public LogChannelConfig()
        {
        }

        public LogChannelConfig(DeviceMeasureKind type, ChannelLogPhase phase)
            : this(type, phase, ChannelLogValueType.Instant)
        { }

        public LogChannelConfig(DeviceMeasureKind deviceMeasureKind, ChannelLogPhase phase, ChannelLogValueType valueType)
        {
            IsActive = true;
            DeviceMeasureKind = deviceMeasureKind;
            ValueType = valueType;
            LogPhase = phase;
        }

        public static LogChannelConfig CreateForInactive()
        {
            LogChannelConfig inactive = new LogChannelConfig();
            inactive.IsActive = false;
            return inactive;
        }

        public bool IsActive { get; protected set; }

        public DeviceMeasureKind DeviceMeasureKind { get; protected set; }

        public ChannelLogPhase LogPhase { get; protected set; }

        public ChannelLogValueType ValueType { get; protected set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(IsActive), IsActive)
                .Add(DeviceMeasureKind)
                .Add(LogPhase)
                .Add(ValueType);
        }
    }
}
