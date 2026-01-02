using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Comm;

namespace TammMobile.Comm.Enigma.Layers
{
    public class EnigmaSettings : LayerSettings
    {
        public const int DefaultTimeout = 2500;
        public const int DefaultRetries = 5;
        public const int DefaultBaudRate = 115200;
        public const Tsm.Comm.StopBits DefaultStopBits = Tsm.Comm.StopBits.One;
        public const uint DefaultMaxPDU = 1024;

        public EnigmaSettings(int timeout, int connectionRetries, IPhysicalConnectionSettings physicalSettings,
                                Func<bool> keepConnectionOpened, Func<bool> keepPhysicalLayerOpened)
            : base(timeout, connectionRetries, physicalSettings, keepConnectionOpened, keepPhysicalLayerOpened)
        {
            MaxPDU = DefaultMaxPDU;
        }

        public uint MaxPDU { get; protected set; }

        public override EnigmaSettings ShallowCopy<EnigmaSettings>()
        {
            EnigmaSettings shallowCopy = (EnigmaSettings)this.MemberwiseClone();
            return shallowCopy;
        }
    }
}
