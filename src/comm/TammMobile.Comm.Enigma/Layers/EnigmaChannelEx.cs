using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Tsm;

namespace TammMobile.Comm.Enigma.Layers
{
    public class EnigmaChannelEx : IEnigmaChannel
    {
        private Channel _innerChannel;

        public EnigmaChannelEx(ILowerLayer lowerLayer, uint maxPDU, int retryTimeout, uint nMaxRetries)
        {
            _innerChannel = Channel.Create(lowerLayer, maxPDU,
                                            Convert.ToUInt32(retryTimeout, CultureInfo.InvariantCulture),
                                            nMaxRetries);
        }

        public static EnigmaChannelEx Create(ILowerLayer lowerLayer, uint maxPDU, int retryTimeout, uint nMaxRetries)
        {
            return new EnigmaChannelEx(lowerLayer, maxPDU, retryTimeout, nMaxRetries);
        }

        public T Exchange<T>(byte functionID, byte structureID, byte[] key, bool encrypt, IWriteable requestData, T responseHolder) where T : IReadable
        {
            return _innerChannel.Exchange<T>(functionID, structureID, key, encrypt, requestData, responseHolder);
        }

        public void Dispose()
        {
            _innerChannel.Dispose();
        }
    }
}
