using TammMobile.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public class DeviceCommContextHolder : WhenDoneAction
    {
        public DeviceCommContextHolder(DeviceCommContext context, Action whenDone)
            : base(whenDone)
        {
            Context = context;
        }

        public DeviceCommContext Context { get; private set; }

        public bool ContextAcquired { get { return Context != null; } }
    }
}
