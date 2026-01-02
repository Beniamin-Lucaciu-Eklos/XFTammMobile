using TammMobile.Comm.Fiorentini.Nfc.Layers;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Tasks.Nfc.Fiorentini
{
    public class ForceRadioOnForFiorentiniAquoActivityTask : DeviceActivityTaskForNfc
    {
        public ForceRadioOnForFiorentiniAquoActivityTask(FiorentiniNfcDeviceAdapter adapter, IDeviceActivity activity) : base(adapter, activity)
        {
        }

        protected override void PreparePendingOperations()
        {
            PreparePendingOperation(DeviceOperationKind.FRO_A, isNeeded: true);
        }
    }
}
