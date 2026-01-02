using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Work Order: could be a macro-phase or a micro-phase
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderPhaseV1 : ITrnDto
    {
        /// <summary>
        /// Code 
        /// </summary>
        [TrnMap(MdmProperty.Code)]
        public string Code { get; set; }

        /// <summary>
        /// Localized Description 
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Start date
        /// </summary>
        [TrnMap(MdmProperty.StartDate)]
        public DateTime? StartDate { get; set; }


        public static WorkOrderPhaseV1 Create(string code, DateTime startDate)
        {
            return new WorkOrderPhaseV1()
            {
                Code = code,
                StartDate = startDate,
            };
        }
    }
}
