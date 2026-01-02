
using TammMobile.Common.Apm;
using TammMobile.Common;

using TammMobile.Comm.Enigma.Layers;
using TammMobile.Comm.Enigma;

using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Comm.Tasks.Enigma
{
    public class ReadDeviceContentForEnigmaActivityTask : TMDeviceActivityTaskBaseForEnigma<Exception>
    {
        public ReadDeviceContentForEnigmaActivityTask(EnigmaDeviceAdapter adapter, IDeviceActivity activity)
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
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.FWS_A);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K75_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K77_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K76_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K61_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K60_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.K62_G);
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
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.LGI_G);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
