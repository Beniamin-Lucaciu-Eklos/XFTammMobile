using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.Tamm.Abstractions.Devices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData
{
    [ExcludeFromCodeCoverage]
    public class DeviceDataV1 : ITrnDto
    {
        /// <summary>
        /// Id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Device
        /// </summary>
        [TrnMap(MdmProperty.Device)]
        public WarehouseDeviceV1 Device { get; set; }

        /// <summary>
        /// Code
        /// </summary>
        [TrnMap(MdmProperty.Code)]
        public string Code { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Value
        /// </summary>
        [TrnMap(MdmProperty.Value)]
        public string Value { get; set; }

        /// <summary>
        /// Value Description
        /// </summary>
        [TrnMap(MdmProperty.ValueDescription)]
        public string ValueDescription { get; set; }

        /// <summary>
        /// Period From
        /// </summary>       
        [TrnMap(MdmProperty.PeriodFrom)]
        public DateTime? PeriodFrom { get; set; }

        /// <summary>
        /// Period To
        /// </summary>       
        [TrnMap(MdmProperty.PeriodTo)]
        public DateTime? PeriodTo { get; set; }

        /// <summary>
        /// Device Communication Date
        /// </summary>
        [TrnMap(MdmProperty.DeviceCommunicationDate)]
        public DateTime? DeviceCommunicationDate { get; set; }

        /// <summary>
        /// Receiving Date
        /// </summary>
        [TrnMap(MdmProperty.ReceivingDate)]
        public DateTime? ReceivingDate { get; set; }

        /// <summary>
        /// Unit of Measurement (only if PAR is a custom value)
        /// </summary>
        [TrnMap(MdmProperty.UnitOfMeasurement)]
        public string UnitOfMeasurement { get; set; }

        /// <summary>
        /// Source
        /// </summary>
        [TrnMap(MdmProperty.Source)]
        public TrnEnum<MdmExternalDataSource> Source { get; set; }

        /// <summary>
        /// Data Source Kind
        /// </summary>
        [TrnMap(MdmProperty.DataSourceKind)]
        public TrnEnum<MdmDataSourceKind> DataSourceKind { get; set; }

        /// <summary>
        /// Category
        /// </summary>
        [TrnMap(MdmProperty.Category)]
        public TrnEnum<MdmDeviceDataCategory> Category { get; set; }

        /// <summary>
        /// Kind of data storage
        /// </summary>
        [TrnMap(MdmProperty.StorageKind)]
        public TrnEnum<MdmDeviceDataStorageKind> StorageKind { get; set; }

        /// <summary>
        /// Kind of data
        /// </summary>
        [TrnMap(MdmProperty.Kind)]
        public MdmDeviceRawDataKind? Kind { get; set; }
    }
}
