using TammMobile.Comm.Fiorentini.Nfc.Layers;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Tasks.Nfc.Fiorentini
{
    public class CommunicationTestForFiorentiniAquoNBIoTActivityTask : DeviceActivityTaskForNfc
    {
        public CommunicationTestForFiorentiniAquoNBIoTActivityTask(FiorentiniNfcDeviceAdapter adapter, IDeviceActivity activity) : base(adapter, activity)
        {
        }

        protected override void PreparePendingOperations()
        {
            PreparePendingOperation(DeviceOperationKind.NBT_S, isNeeded: true);
            PreparePendingOperation(DeviceOperationKind.NBT_G, isNeeded: true);
        }
    }
}
