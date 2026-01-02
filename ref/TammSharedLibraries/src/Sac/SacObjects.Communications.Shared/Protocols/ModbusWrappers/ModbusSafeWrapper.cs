using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Devices;
using System;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols.ModbusWrappers
{
    public class ModbusSafeWrapper : ModbusTCPWrapper
    {
        private readonly SafeTcpCrypter TcpScrambler;

        public ModbusSafeWrapper(IBaseDevice Device, BaseProtocol.TraficMeter traficMeter, MasterSlave masterSlave = MasterSlave.Master) : base(Device, traficMeter, masterSlave)
        {
            TcpScrambler = new SafeTcpCrypter();
        }

        protected override byte[] BuildStandardMessage(byte[] data)
        {
            LoggerManager.Debug($"ID {CommunicationDevice.sHeaderLog} - Sending message: {StringByteHelper.ByteArrayToString(data)}");
            byte[] encrypted_payload = TcpScrambler.Wrap(data);
            const int MBAP_HEADER_SIZE = 6;
            byte[] request = new byte[MBAP_HEADER_SIZE + encrypted_payload.Length];
            request[0] = (byte)(PacketCounter >> 8);
            request[1] = (byte)PacketCounter;
            PacketCounter++;
            request[2] = 0;
            request[3] = 2;
            request[4] = (byte)(encrypted_payload.Length >> 8);
            request[5] = (byte)encrypted_payload.Length;
            Array.Copy(encrypted_payload, 0, request, 6, encrypted_payload.Length);
            return request;
        }

        protected override int ReceiveBytes(out byte[] header, out byte[] message, int iUnused, int iMillisecondsTimeOut)
        {
            int esito = base.ReceiveBytes(out header, out message, iUnused, iMillisecondsTimeOut);
            if (esito > 0 && header[3] == 2)
            {
                message = TcpScrambler.Unwrap(message);
                if (message is null)
                {
                    esito = -(int)MODBUS_Error_Code.SECURITY_FAIL;
                    LoggerManager.Warn($"ID {CommunicationDevice.sHeaderLog} - Received message can't be decode");
                }
                else
                {
                    esito = message.Length;
                    LoggerManager.Debug($"ID {CommunicationDevice.sHeaderLog} - Received {esito} bytes for message: {StringByteHelper.ByteArrayToString(message)}");
                }
            }
            return esito;
        }
        protected override bool isCorrectProtocolId(ushort protocolId)
        {
            return protocolId == 2;
        }

        public void Update(string Idtlt, UInt32 ScrambledCounter)
        {
            TcpScrambler.UpdateInfo(Idtlt, ScrambledCounter);
        }
        public void Update(byte[] key)
        {
            TcpScrambler.UpdateInfo(key);
        }
        public byte[] Key()
        {
            return TcpScrambler.Key();
        }

        public byte[] Test_Wrap(byte[] message)
        {
            return TcpScrambler.Wrap(message);
        }

        public byte[] Test_UnWrap(byte[] message)
        {
            return TcpScrambler.Unwrap(message);
        }

        class SafeTcpCrypter
        {
            private string idtlt;
            private byte[] main;
            private byte[] init;
            public UInt32 frac;

            public SafeTcpCrypter() { }

            public void UpdateInfo(string idtlt, UInt32 frac)
            {
                this.frac = frac;
                init = new byte[12];
                this.idtlt = idtlt;
                byte[] id = Encoding.ASCII.GetBytes(idtlt);
                Array.Copy(id, init, Math.Min(id.Length, 8));
                if (main != null)
                    DecodeFrameCounter(frac);
            }
            public void UpdateInfo(byte[] main)
            {
                this.main = main;
                DecodeFrameCounter(frac);
            }

            public byte[] Key()
            { return main; }


            /* Note per la sicurezza:
            1) Implementare il metodo dispose per andare a sovrascrivere con 0 i byte del main prima di rilasciarlo
            2) La chiave potrebbe essere mantenuta cifrata e decifrata solo all'occorrenza
            */

            public static void CopyUIntInBigEndian(uint n, byte[] bytes, int offset)
            {
                bytes[offset] = (byte)(n >> 24);
                bytes[++offset] = (byte)(n >> 16);
                bytes[++offset] = (byte)(n >> 8);
                bytes[++offset] = (byte)(n);
            }

            public byte[] Wrap(byte[] data)
            {
                LoggerManager.Debug($"ID {idtlt} - Encoding packet #{frac}");
                CopyUIntInBigEndian(frac, init, 8);
                frac++;
                return SlimCryptoLib2.SlimCryptoLibInterface.GCM.SimpleEncrypt(data, main, init);
            }
            public byte[] Unwrap(byte[] data)
            {
                byte[] result;
                try
                {
                    result = SlimCryptoLib2.SlimCryptoLibInterface.GCM.SimpleDecrypt(data, main, init);
                }
                catch (Exception)
                {
                    result = null;
                }
                LoggerManager.Debug($"ID {idtlt} - Decoding packet #{frac - 1}: " + ((result != null) ? "OK" : "FAIL"));
                return result;
            }

            public void DecodeFrameCounter(UInt32 scrambled_frame_counter)
            {
                byte[] buffer = UintHelper.UIntToBigEndian(scrambled_frame_counter);
                init[8] = init[9] = init[10] = init[11] = 0;

                byte[] frame_counter = SlimCryptoLib2.SlimCryptoLibInterface.GCM.SimpleDecrypt(buffer, main, 0, null, init);
                frac = UintHelper.BigEndianToUInt(frame_counter);
            }
        }
    }
}
