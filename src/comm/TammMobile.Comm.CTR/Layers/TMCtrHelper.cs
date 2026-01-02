using SACObjects.Communications;
using SACObjects.Communications.Devices;
using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using SharedDataStore;
using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Layers
{
    public static class TMCtrHelper
    {
        public static ICtrBaseProtocol GetProtocol(IDeviceModel model, IBaseDevice device)
        {
            ICtrBaseProtocol protocol;

            if (model.ProtocolVersion.HasFlag(ProtocolVersion.CTR_V2))
            {
                protocol = new CtrV2SocketProtocol(device);
                //if (model.KeyC != null)
                //    protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
                //if (model.KeyGarante != null)
                //    protocol.KEY_GARANTE = StringByteHelper.StringToByteArray(model.KeyGarante);
            }
            else if (model.ProtocolVersion.HasFlag(ProtocolVersion.CTR_V2_PF))
            {
                protocol = new CtrV2PfSocketProtocol(device);
                //if (model.KeyC != null)
                //    protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
                //if (model.KeyGarante != null)
                //    protocol.KEY_GARANTE = StringByteHelper.StringToByteArray(model.KeyGarante);
            }
            else if (model.ProtocolVersion.HasFlag(ProtocolVersion.CTR_V8))
            {
                protocol = new CtrV8SocketProtocol(device);
                //if (model.KeyC != null)
                //    protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
            }
            else if (model.ProtocolVersion.HasFlag(ProtocolVersion.CTR_V8_PF))
            {
                protocol = new CtrV8SocketProtocol(device);
                //if (model.KeyC != null)
                //    protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
            }
            else if (model.ProtocolVersion.HasFlag(ProtocolVersion.CTR_V8_CPL))
            {
                protocol = new CtrV8SocketProtocol(device);
                //if (model.KeyC != null)
                //    protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
            }
            else if (model.ProtocolVersion.HasFlag(ProtocolVersion.CTR_V8_TS))
            {
                protocol = new CtrV8SocketProtocol(device);
                //if (model.KeyC != null)
                //    protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
            }
            else
                throw new NotSupportedException($"Unsupported ProtocolVersion: {model.ProtocolVersion}");

            return protocol;
        }
    }
}
