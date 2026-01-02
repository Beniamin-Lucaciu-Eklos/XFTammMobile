using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Filters;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseDevices
{
    public partial class WarehouseDeviceV1Service : MdmV1Service<IMdmUnitOfWork>, IWarehouseDeviceV1Service
    {
        private readonly IWarehouseDeviceV1Repository _repoWarehouseDevices;
        private readonly IFileStorageV1Repository _repoFileStorage;
        private readonly IEventTriggerRepository _repoEventTrigger;
        private readonly IHesPluginV1Repository _repoHesPlugins;

        public WarehouseDeviceV1Service(IWarehouseDeviceV1Repository repoWarehouseDevices, IFileStorageV1Repository repoFileStorage, IEventTriggerRepository repoEventTrigger, IHesPluginV1Repository repoHesPlugins)
        {
            _repoWarehouseDevices = repoWarehouseDevices;
            _repoFileStorage = repoFileStorage;
            _repoEventTrigger = repoEventTrigger;
            _repoHesPlugins = repoHesPlugins;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoWarehouseDevices.UnitOfWork = UnitOfWork;
            _repoFileStorage.UnitOfWork = UnitOfWork;
            _repoEventTrigger.UnitOfWork = UnitOfWork;
            _repoHesPlugins.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                WarehouseDeviceV1 item = Load(service, id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private WarehouseDeviceV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                WarehouseDeviceV1 item = _repoWarehouseDevices.Load(service, id);
                if (item == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WarehouseDeviceV1 LoadByExternalIdentifier(TrnStringFilter serialNumber, TrnStringFilter remoteReadingId)
        {
            try
            {
                serialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
                remoteReadingId?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);

                WarehouseDeviceV1 item = _repoWarehouseDevices.LoadByExternalIdentifier(serialNumber, remoteReadingId);
                if (item == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.SerialNumber.ToKvp(serialNumber?.Value), MdmProperty.RemoteReadingId.ToKvp(remoteReadingId?.Value));

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(WarehouseDeviceV1Constraints constraints, WarehouseDeviceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<WarehouseDeviceV1> items = Search(constraints, filters, settings, true);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public TrnDataOutcome<TrnDtoCollection> SearchForApiExtended(WarehouseDeviceV1Constraints constraints, WarehouseDeviceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<WarehouseDeviceExtendedV1> items = SearchExtended(constraints, filters, settings, true);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public TrnDtoCollection SearchForReport(WarehouseDeviceV1Constraints constraints, WarehouseDeviceV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<WarehouseDeviceV1> items = Search(constraints, filters, settings, true);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ApplyLoggedUserRulesToSearchFilters(WarehouseDeviceV1Filters filters)
        {
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
        }

        public List<WarehouseDeviceV1> Search(WarehouseDeviceV1Constraints constraints, WarehouseDeviceV1Filters filters, TrnSearchSettingsV1 settings, bool applyLoggedUserRules)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                if (applyLoggedUserRules)
                    ApplyLoggedUserRulesToSearchFilters(filters);
                ValidateSearchFilters(filters);

                List<WarehouseDeviceV1> items = _repoWarehouseDevices.Search(constraints, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<WarehouseDeviceExtendedV1> SearchExtended(WarehouseDeviceV1Constraints constraints, WarehouseDeviceV1Filters filters, TrnSearchSettingsV1 settings, bool applyLoggedUserRules)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                if (applyLoggedUserRules)
                    ApplyLoggedUserRulesToSearchFilters(filters);
                ValidateSearchFilters(filters);

                List<WarehouseDeviceExtendedV1> items = _repoWarehouseDevices.SearchExtended(constraints, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<WarehouseDeviceV1> SearchByExternalIdentifier(MdmServiceKind service, string companyId, TrnStringFilter serialNumberFilter, TrnStringFilter remoteReadingIdFilter, TrnSearchSettingsV1 searchSettings)
        {
            try
            {
                List<WarehouseDeviceV1> items = _repoWarehouseDevices.SearchByExternalIdentifier(service, companyId, serialNumberFilter, remoteReadingIdFilter, searchSettings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(WarehouseDeviceV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));
        }

        public void ValidateSearchFilters(WarehouseDeviceV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.SerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.RemoteReadingId?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Description?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceHesProtocol?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.MeterSizeClass?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
        }
    }
}
