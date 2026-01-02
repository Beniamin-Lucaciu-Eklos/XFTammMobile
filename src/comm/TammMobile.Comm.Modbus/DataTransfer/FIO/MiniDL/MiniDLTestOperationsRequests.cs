using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Tsm;
using Terranova.CrossPlatform.Core.Abstractions;
using System.Threading.Tasks;

namespace TammMobile.Comm.Modbus.DataTransfer.FIO.MiniDL
{
    public abstract class MiniDLTestOperationsRequestBase : MiniDLDataTransferPacketBase
    {
        public Task<MiniDLDataTransferResponse> SendGeneric(Tsm.ModBus.ModBusSecureConnection mb)
        {
            throw new NotImplementedException();
            //byte[] byRequest;

            //using (MemoryStream ms = new MemoryStream())
            //{
            //    WriteTo(ms);
            //    byRequest = ms.ToArray();
            //}

            //byte[] byResponse = await mb.GenericAsync(0xE1, byRequest);

            //return new MiniDLDataTransferResponse(byResponse);
        }
    }

    [Flags]
    public enum MiniDLResetBitmaps
    {
        RWMemory = 1 << 0,
        ConfigData = 1 << 1,
        CalibrationData = 1 << 2,
        HistoricalData = 1 << 3,
        CTRConfig = 1 << 4,
        PermanentData = 1 << 5,

        // Only for CPU 'L'
        SensorsPower = 1 << 6,

        // Only for CPU 'H'
        TraceData = 1 << 7
    }

    public sealed class MiniDLResetRequest : MiniDLTestOperationsRequestBase
    {
        private const ushort ResetBitMaskLength = 2;

        public override ushort Size
        {
            get { return (ushort)(FixedPartsLength + ResetBitMaskLength); }
            protected set { }
        }

        public override byte OperationCode
        {
            get { return 0x05; }
            protected set { }
        }

        public MiniDLResetBitmaps ResetBitmap { get; set; }

        public override void WriteTo(Stream stream)
        {
            base.WriteTo(stream);

            stream.WriteBigEndian(BitConverter.GetBytes((ushort)ResetBitmap));
        }
    }
}
