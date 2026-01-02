using Microsoft.AspNet.SignalR.Hosting;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaWorkForce;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders
{
    public class WorkOrderV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IWorkOrderV1Repository
    {
        public InternalWorkOrderV1 Load(string id)
        {
            try
            {
                M_PROCKEY keyMProc = TrnModelKey.FromId<M_PROCKEY>(id, UnitOfWork.Encryptor);
                M_PROCEx proc = M_PROCDB.Load(keyMProc, UnitOfWork);

                InternalWorkOrderV1 item = null;

                if (proc != null)
                {
                    item = WorkOrderV1MappingHelper.MapWorkOrderV1(proc, UnitOfWork.Context);
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalWorkOrderV1 LoadForExtended(string id)
        {
            try
            {
                M_PROCKEY keyMProc = TrnModelKey.FromId<M_PROCKEY>(id, UnitOfWork.Encryptor);
                M_PROCEx proc = M_PROCDB.LoadForExtended(keyMProc, UnitOfWork);

                InternalWorkOrderV1 item = null;

                if (proc != null)
                {
                    item = WorkOrderV1MappingHelper.MapWorkOrderV1(proc, UnitOfWork.Context);
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private Tuple<TrnModelKeyArrayFilter<SINFOKEY>, TrnStringFilter> BuildIdnAndKCamFilterFromMassiveWorkOrderId(TrnStringFilter massiveWorkOrderId, TrnStringArrayFilter defaultCompanyIdFilter)
        {
            TrnStringFilter filterKCam = null;
            TrnModelKeyArrayFilter<SINFOKEY> filterIdn = new TrnModelKeyArrayFilter<SINFOKEY>(defaultCompanyIdFilter, UnitOfWork.Encryptor);

            if (massiveWorkOrderId.IsApplicable())
            {
                switch (massiveWorkOrderId.Mode)
                {
                    case TrnFilterMode.Null:
                    case TrnFilterMode.NotNull:
                        {
                            filterKCam = new TrnStringFilter { Mode = massiveWorkOrderId.Mode };
                        }
                        break;

                    case TrnFilterMode.Equal:
                        {
                            M_CAMKEY keyM_CAM = TrnModelKey.FromId<M_CAMKEY>(massiveWorkOrderId.Value, UnitOfWork.Encryptor);
                            TrnFilterMode mode = TrnFilterMode.Equal;
                            filterKCam = new TrnStringFilter(keyM_CAM?.KCAM) { Mode = mode };
                            filterIdn = new TrnModelKeyArrayFilter<SINFOKEY>(new SINFOKEY { IDN = keyM_CAM?.IDN }, UnitOfWork.Encryptor);
                        }
                        break;
                }
            }

            return new Tuple<TrnModelKeyArrayFilter<SINFOKEY>, TrnStringFilter>(filterIdn, filterKCam);
        }

        public List<InternalWorkOrderV1> Search(InternalWorkOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new InternalWorkOrderV1Filters();

                List<InternalWorkOrderV1> items = new List<InternalWorkOrderV1>();

                var key = new TrnModelKeyArrayFilter<M_PROCKEY>(filters.Id, UnitOfWork.Encryptor);

                TrnEnumArrayFilter<MdmInternalWorkOrderCode> filterCode = filters.Code.ConvertToInternalWorkOrderCode();

                var idnAndKCamFilters = BuildIdnAndKCamFilterFromMassiveWorkOrderId(filters.MassiveWorkOrderId, filters.CompanyId);

                var filterIdn = idnAndKCamFilters.Item1;
                TrnStringFilter filterKCam = idnAndKCamFilters.Item2;

                List<M_PROCEx> procs = M_PROCDB.Search(key, filters.SupplyPointCode, filters.DeviceSerialNumber, filters.Service, filters.Status, filters.RequestMacroPhaseStatus, filters.ExecutionMacroPhaseStatus, filters.CommunicationMacroPhaseStatus, filters.RequestId, filters.StartDate, filters.DueDate, filters.ExecutionMode, filters.ErpCode, filterCode, filters.ProcessingMarker, filterIdn, filterKCam, settings.MaxItems, UnitOfWork);

                foreach (M_PROCEx proc in procs)
                {
                    items.Add(WorkOrderV1MappingHelper.MapWorkOrderV1(proc, UnitOfWork.Context));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }


        public List<InternalWorkOrderV1> SearchForExtended(WorkOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new WorkOrderV1Filters();

                List<InternalWorkOrderV1> items = new List<InternalWorkOrderV1>();

                var key = new TrnModelKeyArrayFilter<M_PROCKEY>(filters.Id, UnitOfWork.Encryptor);

                TrnEnumArrayFilter<MdmInternalWorkOrderCode> filterCode = filters.Code.ConvertToInternalWorkOrderCode();

                var idnAndKCamFilters = BuildIdnAndKCamFilterFromMassiveWorkOrderId(filters.MassiveWorkOrderId, filters.CompanyId);

                var filterIdn = idnAndKCamFilters.Item1;
                TrnStringFilter filterKCam = idnAndKCamFilters.Item2;

                List<M_PROCEx> procs = M_PROCDB.SearchForExtended(key, filters.SupplyPointCode, filters.DeviceSerialNumber, filters.DeviceBrand, filters.DeviceModel, filters.DeviceHesProtocolCode, filters.Service, filters.Status, filters.RequestMacroPhaseStatus, filters.ExecutionMacroPhaseStatus, filters.CommunicationMacroPhaseStatus, filters.RequestId, filters.ExternalId, filters.StartDate, filters.DueDate, filters.ExecutionMode, filters.ErpCode, filterCode, null, filterIdn, filterKCam, settings.MaxItems, UnitOfWork);

                foreach (M_PROCEx proc in procs)
                {
                    items.Add(WorkOrderV1MappingHelper.MapWorkOrderV1(proc, UnitOfWork.Context));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalWorkOrderV1> SearchForWeb(WorkOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new WorkOrderV1Filters();

                List<InternalWorkOrderV1> items = new List<InternalWorkOrderV1>();

                var key = new TrnModelKeyArrayFilter<M_PROCKEY>(filters.Id, UnitOfWork.Encryptor);

                TrnEnumArrayFilter<MdmInternalWorkOrderCode> filterCode = filters.Code.ConvertToInternalWorkOrderCode();

                var idnAndKCamFilters = BuildIdnAndKCamFilterFromMassiveWorkOrderId(filters.MassiveWorkOrderId, filters.CompanyId);

                var filterIdn = idnAndKCamFilters.Item1;
                TrnStringFilter filterKCam = idnAndKCamFilters.Item2;

                List<M_PROCEx> procs = M_PROCDB.SearchForWeb(key, filters.SupplyPointCode, filters.DeviceSerialNumber, filters.DeviceBrand, filters.DeviceModel, filters.DeviceHesProtocolCode, filters.Service, filters.Status, filters.RequestMacroPhaseStatus, filters.ExecutionMacroPhaseStatus, filters.CommunicationMacroPhaseStatus, filters.RequestId, filters.ExternalId, filters.StartDate, filters.DueDate, filters.ExecutionMode, filters.ErpCode, filterCode, null, filterIdn, filterKCam, settings.MaxItems, UnitOfWork);

                foreach (M_PROCEx proc in procs)
                {
                    items.Add(WorkOrderV1MappingHelper.MapWorkOrderV1(proc, UnitOfWork.Context));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }      

        public InternalWorkOrderV1 Create(InternalWorkOrderV1 dto)
        {
            try
            {
                M_PROC proc = WorkOrderV1MappingHelper.MapWorkOrderV1(dto, UnitOfWork.Context);

                proc = M_PROCDB.Create(proc, UnitOfWork);

                InternalWorkOrderV1 dtoCreated = WorkOrderV1MappingHelper.MapWorkOrderV1(proc, dto.Company.Description, dto.ExternalCompanyCode, UnitOfWork.Context);

                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalWorkOrderV1 UpdateForSupplyPointAndMeter(InternalWorkOrderV1 dto, SupplyPointMeterV1 supplyPointMeter)
        {
            try
            {
                M_PROCKEY keyMProc = TrnModelKey.FromId<M_PROCKEY>(dto.Id, UnitOfWork.Encryptor);

                M_PROC proc = M_PROCDB.Load(keyMProc, UnitOfWork);

                if (supplyPointMeter != null)
                {
                    if (supplyPointMeter.SupplyPoint != null && !supplyPointMeter.SupplyPoint.Id.IsNullOrWhiteSpace())
                    {
                        UTEKEY keyUTE = TrnModelKey.FromId<UTEKEY>(supplyPointMeter.SupplyPoint.Id, UnitOfWork.Encryptor);
                        proc.KUT = keyUTE.KUT;
                    }

                    if (supplyPointMeter.Meter != null && !supplyPointMeter.Meter.Id.IsNullOrWhiteSpace())
                    {
                        MSEKEY keyMSE = TrnModelKey.FromId<MSEKEY>(supplyPointMeter.Meter.Id, UnitOfWork.Encryptor);
                        proc.KSE = keyMSE.KSE;
                    }
                }

                proc = M_PROCDB.Update(proc, UnitOfWork);

                InternalWorkOrderV1 dtoUpdated = Load(dto.Id);
                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalWorkOrderV1 Update(InternalWorkOrderV1 dto)
        {
            try
            {
                M_PROC proc = WorkOrderV1MappingHelper.MapWorkOrderV1(dto, UnitOfWork.Context);

                proc = M_PROCDB.Update(proc, UnitOfWork);

                WorkOrderV1MappingHelper.FillWorkOrderV1(dto, proc, UnitOfWork.Context);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateExternalContent(string id, WorkOrderExternalContentV1 externalContent)
        {
            try
            {
                M_PROCKEY key = TrnModelKey.FromId<M_PROCKEY>(id, UnitOfWork.Encryptor);
                string dat = WorkOrderV1MappingHelper.MapWorkOrderExternalContentV1(externalContent, UnitOfWork.Context);

                var affectedItems = M_PROCDB.UpdateDat(key, dat, DateTime.Now, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateForDueDateWorkForceOrderRecalculationStrategy(string id, MdmWorkOrderStatus status, MdmWorkOrderMacroPhaseStatus executionStatus, MdmWorkOrderMacroPhaseStatus communicationStatus, DateTime dueDate, WorkOrderExternalContentV1 externalContent)
        {
            try
            {
                M_PROCKEY key = TrnModelKey.FromId<M_PROCKEY>(id, UnitOfWork.Encryptor);
                string dat = WorkOrderV1MappingHelper.MapWorkOrderExternalContentV1(externalContent, UnitOfWork.Context);

                var affectedItems = M_PROCDB.UpdateForDueDateWorkForceOrderRecalculationStrategy(key, status, executionStatus, communicationStatus, dueDate, dat, DateTime.Now, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateStatusInfo(string id, MdmWorkOrderStatus status, MdmWorkOrderMacroPhaseStatus requestStatus, MdmWorkOrderMacroPhaseStatus executionStatus, MdmWorkOrderMacroPhaseStatus communicationStatus)
        {
            try
            {
                M_PROCKEY key = TrnModelKey.FromId<M_PROCKEY>(id, UnitOfWork.Encryptor);

                var affectedItems = M_PROCDB.UpdateStatusInfo(key, status, requestStatus, executionStatus, communicationStatus, DateTime.Now, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateForNotificationsOutcomes(List<InternalSentWorkOrderNotificationOutcomeV1> workOrdersNotificationsOutcomes)
        {
            try
            {
                var items = WorkOrderV1MappingHelper.MapSentNotificationOutcomeV1(workOrdersNotificationsOutcomes, UnitOfWork.Context);

                var affectedItems = M_PROCDB.BulkUpdateForSentItemsIfAllowed(items, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateForNotificationOutcome(InternalSentWorkOrderNotificationOutcomeV1 workOrderNotificationOutcome)
        {
            try
            {
                var items = new List<InternalSentWorkOrderNotificationOutcomeV1>
                {
                    workOrderNotificationOutcome
                };

                var affectedItems = UpdateForNotificationsOutcomes(items);

                return affectedItems;
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        /// <summary>
        /// Marks items for processing according to search filters
        /// </summary>
        /// <param name="marker">Processing marker</param>
        /// <param name="filters">Search criteria</param>
        /// <returns>Marked items</returns>
        public List<InternalWorkOrderV1> Mark(string marker, WorkOrderV1Filters filters, IEnumerable<MdmWorkOrderFlow> flowItems, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new WorkOrderV1Filters();

                List<InternalWorkOrderV1> items = new List<InternalWorkOrderV1>();

                TrnEnumArrayFilter<MdmInternalWorkOrderCode> filterCode = filters.Code.ConvertToInternalWorkOrderCode();

                TrnStringFilter filterKcam = null;
                if (filters.MassiveWorkOrderId.IsApplicable())
                {
                    M_CAMKEY keyM_CAM = TrnModelKey.FromId<M_CAMKEY>(filters.MassiveWorkOrderId.Value, UnitOfWork.Encryptor);
                    filterKcam = new TrnStringFilter(keyM_CAM?.KCAM)
                    {
                        Mode = filters.MassiveWorkOrderId.Mode,
                    };
                }

                var flowDbValue = new List<string>();

                if (!flowItems.IsNullOrEmpty())
                {
                    flowItems.Each(x =>
                    {
                        flowDbValue.Add(WorkOrderV1MappingHelper.ToCFLOW(x));
                    });
                }

                List<M_PROCEx> procItems = M_PROCDB.MarkForProcessing(marker, filters.ExecutionMode, filterCode, filters.ErpCode, filters.Status, filters.RequestMacroPhaseStatus, filters.ExecutionMacroPhaseStatus, filters.CommunicationMacroPhaseStatus, filters.StartDate, filters.DueDate, filterKcam, flowDbValue, settings.MaxItems, UnitOfWork);

                foreach (M_PROCEx proc in procItems)
                    items.Add(WorkOrderV1MappingHelper.MapWorkOrderV1(proc, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Marks items for processing according to search filters
        /// </summary>
        /// <param name="marker">Processing marker</param>
        /// <param name="filters">Search criteria</param>
        /// <returns>Marked items</returns>
        public List<InternalWorkOrderV1> MarkWorkOrdersWithoutCommands(string marker, WorkOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<InternalWorkOrderV1> items = new List<InternalWorkOrderV1>();

                List<M_PROCEx> procItems = M_PROCDB.MarkWorkOrdersWithoutProcd(marker, settings.MaxItems, UnitOfWork);

                foreach (M_PROCEx proc in procItems)
                    items.Add(WorkOrderV1MappingHelper.MapWorkOrderV1(proc, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Marks items for processing if they have all commands completed
        /// </summary>
        /// <param name="marker">Processing marker</param>
        /// <returns>Marked items</returns>
        public List<InternalWorkOrderV1> MarkWorkOrdersInProgressHaveAllCommandsCompleted(string marker, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<InternalWorkOrderV1> items = new List<InternalWorkOrderV1>();

                List<M_PROCEx> procItems = M_PROCDB.MarkWorkOrdersInProgressHaveAllCommandsCompleted(marker, settings.MaxItems, UnitOfWork);

                foreach (M_PROCEx proc in procItems)
                    items.Add(WorkOrderV1MappingHelper.MapWorkOrderV1(proc, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Massive update Kut and Kse of work orders. This update mark the rows updated. This update is only applied to work orders with Status New and Request-status New
        /// </summary>
        /// <returns>Number of affected items</returns>
        public int FillAndMarkTerranovaReadingsWorkOrdersWithSupplyAndDeviceId(string marker, int maxItems)
        {
            try
            {
                M_PROCDB.MarkKutKseForNewMDMMWorkOrders(marker, maxItems, UnitOfWork);

                int affectedItems = M_PROCDB.MassiveUpdateKutKseForNewMDMMWorkOrders(marker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Remove processing mark. Do not calling Update and do not re-load item from DataBase to be as fast as possible
        /// </summary>
        /// <returns>Number of affected items</returns>
        public int Unmark(List<string> markers)
        {
            try
            {
                int affectedItems = M_PROCDB.Unmark(markers, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Remove for items with mark older than the cleanupMarker (currently Date.Now.AddHours(-2)). Do not calling Update and do not re-load item from DataBase to be as fast as possible
        /// </summary>
        /// <returns>Number of affected items</returns>
        public int UnmarkForCleanup(string cleanupMarker)
        {
            try
            {
                int affectedItems = M_PROCDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Massive update Request-status of work orders of Data Reading work orders. This update is only applied to work orders with Status in New and Request-status New and other conditions
        /// </summary>
        /// <returns>Number of affected items</returns>
        public int MassiveMarkedTerranovaReadingsWorkOrdersValidation(string maker)
        {
            try
            {
                int affectedItems = M_PROCDB.MassiveMarkedMDMMWorkOrdersValidation(maker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Massive update Request-status of Terranova work orders. This update is only applied to work orders with Status in New and Request-status New and other conditions
        /// </summary>
        /// <returns>Number of affected items</returns>
        [Obsolete]
        public int TerranovaMassiveWorkOrdersSupplyPointMeterCoherenceValidation(TrnEnumArrayFilter<MdmInternalWorkOrderCode> code, string massiveWorkOrderId = null)
        {
            try
            {
                var keyMcam = new TrnModelKeyArrayFilter<M_CAMKEY>(massiveWorkOrderId, UnitOfWork.Encryptor);

                int affectedItems = M_PROCDB.TerranovaMassiveWorkOrdersSupplyPointMeterCoherenceValidation(code, keyMcam, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        [Obsolete]
        public int TerranovaMassiveWorkOrdersSupplyPointValidation(TrnEnumArrayFilter<MdmInternalWorkOrderCode> code, string massiveWorkOrderId = null)
        {
            try
            {
                var keyMcam = new TrnModelKeyArrayFilter<M_CAMKEY>(massiveWorkOrderId, UnitOfWork.Encryptor);

                int affectedItems = M_PROCDB.TerranovaMassiveWorkOrdersSupplyPointValidation(code, keyMcam, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Massive update Request-status of Terranova work orders. This update is only applied to work orders with Status in New and Request-status New and other conditions
        /// </summary>
        /// <returns>Number of affected items</returns>
        public int TerranovaMassiveWorkOrdersSupplyPointMeterCoherenceValidation(TrnEnumArrayFilter<MdmInternalWorkOrderCode> workOrderCode, string massiveWorkOrderId, int maxItems)
        {
            try
            {
                var keyMcam = new TrnModelKeyArrayFilter<M_CAMKEY>(massiveWorkOrderId, UnitOfWork.Encryptor);

                int affectedItems = M_PROCDB.TerranovaMassiveWorkOrdersSupplyPointMeterCoherenceValidation(workOrderCode, keyMcam, maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int TerranovaMassiveWorkOrdersSupplyPointValidation(TrnEnumArrayFilter<MdmInternalWorkOrderCode> workOrderCode, string massiveWorkOrderId, int maxItems)
        {
            try
            {
                var keyMcam = new TrnModelKeyArrayFilter<M_CAMKEY>(massiveWorkOrderId, UnitOfWork.Encryptor);

                int affectedItems = M_PROCDB.TerranovaMassiveWorkOrdersSupplyPointValidation(workOrderCode, keyMcam, maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Massive update Execution-status of work orders of Data Reading work orders. This update is only applied to work orders with Status in Progress and Request-status Completed and Execution-status New
        /// </summary>
        /// <returns>Number of affected items</returns>
        public int MassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandsStatus(int maxItems)
        {
            try
            {
                int affectedItems = M_PROCDB.MassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandsStatus(maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MassiveUpdateOfStandardMassiveWorkOrderExecutionStatusByCommandsStatus(int maxItems)
        {
            try
            {
                int affectedItems = M_PROCDB.MassiveUpdateOfStandardMassiveWorkOrderExecutionStatusByCommandsStatus(maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }


        /// <summary>
        /// Massive update Execution-status and Communication-status of Data Reading work orders. This update is only applied to work orders with Status Communication-status Disabled and due date in the past    
        /// </summary>
        /// <returns>Number of affected items</returns>
        public int MassiveUpdateOfExpiredDataReadingRemoteMassiveWorkOrder(int maxItems)
        {
            try
            {
                int affectedItems = M_PROCDB.MassiveUpdateOfExpiredDataReadingRemoteMassiveWorkOrder(maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MassiveUpdateOfExpiredDataReadingWorkForceMassiveWorkOrder(int maxItems)
        {
            try
            {
                int affectedItems = M_PROCDB.MassiveUpdateOfExpiredDataReadingWorkForceMassiveWorkOrder(maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MassiveUpdateOfExpiredStandardMassiveWorkOrder(int maxItems)
        {
            try
            {
                int affectedItems = M_PROCDB.MassiveUpdateOfExpiredStandardMassiveWorkOrder(maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Massive update Execution-status of data reading work orders. This update is only applied to work orders with command-status in ended status
        /// </summary>
        /// <returns>Number of affected items</returns>
        public int MassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandOutcome(int maxItems)
        {
            try
            {
                int affectedItems = M_PROCDB.MassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandOutcome(maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MassiveUpdateOfStandardRemoteMassiveWorkOrderByCommandOutcome(int maxItems)
        {
            try
            {
                int affectedItems = M_PROCDB.MassiveUpdateOfStandardRemoteMassiveWorkOrderByCommandOutcome(maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MassiveUpdateOfWorkOrderStatusByExecutionStatusAndCommandCreation(int maxItems)
        {
            try
            {
                int affectedItems = M_PROCDB.MassiveUpdateOfWorkOrderStatusByExecutionStatusAndCommandCreation(maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Massive update Communication-status of Data Reading work orders. This update is only applied to work orders with Status Communication-status Disabled and Execution-status in ended status
        /// </summary>
        /// <returns>Number of affected items</returns>
        public int MassiveUpdateOfDataReadingMassiveWorkOrderCommunicationStatusByExecutionStatus(int maxItems)
        {
            try
            {
                int affectedItems = M_PROCDB.MassiveUpdateOfDataReadingMassiveWorkOrderCommunicationStatusByExecutionStatus(maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MassiveUpdateOfDataReadingWorkForceMassiveWorkOrderWithStandardFlowStatusByExecutionStatus(int maxItems)
        {
            try
            {
                int affectedItems = M_PROCDB.MassiveUpdateOfDataReadingWorkForceMassiveWorkOrderWithStandardFlowStatusByExecutionStatus(maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Delete(string id)
        {
            try
            {
                M_PROCKEY keyM_PROC = TrnModelKey.FromId<M_PROCKEY>(id, UnitOfWork.Encryptor);

                int affectedRows = M_PROCDB.Delete(keyM_PROC, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int BulkUpdateStatusInfo(List<InternalWorkOrderStatusInfoV1> workOrdersStatusInfo)
        {
            try
            {
                List<M_PROC_STATUS_INFO> items = new List<M_PROC_STATUS_INFO>();

                foreach (var woStatusInfo in workOrdersStatusInfo)
                    items.Add(WorkOrderV1MappingHelper.MapWorkOrderStatusInfoV1(woStatusInfo, UnitOfWork.Context));

                var affectedItems = M_PROCDB.BulkUpdateForStatusInfo(items, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateDeviceInfo(string id, string deviceId, string deviceSerialNumber)
        {
            try
            {
                M_PROCKEY key = TrnModelKey.FromId<M_PROCKEY>(id, UnitOfWork.Encryptor);

                MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(deviceId, UnitOfWork.Encryptor);

                var affectedItems = M_PROCDB.UpdateDeviceInfo(key, keyMse?.KSE, deviceSerialNumber, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MassiveUpdateOfRemoteDataReadingWorkOrderByReadingsInStorage(string marker, InternalReadingV1Filters readingFilter)
        {
            try
            {
                readingFilter = readingFilter ?? new InternalReadingV1Filters();

                int affectedItems = 0;

                affectedItems = M_PROCDB.MassiveUpdateOfRemoteDataReadingWorkOrderByReadingsInStorage(marker, readingFilter.Service, readingFilter.PhysicalQuantity, readingFilter.Timestamp, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool CreateUnplannedOrderResponseAction(string companyId, MdmHesPluginKind hesPlugin, WorkOrderResponseV1 response)
        {
            try
            {
                var m_procact = WorkOrderV1MappingHelper.MapUnplannedOrderResponseToAction(companyId, hesPlugin, response, UnitOfWork.Context);
                m_procact.UCD = DateTime.Now;

                var createdAct = M_PROCACTDB.Create(m_procact, UnitOfWork);
                return true;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool ArchiviateUnplannedOrderResponseAction(string id, string outcomeRawContent)
        {
            try
            {
                var key = TrnModelKey.FromId<M_PROCACTKEY>(id, UnitOfWork.Encryptor);

                int count = M_PROCACTDB.Archiviate(key, outcomeRawContent, UnitOfWork);
                return count > 0;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandHesV1> MarkWorkOrderResponseCommandsToSend(long marker, TrnEnumArrayFilter<MdmWorkOrderAction> actions, TrnEnumFilter<MdmHesPluginKind> hesPluginKind, TrnSearchSettingsV1 settings, string companyInternalId = null)
        {
            try
            {
                settings = settings ?? new TrnSearchSettingsV1();

                var items = new List<InternalCommandHesV1>();

                var procactExItems = M_PROCACTDB.Mark(marker, actions, hesPluginKind, settings.MaxItems, UnitOfWork, companyInternalId);

                foreach (M_PROCACTEx procactEx in procactExItems)
                    items.Add(WorkOrderV1MappingHelper.MapWorkOrderActionToHesCommand(procactEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MassiveSecondLevelValidationOfRemoteMassiveDataReadingWorkOrders()
        {
            try
            {
                int count = M_PROCDB.MassiveSecondLevelValidationOfRemoteMassiveDataReadingWorkOrders(UnitOfWork);
                return count;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int CancelIfNotInFinalStatus(string id, bool applyCancelStatusImmediately, WorkOrderFailureInfoV1 failureInfo, DateTime? endDate, MdmWorkOrderMacroPhaseStatus? requestStatus, MdmWorkOrderMacroPhaseStatus? executionStatus, MdmWorkOrderMacroPhaseStatus? communicationStatus, DateTime? cancellationRequestDate, string cancellationRequestOperatorDescription, string cancellationRequestNote)
        {
            try
            {
                var keyMProc = TrnModelKey.FromId<M_PROCKEY>(id, UnitOfWork.Encryptor);

                var fstd = WorkOrderV1MappingHelper.MapFailureInfo(failureInfo);

                int affectedItems = M_PROCDB.CancelIfNotInFinalStatus(keyMProc,
                    applyCancelStatusImmediately,
                    fstd,
                    endDate,
                    requestStatus,
                    executionStatus,
                    communicationStatus,
                    cancellationRequestDate,
                    cancellationRequestOperatorDescription,
                    cancellationRequestNote,
                    UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkActionsForCleanup(long cleanupMarker)
        {
            try
            {
                int affectedItems = M_PROCACTDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public string GetInternalCompanyIdOrDefault(string workOrderId)
        {
            try
            {
                var procKey = TrnModelKey.FromId<M_PROCKEY>(workOrderId, UnitOfWork.Context.Encryptor);

                return procKey?.IDN ?? null;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteWarning(ex, $"Cannot get internal company Id from work order Id: {workOrderId}");
                return null;
            }
        }
    }
}