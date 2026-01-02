using System;
using System.Collections.Generic;
using System.Text;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace TammMobile.Core.Data
{
    internal static class DbMappingHelper
    {
        public static DbOperator MapDbOperator(OperatorV1 ope, string languageTag)
        {
            return new DbOperator
            {
                Id = ope.Id,
                Description = ope.Description,
                UserName = ope.UserName,
                EMail = ope.Email,
                Language = languageTag,
                CompanyName = ope.Company.Description,
                CompanyId = ope.Company.Id,
                ProfileId = ope.SwProfile?.Id
            };
        }

        public static DbSwSetting MapDbSwSetting(SwSettingV1 swSetting)
        {
            return new DbSwSetting
            {
                CompanyId = swSetting.Company.Id,
                Key = swSetting.Key,
                Value = swSetting.Value,
            };
        }

        public static DbProfileFeature MapDbProfileFeature(string id, SwFeatureBaseInfoV1 swFeatureInfo)
        {
            return new DbProfileFeature
            {
                Id = id,
                Code = swFeatureInfo.Code
            };
        }




        public static DbMassiveWorkForceDataReadingOrder MapDbMassiveWorkForceDataReadingOrder(WfmMassiveWorkForceDataReadingOrderV1 order, ITMContext context)
        {
            return new DbMassiveWorkForceDataReadingOrder
            {
                //Id = order.Id,
                ExternalId = order.ExternalId,
                ExternalCode = order.ExternalCode,
                Service = order.Service,
                ExecutionMode = order.ExecutionMode,
                OperatorId = context.User.OperatorId,
                WorkOrderData = order.TrySerializeAsJson(TrnJsonSettings.Default, context.Logger),
                Status = MassiveWorkForceDataReadingOrderStatus.Hidden,
                SentDate = null,
                DueDate = order.DueDate,
                NotesForOperator = order.RequestOperatorNote,
                OperatorNotes = null,
                CreationDate = DateTime.Now,
                PercentageCompletionThreshold = order.PercentageCompletionThreshold,

            };
        }

        public static DbWorkForceDataReadingActivity MapDbWorkForceDataReadingActivity(WfmWorkForceDataReadingOrderV1 order, ITMContext context)
        {
            return new DbWorkForceDataReadingActivity
            {
                ActivitiesId = order.Id,
                MassiveId = order.MassiveWorkForceDataReadingOrderId,
                DeviceSerialNumber = order.DeviceSerialNumber,
                SupplyPointCode = order.SupplyPointCode,
                DeviceSecurityKey = order.DeviceSecurityKey,
                PositionAddress = order.PositionAddress,
                PositionMunicipality = order.PositionMunicipality,
                ActivityData = order.TrySerializeAsJson(TrnJsonSettings.Default, context.Logger),
                OutcomeData = null,
                Status = WorkForceDataReadingActivityStatus.NotCompleted,
                SentDate = null,
                CreationDate = DateTime.Now,
            };
        }

        public static DbWorkForceActivity MapDbWorkForceActivity(WorkForceOrderV1 workForceOrder, WorkForceActivityOrigin origin, ITMContext context)
        {
            Func<MdmWorkForceOrderStatus?, WorkForceActivityStatus> mapStatus = (mdmStatus) =>
            {
                switch (mdmStatus)
                {
                    case MdmWorkForceOrderStatus.Draft:
                        return WorkForceActivityStatus.Hidden;
                    case MdmWorkForceOrderStatus.Assigned:
                    case MdmWorkForceOrderStatus.DownloadedOnHandheld:
                        return WorkForceActivityStatus.New;

                    case MdmWorkForceOrderStatus.Completed:
                        return WorkForceActivityStatus.Completed;

                    case MdmWorkForceOrderStatus.Failed:
                        return WorkForceActivityStatus.Failed;

                    case MdmWorkForceOrderStatus.Canceled:
                        return WorkForceActivityStatus.WithDrawal;

                    default:
                        return WorkForceActivityStatus.Hidden;
                }
            };

            var workOrderData = Encoding.UTF8.GetString(workForceOrder.WorkForceData);

            return new DbWorkForceActivity
            {
                Id = workForceOrder.Id,
                ExternalId = workForceOrder.ExternalId,
                Code = workForceOrder.Code,
                Origin = origin,
                CreationDate = workForceOrder.CreationDate,
                DeviceSerialNumber = workForceOrder.DeviceSerialNumber,
                OperatorId = workForceOrder.WorkForceOperator.Id,
                Status = mapStatus(workForceOrder.Status),
                SupplyPointCode = workForceOrder.SupplyPointCode,
                WorkOrderData = workOrderData,
                SentDate = null,
                LinkedExternalId = workForceOrder.LinkedExternalId,
                DueDate = workForceOrder.DueDate,
                NotesForOperator = workForceOrder.Note,
            };
        }

        public static List<DeviceMeasureSampleMainInfo> TryGetDeviceMeasureSamples(string content)
        {
            var deviceMeasureSamples = content.TryDeserializeJson<List<DeviceMeasureSampleMainInfo>>(TrnJsonSettings.Default);
            return deviceMeasureSamples;
        }

        public static string TryGetDeviceMeasureSamplesAsJson(List<DeviceMeasureSampleMainInfo> measureSamples)
        {
            var measureSamplesAsJson = measureSamples.TrySerializeAsJson(TrnJsonSettings.Default);
            return measureSamplesAsJson;
        }
    }
}
