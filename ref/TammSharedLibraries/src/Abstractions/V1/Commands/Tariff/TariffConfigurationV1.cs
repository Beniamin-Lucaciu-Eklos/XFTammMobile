using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.Tamm.Abstractions.V1.Commands.Tariff
{
    /// <summary>
    /// Content about tariff configuration
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class TariffConfigurationV1 : ITrnDto, ITrnCloneService<TariffConfigurationV1>
    {
        public static TimeSpan DefaultMdmTariffMidnight => new TimeSpan(23, 59, 59);

        /// <summary>
        /// Configuration code
        /// </summary>
        [TrnMap(TammSharedProperty.Code)]
        public string Code { get; set; }

        /// <summary>
        /// End time
        /// </summary>
        [TrnMap(TammSharedProperty.EndTime)]
        public TimeSpan? EndTime { get; set; }

        public TariffConfigurationV1 Clone()
        {
            return new TariffConfigurationV1
            {
                Code = Code,
                EndTime = EndTime
            };
        }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Code), Code).Add(nameof(EndTime), EndTime);
        }
    }
}
