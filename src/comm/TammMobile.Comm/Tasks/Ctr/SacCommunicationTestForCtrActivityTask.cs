using System;
using System.Threading.Tasks;
using TammMobile.Comm.Ctr;
using TammMobile.Comm.Ctr.Attributes;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Ctr
{
    public class SacCommunicationTestForCtrActivityTask : DeviceActivityTaskForCtr
    {
        private bool _mustDelay;
        private readonly CommunicationStatusAttribute _attrStatus;
        private readonly bool _isCritical;
        private IDeviceOperation _opeCheckModemStatus;

        public SacCommunicationTestForCtrActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _attrStatus = new CommunicationStatusAttribute(Activity.Device);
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
                    await WaitWithProgressAsync(5, ClientResources.GetResourceString("StartComunicationTest")).ConfigureAwait(false);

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
                    _opeCheckModemStatus = CreateTemporarySequence().Add(DeviceOperationKind.COM_G);

                    await CheckTestResultsAsync().ConfigureAwait(false);

                    opeStartTest.SetResult(_opeCheckModemStatus.Result, true, _opeCheckModemStatus.ResultDescription, _opeCheckModemStatus.ResultShortDescription);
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

        private async Task CheckTestResultsAsync()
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

                    _opeCheckModemStatus = await ReadStatus().ConfigureAwait(false);

                    await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                    GsmStatus currentStatus = _attrStatus.Status;

                    if (currentStatus == GsmStatus.ErrorOfAccessCommunicationModule
                        || currentStatus == GsmStatus.ErrorCommunicationModuleConfiguration
                        || currentStatus == GsmStatus.InsufficientField
                        || currentStatus == GsmStatus.NoNetworkConnection
                        || currentStatus == GsmStatus.NoConnectionWithClient
                        || currentStatus == GsmStatus.CallUnsuccessful
                        || currentStatus == GsmStatus.ConfigurationError
                        || currentStatus == GsmStatus.SIMNotPresent
                        || currentStatus == GsmStatus.WrongSIMPIN
                        || currentStatus == GsmStatus.WrongCCID)
                    {
                        _opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, true, GetGsmStatusInfoMessage(currentStatus));
                        return;
                    }
                    else if (currentStatus == GsmStatus.CallSuccessful)
                    {
                        _opeCheckModemStatus.SetResult(DeviceOperationResult.Successful, true, GetGsmStatusInfoMessage(GsmStatus.CallSuccessful));
                        return;
                    }
                        
                    await WaitWithProgressAsync(13, waitMessage).ConfigureAwait(false);
                    
                }

                _opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, true, ClientResources.GetResourceString("OperationTimeout"));
            }
            catch (TaskCanceledException)
            {
                _opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, false, ClientResources.GetResourceString("OperationCanceled"));
                //intentionally not rethrown
            }
            catch (Exception ex)
            {
                _opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
                throw;
            }
        }

        private async Task<IDeviceOperation> ReadStatus()
        {
            if (!CanPerform(ClientResources.GetResourceString("VerifyInProgress"), 20))
                throw new TaskCanceledException();

            string gsmStatusInfoMask = ClientResources.GetResourceString("GsmStatusInfoMask");
            Func<string> getGsmInfoMessage = () => string.Format(gsmStatusInfoMask, Resources.Comm.ResourcesHelper.GetLocalizedDBDescription(_attrStatus.Status));

            IDeviceSequence sequence = CreateTemporarySequence();

            IDeviceOperation opeGetStatus = sequence.Add(DeviceOperationKind.COM_G);
            if (!CanPerform(getGsmInfoMessage(), 30))
            {
                throw new TaskCanceledException();
            }

            await PerformOperationAsync(opeGetStatus, _attrStatus).ConfigureAwait(false);

            if (!CanPerform(opeGetStatus.Description, 50))
                throw new TaskCanceledException();

            opeGetStatus.ResultDescription = getGsmInfoMessage();

            //Wait(2, getGsmInfoMessage());
            await WaitWithProgressAsync(2, getGsmInfoMessage()).ConfigureAwait(false);

            return opeGetStatus;
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
