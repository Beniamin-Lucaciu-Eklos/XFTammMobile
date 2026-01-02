using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices
{
    [ExcludeFromCodeCoverage]
    public class TammMobileDeviceSecurityKeysV1 : ITrnAcquireService<TammMobileDeviceSecurityKeysV1>,
                                                    ITrnClearService<TammMobileDeviceSecurityKeysV1>
    {
        public string Token { get; set; }

        public string InstallerKey { get; set; }

        public string K1 { get; set; }

        public string K2 { get; set; }

        public string ManagementKey { get; set; }

        public string Password { get; set; }

        public string Garante { get; set; }

        public virtual TammMobileDeviceSecurityKeysV1 Clear()
        {
            Token = null;
            InstallerKey = null;
            K1 = null;
            K2 = null;
            ManagementKey = null;
            Password = null;
            Garante = null;

            return this;
        }

        public virtual TammMobileDeviceSecurityKeysV1 Acquire(TammMobileDeviceSecurityKeysV1 other)
        {
            if (other is not null && other != this)
            {
                Token = other.Token;
                InstallerKey = other.InstallerKey;
                K1 = other.K1;
                K2 = other.K2;
                ManagementKey = other.ManagementKey;
                Password = other.Password;
                Garante = other.Garante;
            }

            return this;
        }
    }
}