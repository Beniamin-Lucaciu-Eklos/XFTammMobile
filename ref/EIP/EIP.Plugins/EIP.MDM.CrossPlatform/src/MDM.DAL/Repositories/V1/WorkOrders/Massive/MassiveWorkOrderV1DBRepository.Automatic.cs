using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.Tamm.Mappers.Erp.V1.EIP.MDM;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders.Massive
{
    public partial class MassiveWorkOrderV1DbRepository
    {
        public List<InternalMassiveWorkOrderExtendedV1> SearchForAutomaticMassiveWorkOrder(string companyID, string camIdMarker)
        {
            try
            {
                var items = new List<InternalMassiveWorkOrderExtendedV1>();
                var sinfoKey = TrnModelKey.FromId<SINFOKEY>(companyID, UnitOfWork.Encryptor);
                List<M_CAMEx> camExItems = M_CAMDB.SearchForAutomaticMassiveWorkOrder(sinfoKey.IDN, camIdMarker, UnitOfWork);

                foreach (var camEx in camExItems)
                    items.Add(MassiveWorkOrderV1MappingHelper.MapInternalMassiveWorkOrderV1(camEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalStatisticsMassiveWorkOrderV1> GetStatisticsForAutomaticMassiveWorkOrder(string companyId, DateTime dateSearch, OperationSign operationSign, int maxItems)
        {
            try
            {
                var items = new List<InternalStatisticsMassiveWorkOrderV1>();            
                var sinfoKey = TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor);                       

                string camId = $"CAM_{dateSearch.Year}_{dateSearch.Month}_{operationSign.GetDbValue()}";            

                var massiveWorkOrders = SearchForAutomaticMassiveWorkOrder(companyId, camId);

                if (massiveWorkOrders.Count > 0)
                {
                    var massiveWorkOrderIds = massiveWorkOrders.Select(t => t.Id).ToList();

                    var keyMassiveWorkOrders = massiveWorkOrderIds.Select(t => TrnModelKey.FromId<M_CAMKEY>(t, UnitOfWork.Encryptor).KCAM).ToList();

                    List<M_CAM_GraphStatistic> stats = M_CAMDB.GetGraphStatisticForAutomaticMassiveWorkOrder(sinfoKey.IDN, keyMassiveWorkOrders, maxItems, UnitOfWork);

                    foreach (var item in stats)
                    {
                        item.OperationSign = operationSign;
                        item.Campaigns = massiveWorkOrders.Count();
                        items.Add(MassiveWorkOrderV1MappingHelper.MapInternalStatisticsMassiveWorkOrderV1(item, UnitOfWork.Context));
                    }
                }
                
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public AutomaticMassiveWorkOrderElectricSettingsV1Extended GetCompanyAutomaticMassiveWorkOrderConfigurations(string companyId)
        {
            var result = new AutomaticMassiveWorkOrderElectricSettingsV1Extended();

            var confs = GetAutomaticMassiveWorkOrderConfigurations();

            if (confs.ContainsKey(companyId))
            {
                result = confs.Where(el => el.Key == companyId).Select(t => t.Value).FirstOrDefault();
            }

            return result;
        }

        public Dictionary<string, AutomaticMassiveWorkOrderElectricSettingsV1Extended> GetAutomaticMassiveWorkOrderConfigurations()
        {
            var result = new Dictionary<string, AutomaticMassiveWorkOrderElectricSettingsV1Extended>();
            List<M_SCFG> cfgnegConf = M_SCFGDB.Search(string.Empty, new TrnStringArrayFilter(MdmSwSettingConstants.ParamCodeForAutomaticMassiveWorkOrderConfiguration), 1000, UnitOfWork);
            if (cfgnegConf.Count == 0)
            {
                return result;
            }

            List<CFGNEG> cfgnegModule = CFGNEGDB.Search(string.Empty, new TrnStringArrayFilter(MdmSwSettingConstants.ModuleCodeForEnhancedManagementOfMeasurementDataExport), 1000, UnitOfWork);
            List<M_SCFG> cfgnegLP = M_SCFGDB.Search(string.Empty, new TrnStringArrayFilter(MdmSwSettingConstants.ParamCodeForAutomaticMassiveWorkOrderLastProcessing), 1000, UnitOfWork);

            foreach (var item in cfgnegConf)
            {
                var sinfo = new SINFOKEY() { IDN = item.IDN };
                AutomaticMassiveWorkOrderElectricSettingsV1Extended valParam = item.VALPARAM.TryDeserializeJson<AutomaticMassiveWorkOrderElectricSettingsV1Extended>(this.UnitOfWork.Context);
                if (valParam != null)
                {
                    var lastUpdate = cfgnegLP.Where(tt => tt.IDN == item.IDN).FirstOrDefault();
                    var activeModule = cfgnegModule.Where(tt => tt.IDN == item.IDN).FirstOrDefault();
                    valParam.IsEnabled = activeModule?.VALPARAM == "X" && valParam.IsEnabled ? true : false;
                    valParam.LastCheck = lastUpdate?.VALPARAM?.UnpackDateTime() ?? DateTime.MinValue;
                    var enabledModules = UnitOfWork.Framework.SearchForEnabledModuleCodes(sinfo.GetId(UnitOfWork.Encryptor), MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);
                    valParam.IncludeInfoSupplyPointGroup = enabledModules?.Count > 0 ? true : false;
                    result.Add(sinfo.GetId(UnitOfWork.Encryptor), valParam);
                }
            }

            return result;
        }

        public Task<List<SupplyPointMeterByReadingSignDataV1>> GetSupplyPointMeterNotExistingInMassiveWorkOrder_Output_ProductionAsync(string companyId, List<string> massiveWorkOrdersIds,
            DateTime currentDateTime, bool addSupplyPointGroupInfo, int maxItemsPerIteration, CancellationToken cancellationToken)
        {
            ISupplyPointMeterByReadingSign supplyPoints = new SupplyPointMeterByReadingSign();
            var sinfoKey = SINFOKEY.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor);
            var keyMassiveWorkOrders = massiveWorkOrdersIds.Select(t => M_CAMKEY.FromId<M_CAMKEY>(t, UnitOfWork.Encryptor).KCAM).ToList();
            return supplyPoints.GetSupplyPointMeterNotExistingInMassiveWorkOrder_Output_Production_Async(sinfoKey.IDN, keyMassiveWorkOrders, currentDateTime, addSupplyPointGroupInfo, maxItemsPerIteration, UnitOfWork, cancellationToken);
        }

        public Task<List<SupplyPointMeterByReadingSignDataV1>> GetSupplyPointMeterNotExistingInMassiveWorkOrder_Output_ExchangeAsync(string companyId, List<string> massiveWorkOrdersIds,
            DateTime currentDateTime, bool addSupplyPointGroupInfo, int maxItemsPerIteration, CancellationToken cancellationToken)
        {
            ISupplyPointMeterByReadingSign supplyPoints = new SupplyPointMeterByReadingSign();
            var sinfoKey = SINFOKEY.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor);
            var keyMassiveWorkOrders = massiveWorkOrdersIds.Select(t => M_CAMKEY.FromId<M_CAMKEY>(t, UnitOfWork.Encryptor).KCAM).ToList();
            return supplyPoints.GetSupplyPointMeterNotExistingInMassiveWorkOrder_Output_Exchange_Async(sinfoKey.IDN, keyMassiveWorkOrders, currentDateTime, addSupplyPointGroupInfo, maxItemsPerIteration, UnitOfWork, cancellationToken);
        }

        public Task<List<SupplyPointMeterByReadingSignDataV1>> GetSupplyPointMeterNotExistingInMassiveWorkOrder_InputAsync(string companyId,
            List<string> massiveWorkOrdersIds, DateTime currentDateTime, bool addSupplyPointGroupInfo, int maxItemsPerIteration, CancellationToken cancellationToken)
        {
            ISupplyPointMeterByReadingSign supplyPoints = new SupplyPointMeterByReadingSign();
            var sinfoKey = SINFOKEY.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor);
            var keyMassiveWorkOrders = massiveWorkOrdersIds.Select(t => M_CAMKEY.FromId<M_CAMKEY>(t, UnitOfWork.Encryptor).KCAM).ToList();
            return supplyPoints.GetSupplyPointMeterNotExistingInMassiveWorkOrder_InputAsync(sinfoKey.IDN, keyMassiveWorkOrders, currentDateTime, addSupplyPointGroupInfo, maxItemsPerIteration, UnitOfWork, cancellationToken);
        }

        public Task<List<SupplyPointMeterByReadingSignDataV1>> GetSupplyPointMeterWithWorkOrdersFailedFromAutomaticMassiveWorkOrderAsync(string companyId,
            List<string> massiveWorkOrdersIds, DateTime refDate, int maxItemsPerIteration, CancellationToken cancellationToken)
        {
            var sinfoKey = SINFOKEY.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor);
            var keyMassiveWorkOrders = massiveWorkOrdersIds.Select(t => M_CAMKEY.FromId<M_CAMKEY>(t, UnitOfWork.Encryptor).KCAM).ToList();
            return Task.FromResult(M_CAMDB.GetStatisticWorkOrdersForAutomaticMassiveWorkOrder(sinfoKey.IDN, keyMassiveWorkOrders, refDate, maxItemsPerIteration, UnitOfWork)
                .Select(tt => new SupplyPointMeterByReadingSignDataV1()
                {
                    DeviceSerialNumber = tt.CODMSE,
                    SupplyPointCode = tt.CODUTE,
                    SupplyPointGroup = GetSupplyPointGroup(tt.DAT),
                }).ToList());
        }

        private string GetSupplyPointGroup(string dat)
        {
            var request = WorkOrderV1MappingHelper.MapWorkOrderExternalContentV1(dat, UnitOfWork.Context);
            return request.Request.SupplyPointGroup;
        }
    }
}