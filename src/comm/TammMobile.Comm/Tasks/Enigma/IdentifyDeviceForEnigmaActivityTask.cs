using TammMobile.Comm.Enigma;

using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Common.Apm;

using TammMobile.Common;
using TammMobile.Comm.Enigma.Layers;


namespace TammMobile.Comm.Tasks.Enigma
{
    public class IdentifyDeviceForEnigmaActivityTask : TMDeviceActivityTaskBaseForEnigma<Exception>
    {
        public IdentifyDeviceForEnigmaActivityTask(EnigmaDeviceAdapter adapter)
            : base(adapter, null)
        {
            IsProgressIndeterminate = true;
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                ConnectionStatus cnnStatus;

                if (!TammMobileDebug.CommunicationDemo)
                    cnnStatus = Adapter.ConnectTalker();
                else
                    cnnStatus = ConnectionStatus.Connected;

                Adapter.Device.Model.Attach(EnigmaOperationMapResolver.DoIt(Adapter.Device.Model.Kind));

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
            //nothing to do here
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}