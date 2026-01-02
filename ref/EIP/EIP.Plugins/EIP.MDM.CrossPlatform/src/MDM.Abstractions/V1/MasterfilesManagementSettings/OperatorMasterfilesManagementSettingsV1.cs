using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.MasterfilesManagementSettings
{
    /// <summary>
    /// Operator Masterfiles Management Settings
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class OperatorMasterfilesManagementSettingsV1 : ITrnDto
    {
        /// <summary>
        /// Enable flag
        /// </summary>
        [TrnMap(MdmProperty.IsEnabled)]
        public bool IsEnabled { get; set; }

        /// <summary>
        /// Enabled triggers on workforce operator masterfiles management
        /// </summary>
        [TrnMap(MdmProperty.EnabledTriggers)]
        public List<string> EnabledTriggers { get; set; }
    }
}
