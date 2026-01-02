using TammMobile.Comm.Fiorentini.Nfc.Layers;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Tasks.Nfc.Fiorentini
{
    public class CommunicationTestForFiorentiniAquoLoraActivityTask : DeviceActivityTaskForNfc
    {
        public CommunicationTestForFiorentiniAquoLoraActivityTask(FiorentiniNfcDeviceAdapter adapter, IDeviceActivity activity) : base(adapter, activity)
        {
        }

        protected override void PreparePendingOperations()
        {
            if (Activity.ValuesForWriting.SacCommunicationTestWithCommunicationParameterManualPushIndex.Value == 1)
                PreparePendingOperation(DeviceOperationKind.WLT_S, isNeeded: true);
            else
                PreparePendingOperation(DeviceOperationKind.WBT_S, isNeeded: true);
        }
    }
}
