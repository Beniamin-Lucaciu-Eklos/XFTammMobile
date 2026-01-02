using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    [ExcludeFromCodeCoverage]
    public static class DeviceEventRawDataExtensions
    {
        public static InternalDeviceEventRawDataV1 ToInternalDeviceEventRawDataV1(this DeviceEventRawDataV1 rawData, MdmExternalDataSource source, DateTime receivingDate)
        {
            var iRawData = new InternalDeviceEventRawDataV1()
            {
                Id = rawData.Id,
                DeviceCommunicationDate = rawData.DeviceCommunicationDate,
                DeviceSerialNumber = rawData.DeviceSerialNumber,
                FurtherInfo = rawData.FurtherInfo,
                Info = rawData.Info,
                ReceivingDate = receivingDate,
                RemoteReadingId = rawData.RemoteReadingId,
                Source = source,
                Timestamp = rawData.Timestamp
            };

            return iRawData;
        }
    }
}
