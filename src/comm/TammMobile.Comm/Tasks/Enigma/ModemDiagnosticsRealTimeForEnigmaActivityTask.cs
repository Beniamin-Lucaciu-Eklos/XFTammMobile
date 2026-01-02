using TammMobile.Comm.Enigma;
using TammMobile.Comm.Enigma.Layers;
using TammMobile.Common;



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Comm.Tasks.Enigma.DroneKompact
{
    public class ModemDiagnosticsRealTimeForEnigmaActivityTask : TMDeviceActivityTaskBaseForEnigma<Exception>
    {
        public ModemDiagnosticsRealTimeForEnigmaActivityTask(EnigmaDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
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
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K61_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K62_G);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
