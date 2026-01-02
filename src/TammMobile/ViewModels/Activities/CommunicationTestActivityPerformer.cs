using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.ViewModels.Activities
{
    public class CommunicationTestActivityPerformer : SmartDeviceActivityPerformerViewModel
    {
        private ushort _sacCommunicationTestWithCommunicationParameterManualDelay;
        private byte _sacCommunicationTestWithCommunicationParameterManualPushIndex;

        public CommunicationTestActivityPerformer(ITMStage stage)
            : base(stage, stage.CreateActivityIfNeeded(DeviceActivityCode.CommunicationTest))
        {
        }

        public CommunicationTestActivityPerformer(ITMStage stage, ITrnLogger logger, ushort ManualDelay, byte ManualPushIndex)
            : base(stage, stage.CreateActivityIfNeeded(DeviceActivityCode.CommunicationTest))
        {
            _sacCommunicationTestWithCommunicationParameterManualDelay = ManualDelay;
            _sacCommunicationTestWithCommunicationParameterManualPushIndex = ManualPushIndex;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = this.Activity.ValuesForWriting;
            ITMDevice device = Stage.Device;

            values.SacCommunicationTestWithCommunicationParameterManualDelay.SetValue(_sacCommunicationTestWithCommunicationParameterManualDelay);
            values.SacCommunicationTestWithCommunicationParameterManualPushIndex.SetValue(_sacCommunicationTestWithCommunicationParameterManualPushIndex);
        }
    }
}
