using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.EventTriggers
{
    public partial class EventTriggerV1Service : MdmV1Service<IMdmUnitOfWork>, IEventTriggerV1Service
    {
        private readonly IEventTriggerRepository _repoEventTrigger;

        public EventTriggerV1Service(IEventTriggerRepository repoEventTrigger)
        {
            _repoEventTrigger = repoEventTrigger;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoEventTrigger.UnitOfWork = UnitOfWork;
        }

        public Task UnmarkForCleanupAsync(CancellationToken cancellationToken)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                long cleanupTag = GetCleanupNumericProcessingMarker();

                int cleanedUpTriggers = _repoEventTrigger.UnmarkForCleanup(cleanupTag, cancellationToken);

                if (cleanedUpTriggers > 0)
                    UnitOfWork.Logger.WriteDebug($"Removed processing markers older than \"{cleanupTag}\" for {cleanedUpTriggers} trigger");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
            }

           return Task.CompletedTask;
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(TriggerV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<EventTriggerForWebV1> internalItems = SearchForWeb(filters, settings);

                var items = internalItems.ToWebTriggerV1(UnitOfWork.Context);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<EventTriggerForWebV1> SearchForWeb(TriggerV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                var items = _repoEventTrigger.SearchForWeb(filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(TriggerV1Filters filters)
        {
            filters.CompanyId?.Validate(TrnFilterMode.Equal);
            filters.SupplyPointCode?.Validate(TrnFilterMode.Equal);
            filters.DeviceSerialNumber?.Validate(TrnFilterMode.Equal);
            filters.CreationDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.Action?.Validate(TrnFilterMode.Equal);
            filters.Type?.Validate(TrnFilterMode.Equal);
            filters.Source?.Validate(TrnFilterMode.Equal);
            filters.Status?.Validate(TrnFilterMode.Equal);

            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.Source = ApplyAllowedSources(filters.Source);
            filters.Action = ApplyAllowedActions(filters.Action);
            filters.Type = ApplyAllowedTypes(filters.Type);
        }

        public static string GetPropedeuticTrigger(string action)
        {
            switch (action)
            {
                case MdmEventTriggerAction.TrnMasterfilesDeviceCreate:
                case MdmEventTriggerAction.TrnMasterfilesDeviceInstallation:
                case MdmEventTriggerAction.TrnMasterfilesDeviceUpdate:
                case MdmEventTriggerAction.TrnMasterfilesDeviceRemove:
                case MdmEventTriggerAction.TrnMasterfilesDeviceSubstitute:
                    return MdmEventTriggerAction.HesConfiguration;

                default:
                    return null;
            }
        }

        private static TrnStringArrayFilter ApplyAllowedSources(TrnStringArrayFilter fltSources)
        {
            fltSources = fltSources ?? new TrnStringArrayFilter();
            fltSources.Mode = TrnFilterMode.Equal;

            var allowedSources = MdmEventTriggerSource.KnownEventTriggerSources;
            IEnumerable<string> allowedValues = null;

            if (fltSources.IsApplicable())
            {
                allowedValues = fltSources.Value.Where(x => allowedSources.Contains(x));
                fltSources.Value = allowedValues.ToList();
            }

            if (!fltSources.IsApplicable())
            {
                fltSources.Value = allowedSources;
            }

            return fltSources;
        }

        private static TrnStringArrayFilter ApplyAllowedActions(TrnStringArrayFilter fltAction)
        {
            fltAction = fltAction ?? new TrnStringArrayFilter();
            fltAction.Mode = TrnFilterMode.Equal;

            var allowedActions = MdmEventTriggerAction.KnownEventTriggerActions;
            IEnumerable<string> allowedValues = null;

            if (fltAction.IsApplicable())
            {
                allowedValues = fltAction.Value.Where(x => allowedActions.Contains(x));
                fltAction.Value = allowedValues.ToList();
            }

            if (!fltAction.IsApplicable())
            {
                fltAction.Value = allowedActions;
            }

            return fltAction;
        }

        private static TrnStringArrayFilter ApplyAllowedTypes(TrnStringArrayFilter fltType)
        {
            fltType = fltType ?? new TrnStringArrayFilter();
            fltType.Mode = TrnFilterMode.Equal;

            var allowedTypes = MdmEventTriggerType.KnownEventTriggerTypes;
            IEnumerable<string> allowedValues = null;

            if (fltType.IsApplicable())
            {
                allowedValues = fltType.Value.Where(x => allowedTypes.Contains(x));
                fltType.Value = allowedValues.ToList();
            }

            if (!fltType.IsApplicable())
            {
                fltType.Value = allowedTypes;
            }

            return fltType;
        }
    }
}
