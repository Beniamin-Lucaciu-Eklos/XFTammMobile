using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    /// <summary>
    /// A extended version of stand-alone command (web interface)
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebStandAloneCommandExtendedV1 : WebStandAloneCommandV1
    {
        /// <summary>
        /// Serialized class content of request, depending on Code property.
        /// </summary>
        [TrnMap(MdmProperty.Content)]
        public StandAloneCommandContentV1 Content { get; set; }

        /// <summary>
        /// Serialized class content of request, depending on Code property.
        /// </summary>
        [TrnMap(MdmProperty.HesCommandInfo)]
        public CommandBaseInfoV1 HesCommandInfo { get; set; }
    }
}
