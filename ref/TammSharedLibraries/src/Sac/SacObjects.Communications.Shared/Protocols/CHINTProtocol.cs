using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class CHINTProtocol : BaseProtocol
    {
        private const int timeoutValue = 60000; // 60 seconds timeout

        private byte DLStartTag = 0x68;
        private byte DLEndTag = 0x16;
        private byte[] mSrvAddr;
        private byte mCliAddr = 0;
        private byte mNextSeq = 0;
        private byte[] mPassword =
            new byte[] { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x08, 0x07, 0x06, 0x05, 0x04, 0x03, 0x02, 0x01 };

        public struct PDU
        {
            public bool IsWrite;
            public byte Ctrl;
            public byte AppFn;
            public byte[] ObjectId;
            public byte[] ObjectVal;
        };

        public CHINTProtocol(IBaseDevice socketDev)
            : base(socketDev)
        {
            protoc = Protocolli.CHINT;
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            identifData = new IdentifyData(PersistentStoreGlobals.UNKNOWN_IDENTIFIER);

            LoggerManager.Debug("CHINT Session Start");

            PDU pdu = new PDU(); //Potrebbe essere usata una classe invece di una struttura?  Il metodo Recv non avrebbe bisongo del 'ref'
            Recv(ref pdu);
            Confirm();
            Recv(ref pdu);
            Confirm();
            //mSrvAddr = new byte[] { 0x01, 0x10, 0x08, 0x00 };

            // Change the main station address AFTER the identification
            mCliAddr = 0x02;

            identifData.idtlt = StringByteHelper.ByteArrayToString(mSrvAddr);

            MeterCommunicationResult res;
            if (identifData.idtlt != null)
            {
                LoggerManager.Info("ID {0} - Device reports to be {1}", _device.sHeaderLog, identifData.idtlt);
                _device.sHeaderLog = identifData.idtlt;
                res = MeterCommunicationResult.OK_OK;
            }
            else
            {
                identifData.idtlt = PersistentStoreGlobals.UNKNOWN_IDENTIFIER;
                res = (_device.ErrorCode == -1) ? MeterCommunicationResult.NOK_HostNotResponding : MeterCommunicationResult.NOK_MalformedPacket;
            }
            return res;
        }

        public override void EndSession(bool waitForAnswer)
        {
            LoggerManager.Debug("CHINT Session Stop");
        }

        private void Confirm()
        {
            PDU pdu;
            pdu.IsWrite = false;
            // Datalink layer
            pdu.Ctrl = 0x0B;
            // Application layer
            pdu.AppFn = 0x00;
            // User data
            pdu.ObjectId = new byte[] { 0x00, 0x00, 0x01, 0x00 };
            pdu.ObjectVal = null;
            Send(pdu);
        }

        public bool ReadObject(byte[] ObjectId, int ClassNum, ref byte[] ObjectVal)
        {
            PDU pdu;
            pdu.IsWrite = false;
            pdu.Ctrl = 0x7B;
            pdu.AppFn = (byte)(0x0B + ClassNum);
            pdu.ObjectId = ObjectId;
            pdu.ObjectVal = ObjectVal;
            if (SendRecv(ref pdu))
            {
                ObjectVal = pdu.ObjectVal;
                return true;
            }
            return false;
        }


        public bool WriteObject(byte[] ObjectId, byte[] ObjectVal)
        {
            PDU pdu;
            pdu.IsWrite = true;
            pdu.Ctrl = 0x7A;
            pdu.AppFn = 0x05;   // control command
            pdu.ObjectId = ObjectId;
            pdu.ObjectVal = ObjectVal;
            return SendRecv(ref pdu);
        }

        public bool SendRecv(ref PDU pdu)
        {
            Send(pdu);
            return Recv(ref pdu);
        }

        public void Send(PDU pdu)
        {
            // Add datalink header and footer
            List<byte> data = new List<byte>();

            data.Add(DLStartTag);

            int len = pdu.ObjectId.Length;
            if (pdu.ObjectVal != null)
                len += pdu.ObjectVal.Length;
            if (pdu.IsWrite)
                len += mPassword.Length;

            len = ((len + 8) << 2) | 2;

            data.Add((byte)(len & 0xFF));
            data.Add((byte)((len >> 16) & 0xFF));

            data.Add((byte)(len & 0xFF));
            data.Add((byte)((len >> 16) & 0xFF));

            data.Add(DLStartTag);

            List<byte> info = new List<byte>();
            info.Add(pdu.Ctrl);
            info.AddRange(mSrvAddr);
            info.Add(mCliAddr);
            info.Add(pdu.AppFn);

            int seq = (pdu.IsWrite) ? 0x70 : 0x60;
            info.Add((byte)seq);
            info.AddRange(pdu.ObjectId);
            if (pdu.ObjectVal != null)
                info.AddRange(pdu.ObjectVal);
            if (pdu.IsWrite)
                info.AddRange(mPassword);
            data.AddRange(info);

            data.Add(Checksum(info.ToArray()));

            data.Add(DLEndTag);

            _device.Send(data.ToArray());

            mNextSeq++;
            if (mNextSeq > 15)
                mNextSeq = 0;

            traficMeter.Tx.Increment(data.Count);
        }

        public bool Recv(ref PDU pdu)
        {
            int valOffset = 0;
            pdu.ObjectVal = null;
            bool last = false;
            bool first = true;
            while (!last)
            {
                byte[] data = { };

                if (_device.Receive(out data, 6, timeoutValue) != 6)   // Recv the header
                    return false;

                int len = data[1] | (data[2] << 8);
                int len2 = data[3] | (data[4] << 8);
                if (len != len2)
                    return false;
                len >>= 2;

                if (data[5] != DLStartTag)
                    return false;

                if (_device.Receive(out data, len + 2, 10000) != len + 2)
                    return false;

                traficMeter.Rx.Increment(data.Length + 6);

                pdu.Ctrl = data[0];

                byte[] Address = new byte[4];
                Array.Copy(data, 1, Address, 0, 4);
                if (mSrvAddr == null)
                    mSrvAddr = Address; // Inizializza solo sul primo messaggio
                else if (!mSrvAddr.SequenceEqual(Address))
                    return false;

                pdu.AppFn = data[6];
                byte flags = (byte)(data[7] & 0xF0); // For now, ..just ignore the RX sequence number
                first = (flags & 0x40) != 0;
                last = (flags & 0x20) != 0;

                byte cs1 = data[data.Length - 2];
                Array.Resize(ref data, len);    // removes the footer
                byte cs2 = Checksum(data);
                if (cs1 != cs2)
                    return false;

                len -= 8; // get the data info elements
                if (len < 4)
                    return false;

                pdu.ObjectId = new byte[4];
                Array.Copy(data, 8, pdu.ObjectId, 0, 4);

                len -= 4;
                if (len > 0)
                {
                    if (first || pdu.ObjectVal == null)
                        pdu.ObjectVal = new byte[len];
                    else
                        Array.Resize(ref pdu.ObjectVal, pdu.ObjectVal.Length + len);
                    Array.Copy(data, 12, pdu.ObjectVal, valOffset, len);
                    valOffset += len;
                }
                else
                    last = true;


            }
            return true;
        }

        private byte Checksum(byte[] data)
        {
            byte cs = 0;
            foreach (byte b in data)
                cs += b;
            return cs;
        }
    }
}
