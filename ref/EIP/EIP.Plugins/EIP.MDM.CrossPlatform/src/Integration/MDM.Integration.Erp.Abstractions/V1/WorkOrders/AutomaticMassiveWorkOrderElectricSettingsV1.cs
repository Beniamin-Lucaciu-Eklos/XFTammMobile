using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class AutomaticMassiveWorkOrderElectricSettingsV1 : ITrnDto
    {
        /// <summary>
        /// Creation start day from the end of the month
        /// </summary>
        [TrnMap(MdmProperty.CreationStartDayFromTheEndOfTheMonth)]
        public int? CreationStartDayFromTheEndOfTheMonth { get; set; }

        /// <summary>
        /// Creation start time
        /// </summary>
        [TrnMap(MdmProperty.CreationStartTime)]
        public TimeSpan? CreationStartTime { get; set; }

        /// <summary>
        /// Creation end day from the rnd of the month
        /// </summary>
        [TrnMap(MdmProperty.CreationEndDayFromTheEndOfTheMonth)]
        public int? CreationEndDayFromTheEndOfTheMonth { get; set; }

        /// <summary>
        /// Creation end time
        /// </summary>
        [TrnMap(MdmProperty.CreationEndTime)]
        public TimeSpan? CreationEndTime { get; set; }

        /// <summary>
        /// Creation strategy
        /// </summary>
        [TrnMap(MdmProperty.CreationStrategy)]
        public MdmAutomaticMassiveWorkOrderCreationStrategy? CreationStrategy { get; set; }

        /// <summary>
        /// Execution start day
        /// </summary>
        [TrnMap(MdmProperty.ExecutionStartDay)]
        public int? ExecutionStartDay { get; set; }

        /// <summary>
        /// Execution start time
        /// </summary>
        [TrnMap(MdmProperty.ExecutionStartTime)]
        public TimeSpan? ExecutionStartTime { get; set; }

        /// <summary>
        /// Execution end day
        /// </summary>
        [TrnMap(MdmProperty.ExecutionEndDay)]
        public int? ExecutionEndDay { get; set; }

        /// <summary>
        /// Execution end time
        /// </summary>
        [TrnMap(MdmProperty.ExecutionEndTime)]
        public TimeSpan? ExecutionEndTime { get; set; }

        /// <summary>
        /// Execution sign
        /// </summary>
        [TrnMap(MdmProperty.ExecutionSign)]
        public MdmElectricReadingSign? ExecutionSign { get; set; }

        /// <summary>
        /// Enabled
        /// </summary>
        [TrnMap(MdmProperty.IsEnabled)]
        public bool IsEnabled { get; set; }
    }

    public class AutomaticMassiveWorkOrderElectricSettingsV1Extended: AutomaticMassiveWorkOrderElectricSettingsV1
    {
        public DateTime LastCheck { get; set; }
        public bool IncludeInfoSupplyPointGroup { get; set; }
    }
}
