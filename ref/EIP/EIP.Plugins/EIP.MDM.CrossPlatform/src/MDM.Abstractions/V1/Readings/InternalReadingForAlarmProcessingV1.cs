using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    [ExcludeFromCodeCoverage]
    public class InternalReadingForAlarmProcessingV1
    {
        /// <summary>
        /// Id from the M_IREAA
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Start date (yyyyMMddHHmmss): the record can be processed starting from this date
        /// </summary>
        public DateTime StartProcessingDate { get; set; }

        /// <summary>
        /// Device Id
        /// </summary>
        public string DeviceId { get; set; }

        /// <summary>
        /// Sampling Date
        /// </summary>
        public DateTime SamplingDate { get; set; }

        /// <summary>
        /// Reading type: VTR, VTM, VTE, ecc
        /// </summary>
        public MdmReadingMeasureType MeasureType { get; set; }

        /// <summary>
        /// Type(C = Chiusura mese/Monthly, I = Istantanea/Instantaneous, G= Giornaliera/Daily)
        /// </summary>
        public MdmReadingType ReadingType { get; set; }

        /// <summary>
        /// Status(0 = Ok, 1 = Error, 2 = Null, etc.)
        /// </summary>
        public MdmReadingValidity Validity { get; set; }

        /// <summary>
        /// Total Value
        /// </summary>
        public double TotalConsumption { get; set; }

        /// <summary>
        /// Service Kind
        /// </summary>
        public MdmServiceKind ServiceKind { get; set; }
    }
}
