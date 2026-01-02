using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DBEnum;

namespace TammMobile.Contracts.Devices
{
    public class MiniDLAlarmThreshold
    {
        public float ThresholdValue { get; set; }

        public bool EventEnabled { get; set; }

        public bool AlarmEnabled { get; set; }

        public bool IsValid { get; set; }

        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;

            MiniDLAlarmThreshold p = obj as MiniDLAlarmThreshold;
            if ((object)p == null)
                return false;

            return Equals(p);
        }

        public bool Equals(MiniDLAlarmThreshold p)
        {
            if ((object)p == null)
                return false;

            return ThresholdValue == p.ThresholdValue
                    && EventEnabled == p.EventEnabled
                    && AlarmEnabled == p.AlarmEnabled;
        }

        public override int GetHashCode()
        {
            return ThresholdValue.GetHashCode() ^ EventEnabled.GetHashCode() ^ AlarmEnabled.GetHashCode();
        }
    }

    public class MiniDLAlarmThresholds
    {
        public MiniDLAlarmThresholds()
        {
            SignalId = 0;
            FaultHigh = new MiniDLAlarmThreshold();
            FaultLow = new MiniDLAlarmThreshold();
            AlarmHigh = new MiniDLAlarmThreshold();
            AlarmHighHigh = new MiniDLAlarmThreshold();
            AlarmLow = new MiniDLAlarmThreshold();
            AlarmLowLow = new MiniDLAlarmThreshold();
        }

        public uint SignalId { get; set; }

        public MiniDLAlarmThreshold FaultHigh { get; protected set; }

        public MiniDLAlarmThreshold FaultLow { get; protected set; }

        public MiniDLAlarmThreshold AlarmHigh { get; protected set; }

        public MiniDLAlarmThreshold AlarmHighHigh { get; protected set; }

        public MiniDLAlarmThreshold AlarmLow { get; protected set; }

        public MiniDLAlarmThreshold AlarmLowLow { get; protected set; }

        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;

            MiniDLAlarmThresholds p = obj as MiniDLAlarmThresholds;
            if ((object)p == null)
                return false;

            return Equals(p);
        }

        public bool Equals(MiniDLAlarmThresholds p)
        {
            if ((object)p == null)
                return false;

            return SignalId == p.SignalId
                        && FaultHigh == p.FaultHigh
                        && FaultLow == p.FaultLow
                        && AlarmHigh == p.AlarmHigh
                        && AlarmHighHigh == p.AlarmHighHigh
                        && AlarmLow == p.AlarmLow
                        && AlarmLowLow == p.AlarmLowLow;
        }

        public override int GetHashCode()
        {
            return SignalId.GetHashCode()
                    ^ FaultHigh.GetHashCode()
                    ^ FaultLow.GetHashCode()
                    ^ AlarmHigh.GetHashCode()
                    ^ AlarmHighHigh.GetHashCode()
                    ^ AlarmLow.GetHashCode()
                    ^ AlarmLowLow.GetHashCode();
        }
    }
}