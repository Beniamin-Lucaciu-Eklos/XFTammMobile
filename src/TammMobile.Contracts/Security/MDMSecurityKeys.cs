using TammMobile.Contracts.MDMServiceAMMReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Security
{
    public class MDMSecurityKeys
    {
        public string WSModelName { get; set; }
        public string WSProfile { get; set; }
        public string WSIDTLT { get; set; }
        public MDMKey[] WSKeys { get; set; }
        public IDeviceKeys Keys { get; set; }
    }
}
