using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration
{
    public static partial class StandardHesIntegrationV1XmlMappingHelper
    {
        public static InternalQuarterHourLoadProfileRawDataV1 MapPublishCustomerManagementOrderLoadProfile(string externalId, CustomerManagementOrderPublishExecutionMeasuresLoadProfile loadProfilePublish, TrnTimeZone timeZone)
        {
            var timeZoneInfo = TrnDateTimeHelper.GetTimeZoneInfo(timeZone);

            var result = new InternalQuarterHourLoadProfileRawDataV1()
            {
                Source = MdmExternalDataSource.Hes,
                ReceivingDate = DateTime.Now,
                TimeZone = timeZone,
                Timestamp = loadProfilePublish.Date,
                DeviceSerialNumber = loadProfilePublish.MeterSerialNumber,
                RemoteReadingId = MdmConstants.DefaultRemoteReadingId,
                ExternalId = externalId,
                PhysicalQuantity = MapMdmLoadProfileMeasureType(loadProfilePublish.PhysicalQuantity),
                Values = MapLoadProfileSamplesForValues(loadProfilePublish.Samples, loadProfilePublish.Date, timeZoneInfo),
                Checks = MapLoadProfileSamplesForChecks(loadProfilePublish.Samples, loadProfilePublish.Date, timeZoneInfo)
            };

            return result;
        }
    }
}
