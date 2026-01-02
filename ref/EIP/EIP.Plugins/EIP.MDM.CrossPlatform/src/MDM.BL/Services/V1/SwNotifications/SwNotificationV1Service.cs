using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwNotifications;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwNotifications
{
    public class SwNotificationV1Service : MdmV1Service<IMdmUnitOfWork>, ISwNotificationV1Service
    {
        private readonly ISwNotificationV1Repository _repoSwNotifications;

        public SwNotificationV1Service(ISwNotificationV1Repository repoSwNotifications)
        {
            _repoSwNotifications = repoSwNotifications;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSwNotifications.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                SwNotificationV1 item = Load(id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private SwNotificationV1 Load(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                SwNotificationV1 swNotification = _repoSwNotifications.Load(id);
                if (swNotification == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                return swNotification;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(SwNotificationV1Filters filters, TrnReportSettingsV1 settings)
        {
            throw new NotImplementedException();
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi( SwNotificationV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<SwNotificationV1> items = Search( filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<SwNotificationV1> Search(SwNotificationV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                List<SwNotificationV1> swNotificationList = _repoSwNotifications.Search(filters, settings);

                return swNotificationList;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(SwNotificationV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);

            filters.Timestamp?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);

            filters.Message?.Validate(TrnFilterMode.Like);

            filters.Area?.Validate(TrnFilterMode.Equal);

            filters.Detail?.Validate(TrnFilterMode.Equal);

            filters.Read?.Validate(TrnFilterMode.Equal);
            filters.Plugins?.Validate(TrnFilterMode.Equal);
        }

        public TrnDataOutcome<SwNotificationV1> Update(SwNotificationV1 dto)
        {
            try
            {
                dto = UpdateCore(dto);

                var outcome = dto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<List<SwNotificationV1>> UpdateForDataSet(List<SwNotificationV1> dtos)
        {
            try
            {
                List<SwNotificationV1> updatedItems = new List<SwNotificationV1>();

                foreach (SwNotificationV1 dto in dtos)
                {
                    updatedItems.Add(UpdateCore(dto));
                }

                var outcome = updatedItems.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private SwNotificationV1 UpdateCore(SwNotificationV1 dto)
        {
            try
            {
                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SwNotification);

                if (dto.Id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                if (!dto.Read.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Read);

                dto = _repoSwNotifications.Update(dto);

                if (dto == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.SwNotification.ToKvp(dto?.Id));

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwNotificationV1 Create(NotificationInfoV1 notification)
        {
            return _repoSwNotifications.Create(notification);
        }

        public TrnDataOutcome<SwNotificationV1> CreateAndDispatch(string userId, NotificationInfoV1 dto, bool removeSameNotifications, IGeneralNotificationV1Broadcaster notificationBroadcaster)
        {
            try
            {
                if (userId.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.UserId);

                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SwNotification);                

                if (!dto.Area.HasValue())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Area);

                if (!dto.Detail.HasValue())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Detail);

                if (dto.PluginCode.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PluginCode);

                var notificationNotReaded = _repoSwNotifications.Search(userId, new SwNotificationV1Filters()
                {
                    Area = new TrnEnumArrayFilter<TrnNotificationArea>() { Value = new List<TrnNotificationArea>() { dto.Area.Value.Value } },
                    Detail = new TrnEnumArrayFilter<TrnNotificationDetail>() { Value = new List<TrnNotificationDetail>() { dto.Detail.Value.Value } },
                    Read = new TrnBooleanFilter() { Value = false },
                    Plugins = new TrnStringArrayFilter(dto.PluginCode)
                }, new TrnSearchSettingsV1() { MaxItems = 1 });

                SwNotificationV1 createdSwNotification = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    if (removeSameNotifications)
                    {
                        //delete old notification by Details                
                        _repoSwNotifications.Delete(userId, dto.Area.Value.Value, dto.Detail.Value.Value);
                    }

                    createdSwNotification = _repoSwNotifications.Create(dto, userId);
                });                

                notificationBroadcaster?.BroadcastUser(dto, notificationNotReaded.Count() == 0, UnitOfWork.Context.Data.Settings.Dto, userId);
                var outcome = createdSwNotification.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}