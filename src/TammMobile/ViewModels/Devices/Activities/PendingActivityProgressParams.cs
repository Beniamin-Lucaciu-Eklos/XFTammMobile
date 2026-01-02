using System;

namespace TammMobile.ViewModels.Devices.Activities
{
    public class PendingActivityProgressParams
    {
        public PendingActivityProgressParams(string title, TimeSpan tsRemaining, bool isActivityEndingCommandAllowed, IPendingCapable vmActivity)
        {
            Title = title;
            RemainingTime = tsRemaining;
            IsActivityEndingCommandAllowed = isActivityEndingCommandAllowed;
            ActivityViewModel = vmActivity;
        }

        public IPendingCapable ActivityViewModel { get; set; }

        public string Title { get; private set; }

        public TimeSpan RemainingTime { get; private set; }

        public bool IsActivityEndingCommandAllowed { get; private set; }

        public void Acquire(PendingActivityProgressParams other)
        {
            if (other != this)
            {
                ActivityViewModel = other.ActivityViewModel;
                Title = other.Title;
                RemainingTime = other.RemainingTime;
                IsActivityEndingCommandAllowed = other.IsActivityEndingCommandAllowed;
            }
        }
    }
}
