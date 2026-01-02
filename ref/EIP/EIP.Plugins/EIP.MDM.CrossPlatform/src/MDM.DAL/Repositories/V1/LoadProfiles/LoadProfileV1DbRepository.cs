using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles
{
    public class LoadProfileV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ILoadProfileV1Repository
    {
        public LoadProfileInfoV1 Load(LoadProfileInfoV1Constraints constraints, string supplyPointCode)
        {
            try
            {
                var uteCoduteFilter = new TrnStringArrayFilter(supplyPointCode);
                uteCoduteFilter.Mode = TrnFilterMode.Equal;

                var typqListFilter = new List<MdmQuarterHourLoadProfileMeasureType>() { constraints.PhysicalQuantity };

                var timestampFilter = new TrnDateTimeFilter();
                timestampFilter.Mode = TrnFilterMode.Between;
                timestampFilter.FromValue = new DateTime(constraints.YearFrom, constraints.MonthFrom, constraints.DayFrom);
                timestampFilter.ToValue = new DateTime(constraints.YearFrom, constraints.MonthFrom, constraints.DayFrom);

                var uteLPInfoItems = M_ILPQDB.SearchforUTELoadProfileInfo(constraints.Service, typqListFilter, null, timestampFilter, null, null, uteCoduteFilter, 0, UnitOfWork);

                if (uteLPInfoItems == null || uteLPInfoItems.Count == 0)
                    return null;

                var items = MapItemsLoadProfileInfoV1(uteLPInfoItems);

                return items[0];
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<LoadProfileInfoV1> Search(LoadProfileInfoV1Constraints constraints, LoadProfileInfoV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new LoadProfileInfoV1Filters();

                var items = new List<LoadProfileInfoV1>();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                var typqListFilter = new List<MdmQuarterHourLoadProfileMeasureType>() { constraints.PhysicalQuantity };

                var uteLPInfoItems = M_ILPQDB.SearchforUTELoadProfileInfo(constraints.Service, typqListFilter, null, filters.Timestamp, keySinfo, filters.CompanyDescription, filters.SupplyPointCode, settings.MaxItems, UnitOfWork);

                if (uteLPInfoItems == null || uteLPInfoItems.Count == 0)
                    return items;

                items = MapItemsLoadProfileInfoV1(uteLPInfoItems);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public VersionedLoadProfileInfoV1 Load(VersionedLoadProfileInfoV1Constraints constraints, string id)
        {
            try
            {
                var key = TrnModelKey.FromId<UTELoadProfileKey>(id, UnitOfWork.Encryptor);

                var keyUte = new TrnModelKeyArrayFilter<UTEKEY>(new UTEKEY() { IDN = key.IDN, KUT = key.KUT }, UnitOfWork.Encryptor);

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(new SINFOKEY() { IDN = key.IDN }, UnitOfWork.Encryptor);

                var typqListFilter = new List<MdmQuarterHourLoadProfileMeasureType>()
                { DBEnum<MdmQuarterHourLoadProfileMeasureType>.Parse(key.TYPQ) };

                var timestamp = new TrnDateTimeFilter();
                timestamp.Mode = TrnFilterMode.Between;
                timestamp.FromValue = key.DTQ;
                timestamp.ToValue = key.DTQ;

                var uteLPItems = M_ILPQDB.SearchforUTELoadProfile(constraints.Service, typqListFilter, null, timestamp, keySinfo, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 1, UnitOfWork);

                VersionedLoadProfileInfoV1 item = null;

                if (uteLPItems?.Count > 0 && uteLPItems[0].IsValid())
                {
                    item = LoadProfileInfoV1MappingHelper.MapVersionedLoadProfileV1(0, uteLPItems[0], UnitOfWork.Context);
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<VersionedLoadProfileInfoV1> Search(VersionedLoadProfileInfoV1Constraints constraints, VersionedLoadProfileInfoV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new VersionedLoadProfileInfoV1Filters();

                var items = new List<VersionedLoadProfileInfoV1>();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                var desiredMeasureTypes = MapMeasureTypesforSearch(constraints, filters);

                if (desiredMeasureTypes?.Count > 0)
                {
                    var ormPhysicalDeliveryPointsCategory = MdmRepositoryMappingV1Helper.ConvertToOrmPhysicalDeliveryPointsCategory(filters.PhysicalDeliveryPointsCategory);
                    var uteLPItems = M_ILPQDB.SearchforUTELoadProfile(constraints.Service, desiredMeasureTypes, null, filters.Timestamp, keySinfo, filters.CompanyDescription, filters.SupplyPointCode, filters.Commissioning2GDate, filters.IsSupplyActive, filters.DeviceSerialNumber, filters.DeviceHesProtocolCode, filters.Programming2GDate, filters.CabinCode, ormPhysicalDeliveryPointsCategory, filters.ReadingInterval, filters.AvailablePower, filters.PrevalidationResult, filters.DCAcquisitionDate, filters.ProgressPercentage, filters.TAMMAcquisitionDate,
                        filters.MeterCategory, settings.MaxItems, UnitOfWork);

                    foreach (var uteLP in uteLPItems)
                        items.Add(LoadProfileInfoV1MappingHelper.MapVersionedLoadProfileV1(constraints.Version, uteLP, UnitOfWork.Context));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<VersionedLoadProfileChartV1> SearchForChart(VersionedLoadProfileInfoV1Constraints constraints, VersionedLoadProfileChartV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new VersionedLoadProfileChartV1Filters();

                var items = new List<VersionedLoadProfileChartV1>();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                var desiredMeasureTypes = MapMeasureTypesforSearch(constraints, filters);

                if (desiredMeasureTypes?.Count == 1)
                {
                    var milpqChartExItems = M_ILPQDB.SearchforM_ILPQChartEx(constraints.Service, desiredMeasureTypes, filters.Timestamp, keySinfo, UnitOfWork);

                    foreach (var milpqChartEx in milpqChartExItems)
                        items.Add(LoadProfileInfoV1MappingHelper.MapVersionedLoadProfileChartV1(constraints.Service, constraints.Version, milpqChartEx, UnitOfWork.Context));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private static List<MdmQuarterHourLoadProfileMeasureType> MapMeasureTypesforSearch(VersionedLoadProfileInfoV1Constraints constraints, VersionedLoadProfileInfoV1Filters filters)
        {
            var desiredMeasureTypes = MapMeasureTypesforSearch(constraints, filters.PhysicalQuantityCode);
            return desiredMeasureTypes;
        }

        private static List<MdmQuarterHourLoadProfileMeasureType> MapMeasureTypesforSearch(VersionedLoadProfileInfoV1Constraints constraints, VersionedLoadProfileChartV1Filters filters)
        {
            var desiredMeasureTypes = MapMeasureTypesforSearch(constraints, filters.PhysicalQuantityCode);
            return desiredMeasureTypes;
        }

        private static List<MdmQuarterHourLoadProfileMeasureType> MapMeasureTypesforSearch(VersionedLoadProfileInfoV1Constraints constraints, TrnStringArrayFilter physicalQuantityCodeFilter)
        {
            var desiredMeasureTypes = new List<MdmQuarterHourLoadProfileMeasureType>();

            var knownMeasureTypes = constraints.Service.GetDbValue().GetTaggedEntries<MdmQuarterHourLoadProfileMeasureType>();

            if (physicalQuantityCodeFilter.IsApplicable())
            {
                foreach (var typq in physicalQuantityCodeFilter.Value)
                {
                    MdmQuarterHourLoadProfileMeasureType measureType;
                    if (DBEnum<MdmQuarterHourLoadProfileMeasureType>.TryParse(typq, out measureType) && knownMeasureTypes.Contains(measureType))
                        desiredMeasureTypes.Add(measureType);
                }
            }
            else
            {
                desiredMeasureTypes = knownMeasureTypes;
            }

            return desiredMeasureTypes;
        }

        private List<LoadProfileInfoV1> MapItemsLoadProfileInfoV1(List<UTELoadProfileVersion> uteLPInfoItems)
        {
            var items = new List<LoadProfileInfoV1>();

            var dateList = uteLPInfoItems.Select(x => x.CAL_DTG).Distinct().ToList();

            foreach (var date in dateList)
            {
                var coduteList = uteLPInfoItems.Where(x => x.CAL_DTG == date).Select(x => x.CODUTE).Distinct().ToList();

                foreach (var codute in coduteList)
                {
                    var uteLPInfoItemsByCodute = uteLPInfoItems.Where(x => x.CODUTE == codute).ToList();

                    if (uteLPInfoItemsByCodute?.Count > 0 && uteLPInfoItemsByCodute[0].IsValid())
                    {
                        var item = LoadProfileInfoV1MappingHelper.MapLoadProfileInfoV1(uteLPInfoItemsByCodute[0], UnitOfWork.Context);

                        if (uteLPInfoItemsByCodute[0].ERAW.HasValue && uteLPInfoItemsByCodute[0].ERAW.Value && uteLPInfoItemsByCodute[0].M_ILPDE_VER.HasValue)
                            item.AvailableVersions.AddRange(uteLPInfoItemsByCodute.Select(x => x.M_ILPDE_VER.Value).ToList());

                        items.Add(item);
                    }
                }
            }

            return items;
        }

        public OperationInfoV1 MarkForExport(LoadProfileExportRequestV1 request, MdmServiceKind service, MdmLoadProfileGranularity granularity, string erpCode, TrnSearchSettingsV1 settings)
        {
            request = request ?? new LoadProfileExportRequestV1();

            var item = new OperationInfoV1();
            item.DataType = MdmOperationDataType.LoadProfileExport;
            item.Kind = TrnOperationKind.Export.Wrap();
            item.Status = TrnOperationStatus.ProcessedWithSuccess.Wrap();

            switch (granularity)
            {
                case MdmLoadProfileGranularity.QuarterHourly:
                    {
                        switch (erpCode)
                        {
                            case MdmErpCode.TerranovaLoadProfile:
                                item.AffectedItems = M_ILPQDB.MarkForExportToErp(request.Period, request.MeasureType, request.PrevalidationResult, 
                                    request.DeviceSerialNumber, service, MdmLoadProfileStatus.OnlyExportTableForMcdm, UnitOfWork);
                                break;
                            case MdmErpCode.TerranovaReadings:
                                item.AffectedItems = M_ILPQDB.MarkForExportToErp(request.Period, request.MeasureType, request.PrevalidationResult, 
                                    request.DeviceSerialNumber, service, MdmLoadProfileStatus.OnlyExportTableForMdmm, UnitOfWork);
                                break;
                            default:
                                throw new TrnNotSupportedException();
                        }
                        break;
                    }

                case MdmLoadProfileGranularity.Hourly:
                default:
                    throw new TrnNotSupportedException($"Unsupported granularity: {granularity}");
            }

            return item;
        }

        public void BulkCreateForProcessing(List<InternalDeviceLoadProfileForProcessingV1> loadProfiles, DateTime receivingDate)
        {
            try
            {
                var milpqps = new List<M_ILPQP>();
                MSEKEY mseKey = null;

                foreach (var loadProfile in loadProfiles)
                {
                    try
                    {
                        mseKey = TrnModelKey.FromId<MSEKEY>(loadProfile.DeviceId, UnitOfWork.Context.Encryptor);
                        var milpqp = QuarterHourLoadProfileV1MappingHelper.MapInternalDeviceLoadProfileForProcessingV1(loadProfile, receivingDate, UnitOfWork.Context);
                        milpqps.Add(milpqp);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError($"Cannot map load profile for processing on device ({mseKey?.IDN},{mseKey?.KSE}): {ex.Message}");
                    }
                }

                M_ILPQPDB.BulkInsert(milpqps, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void CreateForProcessing(InternalDeviceLoadProfileForProcessingV1 loadProfile, DateTime receivingDate)
        {
            try
            {
                var milpqp = QuarterHourLoadProfileV1MappingHelper.MapInternalDeviceLoadProfileForProcessingV1(loadProfile, receivingDate, UnitOfWork.Context);

                M_ILPQPDB.Create(milpqp, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}