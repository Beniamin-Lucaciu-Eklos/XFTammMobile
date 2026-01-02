using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Enigma
{
    public class EnigmaChannelConfiguration : IEquatable<EnigmaChannelConfiguration>
    {
        public static bool operator ==(EnigmaChannelConfiguration a, EnigmaChannelConfiguration b)
        {
            if (System.Object.ReferenceEquals(a, b))
                return true;

            if (((object)a == null) || ((object)b == null))
            {
                return false;
            }

            return a.Equals(b);
        }

        public static bool operator !=(EnigmaChannelConfiguration a, EnigmaChannelConfiguration b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;

            EnigmaChannelConfiguration egc = obj as EnigmaChannelConfiguration;
            if ((object)egc == null)
                return false;

            return Equals(egc);
        }

        public bool Equals(EnigmaChannelConfiguration other)
        {
            if ((object)other == null)
                return false;

            return ChannelEnableStatus == other.ChannelEnableStatus
                && ContinuousLogEnabled == other.ContinuousLogEnabled
                && StatisticLogEnabled == other.StatisticLogEnabled
                && SamplingInterval == other.SamplingInterval
                && (MinimumThresholdAlarmActivation ?? 0).CompareTo(other.MinimumThresholdAlarmActivation ?? 0) == 0
                && IsMinimumThresholdAlarmActivationEnabled == other.IsMinimumThresholdAlarmActivationEnabled
                && (MaximumThresholdAlarmActivation ?? 0).CompareTo(other.MaximumThresholdAlarmActivation ?? 0) == 0
                && IsMaximumThresholdAlarmActivationEnabled == other.IsMaximumThresholdAlarmActivationEnabled;
        }

        public override int GetHashCode()
        {
            int hashCode = ChannelEnableStatus.GetHashCode()
                ^ ContinuousLogEnabled.GetHashCode()
                ^ StatisticLogEnabled.GetHashCode()
                ^ SamplingInterval.GetHashCode()
                ^ MinimumThresholdAlarmActivation.GetHashCode()
                ^ IsMinimumThresholdAlarmActivationEnabled.GetHashCode()
                ^ MaximumThresholdAlarmActivation.GetHashCode()
                ^ IsMaximumThresholdAlarmActivationEnabled.GetHashCode();
            return hashCode;
        }

        public EnigmaChannelEnableStatus ChannelEnableStatus { get; set; }

        public bool ContinuousLogEnabled { get; set; }
        public bool StatisticLogEnabled { get; set; }

        public ushort SamplingInterval { get; set; }

        public float? MinimumThresholdAlarmActivation { get; set; }

        public bool IsMinimumThresholdAlarmActivationEnabled { get { return MinimumThresholdAlarmActivation != null; } }

        public float? MaximumThresholdAlarmActivation { get; set; }

        public bool IsMaximumThresholdAlarmActivationEnabled { get { return MaximumThresholdAlarmActivation != null; } }
    }
}