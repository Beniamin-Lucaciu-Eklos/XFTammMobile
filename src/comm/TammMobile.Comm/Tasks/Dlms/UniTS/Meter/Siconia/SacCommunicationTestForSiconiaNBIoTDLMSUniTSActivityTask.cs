using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTSNBioT.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSSiconia.Communication;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.App;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using static System.FormattableString;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Siconia
{
    public class SacCommunicationTestForSiconiaNBIoTDLMSUniTSActivityTask : DeviceActivityTaskForDlms
    {
        private bool _mustDelay;
        private PP4NetworkStatusUniTSAttribute _pp4NetworkStatus;
        private MonitoringCommunicationDataForUniTS12Attribute _monitoringCommData;
        private bool _isCritical;

        public SacCommunicationTestForSiconiaNBIoTDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _pp4NetworkStatus = new PP4NetworkStatusUniTSAttribute(Activity.Device);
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
                    await WaitWithProgressAsync(5, ClientResources.GetResourceString("StartComunicationTest"))
                        .ConfigureAwait(false);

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

        private async Task ReadTestResultsAsync(IDeviceOperation opeCommTest)
        {
            try
            {
                string gsmStatusInfoMask = ClientResources.GetResourceString("GsmStatusInfoMask");
                Func<PPCommunicationStatus, string> getGsmInfoMessage = (status) => string.Format(gsmStatusInfoMask, ClientResources.GetLocalizedDBDescription(status));

                string waitMessage = ClientResources.GetResourceString("CommunicationTestInProgress");

                int? wakeUpDurationMin = Activity.Device.WakeUpDurationMinutes.Value;
                int cycleCount = wakeUpDurationMin.HasValue ? (wakeUpDurationMin.Value * 4)
                    : ((Activity.Device.Model.WakeUpDurationMinutes.HasValue ? Activity.Device.Model.WakeUpDurationMinutes.Value : 3) * 4);

                uint actualModemTotalTimeOfActivity = 0;
                uint prevModemTotalTimeOfActivity = 0;
                bool timeout = false;

                for (int i = 1; i <= cycleCount; i++)
                {
                    await Adapter.ConnectAsync(Activity.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(), CancellationToken)
                        .ConfigureAwait(false);

                    await ReadStatusAsync();

                    await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                    UniTSPP4NetworkStatusModeFlags currentPP4NetworkStatus = _pp4NetworkStatus.Value;

                    if (i > 1 && actualModemTotalTimeOfActivity == prevModemTotalTimeOfActivity)
                    {
                        if (currentPP4NetworkStatus.GetFlag(UniTSPP4NetworkStatusMode.CommunicationTimeout))
                        {
                            opeCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, ClientResources.GetResourceString("OperationTimeout"));
                            break;
                        }
                        else
                        {
                            opeCommTest.SetResult(DeviceOperationResult.Successful, true, getGsmInfoMessage(PPCommunicationStatus.CallSuccessful), ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));
                            break;
                        }
                    }

                    await WaitWithProgressAsync(13, ClientResources.GetResourceString("CommunicationTestInProgress"))
                        .ConfigureAwait(false);

                    if (i == cycleCount)
                    {
                        timeout = true;
                        break;
                    }

                    prevModemTotalTimeOfActivity = actualModemTotalTimeOfActivity;
                }

                if (timeout)
                    opeCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, ClientResources.GetResourceString("OperationTimeout"));
            }
            catch (TaskCanceledException)
            {
                opeCommTest.SetResult(DeviceOperationResult.Unsuccessful, false, ClientResources.GetResourceString("OperationCanceled"));
                //intentionally not rethrown
            }
            catch (Exception ex)
            {
                opeCommTest.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
                throw;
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
                if (!CanPerform(ClientResources.GetResourceString("VerifyInProgress"), 66))
                    throw new TaskCanceledException();

                await PerformOperationAsync(opeGetStatus, _pp4NetworkStatus).ConfigureAwait(false);

                if (!CanPerform(ClientResources.GetResourceString("VerifyInProgress"), 100))
                    throw new TaskCanceledException();

                return opeGetStatus;
            }
            catch (Exception ex)
            {
                opeGetStatus?.SetResultException(ex);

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