using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service : MdmV1Service<IMdmUnitOfWork>, IWorkOrderV1Service
    {
        private readonly IWorkOrderV1Repository _repoWorkOrders;
        private readonly IWorkOrderLogV1Repository _repoWorkOrderLog;
        private readonly ICommandV1Repository _repoCommands;
        private readonly IMassiveWorkOrderV1Repository _repoMassiveWorkOrders;
        private readonly IReadingRawDataV1Repository _repoReadingsRawData;
        private readonly IReadingV1Repository _repoReadings;
        private readonly ILoadProfileV1Repository _repoLoadProfiles;
        private readonly ITammMobileWorkOrderV1Repository _tammMobileRepository;
        private readonly IQuarterHourLoadProfileV1MdmMRepository _repoMdmMMeasures;
        private readonly ICompanySettingV1Repository _repoCompanySettings;
        private readonly IWarehouseMeterV1Repository _repoWarehouseMeters;
        private readonly ISupplyPointMeterV1Repository _repoSupplyPointMeters;
        private readonly ISupplyPointV1Repository _repoSupplyPoints;
        private readonly ICompanyV1Repository _repoCompanies;
        private readonly IEnelTwoBeatCommandV1Repository _repoEnelTwoBeatXml;
        private readonly IStandardHesIntegrationCommandV1Repository _repoStandardHesIntegrationXml;
        private readonly IHesPluginV1Repository _repoPlugins;
        private readonly ICommandRawDataV1Repository _repoCommandsRawData;
        private readonly IDeviceFirmwareV1Repository _repoDeviceFirmware;
        private readonly ISwModuleActivationInfoV1Repository _repoSwModulesActivationInfo;
        private readonly IWorkForceOrdersV1Repository _repoWorkForceOrders;
        private readonly ISwSettingV1Repository _repoSwSettings;
        private readonly IEnelTwoBeatSecurityMaterialV1Repository _repoEnelTwoBeatSecurity;

        public WorkOrderV1Service(IWorkOrderV1Repository repoWorkOrders, IWorkOrderLogV1Repository repoWorkOrderLog, ICommandV1Repository repoCommands, IMassiveWorkOrderV1Repository repoMassiveWorkOrders, IReadingRawDataV1Repository repoReadingsRawData, IReadingV1Repository repoReadings, ILoadProfileV1Repository repoLoadProfiles, ITammMobileWorkOrderV1Repository tammMobileRepository, IQuarterHourLoadProfileV1MdmMRepository repoMdmMMeasures, ICompanySettingV1Repository repoCompanySettings, IWarehouseMeterV1Repository repoWarehouseMeters, ISupplyPointMeterV1Repository repoSupplyPointMeters, ISupplyPointV1Repository repoSupplyPoints, ICompanyV1Repository repoCompanies, IEnelTwoBeatCommandV1Repository repoEnelTwoBeatXml, IHesPluginV1Repository repoPlugins, ICommandRawDataV1Repository repoCommandsRawData, IDeviceFirmwareV1Repository repoDeviceFirmware, ISwModuleActivationInfoV1Repository repoSwModulesActivationInfo, IWorkForceOrdersV1Repository repoWorkForceOrders, ISwSettingV1Repository repoSwSettings, IEnelTwoBeatSecurityMaterialV1Repository repoEnelTwoBeatSecurity, IStandardHesIntegrationCommandV1Repository repoStandardHesIntegrationXml)
        {
            _repoWorkOrders = repoWorkOrders;
            _repoWorkOrderLog = repoWorkOrderLog;
            _repoCommands = repoCommands;
            _repoMassiveWorkOrders = repoMassiveWorkOrders;
            _repoReadingsRawData = repoReadingsRawData;
            _repoReadings = repoReadings;
            _repoLoadProfiles = repoLoadProfiles;
            _repoMdmMMeasures = repoMdmMMeasures;
            _tammMobileRepository = tammMobileRepository;
            _repoCompanySettings = repoCompanySettings;
            _repoWarehouseMeters = repoWarehouseMeters;
            _repoSupplyPointMeters = repoSupplyPointMeters;
            _repoSupplyPoints = repoSupplyPoints;
            _repoCompanies = repoCompanies;
            _repoEnelTwoBeatXml = repoEnelTwoBeatXml;
            _repoPlugins = repoPlugins;
            _repoCommandsRawData = repoCommandsRawData;
            _repoDeviceFirmware = repoDeviceFirmware;
            _repoSwModulesActivationInfo = repoSwModulesActivationInfo;
            _repoWorkForceOrders = repoWorkForceOrders;
            _repoSwSettings = repoSwSettings;
            _repoEnelTwoBeatSecurity = repoEnelTwoBeatSecurity;
            _repoStandardHesIntegrationXml = repoStandardHesIntegrationXml;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoWorkOrders.UnitOfWork = UnitOfWork;
            _repoWorkOrderLog.UnitOfWork = UnitOfWork;
            _repoCommands.UnitOfWork = UnitOfWork;
            _repoMassiveWorkOrders.UnitOfWork = UnitOfWork;
            _repoReadingsRawData.UnitOfWork = UnitOfWork;
            _repoReadings.UnitOfWork = UnitOfWork;
            _repoLoadProfiles.UnitOfWork = UnitOfWork;
            _repoMdmMMeasures.UnitOfWork = UnitOfWork;
            _tammMobileRepository.UnitOfWork = UnitOfWork;
            _repoCompanySettings.UnitOfWork = UnitOfWork;
            _repoWarehouseMeters.UnitOfWork = UnitOfWork;
            _repoSupplyPointMeters.UnitOfWork = UnitOfWork;
            _repoSupplyPoints.UnitOfWork = UnitOfWork;
            _repoCompanies.UnitOfWork = UnitOfWork;
            _repoEnelTwoBeatXml.UnitOfWork = UnitOfWork;
            _repoPlugins.UnitOfWork = UnitOfWork;
            _repoCommandsRawData.UnitOfWork = UnitOfWork;
            _repoDeviceFirmware.UnitOfWork = UnitOfWork;
            _repoSwModulesActivationInfo.UnitOfWork = UnitOfWork;
            _repoWorkForceOrders.UnitOfWork = UnitOfWork;
            _repoSwSettings.UnitOfWork = UnitOfWork;
            _repoEnelTwoBeatSecurity.UnitOfWork = UnitOfWork;
            _repoStandardHesIntegrationXml.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                InternalWorkOrderV1 iwo = Load(id);
                var wo = iwo.ToWorkOrderV1(UnitOfWork.Context);
                var dto = wo.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadForWebApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                InternalWorkOrderV1 iwo = Load(id);
                var wo = iwo.ToWebWorkOrderV1(UnitOfWork.Context);
                TrnDto dto = wo.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadForExtendedWebApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                InternalWorkOrderV1 iwo = LoadForExtended(id);

                var companyIdWithCommandContentEnabled = SearchCompanyIdWithCommandContentEnabled();
                bool allowWorkForceOrderContentToWebApi = AllowCommandRawContentToWebApi(iwo.Company.Id, companyIdWithCommandContentEnabled);

                var wo = iwo.ToWebWorkOrderExtendedV1(allowWorkForceOrderContentToWebApi, UnitOfWork.Context);

                TrnDto dto = wo.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalWorkOrderV1 Load(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                InternalWorkOrderV1 item = _repoWorkOrders.LoadForExtended(id);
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

        private InternalWorkOrderV1 LoadForExtended(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                InternalWorkOrderV1 item = _repoWorkOrders.LoadForExtended(id);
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

        public TrnDataOutcome<TrnDto> LoadMassiveForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                InternalMassiveWorkOrderExtendedV1 imwo = LoadMassive(id);
                var mwo = imwo.ToMassiveWorkOderV1(UnitOfWork.Context);
                TrnDto dto = mwo.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private InternalMassiveWorkOrderExtendedV1 LoadMassive(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                InternalMassiveWorkOrderExtendedV1 item = _repoMassiveWorkOrders.LoadForExtended(id);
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

        public TrnDataOutcome<TrnDtoCollection> SearchForWebApi(WorkOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<InternalWorkOrderV1> iwo = SearchForWeb(filters, settings);

                var items = iwo.ToWebWorkOderV1(UnitOfWork.Context);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(ITrnConstraints constraints, WorkOrderV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<WebWorkOrderReportV1> items = SearchForReport(filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public IEnumerable<WebWorkOrderReportV1> SearchForReport(WorkOrderV1Filters filters, TrnReportSettingsV1 settings)
        {
            IEnumerable<InternalWorkOrderV1> iwo = SearchForWeb(filters, settings);

            var items = iwo.ToWebWorkOrderReportV1(UnitOfWork.Context);

            return items;
        }

        public TrnDtoCollection SearchForReport(ITrnConstraints constraints, MassiveWorkOrderV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<MassiveWorkOrderV1> items = SearchForReport(filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public IEnumerable<MassiveWorkOrderV1> SearchForReport(MassiveWorkOrderV1Filters filters, TrnReportSettingsV1 settings)
        {
            IEnumerable<InternalMassiveWorkOrderExtendedV1> imwo = SearchMassive(filters, settings);

            var items = imwo.ToMassiveWorkOderV1(UnitOfWork.Context);

            return items;
        }

        public List<InternalWorkOrderV1> SearchForExtended(WorkOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                var items = _repoWorkOrders.SearchForExtended(filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<InternalWorkOrderV1> SearchForWeb(WorkOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                var items = _repoWorkOrders.SearchForWeb(filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchMassiveForApi(MassiveWorkOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<InternalMassiveWorkOrderExtendedV1> imwo = SearchMassive(filters, settings);

                var items = imwo.ToMassiveWorkOderV1(UnitOfWork.Context);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalMassiveWorkOrderExtendedV1> SearchMassive(MassiveWorkOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                var items = _repoMassiveWorkOrders.SearchForExtended(filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchCommandContensForWebApi(string workOrderId, CommandV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<CommandContentV1> items = SearchCommandContens(workOrderId, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<CommandContentV1> SearchCommandContens(string workOrderId, CommandV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (workOrderId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                var iwo = _repoWorkOrders.Load(workOrderId);

                if (iwo == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(workOrderId));

                ValidateSearchFilters(filters);

                var existingCommands = _repoCommands.SearchForCommandInfo(new CommandV1Constraints() { WorkOrderId = workOrderId }, new CommandV1Filters(), settings);

                var hesPlugin = GetHesPluginForWorkOrder(iwo.Code, iwo.Company.Id, iwo.DeviceSerialNumber);

                var expectedCommands = BuildAllExpectedCommands(iwo, existingCommands, hesPlugin);

                List<CommandContentV1> commands = new List<CommandContentV1>();

                if (expectedCommands?.Count() > 0)
                {
                    if (filters.Code.IsApplicable())
                        expectedCommands = expectedCommands.Where(x => x.Code == filters.Code.Value).ToList();

                    if (filters.Status.IsApplicable())
                        expectedCommands = expectedCommands.Where(x => filters.Status.Value.Contains(x.Status)).ToList();

                    if (filters.HesTicket.IsApplicable())
                        expectedCommands = expectedCommands.Where(x => x.HesTicket?.ToString() == filters.HesTicket.Value).ToList();

                    expectedCommands.ForEach(x =>
                    {
                        var commandContent = new CommandContentV1 { Code = x.Code, Raw = x.Content };
                        commands.Add(commandContent);
                    });
                }

                return commands;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForAutomaticMassiveWorkOrderStatisticsForApi(string companyId, DateTime dateSearch, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                UnitOfWork.Context.User.ThrowIfCompanyIdIsNotAvailable(companyId);

                var internalStatistics = SearchForAutomaticMassiveWorkOrderStatistics(companyId, dateSearch, settings.MaxItems);

                var statistics = internalStatistics.ToStatisticsMassiveWorkOderV1();

                TrnDtoCollection dto = statistics.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalStatisticsMassiveWorkOrderV1> SearchForAutomaticMassiveWorkOrderStatistics(string companyId, DateTime dateSearch, int maxItems)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                var statistics = new List<InternalStatisticsMassiveWorkOrderV1>();

                var conf = _repoMassiveWorkOrders.GetCompanyAutomaticMassiveWorkOrderConfigurations(companyId);

                if (conf.CreationStartDayFromTheEndOfTheMonth != null)
                {
                    var startDay = new DateTime(dateSearch.Year, dateSearch.Month, 1).AddMonths(1)
                                  .AddDays((1 + conf.CreationStartDayFromTheEndOfTheMonth.Value) * -1);

                    if (dateSearch.Day < startDay.Day)
                    {
                        dateSearch = dateSearch.AddMonths(-1);
                    }
                }

                foreach (OperationSign operation in Enum.GetValues(typeof(OperationSign)))
                {
                    List<InternalStatisticsMassiveWorkOrderV1> currentStatistics =
                        _repoMassiveWorkOrders.GetStatisticsForAutomaticMassiveWorkOrder(companyId, dateSearch, operation, maxItems).ToList();

                    statistics.AddRange(currentStatistics);
                }

                return statistics;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<IEnumerable<byte>> CreateForWfmForApi(WfmWorkOrderRequestV1 request)
        {
            try
            {
                IEnumerable<byte> workForceData = CreateForWfm(request);

                return workForceData.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private IEnumerable<byte> CreateForWfm(WfmWorkOrderRequestV1 request)
        {
            try
            {
                byte[] workForceData = CreateWorkForceData(request);

                return workForceData;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<WorkOrderV1> EnqueueForExternalApi(WorkOrderRequestV1 request, bool mustImmediatelyProcess)
        {
            try
            {
                var company = ValidateAndLoadCompanyFromExternalRequest(request);

                ValidateExternalRequest(request, company.Id);

                TrnDataOutcome<WorkOrderV1> item = null;

                item = EnqueueForApi(company, request, null, null, mustImmediatelyProcess);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<WebWorkOrderV1> EnqueueForWebApi(WebWorkOrderRequestV1 request, bool mustImmediatelyProcess)
        {
            try
            {
                var company = ValidateAndLoadCompanyFromWebRequest(request);

                ValidateWebRequest(request, company.Id);

                TrnDataOutcome<WebWorkOrderV1> item = null;

                item = EnqueueForWebApi(company, request, request.SupplyPointId, request.DeviceId, mustImmediatelyProcess);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private InternalWorkOrderV1 Enqueue(CompanyV1 company, WorkOrderRequestV1 request, string supplyPointId, string deviceId, bool mustImmediatelyProcess)
        {
            InternalWorkOrderV1 iwo = RetrieveExistingIfNeeded(company, request);

            if (iwo == null)
            {
                var flow = GetFlow(company.Id, request.ExecutionMode.Value, request.ErpCode);

                if (request.ExecutionMode.Value == MdmWorkOrderExecutionMode.Remote)
                    iwo = EnqueueRemoteWorkOrder(company, request, null, supplyPointId, deviceId, mustImmediatelyProcess, flow);
                else
                    iwo = EnqueueWorkForceWorkOrder(company, request, null, supplyPointId, deviceId, flow);
            }

            return iwo;
        }

        private TrnDataOutcome<WorkOrderV1> EnqueueForApi(CompanyV1 company, WorkOrderRequestV1 request, string supplyPointId, string deviceId, bool mustImmediatelyProcess)
        {
            InternalWorkOrderV1 iwo = Enqueue(company, request, supplyPointId, deviceId, mustImmediatelyProcess);

            var item = iwo.ToWorkOrderV1(UnitOfWork.Context);

            return item.AsCompleted();
        }

        private TrnDataOutcome<WebWorkOrderV1> EnqueueForWebApi(CompanyV1 company, WorkOrderRequestV1 request, string supplyPointId, string deviceId, bool mustImmediatelyProcess)
        {
            InternalWorkOrderV1 iwo = Enqueue(company, request, supplyPointId, deviceId, mustImmediatelyProcess);

            var item = iwo.ToWebWorkOrderV1(UnitOfWork.Context);

            return item.AsCompleted();
        }

        private InternalWorkOrderV1 RetrieveExistingIfNeeded(CompanyV1 company, WorkOrderRequestV1 request)
        {
            InternalWorkOrderV1 iwo = null;

            try
            {
                if (request.CreationStrategy.HasValue && request.CreationStrategy.Value == MdmWorkOrderCreationStrategy.RetrieveExistingIfAlreadyCreated && !request.ErpCode.IsNullOrWhiteSpace() && !request.RequestId.IsNullOrWhiteSpace())
                {
                    var filters = new InternalWorkOrderV1Filters()
                    {
                        Code = new TrnStringArrayFilter(request.Code),
                        ErpCode = new TrnStringArrayFilter(request.ErpCode),
                        RequestId = new TrnStringArrayFilter(request.RequestId),
                        ExecutionMode = new TrnEnumArrayFilter<MdmWorkOrderExecutionMode>(request.ExecutionMode.Value),
                        CompanyId = new TrnStringArrayFilter(company.Id),
                        Status = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.New, MdmWorkOrderStatus.InProgress),
                    };
                    var iwoItems = _repoWorkOrders.Search(filters, new TrnSearchSettingsV1() { MaxItems = 2 });

                    if (iwoItems != null && iwoItems.Count() == 1)
                    {
                        iwo = iwoItems.First();
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                iwo = null;
            }

            return iwo;
        }

        public TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderReducedV1>>> EnqueueForMassiveAutomaticTammOperation(WebMassiveWorkOrderRequestV1 massiveRequest, AutomaticMassiveWorkOrderElectricSettingsV1Extended automaticMassiveWorkOrderElectricSetting)
        {
            try
            {
                massiveRequest.ErpCode = MdmErpCode.Tamm;

                var company = ValidateAndLoadCompanyFromWebMassiveRequest(massiveRequest, false);

                ValidateWebMassiveRequest(massiveRequest, company.Id);

                bool isRetiErpMode = UnitOfWork.Framework.IsRetiErpMode(company.Id);

                var flow = isRetiErpMode ? MdmWorkOrderFlow.Reti : MdmWorkOrderFlow.Standard;

                var outcome = EnqueueForMassiveApi(company, massiveRequest, flow, automaticMassiveWorkOrderElectricSetting);
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderReducedV1>>> EnqueueForMassiveExternalApi(MassiveWorkOrderRequestV1 massiveRequest)
        {
            try
            {
                var company = ValidateAndLoadCompanyFromExternalMassiveRequest(massiveRequest);

                ValidateExternalMassiveRequest(massiveRequest, company.Id);

                var flow = GetFlow(company.Id, massiveRequest.ExecutionMode.Value, massiveRequest.ErpCode);

                var outcome = EnqueueForMassiveApi(company, massiveRequest, flow, null);
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderReducedV1>>> EnqueueForMassiveWebApi(WebMassiveWorkOrderRequestV1 massiveRequest)
        {
            try
            {
                var company = ValidateAndLoadCompanyFromWebMassiveRequest(massiveRequest);

                ValidateWebMassiveRequest(massiveRequest, company.Id);

                var flow = GetFlow(company.Id, massiveRequest.ExecutionMode.Value, massiveRequest.ErpCode);

                var outcome = EnqueueForMassiveApi(company, massiveRequest, flow, null);
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderReducedV1>>> EnqueueForMassiveApi(CompanyV1 company, MassiveWorkOrderRequestV1 massiveRequest, MdmWorkOrderFlow flow, AutomaticMassiveWorkOrderElectricSettingsV1Extended automaticMassiveWorkOrderElectricSetting)
        {
            var imwo = RetrieveExistingIfNeeded(company, massiveRequest);

            if (imwo == null)
            {
                imwo = InitializeNewMassiveWorkOrder(company, massiveRequest, automaticMassiveWorkOrderElectricSetting);

                imwo = _repoMassiveWorkOrders.Create(imwo);
            }

            List<TrnDataItemOutcome<WorkOrderReducedV1>> items = new List<TrnDataItemOutcome<WorkOrderReducedV1>>();

            List<WorkOrderRequestV1> requestItems = massiveRequest;

            bool isRemoteExecutionMode = massiveRequest.ExecutionMode.Value == MdmWorkOrderExecutionMode.Remote;

            foreach (var request in requestItems)
            {
                TrnDataItemOutcome<WorkOrderReducedV1> itemOutcome = null;

                try
                {
                    WorkOrderRequestMainInfoV1 requestMainInfo = request;

                    ValidateMassiveRequestMainInfo(requestMainInfo, request.Code);

                    InternalWorkOrderV1 iwo = null;

                    if (isRemoteExecutionMode)
                        iwo = EnqueueRemoteWorkOrder(company, request, imwo.Id, null, null, false, flow);
                    else
                        iwo = EnqueueWorkForceWorkOrder(company, request, imwo.Id, null, null, flow);

                    WorkOrderReducedV1 woReduced = iwo.ToWorkOrderReducedV1(UnitOfWork.Context);

                    itemOutcome = woReduced.AsSuccess(request.RequestId);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    itemOutcome = ex.AsError<WorkOrderReducedV1>(request.RequestId);
                }

                items.Add(itemOutcome);
            }

            var outcome = items.AsCompleted();
            return outcome;
        }

        public void ValidateSearchConstraints(TrnConstraints constraints)
        {
            //nothing to do here
        }

        public void ValidateSearchFilters(WorkOrderV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.RequestId?.Validate(TrnFilterMode.Equal);
            filters.MassiveWorkOrderId?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Null, TrnFilterMode.NotNull }, TrnFilterMode.Equal);
            filters.ExternalId?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            //filters.ExternalCode?.Validate(TrnFilterMode.Equal);

            filters.DeviceSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.DeviceBrand?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceModel?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceHesProtocolCode?.Validate(TrnFilterMode.Equal);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.Service?.Validate(TrnFilterMode.Equal);

            filters.StartDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            //filters.ExternalReference?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            //filters.EndDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);

            filters.Status?.Validate(TrnFilterMode.Equal);
            filters.ErpCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);
            filters.RequestMacroPhaseStatus?.Validate(TrnFilterMode.Equal);
            filters.ExecutionMacroPhaseStatus?.Validate(TrnFilterMode.Equal);
            filters.CommunicationMacroPhaseStatus?.Validate(TrnFilterMode.Equal);
            filters.DueDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.Code?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);

            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
        }

        public void ValidateSearchFilters(MassiveWorkOrderV1Filters filters)
        {
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.Id?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.ExternalId?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.LinkedId?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.Service?.Validate(TrnFilterMode.Equal);
            filters.ExecutionMode?.Validate(TrnFilterMode.Equal);
            filters.Code?.Validate(TrnFilterMode.Equal);
            filters.OperatorDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.StartDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.EndDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.EndedWorkOrdersPercentage?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Equal }, TrnFilterMode.Equal);
            filters.CompletedWorkOrdersPercentage?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Equal }, TrnFilterMode.Equal);
            filters.FailedWorkOrdersPercentage?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Equal }, TrnFilterMode.Equal);
            filters.WorkOrderDeviceSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.WorkOrderSupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.WorkOrderRequestId?.Validate(TrnFilterMode.Equal);
            filters.WorkOrderExternalId?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.WorkOrderExternalActivityCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
        }

        public void ValidateSearchFilters(CommandV1Filters filters)
        {
            filters.HesTicket?.Validate(TrnFilterMode.Equal);
            filters.Status?.Validate(TrnFilterMode.Equal);
            filters.Code?.Validate(TrnFilterMode.Equal);
        }

        public InternalWorkOrderV1 Update(WorkOrderActionRequestV1 actionRequest, MdmWebApiInterface webApiInterface)
        {
            try
            {
                ValidateActionRequestBase(actionRequest);

                InternalWorkOrderV1 iwo = _repoWorkOrders.Load(actionRequest.Id);

                if (iwo == null || iwo.Id.IsNullOrWhiteSpace())
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(actionRequest.Id));

                ValidateActionRequestContent(iwo, actionRequest, webApiInterface);

                switch (actionRequest.Action.Value)
                {
                    case MdmWorkOrderActionKind.Finalize:

                        iwo = FinalizeWorkOrder(iwo, actionRequest);

                        break;

                    case MdmWorkOrderActionKind.UpdateStatus:

                        iwo = UpdateWorkOrderStatus(iwo, actionRequest);

                        break;

                    default:
                        throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Action.ToKvp(actionRequest.Action));
                }

                return iwo;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<WorkOrderV1> UpdateForExternalApi(WorkOrderActionRequestV1 actionRequest)
        {
            try
            {
                var iwo = Update(actionRequest, MdmWebApiInterface.Erp);
                var wo = iwo.ToWorkOrderV1(UnitOfWork.Context);
                var outcome = wo.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<WebWorkOrderV1> UpdateForWebApi(WorkOrderActionRequestV1 actionRequest)
        {
            try
            {
                var iwo = Update(actionRequest, MdmWebApiInterface.Web);
                var wo = iwo.ToWebWorkOrderV1(UnitOfWork.Context);
                var outcome = wo.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private string GetCompanyIdByUnplannedWorkOrderCompanyInfo(string companyIdOrExternalCode, bool isCompanyExternalCode, MdmHesPluginKind hesPlugin)
        {
            try
            {
                string companyId = !isCompanyExternalCode ? companyIdOrExternalCode : null;

                if (isCompanyExternalCode && !companyIdOrExternalCode.IsNullOrEmpty())
                {
                    companyId = UnitOfWork.Framework.GetCompanyIdFromExternalId(companyIdOrExternalCode);

                    if (companyId.IsNullOrEmpty())
                    {
                        var companies = UnitOfWork.Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1());
                        if (!companies.IsNullOrEmpty())
                        {
                            foreach (var company in companies)
                            {
                                var cmdSettings = UnitOfWork.Framework.LoadDefaultCommandSettings(company.Id);
                                if (cmdSettings != null && cmdSettings.CompanyCode == companyIdOrExternalCode)
                                {
                                    companyId = companyIdOrExternalCode;
                                    break;
                                }
                            };
                        }
                    }
                }

                if (companyId.IsNullOrEmpty())
                {
                    var plugins = _repoPlugins.Search(new InternalHesPluginV1Filters() { Kind = new TrnEnumArrayFilter<MdmHesPluginKind>(hesPlugin) });
                    if (plugins != null && plugins.Count == 1)
                    {
                        companyId = plugins.First().CompanyId;
                    }
                }

                return companyId;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool EnqueueHesUnplannedWorkOrderResponse(string companyIdOrExternalCode, bool isCompanyExternalCode, MdmHesPluginKind hesPlugin, WorkOrderResponseV1 response)
        {
            try
            {
                string companyId = GetCompanyIdByUnplannedWorkOrderCompanyInfo(companyIdOrExternalCode, isCompanyExternalCode, hesPlugin);

                if (companyId.IsNullOrEmpty())
                {
                    string companyIdKind = isCompanyExternalCode ? "code" : "id";
                    string message = $"Unable to enqueue response for unplanned order request. HES: {hesPlugin} , Company {companyIdKind}: {companyIdOrExternalCode}, Response info: {response.TrySerializeAsJson(UnitOfWork.Context)}, Error: company not found";

                    throw new InvalidOperationException(message);
                }

                var enabledModule = UnitOfWork.Framework.SearchForEnabledModuleCodes(companyId, HesUnplannedWorkOrderModuleCodes);

                if (enabledModule.IsNullOrEmpty())
                {
                    string companyIdKind = isCompanyExternalCode ? "code" : "id";
                    string messageForLog = $"Unable to enqueue response for unplanned order request. HES: {hesPlugin} , Company {companyIdKind}: {companyIdOrExternalCode}, Response info: {response.TrySerializeAsJson(UnitOfWork.Context)}, Error: : absence of module";

                    UnitOfWork.Logger.WriteError(messageForLog);

                    UnitOfWork.Framework.ThrowForAbsenceOfModule();
                }

                bool result = CreateHesUnplannedWorkOrderResponse(companyId, hesPlugin, response);
                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private bool CreateHesUnplannedWorkOrderResponse(string companyId, MdmHesPluginKind hesPlugin, WorkOrderResponseV1 response)
        {
            try
            {
                bool result = _repoWorkOrders.CreateUnplannedOrderResponseAction(companyId, hesPlugin, response);
                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool EnqueueHesUnplannedWorkOrder(UnplannedWorkOrderRequestV1 request)
        {
            try
            {
                ValidateUnplannedRequest(request);

                string companyId = GetCompanyIdByUnplannedWorkOrderCompanyInfo(request.ExternalCompanyCode, true, request.HesPlugin);

                CompanyV1 company = null;

                try
                {
                    company = UnitOfWork.Framework.LoadCompany(companyId);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                }

                if (company == null)
                {
                    string message = $"Unable to enqueue unplanned order request. HES: {request.HesPlugin} , Company code: {request.ExternalCompanyCode}, Request content: {request.RequestContent.TrySerializeAsJson(UnitOfWork.Context)}, Error: company not found";

                    throw new InvalidOperationException(message);
                }

                CheckModulesForHesUnplannedWorkOrderRequest(company.Id, request);

                MdmWorkOrderFlow flow = UnitOfWork.Framework.IsRetiErpMode(company.Id) ? MdmWorkOrderFlow.Reti : MdmWorkOrderFlow.Standard;

                var unplannedWorkOrder = new InternalWorkOrderV1()
                {
                    Code = request.Code,
                    Company = company,
                    ExternalCompanyCode = company.ExternalId,
                    ExternalId = request.ExternalId,
                    RequestId = request.RequestId,
                    Service = request.Service,
                    Status = MdmWorkOrderStatus.New,
                    RequestStatus = MdmWorkOrderMacroPhaseStatus.Disabled,
                    ExecutionStatus = MdmWorkOrderMacroPhaseStatus.Disabled,
                    CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Disabled,
                    Flow = flow,
                    SupplyPointCode = request.SupplyPointCode,
                    DeviceSerialNumber = request.RemovedDeviceSerialNumber.IfNullOrEmpty(() => request.DeviceSerialNumber),
                    ErpCode = MdmWorkOrderSoftwareCode.HesGeneric,
                    ExecutionMode = request.ExecutionMode.Value,
                    ExternalContent = new WorkOrderExternalContentV1() { UnplannedRequest = request },
                    CreationDate = DateTime.Now,
                    DueDate = DateTime.Now.AddDays(MdmConstants.TotalDaysForWorkForceOrderDueDateRecalculation),
                    LastEditingDate = DateTime.Now,
                    OperatorDescription = request?.WorkForceExecutionInfo?.OperatorExternalId ?? MdmConstants.DefaultDescriptionForUnknownUnplannedWorkOrderOperator,
                    RequestedStartDate = DateTime.Now,
                    StartDate = DateTime.Now,
                };

                FillWithDefaultDataIfNeeded(unplannedWorkOrder);

                var createdWo = _repoWorkOrders.Create(unplannedWorkOrder);

                var logRequestReceived = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.RequestReceived, null, createdWo.Id, DateTime.Now, null, createdWo.ErpCode, MdmWorkOrderSoftwareCode.Tamm, true, null, createdWo.GetOperatorDescriptionOrDefault());
                SafeCreateLogIfAllowed(logRequestReceived, createdWo);

                return createdWo != null;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void CheckModulesForHesUnplannedWorkOrderRequest(string companyId, UnplannedWorkOrderRequestV1 request)
        {
            var enabledModules = new List<string>();

            Action<string, string> CheckModuleOrThrow = (module, moduleDescription) =>
            {
                if (!enabledModules.Contains(module))
                {
                    string messageForLog = $"Unable to enqueue unplanned order request. HES: {request.HesPlugin} , Company code: {request.ExternalCompanyCode}, Request content: {request.RequestContent.TrySerializeAsJson(UnitOfWork.Context)}, Error: absence of {moduleDescription} module";

                    UnitOfWork.Logger.WriteError(messageForLog);

                    UnitOfWork.Framework.ThrowForAbsenceOfModule(moduleDescription);
                }
            };

            string moduleCodeFor1GMeter = null;
            string moduleCodeFor1GMeterDescription = null;

            string moduleCodeFor2GMeter = null;
            string moduleCodeFor2GMeterDescription = null;

            string moduleCodeForFieldOrder = null;
            string moduleCodeForFieldOrderDescription = null;

            switch (request.HesPlugin)
            {
                case MdmHesPluginKind.Atlantica:
                    {
                        moduleCodeFor1GMeter = MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem;
                        moduleCodeFor1GMeterDescription = "T-ECON060";

                        moduleCodeFor2GMeter = MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem;
                        moduleCodeFor2GMeterDescription = "T-ECON061";

                        moduleCodeForFieldOrder = MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem;
                        moduleCodeForFieldOrderDescription = "T-ECON062";
                    }
                    break;

                case MdmHesPluginKind.Zecca:
                    {
                        moduleCodeFor1GMeter = MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem;
                        moduleCodeFor1GMeterDescription = "T-ECON020";

                        moduleCodeFor2GMeter = MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem;
                        moduleCodeFor2GMeterDescription = "T-ECON021";

                        moduleCodeForFieldOrder = MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem;
                        moduleCodeForFieldOrderDescription = "T-ECON022";
                    }
                    break;

                case MdmHesPluginKind.IBM:
                    {
                        moduleCodeFor1GMeter = MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem;
                        moduleCodeFor1GMeterDescription = "T-ECON050";

                        moduleCodeFor2GMeter = MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem;
                        moduleCodeFor2GMeterDescription = "T-ECON051";

                        moduleCodeForFieldOrder = MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem;
                        moduleCodeForFieldOrderDescription = "T-ECON054";
                    }
                    break;
            }

            var modulesToSearch = new List<string>()
            {
                moduleCodeFor1GMeter,
                moduleCodeFor2GMeter,
                moduleCodeForFieldOrder,
            };

            enabledModules = UnitOfWork.Framework.SearchForEnabledModuleCodes(companyId, modulesToSearch.ToArray());

            CheckModuleOrThrow(moduleCodeForFieldOrder, moduleCodeForFieldOrderDescription);

            string meterCode = null;

            switch (request.Code)
            {
                case MdmWorkOrderCode.EmergencyInstallation:
                case MdmWorkOrderCode.EmergencySubstitution:
                    {
                        meterCode = request.InstalledMeterCode;

                        if (meterCode.IsNullOrEmpty())
                        {
                            meterCode = request.DeviceSerialNumber?.GetEnelDeviceMeterCode(false);
                        }
                    }
                    break;

                case MdmWorkOrderCode.EmergencyRemoval:
                    {
                        meterCode = request.RemovedDeviceSerialNumber.IfNullOrEmpty(()=> request.DeviceSerialNumber)?.GetEnelDeviceMeterCode(false);
                    }
                    break;
            }

            bool check2GModule = meterCode?.IsEnel2GDevice() ?? false;

            string moduleToCheck = null;
            string moduleToCheckDescription = null;

            if (check2GModule)
            {
                moduleToCheck = moduleCodeFor2GMeter;
                moduleToCheckDescription = moduleCodeFor2GMeterDescription;
            }
            else
            {
                moduleToCheck = moduleCodeFor1GMeter;
                moduleToCheckDescription = moduleCodeFor1GMeterDescription;
            }

            CheckModuleOrThrow(moduleToCheck, moduleToCheckDescription);
        }

        public bool UpdateForUndeliverableHesUnplannedWorkOrderResponse(InternalUndeliverableCommandInfoV1 commandInfo)
        {
            try
            {
                string rawOutcome = commandInfo.TrySerializeAsJson(UnitOfWork.Context);

                bool result = _repoWorkOrders.ArchiviateUnplannedOrderResponseAction(commandInfo.Id, rawOutcome);
                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool UpdateForSuccessfulSentHesUnplannedWorkOrderResponse(string responseId, string commandId, CommandRequestContentV1 sentContent, CommandAnswerContentV1 answerForSourceCommand, DateTime answerSentDate)
        {
            try
            {
                string rawContentForAction = sentContent.TrySerializeAsJson(UnitOfWork.Context);
                string rawContentForCommand = answerForSourceCommand.TrySerializeAsJson(UnitOfWork.Context);

                bool result = false;

                result |= _repoWorkOrders.ArchiviateUnplannedOrderResponseAction(responseId, rawContentForAction);

                int count = 0;

                if (!commandId.IsNullOrEmpty())
                    _repoCommands.UpdateAnswerSentInfoToHes(commandId, answerSentDate, rawContentForCommand);

                result |= count > 0;

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private bool AllowCommandRawContentToWebApi(string companyId, List<string> allowedCompanyIdItems)
        {
            return allowedCompanyIdItems != null && allowedCompanyIdItems.Count > 0 && allowedCompanyIdItems.Contains(companyId);
        }

        // Method for Test
        public List<InternalCommandHesV1> SearchForSingleCommandStrategyforTest()
        {
            return SearchForSingleCommandStrategy();
        }

        // Method for Test
        public List<InternalCommandHesV1> SearchForGroupedCommandsStrategyforTest()
        {
            return SearchForGroupedCommandsStrategy();
        }
    }
}