using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaymentThresholds
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class PrepaymentThresholdV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// SupplyPoint
        /// </summary>
        [TrnMap(MdmProperty.SupplyPoint)]
        public SupplyPointMainInfoV1 SupplyPoint { get; set; }

        [TrnMap(MdmProperty.PrepaymentAlarmThreshold)]
        public double? PrepaymentAlarmThreshold { get; set; }

        [TrnMap(MdmProperty.PrepaymentThreshold)]
        public double? PrepaymentThreshold { get; set; }

        [TrnMap(MdmProperty.PrepaymentAlarmThresholdExpirationDate)]
        public DateTime? PrepaymentAlarmThresholdExpirationDate { get; set; }

        [TrnMap(MdmProperty.PrepaymentThresholdExpirationDate)]
        public DateTime? PrepaymentThresholdExpirationDate { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id).AddIf(() => nameof(SupplyPoint), SupplyPoint?.Id);
        }
    }
}