using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.CrossPlatform.Core.Abstractions.Security;

/// <summary>
/// Login input data
/// </summary>
[TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
public class TrnLoginInfoV1 : ITrnDto
{
    /// <summary>
    /// User name
    /// </summary>
    public string UserName { get; set; }
    /// <summary>
    /// Password (clear text)
    /// </summary>
    public string Password { get; set; }
    /// <summary>
    /// Application: string depending on Terranova EIP Platform configuration. Currently, TAMM Application name is \"@AMM\"
    /// </summary>
    public string Application { get; set; }
    /// <summary>
    /// Authentication type
    /// </summary>
    public TrnAuthenticationKind? AuthenticationKind { get; set; }
}
