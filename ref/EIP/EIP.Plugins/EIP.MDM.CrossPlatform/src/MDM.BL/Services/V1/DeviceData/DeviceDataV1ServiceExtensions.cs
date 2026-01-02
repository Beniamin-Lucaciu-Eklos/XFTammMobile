using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications.Content;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.Tamm.Abstractions.Devices;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData
{
    public static class DeviceDataV1ServiceExtensions
    {
        public static ErpNotificationRequestV1 ToErpNotificationRequest(this InternalDeviceRawDataV1 dto, string companyId, ITrnContext context, string deviceId = null, string supplyPointMeterId = null)
        {
            return new ErpNotificationRequestV1
            {
                CompanyId = companyId,
                Code = MapToErpNotificationRequestCode(dto.Kind.Value),
                SupplyPointMeterId = supplyPointMeterId,
                DeviceId = deviceId,
                Raw = BuildErpNotificationRequestRawValue(dto, context),
            };
        }

        public static string BuildErpNotificationRequestRawValue(InternalDeviceRawDataV1 dto, ITrnContext context)
        {
            switch (dto.Kind.Value)
            {
                case MdmDeviceRawDataKind.ReachabilityStatus:
                    {
                        return new ErpNotificationReachabilityStatusContentV1
                        {
                            DeviceSerialNumber = dto.DeviceSerialNumber.IfNullOrEmpty(() => dto.RemoteReadingId),
                            SupplyPointCode = dto.SupplyPointCode,
                            //TODO: questo tipo di mapping non dovrebbe stare in un repository!! Spostare nel TammSharedLibraries
                            ReachabilityStatusCode = DeviceRawDataV1MappingHelper.ExtractRawReachabilityOrInstallationStatusValueFromRawInfo(dto.RawValue),
                            Timestamp = DeviceRawDataV1MappingHelper.ExtractReachabilityOrInstallationTimestampFromRawInfo(dto.RawValue) ?? DateTime.Now,
                        }.TrySerializeAsJson(context);
                    }

                case MdmDeviceRawDataKind.InstallationStatus:
                    {
                        return new ErpNotificationInstallationStatusContentV1
                        {
                            DeviceSerialNumber = dto.DeviceSerialNumber.IfNullOrEmpty(() => dto.RemoteReadingId),
                            SupplyPointCode = dto.SupplyPointCode,
                            //TODO: questo tipo di mapping non dovrebbe stare in un repository!! Spostare nel TammSharedLibraries
                            InstallationStatusCode = DeviceRawDataV1MappingHelper.ExtractRawReachabilityOrInstallationStatusValueFromRawInfo(dto.RawValue),
                            Timestamp = DeviceRawDataV1MappingHelper.ExtractReachabilityOrInstallationTimestampFromRawInfo(dto.RawValue) ?? DateTime.Now,
                        }.TrySerializeAsJson(context);
                    }

                default:
                    throw new TrnNotSupportedException($"Device data kind {dto.Kind.Value} to erp notification raw value not supported");
            }
        }

        public static string MapToErpNotificationRequestCode(MdmDeviceRawDataKind kind)
        {
            switch (kind)
            {
                case MdmDeviceRawDataKind.ReachabilityStatus:
                    return MdmErpNotificationCode.ReachabilityStatus;

                case MdmDeviceRawDataKind.InstallationStatus:
                    return MdmErpNotificationCode.InstallationStatus;

                default:
                    throw new TrnNotSupportedException($"Device data kind {kind} to erp notification kind not supported");
            }
        }
    }
}
