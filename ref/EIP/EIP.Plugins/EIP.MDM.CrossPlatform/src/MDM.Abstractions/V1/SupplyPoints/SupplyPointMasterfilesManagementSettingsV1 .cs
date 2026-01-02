using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints
{
    /// <summary>
    /// Filters of the supply Point
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyPointMasterfilesManagementSettingsV1: ITrnDto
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

        [TrnMap(MdmProperty.SupplyPointDeviceSettings)]
        public SupplyPointDeviceMasterfilesManagementSettingsV1 SupplyPointDeviceSettings { get; set; }

        public List<string> GetEnabledTriggersByService(MdmServiceKind service)
        {
            if (IsEnabled)
            {
                switch (service)
                {
                    case MdmServiceKind.Electric:
                        if (IsElectricServiceEnabled)
                            return ElectricServiceEnabledTriggers;
                        break;

                    case MdmServiceKind.Gas:
                        if (IsGasServiceEnabled)
                            return GasServiceEnabledTriggers;
                        break;

                    case MdmServiceKind.Water:
                        if (IsWaterServiceEnabled)
                            return WaterServiceEnabledTriggers;
                        break;
                }
            }

            return new List<string>();
        }

        public List<MdmServiceKind> GetEnabledServices()
        {
            var result = new List<MdmServiceKind>();

            if (IsEnabled)
            {
                if (IsElectricServiceEnabled)
                {
                    result.Add(MdmServiceKind.Electric);
                }

                if (IsWaterServiceEnabled)
                {
                    result.Add(MdmServiceKind.Water);
                }

                if (IsGasServiceEnabled)
                {
                    result.Add(MdmServiceKind.Gas);
                }
            }

            return result;
        }
    }
}