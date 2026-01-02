using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TAMM.TranslationTier;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Alarms
{
    public partial class AlarmV1Service : MdmV1Service<IMdmUnitOfWork>, IAlarmV1Service
    {
        private readonly IAlarmV1Repository _repoAlarms;
        private readonly IEventTriggerRepository _repoEventTrigger;

        private readonly Dictionary<string, string> _autosolveByRemovalMessageByIdn = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _autosolveByCommunicationMessageByIdn = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _autosolveByAlignedClockMessageByIdn = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _autosolveByValidReadingMessageByIdn = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _autosolveByNonZeroConsumptionMessageByIdn = new Dictionary<string, string>();

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoAlarms.UnitOfWork = UnitOfWork;
            _repoEventTrigger.UnitOfWork = UnitOfWork;
        }

        public AlarmV1Service(IAlarmV1Repository repoSettings, IEventTriggerRepository repoEventTrigger)
        {
            _repoAlarms = repoSettings;
            _repoEventTrigger = repoEventTrigger;
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(WebAlarmV1Constraints constraints, WebAlarmV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                var items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<WebAlarmV1> Search(WebAlarmV1Constraints constraints, WebAlarmV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                var items = _repoAlarms.Search(constraints, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadForExtendedForApi(WebAlarmV1Constraints constraints, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                WebAlarmExtendedV1 item = LoadForExtended(constraints, id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WebAlarmExtendedV1 LoadForExtended(WebAlarmV1Constraints constraints, string id)
        {
            try
            {
                ValidateSearchConstraints(constraints);

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                WebAlarmExtendedV1 dto = _repoAlarms.LoadForExtended(id);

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

        public TrnDataOutcome<List<TrnDataItemOutcome<string>>> UpdateForApi(WebAlarmV1Constraints constraints, MassiveAlarmUpdateStatusRequestV1 request)
        {
            try
            {
                var outcome = Update(constraints, request).AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<TrnDataItemOutcome<string>> Update(WebAlarmV1Constraints constraints, MassiveAlarmUpdateStatusRequestV1 request)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                Validate(request);

                var requestExtended = new MassiveAlarmUpdateStatusRequestExtendedV1(request)
                {
                    OperatorDescription = UnitOfWork.Context.User.OperatorDescription,
                    OperatorId = UnitOfWork.Context.User.OperatorId,
                };

                var items = _repoAlarms.Update(constraints, requestExtended);

                var itemsOutcome = new List<TrnDataItemOutcome<string>>();

                foreach (var item in items)
                {
                    itemsOutcome.Add(new TrnDataItemOutcome<string>(item, item, TrnDataOutcomeStatus.Success));
                }

                return itemsOutcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void SolveAlarm(string id, DateTime timestamp, string notes)
        {
            _repoAlarms.SolveAlarmAndDeleteProcessing(id, timestamp, notes);
        }

        private void Validate(MassiveAlarmUpdateStatusRequestV1 request)
        {
            if (!request.Status.HasValue)
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Status);
            }

            if (!request.Status.HasDefinedValue())
            {
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Status.ToKvp(request.Status));
            }

            if (request.Alarms.IsNullOrEmpty())
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Alarms);
            }
        }

        public TrnDtoCollection SearchForReport(WebAlarmV1Constraints constraints, WebAlarmV1ReportFilters filters, TrnStringFilter operatorCode, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<WebAlarmReportV1> items = SearchForReport(constraints, filters, settings);
                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<WebAlarmReportV1> SearchForReport(WebAlarmV1Constraints constraints, WebAlarmV1ReportFilters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                var items = _repoAlarms.SearchForReport(constraints, filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<TammAlarmDashboardV1> SearchForDashboard(MdmServiceKind service, string companyId, TammAlarmDashboardV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
            
                var item = _repoAlarms.SearchForDashboard(service, companyId, filters, settings);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(WebAlarmV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));

            if (constraints.Service != MdmServiceKind.Electric)
            {
                string message = "Service must be Electric";
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
            }
        }

        public void ValidateSearchFilters(WebAlarmV1Filters filters)
        {
            filters = filters ?? new WebAlarmV1Filters();

            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.SupplyPointCode?.Validate(TrnFilterMode.Equal);
            filters.DeviceSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.HesProtocolCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.PhysicalDeliveryPointsCategory?.Validate(TrnFilterMode.Equal);
            filters.ElectricMeterCategory?.Validate(TrnFilterMode.Equal);
            filters.Source?.Validate(TrnFilterMode.Equal);
            filters.Status?.Validate(TrnFilterMode.Equal);
            filters.Category?.Validate(TrnFilterMode.Equal);
            filters.Value?.Validate(TrnFilterMode.Equal);
            filters.StartDate?.Validate(new TrnFilterMode[] { TrnFilterMode.Between, TrnFilterMode.Equal, TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual }, TrnFilterMode.GreaterOrEqual);
        }

        public async Task ManuallySolvedAlarmsCleanupAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(ManuallySolvedAlarmsCleanupAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                CleanupProcessingAlarmMarkedItems();

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    var nRemovedItems = _repoAlarms.CleanupManuallySolvedAlarms(thresholdDays, maxItems);
                    
                    return Task.FromResult(nRemovedItems);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, token).ConfigureAwait(false);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error on processing alarms cleanup with {thresholdDays} days threshold: {ex.Message}");
                throw;
            }
        }

        private string TryGetLocalizedMessage(string idn, string resourceName)
        {
            string res = string.Empty;

            try
            {
                var cultureInfo = UnitOfWork.Framework.TryGetCompanyCultureInfoFromInternalId(idn);
                res = Messages.ResourceManager.GetString(resourceName, cultureInfo);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteWarning(ex, $"Cannot get localized message for IDN {idn} and resource: {resourceName}");
                res = resourceName;
            }

            return res;
        }

        private bool IsAutoresolutionEnabledForAlarm(string idn, MdmAlarmSource? alarmSource, MdmServiceKind serviceKind, DeviceEventAlarmSettingsHelperV1 deviceEventAlarmSettings, DeviceAlarmSettingsHelperV1 deviceAlarmSettings, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings)
        {
            bool result = false;

            if (!alarmSource.HasValue)
                return false;

            Dictionary<string, List<MdmServiceKind>> enabledAutoResolutionServicesByIDN = null;
            switch (alarmSource.Value)
            {
                case MdmAlarmSource.Event:
                    if (deviceEventAlarmSettings != null)
                        enabledAutoResolutionServicesByIDN = deviceEventAlarmSettings.GetEnabledAutoresolutionServicesByIdn();
                    break;
                case MdmAlarmSource.Device:
                    if (deviceAlarmSettings != null)
                        enabledAutoResolutionServicesByIDN = deviceAlarmSettings.GetEnabledAutoresolutionServicesByIdn();
                    break;
                case MdmAlarmSource.Measurement:
                    if (measurementAlarmSettings != null)
                        enabledAutoResolutionServicesByIDN = measurementAlarmSettings.GetEnabledAutoresolutionServicesByIdn();
                    break;
                default:
                    break;
            }

            if (!enabledAutoResolutionServicesByIDN.IsNullOrEmpty() && enabledAutoResolutionServicesByIDN.ContainsKey(idn))
            {
                var enabledServices = enabledAutoResolutionServicesByIDN[idn];
                result = !enabledServices.IsNullOrEmpty() && enabledServices.Contains(serviceKind);
            }

            return result;
        }

        private void CleanupProcessingAlarmMarkedItems()
        {
            long cleanupMarker = GetCleanupNumericProcessingMarker();
            try
            {
                int affectedItems = _repoAlarms.UnmarkForAlarmProcessingCleanup(cleanupMarker);
                UnitOfWork.Logger.WriteDebug($"Removed {affectedItems} processing alarm markers older than \"{cleanupMarker}\"");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed removing processing alarm markers older than \"{cleanupMarker}\": {ex.Message} ");
                throw;
            }
        }
    }
}