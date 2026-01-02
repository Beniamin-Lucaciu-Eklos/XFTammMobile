using System.Collections.Generic;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace TammMobile.Core.Security
{
    public interface IDeviceSecurityKeys : ITrnAcquireService<IDeviceSecurityKeys>,
                                    ITrnAcquireService<TammMobileDeviceSecurityKeysV1, IDeviceSecurityKeys>,
                                    ITrnClearService<IDeviceSecurityKeys>
    {
        IDeviceSecurityKeys AcquireValidKeysOnly(IDeviceSecurityKeys other);

        string Token { get; set; }
        string KeyT { get; set; }
        string KeyC { get; set; }
        string KeyGarante { get; set; }
        string User0 { get; set; }
        string User0Password { get; set; }
        char User0PasswordTypeId { get; set; }
        string User1 { get; set; }
        string User1Password { get; set; }
        string K1 { get; set; }
        string K2 { get; set; }

        bool HasToken { get; }
        bool HasKeyT { get; }
        bool HasKeyC { get; }
        bool HasUser0Password { get; }
        bool HasK1 { get; }
        bool HasK2 { get; }
        bool HasKeys(IEnumerable<MdmSecurityKeyKind> mandatoryItems);

        DeviceSecurityKeysSourceKind Kind { get; set; }
    }

    public class DeviceSecurityKeys : IDeviceSecurityKeys, ITrnClearService<DeviceSecurityKeys>
    {
        public static DeviceSecurityKeys Create()
        {
            return new DeviceSecurityKeys(DeviceSecurityKeysSourceKind.NotApplicable);
        }

        public static DeviceSecurityKeys Create(DeviceSecurityKeysSourceKind kind)
        {
            return new DeviceSecurityKeys(kind);
        }

        public static DeviceSecurityKeys Create(IDeviceSecurityKeys keys)
        {
            DeviceSecurityKeys newKeys = new DeviceSecurityKeys(keys.Kind)
            {
                Token = keys.Token,
                KeyT = keys.KeyT,
                KeyC = keys.KeyC,
                KeyGarante = keys.KeyGarante,
                User0 = keys.User0,
                User0Password = keys.User0Password,
                User0PasswordTypeId = keys.User0PasswordTypeId,
                User1 = keys.User1,
                User1Password = keys.User1Password,
                K1 = keys.K1,
                K2 = keys.K2,
            };

            return newKeys;
        }

        public static DeviceSecurityKeys Create(TammMobileDeviceSecurityKeysV1 keysV1, DeviceSecurityKeysSourceKind kind)
        {
            var keys = DeviceSecurityKeys.Create();

            keys.Acquire(keysV1);
            keys.Kind = kind;

            return keys;
        }

        public static DeviceSecurityKeys Create(IDeviceModel model)
        {
            var keys = new DeviceSecurityKeys(DeviceSecurityKeysSourceKind.Default);

            keys.KeyT = model.KeyT;
            keys.KeyC = model.KeyC;
            keys.KeyGarante = model.KeyGarante;
            keys.User0 = model.User0;
            keys.User0Password = model.User0Password;
            keys.User0PasswordTypeId = model.User0PasswordTypeId;

            return keys;
        }

        public static DeviceSecurityKeys CreateByUser0Password(string user0Password)
        {
            var keys = new DeviceSecurityKeys(DeviceSecurityKeysSourceKind.Default);

            keys.User0Password = user0Password;

            return keys;
        }

        private DeviceSecurityKeys(DeviceSecurityKeysSourceKind kind)
        {
            Clear();
            Kind = kind;
        }

        public DeviceSecurityKeys Clear()
        {
            Token = null;
            KeyT = null;
            KeyC = null;
            KeyGarante = null;
            User0 = null;
            User0Password = null;
            User0PasswordTypeId = char.MinValue;
            User1 = null;
            User1Password = null;
            K1 = null;
            K2 = null;
            Kind = DeviceSecurityKeysSourceKind.NotApplicable;

            return this;
        }

        IDeviceSecurityKeys ITrnClearService<IDeviceSecurityKeys>.Clear() => Clear();

        public IDeviceSecurityKeys Acquire(IDeviceSecurityKeys other)
        {
            if (other is not null && other != this)
            {
                Token = other.Token;
                KeyT = other.KeyT;
                KeyC = other.KeyC;
                KeyGarante = other.KeyGarante;
                User0 = other.User0;
                User0Password = other.User0Password;
                User0PasswordTypeId = other.User0PasswordTypeId;
                User1 = other.User1;
                User1Password = other.User1Password;
                K1 = other.K1;
                K2 = other.K2;
                Kind = other.Kind;
            }

            return this;
        }

        public IDeviceSecurityKeys AcquireValidKeysOnly(IDeviceSecurityKeys other)
        {
            if (other is not null && other != this)
            {
                if (!other.Token.IsNullOrWhiteSpace())
                    Token = other.Token;

                if (!other.KeyT.IsNullOrWhiteSpace())
                    KeyT = other.KeyT;

                if (!other.KeyC.IsNullOrWhiteSpace())
                    KeyC = other.KeyC;

                if (!other.KeyGarante.IsNullOrWhiteSpace())
                    KeyGarante = other.KeyGarante;

                if (!other.User0.IsNullOrWhiteSpace())
                    User0 = other.User0;

                if (!other.User0Password.IsNullOrWhiteSpace())
                    User0Password = other.User0Password;

                if (!other.User0PasswordTypeId.IsNullOrWhiteSpace())
                    User0PasswordTypeId = other.User0PasswordTypeId;

                if (!other.User1.IsNullOrWhiteSpace())
                    User1 = other.User1;

                if (!other.User1Password.IsNullOrWhiteSpace())
                    User1Password = other.User1Password;

                if (!other.K1.IsNullOrWhiteSpace())
                    K1 = other.K1;

                if (!other.K2.IsNullOrWhiteSpace())
                    K2 = other.K2;

                Kind = other.Kind;
            }

            return this;
        }

        public IDeviceSecurityKeys Acquire(TammMobileDeviceSecurityKeysV1 other)
        {
            if (other is not null)
            {
                Clear();
                Token = other.Token;
                KeyT = other.InstallerKey;
                KeyC = other.ManagementKey;
                User0Password = other.Password;
                K1 = other.K1;
                K2 = other.K2;
                KeyGarante = other.Garante;
            }

            return this;
        }

        public string Token { get; set; }

        public string KeyT { get; set; }

        public string KeyC { get; set; }

        public string KeyGarante { get; set; }

        public string User0 { get; set; }

        public string User0Password { get; set; }

        public char User0PasswordTypeId { get; set; }

        public string User1 { get; set; }

        public string User1Password { get; set; }

        public string K1 { get; set; }

        public string K2 { get; set; }

        public bool HasToken => !Token.IsNullOrWhiteSpace();

        public bool HasKeyT => !KeyT.IsNullOrWhiteSpace();

        public bool HasKeyC => !KeyC.IsNullOrWhiteSpace();

        public bool HasUser0Password => !User0Password.IsNullOrWhiteSpace();

        public bool HasK1 => !K1.IsNullOrWhiteSpace();

        public bool HasK2 => !K2.IsNullOrWhiteSpace();

        public bool HasKeyGarante => !KeyGarante.IsNullOrWhiteSpace();

        public bool HasKeys(IEnumerable<MdmSecurityKeyKind> mandatoryItems)
        {
            if (!mandatoryItems.IsNullOrWhiteSpace())
            {
                foreach (var keyKind in mandatoryItems)
                {
                    bool hasKeys = keyKind switch
                    {
                        MdmSecurityKeyKind.Installer => HasKeyT,
                        MdmSecurityKeyKind.Management => HasKeyC,
                        MdmSecurityKeyKind.Password => HasUser0Password,
                        MdmSecurityKeyKind.K1 => HasK1 || HasKeyT,
                        MdmSecurityKeyKind.K2 => HasK2,
                        MdmSecurityKeyKind.Token => HasToken,
                        MdmSecurityKeyKind.Guarantor => HasKeyGarante,
                        _ => false
                    };

                    if (!hasKeys)
                        return false;
                }
            }

            return true;
        }

        public DeviceSecurityKeysSourceKind Kind { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Kind), Kind)
                        .AddIf(() => nameof(Token), Token)
                        .AddIf(() => nameof(KeyT), KeyT)
                        .AddIf(() => nameof(KeyC), KeyC)
                        .AddIf(() => nameof(K1), K1)
                        .AddIf(() => nameof(K2), K2)
                        .AddIf(() => nameof(KeyGarante), KeyGarante)
                        .AddIf(() => nameof(User0), User0)
                        .AddIf(() => nameof(User0Password), User0Password)
                        .AddIf(() => nameof(User0PasswordTypeId), User0PasswordTypeId)
                        .AddIf(() => nameof(User1), User1)
                        .AddIf(() => nameof(User1Password), User1Password);
        }
    }
}
