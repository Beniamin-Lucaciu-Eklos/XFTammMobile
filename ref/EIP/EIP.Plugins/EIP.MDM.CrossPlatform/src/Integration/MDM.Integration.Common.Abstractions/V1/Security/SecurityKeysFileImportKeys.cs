using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Security
{
    public class DeviceSecurityKeysFileColumns
    {
        public KeyValuePair<string, string> IDTLT { get; set; }

        public KeyValuePair<string, string> KEY_BROADCAST { get; set; }

        public KeyValuePair<string, string> KEY_INSTALLER { get; set; }

        public KeyValuePair<string, string> KEY_GARANTE { get; set; }

        public KeyValuePair<string, string> KEY_MANAGEMENT { get; set; }

        public KeyValuePair<string, string> KEY_NETWORK { get; set; }

        public KeyValuePair<string, string> PROF { get; set; }

        public KeyValuePair<string, string> USN0 { get; set; }

        public KeyValuePair<string, string> PSW0 { get; set; }

        public KeyValuePair<string, string> USN1 { get; set; }

        public KeyValuePair<string, string> PSW1 { get; set; }
    }
}
