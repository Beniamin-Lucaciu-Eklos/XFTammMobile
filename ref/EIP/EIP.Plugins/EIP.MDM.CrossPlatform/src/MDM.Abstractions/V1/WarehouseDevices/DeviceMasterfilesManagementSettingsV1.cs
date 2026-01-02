using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices
{
    /// <summary>
    /// WarehouseDevice filters
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceMasterfilesManagementSettingsV1: ITrnDto
    {
        [TrnMap(MdmProperty.IsEnabled)]
        public bool IsEnabled { get; set; }

        [TrnMap(MdmProperty.IsElectricServiceEnabled)]
        public bool IsElectricServiceEnabled { get; set; }

        [TrnMap(MdmProperty.ElectricServiceEnabledTriggers)]
        public List<string> ElectricServiceEnabledTriggers { get; set; }

        [TrnMap(MdmProperty.IsWaterServiceEnabled)]
        public bool IsWaterServiceEnabled { get; set; }

        [TrnMap(MdmProperty.WaterServiceEnabledTriggers)]
        public List<string> WaterServiceEnabledTriggers { get; set; }

        [TrnMap(MdmProperty.IsGasServiceEnabled)]
        public bool IsGasServiceEnabled { get; set; }

        [TrnMap(MdmProperty.GasServiceEnabledTriggers)]
        public List<string> GasServiceEnabledTriggers { get; set; }
    }
}