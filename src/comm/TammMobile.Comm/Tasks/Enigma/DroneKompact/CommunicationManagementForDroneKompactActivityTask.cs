
using TammMobile.Common.Apm;
using TammMobile.Common;
using TammMobile.Comm.Enigma;

using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TammMobile.Comm.Enigma.Layers;

namespace TammMobile.Comm.Tasks.Enigma.DroneKompact
{
    public class CommunicationManagementForDroneKompactActivityTask : TMDeviceActivityTaskBaseForEnigma<Exception>
    {
        public CommunicationManagementForDroneKompactActivityTask(EnigmaDeviceAdapter adapter, IDeviceActivity activity)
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
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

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
            IDeviceReadingData valuesForWriting = Activity.ValuesForWriting;
            IDevice device = Activity.Device;

            
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
