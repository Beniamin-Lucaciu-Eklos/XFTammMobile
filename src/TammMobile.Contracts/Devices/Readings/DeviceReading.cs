using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings
{
    public class DeviceReading
    {
        public DeviceReading()
        {
            Data = new List<DeviceReadingSample>();
        }

        public DateTime Timestamp { get; set; }
        public DeviceReadingValidity Validity { get; set; }
        public DeviceReadingSamplingKind SamplingKind { get; set; }
        public uint? SamplingPeriod { get; set; }

        public List<DeviceReadingSample> Data { get; private set; }

        public object RawData { get; set; }
    }
}