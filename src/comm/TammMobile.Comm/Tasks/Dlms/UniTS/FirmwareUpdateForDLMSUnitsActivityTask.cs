using System;
using System.IO;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;
using TammMobile.Core.Tap;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Comm;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS
{
    public class FirmwareUpdateForDLMSUnitsActivityTask : FirmwareUpdateForDlmsActivityTask
    {
        public FirmwareUpdateForDLMSUnitsActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override async Task PerformImageTransferAsync()
        {
            uint nextBlockToBeSent = 0;

            try
            {
                if (Activity.ValuesForWriting.FirmwareOperation.Value == FirmwareOperation.FullUpgrade)
                {
                    if (Activity.ValuesForWriting.FirmwareUpdateModality.Value == DeviceAssociationKind.ManagementForFirmwareUpdate)
                    {
                        await Adapter.ConnectAsync(DeviceAssociationKind.ManagementForFirmwareUpdate,
                                                   Activity.GetDlmsKeyForFirmwareUpdate(),
                                                   PhysicalConnectionSettings.DefaultStopBits,
                                                   FirmwareUpdateDefaultOpenTimeout,
                                                   FirmwareUpdateDefaultResponseTimeout,
                                                   FirmwareUpdateDefaultCloseTimeout,
                                                   FirmwareUpdateDefaultRetries,
                                                   false,
                                                   CancellationToken)
                             .ConfigureAwait(false);

                        await EnableTransferAsync().ConfigureAwait(false);

                        await InitiateTransferAsync().ConfigureAwait(false);
                    }
                    else
                    {
                        await EnableAndInitiateTransferByPreProtectedAsync().ConfigureAwait(false);
                    }

                    await Adapter.ConnectAsync(DeviceAssociationKind.InstallerMaintainer,
                                               Activity.Device.Keys.GetDlmsKey(DeviceAssociationKind.InstallerMaintainer, Activity.Device.Model.ProtocolVersion).ParseHexStringAsByteArray(),
                                               PhysicalConnectionSettings.DefaultStopBits,
                                               FirmwareUpdateDefaultOpenTimeout,
                                               FirmwareUpdateDefaultResponseTimeout,
                                               FirmwareUpdateDefaultCloseTimeout,
                                               FirmwareUpdateDefaultRetries,
                                               false,
                                               CancellationToken)
                         .ConfigureAwait(false);
                }
                else
                {
                    await Adapter.ConnectAsync(DeviceAssociationKind.InstallerMaintainer,
                                               Activity.Device.Keys.GetDlmsKey(DeviceAssociationKind.InstallerMaintainer, Activity.Device.Model.ProtocolVersion).ParseHexStringAsByteArray(),
                                               PhysicalConnectionSettings.DefaultStopBits,
                                               FirmwareUpdateDefaultOpenTimeout,
                                               FirmwareUpdateDefaultResponseTimeout,
                                               FirmwareUpdateDefaultCloseTimeout,
                                               FirmwareUpdateDefaultRetries,
                                               false,
                                               CancellationToken)
                         .ConfigureAwait(false);

                    await PerformRetrieveFirstNonTransferredBlockNumberOperationAsync().ConfigureAwait(false);

                    nextBlockToBeSent = _attrImageFirstNotTransferredBlockNumber.Value;
                }

                await PerformRetrieveBlockSizeOperationAsync().ConfigureAwait(false);
                int blockSize = (int)_attrImageTransferBlockSize.Value;

                await TransferImageAsync(blockSize, nextBlockToBeSent).ConfigureAwait(false);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
            }
        }

        private async Task EnableTransferAsync()
        {
            if (!CanPerform(ClientResources.GetResourceString("EnablingImageTransfer")))
                throw new TaskCanceledException();

            _attrImageTransferEnabled.SetValue(true);

            IDeviceOperation opeTransferEnable = CreateTemporarySequence().Add(DeviceOperationKind.DUMMY_S);
            await PerformOperationAsync(opeTransferEnable, _attrImageTransferEnabled).ConfigureAwait(false);

            if (opeTransferEnable.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeTransferEnable.ResultDescription);
        }

        //1) UNITS image_transfer_initiate
        private async Task InitiateTransferAsync()
        {
            if (!CanPerform(ClientResources.GetResourceString("InitiatingImageTransfer")))
                throw new TaskCanceledException();

            string imagePathFileName = Activity.ValuesForWriting.FirmwareImagePathFileName.Value;
            byte[] kdl = Activity.ValuesForWriting.FirmwareImageKDL.Value;
            byte[] hashTag = Activity.ValuesForWriting.FirmwareImageHashTag.Value;
            DateTime activationDate = Constants.GenesisDateTime;

            FileInfo fiImage = new FileInfo(imagePathFileName);
            DLMSImageTransferInitiateInfoWithoutBERHeader imageInitiateInfo = new DLMSImageTransferInitiateInfoWithoutBERHeader(kdl, hashTag, (uint)fiImage.Length, activationDate);
            _methImageTransferInitiate.SetValue(imageInitiateInfo);

            IDeviceOperation opeTransferInitiate = CreateTemporarySequence().Add(DeviceOperationKind.DUMMY_S);
            await PerformOperationAsync(opeTransferInitiate, _methImageTransferInitiate)
                .ConfigureAwait(false);

            if (opeTransferInitiate.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeTransferInitiate.ResultDescription);
        }

        private async Task EnableAndInitiateTransferByPreProtectedAsync()
        {
            if (!CanPerform(ClientResources.GetResourceString("InitiatingImageTransfer")))
                throw new TaskCanceledException();

            await Adapter.ConnectHdlcAsync(DeviceAssociationKind.Management,
                                            StopBits.Two,
                                            false,
                                            FirmwareUpdateDefaultOpenTimeout,
                                            FirmwareUpdateDefaultResponseTimeout,
                                            FirmwareUpdateDefaultCloseTimeout,
                                            FirmwareUpdateDefaultRetries,
                                            CancellationToken)
                 .ConfigureAwait(false);

            try
            {
                foreach (var message in Activity.ValuesForWriting.FirmwareInitiatePreProtectedMessages.Value)
                {
                    if (!CanPerform(ClientResources.GetResourceString("InitiatingImageTransfer")))
                        throw new TaskCanceledException();

                    HDLCRawField fld = new HDLCRawField();
                    fld.SetValue(message.CommandWithoutAddress());

                    var result = await Adapter.WriteHdlcAsync(fld.EnvelopInList(), CancellationToken).ConfigureAwait(false);

                    if (fld.HasValueException)
                        throw fld.ValueException;
                }

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
            }
        }

        //2) UNITS image_block_transfer
        private async Task TransferImageAsync(int blockSize, uint nextBlockToBeSent)
        {
            if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                throw new TaskCanceledException();

            string imagePathFileName = Activity.ValuesForWriting.FirmwareImagePathFileName.Value;

            using (FileStream fsFirmware = new FileStream(imagePathFileName, FileMode.Open, FileAccess.Read))
            {
                int totalBlocks = (int)fsFirmware.Length / blockSize;
                totalBlocks = (int)fsFirmware.Length % blockSize > 0 ? totalBlocks + 1 : totalBlocks;

                byte[] blockBuffer = new byte[blockSize];
                int readBytesCount;

                while ((readBytesCount = fsFirmware.Read(blockBuffer, 0, blockSize)) > 0)
                {
                    int progress = (int)(nextBlockToBeSent + 1) * 100 / totalBlocks;
                    if (!CanPerform(string.Format(ClientResources.GetResourceString("TrasferringImageBlockMask"), nextBlockToBeSent + 1, totalBlocks), progress))
                        throw new TaskCanceledException();

                    byte[] bufferToBeSent;
                    if (readBytesCount == blockSize)
                        bufferToBeSent = blockBuffer;
                    else
                    {
                        bufferToBeSent = new byte[readBytesCount];
                        System.Buffer.BlockCopy(blockBuffer, 0, bufferToBeSent, 0, readBytesCount);
                    }

                    IDeviceOperation opeImageTransferBlock = CreateTemporarySequence().Add(DeviceOperationKind.DUMMY_S);

                    bool isBlockReceived = false;

                    _methImageTransferBlock.SetValue(new DLMSImageTransferBlockInfo(nextBlockToBeSent, bufferToBeSent));

                    while (!isBlockReceived)
                    {
                        await PerformOperationAsync(opeImageTransferBlock, _methImageTransferBlock).ConfigureAwait(false);

                        isBlockReceived = opeImageTransferBlock.Result == DeviceOperationResult.Successful;
                        if (!isBlockReceived)
                        {
                            Logger.WriteError(b => b.Add(string.Format("BLOCK {0}/{1} - {2}", (nextBlockToBeSent + 1), totalBlocks, _methImageTransferBlock.ValueException.Message)));

                            await PerformRetrieveFirstNonTransferredBlockNumberOperationAsync().ConfigureAwait(false);
                            uint deviceNextBlockToBeSent = _attrImageFirstNotTransferredBlockNumber.Value;

                            if (deviceNextBlockToBeSent == nextBlockToBeSent + 1)
                                isBlockReceived = true; //E' stato comunque ricevuto quindi considero il trasferimento riuscito
                            else if (deviceNextBlockToBeSent != nextBlockToBeSent) //Non è stato ricevuto ma il conteggio non torna, termino la procedura
                                throw _methImageTransferBlock.ValueException;
                        }
                    }

                    nextBlockToBeSent++;
                }
            }
        }

        //3) UNITS image_verify
        private async Task<FirmwareTransferStatus> PerformVerifyAndCheckResultAsync()
        {
            if (!CanPerform(ClientResources.GetResourceString("VerifyingImageTransfer")))
                throw new TaskCanceledException();

            await Adapter.ConnectAsync(DeviceAssociationKind.InstallerMaintainer, CancellationToken).ConfigureAwait(false);

            //Invio verify
            IDeviceOperation opeTransferVerify = CreateTemporarySequence().Add(DeviceOperationKind.DUMMY_A);
            await PerformOperationAsync(opeTransferVerify, _methImageVerify).ConfigureAwait(false);

            if (opeTransferVerify.Result != DeviceOperationResult.Successful
             && !(_methImageVerify.ValueException is not null && _methImageVerify.ValueException.GetBaseException() is DLMSTemporaryException))
                throw new InvalidOperationException(opeTransferVerify.ResultDescription);

            //Disconnessione
            await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

            //[TMB-EMA] is needed to add IsCommDemo flag check...
#if !DEBUG_TEST_FEATURES
            //Wait meter image firmware verification
            int secondsToWait = 600; //10 minutes
            await WaitWithProgressAsync(secondsToWait, ClientResources.GetResourceString("WaitForImageVerification")).ConfigureAwait(false);
#else
            int secondsToWait = 10;
            await WaitWithProgressAsync(secondsToWait, ClientResources.GetResourceString("WaitForImageVerification")).ConfigureAwait(false);
#endif
            TaskProgressRequestConfirmationEventArgs eProgressRequest = new TaskProgressRequestConfirmationEventArgs((int)FirmwareTransferStatus.TransferStatusVerificationStarted);
            RequestConfirmation(eProgressRequest);
            if (!eProgressRequest.CanContinue)
                throw new TaskCanceledException();

            //Lettura stato verifica
            return await SafePerformGetImageTransferStatusAsync().ConfigureAwait(false);
        }

        //4) UNITS image_activate
        protected override async Task PerformImageVerifyAndActivationAsync()
        {
            FirmwareTransferStatus transferStatus = FirmwareTransferStatus.Unknown;

            Func<bool> IsImageVerificationInProgress = () => transferStatus == FirmwareTransferStatus.TransferStatusVerificationStarted || transferStatus == FirmwareTransferStatus.Unknown;

            for (int verifyCounter = 0; verifyCounter < 3; verifyCounter++)
            {
                transferStatus = await PerformVerifyAndCheckResultAsync().ConfigureAwait(false);

                if (IsImageVerificationInProgress())
                {
                    for (int statusCounter = 0; statusCounter < 3; statusCounter++)
                    {
                        await WaitWithProgressAsync(45, ClientResources.GetResourceString("WaitForImageVerification"))
                            .ConfigureAwait(false);
                        transferStatus = await SafePerformGetImageTransferStatusAsync().ConfigureAwait(false);

                        if (!IsImageVerificationInProgress())
                            break;
                    }
                }

                if (!IsImageVerificationInProgress())
                    break;
            }

            switch (transferStatus)
            {
                case FirmwareTransferStatus.TransferStatusVerificationSuccessful:
                    if (!CanPerform(ClientResources.GetResourceString("ActivatingImageTransfer")))
                        throw new TaskCanceledException();

                    await Adapter.ConnectAsync(DeviceAssociationKind.InstallerMaintainer, CancellationToken).ConfigureAwait(false);

                    IDeviceOperation opeTransferActivate = CreateTemporarySequence().Add(DeviceOperationKind.DUMMY_A);

                    await PerformOperationAsync(opeTransferActivate, _methImageActivation).ConfigureAwait(false);

                    await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                    break;

                case FirmwareTransferStatus.TransferStatusActivationStarted:
                case FirmwareTransferStatus.TransferStatusActivationSuccessful:
                    //Lo consideraiamo ok, in realtà non dovrebbe mai entrarci ma da Digicom ci attendiamo di tutto
                    break;

                default:
                    throw new InvalidOperationException(ClientResources.GetResourceString("OperationTimeout"));
            }
        }

        private async Task<FirmwareTransferStatus> SafePerformGetImageTransferStatusAsync()
        {
            //Connessione , lettura stato verifica e disconnessione
            FirmwareTransferStatus transferStatus = FirmwareTransferStatus.Unknown;
            try
            {
                await Adapter.ConnectAsync(DeviceAssociationKind.InstallerMaintainer, CancellationToken).ConfigureAwait(false);

                transferStatus = await PerformGetImageTransferStatusOperationAsync().ConfigureAwait(false);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);

            }

            return transferStatus;
        }

        protected override async Task PerformCheckResultsAsync()
        {
            if (!CanPerform(ClientResources.GetResourceString("CheckingImageTransferResult")))
                throw new TaskCanceledException();

            bool isDeviceNotResponding = false;
            FirmwareTransferStatus transferStatus = FirmwareTransferStatus.Unknown;
            try
            {
                await Adapter.ConnectAsync(DeviceAssociationKind.InstallerMaintainer, CancellationToken)
                    .ConfigureAwait(false);

                transferStatus = await PerformGetImageTransferStatusOperationAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                isDeviceNotResponding = true;
            }

            if (!isDeviceNotResponding)
            {
                switch (transferStatus)
                {
                    case FirmwareTransferStatus.TransferStatusTransferInitiatedAndAllBlockSending:
                    case FirmwareTransferStatus.TransferStatusVerificationStarted:
                    case FirmwareTransferStatus.TransferStatusVerificationSuccessful:
                    case FirmwareTransferStatus.TransferStatusActivationStarted:
                    case FirmwareTransferStatus.TransferStatusActivationSuccessful:
                        break;

                    default:
                        throw new InvalidOperationException(ClientResources.GetResourceString("OperationTimeout"));
                }
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
