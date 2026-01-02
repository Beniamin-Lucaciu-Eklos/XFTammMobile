using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth
{
    /// <summary>
    /// A application logged to TAMM API
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class LoggedApplicationV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Token)]
        public string Token { get; set; }
    }
}
