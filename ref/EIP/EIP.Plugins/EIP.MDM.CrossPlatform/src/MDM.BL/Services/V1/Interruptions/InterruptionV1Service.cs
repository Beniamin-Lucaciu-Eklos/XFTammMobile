using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Interruptions
{
    public class InterruptionV1Service : MdmV1Service<IMdmUnitOfWork>, IInterruptionV1Service
    {
        private readonly IInterruptionV1Repository _repo;

        public InterruptionV1Service(IInterruptionV1Repository repo)
        {
            _repo = repo;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repo.UnitOfWork = UnitOfWork;
        }

        public List<InternalElectricInterruptionV1> CreateForDataSet(List<InternalElectricInterruptionV1> dtoItems)
        {
            try
            {
                var successfullyValidatedItems = new List<InternalElectricInterruptionV1>();
                var wrongItems = new List<InternalElectricInterruptionV1>();

                foreach (var dtoItem in dtoItems)
                {
                    try
                    {
                        Validate(dtoItem);
                        successfullyValidatedItems.Add(dtoItem);
                    }
                    catch (Exception ex)
                    {
                        if (dtoItem != null)
                            dtoItem.Id = null;

                        wrongItems.Add(dtoItem);

                        UnitOfWork.Logger.WriteError(ex);
                    }
                }

                var managedItems = new List<InternalElectricInterruptionV1>();

                if (successfullyValidatedItems != null && successfullyValidatedItems.Count() > 0)
                    managedItems = _repo.CreateForDataSet(successfullyValidatedItems);

                var results = new List<InternalElectricInterruptionV1>();
                results.AddRange(managedItems);
                results.AddRange(wrongItems);

                return results;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(ElectricInterruptionV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<WebElectricInterruptionV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<WebElectricInterruptionV1> Search(ElectricInterruptionV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                var items = _repo.Search(filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(InterruptionV1Constraints constraints, ElectricInterruptionV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                ValidateSearchConstraints(constraints);

                IEnumerable<WebElectricInterruptionV1> items = _repo.Search(filters, settings);
                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(ElectricInterruptionV1Filters filters)
        {
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.DeviceSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Kind?.Validate(TrnFilterMode.Equal);
            filters.StartDate?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.DurationSecs?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
        }

        public void ValidateSearchConstraints(InterruptionV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));
        }

        private void Validate(InternalElectricInterruptionV1 item)
        {
            if (item is null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ElectricInterrruption);

            if (!item.Id.IsNullOrWhiteSpace())
                throw new TrnDataInvalidKeyException(UnitOfWork.Resources, MdmProperty.Id);

            if (item.CompanyId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

            if (item.DeviceId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceId);

            if (item.ReceivingDate.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ReceivingDate);

            if (item.SupplyPointId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointId);

            if (item.RawData is null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.RawData);

            if (!item.RawData.Phase.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Phase);

            if (!item.RawData.Phase.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Phase.ToKvp(item.RawData.Phase));

            if (!item.RawData.Kind.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Kind);

            if (!item.RawData.Kind.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Kind.ToKvp(item.RawData.Kind));

            if (!item.RawData.StartDate.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.StartDate);

            if (!item.RawData.DurationSecs.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DurationSecs);
        }
    }
}