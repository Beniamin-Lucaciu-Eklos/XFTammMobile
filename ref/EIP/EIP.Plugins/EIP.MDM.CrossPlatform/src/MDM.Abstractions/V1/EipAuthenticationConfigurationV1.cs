using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1
{
    [ExcludeFromCodeCoverage]
    public class EipAuthenticationConfigurationV1
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public bool IsPasswordEncrypted { get; set; }
        public TrnAuthenticationKind AuthenticationKind { get; set; }

        public EipAuthenticationConfigurationV1 Acquire()
        {
            var res = new EipAuthenticationConfigurationV1()
            {
                Username = this.Username,
                Password = this.Password,
                IsPasswordEncrypted = this.IsPasswordEncrypted,
                AuthenticationKind = this.AuthenticationKind
            };

            return res;
        }
    }
}
