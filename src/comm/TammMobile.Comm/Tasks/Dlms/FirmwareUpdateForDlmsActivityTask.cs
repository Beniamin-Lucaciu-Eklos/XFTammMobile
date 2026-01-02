using System;
using System.Globalization;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTS.Firmware;
using TammMobile.Comm.Dlms.Methods.UniTS.Firmware;
using TammMobile.Comm.Dlms.Methods.UniTS.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms
{
    public abstract class FirmwareUpdateForDlmsActivityTask : DeviceActivityTaskForDlms
    {
        public static readonly TimeSpan FirmwareUpdateDefaultOpenTimeout = TimeSpan.FromMilliseconds(15000);
        public static readonly TimeSpan FirmwareUpdateDefaultResponseTimeout = TimeSpan.FromMilliseconds(15000);
        public static readonly TimeSpan FirmwareUpdateDefaultCloseTimeout = TimeSpan.FromMilliseconds(15000);
        protected const int FirmwareUpdateDefaultRetries = 6;

        protected FirmwareImageTransferBlockSizeForUniTSAttribute _attrImageTransferBlockSize;
        protected FirmwareImageFirstNotTransferredBlockNumberForUniTSAttribute _attrImageFirstNotTransferredBlockNumber;
        protected FirmwareImageTransferEnabledForUniTSAttribute _attrImageTransferEnabled;
        protected FirmwareImageTransferInitiateForUniTSMethod _methImageTransferInitiate;
        protected FirmwareImageTransferBlockForUniTSMethod _methImageTransferBlock;
        protected FirmwareImageVerifyForUniTSMethod _methImageVerify;
        protected FirmwareImageActivationForUniTSMethod _methImageActivation;
        protected AutoConnectForUniTSMethod _methAutoConnect;

        public FirmwareUpdateForDlmsActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
            var device = Activity.Device;

            _attrImageTransferBlockSize = new FirmwareImageTransferBlockSizeForUniTSAttribute(device);
            _attrImageFirstNotTransferredBlockNumber = new FirmwareImageFirstNotTransferredBlockNumberForUniTSAttribute(device);
            _attrImageTransferEnabled = new FirmwareImageTransferEnabledForUniTSAttribute(device);
            _methImageTransferInitiate = new FirmwareImageTransferInitiateForUniTSMethod(device);
            _methImageTransferBlock = new FirmwareImageTransferBlockForUniTSMethod(device);
            _methImageVerify = new FirmwareImageVerifyForUniTSMethod(device);
            _methImageActivation = new FirmwareImageActivationForUniTSMethod(device);
            _methAutoConnect = new AutoConnectForUniTSMethod(device);
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            Activity.CurrentSequence.RemoveAll();

            IDeviceOperation opeTransfer = Activity.CurrentSequence.Add(DeviceOperationKind.FBT_T);
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                await PerformImageTransferAsync().ConfigureAwait(false);
                await PerformImageVerifyAndActivationAsync().ConfigureAwait(false);
                await PerformCheckResultsAsync().ConfigureAwait(false);

                opeTransfer.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));

                return null;
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                opeTransfer.SetResultException(ex);

                return new TrnTaskOutcome<Exception>(ex);
            }
        }

        protected abstract Task PerformImageTransferAsync();

        protected abstract Task PerformImageVerifyAndActivationAsync();

        protected abstract Task PerformCheckResultsAsync();

        protected virtual async Task PerformRetrieveBlockSizeOperationAsync()
        {
            IDeviceOperation opeGetBlockSize = CreateTemporarySequence().Add(DeviceOperationKind.DUMMY_G);
            await PerformOperationAsync(opeGetBlockSize, _attrImageTransferBlockSize).ConfigureAwait(false);

            if (opeGetBlockSize.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeGetBlockSize.ResultDescription);
        }

        protected virtual async Task PerformRetrieveFirstNonTransferredBlockNumberOperationAsync()
        {
            IDeviceOperation opeGetFirstNonTransferredBlockNumber = CreateTemporarySequence().Add(DeviceOperationKind.DUMMY_G);
            await PerformOperationAsync(opeGetFirstNonTransferredBlockNumber, _attrImageFirstNotTransferredBlockNumber).ConfigureAwait(false);

            if (opeGetFirstNonTransferredBlockNumber.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeGetFirstNonTransferredBlockNumber.ResultDescription);
        }

        protected virtual async Task<FirmwareTransferStatus> PerformGetImageTransferStatusOperationAsync()
        {
            IDeviceOperation opeGetStatus = CreateTemporarySequence().Add(DeviceOperationKind.DUMMY_G);
            FirmwareImageTransferStatusForUniTSAttribute attrImageTransferStatus = new FirmwareImageTransferStatusForUniTSAttribute(Activity.Device);
            await PerformOperationAsync(opeGetStatus, attrImageTransferStatus).ConfigureAwait(false);

            if (opeGetStatus.Result != DeviceOperationResult.Successful)
            {
                throw new InvalidOperationException(opeGetStatus.ResultDescription);
            }

            return attrImageTransferStatus.Value;
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
