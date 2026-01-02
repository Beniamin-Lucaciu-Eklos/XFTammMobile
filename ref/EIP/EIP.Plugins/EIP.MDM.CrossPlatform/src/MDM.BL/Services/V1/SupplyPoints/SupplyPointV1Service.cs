using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalitiesStreets;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTrigger;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPoints
{
    public class SupplyPointV1Service : MdmV1Service<IMdmUnitOfWork>, ISupplyPointV1Service
    {
        private readonly ISupplyPointV1Repository _repoSupplyPoints;
        private readonly IServedMunicipalityV1Repository _repoServedMunicipalitys;
        private readonly IServedMunicipalityStreetV1Repository _repoServedMunicipalityStreets;
        private readonly IEventTriggerRepository _repoEventTrigger;

        public SupplyPointV1Service(ISupplyPointV1Repository repoSupplyPoints, IServedMunicipalityV1Repository repoServedMunicipalitys,
            IServedMunicipalityStreetV1Repository repoServedMunicipalityStreets, IEventTriggerRepository repoEventTrigger)
        {
            _repoSupplyPoints = repoSupplyPoints;
            _repoServedMunicipalitys = repoServedMunicipalitys;
            _repoServedMunicipalityStreets = repoServedMunicipalityStreets;
            _repoEventTrigger = repoEventTrigger;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSupplyPoints.UnitOfWork = UnitOfWork;
            _repoServedMunicipalitys.UnitOfWork = UnitOfWork;
            _repoServedMunicipalityStreets.UnitOfWork = UnitOfWork;
            _repoEventTrigger.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                SupplyPointV1 item = Load(service, id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadForExtendedForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                SupplyPointExtendedV1 item = LoadForExtended(service, id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private SupplyPointV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                SupplyPointV1 dto = _repoSupplyPoints.Load(service, id);

                if (dto == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private SupplyPointExtendedV1 LoadForExtended(MdmServiceKind service, string id)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                SupplyPointExtendedV1 dto = _repoSupplyPoints.LoadForExtended(service, id);

                if (dto == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointReducedV1 LoadByCode(MdmServiceKind service, string supplyPointCode)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                if (supplyPointCode.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointCode);

                var dto = _repoSupplyPoints.LoadByCode(service, supplyPointCode);

                if (dto == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service), MdmProperty.SupplyPointCode.ToKvp(supplyPointCode));

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(SupplyPointV1Constraints constraints, SupplyPointV1Filters filters, TrnStringFilter operatorCode, TrnReportSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                IEnumerable<SupplyPointExtendedV1> items = SearchForExtended(constraints, filters, null, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(SupplyPointV1Constraints constraints, SupplyPointV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<SupplyPointV1> items = Search(constraints, filters, null, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForExtendedForApi(SupplyPointV1Constraints constraints, SupplyPointV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<SupplyPointExtendedV1> items = SearchForExtended(constraints, filters, null, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointV1> Search(SupplyPointV1Constraints constraints, SupplyPointV1Filters filters, TrnStringFilter operatorCode, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                List<SupplyPointV1> items = _repoSupplyPoints.Search(constraints, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointExtendedV1> SearchForExtended(SupplyPointV1Constraints constraints, SupplyPointV1Filters filters, TrnStringFilter operatorCode, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                List<SupplyPointExtendedV1> items = _repoSupplyPoints.SearchForExtended(constraints, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<SupplyPointV1> Create(MdmServiceKind service, SupplyPointV1 dto)
        {
            try
            {
                var erpCode = UnitOfWork.Framework.LoadCompanySwSetting(dto.Company.Id, MdmSwSettingConstants.ParamCodeForErpMode);

                if (erpCode != MdmErpCode.Tamm)
                {
                    throw new TrnDataOperationException();
                }

                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                ValidateData(dto, TrnEditMode.Create);

                SupplyPointDefaultValuesHelper.SetDefaultValues(dto, UnitOfWork.Context);

                SupplyPointV1 dtoCreated = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    dtoCreated = _repoSupplyPoints.Create(service, dto);
                });

                var outcome = dtoCreated.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<SupplyPointV1> Update(MdmServiceKind service, SupplyPointV1 dto)
        {
            try
            {
                var erpCode = UnitOfWork.Framework.LoadCompanySwSetting(dto.Company.Id, MdmSwSettingConstants.ParamCodeForErpMode);

                if (erpCode != MdmErpCode.Tamm)
                {
                    throw new TrnDataOperationException();
                }

                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                ValidateData(dto, TrnEditMode.Update);

                SupplyPointDefaultValuesHelper.SetDefaultValues(dto, UnitOfWork.Context);

                SupplyPointV1 dtoUpdated = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    dtoUpdated = _repoSupplyPoints.Update(service, dto);
                });

                if (dtoUpdated == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.SupplyPoint.ToKvp(dto.Id));

                var outcome = dtoUpdated.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<int> Delete(MdmServiceKind service, string id)
        {
            try
            {
                var supply = Load(service, id);
                var erpCode = UnitOfWork.Framework.LoadCompanySwSetting(supply.Company.Id, MdmSwSettingConstants.ParamCodeForErpMode);

                if (erpCode != MdmErpCode.Tamm)
                {
                    throw new TrnDataOperationException();
                }

                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                var result = 0;
                UnitOfWork.Transactional(inTransaction =>
                {
                    SupplyPointExtendedV1 dtoSaved = LoadForExtended(service, id);

                    AllowedToDelete(dtoSaved);

                    result = _repoSupplyPoints.Delete(service, id);
                });

                var outcome = result.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<int> DeleteForDataSet(MdmServiceKind service, List<string> idItems)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                if (idItems == null || idItems.Count == 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                idItems.ForEach(id =>
                {
                    if (id.IsNullOrWhiteSpace())
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);
                });

                var result = 0;
                UnitOfWork.Transactional(inTransaction =>
                {
                    idItems.ForEach(id =>
                    {
                        SupplyPointExtendedV1 dtoSaved = LoadForExtended(service, id);

                        AllowedToDelete(dtoSaved);
                    });

                    result = _repoSupplyPoints.DeleteForDataSet(service, idItems);
                });

                var outcome = result.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(SupplyPointV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));
        }

        public void ValidateSearchFilters(SupplyPointV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.Code?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.MasterCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.IsMaster?.Validate(TrnFilterMode.Equal);
            filters.ExistenceDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.Location?.Validate(TrnFilterMode.Like);
            filters.Accessibility?.Validate(TrnFilterMode.Equal);
            filters.SupplyStatus?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.ContractActivationDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.ContractBillingSystem?.Validate(TrnFilterMode.Equal);
            filters.ContractStatus?.Validate(TrnFilterMode.Equal);
            filters.ContractConditionPhysicalQuantityRange?.Validate(TrnFilterMode.Equal);
            filters.CustomerDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.CustomerCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.CustomerTaxOrVatCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.PlantId?.Validate(TrnFilterMode.Equal);
            filters.PlantDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.PositionAddress?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.PositionState?.Validate(TrnFilterMode.Like);
            filters.PositionProvince?.Validate(TrnFilterMode.Like);
            filters.PositionCity?.Validate(TrnFilterMode.Like);
            filters.PositionPostalCode?.Validate(TrnFilterMode.Like);
            filters.PositionStreet?.Validate(TrnFilterMode.Like);
            filters.PositionBlock?.Validate(TrnFilterMode.Like);
            filters.PositionStreetNumber?.Validate(TrnFilterMode.Like);
            filters.PositionSuite?.Validate(TrnFilterMode.Like);
            filters.PositionRoom?.Validate(TrnFilterMode.Like);
            filters.MeterSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.MeterDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.MeterSizeClass?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);
            filters.MeterInstallationDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.MeterRemovalDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.MeterEnrollmentDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.MeterFirmwareVersion?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);
            filters.Note?.Validate(TrnFilterMode.Like);
            filters.ReferenceDate?.Validate(TrnFilterMode.Equal);
        }

        private void ValidateData(SupplyPointV1 dto, TrnEditMode editMode)
        {
            if (dto == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPoint);

            if (dto.Company == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Company);

            if (dto.Company.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

            if (editMode != TrnEditMode.Create && dto.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (dto.Code.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

            if (dto.Code.Length > 16)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.SupplyPoint.ToKvp(dto.Code));

            if (dto.MasterCode.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MasterCode);

            if (dto.MasterCode.Length > 16)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.SupplyPoint.ToKvp(dto.MasterCode));

            if (dto.Service == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceService);

            if (!dto.Service.Value.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceService);

            if (dto.Plant == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Plant);

            if (dto.Plant.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PlantId);

            if (dto.Position == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Position);

            if (dto.Position.GPSPoint != null)
            {
                if (dto.Position.GPSPoint.XCoordinate.HasValue || dto.Position.GPSPoint.YCoordinate.HasValue || dto.Position.GPSPoint.ZCoordinate.HasValue || dto.Position.GPSPoint.MapDatum.HasValue())
                {
                    if (!dto.Position.GPSPoint.XCoordinate.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.XCoordinate);

                    if (!dto.Position.GPSPoint.YCoordinate.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.YCoordinate);

                    if (!dto.Position.GPSPoint.ZCoordinate.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ZCoordinate);

                    if (!dto.Position.GPSPoint.MapDatum.HasValue())
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MapDatum);
                }
            }

            if (dto.Position.ServedMunicipality == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ServedMunicipality);

            if (dto.Position.ServedMunicipality.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ServedMunicipalityId);

            if (dto.Position.ServedMunicipality.Company == null)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ServedMunicipality.ToKvp(dto.Position.ServedMunicipality.Company.Id));

            if (dto.Position.ServedMunicipality.Company.Id.IsNullOrEmpty())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ServedMunicipality.ToKvp(dto.Position.ServedMunicipality.Company.Id));

            if (dto.Position.ServedMunicipality.Company.Id != dto.Company.Id)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ServedMunicipalityStreet.ToKvp(dto.Position.ServedMunicipality.Company.Id));

            if (dto.Position.ServedMunicipalityStreet == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ServedMunicipality);

            if (dto.Position.ServedMunicipalityStreet.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ServedMunicipalityStreetId);

            if (dto.Position.ServedMunicipalityStreet.ServedMunicipality.Id.IsNullOrEmpty())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ServedMunicipalityStreet.ToKvp(dto.Position.ServedMunicipalityStreet.ServedMunicipality.Id));

            if (dto.Position.ServedMunicipalityStreet.ServedMunicipality.Id != dto.Position.ServedMunicipality.Id)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ServedMunicipalityStreet.ToKvp(dto.Position.ServedMunicipalityStreet.ServedMunicipality.Id));

            if (dto.Position.ServedMunicipalityStreet.Company == null)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ServedMunicipalityStreet.ToKvp(dto.Position.ServedMunicipalityStreet.Company.Id));

            if (dto.Position.ServedMunicipalityStreet.Company.Id.IsNullOrEmpty())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ServedMunicipalityStreet.ToKvp(dto.Position.ServedMunicipalityStreet.Company.Id));

            if (dto.Position.ServedMunicipalityStreet.Company.Id != dto.Company.Id)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ServedMunicipalityStreet.ToKvp(dto.Position.ServedMunicipalityStreet.Company.Id));

            // Note (!!!): update class data
            dto.Position.ServedMunicipality = _repoServedMunicipalitys.Load(dto.Position.ServedMunicipality.Company.Id, dto.Position.ServedMunicipality.Id);

            // Note (!!!): update class data
            dto.Position.ServedMunicipalityStreet = _repoServedMunicipalityStreets.Load(dto.Position.ServedMunicipalityStreet.Company.Id, dto.Position.ServedMunicipalityStreet.Id);

            TrnSearchSettingsV1 settings = new TrnSearchSettingsV1() { MaxItems = 1 };

            List<SupplyPointMainInfoV1> spCodeItems = _repoSupplyPoints.Search(dto.Code, null, settings);

            if (editMode == TrnEditMode.Create && spCodeItems != null && spCodeItems.Count > 0)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.SupplyPoint.ToKvp(dto.Code));

            if (editMode != TrnEditMode.Create && spCodeItems != null && spCodeItems.Count == 1 && dto.Id != spCodeItems[0].Id)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.SupplyPoint.ToKvp(dto.Code));

            if (dto.Code != dto.MasterCode)
            {
                List<SupplyPointMainInfoV1> spMaterCodeItems = _repoSupplyPoints.Search(dto.MasterCode, null, settings);

                if (!(spMaterCodeItems != null && spMaterCodeItems.Count == 1))
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.SupplyPoint.ToKvp(dto.MasterCode));
            }
        }

        private void AllowedToDelete(SupplyPointExtendedV1 dto)
        {
            if (dto.Meter != null && !dto.Meter.Id.IsNullOrEmpty())
                throw new InvalidOperationException("Allowed To Delete");

            if (dto.Customer != null && !dto.Customer.Id.IsNullOrEmpty())
                throw new InvalidOperationException("Allowed To Delete");

            if (dto.Contract != null && !dto.Contract.Id.IsNullOrEmpty())
                throw new InvalidOperationException("Allowed To Delete");

            if (dto.BillingSystem != null && !dto.BillingSystem.Id.IsNullOrEmpty())
                throw new InvalidOperationException("Allowed To Delete");
        }

        public async Task SynchronizeFromMasterTableToTammExtendedTableAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"SupplyPointV1Service::SynchronizeFromMasterTableToTammExtendedTable: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                var companies = UnitOfWork.Framework.SearchCompanies(false, null, null);
                var masterfileSettings = UnitOfWork.Masterfiles.GetMasterFileTriggerSettingsForCompanies(UnitOfWork.Context, companies, (companyId, searchParams) => UnitOfWork.Framework.SearchForCompanySwSettingBaseInfo(companyId, searchParams));
                var supplyPointTriggerSettings = masterfileSettings.Item1;

                long marker = GetNewNumericProcessingMarker();

                var itemsCount = _repoSupplyPoints.CreateMissingRowsFromMasterTableToTammExtendedTable(maxItemsPerIteration, supplyPointTriggerSettings);

                return Task.FromResult(itemsCount);
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        public async Task CheckDataChangeForTriggerCreationAsync(int maxItemsPerIteration, int maxIterations, int updateTresholdInHours, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"SupplyPointV1Service::CheckDataChangeForTriggerCreation: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                var companies = UnitOfWork.Framework.SearchCompanies(false, null, null);
                var masterfileSettings = UnitOfWork.Masterfiles.GetMasterFileTriggerSettingsForCompanies(UnitOfWork.Context, companies, (companyId, searchParams) => UnitOfWork.Framework.SearchForCompanySwSettingBaseInfo(companyId, searchParams));
                var supplyPointTriggerSettings = masterfileSettings.Item1;

                long marker = GetNewNumericProcessingMarker();
                var markedData = _repoSupplyPoints.MarkNewItems(marker, maxItemsPerIteration, updateTresholdInHours);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Marked for processing with tag \"{marker}\" {markedData?.MarkedCount} elements. Elements to be processed: {markedData?.Items?.Count()}"));

                if (!markedData.Items.IsNullOrEmpty())
                {
                    List<InternalCoreTablesExtension<InternalSupplyPointForTammSynchronizationV1>> changedItems = new();
                    List<InternalCoreTablesExtension<InternalSupplyPointForTammSynchronizationV1>> deletedItems = new();

                    List<EventTriggerForCreationV1> eventTriggerItems = new();

                    var markedItems = markedData.Items.ToList();

                    foreach (var item in markedItems)
                    {
                        List<EventTriggerForCreationV1> tmpTriggerItems = new();

                        bool createEnabled = false;
                        bool deleteEnabled = false;
                        bool updateEnabled = false;
                        if (supplyPointTriggerSettings.ContainsKey(item.CompanyId))
                        {
                            var service = (item.ActualFields?.Service ?? item.StoredFields?.Service) ?? MdmServiceKind.Undefined;
                            var enabledTriggers = supplyPointTriggerSettings[item.CompanyId].GetEnabledTriggersByService(service);
                            createEnabled = enabledTriggers.Contains(MdmEventTriggerAction.ExtMasterfileSupplyPointCreate);
                            deleteEnabled = enabledTriggers.Contains(MdmEventTriggerAction.ExtMasterfileSupplyPointDelete);
                            updateEnabled = enabledTriggers.Contains(MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate);
                        }

                        if (item.IsNewRow() || item.HasChanged())
                        {
                            changedItems.Add(item);
                        }
                        else if (item.IsDeletedRow())
                        {
                            deletedItems.Add(item);
                        }

                        // Prepare the triggers to be created
                        if (item.IsNewRow() && createEnabled)
                        {
                            tmpTriggerItems.Add(new EventTriggerForCreationV1()
                            {
                                Type = MdmEventTriggerType.SupplyPointChange,
                                Action = MdmEventTriggerAction.ExtMasterfileSupplyPointCreate,
                            });
                        }
                        else if (item.IsDeletedRow() && deleteEnabled)
                        {
                            tmpTriggerItems.Add(new EventTriggerForCreationV1()
                            {
                                Type = MdmEventTriggerType.SupplyPointChange,
                                Action = MdmEventTriggerAction.ExtMasterfileSupplyPointDelete,
                            });
                        }
                        else if (item.HasChanged() && updateEnabled)
                        {
                            tmpTriggerItems.Add(new EventTriggerForCreationV1()
                            {
                                Type = MdmEventTriggerType.SupplyPointChange,
                                Action = MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate,
                            });
                        }

                        if (tmpTriggerItems.Count > 0)
                        {
                            tmpTriggerItems.ForEach(e =>
                            {
                                e.SourceId = item.Id;
                                e.AdditionalInfo = EventTriggerV1MappingHelper.BuildAdditionalInfo(e.Type, item, UnitOfWork.Context);
                            });
                            eventTriggerItems.AddRange(tmpTriggerItems);
                        }
                    }

                    _repoEventTrigger.CreateForDataSet(eventTriggerItems);

                    _repoSupplyPoints.UpdateForDataChange(changedItems);

                    _repoSupplyPoints.Delete(deletedItems, marker);

                    _repoSupplyPoints.Unmark(marker);
                }

                return Task.FromResult(markedData?.MarkedCount ?? 0);
            };

            try
            {
                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                        .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Error while creating triggers for supply point data change");

                UnitOfWork.ThrowIfNotConnected();
            }

            try
            {
                long cleanupTag = GetCleanupNumericProcessingMarker();
                _repoSupplyPoints.UnmarkForCleanup(cleanupTag);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Error on tag cleanup for supply point data change");
                throw;
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }
    }
}