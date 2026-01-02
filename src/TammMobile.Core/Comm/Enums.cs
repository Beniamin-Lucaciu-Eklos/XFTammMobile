using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Core.Comm
{
    public enum ConnectionStatus
    {
        Disconnected = 0,
        Disconnecting,
        Connected,
        Connecting,
    }
}