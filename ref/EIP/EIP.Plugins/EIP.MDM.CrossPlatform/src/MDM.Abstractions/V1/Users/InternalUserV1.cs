using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users
{
    [ExcludeFromCodeCoverage]
    public class InternalUserV1 : UserV1
    {
        public bool HasAdminPermission { get; set; }
    }
}
