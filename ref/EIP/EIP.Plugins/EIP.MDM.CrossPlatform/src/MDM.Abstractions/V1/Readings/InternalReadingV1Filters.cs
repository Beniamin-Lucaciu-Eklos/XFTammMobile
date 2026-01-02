using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    [ExcludeFromCodeCoverage]
    public class InternalReadingV1Filters : ReadingV1Filters
    {
        public TrnEnumFilter<MdmServiceKind> Service { get; set; }
    }
}
