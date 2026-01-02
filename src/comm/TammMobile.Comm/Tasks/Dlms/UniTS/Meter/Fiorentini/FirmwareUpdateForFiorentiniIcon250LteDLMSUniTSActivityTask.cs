using System;
using System.IO;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTS.Firmware;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Comm.Dlms.Types.General.Fiorentini;
using TammMobile.Core.Activities;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Fiorentini
{
    public class FirmwareUpdateForFiorentiniIcon250LteDLMSUniTSActivityTask : FirmwareUpdateForDlmsActivityTask
    {
        protected NonMetrologicalFirmwareVersionForUniTSAttribute _attrNonMetrologicalFirmwareVersion;

        private static readonly TimeSpan SsmFirmwareUpdateDefaultOpenTimeout = TimeSpan.FromMilliseconds(15000);
        private static readonly TimeSpan SsmFirmwareUpdateDefaultResponseTimeout = TimeSpan.FromMilliseconds(30000);
        private static readonly TimeSpan SsmFirmwareUpdateDefaultCloseTimeout = TimeSpan.FromMilliseconds(15000);
        private const int SsmFirmwareUpdateDefaultRetries = 8;

        public FirmwareUpdateForFiorentiniIcon250LteDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
            _attrNonMetrologicalFirmwareVersion = new NonMetrologicalFirmwareVersionForUniTSAttribute(Activity.Device);
        }

        protected override async Task PerformImageTransferAsync()
        {
            uint nextBlockToBeSent = 0;

            try
            {
                if (Activity.ValuesForWriting.FirmwareOperation.Value == FirmwareOperation.FullUpgrade)
                {
                    if (Activity.ValuesForWriting.FirmwareUpdateModality.Value == DeviceAssociationKind.InstallerMaintainerForFirmwareUpdate)
                    {
                        await Adapter.ConnectAsync(DeviceAssociationKind.InstallerMaintainer,
                                                   Adapter.Device.Keys.GetDlmsKey(DeviceAssociationKind.InstallerMaintainer, Adapter.Device.Model.ProtocolVersion).ParseHexStringAsByteArray(),
                                                   PhysicalConnectionSettings.DefaultStopBits,
                                                   SsmFirmwareUpdateDefaultOpenTimeout,
                                                   SsmFirmwareUpdateDefaultResponseTimeout,
                                                   SsmFirmwareUpdateDefaultCloseTimeout,
                                                   SsmFirmwareUpdateDefaultRetries,
                                                   false,
                                                   CancellationToken)
                        .ConfigureAwait(false);
                    }
                    else
                    {
                        await Adapter.ConnectAsync(DeviceAssociationKind.Management,
                                                   Activity.ValuesForWriting.FirmwareKeyC.Value,
                                                   PhysicalConnectionSettings.DefaultStopBits,
                                                   SsmFirmwareUpdateDefaultOpenTimeout,
                                                   SsmFirmwareUpdateDefaultResponseTimeout,
                                                   SsmFirmwareUpdateDefaultCloseTimeout,
                                                   SsmFirmwareUpdateDefaultRetries,
                                                   false,
                                                   CancellationToken)
                        .ConfigureAwait(false);
                    }

                    await EnableTransferAsync().ConfigureAwait(false);
                    await InitiateTransferAsync().ConfigureAwait(false);
                }
                else
                {
                    await Adapter.ConnectAsync(DeviceAssociationKind.InstallerMaintainerForFirmwareUpdate,
                                               Adapter.Device.Keys.GetDlmsKey(DeviceAssociationKind.InstallerMaintainer, Adapter.Device.Model.ProtocolVersion).ParseHexStringAsByteArray(),
                                               PhysicalConnectionSettings.DefaultStopBits,
                                               SsmFirmwareUpdateDefaultOpenTimeout,
                                               SsmFirmwareUpdateDefaultResponseTimeout,
                                               SsmFirmwareUpdateDefaultCloseTimeout,
                                               SsmFirmwareUpdateDefaultRetries,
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

                throw;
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

        private async Task InitiateTransferAsync()
        {
            if (!CanPerform(ClientResources.GetResourceString("InitiatingImageTransfer"), 0))
                throw new TaskCanceledException();

            string imagePathFileName = Activity.ValuesForWriting.FirmwareImagePathFileName.Value;
            byte[] kdl = Activity.ValuesForWriting.FirmwareImageKDL.Value;
            byte[] hashTag = Activity.ValuesForWriting.FirmwareImageHashTag.Value;
            //DateTime activationDate = Constants.SamgasWithFiorentiniFwGenesisDateTime;
            DateTime activationDate = new DateTime(2016, 9, 18);

            FileInfo fiImage = new FileInfo(imagePathFileName);
            DLMSImageTransferInitiateInfoSsmIcon250Lte imageInitiateInfo = new DLMSImageTransferInitiateInfoSsmIcon250Lte(kdl, hashTag, (uint)fiImage.Length, activationDate);
            _methImageTransferInitiate.SetValue(imageInitiateInfo);

            IDeviceOperation opeTransferInitiate = CreateTemporarySequence().Add(DeviceOperationKind.DUMMY_S);
            await PerformOperationAsync(opeTransferInitiate, _methImageTransferInitiate);

            if (opeTransferInitiate.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeTransferInitiate.ResultDescription);
        }

        private async Task TransferImageAsync(int blockSize, uint nextBlockToBeSent)
        {
            string imagePathFileName = Activity.ValuesForWriting.FirmwareImagePathFileName.Value;

            using (FileStream fsFirmware = new FileStream(imagePathFileName, FileMode.Open, FileAccess.Read))
            {
                int totalBlocks = ((int)fsFirmware.Length / blockSize) + 1;

                byte[] blockBuffer = new byte[blockSize];
                int readBytesCount;

                int progress = 0;

                while ((readBytesCount = fsFirmware.Read(blockBuffer, 0, blockSize)) > 0)
                {
                    progress = (int)(nextBlockToBeSent + 1) * 100 / totalBlocks;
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
