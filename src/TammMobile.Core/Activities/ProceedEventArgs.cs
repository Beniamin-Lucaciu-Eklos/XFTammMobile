using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace TammMobile.Core.Activities
{
    public class ProceedEventArgs : CancelEventArgs, IDeviceActivityPerformEventArgs
    {
        public ProceedEventArgs(IDeviceActivity activity)
        {
            Activity = activity;
        }

        public IDeviceActivity Activity { get; private set; }

        public bool IsSkipIdentification { get; set; }

        public bool IsShowOutputToUser { get; set; }

        public string AuxiliaryActionText { get; set; }

        public Action AuxiliaryAction { get; set; }
    }
}
