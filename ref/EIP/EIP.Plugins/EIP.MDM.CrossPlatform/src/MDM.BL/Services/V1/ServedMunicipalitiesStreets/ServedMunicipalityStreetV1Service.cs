using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalitiesStreets;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.ServedMunicipalitiesStreets
{
    public class ServedMunicipalityStreetV1Service : MdmV1Service<IMdmUnitOfWork>, IServedMunicipalityStreetV1Service
    {
        private readonly IServedMunicipalityStreetV1Repository _repoServedMunicipalityStreets;
        private readonly IAttachmentV1Repository _repoAttachments;
        private readonly IFileStorageV1Repository _repoFileStorage;

        public ServedMunicipalityStreetV1Service(IServedMunicipalityStreetV1Repository repoServedMunicipalityStreets, IAttachmentV1Repository repoAttachments, IFileStorageV1Repository repoFileStorage)
        {
            _repoServedMunicipalityStreets = repoServedMunicipalityStreets;
            _repoAttachments = repoAttachments;
            _repoFileStorage = repoFileStorage;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoServedMunicipalityStreets.UnitOfWork = UnitOfWork;
            _repoAttachments.UnitOfWork = UnitOfWork;
            _repoFileStorage.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string companyId, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                ServedMunicipalityStreetV1 item = Load(companyId, id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private ServedMunicipalityStreetV1 Load(string companyId, string id)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                ServedMunicipalityStreetV1 item = _repoServedMunicipalityStreets.Load(companyId, id);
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

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(ServedMunicipalityStreetV1Constraints constraints, ServedMunicipalityStreetV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<ServedMunicipalityStreetV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(ServedMunicipalityStreetV1Constraints constraints, ServedMunicipalityStreetV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<ServedMunicipalityStreetV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<ServedMunicipalityStreetV1> Search(ServedMunicipalityStreetV1Constraints constraints, ServedMunicipalityStreetV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                List<ServedMunicipalityStreetV1> ServedMunicipalityStreets = _repoServedMunicipalityStreets.Search(constraints, filters, settings);

                return ServedMunicipalityStreets;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(ServedMunicipalityStreetV1Constraints constraints)
        {
            if (constraints.CompanyId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);
        }

        public void ValidateSearchFilters(ServedMunicipalityStreetV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.StreetDescription?.Validate(TrnFilterMode.Equal);
            filters.BlockDescription?.Validate(TrnFilterMode.Equal);
            filters.ServedMunicipalityId?.Validate(TrnFilterMode.Equal);
        }
    }
}