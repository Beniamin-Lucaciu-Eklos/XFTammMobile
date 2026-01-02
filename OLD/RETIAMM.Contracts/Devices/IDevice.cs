using TammMobile.Contracts.IValue;
using TammMobile.Contracts.Security;
using TammMobile.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public interface IDevice : IDeviceValues
    {
        IWorkOrder Parent { get; }

        bool MustBeRefreshedFor(IDeviceSequence sequence);
    }
}
