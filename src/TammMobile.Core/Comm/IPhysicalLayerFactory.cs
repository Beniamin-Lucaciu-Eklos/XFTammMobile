using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Core.Comm
{
    public interface IPhysicalLayerFactory
    {
        IPhysicalLayer Create();
    }
}
