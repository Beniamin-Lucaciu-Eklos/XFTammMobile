using System.Diagnostics.CodeAnalysis;
using Terranova.Tamm.Abstractions.Devices;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public class DeviceDataDefaults
    {
        public string Code { get; set; }

        public MdmDeviceDataStorageKind StorageKind { get; set; }

        public MdmDeviceDataCategory Category { get; set; }

        public string UnitOfMeasurement { get; set; }

        public static DeviceDataDefaults Build(string code, MdmDeviceDataStorageKind storageKind, MdmDeviceDataCategory category, string unitOfMeasurement)
        {
            return new DeviceDataDefaults()
            {
                Code = code,
                StorageKind = storageKind,
                Category = category,
                UnitOfMeasurement = unitOfMeasurement,
            };
        }
    }
}
