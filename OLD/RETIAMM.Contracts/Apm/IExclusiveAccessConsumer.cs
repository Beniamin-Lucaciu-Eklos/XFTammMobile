using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace TammMobile.Contracts.Apm
{
    public interface IExclusiveAccessConsumer
    {
        string ExclusiveAccessCaller { get; }
        int? ExclusiveAccessTimeoutMsecs { get; }
        bool ExclusiveAccessSilently { get; }
        ManualResetEvent ExclusiveAccessQueryCancel { get; }
    }
}
