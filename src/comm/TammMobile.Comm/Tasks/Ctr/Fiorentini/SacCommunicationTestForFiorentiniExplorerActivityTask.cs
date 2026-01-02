using System;
using System.Threading.Tasks;
using TammMobile.Comm.Ctr;
using TammMobile.Comm.Ctr.Attributes;
using TammMobile.Comm.Ctr.Attributes.Fiorentini;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Ctr.Fiorentini
{
    public class SacCommunicationTestForFiorentiniExplorerActivityTask : DeviceActivityTaskForCtr
    {
        private bool _mustDelay;
        private readonly ModemStatusAttribute _pp3Status;
        private readonly bool _isCritical;
        private IDeviceOperation opeCheckModemStatus;

        public SacCommunicationTestForFiorentiniExplorerActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _pp3Status = new ModemStatusAttribute(Activity.Device);
            _isCritical = isCritical;
        }

        public void SetDelayOnExecution(bool mustDelay)
        {
            _mustDelay = mustDelay;
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            Activity.CurrentSequence.RemoveAll();

            IDeviceOperation opeStartTest = Activity.CurrentSequence.Add(DeviceOperationKind.TCO_A);
            opeStartTest.IsStartCommunicationTest = true;
            opeStartTest.IsCritical = _isCritical;

            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartComunicationTest")))
                    throw new TaskCanceledException();

                if (_mustDelay)
                {
                    await WaitWithProgressAsync(5, ClientResources.GetResourceString("StartComunicationTest"))
                        .ConfigureAwait(false);
                }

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

                await PerformOperationAsync(opeStartTest).ConfigureAwait(false);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                if (opeStartTest.Result == DeviceOperationResult.Successful)
                {
                    opeCheckModemStatus = CreateTemporarySequence().Add(DeviceOperationKind.SMO_G);

                    await ReadTestResultsAsync().ConfigureAwait(false);

                    opeStartTest.SetResult(opeCheckModemStatus.Result, true, opeCheckModemStatus.ResultDescription, opeCheckModemStatus.ResultShortDescription);
                }
                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                opeStartTest.SetResultException(ex);

                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(ex);
            }
        }

        protected override void PreparePendingOperations()
        {
            throw new NotImplementedException();
        }

        private static string GetGsmStatusInfoMessage(GsmStatus status)
        {
            string gsmStatusInfoMask = ClientResources.GetResourceString("GsmStatusInfoMask");
            return string.Format(gsmStatusInfoMask, Resources.Comm.ResourcesHelper.GetLocalizedDBDescription(status));
        }

        private async Task ReadTestResultsAsync()
        {
            try
            {
                string waitMessage = ClientResources.GetResourceString("CommunicationTestInProgress");

                int? wakeUpDurationMin = Activity.Device.WakeUpDurationMinutes.Value;
                int cycleCount = wakeUpDurationMin.HasValue ? (wakeUpDurationMin.Value * 4 + 1)
                    : ((Activity.Device.Model.WakeUpDurationMinutes.HasValue ? Activity.Device.Model.WakeUpDurationMinutes.Value : 5) * 4 + 1);

                for (int i = 1; i <= cycleCount; i++)
                {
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

                    opeCheckModemStatus = await ReadModemStatusAsync().ConfigureAwait(false);

                    await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                    ModemStatusForCTRV2 currentStatus = _pp3Status.Status;
                    ModemCallResultForCTRV2 callResult = currentStatus.CallResult;
                    ModemInitializationResultForCTRV2 modemResult = currentStatus.ModemResult;

                    if (modemResult != ModemInitializationResultForCTRV2.Initializing && modemResult != ModemInitializationResultForCTRV2.Undefined)
                    {
                        if (modemResult == ModemInitializationResultForCTRV2.ModemError)
                        {
                            opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, true, GetGsmStatusInfoMessage(GsmStatus.ErrorOfAccessCommunicationModule));
                            return;
                        }
                        else if (modemResult == ModemInitializationResultForCTRV2.NetworkRegistrationFailed)
                        {
                            opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, true, GetGsmStatusInfoMessage(GsmStatus.NoNetworkConnection));
                            return;
                        }
                        else if (modemResult == ModemInitializationResultForCTRV2.PINError
                            || modemResult == ModemInitializationResultForCTRV2.PINRequired
                            || modemResult == ModemInitializationResultForCTRV2.PUKError
                            || modemResult == ModemInitializationResultForCTRV2.PUKRequired)
                        {
                            opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, true, GetGsmStatusInfoMessage(GsmStatus.WrongSIMPIN));
                            return;
                        }
                        else if (modemResult == ModemInitializationResultForCTRV2.SIMError)
                        {
                            opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, true, GetGsmStatusInfoMessage(GsmStatus.SIMNotPresent));
                            return;
                        }
                        else if (modemResult == ModemInitializationResultForCTRV2.NoResponse)
                        {
                            opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, true, GetGsmStatusInfoMessage(GsmStatus.NoNetworkConnection));
                            return;
                        }
                        else
                        {
                            if (callResult == ModemCallResultForCTRV2.GPRSFailure || callResult == ModemCallResultForCTRV2.GSMFailure)
                            {
                                opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, true, GetGsmStatusInfoMessage(GsmStatus.NoNetworkConnection));
                                return;
                            }
                            else if (callResult == ModemCallResultForCTRV2.NoDestination)
                            {
                                opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, true, GetGsmStatusInfoMessage(GsmStatus.NoConnectionWithClient));
                                return;
                            }
                            else if (callResult == ModemCallResultForCTRV2.GPRSEOS || callResult == ModemCallResultForCTRV2.GSMEOS)
                            {
                                opeCheckModemStatus.SetResult(DeviceOperationResult.Successful, true, GetGsmStatusInfoMessage(GsmStatus.CallSuccessful));
                                return;
                            }
                        }
                    }

                    await WaitWithProgressAsync(10, waitMessage).ConfigureAwait(false);
                }

                opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, true, ClientResources.GetResourceString("OperationTimeout"));
            }
            catch (TaskCanceledException ex)
            {
                opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
                //intentionally not rethrown
            }
            catch (Exception ex)
            {
                opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
                throw;
            }
        }


        private async Task<IDeviceOperation> ReadModemStatusAsync()
        {
            if (!CanPerform(ClientResources.GetResourceString("VerifyInProgress"), 20))
                throw new TaskCanceledException();

            IDeviceSequence sequence = CreateTemporarySequence();

            IDeviceOperation opeGetStatus = sequence.Add(DeviceOperationKind.SMO_G);
            if (!CanPerform(opeGetStatus.Description, 30))
            {
                throw new TaskCanceledException();
            }
            await PerformOperationAsync(opeGetStatus, _pp3Status).ConfigureAwait(false);

            if (!CanPerform(opeGetStatus.Description, 50))
                throw new TaskCanceledException();

            return opeGetStatus;
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
