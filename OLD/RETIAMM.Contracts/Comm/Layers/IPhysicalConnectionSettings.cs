using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Comm.Layers
{
    public interface IPhysicalConnectionSettings
    {
        Func<int> GetBaudRate { get; }
        Func<StopBits> GetStopBits { get; }
        Func<Handshake> GetHandshake { get; }
		Func<int> GetDataBits { get; }
	    Func<Parity> GetParity { get; }
    }
}
