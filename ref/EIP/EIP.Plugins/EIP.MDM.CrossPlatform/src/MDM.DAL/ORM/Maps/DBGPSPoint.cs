using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.Maps
{
    [ExcludeFromCodeCoverage]
    public class DBGPSPoint
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Latitude), Latitude)
                .Add(nameof(Longitude), Longitude);
        }
    }
}
