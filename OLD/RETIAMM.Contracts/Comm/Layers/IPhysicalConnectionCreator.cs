using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Comm.Layers
{
    public interface IPhysicalConnectionCreator
    {
        IConnectableLowerLayer CreatePhysicalConnection(IPhysicalConnectionSettings settings);
    }
}
