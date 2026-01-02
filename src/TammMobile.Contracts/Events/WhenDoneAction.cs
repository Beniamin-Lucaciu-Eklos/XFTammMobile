using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Events
{
    public class WhenDoneAction : IDisposable
    {
        private readonly Action _whenDone;

        [DebuggerStepThrough]
        public WhenDoneAction(Action whenDone)
        {
            _whenDone = whenDone;
        }

        [DebuggerStepThrough]
        public void Dispose()
        {
            _whenDone();
        }
    }
}
