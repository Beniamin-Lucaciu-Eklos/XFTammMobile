using System;
using System.Threading;

namespace Terranova.CrossPlatform.Core.Abstractions.Tap
{
    public interface IExclusiveAccessConsumer
    {
        string ExclusiveAccessCaller { get; }
        TimeSpan? ExclusiveAccessTimeout { get; }
        bool ExclusiveAccessSilently { get; }
        ManualResetEvent ExclusiveAccessQueryCancel { get; }
    }
}
