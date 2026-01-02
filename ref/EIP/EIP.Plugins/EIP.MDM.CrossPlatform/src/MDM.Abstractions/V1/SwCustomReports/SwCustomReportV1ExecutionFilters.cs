using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwCustomReports
{
    /// <summary>
    /// Custom report execution filters
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    [DataContract]
    public class SwCustomReportV1ExecutionFilters : ITrnFilters
    {
        public string Id { get; set; }

        /// <summary>
        /// Report analysis interval to execute: GreaterOrEqual or LesserOrEqual or Between or Equal is supported, default is Between
        /// </summary>
        [DataMember]
        public TrnDateTimeFilter Interval { get; set; }

        /// <summary>
        /// Encrypted raw query to be executed
        /// </summary>
        [DataMember]
        public string RawQuery { get; set; }
    }
}