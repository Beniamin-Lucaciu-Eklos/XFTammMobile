using System;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21.Cewe
{
    public class InstallationForIEC21GMEActivityTask : DeviceActivityTaskForIEC21
    {
        public InstallationForIEC21GMEActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();

                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                await Adapter.ConnectAsync(Activity.Device.Keys.User0Password, Activity.Device.Keys.User0PasswordTypeId, true, CancellationToken).ConfigureAwait(false);

                PreparePendingOperations();
                await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(ex);
            }
        }

        //protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        //{
        //    try
        //    {
        //        if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
        //            throw new TaskCanceledException();

        //        Adapter.ConnectTalker(IEC21Settings.DefaultTimeout, IEC21Settings.DefaultRetries, null,
        //                IEC21Settings.DefaultCeweBaudRate, IEC21Settings.DefaultCeweStopBits, IEC21Settings.DefaultCeweHandshake);

        //        PreparePendingOperations();
        //        PerformPendingSequenceOperations();

        //        Adapter.DisconnectTalker(Adapter.CurrentSettings);

        //        asyncResult.SetAsCompleted(null, false);
        //    }
        //    catch (Exception ex)
        //    {
        //        TrnLogger.Instance.WriteError(ex);
        //        try
        //        {
        //            Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<IEC21Settings>());
        //        }
        //        catch
        //        {
        //            //intentionally empty
        //        }
        //        asyncResult.SetAsCompleted(ex, false);
        //    }
        //}

        protected override void PreparePendingOperations()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            ITMDevice device = Activity.Device;

            PreparePendingClockOperations(device);
        }

        private void PreparePendingClockOperations(ITMDevice device)
        {
            PreparePendingOperation(DeviceOperationKind.CLO_S, true);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
