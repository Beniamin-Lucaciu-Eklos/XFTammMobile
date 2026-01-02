using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    /// <summary>
    /// Filters for stand-alone commands (Internal)
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class InternalStandAloneCommandV1Filters : StandAloneCommandV1Filters
    {
        /// <summary>
        /// Filter stand-alone command Marker For Processing: for MDM internal use only.
        /// </summary>
        public TrnStringFilter ProcessingMarker { get; set; }
    }
}
