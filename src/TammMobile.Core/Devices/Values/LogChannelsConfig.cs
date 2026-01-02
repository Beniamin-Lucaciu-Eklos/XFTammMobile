using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices.Values
{
    public class LogChannelsConfig : Dictionary<int, LogChannelConfig>
    {
        public override string ToString()
        {
            return new TrnStringBuilder(nameof(LogChannelsConfig), this);
        }
    }
}
