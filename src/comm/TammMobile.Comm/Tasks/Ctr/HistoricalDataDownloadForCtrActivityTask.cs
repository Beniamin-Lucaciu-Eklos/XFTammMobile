using System;
using System.Threading.Tasks;
using TammMobile.Comm.Ctr;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Ctr
{
    public class HistoricalDataDownloadForCtrActivityTask : DeviceActivityTaskForCtr
    {
        public HistoricalDataDownloadForCtrActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();

                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                await Adapter.ConnectAsync(DeviceAssociationKind.Public,
                                            Adapter.Device.CommSessionData.CurrentBaudRate,
                                            CtrSettings.DefaultStopBits,
                                            CtrSettings.DefaultOpenTimeout,
                                            CtrSettings.DefaultResponseTimeout,
                                            CtrSettings.DefaultCloseTimeout,
                                            CtrSettings.DefaultRetries,
                                            false,
                                            CancellationToken)
                                .ConfigureAwait(false);

                PrepareDefaultValues();

                PreparePendingOperations();

                await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                try
                {
                    await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
                }
                catch
                {
                    //intentionally empty
                }
                return new TrnTaskOutcome<Exception>(ex);
            }
        }

        protected override void PreparePendingOperations()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;

            if (valuesForWriting.IsMetrologicalEventsToBeDownloaded.Value)
                Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DLM_G);

            if (valuesForWriting.IsTraceHourPressureToBeDownloaded.Value)
                Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DPH_G);

            if (valuesForWriting.IsTraceHourTemperatureToBeDownloaded.Value)
                Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DTH_G);

            if (valuesForWriting.IsTraceHourNonConvertedFlowToBeDownloaded.Value)
                Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DQM_G);

            if (valuesForWriting.IsTraceHourConvertedFlowToBeDownloaded.Value)
                Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DQB_G);

            if (valuesForWriting.IsDailyTotalizersToBeDownloaded.Value)
                Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DLP_R);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}