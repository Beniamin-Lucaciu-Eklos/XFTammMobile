using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.WorkOrder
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
