using System;
using System.Collections.Generic;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TUFramework.TerranovaORM;

namespace TammMobile.Core.Data
{
    public class DbDeviceReadingRawData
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
        public DeviceMeasureKind MeasureKind { get; set; }

        [Load(true)]
        public DeviceMeasureSamplingKind SamplingKind { get; set; }

        [Load(true)]
        public DeviceMeasureRepresentation Representation { get; set; }

        [Load(true)]
        public UnitMeasure UnitOfMeasure { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime SearchTimestamp { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime Timestamp { get; set; }

        [Load(true)]
        public string Content { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? SentDate { get; set; }

        public List<DeviceMeasureSampleMainInfo> MeasureSamples { get; set; }

        [Load(true)]
        public string ProcessingSessionId { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmmssfff)]
        public DateTime? ProcessingDate { get; set; }
    }
}