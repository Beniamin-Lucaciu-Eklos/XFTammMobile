using System;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Tasks.Enel
{
    public class ReadDeviceContentForEnelActivityTask : DeviceActivityTaskForSMPR
    {
        public ReadDeviceContentForEnelActivityTask(SMPRDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void PreparePendingOperations()
        {
            //nothing to do here
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}