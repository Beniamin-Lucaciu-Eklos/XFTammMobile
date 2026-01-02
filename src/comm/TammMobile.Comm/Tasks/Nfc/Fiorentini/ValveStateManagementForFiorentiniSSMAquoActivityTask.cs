//using System;
//using TammMobile.Comm.Fiorentini.Nfc.Layers;
//using TammMobile.Core.Activities;
//using TammMobile.Core.Devices;

//namespace TammMobile.Comm.Tasks.Nfc.Fiorentini
//{
//    public class ValveStateManagementForFiorentiniSSMAquoActivityTask : DeviceActivityTaskForNfc
//    {
//        public ValveStateManagementForFiorentiniSSMAquoActivityTask(FiorentiniNfcDeviceAdapter adapter, IDeviceActivity activity)
//            : base(adapter, activity) { }

//        protected override void PreparePendingOperations()
//        {
//            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
//            ITMDevice device = Activity.Device;

//            if (valuesForWriting.ValveState.IsValid && !valuesForWriting.ValveState.Value)
//            {
//                PreparePendingOperation(DeviceOperationKind.CVL_A, true);
//            }
//            else if (valuesForWriting.ValveState.IsValid && valuesForWriting.ValveState.Value)
//            {
//                PreparePendingOperation(DeviceOperationKind.SVL_A, true);
//            }
//        }

//        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
//    }
//}
