using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.Maps
{
    [ExcludeFromCodeCoverage]
    public class DBMeterInfo : DBMeterMainInfo
    {
        public DBGPSPoint Position { get; set; }
        public string Manufacturer { get; set; }
        public string Gauge { get; set; }
        public DBConsumer Consumer { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
               .AddIf(() => nameof(Position), Position)
               .Add(nameof(Manufacturer), Manufacturer)
               .Add(nameof(Gauge), Gauge)
               .AddIf(() => nameof(Consumer), Consumer);
        }
    }
}
