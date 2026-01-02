using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.GasContents
{
    /// <summary>
    /// Primary Hes Reference Gas
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class ConfigurationInBoundGasCommandElementV1
    {
        /// <summary>
        /// Days  *: all days   
        /// </summary>
        public String Day { get; set; }
        /// <summary>
        /// Days  *: all week   1 = Monday, 2 = Tuesday  ...
        /// </summary>
        public String Week { get; set; }
        /// <summary>
        /// Time (00:00)
        /// </summary>
        public String Time { get; set; }
        /// <summary>
        /// Random
        /// </summary>
        public int Random { get; set; }
        /// <summary>
        /// Duration
        /// </summary>
        public int Duration { get; set; }
    }

}
