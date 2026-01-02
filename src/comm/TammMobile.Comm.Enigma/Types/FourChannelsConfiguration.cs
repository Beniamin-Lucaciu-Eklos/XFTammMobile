using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Enigma.Types
{
    public struct FourChannelsConfiguration
    {
        public ITMDeviceValue<EnigmaChannelConfiguration> ChannelConfiguration1 { get; set; }
        public ITMDeviceValue<EnigmaChannelConfiguration> ChannelConfiguration2 { get; set; }
        public ITMDeviceValue<EnigmaChannelConfiguration> ChannelConfiguration3 { get; set; }
        public ITMDeviceValue<EnigmaChannelConfiguration> ChannelConfiguration4 { get; set; }
    }
}
