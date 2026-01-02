using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Tsm;

namespace TammMobile.Comm.Enigma.Layers
{
    public interface IEnigmaChannel : IDisposable
    {
        T Exchange<T>(byte functionID, byte structureID, byte[] key, bool encrypt, IWriteable requestData, T responseHolder) where T : IReadable;
    }
}
