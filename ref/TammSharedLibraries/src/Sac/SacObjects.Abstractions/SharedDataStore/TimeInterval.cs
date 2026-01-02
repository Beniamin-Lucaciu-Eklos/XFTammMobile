using System;

namespace SharedDataStore
{
    /// <summary>
    /// Singolo intervallo di tempo
    /// </summary>
    public class TimeInterval
    {
        public DateTime Start;
        public TimeSpan Duration;
        public DateTime End
        {
            get
            {
                return Start + Duration;
            }
            set
            {
                if (value < Start)
                    throw new ArgumentException("Data finale di un intervallo inferiore a quella iniziale");
                Duration = value - Start;
            }
        }
        public TimeInterval(DateTime dtStart, DateTime dtEnd)
        {
            if (dtStart <= dtEnd)
            {
                Start = dtStart;
                End = dtEnd;
            }
            else
            {
                Start = dtEnd;
                End = dtStart;
            }
        }
        public TimeInterval(DateTime Start, TimeSpan Duration)
        {
            this.Start = Start;
            this.Duration = Duration;
        }

        public bool overlaps(TimeInterval ti)
        {
            return (
                ((this.Start < ti.Start) && (this.Start.AddSeconds(this.Duration.TotalSeconds) > ti.Start)) ||
                ((ti.Start < this.Start) && (ti.Start.AddSeconds(ti.Duration.TotalSeconds) > this.Start))
                );
        }
    }
}
