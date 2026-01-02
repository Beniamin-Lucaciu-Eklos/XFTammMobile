using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceDataForAlarmProcessingV1
    {
        /// <summary>
        /// Id from the M_IDEDA
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Device Id
        /// </summary>
        public string DeviceId { get; set; }

        /// <summary>
        /// Data Code
        /// </summary>
        public string DataCode { get; set; }

        /// <summary>
        /// Source Acquisition date (format yyyyMMddHHmmss)
        /// </summary>
        public DateTime AcquisitionDate { get; set; }

        /// <summary>
        /// Raw Value
        /// </summary>
        public string RawValue { get; set; }

        /// <summary>
        /// Unit of Measure
        /// </summary>
        public string UnitOfMeasure { get; set; }

        /// <summary>
        /// Service Kind
        /// </summary>
        public MdmServiceKind ServiceKind { get; set; }
    }
}
