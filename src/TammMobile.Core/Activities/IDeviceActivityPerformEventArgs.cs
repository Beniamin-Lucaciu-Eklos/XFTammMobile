using System;

namespace TammMobile.Core.Activities
{
    public interface IDeviceActivityPerformEventArgs
    {
        bool Cancel { get; set; }
        IDeviceActivity Activity { get; }
        bool IsSkipIdentification { get; set; }
        bool IsShowOutputToUser { get; set; }
        string AuxiliaryActionText { get; set; }
        Action AuxiliaryAction { get; set; }
    }
}
