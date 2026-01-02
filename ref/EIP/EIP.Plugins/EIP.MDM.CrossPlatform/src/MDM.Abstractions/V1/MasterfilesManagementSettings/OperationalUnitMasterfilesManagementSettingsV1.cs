using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.MasterfilesManagementSettings
{
    /// <summary>
    /// Operational Unit Masterfiles Management Settings
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class OperationalUnitMasterfilesManagementSettingsV1 : ITrnDto
    {
        /// <summary>
        /// Enable flag
        /// </summary>
        [TrnMap(MdmProperty.IsEnabled)]
        public bool IsEnabled { get; set; }

        /// <summary>
        /// Enabled triggers on operational unit masterfiles management
        /// </summary>
        [TrnMap(MdmProperty.EnabledTriggers)]
        public List<string> EnabledTriggers { get; set; }
    }
}
