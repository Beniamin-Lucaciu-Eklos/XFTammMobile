using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.GasContents
{
    /// <summary>
    /// Configuration Inbound Auto connect
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class ConfigurationInBoundGasCommandContentV1
    {
        /// <summary>
        /// Windows max 5 elements
        /// </summary>
        public List<ConfigurationInBoundGasCommandElementV1> Windows { get; set; }
    }
}
