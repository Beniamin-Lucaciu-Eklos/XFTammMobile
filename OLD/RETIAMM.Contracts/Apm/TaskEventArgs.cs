using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Apm
{
    public class TaskProgressChangedEventArgs : EventArgs
    {
        public TaskProgressChangedEventArgs(string progressDescription, int progressPercentage)
        {
            ProgressDescription = progressDescription;
            ProgressPercentage = progressPercentage;
        }

        public int ProgressPercentage { get; protected set; }
        public string ProgressDescription { get; protected set; }
    }

    public class TaskProgressRequestConfirmationEventArgs : EventArgs
    {
        public int StepID { get; private set; }
        public bool CanContinue { get; set; }

        public TaskProgressRequestConfirmationEventArgs(int stepID)
        {
            StepID = stepID;
        }
    }

    public class TaskCompleteEventArgs<TResult> : EventArgs
    {
        public TaskCompleteEventArgs(ITaskResult<TResult> taskResult)
        {
            TaskResult = taskResult;
        }

        public ITaskResult<TResult> TaskResult { get; protected set; }
    }

    public class TaskProgressUIVisibilityEventArgs : EventArgs
    {
        public bool IsVisible { get; private set; }

        public TaskProgressUIVisibilityEventArgs(bool isVisible)
        {
            IsVisible = isVisible;
        }
    }
}
