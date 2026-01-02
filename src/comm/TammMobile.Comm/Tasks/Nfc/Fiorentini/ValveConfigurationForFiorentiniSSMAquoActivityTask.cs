using System;
using TammMobile.Comm.Fiorentini.Nfc.Layers;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Tasks.Nfc.Fiorentini
{
    public class ValveConfigurationForFiorentiniSSMAquoActivityTask : DeviceActivityTaskForNfc
    {
        public ValveConfigurationForFiorentiniSSMAquoActivityTask(FiorentiniNfcDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {

        }

        protected override void PreparePendingOperations()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            ITMDevice device = Activity.Device;

            PreparePendingOperation(DeviceOperationKind.PGV_S, valuesForWriting.Water.ValveDecalitersLimit.Value != device.Water.ValveDecalitersLimit.Value
                                    || valuesForWriting.Water.ValveRemainingDaysLimit.Value != device.Water.ValveRemainingDaysLimit.Value);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
