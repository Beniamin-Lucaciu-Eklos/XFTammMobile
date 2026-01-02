using System;
using System.Threading.Tasks;
using TammMobile.Comm.Fiorentini.Nfc.Layers;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Nfc.Fiorentini
{
    public class ResetCurrentDiagnosticsForFiorentiniAquoActivityTask : DeviceActivityTaskForNfc
    {
        public ResetCurrentDiagnosticsForFiorentiniAquoActivityTask(FiorentiniNfcDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {

        }

        protected override void PreparePendingOperations()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            ITMDevice device = Activity.Device;

         
            if (valuesForWriting.IsCurrentDiagnosticsToBeReset.Value)
                PreparePendingOperation(DeviceOperationKind.RSD_A, true);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
