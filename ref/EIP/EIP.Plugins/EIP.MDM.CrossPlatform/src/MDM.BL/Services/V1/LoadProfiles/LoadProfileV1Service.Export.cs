using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operations;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles
{
    public partial class LoadProfileV1Service : MdmV1Service<IMdmUnitOfWork>, ILoadProfileV1Service
    {
        public const int MaxAllowedDaysToBeExported = 31;
        public const int MaxAllowedDeviceSerialNumbersToBeExported = 100;

        public TrnDataOutcome<OperationInfoV1> EnqueueExport(LoadProfileExportRequestV1 request, MdmServiceKind service, MdmLoadProfileGranularity granularity, string erpCode, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateRequestConstraints(service, granularity, erpCode, settings);
                ValidateRequestFilters(request);
                ValidateBusinessRules(request);

                var updateResult = _repoLoadProfile.MarkForExport(request, service, granularity, erpCode, settings);

                return updateResult.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateRequestConstraints(MdmServiceKind service, MdmLoadProfileGranularity granularity, string erpCode, TrnSearchSettingsV1 settings)
        {
            if (!service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(erpCode));

            if (!granularity.HasDefinedValue() || granularity != MdmLoadProfileGranularity.QuarterHourly)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Granularity.ToKvp(granularity));

            if (erpCode != MdmErpCode.TerranovaReadings && erpCode != MdmErpCode.TerranovaLoadProfile)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ErpCode.ToKvp(erpCode));
        }

        public void ValidateRequestFilters(LoadProfileExportRequestV1 filters)
        {
            filters.DeviceSerialNumber?.Validate(TrnFilterMode.Equal);
            filters.Period?.Validate(TrnFilterMode.Between);
            filters.MeasureType?.Validate(TrnFilterMode.Equal);
            filters.PrevalidationResult?.Validate(TrnFilterMode.Equal);
        }

        private void ValidateBusinessRules(LoadProfileExportRequestV1 filters)
        {
            DateTime now = DateTime.Now;

            if (filters.Period == null)
                filters.Period = new TrnDateTimeFilter() { FromValue = now.AddDays(-MaxAllowedDaysToBeExported), ToValue = now, Mode = TrnFilterMode.Between };

            if (!filters.Period.ToValue.HasValue)
                filters.Period.ToValue = filters.Period.FromValue.HasValue ? filters.Period.FromValue.Value.AddDays(MaxAllowedDaysToBeExported) : DateTime.Now;

            if (!filters.Period.FromValue.HasValue)
                filters.Period.FromValue = filters.Period.ToValue.Value.AddDays(-MaxAllowedDaysToBeExported);

            if (Convert.ToInt32((filters.Period.ToValue.Value - filters.Period.FromValue.Value).TotalDays) > MaxAllowedDaysToBeExported)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Period.ToKvp(filters.Period));

            if (filters.DeviceSerialNumber.IsApplicable() && filters.DeviceSerialNumber.Value.Count() > MaxAllowedDeviceSerialNumbersToBeExported)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.DeviceSerialNumber.ToKvp(filters.DeviceSerialNumber));
        }
    }
}