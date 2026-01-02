using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Core.Devices
{
    public abstract class DeviceReadingDataBase
    {
        public string SupplyPointCode { get; set; }

        public bool? DisconnectableSupply { get; set; }

        public bool? BidirectionalSupply { get; set; }

        public uint? ReductionFactor { get; set; }
    }
}