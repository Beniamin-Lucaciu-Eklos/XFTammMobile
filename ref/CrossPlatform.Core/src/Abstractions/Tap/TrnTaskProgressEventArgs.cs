using System;

namespace Terranova.CrossPlatform.Core.Abstractions.Tap
{
    public class TrnTaskProgressEventArgs : EventArgs
    {
        public TrnTaskProgressEventArgs(string progressDescription)
        {
            ProgressDescription = progressDescription;
            ProgressPercentage = 0;
            IsIndeterminate = true;
        }

        public TrnTaskProgressEventArgs(string progressDescription, double progressPercentage)
        {
            ProgressDescription = progressDescription;
            ProgressPercentage = progressPercentage;
            IsIndeterminate = false;
        }

        public bool IsIndeterminate { get; }

        public double ProgressPercentage { get; }

        public string ProgressDescription { get; }
    }
}