using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WfmPackages
{
    /// <summary>
    /// An Android package info
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WfmPackageInfoV1 : ITrnDto
    {
        /// <summary>
        /// Internal Id.
        /// </summary>
        [TrnMap(MdmProperty.Package)]
        public string Package { get; set; }
        /// <summary>
        /// Package version code
        /// </summary>
        [TrnMap(MdmProperty.Code)]
        public int VersionCode { get; set; }
        /// <summary>
        /// Package version name
        /// </summary>
        [TrnMap(MdmProperty.Version)]
        public string VersionName { get; set; }
        /// <summary>
        /// Package size
        /// </summary>
        [TrnMap(MdmProperty.Size)]
        public long SizeInBytes { get; set; }
        /// <summary>
        /// Path for download
        /// </summary>
        [TrnMap(MdmProperty.Path)]
        public string PathForDownload { get; set; }
    }
}
