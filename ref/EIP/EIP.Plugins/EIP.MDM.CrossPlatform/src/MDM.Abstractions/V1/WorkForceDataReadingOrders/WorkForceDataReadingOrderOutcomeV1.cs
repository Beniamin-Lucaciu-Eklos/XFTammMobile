using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkForceDataReadingOrderOutcomeV1 : ReadingBaseInfoV1
    {
        [TrnMap(MdmProperty.PositionAddress)]
        public string PositionAddress { get; set; }

        [TrnMap(MdmProperty.PositionMunicipality)]
        public string PositionMunicipality { get; set; }

        [TrnMap(MdmProperty.ReceivingDate)]
        public DateTime? ReceivingDate { get; set; }
    }
}
