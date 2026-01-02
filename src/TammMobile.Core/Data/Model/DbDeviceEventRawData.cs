using System;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TUFramework.TerranovaORM;

namespace TammMobile.Core.Data
{
    public class DbDeviceEventRawData
    {
        [Load(true)]
        [IdentityColumn()]
        public long Id { get; set; }

        [Load(true)]
        public string OperatorId { get; set; }

        [Load(true)]
        public string SerialNumber { get; set; }

        [Load(true)]
        public string SupplyPointCode { get; set; }

        [Load(true)]
        public DeviceModelKind ModelKind { get; set; }

        [Load(true)]
        public MdmDeviceEventQueue EventQueue { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime SearchTimestamp { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime Timestamp { get; set; }

        [Load(true)]
        public string Content { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? SentDate { get; set; }

        public DeviceEvent DeviceEvent { get; set; }

        [Load(true)]
        public string ProcessingSessionId { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmmssfff)]
        public DateTime? ProcessingDate { get; set; }
    }
}