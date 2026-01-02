using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    [ExcludeFromCodeCoverage]
    public static class TammMobileDeviceEventRawDataExtensions
    {
        public static InternalTammMobileDeviceEventRawDataV1 ToInternalTammMobileDeviceEventRawDataV1(
            this TammMobileDeviceEventRawDataV1 rawData,
            MdmExternalDataSource source,
            DateTime receivingDate)
        {
            return new InternalTammMobileDeviceEventRawDataV1()
            {
                CompanyId = rawData.CompanyId,
                DeviceCommunicationDate = rawData.DeviceCommunicationDate,
                DeviceSerialNumber = rawData.DeviceSerialNumber,
                FurtherInfo = rawData.FurtherInfo,
                Id = rawData.Id,
                Info = rawData.Info,
                ReceivingDate = receivingDate,
                RemoteReadingId = rawData.RemoteReadingId,
                Service = rawData.Service,
                Source = source,
                SupplyPointCode = rawData.SupplyPointCode,
                Timestamp = rawData.Timestamp
            };
        }
    }
}
