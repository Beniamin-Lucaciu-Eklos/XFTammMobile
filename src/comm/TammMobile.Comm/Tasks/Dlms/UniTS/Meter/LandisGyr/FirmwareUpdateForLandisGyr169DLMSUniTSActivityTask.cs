using System;
using System.IO;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Comm;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.LandisGyr
{
    public class FirmwareUpdateForLandisGyr169DLMSUniTSActivityTask : FirmwareUpdateForDlmsActivityTask
    {
        public FirmwareUpdateForLandisGyr169DLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

                    await Adapter.ConnectAsync(DeviceAssociationKind.InstallerMaintainer, CancellationToken)
                        .ConfigureAwait(false);
                }
                else
                {
                    await Adapter.ConnectAsync(DeviceAssociationKind.InstallerMaintainer, CancellationToken)
                        .ConfigureAwait(false);

                    await PerformRetrieveFirstNonTransferredBlockNumberOperationAsync()
                        .ConfigureAwait(false);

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

                throw;
            }
        }

        private async Task EnableTransferAsync()
        {
            if (!CanPerform(ClientResources.GetResourceString("EnablingImageTransfer")))
                throw new TaskCanceledException();

            _attrImageTransferEnabled.SetValue(true);

            IDeviceOperation opeTransferEnable = CreateTemporarySequence().Add(DeviceOperationKind.DUMMY_S);
            await PerformOperationAsync(opeTransferEnable, _attrImageTransferEnabled)
                .ConfigureAwait(false);

            if (opeTransferEnable.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeTransferEnable.ResultDescription);
        }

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

        private async Task TransferImageAsync(int blockSize, uint nextBlockToBeSent)
        {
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
                    _methImageTransferBlock.SetValue(new DLMSImageTransferBlockInfo(nextBlockToBeSent, bufferToBeSent));

                    await PerformOperationAsync(opeImageTransferBlock, _methImageTransferBlock).ConfigureAwait(false);

                    if (opeImageTransferBlock.Result != DeviceOperationResult.Successful)
                    {
                        Logger.WriteError(b => b.Add(string.Format("BLOCK {0}/{1} - {2}", (nextBlockToBeSent + 1), totalBlocks, _methImageTransferBlock.ValueException.Message)));
                        throw _methImageTransferBlock.ValueException;
                    }

                    nextBlockToBeSent++;
                }
            }
        }

        protected override Task PerformImageVerifyAndActivationAsync()
        {
            return Task.CompletedTask;
        }

        protected override Task PerformCheckResultsAsync()
        {
            return Task.CompletedTask;
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}