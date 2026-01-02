using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    [ExcludeFromCodeCoverage]
    public class InternalLoadProfileForAlarmProcessingV1
    {
        /// <summary>
        /// Id from the M_ILPQA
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
        /// Load profile type: Active Energy Import, Active Energy Export, ecc
        /// </summary>
        public MdmQuarterHourLoadProfileMeasureType MeasureType { get; set; }

        /// <summary>
        /// Receiving Date
        /// </summary>
        public DateTime ReceivingDate { get; set; }

        /// <summary>
        /// Source (‘H’ = HES, ‘M’ = Mobile, ‘I’ = Imported)
        /// </summary>
        public MdmExternalDataSource Source { get; set; }

        /// <summary>
        /// Importing Date
        /// </summary>
        public DateTime ImportingDate { get; set; }

        /// <summary>
        /// Number of OK samples
        /// </summary>
        public int? NSamplesOK { get; set; }

        /// <summary>
        /// Number of OutOfRange/Invalid samples
        /// </summary>
        public int? NSamplesKO { get; set; }

        /// <summary>
        /// Number of Null samples
        /// </summary>
        public int? NSamplesNull { get; set; }

        /// <summary>
        /// Number of Outage samples
        /// </summary>
        public int? NSamplesOutage { get; set; }

        /// <summary>
        /// Service Kind
        /// </summary>
        public MdmServiceKind ServiceKind { get; set; }
    }
}
