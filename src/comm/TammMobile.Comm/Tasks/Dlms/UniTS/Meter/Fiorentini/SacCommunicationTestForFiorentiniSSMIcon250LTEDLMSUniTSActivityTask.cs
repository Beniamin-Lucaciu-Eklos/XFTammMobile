using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Communication;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using static System.FormattableString;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Fiorentini
{
    public class SacCommunicationTestForFiorentiniSSMIcon250LteDLMSUniTSActivityTask : DeviceActivityTaskForDlms
    {
        private PP3StatusForUniTSFiorentiniSSMIcon250LteAttribute _pp3Status;

        private bool _isCritical;

        public SacCommunicationTestForFiorentiniSSMIcon250LteDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _pp3Status = new PP3StatusForUniTSFiorentiniSSMIcon250LteAttribute(Activity.Device);
            _isCritical = isCritical;
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            IDeviceOperation opeCheckCommTest = Activity.CurrentSequence.Add(DeviceOperationKind.COM_G);
            opeCheckCommTest.AssignDescription(ClientResources.GetLocalizedDBDescription(DeviceOperationKind.COM_G));
            opeCheckCommTest.IsStartCommunicationTest = true;
            opeCheckCommTest.IsCritical = _isCritical;
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartComunicationTest")))
                    throw new TaskCanceledException();

                await ReadTestResultsAsync(opeCheckCommTest).ConfigureAwait(false);

                opeCheckCommTest.SetResult(opeCheckCommTest.Result, true, opeCheckCommTest.ResultDescription, opeCheckCommTest.ResultShortDescription);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                opeCheckCommTest.SetResultException(ex);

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

                    PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte currentStatus = _pp3Status.Value;

                    if (currentStatus is PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.ModemStartup
                        or PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.ModemNotResponding
                        or PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.ModemErrorResponse
                        or PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.SocketOperationalError
                        or PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.PushFailed
                        or PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.SimNotPresent
                        or PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.IccdError)
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, opeGetStatus.ResultDescription);
                        break;
                    }
                    else if (currentStatus == PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.PushSuccesWithPsmOK)
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Successful, true, opeGetStatus.ResultDescription, ClientResources.GetResourceString("OperationCompletedSuccessfullyWithPsmOK"));
                        break;
                    }
                    else if (currentStatus == PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.PushSuccesWithPsmKO)
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Successful, true, opeGetStatus.ResultDescription, ClientResources.GetResourceString("OperationCompletedSuccessfullyWithPsmKO"));
                        break;
                    }
                    else if (currentStatus == PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.Undefined)
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, ClientResources.GetResourceString("OperationActionResultCodeUnknown"));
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

                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
            }
        }

        private async Task<IDeviceOperation> ReadStatusAsync()
        {
            if (!CanPerform(ClientResources.GetResourceString("VerifyInProgress"), 33))
                throw new TaskCanceledException();

            IDeviceSequence sequence = CreateTemporarySequence();

            IDeviceOperation opeGetStatus = sequence.Add(DeviceOperationKind.GSM_G);
            if (!CanPerform("CommunicationTestInProgress", 66))
                throw new TaskCanceledException();

            await PerformOperationAsync(opeGetStatus, _pp3Status).ConfigureAwait(false);

            if (!CanPerform("CommunicationTestInProgress", 100))
                throw new TaskCanceledException();

            string gsmValue = Invariant($"{(byte)_pp3Status.Value}");
            string gsmStatusInfoMask = ClientResources.GetResourceString("GsmStatusInfoMaskAndCode");
            Func<string> getGsmInfoMessage = () => string.Format(gsmStatusInfoMask, gsmValue, ClientResources.GetLocalizedDBDescription(_pp3Status.Value));

            string resultDescription = getGsmInfoMessage();

            opeGetStatus.ResultDescription = resultDescription;

            await WaitWithProgressAsync(2, resultDescription).ConfigureAwait(false);

            return opeGetStatus;
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
