using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointData
{
    public static class SupplyPointRawDataV1MappingHelper
    {
        public const string CustomCodePrefix = "C_";

        private static readonly Dictionary<MdmSupplyPointRawDataKind, SupplyPointDataDefaults> SupplyPointRawDataKindMap = new Dictionary<MdmSupplyPointRawDataKind, SupplyPointDataDefaults>()
        {
            { MdmSupplyPointRawDataKind.TariffConfiguration, SupplyPointDataDefaults.Build(MdmSupplyPointDataCode.TariffConfiguration, MdmSupplyPointDataStorageKind.Changes, MdmSupplyPointDataCategory.MeasureConfiguration) },
            { MdmSupplyPointRawDataKind.OutboundCallingSlotsConfiguration, SupplyPointDataDefaults.Build(MdmSupplyPointDataCode.OutboundCallingSlotsConfiguration, MdmSupplyPointDataStorageKind.Changes, MdmSupplyPointDataCategory.CommunicationInfo) },
        };

        public static SupplyPointDataDefaults MapSupplyPointRawDataKindToSupplyPointDataDefaults(MdmSupplyPointRawDataKind kind)
        {
            var supplyPointDataDefaults = SupplyPointRawDataKindMap.ContainsKey(kind) ? SupplyPointRawDataKindMap[kind] : new SupplyPointDataDefaults() { Category = MdmSupplyPointDataCategory.OtherInfo, StorageKind = MdmSupplyPointDataStorageKind.Changes };
            return supplyPointDataDefaults;
        }

        public static SupplyPointDataDefaults MapSupplyPointDataCodeToSupplyPointDataDefaults(string code)
        {
            var kind = MapSupplyPointDataCodeToSupplyPointRawDataKind(code);
            var supplyPointDataDefaults = MapSupplyPointRawDataKindToSupplyPointDataDefaults(kind);
            return supplyPointDataDefaults;
        }

        public static MdmSupplyPointRawDataKind MapSupplyPointDataCodeToSupplyPointRawDataKind(string supplyPointDataCode)
        {
            if (supplyPointDataCode.IsNullOrWhiteSpace() || supplyPointDataCode.StartsWith(CustomCodePrefix))
                return MdmSupplyPointRawDataKind.Custom;

            var kvpMdmSupplyPointRawDataKindItems = SupplyPointRawDataKindMap.Where(x => x.Value.Code == supplyPointDataCode);
            return kvpMdmSupplyPointRawDataKindItems?.Count() > 0 ? kvpMdmSupplyPointRawDataKindItems.First().Key : MdmSupplyPointRawDataKind.Custom;
        }

        public static MdmExternalDataSource MapExternalSoftwareToExternalDataSource(MdmExternalSoftware software)
        {
            return DeviceRawDataV1MappingHelper.MapExternalSoftwareToExternalDataSource(software);
        }

        public static string BuildRawTariffConfigurationInfoValue(IWeekTariffConfigurationV1 configuration, ITrnContext context)
        {
            return configuration?.SerializeAsJson(context);
        }

        public static WeekTariffConfigurationV1 ExtractTariffConfigurationFromRawInfo(string rawInfo, ITrnContext context)
        {
            return rawInfo.TryDeserializeJson<WeekTariffConfigurationV1>(context);
        }

        public static string BuildRawOutboundCallingSlotsConfigurationInfoValue(IOutboundCallingSlotsConfigurationV1 configuration, ITrnContext context)
        {
            return configuration?.SerializeAsJson(context);
        }

        public static IOutboundCallingSlotsConfigurationV1 ExtractOutboundCallingSlotsConfigurationFromRawInfo(string rawInfo, ITrnContext context)
        {
            return rawInfo.TryDeserializeJson<OutboundCallingSlotsConfigurationV1>(context);
        }
    }
}