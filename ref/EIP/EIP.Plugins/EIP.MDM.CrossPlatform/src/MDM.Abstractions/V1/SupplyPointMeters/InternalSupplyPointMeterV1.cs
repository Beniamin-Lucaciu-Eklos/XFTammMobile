using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters
{
    [ExcludeFromCodeCoverage]
    public class InternalSupplyPointMeterV1 : ITrnDto
    {
        public InternalSupplyPointMeterV1() { }

        public string Id { get; set; }

        public string SupplyPointId { get; set; }

        public string MeterId { get; set; }

        public DateTime? InstallationDate { get; set; }

        public DateTime? RemovalDate { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Id), Id)
                .Add(nameof(SupplyPointId), SupplyPointId)
                .Add(nameof(MeterId), MeterId);
        }
    }
}