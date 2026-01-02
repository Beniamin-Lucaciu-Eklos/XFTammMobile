using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkForceExecutionInfoV1 : ITrnDto
    {
        public string OperatorExternalId { get; set; }

        public string OperationalUnitExternalId { get; set; }

        public DateTime? AppointmentDate { get; set; }

        public bool? CustomerAttending { get; set; }

        public string OperatorNotes { get; set; }

        public string PositionAddress { get; set; }

        public string PositionMunicipality { get; set; }
    }
}
