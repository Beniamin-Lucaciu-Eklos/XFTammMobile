using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class DeviceDisplayPropertiesV1
    {
        public List<string> DeviceDisplayCustomMessages { get; set; }

        public string DeviceDisplayTraderDescription { get; set; }

        public string DeviceDisplayTraderPhoneNumber { get; set; }

        public string DeviceDisplayCustomerCode { get; set; }

        public DateTime? DeviceDisplaySupplyContractStartDate { get; set; }

        public DeviceDisplayPropertiesV1()
        {
            DeviceDisplayCustomMessages = new List<string>();
        }
    }
}