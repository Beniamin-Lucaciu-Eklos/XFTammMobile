using System;
using System.IO;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTS.Firmware;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;
using TammMobile.Core.Tap;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Comm;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Fiorentini
{
    public class FirmwareUpdateForFiorentiniAndSamgasGSMDLMSUniTSActivityTask : FirmwareUpdateForFiorentiniDlmsUniTSActivityTask
    {
        protected NonMetrologicalFirmwareVersionForUniTSAttribute _attrNonMetrologicalFirmwareVersion;

        public FirmwareUpdateForFiorentiniAndSamgasGSMDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

        private async Task InitiateTransferAsync()
        {
            if (!CanPerform(ClientResources.GetResourceString("InitiatingImageTransfer")))
                throw new TaskCanceledException();

            string imagePathFileName = Activity.ValuesForWriting.FirmwareImagePathFileName.Value;
            byte[] kdl = Activity.ValuesForWriting.FirmwareImageKDL.Value;
            byte[] hashTag = Activity.ValuesForWriting.FirmwareImageHashTag.Value;

            DateTime activationDate = IsSamgasGSMWithDigicomFw() ? Constants.SamgasWithDigicomFwGenesisDateTime : Constants.FiorentiniAllFwGenesisDateTime;

            FileInfo fiImage = new FileInfo(imagePathFileName);
            DLMSImageTransferInitiateInfo imageInitiateInfo = new DLMSImageTransferInitiateInfo(kdl, hashTag, (uint)fiImage.Length, activationDate);
            _methImageTransferInitiate.SetValue(imageInitiateInfo);

            IDeviceOperation opeTransferInitiate = CreateTemporarySequence().Add(DeviceOperationKind.DUMMY_S);
            await PerformOperationAsync(opeTransferInitiate, _methImageTransferInitiate).ConfigureAwait(false);

            if (opeTransferInitiate.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeTransferInitiate.ResultDescription);
        }

        private bool IsSamgasGSMWithDigicomFw()
        {
            int fw = 0;
            int.TryParse(Activity.Device.NonMetrologicalFirmwareVersion.Value, out fw);
            return fw < 301;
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

        private async Task TransferImageAsync(int blockSize, uint nextBlockToBeSent)
        {
            string imagePathFileName = Activity.ValuesForWriting.FirmwareImagePathFileName.Value;

            using (FileStream fsFirmware = new FileStream(imagePathFileName, FileMode.Open, FileAccess.Read))
            {
                int totalBlocks = (int)fsFirmware.Length / blockSize + 1;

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
                        Buffer.BlockCopy(blockBuffer, 0, bufferToBeSent, 0, readBytesCount);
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
                            Logger.WriteError(b => b.Add(string.Format("BLOCK {0}/{1} - {2}", nextBlockToBeSent + 1, totalBlocks, _methImageTransferBlock.ValueException.Message)));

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

        protected override async Task PerformCheckResultsAsync(IDeviceOperation opeVerifyFwImg)
        {
            if (!CanPerform(ClientResources.GetResourceString("CheckingImageTransferResult")))
                throw new TaskCanceledException();

            string waitMessage = ClientResources.GetResourceString("CheckingImageTransferResult");

            int cycleCount = 30; //[TMB-EMA] it should be defined as in communication test depending on specific meter...

            int i;
            FirmwareTransferStatus transferStatus = FirmwareTransferStatus.Unknown;
            try
            {
                await Adapter.ConnectAsync(DeviceAssociationKind.InstallerMaintainer, CancellationToken)
                    .ConfigureAwait(false);

                for (i = 1; i <= cycleCount; i++)
                {
                    transferStatus = await PerformGetImageTransferStatusOperationAsync().ConfigureAwait(false);

                    if (transferStatus == FirmwareTransferStatus.TransferStatusVerificationSuccessful
                        || transferStatus == FirmwareTransferStatus.TransferStatusActivationStarted
                        || transferStatus == FirmwareTransferStatus.TransferStatusActivationSuccessful)
                    {
                        opeVerifyFwImg.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));
                        break;
                    }
                    else if (transferStatus == FirmwareTransferStatus.TransferStatusVerificationFailed
                             || transferStatus == FirmwareTransferStatus.TransferStatusActivationFailed)
                    {
                        opeVerifyFwImg.SetResult(DeviceOperationResult.Unsuccessful, true, ClientResources.GetResourceString("OperationFailed"));
                        break;
                    }

                    await WaitWithProgressAsync(10, waitMessage).ConfigureAwait(false);
                }

                if (i == cycleCount)
                    opeVerifyFwImg.SetResult(DeviceOperationResult.Unsuccessful, true, ClientResources.GetResourceString("OperationTimeout"));

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                opeVerifyFwImg.SetResultException(ex);

                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}