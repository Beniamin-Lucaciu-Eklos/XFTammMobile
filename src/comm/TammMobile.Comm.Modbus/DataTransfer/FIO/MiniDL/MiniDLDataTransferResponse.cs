using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Tsm;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Modbus.DataTransfer.FIO.MiniDL
{
    public sealed class MiniDLDataTransferResponse : MiniDLDataTransferPacketBase
    {
        public MiniDLDataTransferResponse(byte[] byResponse)
        {
            Initialize(byResponse);
        }

        private void Initialize(byte[] byResponse)
        {
            if (byResponse == null || byResponse.Length == 0)
                throw new TsmException(Tsm.Result.OtherError, "Missing generic response data");

            using (MemoryStream msResponse = new MemoryStream(byResponse, false))
            {
                PacketID = BitConverter.ToUInt16(msResponse.ReadBigEndian(sizeof(ushort)), 0);
                Size = BitConverter.ToUInt16(msResponse.ReadBigEndian(sizeof(ushort)), 0);
                OperationCode = msResponse.ReadBigEndian(1)[0];
                ResultCode = msResponse.ReadBigEndian(1)[0];

                using (MemoryStream msResultData = new MemoryStream())
                {
                    byte[] bufResult = new byte[4096];
                    int bytesCount;
                    while ((bytesCount = msResponse.Read(bufResult, 0, bufResult.Length)) > 0)
                        msResultData.Write(bufResult, 0, bytesCount);

                    ResultData = msResultData.ToArray();
                }
            }
        }

        public override ushort Size
        {
            get;
            protected set;
        }

        public override byte OperationCode
        {
            get;
            protected set;
        }

        public byte ResultCode
        {
            get;
            private set;
        }

        public byte[] ResultData
        {
            get;
            private set;
        }
    }
}