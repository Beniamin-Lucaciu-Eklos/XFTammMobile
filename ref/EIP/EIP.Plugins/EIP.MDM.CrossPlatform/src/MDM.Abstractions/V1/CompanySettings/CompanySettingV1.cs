using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CompanySettingV1 : ITrnDto
    {
        public string Param { get; set; }
        public string Value { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Param), Param).Add(nameof(Value), Value);
        }
    }
}