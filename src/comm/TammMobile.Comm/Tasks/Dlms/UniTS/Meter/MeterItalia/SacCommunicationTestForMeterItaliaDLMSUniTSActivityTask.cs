using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Attributes.UniTSMeterItalia.General;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;


namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.MeterItalia
{
    public class SacCommunicationTestForMeterItaliaDLMSUniTSActivityTask : DeviceActivityTaskForDlms
    {
        private bool _mustDelay;
        private PP3StatusForUniTSMeterItaliaAttribute _pp3Status;
        private PP3CellInfoForUniTSAttribute _pp3CellInfo;
        private bool _isCritical;

        public SacCommunicationTestForMeterItaliaDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _pp3Status = new PP3StatusForUniTSMeterItaliaAttribute(Activity.Device);
            _pp3CellInfo = new PP3CellInfoForUniTSAttribute(Activity.Device);
            _isCritical = isCritical;
        }

        public void SetDelayOnExecution(bool mustDelay)
        {
            _mustDelay = mustDelay;
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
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

                await Adapter.ConnectAsync(Activity.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(), CancellationToken).ConfigureAwait(false);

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

        private async Task<IDeviceOperation> ReadStatusAsync()
        {
            string gsmStatusInfoMask = ClientResources.GetResourceString("GsmStatusInfoMask");
            Func<string> getStatusInfoMessage = () => string.Format(gsmStatusInfoMask, TammMobile.Resources.Comm.ResourcesHelper.GetLocalizedDBDescription(_pp3Status.CustomValue));

            await Adapter.ConnectAsync(Activity.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(), CancellationToken)
                .ConfigureAwait(false);

            IDeviceSequence sequence = CreateTemporarySequence();

            if (!CanPerform(ClientResources.GetResourceString("VerifyInProgress")))
                throw new TaskCanceledException();

            IDeviceOperation opeGetCellInfo = sequence.Add(DeviceOperationKind.GSM_G);
            await PerformOperationAsync(opeGetCellInfo, _pp3CellInfo).ConfigureAwait(false);

            sequence.RemoveAll();

            IDeviceOperation opeGetStatus = sequence.Add(DeviceOperationKind.COM_G);
            await PerformOperationAsync(opeGetStatus, _pp3Status).ConfigureAwait(false);

            await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

            opeGetStatus.ResultDescription = getStatusInfoMessage();

            return opeGetStatus;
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
                    IDeviceOperation opeGetStatus = await ReadStatusAsync().ConfigureAwait(false);

                    DLMSCellInfo currentCellInfo = _pp3CellInfo.Value;
                    if (currentCellInfo.SignalQuality == 0)
                    {
                        timeoutOperation = false;

                        PPCommunicationStatus currentStatus = _pp3Status.CustomValue;
                        if (currentStatus == PPCommunicationStatus.CallSuccessful)

                            opeCheckCommTest.SetResult(DeviceOperationResult.Successful, true, opeGetStatus.ResultDescription, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));
                        else
                            opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, opeGetStatus.ResultDescription);

                        break;

                    }

                    await WaitWithProgressAsync(13, waitMessage).ConfigureAwait(false);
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