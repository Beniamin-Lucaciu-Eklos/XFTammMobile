using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTSNBIoT.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS
{
    public class SacCommunicationTestForSamgasNBIoTGen2DLMSUniTSActivityTask : DeviceActivityTaskForDlms
    {
        private bool _mustDelay;
        private PP3StatusForUniTSSamgasRseNBIoTGen2Attribute _pp3Status;
        private PP3CellInfoForNBIoTUniTSAttribute _pp3CellInfo;

        private bool _isCritical;

        public SacCommunicationTestForSamgasNBIoTGen2DLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _pp3Status = new PP3StatusForUniTSSamgasRseNBIoTGen2Attribute(Activity.Device);
            _pp3CellInfo = new PP3CellInfoForNBIoTUniTSAttribute(Activity.Device);
            _isCritical = isCritical;
        }

        public void SetDelayOnExecution(bool mustDelay)
        {
            _mustDelay = mustDelay;
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            IDeviceOperation opeStartTest = Activity.CurrentSequence.Add(DeviceOperationKind.PSH_A);
            opeStartTest.AssignDescription(ClientResources.GetLocalizedDBDescription(DeviceOperationKind.TCO_A));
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

                await Adapter.ConnectAsync(Activity.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(), CancellationToken)
                    .ConfigureAwait(false);

                await PerformOperationAsync(opeStartTest).ConfigureAwait(false);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                if (opeStartTest.Result == DeviceOperationResult.Successful)
                {
                    await WaitWithProgressAsync(Activity.Device.Model.CommParameters.CommunicationTestAfterWritingDelaySecs, ClientResources.GetResourceString("CommunicationTestInProgress"))
                        .ConfigureAwait(false);

                    IDeviceOperation opeCheckCommTest = CreateTemporarySequence().Add(DeviceOperationKind.COM_G);

                    await ReadTestResultsAsync(opeCheckCommTest).ConfigureAwait(false);

                    opeStartTest.SetResult(opeCheckCommTest.Result, true, opeCheckCommTest.ResultDescription, opeCheckCommTest.ResultShortDescription);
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

        private async Task ReadTestResultsAsync(IDeviceOperation opeCheckCommTest)
        {
            try
            {
                string waitMessage = ClientResources.GetResourceString("CommunicationTestInProgress");

                int? wakeUpDurationMin = Activity.Device.WakeUpDurationMinutes.Value;
                int cycleCount = wakeUpDurationMin.HasValue ? (wakeUpDurationMin.Value * 4 + 1)
                    : ((Activity.Device.Model.WakeUpDurationMinutes.HasValue ? Activity.Device.Model.WakeUpDurationMinutes.Value : 5) * 4 + 1);

                for (int i = 1; i < cycleCount; i++)
                {
                    await Adapter.ConnectAsync(Activity.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(), CancellationToken)
                        .ConfigureAwait(false);

                    IDeviceOperation opeGetStatus = await ReadStatusAsync().ConfigureAwait(false);

                    await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                    PPCommunicationStatus currentStatus = _pp3Status.CustomValue;
                    if (currentStatus == PPCommunicationStatus.ErrorOfAccessCommunicationModule
                        || currentStatus == PPCommunicationStatus.ErrorCommunicationModuleConfiguration
                        || currentStatus == PPCommunicationStatus.InsufficientField
                        || currentStatus == PPCommunicationStatus.NoNetworkConnection
                        || currentStatus == PPCommunicationStatus.NoConnectionWithClient
                        || currentStatus == PPCommunicationStatus.NoModemRegistrationResponse
                        || currentStatus == PPCommunicationStatus.CallUnsuccessful
                        || currentStatus == PPCommunicationStatus.ConfigurationError
                        || currentStatus == PPCommunicationStatus.SIMNotPresent
                        || currentStatus == PPCommunicationStatus.WrongSIMPIN
                        || currentStatus == PPCommunicationStatus.WrongCCID)
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, opeGetStatus.ResultDescription);
                        break;
                    }
                    else if (currentStatus == PPCommunicationStatus.CallSuccessful)
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Successful, true, opeGetStatus.ResultDescription, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));
                        break;
                    }
                    else
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, ClientResources.GetResourceString("OperationTimeout"));
                    }

                    await WaitWithProgressAsync(13, waitMessage).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                opeCheckCommTest.SetResultException(ex);
            }
        }

        private async Task<IDeviceOperation> ReadStatusAsync()
        {
            if (!CanPerform(ClientResources.GetResourceString("VerifyInProgress"), 20))
                throw new TaskCanceledException();

            string gsmStatusInfoMask = ClientResources.GetResourceString("GsmStatusInfoMask");
            Func<string> getGsmInfoMessage = () => string.Format(gsmStatusInfoMask, Resources.Comm.ResourcesHelper.GetLocalizedDBDescription(_pp3Status.CustomValue));

            IDeviceSequence sequence = CreateTemporarySequence();

            IDeviceOperation opeGetStatus = sequence.Add(DeviceOperationKind.GSM_G);
            if (!CanPerform(getGsmInfoMessage(), 30))
            {
                throw new TaskCanceledException();
            }

            await PerformOperationAsync(opeGetStatus, _pp3Status).ConfigureAwait(false);

            if (!CanPerform(getGsmInfoMessage(), 50))
                throw new TaskCanceledException();

            PPCommunicationStatus currentStatus = _pp3Status.CustomValue;

            if (currentStatus != PPCommunicationStatus.CallInProgress)
            {
                IDeviceOperation opeGetCellInfo = sequence.Add(DeviceOperationKind.GSM_G);

                if (!CanPerform(getGsmInfoMessage(), 70))
                    throw new TaskCanceledException();

                await PerformOperationAsync(opeGetCellInfo, _pp3CellInfo).ConfigureAwait(false);

                if (!CanPerform(getGsmInfoMessage(), 100))
                    throw new TaskCanceledException();
            }

            string resultDescription = getGsmInfoMessage();

            opeGetStatus.ResultDescription = resultDescription;

            await WaitWithProgressAsync(2, resultDescription).ConfigureAwait(false);

            return opeGetStatus;
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}