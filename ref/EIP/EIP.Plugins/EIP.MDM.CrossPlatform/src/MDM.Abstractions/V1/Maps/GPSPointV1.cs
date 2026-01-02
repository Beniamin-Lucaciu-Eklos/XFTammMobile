using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Maps
{
    [ExcludeFromCodeCoverage]
    public class GPSPointSimpleV1
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Latitude), Latitude).Add(nameof(Longitude), Longitude);
        }
    }
}