using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.HandHelds;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.TammMobile.HandHelds
{
    public class TammMobileLogV1Service : MdmV1Service<IMdmUnitOfWork>, ITammMobileLogV1Service
    {
        private readonly ITammMobileLogV1Repository _repoTammMobileLog;

        public TammMobileLogV1Service(ITammMobileLogV1Repository repoTammMobileLog)
        {
            _repoTammMobileLog = repoTammMobileLog;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoTammMobileLog.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(TammMobileLogV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<TammMobileLogExtendedV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<TammMobileLogExtendedV1> Search(TammMobileLogV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                var licenseLog = _repoTammMobileLog.Search(filters, settings);
                return licenseLog;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(TammMobileLogV1Filters filters)
        {
            filters.Activity?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.Description?.Validate(TrnFilterMode.Like);
            filters.HandHeldId?.Validate(TrnFilterMode.Equal);
            filters.LogKind?.Validate(TrnFilterMode.Equal);
            filters.Operator?.Validate(TrnFilterMode.Like);
            filters.OperatorId?.Validate(TrnFilterMode.Equal);
            filters.Result?.Validate(TrnFilterMode.Equal);
            filters.Service?.Validate(TrnFilterMode.Equal);
            filters.SourceCode?.Validate(TrnFilterMode.Equal);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.TargetExternalId?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Timestamp?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.Between, TrnFilterMode.LesserOrEqual }, TrnFilterMode.GreaterOrEqual);
        }

        public TammMobileLogV1 Create(TammMobileLicenseLogRawDataV1 dto)
        {
            try
            {
                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Log);

                if (dto.LicenseId.IsNullOrEmpty() && dto.WfmId.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.LicenseId, MdmProperty.WfmId);

                var licenseLog = _repoTammMobileLog.Create(dto);
                return licenseLog;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TammMobileLogV1 Create(TammMobileDeviceSecurityKeysLogRawDataV1 dto)
        {
            try
            {
                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Log);

                if (dto.DeviceId.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceId);

                if (dto.HandHeldId.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.HandHeldId);

                var licenseLog = _repoTammMobileLog.Create(dto);
                return licenseLog;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
