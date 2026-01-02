using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Attributes.UniTSMeterItalia.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.MeterItalia
{
    public class SacCommunicationTestForMeterItaliaFW250801OrLatestActivityTask : DeviceActivityTaskForDlms
    {
        private bool _mustDelay;
        private PP3StatusForUniTSMeterItaliaAttribute _pp3Status;
        //private PP3CellInfoForUniTSAttribute _pp3CellInfo;
        private PP3CaptureTimeForUniTSAttribute _pp3CaptureTime;
        private bool _isCritical;

        public SacCommunicationTestForMeterItaliaFW250801OrLatestActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _pp3Status = new PP3StatusForUniTSMeterItaliaAttribute(Activity.Device);
            //_pp3CellInfo = new PP3CellInfoForUniTSAttribute(Activity.Device);
            _pp3CaptureTime = new PP3CaptureTimeForUniTSAttribute(Activity.Device);
            _isCritical = isCritical;
        }

        public void SetDelayOnExecution(bool mustDelay)
        {
            _mustDelay = mustDelay;
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            IDeviceOperation opeGetCaptureTimeStart = CreateTemporarySequence().Add(DeviceOperationKind.CPT_G);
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

                await Adapter.ConnectAsync(DeviceAssociationKind.InstallerMaintainer, CancellationToken).ConfigureAwait(false);

                await PerformOperationAsync(opeGetCaptureTimeStart, _pp3CaptureTime).ConfigureAwait(false);

                await PerformOperationAsync(opeStartTest).ConfigureAwait(false);

                if (opeStartTest.Result == DeviceOperationResult.Successful)
                {
                    await WaitWithProgressAsync(Activity.Device.Model.CommParameters.CommunicationTestAfterWritingDelaySecs, ClientResources.GetResourceString("CommunicationTestInProgress"))
                    .ConfigureAwait(false);

                    //qui si disconnette

                    IDeviceOperation opeCheckCommTest = CreateTemporarySequence().Add(DeviceOperationKind.COM_G);
                    await ReadTestResultsAsync(opeCheckCommTest).ConfigureAwait(false);
                    opeStartTest.SetResult(opeCheckCommTest.Result, true, opeCheckCommTest.ResultDescription, opeCheckCommTest.ResultShortDescription);
                }

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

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

        private async Task<IDeviceOperation> ReadStatusAsync()
        {
            if (!CanPerform(ClientResources.GetResourceString("VerifyInProgress")))
                throw new TaskCanceledException();

            IDeviceOperation opeGetStatus = CreateTemporarySequence().Add(DeviceOperationKind.COM_G);

            string gsmStatusInfoMask = ClientResources.GetResourceString("GsmStatusInfoMask");
            Func<string> getStatusInfoMessage = () => string.Format(gsmStatusInfoMask, TammMobile.Resources.Comm.ResourcesHelper.GetLocalizedDBDescription(_pp3Status.CustomValue));

            try
            {
                await PerformOperationAsync(opeGetStatus, _pp3Status).ConfigureAwait(false);

                opeGetStatus.ResultDescription = getStatusInfoMessage();
            }
            catch (Exception ex)
            {
                opeGetStatus?.SetResultException(ex);
            }

            return opeGetStatus;
        }

        private async Task<PP3CaptureTimeForUniTSAttribute> ReadTimeCaptureAsync()
        {
            if (!CanPerform(ClientResources.GetResourceString("VerifyInProgress")))
                throw new TaskCanceledException();

            PP3CaptureTimeForUniTSAttribute captureTime = new PP3CaptureTimeForUniTSAttribute(Activity.Device);

            IDeviceOperation opeGetCaptureTime = CreateTemporarySequence().Add(DeviceOperationKind.CPT_G);
            await PerformOperationAsync(opeGetCaptureTime, captureTime).ConfigureAwait(false);

            return captureTime;
        }

        private async Task ReadTestResultsAsync(IDeviceOperation opeCheckCommTest)
        {
            try
            {
                string waitMessage = ClientResources.GetResourceString("CommunicationTestInProgress");

                int? wakeUpDurationMin = Activity.Device.WakeUpDurationMinutes.Value;
                int cycleCount = wakeUpDurationMin.HasValue ? (wakeUpDurationMin.Value * 4 + 1)
                    : ((Activity.Device.Model.WakeUpDurationMinutes.HasValue ? Activity.Device.Model.WakeUpDurationMinutes.Value : 5) * 4 + 1);

                bool timeoutOperation = true;

                for (int i = 1; i < cycleCount; i++)
                {
                    PP3CaptureTimeForUniTSAttribute captureTime = await ReadTimeCaptureAsync().ConfigureAwait(false);

                    if (_pp3CaptureTime.Value != captureTime.Value)
                    {
                        timeoutOperation = false;
                        IDeviceOperation opeGetStatus = await ReadStatusAsync().ConfigureAwait(false);

                        PPCommunicationStatus currentStatus = _pp3Status.CustomValue;
                        if (currentStatus == PPCommunicationStatus.CallSuccessful)

                            opeCheckCommTest.SetResult(DeviceOperationResult.Successful, true, opeGetStatus.ResultDescription, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));
                        else
                            opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, opeGetStatus.ResultDescription);

                        break;
                    }

                    await WaitWithProgressAsync(15, waitMessage).ConfigureAwait(false);
                }

                if (timeoutOperation)
                    opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, ClientResources.GetResourceString("OperationTimeout"));
            }
            catch (Exception ex)
            {
                opeCheckCommTest.SetResultException(ex);
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
