using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Configuration
{
    [ExcludeFromCodeCoverage, TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface)]
    public class MeasurementProgrammingElectricConfigurationV1
    {
        public bool BidirectionalSupply { get; set; }

        public List<MdmExternalSizeClassKind> SizeClass { get; set; }

        public List<MdmPhysicalDeliveryPointsCategory> SupplyPointCategories { get; set; }

        public MeasurementProgrammingPowerCriteriaV1 PowerCriteria { get; set; }

        public List<MdmReadingMeasureType> DailyClosureMeasurementTypes { get; set; }

        public List<MdmQuarterHourLoadProfileMeasureType> LoadProfileMeasurementTypes { get; set; }
    }
}
