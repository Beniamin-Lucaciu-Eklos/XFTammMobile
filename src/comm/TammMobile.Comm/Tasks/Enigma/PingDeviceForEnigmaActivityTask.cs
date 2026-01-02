

using System;
using ClientResources = RETIAMM.Resources.ResourcesHelper;


namespace TammMobile.Comm.Tasks.Enigma
{
    public class PingDeviceForEnigmaActivityTask : TMDeviceActivityTaskBaseForEnigma<Exception>
    {
        private static readonly TimeSpan DefaultPingDuration = TimeSpan.FromMilliseconds(2500);

        public PingDeviceForEnigmaActivityTask(EnigmaDeviceAdapter adapter)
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

                Adapter.ConnectTalker();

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

        protected override Exception DefaultResult { get { return null; } }
    }
}