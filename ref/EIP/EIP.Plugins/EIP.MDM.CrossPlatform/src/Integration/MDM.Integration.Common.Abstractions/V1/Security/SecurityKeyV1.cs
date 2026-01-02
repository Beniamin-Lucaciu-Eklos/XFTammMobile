using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Security
{
    /// <summary>
    /// A security key
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SecurityKeyV1 : ITrnDto
    {
        /// <summary>
        /// Kind: Management, Password, Token, etc.
        /// </summary>
        [TrnMap(MdmProperty.Kind)]
        public MdmSecurityKeyKind Kind { get; set; }

        /// <summary>
        /// Value
        /// </summary>
        [TrnMap(MdmProperty.Value)]
        public string Value { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Kind), Kind).Add(nameof(Value), Value);
        }
    }
}