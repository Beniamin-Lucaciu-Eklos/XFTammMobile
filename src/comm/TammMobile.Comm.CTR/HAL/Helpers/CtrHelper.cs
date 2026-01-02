using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.HAL.Strategies;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.HAL.Helpers
{
    public static class CtrHelper
    {
        public static CTRBaseProtocol GetProtocol(IDeviceModel model)
        {
            CTRBaseProtocol protocol;

            if (model.ProtocolVersion.HasFlag(TMProtocolVersions.CtrV2))
            {
                protocol = new CTRV2SocketProtocol(null);
                if (model.KeyC != null)
                    protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
                if (model.KeyGarante != null)
                    protocol.KEY_GARANTE = StringByteHelper.StringToByteArray(model.KeyGarante);
            }
            else if (model.ProtocolVersion.HasFlag(TMProtocolVersions.CtrV2PF))
            {
                protocol = new CTRV2SocketProtocolPF(null);
                if (model.KeyC != null)
                    protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
                if (model.KeyGarante != null)
                    protocol.KEY_GARANTE = StringByteHelper.StringToByteArray(model.KeyGarante);
            }
            else if (model.ProtocolVersion.HasFlag(TMProtocolVersions.CtrV8))
            {
                protocol = new CTRV8SocketProtocol(null);
                if (model.KeyC != null)
                    protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
            }
            else if (model.ProtocolVersion.HasFlag(TMProtocolVersions.CtrV8PF))
            {
                protocol = new CTRV8SocketProtocol(null);
                if (model.KeyC != null)
                    protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
            }
            else if (model.ProtocolVersion.HasFlag(TMProtocolVersions.CtrV8Cpl))
            {
                protocol = new CTRV8SocketProtocol(null);
                if (model.KeyC != null)
                    protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
            }
            else if (model.ProtocolVersion.HasFlag(TMProtocolVersions.CtrV8TS))
            {
                protocol = new CTRV8SocketProtocol(null);
                if (model.KeyC != null)
                    protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
            }
            else
                throw new NotImplementedException("Unsupported ProtocolVersion '" + model.ProtocolVersion.ToString() + "'");

            return protocol;
        }

        public static CTRBaseStrategy GetStrategy(IDeviceModel model)
        {
            CTRBaseProtocol protocol = GetProtocol(model);
            if (model.ProtocolVersion.HasFlag(TMProtocolVersions.CtrV2))
            {
                return new CTRV2_Socket_PF_Rx_Strategy((CTRV2SocketProtocol)protocol, new StrategyRegistry(), new CommandsContainer());
            }
            if (model.ProtocolVersion.HasFlag(TMProtocolVersions.CtrV2PF))
            {
                return new CTRV2_Socket_PF_Rx_Strategy((CTRV2SocketProtocolPF)protocol, new StrategyRegistry(), new CommandsContainer());
            }
            if (model.ProtocolVersion.HasFlag(TMProtocolVersions.CtrV8))
            {
                return new CTRV8_Socket_Base_Rx_Strategy((CTRV8SocketProtocol)protocol, new StrategyRegistry(), new CommandsContainer());
            }
            else if (model.ProtocolVersion.HasFlag(TMProtocolVersions.CtrV8PF))
            {
                protocol = new CTRV8SocketProtocol(null);
                protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
                return new CTRV8_Socket_PF_Rx_Strategy((CTRV8SocketProtocol)protocol, new StrategyRegistry(), new CommandsContainer());
            }
            else if (model.ProtocolVersion.HasFlag(TMProtocolVersions.CtrV8Cpl))
            {
                return new CTRV8_Socket_CPL_Rx_Strategy((CTRV8SocketProtocol)protocol, new StrategyRegistry(), new CommandsContainer());
            }
            else if (model.ProtocolVersion.HasFlag(TMProtocolVersions.CtrV8TS))
            {
                return new CTRV8_Socket_Tecnosystem_Rx_Strategy((CTRV8SocketProtocol)protocol, new StrategyRegistry(), new CommandsContainer());
            }
            else
                throw new NotImplementedException("Unsupported ProtocolVersion '" + model.ProtocolVersion.ToString() + "'");
        }

        public static int GetShortFramePacketSize(ITMDevice device)
        {
            if (device.Model.ProtocolVersion.HasFlag(TMProtocolVersions.CtrV2))
            {
                CTRV2SocketProtocol.CTRDataPacket packet = new CTRV2SocketProtocol.CTRDataPacket();
                return packet.sizeOf();
            }
            if (device.Model.ProtocolVersion.HasFlag(TMProtocolVersions.CtrV2PF))
            {
                CTRV2SocketProtocolPF.CTRDataPacket packet = new CTRV2SocketProtocolPF.CTRDataPacket();
                return packet.sizeOf();
            }
            else if ((device.Model.ProtocolVersion & TMProtocolVersions.CtrAnyV8) != 0)
            {
                CTRV8SocketProtocol.CTRDataPacket packet = new CTRV8SocketProtocol.CTRDataPacket();
                return packet.sizeOf();
            }
            else
                return 142;
        }

        public static int GetLongFrameFramePacketSize(ITMDevice device)
        {
            if ((device.Model.ProtocolVersion & TMProtocolVersions.CtrAnyV8) != 0)
            {
                CTRV8SocketProtocol.CTRDataPacket_TL packet = new CTRV8SocketProtocol.CTRDataPacket_TL();
                return packet.sizeOf();
            }
            else
                return 1026;
        }

        public static byte[] GetByteArray(float value)
        {
            uint uiValue = Convert.ToUInt32(value);
            return GetByteArray(uiValue);
        }

        public static byte[] GetByteArray(uint value)
        {
            byte[] bytes = new byte[3];
            for (int i = 0; i < 3; i++)
                bytes[i] = (byte)((value >> (2 - i) * 8) & 0xFF);
            return bytes;
        }

        public static int GetDecimalValueCount(float value)
        {
            return value.ToString(CultureInfo.InvariantCulture).TrimEnd('0').SkipWhile(c => c != '.').Skip(1).Count();
        }

        public static int GetDecimalValueCount(double value)
        {
            return value.ToString(CultureInfo.InvariantCulture).TrimEnd('0').SkipWhile(c => c != '.').Skip(1).Count();
        }

        public static string ToQualifiedDataDependent(this float value)
        {
            return value.ToString(CultureInfo.InvariantCulture).Replace(",", "").Replace(".", "");
        }

        public static byte[] GeneratePuk()
        {
            byte[] puk = new byte[16];

            Random autoRand = new Random();
            for (int ix = 0; ix < puk.Length; ++ix)
                puk[ix] = (byte)autoRand.Next(255);

            return puk;
        }

        public static TMDeviceStatus RemapStatus(byte? status)
        {
            if (!status.HasValue)
                return TMDeviceStatus.InError;

            if (status.Value == 0x0)
                return TMDeviceStatus.NotConfigured;
            else if (status.Value == 0x1)
                return TMDeviceStatus.Normal;
            else if (status.Value == 0x2)
                return TMDeviceStatus.Maintenance;
            else
                return TMDeviceStatus.InError;
        }

        public static byte? RemapStatus(TMDeviceStatus status)
        {
            if (status == TMDeviceStatus.NotConfigured)
                return 0x0;
            else if (status == TMDeviceStatus.Normal)
                return 0x1;
            else if (status == TMDeviceStatus.Maintenance)
                return 0x2;


            return null;
        }
    }
}
