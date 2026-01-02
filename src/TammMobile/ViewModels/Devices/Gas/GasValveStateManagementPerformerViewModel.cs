using System.Diagnostics;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.ViewModels.Activities;

namespace TammMobile.ViewModels.Devices.Gas
{
    public class GasValveStateManagementPerformerViewModel : SmartDeviceActivityPerformerViewModel
    {
        private readonly bool _outputState;

        public GasValveStateManagementPerformerViewModel(ITMStage stage, IDeviceActivity activity, bool outputState)
            : base(stage, activity)
        {
            _outputState = outputState;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            Activity.ValuesForWriting.ValveState.SetValue(_outputState);
        }
    }
}
