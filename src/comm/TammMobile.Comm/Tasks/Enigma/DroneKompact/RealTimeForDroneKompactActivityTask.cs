using TammMobile.Comm.Enigma;
using TammMobile.Comm.Enigma.Layers;
using TammMobile.Common;



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Comm.Tasks.Enigma.DroneKompact
{
    public class RealTimeForDroneKompactActivityTask : TMDeviceActivityTaskBaseForEnigma<Exception>
    {
        private SequenceModelParam _sequenceID;

        public RealTimeForDroneKompactActivityTask(EnigmaDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
            _sequenceID = activity.CurrentSequence.ID;
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();
                _structuresExecution.Clear();

                IsProgressIndeterminate = true;

                Adapter.ConnectTalker();

                PreparePendingOperations();
                PerformPendingSequenceOperations();

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<EnigmaSettings>());
                }
                catch
                {
                    //intentionally empty
                }
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override void PreparePendingOperations()
        {
            switch (_sequenceID)
            {
                case SequenceModelParam.SequenceReadConfigPlusChannels:
                    PreparePendingOperationsForChannelsConfiguration();
                    Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K62_G);
                    break;

                default:
                    Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K62_G);
                    break;
            }
        }

        private void PreparePendingOperationsForChannelsConfiguration()
        {
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K63_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K64_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K65_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K66_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K67_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K68_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K69_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K6A_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K6B_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K6C_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K6D_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K6E_G);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
