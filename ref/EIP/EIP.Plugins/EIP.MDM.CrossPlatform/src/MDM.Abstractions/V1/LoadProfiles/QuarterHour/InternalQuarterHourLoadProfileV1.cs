using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour
{
    [ExcludeFromCodeCoverage]
    public class InternalQuarterHourLoadProfileV1
    {
        /// <summary>
        /// Id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Source ('H' = HES, 'M' = Mobile, 'I' = Imported)
        /// </summary>
        [TrnMap(MdmProperty.Source)]
        public TrnEnum<MdmExternalDataSource> Source { get; set; }

        /// <summary>
        /// Timestamp
        /// </summary>       
        [TrnMap(MdmProperty.Timestamp)]
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Physical Quantity
        /// </summary>
        [TrnMap(MdmProperty.PhysicalQuantity)]
        public TrnEnum<MdmQuarterHourLoadProfileMeasureType> PhysicalQuantity { get; set; }

        /// <summary>
        /// Values
        /// </summary>
        [TrnMap(MdmProperty.Values)]
        public double?[] Values { get; set; }

        /// <summary>
        /// Checks
        /// </summary>
        [TrnMap(MdmProperty.Checks)]
        public TrnEnum<MdmLoadProfileValidityRawData>[] Checks { get; set; }

        /// <summary>
        /// Company Internal Id (IDN)
        /// </summary>
        [TrnMap(MdmProperty.CompanyId)]
        public string CompanyId { get; set; }

        /// <summary>
        /// Device internal key (KSE).
        /// </summary>
        [TrnMap(MdmProperty.Key)]
        public string DeviceInternalKey { get; set; }

        /// <summary>
        /// PdM code.
        /// Length lower than 16 digits.
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointCode)]
        public string SupplyPointCode { get; set; }

        /// <summary>
        /// KAPI.
        /// </summary>
        [TrnMap(MdmProperty.PrimaryElementRatioTransformer)]
        public uint? PrimaryElementRatioTransformer { get; set; }

        /// <summary>
        /// KASI.
        /// </summary>
        [TrnMap(MdmProperty.SecondaryElementRatioTransformer)]
        public uint? SecondaryElementRatioTransformer { get; set; }
    }
}
