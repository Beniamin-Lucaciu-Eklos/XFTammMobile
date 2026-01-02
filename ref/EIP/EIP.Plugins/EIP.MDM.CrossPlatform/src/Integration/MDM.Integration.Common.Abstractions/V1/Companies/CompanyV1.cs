using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies
{
    /// <summary>
    /// A Company
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CompanyV1 : CompanyMainInfoV1
    {
        /// <summary>
        /// Internal Id.
        /// Mandatory in POST.
        /// </summary>
        [TrnMap(MdmProperty.InternalId)]
        public string InternalId { get; set; }

        /// <summary>
        /// External Id
        /// </summary>
        [TrnMap(MdmProperty.ExternalId)]
        public string ExternalId { get; set; }

        /// <summary>
        /// Code
        /// </summary>
        [TrnMap(MdmProperty.Code)]
        public string Code { get; set; }

        /// <summary>
        /// Language
        /// </summary>
        [TrnMap(MdmProperty.Language)]
        public TrnEnum<TrnLanguage> Language { get; set; }

        /// <summary>
        /// Daylight saving time (DST)
        /// </summary>
        [TrnMap(MdmProperty.DaylightSavingTime)]
        public TrnEnum<TrnDaylightSavingTime> DaylightSavingTime { get; set; }

        /// <summary>
        /// Time zone
        /// </summary>
        [TrnMap(MdmProperty.TimeZone)]
        public TrnEnum<TrnTimeZone> TimeZone { get; set; }

        /// <summary>
        /// End of Gas day
        /// </summary>
        [TrnMap(MdmProperty.EndOfGasDay)]
        public TimeSpan? EndOfGasDay { get; set; }

        /// <summary>
        /// End of Gas day
        /// </summary>
        [TrnMap(MdmProperty.EndOfElectricDay)]
        public TimeSpan? EndOfElectricDay { get; set; }

        /// <summary>
        /// End of Gas day
        /// </summary>
        [TrnMap(MdmProperty.EndOfWaterDay)]
        public TimeSpan? EndOfWaterDay { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).Add(nameof(ExternalId), ExternalId);
        }
    }
}