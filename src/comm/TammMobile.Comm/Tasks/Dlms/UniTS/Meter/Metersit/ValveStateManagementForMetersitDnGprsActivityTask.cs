using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS
{
    public class ValveStateManagementForMetersitDnGprsActivityTask : DeviceActivityTaskForDlms
    {
        public ValveStateManagementForMetersitDnGprsActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();

                IDeviceOperation opeStartValveReconnect = Activity.CurrentSequence.Add(DeviceOperationKind.CVL_A);
                opeStartValveReconnect.SetResultAsSkipped();
                IDeviceOperation opeSwitchingValve = Activity.CurrentSequence.Add(DeviceOperationKind.CSV_S);
                IDeviceOperation opeStartValveClosing = Activity.CurrentSequence.Add(DeviceOperationKind.SVL_A);
                opeStartValveClosing.SetResultAsSkipped();
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                await Adapter.ConnectAsync(Adapter.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(), CancellationToken)
                        .ConfigureAwait(false);

                IDeviceValues valuesForWriting = Activity.ValuesForWriting;
                ITMDevice device = Activity.Device;

                //La gestione dello stato della valvola è gestita dalla UI con un solo controllo ma in realtà le operazioni
                //associate sono 2 e sono mutuamente esclusive
                //cioè chiusura valvola
                //Abilitazione alla riapertura della valvola
                if (valuesForWriting.ValveState.IsValid && valuesForWriting.ValveState.Value)
                {
                    // E' stato impostato di aprire la valvola
                    // che in realtà attiva il comando di riapertura valvola
                    await PerformOperationAsync(opeStartValveReconnect).ConfigureAwait(false);

                    await PerformOperationAsync(opeSwitchingValve).ConfigureAwait(false);

                }
                else if (valuesForWriting.ValveState.IsValid && !valuesForWriting.ValveState.Value)
                {
                    // Chiusura valvola
                    await PerformOperationAsync(opeStartValveClosing).ConfigureAwait(false);

                    await PerformOperationAsync(opeSwitchingValve).ConfigureAwait(false);
                }

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                //Non valutare l'esito perchè il dispositivo cambia lo stato della valvola e va in stabilized

                opeSwitchingValve.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("ActivityPerformedSuccessfully"));
                opeStartValveReconnect.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("ActivityPerformedSuccessfully"));
                opeStartValveClosing.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("ActivityPerformedSuccessfully"));

                device.ValveState.Value = valuesForWriting.ValveState.Value;
                if (valuesForWriting.ValveState.Value)
                {
                    device.ValveControlState.Value = ValveControlStateValue.ReadyForReconnection;
                }
                else
                {
                    device.ValveControlState.Value = ValveControlStateValue.Disconnected;
                }

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(ex);
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
