using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.EIP.Plugin.MDMM.Domain.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaReadings
{
    public static class TerranovaReadingsV1MappingHelper
    {
        public static List<UpdateStateRag> MapReachabilityStatusNotifications(List<InternalDeviceRawDataToExportV1> items, ITrnContext context)
        {
            var mappedItems = new List<UpdateStateRag>();

            items.ForEach(x =>
            {
                try
                {
                    mappedItems.Add(MapNotification(x, context));
                }
                catch (Exception ex)
                {
                    context.Logger.WriteError($"Error mapping status notifications: {ex.Message}");
                }
            });

            return mappedItems;
        }

        private static UpdateStateRag MapNotification(InternalDeviceRawDataToExportV1 item, ITrnContext context)
        {
            switch (item.DataCode)
            {
                case MdmDeviceDataCode.ReachabilityStatus:
                case MdmDeviceDataCode.InstallationStatus:
                    return MapStatusNotifications(item, context);

                default:
                    throw new TrnNotSupportedException($"Data Code {item.DataCode} not supported by UpdateStateRag mapping");
            }
        }

        private static UpdateStateRag MapStatusNotifications(InternalDeviceRawDataToExportV1 item, ITrnContext context)
        {
            var timestamp = DeviceRawDataV1MappingHelper.ExtractReachabilityOrInstallationTimestampFromRawInfo(item?.Raw);
            if (timestamp == null)
            {
                throw new TrnNotSupportedException($"Null DateRagg not supported by UpdateStateRag mapping");
            }
            var statusValue = DeviceRawDataV1MappingHelper.ExtractRawReachabilityOrInstallationStatusValueFromRawInfo(item?.Raw);

            return new UpdateStateRag
            {
                CodePDR = item?.CodUte,
                DateRagg = timestamp.Value,
                MeterSerialNumber = item?.CodMse,
                RequestID = item?.Id,
                StateRagg = statusValue,
            };
        }
    }
}
