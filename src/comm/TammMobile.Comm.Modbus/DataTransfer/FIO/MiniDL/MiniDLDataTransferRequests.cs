using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Tsm;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using System.Threading.Tasks;

namespace TammMobile.Comm.Modbus.DataTransfer.FIO.MiniDL
{
    public abstract class MiniDLDataTransferRequestBase : MiniDLDataTransferPacketBase
    {
        private const ushort AreaIDLength = 1;

        public MiniDLDataTransferRequestBase(byte areaID)
        {
            AreaID = areaID;
        }

        public override ushort Size
        {
            get { return (ushort)(FixedPartsLength + AreaIDLength); }
        }

        public byte AreaID { get; protected set; }

        public override void WriteTo(Stream stream)
        {
            base.WriteTo(stream);

            stream.WriteByte(AreaID);
        }

        public Task<MiniDLDataTransferResponse> SendGeneric(Tsm.ModBus.ModBusSecureConnection cnn)
        {
            throw new NotImplementedException();
            //byte[] byRequest;

            //using (MemoryStream ms = new MemoryStream())
            //{
            //    WriteTo(ms);
            //    byRequest = ms.ToArray();
            //}

            //byte[] byResponse = await cnn.GenericAsync(0xE0, byRequest);

            //return new MiniDLDataTransferResponse(byResponse);
        }
    }

    public sealed class MiniDLFlashBlockEraseRequest : MiniDLDataTransferRequestBase
    {
        private const ushort BlockNumberLength = 2;

        public MiniDLFlashBlockEraseRequest(byte areaID)
            :base(areaID)
        {
        }

        public override ushort Size
        {
            get { return (ushort)(FixedPartsLength + BlockNumberLength); }
            protected set { }
        }

        public override byte OperationCode
        {
            get { return 0x01; }
            protected set { }
        }

        public ushort BlockNumber { get; set; }

        public override void WriteTo(Stream stream)
        {
            base.WriteTo(stream);

            stream.WriteBigEndian(BitConverter.GetBytes(BlockNumber));
        }
    }

    public sealed class MiniDLWriteFrameRequest : MiniDLDataTransferRequestBase
    {
        private const ushort StartAddressLength = 4;
        private const ushort DataSizeLength = 2;

        public MiniDLWriteFrameRequest(byte areaID)
            : base(areaID)
        {
        }

        public override byte OperationCode
        {
            get { return 0x02; }
            protected set { }
        }

        public override ushort Size
        {
            get { return (ushort)(FixedPartsLength + StartAddressLength + DataSizeLength + DataSize); }
            protected set { }
        }

        public uint StartAddress { get; set; }

        public ushort DataSize { get { return (ushort)Data.Length; } }

        public byte[] Data { get; set; }

        public override void WriteTo(Stream stream)
        {
            base.WriteTo(stream);

            stream.WriteBigEndian(BitConverter.GetBytes(StartAddress));
            stream.WriteBigEndian(BitConverter.GetBytes(DataSize));
            stream.Write(Data, 0, DataSize);
        }
    }

    public sealed class MiniDLReadFrameRequest : MiniDLDataTransferRequestBase
    {
        private const ushort StartAddressLength = 4;
        private const ushort DataSizeLength = 2;

        public MiniDLReadFrameRequest(byte areaID)
            :base(areaID)
        {
        }

        public override ushort Size
        {
            get { return (ushort)(FixedPartsLength + StartAddressLength + DataSizeLength); }
            protected set { }
        }

        public override byte OperationCode
        {
            get { return 0x04; }
            protected set { }
        }

        public uint StartAddress { get; private set; }

        public ushort DataSize { get; private set; }

        public override void WriteTo(Stream stream)
        {
            base.WriteTo(stream);

            stream.WriteBigEndian(BitConverter.GetBytes(StartAddress));
            stream.WriteBigEndian(BitConverter.GetBytes(DataSize));
        }
    }

    public sealed class MiniDLValidateRequest : MiniDLDataTransferRequestBase
    {
        private const ushort ImageSizeLength = 4;
        private const ushort ImageCrcLength = 2;

        public MiniDLValidateRequest(byte areaID, uint imageSize, ushort imageCrc)
            : base(areaID)
        {
            ImageSize = imageSize;
            ImageCrc = imageCrc;
        }

        public override ushort Size
        {
            get { return (ushort)(FixedPartsLength + ImageSizeLength + ImageCrcLength); }
            protected set { }
        }

        public override byte OperationCode
        {
            get { return 0x10; }
            protected set { }
        }

        public uint ImageSize { get; private set; }

        public ushort ImageCrc { get; private set; }

        public override void WriteTo(Stream stream)
        {
            base.WriteTo(stream);

            stream.WriteBigEndian(BitConverter.GetBytes(ImageSize));
            stream.WriteBigEndian(BitConverter.GetBytes(ImageCrc));
        }
    }
}