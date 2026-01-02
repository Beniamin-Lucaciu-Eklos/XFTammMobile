using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Core.Activities;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Tasks.Enel
{
    public class IdentifyDeviceForEnelActivityTask : DeviceActivityTaskForSMPR
    {
        public IdentifyDeviceForEnelActivityTask(SMPRDeviceAdapter adapter)
            : base(adapter, null)
        {
        }

        protected override void PreparePendingOperations()
        {
            //nothing to do here
        }
    }
}
