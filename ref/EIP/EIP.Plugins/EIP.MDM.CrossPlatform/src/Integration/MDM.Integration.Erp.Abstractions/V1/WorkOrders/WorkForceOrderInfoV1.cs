using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    ///Information for "on field" work order execution
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkForceOrderInfoV1 : ITrnDto
    {
        /// <summary>
        /// Position for on field execution: Address
        /// </summary>
      [TrnMap(MdmProperty.PositionAddress)]
        public string PositionAddress { get; set; }

        /// <summary>
        /// Position for on field execution: Municipality
        /// </summary>
        [TrnMap(MdmProperty.PositionMunicipality)]
        public string PositionMunicipality { get; set; }

        /// <summary>
        /// Operator Id (External Id)
        /// </summary>
        [TrnMap(MdmProperty.OperatorExternalId)]
        public string OperatorExternalId { get; set; }

        /// <summary>
        /// Operational Unit Id (External Id)
        /// </summary>
        [TrnMap(MdmProperty.OperationalUnitExternalId)]
        public string OperationalUnitExternalId { get; set; }

        /// <summary>
        /// Appointment Date
        /// </summary>
        [TrnMap(MdmProperty.AppointmentDate)]
        public DateTime? AppointmentDate { get; set; }

        /// <summary>
        /// Customer Phone Number 
        /// </summary>
        [TrnMap(MdmProperty.CustomerPhoneNumber)]
        public string CustomerPhoneNumber { get; set; }

        /// <summary>
        /// Customer Description
        /// </summary>
        [TrnMap(MdmProperty.CustomerDescription)]
        public string CustomerDescription { get; set; }

        /// <summary>
        /// Notes for on field execution
        /// </summary>
        [TrnMap(MdmProperty.Notes)]
        public string Notes { get; set; }

    }
}
