using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.ServedMunicipalities
{
    public class ServedMunicipalityV1Service : MdmV1Service<IMdmUnitOfWork>, IServedMunicipalityV1Service
    {
        private readonly IServedMunicipalityV1Repository _repoServedMunicipalitys;
        private readonly IAttachmentV1Repository _repoAttachments;
        private readonly IFileStorageV1Repository _repoFileStorage;

        public ServedMunicipalityV1Service(IServedMunicipalityV1Repository repoServedMunicipalitys, IAttachmentV1Repository repoAttachments, IFileStorageV1Repository repoFileStorage)
        {
            _repoServedMunicipalitys = repoServedMunicipalitys;
            _repoAttachments = repoAttachments;
            _repoFileStorage = repoFileStorage;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoServedMunicipalitys.UnitOfWork = UnitOfWork;
            _repoAttachments.UnitOfWork = UnitOfWork;
            _repoFileStorage.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string companyId, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                ServedMunicipalityV1 item = Load(companyId, id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private ServedMunicipalityV1 Load(string companyId, string id)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                ServedMunicipalityV1 item = _repoServedMunicipalitys.Load(companyId, id);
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

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(ServedMunicipalityV1Constraints constraints, ServedMunicipalityV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<ServedMunicipalityV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(ServedMunicipalityV1Constraints constraints, ServedMunicipalityV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<ServedMunicipalityV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<ServedMunicipalityV1> Search(ServedMunicipalityV1Constraints constraints, ServedMunicipalityV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                List<ServedMunicipalityV1> ServedMunicipalitys = _repoServedMunicipalitys.Search(constraints, filters, settings);

                return ServedMunicipalitys;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(ServedMunicipalityV1Constraints constraints)
        {
            if (constraints.CompanyId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);
        }

        public void ValidateSearchFilters(ServedMunicipalityV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.StateDescription?.Validate(TrnFilterMode.Equal);
            filters.ProviceDescription?.Validate(TrnFilterMode.Equal);
            filters.CityDescription?.Validate(TrnFilterMode.Equal);
        }
    }
}