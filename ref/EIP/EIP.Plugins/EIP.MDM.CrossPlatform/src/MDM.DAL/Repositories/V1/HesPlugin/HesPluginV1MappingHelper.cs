using HesTerranova;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin
{
    public static class HesPluginV1MappingHelper
    {
        public static InternalHesPluginV1 MapInternalHesPluginV1(M_PLG m_plg, ITrnContext context)
        {
            var customParameters = m_plg.CUSPARS.TryDeserializeJson<InternalHesPluginV1CustomParameters>(context);

            return new InternalHesPluginV1()
            {
                Id = m_plg.GetId(context.Encryptor),
                CompanyId = new SINFOKEY { IDN = m_plg.IDN }.GetId(context.Encryptor),
                CompanyInternalId = m_plg.IDN,
                Description = m_plg.DPL,
                IsPrimary = m_plg.FPY,
                Kind = m_plg.TYP,
                PrimaryAddress = m_plg.URL,
                SecondaryAddress = m_plg.URL2,
                DeviceSecurityKeysAddress = m_plg.URLKWS,
                ConnectionFactory = customParameters?.ConnectionFactory,
                SecurityImplementationKind = customParameters?.SecurityImplementationKind,
                AccessTokenUrl = customParameters?.TokenServiceInfo?.Url,
                AccessTokenUserId = customParameters?.TokenServiceInfo?.UserId,
                PrimaryAddressFeatures = m_plg.EFEAT,
                SecondaryAddressFeatures = m_plg.EFEAT2,
                ClientCertificateRawContent = m_plg.CERCLI,
                ClientCertificatePassword = m_plg.PWDCLI,
                ServiceCertificateRawContent = m_plg.CERSER,
                ServiceCertificatePassword = m_plg.PWDSER,
                HesProtocolCodesEnabled = m_plg.EPRT.IsNullOrEmpty() ? null : m_plg.EPRT.SafeSplit(TrnSeparators.ValuesSeparator),
                MasterfilesTriggerAlignmentMode = customParameters?.MasterfilesTriggerAlignmentMode,
                ClientCertificateDnsIdentity = customParameters?.ClientCertificateDnsIdentity,
                ServiceCertificateDnsIdentity = customParameters?.ServiceCertificateDnsIdentity,
                WSUrl = customParameters?.WSUrl,
                QueueSystemVirtualHost = customParameters?.QueueSystemVirtualHost,
                QueueSystemUsername = customParameters?.QueueSystemUsername,
                QueueSystemPassword = customParameters?.QueueSystemPassword,
                WSServerFeatures = customParameters?.WSServerFeatures
            };
        }

        public static M_PLG MapInternalPluginV1(InternalHesPluginV1 hesPlugin, ITrnContext context)
        {
            InternalHesPluginV1TokenServiceInfo tokenServiceInfo = null;
            if (!hesPlugin.AccessTokenUrl.IsNullOrEmpty() || !hesPlugin.AccessTokenUserId.IsNullOrEmpty())
            {
                tokenServiceInfo = new InternalHesPluginV1TokenServiceInfo()
                {
                    Url = hesPlugin?.AccessTokenUrl,
                    UserId = hesPlugin?.AccessTokenUserId,
                };
            }

            var customParameters = new InternalHesPluginV1CustomParameters
            {
                ConnectionFactory = hesPlugin.ConnectionFactory,
                SecurityImplementationKind = hesPlugin.SecurityImplementationKind ?? MdmHesMeterKeyClientSecurityImplementationKind.None,
                TokenServiceInfo = tokenServiceInfo,
                MasterfilesTriggerAlignmentMode = hesPlugin.MasterfilesTriggerAlignmentMode,
                ClientCertificateDnsIdentity = hesPlugin.ClientCertificateDnsIdentity,
                ServiceCertificateDnsIdentity = hesPlugin.ServiceCertificateDnsIdentity,
                WSUrl = hesPlugin.WSUrl,
                QueueSystemVirtualHost = hesPlugin?.QueueSystemVirtualHost,
                QueueSystemUsername = hesPlugin?.QueueSystemUsername,
                QueueSystemPassword = hesPlugin?.QueueSystemPassword,
                WSServerFeatures = hesPlugin?.WSServerFeatures,
            };

            var key = TrnModelKey.FromId<M_PLGKEY>(hesPlugin.Id, context.Encryptor);
            var keySinfo = TrnModelKey.FromId<SINFOKEY>(hesPlugin.CompanyId, context.Encryptor);

            return new M_PLG()
            {
                IDN = key?.IDN.IfNullOrEmpty(() => keySinfo.IDN ?? hesPlugin.CompanyInternalId),
                KPL = key?.KPL,
                DPL = hesPlugin.Description,
                FPY = hesPlugin.IsPrimary,
                TYP = hesPlugin.Kind,
                URL = hesPlugin.PrimaryAddress,
                URL2 = hesPlugin.SecondaryAddress,
                URLKWS = hesPlugin.DeviceSecurityKeysAddress,
                CUSPARS = customParameters.TrySerializeAsJson(context),
                EFEAT = hesPlugin.PrimaryAddressFeatures,
                EFEAT2 = hesPlugin.SecondaryAddressFeatures,
                CERCLI = hesPlugin.ClientCertificateRawContent,
                PWDCLI = hesPlugin.ClientCertificatePassword,
                CERSER = hesPlugin.ServiceCertificateRawContent,
                PWDSER = hesPlugin.ServiceCertificatePassword,
                EPRT = hesPlugin.HesProtocolCodesEnabled.IsNullOrEmpty() ? null : hesPlugin.HesProtocolCodesEnabled.SafeJoin(TrnSeparators.ValuesSeparator)
            };
        }

        public static InternalHesPluginDeviceV1 MapInternalHesPluginDeviceV1(M_PLGMSE mplgMse, ITrnContext context)
        {
            return new InternalHesPluginDeviceV1()
            {
                DeviceId = new MSEKEY { IDN = mplgMse.IDN, KSE = mplgMse.KSE }.GetId(context.Encryptor),
                HesPluginId = new M_PLGKEY { IDN = mplgMse.IDN, KPL = mplgMse.KPL }.GetId(context.Encryptor),
            };
        }

        public static M_PLGMSEKEY MapInternalHesPluginDeviceV1(InternalHesPluginDeviceV1 internalHesPluginDeviceV1, ITrnContext context)
        {
            var keyMse = TrnModelKey.FromId<MSEKEY>(internalHesPluginDeviceV1.DeviceId, context.Encryptor);

            return new M_PLGMSEKEY()
            {
                IDN = keyMse.IDN,
                KSE = keyMse.KSE
            };
        }

        public static M_PLGMSE MapM_PLGMSE(MSEKEY keyMse, M_PLGKEY keyMplg)
        {
            var mplgMse = new M_PLGMSE()
            {
                IDN = keyMse.IDN,
                KSE = keyMse.KSE,
                KPL = keyMplg.KPL
            };

            return mplgMse;
        }
    }
}
