using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using TammMobile.Core;
using Tsm;

namespace TammMobile.Comm.Enigma.Layers
{
    public class EnigmaConnection : IDisposable
    {
        private IEnigmaChannel _channel;
        private readonly byte[] DefaultKey = Channel.DefaultKey;
        private const bool IsEncrypt = false;

        public EnigmaConnection(ILowerLayer lowerLayer, uint maxPDU, int retryTimeout, uint nMaxRetries)
        {
            if (!TammMobileDebug.CommunicationDemo)
                _channel = new EnigmaChannelEx(lowerLayer, maxPDU, retryTimeout, nMaxRetries);
            else
            {
                Thread.Sleep(1000);
                _channel = new DemoEnigmaChannel();
            }
        }

        public void Read(EnigmaFieldBase attribute)
        {
            _channel.Exchange<IReadable>((byte)Function.Poll, attribute.StructureID, DefaultKey, IsEncrypt, null, attribute);
        }

        public void Write(EnigmaFieldBase attribute)
        {
            _channel.Exchange<IReadable>((byte)Function.Program, attribute.StructureID, DefaultKey, IsEncrypt, attribute, attribute);
        }

        public void Exec(EnigmaFieldBase attribute)
        {
            _channel.Exchange<IReadable>((byte)Function.Exec, attribute.StructureID, DefaultKey, IsEncrypt, attribute, null);
        }

        public void UploadFirmware(EnigmaFieldBase attribute)
        {
            _channel.Exchange<IReadable>((byte)Function.UploadFirmware, attribute.StructureID, DefaultKey, IsEncrypt, attribute, attribute);
        }

        public void Dispose()
        {
            _channel.Dispose();
        }
    }
}
