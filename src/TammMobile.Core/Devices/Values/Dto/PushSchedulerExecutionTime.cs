using System;

namespace TammMobile.Core.Devices
{
    public class PushSchedulerExecutionTime : IEquatable<PushSchedulerExecutionTime>
    {
        public uint? Year { get; set; }

        public uint? Month { get; set; }

        public uint? DayOfMonth { get; set; }

        public uint? DayOfWeek { get; set; }

        public TimeSpan? AwakeningTime { get; set; }

        public bool IsValid()
        {
            return Year is not null
                && Month is not null
                && DayOfMonth is not null
                && DayOfWeek is not null
                && AwakeningTime is not null;
        }

        public static bool operator ==(PushSchedulerExecutionTime a, PushSchedulerExecutionTime b)
        {
            if (ReferenceEquals(a, b))
                return true;

            if (((object)a is null) || ((object)b is null))
            {
                return false;
            }

            return a.Equals(b);
        }

        public static bool operator !=(PushSchedulerExecutionTime a, PushSchedulerExecutionTime b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj is null)
                return false;

            PushSchedulerExecutionTime psh = obj as PushSchedulerExecutionTime;
            if ((object)psh is null)
                return false;

            return Equals(psh);
        }

        public bool Equals(PushSchedulerExecutionTime other)
        {
            if ((object)other is null)
                return false;

            return Year == other.Year
                    && Month == other.Month
                    && DayOfMonth == other.DayOfMonth
                    && DayOfWeek == other.DayOfWeek
                    && AwakeningTime == other.AwakeningTime;
        }

        public override int GetHashCode()
        {
            int hashCode = Year.GetHashCode()
                            ^ Month.GetHashCode()
                            ^ DayOfMonth.GetHashCode()
                            ^ DayOfWeek.GetHashCode()
                            ^ AwakeningTime.GetHashCode();

            return hashCode;
        }
    }
}
