using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTU;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData
{
    public class DeviceDataV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IDeviceDataV1Repository
    {
        private static readonly uint HistoryProcessedDataCleanupDays = 60;

        public DeviceDataV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                DeviceDataV1 item = null;

                var key = TrnModelKey.FromId<M_IDEDKEY>(id, UnitOfWork.Encryptor);

                var midedEx = M_IDEDDB.LoadForExtended(service, key, UnitOfWork);

                if (midedEx != null)
                    item = DeviceDataV1MappingHelper.MapDeviceDataV1(midedEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DeviceDataExtendedV1 LoadForExtended(MdmServiceKind service, string id)
        {
            try
            {
                DeviceDataExtendedV1 item = null;

                var key = TrnModelKey.FromId<M_IDEDKEY>(id, UnitOfWork.Encryptor);

                var midedDDEx = M_IDEDDB.LoadForExtendedExtended(service, key, UnitOfWork);

                if (midedDDEx != null)
                    item = DeviceDataV1MappingHelper.MapDeviceDataExtendedV1(midedDDEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DeviceDataExtendedV1 LoadForCurrentDeviceDataExtended(MdmServiceKind service, string id)
        {
            try
            {
                DeviceDataExtendedV1 item = null;

                var key = TrnModelKey.FromId<M_IDEDCKEY>(id, UnitOfWork.Encryptor);

                var midedcEx = M_IDEDCDB.LoadforExtended(service, key, UnitOfWork);

                if (midedcEx != null)
                    item = DeviceDataV1MappingHelper.MapCurrentDeviceDataExtendedV1(midedcEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<DeviceDataV1> Search(DeviceDataV1Constraints constraints, DeviceDataV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new DeviceDataV1Filters();

                var items = new List<DeviceDataV1>();

                var keyMided = new TrnModelKeyArrayFilter<M_IDEDKEY>(filters.Id, UnitOfWork.Encryptor);
                var keyMse = new TrnModelKeyArrayFilter<MSEKEY>(filters.DeviceId, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                var midedExItems = M_IDEDDB.SearchForExtended(constraints.Service, keyMided, filters.Code, filters.PeriodFrom, filters.PeriodTo, filters.Source, filters.Category, keyMse, filters.DeviceSerialNumber, filters.DeviceBrand, filters.DeviceModel, WarehouseMeterV1MappingHelper.MapExternalMeterSizeClassToMeterSizeClass(filters.DeviceSizeClass), filters.DeviceStatus, keySinfo, filters.CompanyDescription, settings.MaxItems, UnitOfWork);

                foreach (var midedEx in midedExItems)
                    items.Add(DeviceDataV1MappingHelper.MapDeviceDataV1(midedEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public List<DeviceDataExtendedV1> SearchForExtended(DeviceDataV1Constraints constraints, DeviceDataExtendedV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new DeviceDataExtendedV1Filters();

                var items = new List<DeviceDataExtendedV1>();

                var keyMided = new TrnModelKeyArrayFilter<M_IDEDKEY>(filters.Id, UnitOfWork.Encryptor);
                var keyMse = new TrnModelKeyArrayFilter<MSEKEY>(filters.DeviceId, UnitOfWork.Encryptor);
                var keyUte = new TrnModelKeyArrayFilter<UTEKEY>(filters.SupplyPointId, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                TrnModelKeyArrayFilter<UFIKEY> keyUfi = null;
                TrnModelKeyArrayFilter<UTUKEY> keyUtu = null;
                if (filters.CustomerId.IsApplicable())
                {
                    string code = TrnModelKey.ExtractCode(filters.CustomerId.Value, UnitOfWork.Encryptor);
                    if (code == UFIKEY.Code)
                        keyUfi = new TrnModelKeyArrayFilter<UFIKEY>(filters.CustomerId, UnitOfWork.Encryptor);
                    else if (code == UTUKEY.Code)
                        keyUtu = new TrnModelKeyArrayFilter<UTUKEY>(filters.CustomerId, UnitOfWork.Encryptor);
                }

                var midedDDExItems = M_IDEDDB.SearchForExtendedExtended(constraints.Service, keyMided, filters.Code, filters.Period, filters.Source, filters.Category, keyMse, filters.DeviceSerialNumber, filters.DeviceBrand, filters.DeviceModel, WarehouseMeterV1MappingHelper.MapExternalMeterSizeClassToMeterSizeClass(filters.DeviceSizeClass), filters.DeviceStatus, keyUte, filters.SupplyPointCode, keyUfi, keyUtu, filters.CustomerCode, filters.CustomerDescription, keySinfo, filters.CompanyDescription, settings.MaxItems, UnitOfWork);

                foreach (var midedDDEx in midedDDExItems)
                    items.Add(DeviceDataV1MappingHelper.MapDeviceDataExtendedV1(midedDDEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<DeviceDataExtendedV1> SearchForCurrentDeviceDataExtended(CurrentDeviceDataV1Constraints constraints, CurrentDeviceDataV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new CurrentDeviceDataV1Filters();

                var items = new List<DeviceDataExtendedV1>();

                var keyMidedc = new TrnModelKeyArrayFilter<M_IDEDCKEY>(filters.Id, UnitOfWork.Encryptor);
                var keyMse = new TrnModelKeyArrayFilter<MSEKEY>(filters.DeviceId, UnitOfWork.Encryptor);
                var keyUte = new TrnModelKeyArrayFilter<UTEKEY>(filters.SupplyPointId, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                TrnModelKeyArrayFilter<UFIKEY> keyUfi = null;
                TrnModelKeyArrayFilter<UTUKEY> keyUtu = null;
                if (filters.CustomerId.IsApplicable())
                {
                    string code = TrnModelKey.ExtractCode(filters.CustomerId.Value, UnitOfWork.Encryptor);
                    if (code == UFIKEY.Code)
                        keyUfi = new TrnModelKeyArrayFilter<UFIKEY>(filters.CustomerId, UnitOfWork.Encryptor);
                    else if (code == UTUKEY.Code)
                        keyUtu = new TrnModelKeyArrayFilter<UTUKEY>(filters.CustomerId, UnitOfWork.Encryptor);
                }

                var midedcExItems = M_IDEDCDB.SearchforExtended(constraints.Service, keyMidedc, filters.Code, filters.Period, filters.Source, filters.Category, keyMse, filters.DeviceSerialNumber, filters.DeviceBrand, filters.DeviceModel, WarehouseMeterV1MappingHelper.MapExternalMeterSizeClassToMeterSizeClass(filters.DeviceSizeClass), filters.DeviceStatus, keyUte, filters.SupplyPointCode, keyUfi, keyUtu, filters.CustomerCode, filters.CustomerDescription, keySinfo, filters.CompanyDescription, settings.MaxItems, UnitOfWork);

                foreach (var midedEx in midedcExItems)
                    items.Add(DeviceDataV1MappingHelper.MapCurrentDeviceDataExtendedV1(midedEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkElaboratedForCleanup(long cleanupMarker)
        {
            try
            {
                int affectedItems = M_IDEDPDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkForInsertIntoReportingTable(long marker, int maxItems)
        {
            try
            {
                return M_IDEDPDB.MarkItems(MdmInternalDeviceDataStatus.New, marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkForExportPreparation(long marker, int maxItems)
        {
            try
            {
                return M_IDEDPDB.MarkItems(MdmInternalDeviceDataStatus.Imported, marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int ChangeStatusAndLog(long marker, MdmInternalDeviceDataStatus currentStatus, MdmInternalDeviceDataStatus newStatus)
        {
            try
            {
                var updatedItems = M_IDEDPDB.ChangeStatusAndLog(marker, currentStatus, newStatus, UnitOfWork);

                return updatedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void InsertHistoryIntoReportingTable(long marker)
        {
            try
            {
                M_IDEDPDB.InsertIntoReportingTable(marker, null, MdmDeviceDataStorageKind.History, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void InsertChangesIntoReportingTable(long marker)
        {
            try
            {
                M_IDEDPDB.InsertIntoReportingTable(marker, null, MdmDeviceDataStorageKind.Changes, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int PrepareExport(long marker, IEnumerable<string> internalEnabledCompanyIds, MdmDeviceDataDestinationType destination)
        {
            try
            {
                var dataCodesToExport = new List<string>() {
                    MdmDeviceDataCode.InstallationStatus,
                    MdmDeviceDataCode.ReachabilityStatus
                };
                var insertedItems = M_IDEDTDB.InsertItemsToExport(marker, internalEnabledCompanyIds, dataCodesToExport, destination, UnitOfWork);

                return insertedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkForAlarmsProcessing(long marker, int maxItems)
        {
            try
            {
                return M_IDEDPDB.MarkItems(MdmInternalDeviceDataStatus.Exported, marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int InsertIntoProcessingForAlarms(long marker, Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn, List<string> allConfiguredDataCodes)
        {
            try
            {
                var totalAffectedItems = M_IDEDPDB.InsertIntoProcessingAlarmTable(marker, enabledServicesByIdn, allConfiguredDataCodes, UnitOfWork);
                return totalAffectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int CleanupHistoryProcessedData(int maxItems)
        {
            try
            {
                var itemsCount = M_IDEDPHDB.CleanupProcessedData(maxItems, MdmDeviceDataStorageKind.History, HistoryProcessedDataCleanupDays, UnitOfWork);
                return itemsCount;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int CleanupChangesProcessedData(int maxItems, uint processedDataCleanupDays)
        {
            try
            {
                var itemsCount = M_IDEDPHDB.CleanupProcessedData(maxItems, MdmDeviceDataStorageKind.Changes, processedDataCleanupDays, UnitOfWork);
                return itemsCount;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int DeleteProcessedAndLog(long marker, MdmInternalDeviceDataStatus currentStatus, MdmInternalDeviceDataStatus newStatus)
        {
            try
            {
                return M_IDEDPDB.DeleteAndLog(marker, currentStatus, newStatus, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int DeleteProcessedAndLog(long marker, MdmInternalDeviceDataStatus currentStatus, MdmInternalDeviceDataStatus newStatus, Dictionary<string, List<MdmServiceKind>> servicesByIdn)
        {
            try
            {
                var updatedItems = M_IDEDPDB.DeleteAndLog(marker, currentStatus, newStatus, servicesByIdn, UnitOfWork);

                return updatedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalDeviceRawDataToExportV1> MarkForExport(long marker, TrnSearchSettingsV1 settings)
        {
            try
            {
                var items = new List<InternalDeviceRawDataToExportV1>();

                List<M_IDEDT_Ext> markedItems = M_IDEDTDB.MarkForExport(marker, settings.MaxItems, UnitOfWork);

                foreach (M_IDEDT_Ext midedtExt in markedItems)
                    items.Add(DeviceDataV1MappingHelper.MapDeviceDataToExport(midedtExt, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void BulkInsertForExportedItems(List<InternalSentErpDeviceDataV1> sentErpDeviceData)
        {
            try
            {
                List<M_IDEDTH> items = DeviceDataV1MappingHelper.MapExportedDeviceDataList(sentErpDeviceData, UnitOfWork.Context);

                M_IDEDTHDB.BulkInsertForExportedItems(items, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkExport(List<string> markers)
        {
            try
            {
                int affectedItems = UnmarkItems(markers, M_IDEDTDB.Unmark);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkExportForCleanup(string cleanupMarker)
        {
            try
            {
                int affectedItems = M_IDEDTDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int DeleteItemsToExport(List<InternalSentErpDeviceDataV1> sentDeviceData)
        {
            try
            {
                var midedtIds = sentDeviceData.Select(item => M_IDEDTKEY.FromId<M_IDEDTKEY>(item.DeviceData.Id, UnitOfWork.Encryptor).ID);
                int affectedItems = M_IDEDTDB.Delete(midedtIds, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int CleanupExportedData(int maxItems, uint processedDataCleanupExportDays)
        {
            try
            {
                int affectedItems = M_IDEDTHDB.Delete(maxItems, processedDataCleanupExportDays, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private static List<string> GetCompanyInternalIdItems(List<string> companyIdItems, ITrnUnitOfWork uow)
        {
            List<string> companyInternalIdItems = new List<string>();

            companyIdItems.ForEach(x =>
            {
                string internalId = CompanyV1MappingHelper.MapToInternalId(x, uow.Context);
                companyInternalIdItems.Add(internalId);
            });

            return companyInternalIdItems;
        }
    }
}