using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour
{
    [ExcludeFromCodeCoverage]
    public class InternalQuarterHourLoadProfileRawDataV1 : QuarterHourLoadProfileRawDataV1
    {
        /// <summary>
        /// Source ('H' = HES, 'M' = Mobile, 'I' = Imported)
        /// </summary>
        [TrnMap(MdmProperty.Source)]
        public MdmExternalDataSource? Source { get; set; }

        /// <summary>
        /// Receiving date
        /// </summary>
        [TrnMap(MdmProperty.ReceivingDate)]
        public DateTime ReceivingDate { get; set; }

        /// <summary>
        /// Time Zone
        /// </summary>
        [TrnMap(MdmProperty.TimeZone)]
        public TrnTimeZone TimeZone { get; set; }

        public InternalQuarterHourLoadProfileRawDataV1(QuarterHourLoadProfileRawDataV1 dtoItem, MdmExternalDataSource? source, DateTime receivingDate, TrnTimeZone timeZone) : base(dtoItem)
        {
            Source = source;
            ReceivingDate = receivingDate;
            TimeZone = timeZone;
        }

        public InternalQuarterHourLoadProfileRawDataV1() : base() { }
    }
}
