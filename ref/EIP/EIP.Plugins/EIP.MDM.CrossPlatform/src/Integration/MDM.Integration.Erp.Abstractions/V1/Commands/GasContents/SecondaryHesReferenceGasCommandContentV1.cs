using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.GasContents
{
    /// <summary>
    /// Primary Hes Reference Gas
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SecondaryHesReferenceGasCommandContentV1
    {
        /// <summary>
        /// Type Command
        /// </summary>
        public MdmCommandCallKind? TypeCall { get; set; }
        /// <summary>
        /// IP xxx.xxx.xxx.xxx
        /// </summary>
        public String Ip { get; set; }
        /// <summary>
        /// Port
        /// </summary>
        public String Port { get; set; }
        /// <summary>
        /// Telephone
        /// </summary>
        public String Telephone { get; set; }
    }
}
