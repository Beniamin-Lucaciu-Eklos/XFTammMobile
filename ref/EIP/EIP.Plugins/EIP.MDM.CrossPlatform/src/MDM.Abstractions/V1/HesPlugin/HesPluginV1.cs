using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class HesPluginV1 : HesPluginMainInfoV1
    {
        /// <summary>
        /// Plugin kind
        /// </summary>
        [TrnMap(MdmProperty.Kind)]
        public TrnEnum<MdmHesPluginKind> Kind { get; set; }

        /// <summary>
        /// Primary URL
        /// </summary>
        [TrnMap(MdmProperty.PrimaryAddress)]
        public string PrimaryAddress { get; set; }

        /// <summary>
        /// Enabled features on primary URL
        /// </summary>
        [TrnMap(MdmProperty.PrimaryAddressFeatures)]
        public string PrimaryAddressFeatures { get; set; }

        /// <summary>
        /// Secondary URL
        /// </summary>
        [TrnMap(MdmProperty.SecondaryAddress)]
        public string SecondaryAddress { get; set; }

        /// <summary>
        /// Secondary URL
        /// </summary>
        [TrnMap(MdmProperty.SecondaryAddressFeatures)]
        public string SecondaryAddressFeatures { get; set; }

        /// <summary>
        /// Hes meter key security implementation
        /// </summary>
        [TrnMap(MdmProperty.SecurityImplementationKind)]
        public TrnEnum<MdmHesMeterKeyClientSecurityImplementationKind> SecurityImplementationKind { get; set; }

        /// <summary>
        /// URL of the Enel TB Hes to be used to get the token
        /// </summary>
        [TrnMap(MdmProperty.AccessTokenUrl)]
        public string AccessTokenUrl { get; set; }

        /// <summary>
        /// Pin to provide to the Enel TB Hes to request the token
        /// </summary>
        [TrnMap(MdmProperty.AccessTokenUserId)]
        public string AccessTokenUserId { get; set; }

        /// <summary>
        /// The virtual host used for the queue service (optional)
        /// </summary>
        [TrnMap(MdmProperty.QueueSystemVirtualHost)]
        public string QueueSystemVirtualHost { get; set; }

        /// <summary>
        /// Username to connect to the queue service
        /// </summary>
        [TrnMap(MdmProperty.QueueSystemUsername)]
        public string QueueSystemUsername { get; set; }

        /// <summary>
        /// Password to connect to the queue service
        /// </summary>
        [TrnMap(MdmProperty.QueueSystemPassword)]
        public string QueueSystemPassword { get; set; }

        /// <summary>
        /// Connection factory (see Enel TB Hes)
        /// </summary>
        [TrnMap(MdmProperty.ConnectionFactory)]
        public string ConnectionFactory { get; set; }

        /// <summary>
        /// Device security keys web service url
        /// </summary>
        [TrnMap(MdmProperty.DeviceSecurityKeysAddress)]
        public string DeviceSecurityKeysAddress { get; set; }

        /// <summary>
        /// Client certificate content
        /// </summary>
        [TrnMap(MdmProperty.ClientCertificateRawContent)]
        public byte[] ClientCertificateRawContent { get; set; }

        /// <summary>
        /// Client certificate password
        /// </summary>
        [TrnMap(MdmProperty.ClientCertificatePassword)]
        public string ClientCertificatePassword { get; set; }

        /// <summary>
        /// Service certificate content
        /// </summary>
        [TrnMap(MdmProperty.ServiceCertificateRawContent)]
        public byte[] ServiceCertificateRawContent { get; set; }

        /// <summary>
        /// Service certificate password
        /// </summary>
        [TrnMap(MdmProperty.ServiceCertificatePassword)]
        public string ServiceCertificatePassword { get; set; }

        /// <summary>
        /// Enabled protocols
        /// </summary>
        [TrnMap(MdmProperty.HesProtocolCodesEnabled)]
        public IEnumerable<string> HesProtocolCodesEnabled { get; set; }

        /// <summary>
        /// Trigger alignment mode
        /// </summary>
        [TrnMap(MdmProperty.MasterfilesTriggerAlignmentMode)]
        public TrnEnum<MdmHesMasterfilesTriggerAlignmentMode> MasterfilesTriggerAlignmentMode { get; set; }

        /// <summary>
        /// DNS Identity used for the token WS. It can be null/empty
        /// </summary>
        [TrnMap(MdmProperty.ClientCertificateDnsIdentity)]
        public string ClientCertificateDnsIdentity { get; set; }

        /// <summary>
        /// DNS Identity used for the meter keys WS. It can be null/empty
        /// </summary>
        [TrnMap(MdmProperty.ServiceCertificateDnsIdentity)]
        public string ServiceCertificateDnsIdentity { get; set; }

        /// <summary>
        /// URL of the Enel TB Hes to be used to command request
        /// </summary>
        [TrnMap(MdmProperty.WSUrl)]
        public string WSUrl { get; set; }

        /// <summary>
        /// Enabled WS features
        /// </summary>
        [TrnMap(MdmProperty.WSServerFeatures)]
        public string WSServerFeatures { get; set; }
    }
}
