using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Services
{
    public interface IMdmService : ITrnService
    {
        string GetNewProcessingMarker();

        long GetNewNumericProcessingMarker();

        string GetCleanupProcessingMarker();

        long GetCleanupNumericProcessingMarker();
    }

    public interface IMdmService<TUnitOfWork> : ITrnService<TUnitOfWork>, IMdmService
        where TUnitOfWork : class, IMdmUnitOfWork
    {
    }

    public abstract class MdmV1Service<TUnitOfWork> : TrnService<TUnitOfWork>, IMdmService<TUnitOfWork>
        where TUnitOfWork : class, IMdmUnitOfWork
    {
        private IMdmMassiveStrategyProcessor<TUnitOfWork> _massiveProcessor;

        protected MdmV1Service()
        {
        }

        public override void Use(Lazy<TUnitOfWork> uow)
        {
            base.Use(uow);

            OnUnitOfWorkChange();
        }

        protected virtual void OnUnitOfWorkChange()
        {
            IMdmMassiveProcessingMarker marker = UnitOfWork.Context.Application.Services.GetRequiredService<IMdmMassiveProcessingMarker>();

            _massiveProcessor = new MdmMassiveStrategyProcessor<TUnitOfWork>(marker, () => UnitOfWork);
        }

        public new TUnitOfWork UnitOfWork
        {
            get => base.UnitOfWork;
            set => Use(new Lazy<TUnitOfWork>(() => value));
        }

        public string GetNewProcessingMarker() => _massiveProcessor.GetNewProcessingMarker();

        public long GetNewNumericProcessingMarker() => _massiveProcessor.GetNewNumericProcessingMarker();

        public string GetCleanupProcessingMarker() => _massiveProcessor.GetCleanupProcessingMarker();

        public long GetCleanupNumericProcessingMarker() => _massiveProcessor.GetCleanupNumericProcessingMarker();

        protected int ApplyDefaultMaxItemsPerIterationIfNeeded(int maxItemsPerIteration)
        {
            if (maxItemsPerIteration <= 0)
                maxItemsPerIteration = MdmConstants.DefaultMaxItemsPerIteration;

            return maxItemsPerIteration;
        }

        protected int ApplyDefaultMaxIterationsIfNeeded(int maxIterations)
        {
            if (maxIterations <= 0)
                maxIterations = MdmConstants.DefaultMaxIterations;

            return maxIterations;
        }

        protected Task ApplyCompletedProcessingStrategyAsync<T>(int maxItemsPerIteration, Func<int, CancellationToken, Task<MarkedData<T>>> getDataToBeProcessed, Func<T, CancellationToken, Task> onProcessItem, Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed, Func<List<string>, CancellationToken, Task> onFinishProcessing, CancellationToken cancellationToken)
        {
            return _massiveProcessor.ApplyCompletedProcessingBaseStrategyAsync(maxItemsPerIteration, getDataToBeProcessed, onFinishWithoutDataToBeProcessed, onFinishProcessing, null, onProcessItem, cancellationToken);
        }

        protected Task ApplyCompletedProcessingStrategyWithNumericMarkerAsync<T>(int maxItemsPerIteration, Func<int, CancellationToken, Task<MarkedData<T>>> getDataToBeProcessed, Func<MarkedData<T>, CancellationToken, Task> onProcessData, Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed, Func<List<long>, CancellationToken, Task> onFinishProcessing, CancellationToken cancellationToken)
        {
            return _massiveProcessor.ApplyCompletedProcessingBaseStrategyAsync(maxItemsPerIteration, getDataToBeProcessed, onFinishWithoutDataToBeProcessed, onFinishProcessing, onProcessData, null, cancellationToken);
        }

        protected Task ApplyCompletedProcessingStrategyAsync<T>(int maxItemsPerIteration, Func<int, CancellationToken, Task<MarkedData<T>>> getDataToBeProcessed, Func<MarkedData<T>, CancellationToken, Task> onProcessData, Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed, Func<List<string>, CancellationToken, Task> onFinishProcessing, CancellationToken cancellationToken)
        {
            return _massiveProcessor.ApplyCompletedProcessingBaseStrategyAsync(maxItemsPerIteration, getDataToBeProcessed, onFinishWithoutDataToBeProcessed, onFinishProcessing, onProcessData, null, cancellationToken);
        }

        protected Task ApplyMassiveProcessingStrategyAsync(int maxItemsPerIteration,
                                                    Func<int, CancellationToken, Task<int>> getProcessFunction,
                                                    CancellationToken cancellationToken)
        {
            return _massiveProcessor.ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, getProcessFunction, cancellationToken);
        }

        protected Task ApplyMassiveProcessingStrategyAsync(int maxItemsPerIteration, int maxIterations,
                                                            Func<int, CancellationToken, Task<int>> getProcessFunction,
                                                            CancellationToken cancellationToken)
        {
            return _massiveProcessor.ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken);
        }

        protected Task ApplyMassiveProcessingStrategyAsync<T>(int maxItemsPerIteration, int maxIterations,
                                                                Func<int, CancellationToken, Task<MarkedData<T>>> getDataToBeProcessed,
                                                                Func<MarkedData<T>, CancellationToken, Task> onProcessData,
                                                                Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed,
                                                                Func<List<string>, CancellationToken, Task> onFinishProcessing,
                                                                CancellationToken cancellationToken)
        {
            return _massiveProcessor.ApplyProcessingBaseStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onFinishWithoutDataToBeProcessed, onFinishProcessing, onProcessData, null, cancellationToken);
        }

        protected Task ApplyStandardProcessingStrategyAsync<T>(int maxItemsPerIteration, int maxIterations,
                                                                Func<int, CancellationToken, Task<MarkedData<T>>> getDataToBeProcessed,
                                                                Func<T, CancellationToken, Task> onProcessItem,
                                                                Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed,
                                                                Func<List<string>, CancellationToken, Task> onFinishProcessing,
                                                                CancellationToken cancellationToken)
        {
            return _massiveProcessor.ApplyProcessingBaseStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onFinishWithoutDataToBeProcessed, onFinishProcessing, null, onProcessItem, cancellationToken);
        }

        public static TrnStringArrayFilter ApplyAllowedCompanies(TrnStringArrayFilter fltCompanyId, IMdmContext context)
        {
            if (context.User.IsLoggedIn)
            {
                fltCompanyId = fltCompanyId ?? new TrnStringArrayFilter();
                fltCompanyId.Mode = TrnFilterMode.Equal;

                var allowedCompanies = context.User.CompanyIdItems;
                IEnumerable<string> allowedValues = null;

                if (fltCompanyId.IsApplicable())
                {
                    allowedValues = fltCompanyId.Value.Where(x => allowedCompanies.Contains(x));
                    fltCompanyId.Value = allowedValues.ToList();
                }

                if (!fltCompanyId.IsApplicable())
                {
                    fltCompanyId.Value = allowedCompanies;
                }
            }
            else
            {
                fltCompanyId?.Validate(TrnFilterMode.Equal);
            }

            return fltCompanyId;
        }

        public static IEnumerable<string> RemoveNotAllowedCompanies(IEnumerable<string> requestedCompanies, IEnumerable<string> allowedCompanies)
        {
            IEnumerable<string> allowedValues = null;

            if (requestedCompanies != null && allowedCompanies != null)
            {
                allowedValues = requestedCompanies.Where(x => allowedCompanies.Contains(x));
            }

            return allowedValues;
        }

        public static TrnDataOutcome<List<TrnDataItemOutcome<T>>> BuildDataOutcome<T>(List<TrnDataItemOutcome<T>> items, TrnDataItemOutcomeSettings settings)
        {
            int successedCounter = items.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count();
            TrnDataOutcomeStatus outcomeStatus = successedCounter == items.Count ? TrnDataOutcomeStatus.Success : (successedCounter > 0 ? TrnDataOutcomeStatus.PartialSuccess : TrnDataOutcomeStatus.Error);

            int itemsCount = items.Count;

            if (settings != null)
            {
                if (settings.ResultKind == TrnDataItemOutcomeResultKind.Failed)
                    items.RemoveAll(x => x.Status != TrnDataOutcomeStatus.Error);
                else if (settings.ResultKind == TrnDataItemOutcomeResultKind.Successful)
                    items.RemoveAll(x => x.Status != TrnDataOutcomeStatus.Success);
                else if (settings.ResultKind == TrnDataItemOutcomeResultKind.Nothing)
                    items.Clear();
            }

            var outcome = new TrnDataOutcome<List<TrnDataItemOutcome<T>>>(items, itemsCount, 0, true, outcomeStatus);
            return outcome;
        }

        private Dictionary<string, PluginCommunicationParameters> _DictPluginParameters;
        private Dictionary<string, InternalHesPluginV1> _DictInternalHesPlugin;

        protected void InitializePluginParametersDictionary()
        {
            _DictPluginParameters = new Dictionary<string, PluginCommunicationParameters>();
        }

        protected void InitializeInternalHesPluginDictionary()
        {
            _DictInternalHesPlugin = new Dictionary<string, InternalHesPluginV1>();
        }

        protected PluginCommunicationParameters GetPluginCommunicationParameters(string companyId, string erpCode)
        {
            if (companyId.IsNullOrEmpty() || erpCode.IsNullOrEmpty())
                return null;

            if (_DictPluginParameters == null)
                InitializePluginParametersDictionary();

            string key = companyId + erpCode;

            if (_DictPluginParameters.ContainsKey(key))
                return _DictPluginParameters[key];
            else
            {
                var pluginParameters = LoadPluginCommunicationParameters(companyId, erpCode);
                if (pluginParameters != null)
                    _DictPluginParameters.Add(key, pluginParameters);

                return pluginParameters;
            }
        }

        protected void CleanPluginCommunicationParametersContextCache()
        {
            InitializePluginParametersDictionary();
        }

        protected PluginCommunicationParameters LoadPluginCommunicationParameters(string companyId, string erpCode)
        {
            string apiUrlParam;
            string eipModeParam;

            switch (erpCode)
            {
                case MdmErpCode.TerranovaReadings:
                    apiUrlParam = MdmSwSettingConstants.ParamCodeForTerranovaReadingsApiUrl;
                    eipModeParam = MdmSwSettingConstants.ParamCodeForTerranovaReadingsEipMode;
                    break;

                case MdmErpCode.TerranovaWorkForce:
                    apiUrlParam = MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl;
                    eipModeParam = MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceEipMode;
                    break;

                default:
                    throw new TrnNotSupportedException($"Unable to load plugin communication parameters: unknown erp code {erpCode}");
            }

            var swSettings = UnitOfWork.Framework.SearchForCompanySwSettingBaseInfo(companyId, new TrnStringArrayFilter(apiUrlParam, eipModeParam));

            var parameters = new PluginCommunicationParameters()
            {
                ApiUrl = swSettings?.SingleOrDefault(x => x.Key == apiUrlParam)?.Value,
                EIPMode = swSettings?.SingleOrDefault(x => x.Key == eipModeParam)?.Value
            };

            return parameters;
        }

        protected InternalHesPluginV1 GetInternalHesPlugin(string hesPluginId, string companyId)
        {
            if (hesPluginId.IsNullOrEmpty() && companyId.IsNullOrEmpty())
                return null;

            if (_DictInternalHesPlugin == null)
                InitializeInternalHesPluginDictionary();

            if (!hesPluginId.IsNullOrEmpty() && _DictInternalHesPlugin.ContainsKey(hesPluginId))
                return _DictInternalHesPlugin[hesPluginId];
            else
            {
                var plugin = UnitOfWork.Masterfiles.LoadHesPluginOrCompanyDefault(hesPluginId, companyId);
                if (plugin != null && !plugin.Id.IsNullOrEmpty() && !_DictInternalHesPlugin.ContainsKey(plugin.Id))
                    _DictInternalHesPlugin.Add(plugin.Id, new InternalHesPluginV1().Acquire(plugin));

                return plugin;
            }
        }

        protected void CleanInternalHesPluginContextCache()
        {
            InitializeInternalHesPluginDictionary();
        }
    }
}