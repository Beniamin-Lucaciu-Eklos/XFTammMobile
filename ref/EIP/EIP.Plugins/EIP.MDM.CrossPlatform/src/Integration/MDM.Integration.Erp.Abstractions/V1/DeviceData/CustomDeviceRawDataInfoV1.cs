using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions.Devices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData
{
    [ExcludeFromCodeCoverage]
    public class CustomDeviceRawDataInfoV1
    {
        /// <summary>
        /// Code of Custom device data
        /// </summary>
        [TrnMap(MdmProperty.Code)]
        public string Code { get; set; }

        /// <summary>
        /// Kind of data storage
        /// </summary>
        [TrnMap(MdmProperty.StorageKind)]
        public MdmDeviceDataStorageKind? StorageKind { get; set; }

        /// <summary>
        /// Device data category
        /// </summary>
        [TrnMap(MdmProperty.Category)]
        public MdmDeviceDataCategory? Category { get; set; }

        /// <summary>
        /// Unit of measurement
        /// </summary>
        [TrnMap(MdmProperty.UnitOfMeasurement)]
        public string UnitOfMeasurement { get; set; }

    }
}
