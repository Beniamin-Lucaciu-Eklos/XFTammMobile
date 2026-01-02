using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.Tamm.Abstractions.Devices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData
{
    [ExcludeFromCodeCoverage]
    public static class DeviceRawDataExtensions
    {
        public static InternalDeviceRawDataV1 ToInternalDeviceRawDataV1(this DeviceRawDataV1 rawData, DateTime receivingDate, MdmExternalSoftware source, MdmDataSourceKind dataSourceKind)
        {
            var iRawData = new InternalDeviceRawDataV1()
            {
                Id = rawData.Id,
                AcquisitionDate = rawData.AcquisitionDate,
                CustomInfo = rawData.CustomInfo,
                DeviceCommunicationDate = rawData.DeviceCommunicationDate,
                DeviceSerialNumber = rawData.DeviceSerialNumber,
                SupplyPointCode = rawData.SupplyPointCode,
                Kind = rawData.Kind,
                RawValue = rawData.RawValue,
                RemoteReadingId = rawData.RemoteReadingId,
                ReceivingDate = receivingDate,
                Source = source,
                DataSourceKind = dataSourceKind,
            };

            return iRawData;
        }
    }
}
