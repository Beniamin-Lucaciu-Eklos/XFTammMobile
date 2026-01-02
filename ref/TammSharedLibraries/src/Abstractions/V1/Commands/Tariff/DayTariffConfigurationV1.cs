using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.Tamm.Abstractions.V1.Commands.Tariff
{
    /// <summary>
    /// Content about day tariff configuration
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DayTariffConfigurationV1 : ITrnDto, ITrnCloneService<DayTariffConfigurationV1>
    {
        /// <summary>
        /// Configuration day
        /// </summary>
        [TrnMap(TammSharedProperty.Day)]
        public MdmTariffDay? Day { get; set; }

        /// <summary>
        /// List of day configurations
        /// </summary>
        [TrnMap(TammSharedProperty.Configurations)]
        public List<TariffConfigurationV1> Configurations { get; set; }

        public DayTariffConfigurationV1 Clone()
        {
            var dtc=new DayTariffConfigurationV1();
            dtc.Day=Day;

            if(Configurations is not null)
            {
                dtc.Configurations = new List<TariffConfigurationV1>();
                foreach(var tc in Configurations)
                {
                    dtc.Configurations.Add(tc.Clone());
                }
            }

            return dtc;
        }
    }
}