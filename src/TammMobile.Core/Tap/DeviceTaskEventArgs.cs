using System;

namespace TammMobile.Core.Tap
{
    public class TaskProgressRequestConfirmationEventArgs : EventArgs
    {
        public int StepID { get; private set; }
        public bool CanContinue { get; set; }

        public TaskProgressRequestConfirmationEventArgs(int stepID)
        {
            StepID = stepID;
        }
    }
}
