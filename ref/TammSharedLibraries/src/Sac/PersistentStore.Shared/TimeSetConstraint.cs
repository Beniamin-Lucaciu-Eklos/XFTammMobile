using System;

namespace PersistentStore
{
    public class TimeSetConstraint
    {
        protected const int UpperLimitOfMinutesToSkipSetDateTime = 120;
        protected const int LowerLimitOfMinutesToSkipSetDateTime = 1;

        public TimeSpan Lower; //Simone§ Potrebbero essere readonly?
        public TimeSpan Upper;

        public TimeSetConstraint()
        {
            Lower = TimeSpan.FromMinutes(LowerLimitOfMinutesToSkipSetDateTime);
            Upper = TimeSpan.FromMinutes(UpperLimitOfMinutesToSkipSetDateTime);
        }

        public TimeSetConstraint(TimeSpan lower, TimeSpan upper)
        {
            Lower = lower;
            Upper = upper;
        }

        public enum ClockSync
        {
            NotRequired,
            Required,
            OutOfRange
        }

        public ClockSync CheckClock(TimeSpan tsDifference)
        {
            //In base alla differenza eseguo per l'azione adeguata
            if (tsDifference.Duration() < Lower)
            {
                //LoggerManager.Debug("ID {0} - Time difference ({1:0.0} minutes) too low, do nothing", ActiveStrategy.KPDR, tsDifference.TotalMinutes);
                return ClockSync.NotRequired;
            }
            if (tsDifference.Duration() > Upper)
            {
                //LoggerManager.Warn("ID {0} - Time difference ({1:0.0} minutes) too high, unable to be remotely set", ActiveStrategy.KPDR, tsDifference.TotalMinutes);
                return ClockSync.OutOfRange;
            }
            //LoggerManager.Debug("ID {0} - Time difference ({1:0.0} minutes) in range to be set", ActiveStrategy.KPDR, tsDifference.TotalMinutes);
            return ClockSync.Required;
        }
    }
}
