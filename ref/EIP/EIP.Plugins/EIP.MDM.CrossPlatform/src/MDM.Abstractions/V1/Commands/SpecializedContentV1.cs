using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SpecializedContentV1 : TrnStringRawContent
    {
        public SpecializedContentV1() { }

        public SpecializedContentV1(TrnStringRawContentFormat format, string raw)
        {
            Format = format;
            Raw = raw;
        }
    }
}
