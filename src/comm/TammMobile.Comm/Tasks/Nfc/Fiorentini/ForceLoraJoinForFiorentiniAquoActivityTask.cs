using TammMobile.Comm.Fiorentini.Nfc.Layers;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Tasks.Nfc.Fiorentini
{
    public class ForceLoraJoinForFiorentiniAquoActivityTask : DeviceActivityTaskForNfc
    {
        public ForceLoraJoinForFiorentiniAquoActivityTask(FiorentiniNfcDeviceAdapter adapter, IDeviceActivity activity) : base(adapter, activity)
        {
        }

        protected override void PreparePendingOperations()
        {
            PreparePendingOperation(DeviceOperationKind.FLJ_A, isNeeded: true);
        }
    }
}
