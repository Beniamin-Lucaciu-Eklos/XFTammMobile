using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles
{
    /// <summary>
    /// A sw profile
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class TammMobileProfileV1 : SwProfileReducedV1, ITrnDto
    {
        /// <summary>
        /// List of <see cref="SwFeatureBaseInfoV1"/> of sw profile
        /// </summary>
        [TrnMap(MdmProperty.SwFeatures)]
        public List<SwFeatureBaseInfoV1> SwFeatures { get; set; }
    }
}