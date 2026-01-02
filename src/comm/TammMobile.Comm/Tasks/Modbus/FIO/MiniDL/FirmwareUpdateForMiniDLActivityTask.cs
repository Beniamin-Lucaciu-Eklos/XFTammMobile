using TammMobile.Comm.Modbus;
using TammMobile.Comm.Modbus.DataTransfer.FIO.MiniDL;
using TammMobile.Comm.Modbus.Layers;
using TammMobile.Comm.Modbus.Types.FIO.MiniDL;
using TammMobile.Comm.Tasks.Modbus.FIO.MiniDL;
using TammMobile.Common;
using TammMobile.Common.Apm;
using TammMobile.Common.Extensions;
using TammMobile.Common.Helpers;



using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Modbus.FIO.MiniDL
{
    public class FirmwareUpdateForMiniDLActivityTask : TMDeviceActivityTaskBaseForMiniDL<Exception>
    {
        private const int DefaultRetries = 3;

        private ushort _packetID;

        public FirmwareUpdateForMiniDLActivityTask(ModbusDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            Activity.CurrentSequence.RemoveAll();

            IDeviceOperation opeTransfer = Activity.CurrentSequence.Add(DeviceOperationKind.FBT_T);
            try
            {
                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                _packetID = 0;

                bool isLToBeUpgraded= Activity.ValuesForWriting.FirmwareLImageInfo.Value != null;
                bool isHToBeUpgraded= Activity.ValuesForWriting.FirmwareHImageInfo.Value != null;

                if (isLToBeUpgraded)
                {
                    PerformUpgradeFirmware(Activity.ValuesForWriting.FirmwareLImageInfo.Value);
                }

                if (isHToBeUpgraded)
                {
                    PerformUpgradeFirmware(Activity.ValuesForWriting.FirmwareHImageInfo.Value);
                }

                PerformDeviceReset();

                if (isLToBeUpgraded)
                {
                    ReadFirmwareVersion(Activity.ValuesForWriting.FirmwareLImageInfo.Value);
                }

                if (isHToBeUpgraded)
                {
                    ReadFirmwareVersion(Activity.ValuesForWriting.FirmwareHImageInfo.Value);
                }

                opeTransfer.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                try
                {
                    opeTransfer.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
                }
                catch
                {
                    //intentionally empty
                }

                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<ModbusSettings>());
                }
                catch
                {
                    //intentionally empty
                }

                TrnLogger.Instance.WriteError(ex);
                asyncResult.SetAsCompleted(null, false);
            }
        }

        private void PerformUpgradeFirmware(MiniDLFirmwareImageInfo imageInfo)
        {
            if (!CanPerform(ClientResources.GetResourceString("InitiatingImageTransfer"), 0))
                throw new TaskCanceledException();

            bool previousIsProgressIndeterminate = IsProgressIndeterminate;

            Adapter.CurrentSettings.Assign(ModbusDeviceAdapter.DefaultTimeout, ModbusDeviceAdapter.DefaultRetries);
            Adapter.CurrentSettings.Slave = ModbusSlave.Slave0;
            Adapter.ConnectTalker(TSM.ModBus.Mode.RTU);

            try
            {
                IsProgressIndeterminate = false;

                Area areaID = AreaFromFirmwareType(imageInfo);

                MiniDLWriteFrameRequest requestWriteFrame = new MiniDLWriteFrameRequest((byte)areaID)
                {
                    StartAddress = 0
                };

                MiniDLFlashBlockEraseRequest requestBlockErase = new MiniDLFlashBlockEraseRequest((byte)areaID)
                {
                    BlockNumber = 0
                };

                MiniDLDataTransferResponse response;

                const int FrameSize = 512;
                const int BlockSize = 4096;

                string progressMessage = imageInfo.CPU == MiniDLImageCPU.H ? ClientResources.GetResourceString("TrasferringImageHBlockMask") : ClientResources.GetResourceString("TrasferringImageLBlockMask");

                using (FileStream fsImage = imageInfo.ImageFileInfo.OpenRead())
                {
                    int nextBlockToBeSent = 0;
                    int totalBlocks = (int)((imageInfo.ImageFileInfo.Length + FrameSize - 1) / FrameSize);

                    byte[] byFrame = new byte[FrameSize];
                    int bytesCount;
                    while ((bytesCount = fsImage.Read(byFrame, 0, FrameSize)) > 0)
                    {
                        int progress = (int)((nextBlockToBeSent + 1) * 100 / totalBlocks);
                        if (!CanPerform(string.Format(progressMessage, nextBlockToBeSent + 1, totalBlocks), progress))
                            throw new TaskCanceledException();

                        if (bytesCount < FrameSize)
                        {
                            requestWriteFrame.Data = new byte[bytesCount];
                            Array.Copy(byFrame, requestWriteFrame.Data, bytesCount);
                        }
                        else
                            requestWriteFrame.Data = byFrame;

                        if (requestWriteFrame.StartAddress % BlockSize == 0)
                        {
                            requestBlockErase.PacketID = GetNextPacketID();
                            response = requestBlockErase.SendGeneric(Adapter.Talker.Connection);
                            if (response.ResultCode != 0)
                                throw new IOException(string.Format("Operation failed with error code {0:X2}", response.ResultCode));

                            requestBlockErase.BlockNumber++;
                        }

                        requestWriteFrame.PacketID = GetNextPacketID();
                        response = requestWriteFrame.SendGeneric(Adapter.Talker.Connection);
                        if (response.ResultCode != 0)
                            throw new IOException(string.Format("Operation failed with error code {0:X2}", response.ResultCode));

                        requestWriteFrame.StartAddress = checked(requestWriteFrame.StartAddress + (uint)bytesCount);
                        nextBlockToBeSent++;
                    }

                    Adapter.DisconnectTalker(Adapter.CurrentSettings);

                    IsProgressIndeterminate = true;
                    if (!CanPerform(ClientResources.GetResourceString("ValidatingFirmware"), 0))
                        throw new TaskCanceledException();

                    Adapter.CurrentSettings.Assign(4 * ModbusDeviceAdapter.DefaultTimeout, ModbusDeviceAdapter.DefaultRetries);
                    Adapter.CurrentSettings.Slave = ModbusSlave.Slave0;
                    Adapter.ConnectTalker(TSM.ModBus.Mode.RTU);

                    ushort imageCrc = ComputeImageCrc(fsImage);
                    response = new MiniDLValidateRequest((byte)areaID, (uint)imageInfo.ImageFileInfo.Length, (ushort)((imageCrc << 8) | (imageCrc >> 8)))
                    {
                        PacketID = GetNextPacketID(),
                    }.SendGeneric(Adapter.Talker.Connection);
                    ;
                    if (response.ResultCode != 0)
                        throw new IOException(string.Format("Operation failed with error code {0:X2}", response.ResultCode));
                }
            }
            finally
            {
                IsProgressIndeterminate = previousIsProgressIndeterminate;
                Adapter.DisconnectTalker(Adapter.CurrentSettings);
            }
        }

        private void PerformDeviceReset()
        {
            if (!CanPerform(ClientResources.GetResourceString("ResettingDevice"), 0))
                throw new TaskCanceledException();

            bool previousIsProgressIndeterminate = IsProgressIndeterminate;

            Adapter.CurrentSettings.Assign(ModbusDeviceAdapter.DefaultTimeout, ModbusDeviceAdapter.DefaultRetries);
            Adapter.CurrentSettings.Slave = ModbusSlave.Slave0;
            Adapter.ConnectTalker(TSM.ModBus.Mode.RTU);
            try
            {
                IsProgressIndeterminate = true;

                MiniDLResetRequest r = new MiniDLResetRequest()
                {
                    PacketID = GetNextPacketID(),
                    ResetBitmap = MiniDLResetBitmaps.RWMemory
                };

                r.SendGeneric(Adapter.Talker.Connection);
            }
            catch (TSM.TSMException)
            {
                //intentionally empty
            }
            finally
            {
                IsProgressIndeterminate = previousIsProgressIndeterminate;
                Adapter.DisconnectTalker(Adapter.CurrentSettings);
            }
        }

        private void ReadFirmwareVersion(MiniDLFirmwareImageInfo imageInfo)
        {
            DeviceOperationKind opetype = imageInfo.CPU == MiniDLImageCPU.H ? DeviceOperationKind.FWH_G : DeviceOperationKind.FWL_G;

            var opeGetFirmwareVersion = CreateTemporarySequence().Add(opetype);
            OnProgressChanged(opeGetFirmwareVersion.Description, 100);
            PerformOperation(opeGetFirmwareVersion);
        }

        private ushort ComputeImageCrc(FileStream fsImage)
        {
            fsImage.Position = 32;

            ushort imageCrc = Crc16MBHelper.InitialValue;

            byte[] buf = new byte[4096];
            int bytesCount;
            while ((bytesCount = fsImage.Read(buf, 0, buf.Length)) > 0)
            {
                imageCrc = Crc16MBHelper.Instance.Compute(buf, 0, bytesCount, imageCrc);
            }

            return imageCrc;
        }

        private Area AreaFromFirmwareType(MiniDLFirmwareImageInfo imageInfo)
        {
            switch (imageInfo.CPU)
            {
                case MiniDLImageCPU.H:
                    return Area.UpgradeFirmware;

                case MiniDLImageCPU.L:
                    return Area.UpgradeFirmwareMicroL;

                default:
                    throw new InvalidOperationException();
            }
        }

        private ushort GetNextPacketID()
        {
            return ++_packetID;
        }

        protected override void PreparePendingOperations()
        {
            //nothing to do here
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}