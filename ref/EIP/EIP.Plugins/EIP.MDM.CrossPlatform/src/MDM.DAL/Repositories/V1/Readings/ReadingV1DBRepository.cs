using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDMM.Domain.V1;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings
{
    public class ReadingV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IReadingV1Repository
    {
        public List<ReadingV1> Search(ReadingV1Constraints constraints, ReadingV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new ReadingV1Filters();

                List<ReadingV1> items = new List<ReadingV1>();
                var keyMirea = new TrnModelKeyArrayFilter<M_IREAKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                List<M_IREAEx> mireas = M_IREADB.Search(constraints.Service, keyMirea, keySinfo, filters.SupplyPointCode, filters.SupplyPointCustomer, filters.DeviceSerialNumber, filters.DeviceBrand, 
                    filters.DeviceModel, filters.DeviceHesProtocolCode, filters.PhysicalQuantity, filters.Timestamp, filters.ReadingType, filters.Source, filters.ValidationStatus, 
                    filters.Origin, WarehouseMeterV1MappingHelper.MapExternalMeterSizeClassToMeterSizeClass(filters.MeterSizeClass),
                    filters.DeviceStatus, settings.MaxItems, UnitOfWork);

                foreach (M_IREAEx mirea in mireas)
                    items.Add(ReadingV1MappingHelper.MapReadingV1(mirea, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<ReadingData> SearchForTerranovaReadings(ReadingV1Constraints constraints, ReadingDataFilters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new ReadingDataFilters();

                var items = new List<ReadingData>();

                var mireas = M_IREADB.SearchForTerranovaReadings(constraints.Service, filters.SupplyPointCode, filters.DeviceSerialNumber, filters.PhysicalQuantities, filters.Period, settings.MaxItems, UnitOfWork);

                if (mireas?.Count > 0)
                {
                    var readingsData = ReadingV1MappingHelper.MapReadingData(mireas, UnitOfWork.Context);
                    items.AddRange(readingsData);
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public ReadingV1 Create(ReadingV1 dto)
        {
            try
            {
                M_IREA mirea = ReadingV1MappingHelper.MapReadingV1(dto, UnitOfWork.Context);

                mirea = M_IREADB.Create(mirea, UnitOfWork);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void BulkCreateForProcessing(List<InternalDeviceReadingForProcessingV1> deviceReadings)
        {
            try
            {
                var mireaps = new List<M_IREAP_INSERT>();

                foreach (var deviceReading in deviceReadings)
                {
                    var mireap = ReadingV1MappingHelper.MapInternalDeviceReadingForProcessingV1(deviceReading, UnitOfWork.Context);
                    mireaps.Add(mireap);
                }

                M_IREAPDB.BulkCreate(mireaps, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void CreateForProcessing(InternalDeviceReadingForProcessingV1 deviceReading)
        {
            try
            {
                var mireap = ReadingV1MappingHelper.MapInternalDeviceReadingForProcessingV1(deviceReading, UnitOfWork.Context);

                M_IREAPDB.Create(mireap, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Create(InternalDeviceReadingV1 deviceReading)
        {
            try
            {
                var mirea = ReadingV1MappingHelper.MapInternalDeviceReadingV1(deviceReading, UnitOfWork.Context);

                var createdRow = M_IREADB.Create(mirea, UnitOfWork);
                return createdRow;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }


        public int MarkForPrevalidationBase(long marker, int maxItems)
        {
            try
            {
                return M_IREAPDB.MarkItems(MdmReadingStatus.New, marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void PerformPrevalidationBase(long marker)
        {
            try
            {
                M_IREAPDB.PerformPreValidationBase(marker, UnitOfWork);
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
                return M_IREAPDB.MarkItems(MdmReadingStatus.Validated, marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void InsertIntoReportingTable(long marker)
        {
            try
            {
                M_IREAPDB.InsertIntoReportingTable(marker, null, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkForInsertIntoExportTable(long marker, int maxItems)
        {
            try
            {
                return M_IREAPDB.MarkItems(MdmReadingStatus.Imported, marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void InsertIntoExportTable(long marker, List<KeyValuePair<string, MdmReadingValidity>> companyValidityConfiguration)
        {
            try
            {
                List<KeyValuePair<string, MdmReadingValidity>> idnValidityConfiguration = null;

                if (!companyValidityConfiguration.IsNullOrEmpty()) {
                    idnValidityConfiguration = companyValidityConfiguration.Select(el => 
                    new KeyValuePair<string, MdmReadingValidity>(
                        TrnModelKey.FromId<SINFOKEY>(el.Key, UnitOfWork.Encryptor).IDN, el.Value)).ToList();
                }
                M_IREAPDB.InsertIntoExportTable(marker, idnValidityConfiguration, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkForFinalizeProcessedItems(long marker, int maxItems)
        {
            try
            {
                return M_IREAPDB.MarkItems(MdmReadingStatus.Exported, marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void FinalizeProcessedItems(long marker)
        {
            try
            {
                M_IREAPDB.DeleteAndLog(marker, MdmReadingStatus.Exported, MdmReadingStatus.FinalStatus, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void FinalizeProcessedItemsForAlarms(long marker, Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn)
        {
            try
            {
                M_IREAPDB.DeleteAndLog(marker, MdmReadingStatus.Exported, MdmReadingStatus.ProcessedForAlarmsGeneration, UnitOfWork, enabledServicesByIdn);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int InsertIntoProcessingForAlarms(long marker, Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn)
        {
            try
            {
                int affectedItems = M_IREAPDB.InsertIntoProcessingForAlarms(marker, enabledServicesByIdn, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkForDeleteProcessedItems(long marker, int maxItems)
        {
            try
            {
                return M_IREAPDB.MarkItems(MdmReadingStatus.FinalStatus, marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int DeleteProcessedItems(long marker)
        {
            try
            {
                int affectedItems = M_IREAPDB.Delete(marker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Unmark(long marker)
        {
            try
            {
                int affectedItems = M_IREAPDB.Unmark(marker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkProcessingAndExportingForCleanup(long cleanupMarker)
        {
            try
            {
                int affectedItems = M_IREAPDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);
                affectedItems += M_IREATDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int ProcessingHistoryCleanup(uint thresholdDays, int maxItems)
        {
            try
            {
                return M_IREAPHDB.Cleanup(thresholdDays, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int ExportHistoryCleanup(uint thresholdDays, int maxItems)
        {
            try
            {
                return M_IREATHDB.Cleanup(thresholdDays, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int RejectedHistoryCleanup(uint thresholdDays, int maxItems)
        {
            try
            {
                return M_IREARDB.Cleanup(thresholdDays, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int SearchToImportInReportingTableRequestReadingsCount(string reqId, string deviceId)
        {
            try
            {
                MSEKEY mseKey = null;

                if (!deviceId.IsNullOrEmpty())
                {
                    mseKey = TrnModelKey.FromId<MSEKEY>(deviceId, UnitOfWork.Encryptor);
                }

                int count = M_IREAPDB.SearchToImportInReportingTableRequestReadingsCount(reqId, mseKey, UnitOfWork);
                return count;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}