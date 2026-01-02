using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Maps
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class), ExcludeFromCodeCoverage]
    public class ConsumerV1
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Code), Code)
                .Add(nameof(Description), Description)
                .Add(nameof(Address), Address);
        }
    }
}