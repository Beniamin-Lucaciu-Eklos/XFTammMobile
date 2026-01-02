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
    public class ValveStateManagementForCtrActivityTask : DeviceActivityTaskForCtr
    {
        public ValveStateManagementForCtrActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity)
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

        protected override void PreparePendingOperations()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;

            //La gestione dello stato della valvola è gestita dalla UI con un solo controllo ma in realtà le operazioni associate sono 2 e sono mutuamente esclusive
            //cioè chiusura valvola
            //Abilitazione alla riapertura della valvola
            if (valuesForWriting.ValveState.IsValid && valuesForWriting.ValveState.Value)
            {
                // E' stato impostato di aprire la valvola
                // che in realtà attiva il comando di riapertura valvola
                PreparePendingOperation(DeviceOperationKind.CVL_A, true);
            }
            else if (valuesForWriting.ValveState.IsValid && !valuesForWriting.ValveState.Value)
            {
                // Chiusura valvola
                PreparePendingOperation(DeviceOperationKind.SVL_A, true);
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
