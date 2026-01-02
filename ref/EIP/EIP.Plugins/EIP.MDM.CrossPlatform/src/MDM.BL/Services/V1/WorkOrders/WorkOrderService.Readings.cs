using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        public List<InternalReadingRawDataV1> ExtractCommandReadingsFromWorkOrderFinalizeActionContent(WorkOrderFinalizeActionContentV1 content, MdmServiceKind service, string deviceSerialNumber, string commandCode, ITrnContext context)
        {
            List<InternalReadingRawDataV1> readings = new List<InternalReadingRawDataV1>();

            if (!deviceSerialNumber.IsNullOrEmpty() && content.Readings != null)
            {
                foreach (WorkOrderContentV1 readingContent in content.Readings)
                {
                    try
                    {
                        switch (service)
                        {
                            case MdmServiceKind.Electric:
                                {
                                    WorkOrderReadingElectricContentV1 electricReadingContent = readingContent.Raw.DeserializeJson<WorkOrderReadingElectricContentV1>(UnitOfWork.Context);
                                    var serialNumberFromReading = electricReadingContent?.DeviceSerialNumber;
                                    if (deviceSerialNumber == serialNumberFromReading)
                                    {
                                        //TODO: il mapping tra dto va tolto dai repository
                                        var parsedReadings = _repoReadingsRawData.MapInternalReadingRawDataV1(electricReadingContent, UnitOfWork.Context);
                                        if (parsedReadings != null)
                                        {
                                            CommandOutcomeHelper.SetWorkOrderReadingsInfoByCommandCodeIfNeeded(parsedReadings, commandCode);
                                            readings.AddRange(parsedReadings);
                                        }
                                    }
                                }
                                break;
                            default:
                                throw new TrnNotSupportedException($"Readings parsing for service {service} not supported");
                        }
                    }
                    catch (Exception ex)
                    {
                        context.Logger.WriteError($"Unable to retrieve Readings for device serial number { deviceSerialNumber} from finalize content: {content.TrySerializeAsJson(TrnJsonSettings.ForLog, context.Logger)}. Error: {ex.Message}");
                    }
                }
            }

            return readings;
        }
    }
}
