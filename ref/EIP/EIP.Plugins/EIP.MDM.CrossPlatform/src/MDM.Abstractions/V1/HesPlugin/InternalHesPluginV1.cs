using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin
{
    [ExcludeFromCodeCoverage]
    public class InternalHesPluginV1 : InternalHesPluginMainInfoV1
    {
        public string DeviceSecurityKeysAddress { get; set; }

        public string Description { get; set; }

        public string PrimaryAddressFeatures { get; set; }

        public string SecondaryAddress { get; set; }

        public string SecondaryAddressFeatures { get; set; }

        public MdmHesMeterKeyClientSecurityImplementationKind? SecurityImplementationKind { get; set; }

        public string AccessTokenUrl { get; set; }

        public string AccessTokenUserId { get; set; }

        public string QueueSystemVirtualHost { get; set; }

        public string QueueSystemUsername { get; set; }

        public string QueueSystemPassword { get; set; }

        public string ConnectionFactory { get; set; }

        public byte[] ClientCertificateRawContent { get; set; }

        public string ClientCertificatePassword { get; set; }

        public byte[] ServiceCertificateRawContent { get; set; }

        public string ServiceCertificatePassword { get; set; }

        public IEnumerable<string> HesProtocolCodesEnabled { get; set; }

        public MdmHesMasterfilesTriggerAlignmentMode? MasterfilesTriggerAlignmentMode { get; set; }

        public string ClientCertificateDnsIdentity { get; set; }

        public string ServiceCertificateDnsIdentity { get; set; }

        public string WSUrl { get; set; }

        public string WSServerFeatures { get; set; }

        public InternalHesPluginV1() { }

        public InternalHesPluginV1(string companyId, HesPluginV1 hesPlugin, bool isPrimary)
        {
            if (hesPlugin != null)
            {
                Id = hesPlugin.Id;
                CompanyId = companyId;
                IsPrimary = isPrimary;
                ClientCertificatePassword = hesPlugin.ClientCertificatePassword;
                ClientCertificateRawContent = hesPlugin.ClientCertificateRawContent;
                ConnectionFactory = hesPlugin.ConnectionFactory;
                Description = hesPlugin.Description;
                DeviceSecurityKeysAddress = hesPlugin.DeviceSecurityKeysAddress;
                Kind = hesPlugin.Kind.Value.Value;
                PrimaryAddress = hesPlugin.PrimaryAddress;
                PrimaryAddressFeatures = hesPlugin.PrimaryAddressFeatures;
                SecondaryAddress = hesPlugin.SecondaryAddress;
                SecondaryAddressFeatures = hesPlugin.SecondaryAddressFeatures;
                SecurityImplementationKind = hesPlugin.SecurityImplementationKind?.Value;
                AccessTokenUrl = hesPlugin.AccessTokenUrl;
                AccessTokenUserId = hesPlugin.AccessTokenUserId;
                QueueSystemVirtualHost = hesPlugin.QueueSystemVirtualHost;
                QueueSystemUsername = hesPlugin.QueueSystemUsername;
                QueueSystemPassword = hesPlugin.QueueSystemPassword;
                ServiceCertificatePassword = hesPlugin.ServiceCertificatePassword;
                ServiceCertificateRawContent = hesPlugin.ServiceCertificateRawContent;
                HesProtocolCodesEnabled = hesPlugin.HesProtocolCodesEnabled;
                MasterfilesTriggerAlignmentMode = hesPlugin.MasterfilesTriggerAlignmentMode;
                ClientCertificateDnsIdentity = hesPlugin.ClientCertificateDnsIdentity;
                ServiceCertificateDnsIdentity = hesPlugin.ServiceCertificateDnsIdentity;
                WSUrl = hesPlugin.WSUrl;
                WSServerFeatures = hesPlugin.WSServerFeatures;
            }
        }

        public InternalHesPluginV1 Acquire(InternalHesPluginV1 other)
        {
            if (other != null && other != this)
            {
                Id = other.Id;
                CompanyId = other.CompanyId;
                CompanyInternalId = other.CompanyInternalId;
                Kind = other.Kind;
                IsPrimary = other.IsPrimary;
                PrimaryAddress = other.PrimaryAddress;
                SecondaryAddress = other.SecondaryAddress;
                PrimaryAddressFeatures = other.PrimaryAddressFeatures;
                DeviceSecurityKeysAddress = other.DeviceSecurityKeysAddress;
                Description = other.Description;
                SecondaryAddressFeatures = other.SecondaryAddressFeatures;
                SecurityImplementationKind = other.SecurityImplementationKind;
                AccessTokenUrl = other.AccessTokenUrl;
                AccessTokenUserId = other.AccessTokenUserId;
                QueueSystemVirtualHost = other.QueueSystemVirtualHost;
                QueueSystemUsername = other.QueueSystemUsername;
                QueueSystemPassword = other.QueueSystemPassword;
                ConnectionFactory = other.ConnectionFactory;
                ClientCertificateRawContent = other.ClientCertificateRawContent != null ? (byte[])other.ClientCertificateRawContent.Clone() : null;
                ClientCertificatePassword = other.ClientCertificatePassword;
                ServiceCertificateRawContent = other.ServiceCertificateRawContent != null ? (byte[])other.ServiceCertificateRawContent.Clone() : null;
                ServiceCertificatePassword = other.ServiceCertificatePassword;
                HesProtocolCodesEnabled = other.HesProtocolCodesEnabled != null ? new List<string>(other.HesProtocolCodesEnabled) : null;
                MasterfilesTriggerAlignmentMode = other.MasterfilesTriggerAlignmentMode;
                ClientCertificateDnsIdentity = other.ClientCertificateDnsIdentity;
                ServiceCertificateDnsIdentity = other.ServiceCertificateDnsIdentity;
                WSUrl = other.WSUrl;
                WSServerFeatures = other.WSServerFeatures;
            }

            return this;
        }
    }

    public static class InternalHesPluginExtensions
    {
        public static HesPluginV1 ToHesPluginV1(this InternalHesPluginV1 ihplg, ITrnContext context)
        {
            var hesPlugin = new HesPluginV1
            {
                ClientCertificatePassword = ihplg.ClientCertificatePassword,
                ClientCertificateRawContent = ihplg.ClientCertificateRawContent,
                ConnectionFactory = ihplg.ConnectionFactory,
                Description = ihplg.Description,
                DeviceSecurityKeysAddress = ihplg.DeviceSecurityKeysAddress,
                Id = ihplg.Id,
                Kind = ihplg.Kind.Wrap(context),
                PrimaryAddress = ihplg.PrimaryAddress,
                PrimaryAddressFeatures = ihplg.PrimaryAddressFeatures,
                SecondaryAddress = ihplg.SecondaryAddress,
                SecondaryAddressFeatures = ihplg.SecondaryAddressFeatures,
                SecurityImplementationKind = ihplg.SecurityImplementationKind.Wrap(context),
                AccessTokenUrl = ihplg.AccessTokenUrl,
                AccessTokenUserId = ihplg.AccessTokenUserId,
                QueueSystemVirtualHost = ihplg.QueueSystemVirtualHost,
                QueueSystemUsername = ihplg.QueueSystemUsername,
                QueueSystemPassword = ihplg.QueueSystemPassword,
                ServiceCertificatePassword = ihplg.ServiceCertificatePassword,
                ServiceCertificateRawContent = ihplg.ServiceCertificateRawContent,
                HesProtocolCodesEnabled = ihplg.HesProtocolCodesEnabled,
                MasterfilesTriggerAlignmentMode = ihplg.MasterfilesTriggerAlignmentMode.Wrap(),
                ClientCertificateDnsIdentity = ihplg.ClientCertificateDnsIdentity,
                ServiceCertificateDnsIdentity = ihplg.ServiceCertificateDnsIdentity,
                WSUrl = ihplg.WSUrl,
                WSServerFeatures = ihplg.WSServerFeatures,
            };

            return hesPlugin;
        }
    }
}
