using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSSiconia.Communication;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using static System.FormattableString;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Fiorentini
{
    public class SacCommunicationTestForFiorentiniNBIoTDLMSUniTSActivityTask : DeviceActivityTaskForDlms
    {
        private bool _mustDelay;
        private PP3StatusForUniTSFiorentiniNBIoTAttribute _gsmDiagnosticStatus;
        private MonitoringCommunicationDataForUniTS12Attribute _monitoringCommData;
        private bool _isCritical;

        public SacCommunicationTestForFiorentiniNBIoTDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _gsmDiagnosticStatus = new PP3StatusForUniTSFiorentiniNBIoTAttribute(Activity.Device);
            _monitoringCommData = new MonitoringCommunicationDataForUniTS12Attribute(Activity.Device);
            _isCritical = isCritical;
        }

        public void SetDelayOnExecution(bool mustDelay)
        {
            _mustDelay = mustDelay;
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            IDeviceOperation opeTestConfig = CreateTemporarySequence().Add(DeviceOperationKind.TCO_S);
            opeTestConfig.AssignDescription(ClientResources.GetLocalizedDBDescription(DeviceOperationKind.TCO_S));
            opeTestConfig.IsCritical = false;

            IDeviceOperation opeStartTest = Activity.CurrentSequence.Add(DeviceOperationKind.TCO_A);
            opeStartTest.IsStartCommunicationTest = true;
            opeStartTest.AssignDescription(ClientResources.GetLocalizedDBDescription(DeviceOperationKind.TCO_A));
            opeStartTest.IsCritical = _isCritical;

            IDeviceOperation opeMonitoring = Activity.CurrentSequence.Add(DeviceOperationKind.COD_G);
            opeMonitoring.IsCommunicationTestResultDetail = true;
            opeMonitoring.AssignDescription(ClientResources.GetLocalizedDBDescription(DeviceOperationKind.COD_G));
            opeMonitoring.IsCritical = _isCritical;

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

                await PerformOperationAsync(opeTestConfig).ConfigureAwait(false);

                await PerformOperationAsync(opeStartTest).ConfigureAwait(false);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                if (opeStartTest.Result == DeviceOperationResult.Successful)
                {
                    await WaitWithProgressAsync(Activity.Device.Model.CommParameters.CommunicationTestAfterWritingDelaySecs, ClientResources.GetResourceString("CommunicationTestInProgress"))
                        .ConfigureAwait(false);

                    await ReadTestResultsAsync(opeStartTest).ConfigureAwait(false);

                    await ReadMonitorCommDataAsync(opeMonitoring).ConfigureAwait(false);
                }

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                opeStartTest.SetResultException(ex);

                opeMonitoring.SetResultException(ex);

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
                int cycleCount = wakeUpDurationMin.HasValue ? (wakeUpDurationMin.Value * 4)
                    : ((Activity.Device.Model.WakeUpDurationMinutes.HasValue ? Activity.Device.Model.WakeUpDurationMinutes.Value : 3) * 4);

                for (int i = 1; i <= cycleCount; i++)
                {
                    IDeviceOperation opeGetStatus = await ReadStatusAsync().ConfigureAwait(false);

                    PPCommunicationStatus currentStatus = _gsmDiagnosticStatus.CustomValue;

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
                        || currentStatus == PPCommunicationStatus.WrongCCID
                        || currentStatus == PPCommunicationStatus.TransmissionSessionCompletedAndPSMInactive
                        || currentStatus == PPCommunicationStatus.NBIoTNetworkAttached
                        || currentStatus == PPCommunicationStatus.CommunicationAttemptDenied
                        || currentStatus == PPCommunicationStatus.TransmissionSessionCompletedAndPDPContextLoss
                        || currentStatus == PPCommunicationStatus.Nd1
                        || currentStatus == PPCommunicationStatus.Nd2
                        || currentStatus == PPCommunicationStatus.Nd3
                        || currentStatus == PPCommunicationStatus.Nd4
                        || currentStatus == PPCommunicationStatus.Nd5
                        || currentStatus == PPCommunicationStatus.Nd6)
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, opeGetStatus.ResultDescription);
                        break;
                    }
                    else if (currentStatus == PPCommunicationStatus.CallSuccessful
                             || currentStatus == PPCommunicationStatus.TransmissionSessionCompletedAndPSMActive
                             || currentStatus == PPCommunicationStatus.FramePushTransmission)
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Successful, true, opeGetStatus.ResultDescription, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));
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

                    await WaitWithProgressAsync(5, waitMessage).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                opeCheckCommTest.SetResultException(ex);
            }
        }

        private async Task<IDeviceOperation> ReadStatusAsync()
        {
            if (!CanPerform(ClientResources.GetResourceString("VerifyInProgress"), 33))
                throw new TaskCanceledException();

            IDeviceSequence sequence = CreateTemporarySequence();

            IDeviceOperation opeGetStatus = sequence.Add(DeviceOperationKind.COM_G);

            string gsmStatusInfoMask = ClientResources.GetResourceString("GsmStatusInfoMaskAndCode");

            try
            {
                await Adapter.ConnectAsync(Activity.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(), CancellationToken).ConfigureAwait(false);

                if (!CanPerform(ClientResources.GetResourceString("VerifyInProgress"), 66))
                    throw new TaskCanceledException();

                await PerformOperationAsync(opeGetStatus, _gsmDiagnosticStatus).ConfigureAwait(false);

                string gsmValue = Invariant($"{(byte)_gsmDiagnosticStatus.Value}");

                Func<string> getGsmInfoMessage = () => string.Format(gsmStatusInfoMask, gsmValue, ClientResources.GetLocalizedDBDescription(_gsmDiagnosticStatus.CustomValue));

                string resultDescription = getGsmInfoMessage();

                opeGetStatus.ResultDescription = resultDescription;

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                if (!CanPerform(ClientResources.GetResourceString("VerifyInProgress"), 100))
                    throw new TaskCanceledException();

                return opeGetStatus;
            }
            catch (Exception ex)
            {
                opeGetStatus?.SetResultException(ex);

                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);

                return opeGetStatus;
            }
        }

        private async Task ReadMonitorCommDataAsync(IDeviceOperation opeMonitoring)
        {
            try
            {
                IDeviceSequence sequence = CreateTemporarySequence();

                IDeviceOperation opeMonitoringData = sequence.Add(DeviceOperationKind.COD_G);
                if (!CanPerform(ClientResources.GetResourceString("CommunicationTestInProgress")))
                    throw new TaskCanceledException();

                await Adapter.ConnectAsync(Activity.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(), CancellationToken).ConfigureAwait(false);

                await PerformOperationAsync(opeMonitoringData, _monitoringCommData).ConfigureAwait(false);

                DLMSMonitoringCommDataParameters currentStatus = _monitoringCommData.Value;

                opeMonitoring.SetResult(opeMonitoringData.Result, true, opeMonitoringData.ResultShortDescription);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                opeMonitoring?.SetResultException(ex);
                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
            }
        }
    }
}