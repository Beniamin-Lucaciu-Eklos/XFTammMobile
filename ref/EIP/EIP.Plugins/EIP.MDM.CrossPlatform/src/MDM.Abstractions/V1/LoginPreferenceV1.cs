using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class LoginPreferenceV1
    {
        public string Type { get; set; }
        public string Value { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Type), Type).Add(nameof(Value), Value);
        }
    }
}