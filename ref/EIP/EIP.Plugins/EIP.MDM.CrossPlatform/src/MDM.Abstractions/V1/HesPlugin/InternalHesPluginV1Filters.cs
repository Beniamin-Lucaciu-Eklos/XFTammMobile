using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin
{
    [ExcludeFromCodeCoverage]
    public class InternalHesPluginV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Plugin Id: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Id { get; set; }
        /// <summary>
        /// Filter Plugin Description: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Description { get; set; }
        /// <summary>
        /// Company Id 
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }
        /// <summary>
        /// Supply Point Code
        /// </summary>
        public TrnStringArrayFilter SupplyPointCode { get; set; }
        /// <summary>
        /// Device Serial Number
        /// </summary>
        public TrnStringArrayFilter DeviceSerialNumber { get; set; }
        /// <summary>
        /// Kind
        /// </summary>
        public TrnEnumArrayFilter<MdmHesPluginKind> Kind { get; set; }
        /// <summary>
        /// Remote reading Id
        /// </summary>
        public TrnStringArrayFilter RemoteReadingId { get; set; }
        /// <summary>
        /// Device Id
        /// </summary>
        public TrnStringFilter DeviceId { get; set; }
    }
}
