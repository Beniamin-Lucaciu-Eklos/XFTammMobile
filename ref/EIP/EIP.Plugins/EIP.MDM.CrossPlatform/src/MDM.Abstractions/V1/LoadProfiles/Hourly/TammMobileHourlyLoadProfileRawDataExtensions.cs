using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly
{
    [ExcludeFromCodeCoverage]
    public static class TammMobileHourlyLoadProfileRawDataExtensions
    {
        public static InternalTammMobileHourlyLoadProfileRawDataV1 ToInternalTammMobileHourlyLoadProfileRawDataV1(
            this TammMobileHourlyLoadProfileRawDataV1 rawData,
            MdmExternalDataSource source,
            DateTime receivingDate)
        {
            return new InternalTammMobileHourlyLoadProfileRawDataV1()
            {
                ExternalId = rawData.ExternalId,
                DeviceSerialNumber = rawData.DeviceSerialNumber,
                RemoteReadingId = rawData.RemoteReadingId,
                Timestamp = rawData.Timestamp,
                PhysicalQuantity = rawData.PhysicalQuantity,
                Values = rawData.Values,
                Checks = rawData.Checks,
                CompanyId = rawData.CompanyId,
                SupplyPointCode = rawData.SupplyPointCode,
                Service = rawData.Service,
                ReceivingDate = receivingDate,
                Source = source,
            };
        }
    }
}
