using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.CrossPlatform.Core.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Dashboard;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MSEEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.Tamm.Abstractions;
using Terranova.WebApi.Query.V1;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Alarm
{
    public partial class AlarmV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IAlarmV1Repository
    {
        public List<WebAlarmV1> Search(WebAlarmV1Constraints constraints, WebAlarmV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new WebAlarmV1Filters();
                settings = settings ?? new TrnSearchSettingsV1();

                var dtoItems = new List<WebAlarmV1>();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                var items = M_ALMDB.Search(
                    keySinfo,
                    filters.DeviceSerialNumber,
                    filters.SupplyPointCode,
                    filters.HesProtocolCode,
                    filters.PhysicalDeliveryPointsCategory.ConvertToOrmPhysicalDeliveryPointsCategory(),
                    filters.ElectricMeterCategory,
                    filters.Source,
                    filters.Status,
                    filters.Category,
                    filters.Value,
                    filters.StartDate,
                    filters.IncludeActiveAlarmsOnStartDate,
                    constraints.Service,
                    false,
                    settings.MaxItems,
                    UnitOfWork);

                foreach (var item in items)
                {
                    var webAlarmV1 = AlarmV1DbMappingHelper.MapWebAlarmV1(item, UnitOfWork.Context);
                    dtoItems.Add(webAlarmV1);
                }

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
                filters = filters ?? new WebAlarmV1ReportFilters();
                settings = settings ?? new TrnSearchSettingsV1();

                var dtoItems = new List<WebAlarmReportV1>();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                List<M_ALMEx> items = M_ALMDB.Search(keySinfo, filters.DeviceSerialNumber, filters.SupplyPointCode, filters.HesProtocolCode,
                    MdmRepositoryMappingV1Helper.ConvertToOrmPhysicalDeliveryPointsCategory(filters.PhysicalDeliveryPointsCategory), filters.ElectricMeterCategory, filters.Source,
                    filters.Status, filters.Category, filters.Value, filters.StartDate, filters.IncludeActiveAlarmsOnStartDate, constraints.Service, filters.IncludeOccurrences,
                    settings.MaxItems, UnitOfWork);

                items = items.OrderBy(x => x.CODUTE)
                    .ThenBy(x => x.ID)
                    .ThenByDescending(x => x.DTO)
                    .ToList();

                foreach (var item in items)
                {
                    var dto = AlarmV1DbMappingHelper.MapWebAlarmReportV1(item, filters.IncludeOccurrences, UnitOfWork.Context);
                    dtoItems.Add(dto);
                }

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<TammAlarmDashboardV1> SearchForDashboard(MdmServiceKind service, string companyId, TammAlarmDashboardV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammAlarmDashboardV1> result = new();
            filters = filters ?? new TammAlarmDashboardV1Filters() { ChartType = new TrnEnumArrayFilter<TammAlarmChartType>() };
            settings = settings ?? new TrnSearchSettingsV1();
            foreach (var chartType in filters.ChartType.Value)
            {
                result.Add(LoadForDashboard(service, companyId, chartType, settings));
            }
            return result;
        }

        private TammAlarmDashboardV1 LoadForDashboard(MdmServiceKind service, string companyId, TammAlarmChartType chartType, TrnSearchSettingsV1 settings)
        {
            try
            {
                var dashboard = new TammAlarmDashboardV1();
                dashboard.ChartType = chartType;
                dashboard.Columns = new();
                dashboard.Rows = new();
                dashboard.Filters = new();
                dashboard.Data = new();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(companyId, UnitOfWork.Encryptor);
                string aliasValueName = "Value";
                var reader = M_ALMSTATDB.Search(chartType, service, keySinfo, UnitOfWork);
                TammDashboardRowV1 row = null;
                switch (chartType)
                {
                    case TammAlarmChartType.AlarmSource:
                        int indexColumn = 1;
                        int indexRow = 0;
                        int indexValue = 2;
                        dashboard.Columns.Add(new TammDashboardAttributeInfoV1() { Description = UnitOfWork.Context.Resources.GetResource(reader.ColumnsName[indexColumn].ToString(), UnitOfWork.Context.User.GetCultureInfo()), ResourceKey = reader.ColumnsName[indexColumn] });
                        dashboard.Rows.Add(new TammDashboardAttributeInfoV1() { Description = UnitOfWork.Context.Resources.GetResource(reader.ColumnsName[indexRow].ToString(), UnitOfWork.Context.User.GetCultureInfo()), ResourceKey = reader.ColumnsName[indexRow] });

                        //Mapping Status Alarm
                        Dictionary<string, int> columnsHeader = reader.Data.Select(t => t[indexColumn].ToString()).Distinct().OrderBy(t => t)
                            .Select((x, i) => new { Item = x, Index = i + 1 }).ToDictionary(x => x.Item, x => x.Index);

                        //FirstRow, I add Status Alarm
                        var dashboardHreader = new TammDashboardRowV1() { Cells = new List<TammDashboardCellV1> { new TammDashboardCellV1() { CellType = TammCellType.EmptyMember } } };
                        dashboardHreader.Cells.AddRange(columnsHeader.OrderBy(t => t.Value).Select(t => new TammDashboardCellV1() { Value = t.Key, CellType = TammCellType.HeaderMember }).ToList());
                        dashboard.Data.Add(dashboardHreader);

                        string rowMember = "";
                        foreach (var itemReader in reader.Data)
                        {
                            if (rowMember != itemReader[indexRow].ToString())
                            {
                                row = new TammDashboardRowV1() { Cells = (new TammDashboardCellV1[columnsHeader.Count + 1]).Select(tt => new TammDashboardCellV1()).ToList() };
                                row.Cells[0].CellType = TammCellType.RowMember;
                                row.Cells[0].Value = rowMember = itemReader[indexRow].ToString();
                                dashboard.Data.Add(row);
                            }
                            TammDashboardCellV1 cell = row.Cells[columnsHeader[itemReader[indexColumn].ToString()]];
                            cell.Value = itemReader[indexValue];
                            cell.CellType = TammCellType.Value;
                        }

                        break;

                    default:
                        for (int i = 0; i < reader.ColumnsName.Count; i++)
                        {
                            dashboard.Rows.Add(new TammDashboardAttributeInfoV1() { Description = UnitOfWork.Context.Resources.GetResource(reader.ColumnsName[i].ToString(), UnitOfWork.Context.User.GetCultureInfo()), ResourceKey = reader.ColumnsName[i] });
                        }
                        foreach (var itemReader in reader.Data)
                        {
                            row = new TammDashboardRowV1() { Cells = new List<TammDashboardCellV1>() };
                            for (int i = 0; i < dashboard.Rows.Count; i++)
                            {
                                var celltype = dashboard.Rows[i].ResourceKey.Equals(aliasValueName) ? TammCellType.Value : TammCellType.RowMember;
                                row.Cells.Add(new TammDashboardCellV1() { CellType = celltype, Value = itemReader[i] });
                            }
                            dashboard.Data.Add(row);
                        }
                        break;
                }

                return dashboard;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WebAlarmExtendedV1 LoadForExtended(string id)
        {
            try
            {
                WebAlarmExtendedV1 dto = null;

                var almKey = TrnModelKey.FromId<M_ALMKEY>(id, UnitOfWork.Encryptor);
                var almKeyfilter = new TrnModelKeyArrayFilter<M_ALMKEY>(almKey, UnitOfWork.Encryptor);

                var alm = M_ALMDB.Load(almKey, UnitOfWork);

                if (alm == null)
                    return dto;

                var statusChanges = new List<WebAlarmStatusInfoV1>();
                var occurrences = new List<WebAlarmOccurrenceInfoV1>();

                List<M_ALMS> almsItems = M_ALMSDB.Search(almKeyfilter, 0, UnitOfWork);

                foreach (M_ALMS alms in almsItems)
                {
                    statusChanges.Add(AlarmV1DbMappingHelper.MapWebAlarmStatusInfoV1(alms, UnitOfWork.Context));
                }

                List<M_ALMO> almoItems = M_ALMODB.Search(almKeyfilter, 0, UnitOfWork);

                foreach (M_ALMO almo in almoItems)
                {
                    occurrences.Add(AlarmV1DbMappingHelper.MapWebAlarmOccurrenceInfoV1(alm.VAL, almo, UnitOfWork.Context));
                }

                dto = AlarmV1DbMappingHelper.MapWebAlarmExtendedV1(alm, statusChanges, occurrences, UnitOfWork.Context);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<string> Update(WebAlarmV1Constraints constraints, MassiveAlarmUpdateStatusRequestExtendedV1 request)
        {
            var outcome = new List<string>();

            try
            {
                foreach (var id in request.Request.Alarms)
                {
                    M_ALMKEY alarmKey = TrnModelKey.FromId<M_ALMKEY>(id, UnitOfWork.Context.Encryptor);

                    M_ALMS mAlms = AlarmV1DbMappingHelper.MapMassiveAlarmUpdateStatusRequestExtendedV1(request, alarmKey);

                    var now = DateTime.Now;
                    UnitOfWork.Transactional(inTransaction =>
                    {
                        var dtNow = DateTime.Now;
                        var createdMAlms = M_ALMSDB.Create(mAlms, UnitOfWork);
                        var affectedAlmRows = M_ALMDB.UpdateStatusInfo(alarmKey, mAlms.FST, createdMAlms.KID, request.OperatorDescription, dtNow, UnitOfWork, dtNow);

                        // In case of alarm resolution, if the corresponding processing alarm exists, set its manual resolution date and reset its alarm counter and counter date
                        if (mAlms.FST == MdmAlarmStatus.Solved)
                        {
                            M_ALMPDB.ResetProcessingAlarmOnManualResolution(alarmKey, now, UnitOfWork);
                        }

                        if (affectedAlmRows == 1 && createdMAlms != null)
                            outcome.Add(id);
                        else
                        {
                            string alarmCLeanId = alarmKey.GetId(TrnUnsecureClearTextEncryptor.Instance);
                            string errorMessage = $"Alarm key {alarmCLeanId} : Unexpected affected {affectedAlmRows} rows or unable to create change status occurence";
                            UnitOfWork.Logger.WriteError(errorMessage);

                            inTransaction.Cancel = true;
                        }
                    });
                }

                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public string GetCompanyIdFromDeviceId(string deviceId)
        {
            try
            {
                MSEKEY keyMSE = TrnModelKey.FromId<MSEKEY>(deviceId, UnitOfWork.Encryptor);
                var companyId = (new SINFO() { IDN = keyMSE.IDN }).GetId(UnitOfWork.Encryptor);

                return companyId;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public string GetInternalCompanyIdFromDeviceId(string deviceId)
        {
            try
            {
                MSEKEY keyMSE = TrnModelKey.FromId<MSEKEY>(deviceId, UnitOfWork.Encryptor);

                return keyMSE.IDN;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public string GetInternalCompanyIdFromProcessingAlarmId(string processingAlarmId, ITrnTextEncryptor encryptor)
        {
            try
            {
                var procAlarmKey = TrnModelKey.FromId<M_ALMPKEY>(processingAlarmId, UnitOfWork.Encryptor);

                return procAlarmKey.IDN;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public string GetDeviceIdFromProcessingAlarmId(string processingAlarmId)
        {
            try
            {
                M_ALMPKEY keyMALMP = TrnModelKey.FromId<M_ALMPKEY>(processingAlarmId, UnitOfWork.Encryptor);
                var deviceId = (new MSEKEY() { IDN = keyMALMP.IDN, KSE = keyMALMP.KSE }).GetId(UnitOfWork.Encryptor);

                return deviceId;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public string TryGetInternalDeviceIdForLog(string deviceId)
        {
            string result;
            try
            {
                var mseKey = TrnModelKey.FromId<MSEKEY>(deviceId, UnitOfWork.Encryptor);
                result = $"({mseKey.IDN}, {mseKey.KSE})";
            }
            catch (Exception ex)
            {
                _ = ex;
                result = "NA";
            }
            return result;
        }

        public List<InternalDeviceClassAndCategory> GetDeviceClassAndCategory(string idn, List<string> deviceIds)
        {
            var result = new List<InternalDeviceClassAndCategory>();
            if (deviceIds.IsNullOrEmpty())
                return result;

            try
            {
                var mseKses = deviceIds.Select(deviceId =>
                {
                    var mseKey = TrnModelKey.FromId<MSEKEY>(deviceId, UnitOfWork.Encryptor);
                    var devIdn = mseKey.IDN;
                    var devKse = mseKey.KSE;

                    if (devIdn == idn)
                        return devKse;
                    else return null;
                }).Where(item => item != null).ToList();

                var devPointCategories = M_MSEEXDB.SearchCurrentDeviceClassAndCategories(idn, mseKses, UnitOfWork);

                if (devPointCategories.IsNullOrEmpty())
                    return result;

                foreach (var devPointCategory in devPointCategories)
                {
                    var categoryForDevice = AlarmV1DbMappingHelper.MapInternalDevicePointCategoryV1(devPointCategory, UnitOfWork.Context);

                    result.Add(categoryForDevice);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
            return result;
        }

        public AlarmInProgressV1 LoadAlarmInProgress(string warehouseDeviceId, int alarmValue, MdmAlarmType alarmType)
        {
            try
            {
                AlarmInProgressV1 result = null;

                MSEKEY keyMSE = TrnModelKey.FromId<MSEKEY>(warehouseDeviceId, UnitOfWork.Encryptor);

                var almpKey = new M_ALMPKEY()
                {
                    KSE = keyMSE.KSE,
                    VAL = alarmValue,
                    TYP = alarmType,
                    IDN = keyMSE.IDN
                };

                var mAlmp = M_ALMPDB.Load(almpKey, UnitOfWork);

                if (mAlmp != null)
                    result = AlarmV1DbMappingHelper.MapAlarmInProgressV1(mAlmp, UnitOfWork.Context);

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public AlarmInProgressTimingInfoV1 LoadAlarmTimingInfo(string warehouseDeviceId, int alarmValue, MdmAlarmType alarmType)
        {
            try
            {
                AlarmInProgressTimingInfoV1 result = null;

                MSEKEY keyMSE = TrnModelKey.FromId<MSEKEY>(warehouseDeviceId, UnitOfWork.Encryptor);

                var almpKey = new M_ALMPKEY()
                {
                    KSE = keyMSE.KSE,
                    VAL = alarmValue,
                    TYP = alarmType,
                    IDN = keyMSE.IDN
                };

                var mAlmp = M_ALMPDB.LoadTimingInfo(almpKey, UnitOfWork);

                if (mAlmp != null)
                    result = AlarmV1DbMappingHelper.MapAlarmTimingInfoV1(mAlmp, UnitOfWork.Context);

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void CreateOccurrence(IAlarmInProgressStartInfo alarmInProgress, DateTime alarmTimestamp, InternalBaseAlarmFurtherInfoV1 furtherInfo)
        {
            try
            {
                var almpKey = TrnModelKey.FromId<M_ALMPKEY>(alarmInProgress.Id, UnitOfWork.Context.Encryptor);
                var mAlmpKeyDescription = $"IDN={almpKey.IDN}, KSE={almpKey.KSE}, VAL={almpKey.VAL}, TYP={almpKey.TYP}";
                if (alarmInProgress.ReportingAlarmId == null)
                {
                    throw new Exception($"Missing reference to reporting alarm ID for in-progress device alarm with {mAlmpKeyDescription}");
                }

                var reportingAlarmKey = TrnModelKey.FromId<M_ALMKEY>(alarmInProgress.ReportingAlarmId, UnitOfWork.Context.Encryptor);
                var alarmOccurrence = new M_ALMO()
                {
                    ID = reportingAlarmKey.ID,
                    DTO = alarmTimestamp,
                    DTD = DateTime.Now,
                    FINFO = furtherInfo.SerializeAsJson(UnitOfWork.Context)
                };

                UnitOfWork.Transactional(inTransaction =>
                {
                    try
                    {
                        var createdOccurrence = M_ALMODB.Create(alarmOccurrence, UnitOfWork);
                        if (createdOccurrence == null)
                            throw new Exception($"Cannot create a new occurrence for in-progress device event alarm with {mAlmpKeyDescription}");
                        M_ALMDB.SetNewOccurrence(createdOccurrence, UnitOfWork);
                    }
                    catch (Exception exTr)
                    {
                        inTransaction.Cancel = true;
                        UnitOfWork.Logger.WriteError(exTr, $"Cannot set a new alarm occurrence for alarm ID: {reportingAlarmKey?.ID}");
                        throw;
                    }
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Cannot update last alarm occurrence");
                throw;
            }
        }

        public void UpdateLastOccurrenceIfNewer(string alarmInProgressId, string reportingAlarmId, DateTime alarmTimestamp, InternalBaseAlarmFurtherInfoV1 furtherInfo, uint? alarmCounter = null)
        {
            try
            {
                var almpKey = TrnModelKey.FromId<M_ALMPKEY>(alarmInProgressId, UnitOfWork.Context.Encryptor);
                var mAlmpKeyDescription = $"IDN={almpKey.IDN}, KSE={almpKey.KSE}, VAL={almpKey.VAL}, TYP={almpKey.TYP}";
                if (reportingAlarmId.IsNullOrEmpty())
                {
                    throw new Exception($"Missing reference to reporting alarm ID for in-progress device alarm with {mAlmpKeyDescription}");
                }

                var reportingAlarmKey = TrnModelKey.FromId<M_ALMKEY>(reportingAlarmId, UnitOfWork.Context.Encryptor);
                var alarmOccurrence = new M_ALMO()
                {
                    ID = reportingAlarmKey.ID,
                    DTO = alarmTimestamp,
                    DTD = DateTime.Now,
                    FINFO = furtherInfo.SerializeAsJson(UnitOfWork.Context)
                };

                UnitOfWork.Transactional(inTransaction =>
                {
                    try
                    {
                        int affectedItems = M_ALMODB.UpdateLastOccurrenceIfNewer(alarmOccurrence, UnitOfWork);
                        if (affectedItems != 1)
                        {
                            UnitOfWork.Logger.WriteWarning($"Alarm occurrence update (if newer) affected {affectedItems} items. Occurrence ID: {reportingAlarmKey.ID} for alarm {mAlmpKeyDescription}");
                        }

                        if (alarmCounter.HasValue)
                        {
                            affectedItems = M_ALMPDB.UpdateProcessingAlarmCounter(almpKey, (int)alarmCounter.Value, alarmTimestamp, UnitOfWork);
                            if (affectedItems != 1)
                            {
                                UnitOfWork.Logger.WriteWarning($"Alarm counter update affected {affectedItems} items. Occurrence ID: {reportingAlarmKey.ID} for alarm {mAlmpKeyDescription}");
                            }
                        }
                    }
                    catch (Exception exTr)
                    {
                        inTransaction.Cancel = true;
                        UnitOfWork.Logger.WriteError(exTr, $"Cannot update occurrence/counter of alarm {mAlmpKeyDescription}");
                        throw;
                    }
                });
            }
            catch (Exception ex)
            {
                var addMsg = alarmCounter.HasValue ? "and alarm counter" : string.Empty;
                var msg = $"Cannot update last alarm occurrence with newer {addMsg}";
                UnitOfWork.Logger.WriteError(ex, msg);
                throw;
            }
        }

        public AlarmInProgressTimingInfoV1 CreateAlarm(InternalDataForAlarmProcessingBaseInfoV1 alarmData, InternalBaseAlarmFurtherInfoV1 furtherInfo, InternalDataForAlarmBaseInfoV1 alarmBaseInfo, string processingAlarmId = null, int alarmCounter = 0, DateTime? counterTimestamp = null)
        {
            try
            {
                AlarmInProgressTimingInfoV1 timingInfo = null;

                var alarmDescription = $"Alarm value: {alarmData.AlarmValue} with timestamp: {alarmData.Timestamp}";
                if (!processingAlarmId.IsNullOrEmpty())
                {
                    alarmDescription += $", Existing processing alarm Id: {processingAlarmId}";
                }

                MSEKEY keyMSE = TrnModelKey.FromId<MSEKEY>(alarmData.WarehouseDeviceId, UnitOfWork.Encryptor);
                var idn = TrnModelKey.FromId<SINFOKEY>(alarmData.CompanyId, UnitOfWork.Encryptor).IDN;

                UnitOfWork.Transactional(inTransaction =>
                {
                    try
                    {
                        if (!processingAlarmId.IsNullOrEmpty())
                        {
                            DeleteProcessingAlarm(processingAlarmId);
                        }

                        var alarm = new M_ALM()
                        {
                            IDN = idn,
                            KSE = keyMSE.KSE,
                            SRC = alarmBaseInfo.AlarmSource,
                            CAT = alarmBaseInfo.Category,
                            TYP = alarmBaseInfo.AlarmType,
                            VAL = alarmData.AlarmValue,
                            SEV = alarmBaseInfo.Severity,
                            DTS = alarmData.Timestamp,
                            DTE = null,
                            FST = MdmAlarmStatus.ToBeSolved,
                            LOKID = -1, // updated here below
                            LSKID = -1, // updated here below
                            OCCN = 1,
                            ACFG = alarmBaseInfo.CurrentConfig,
                            UCD = DateTime.Now,
                            UPS = null,
                            UPD = null,
                        };
                        var createdReportingAlarm = M_ALMDB.Create(alarm, UnitOfWork);
                        if (createdReportingAlarm == null)
                            throw new Exception($"Cannot create a new alarm for {alarmDescription}");

                        var alarmStatus = new M_ALMS()
                        {
                            ID = createdReportingAlarm.ID,
                            DTS = alarmData.Timestamp,
                            FST = MdmAlarmStatus.ToBeSolved,
                        };
                        var createdAlarmStatus = M_ALMSDB.Create(alarmStatus, UnitOfWork);
                        if (createdAlarmStatus == null)
                            throw new Exception($"Cannot create the alarm status for {alarmDescription}");

                        var alarmOccurrence = new M_ALMO()
                        {
                            ID = createdReportingAlarm.ID,
                            DTO = alarmData.Timestamp,
                            DTD = DateTime.Now,
                            FINFO = furtherInfo.SerializeAsJson(UnitOfWork.Context)
                        };
                        var createdOccurrence = M_ALMODB.Create(alarmOccurrence, UnitOfWork);
                        if (createdOccurrence == null)
                            throw new Exception($"Cannot create the alarm occurrence for {alarmDescription}");

                        var affectedItems = M_ALMDB.UpdateReferences(createdReportingAlarm, createdAlarmStatus, createdOccurrence, UnitOfWork);
                        if (affectedItems != 1)
                            throw new Exception($"Unexpected number of alarm references updated: {affectedItems}. {alarmDescription}");

                        var alarmInProgress = new M_ALMP()
                        {
                            IDN = idn,
                            KSE = keyMSE.KSE,
                            KALM = createdReportingAlarm.ID,
                            SRC = alarmBaseInfo.AlarmSource,
                            CAT = alarmBaseInfo.Category,
                            TYP = alarmBaseInfo.AlarmType,
                            VAL = alarmData.AlarmValue,
                            SEV = alarmBaseInfo.Severity,
                            DTS = alarmData.Timestamp,
                            DTM = null,
                            ALMN = alarmCounter,
                            DTN = counterTimestamp,
                            SLVN = 0,
                            ACFG = alarmBaseInfo.CurrentConfig,
                            UCD = DateTime.Now,
                            UPD = DateTime.Now,
                            PTAG = null
                        };
                        var createdItem = M_ALMPDB.Create(alarmInProgress, UnitOfWork);
                        if (createdItem != 1)
                            throw new Exception($"Cannot create the in-progress alarm for {alarmDescription}");

                        timingInfo = new AlarmInProgressTimingInfoV1()
                        {
                            Id = alarmInProgress.GetId(UnitOfWork.Encryptor),
                            ReportingAlarmId = createdReportingAlarm.GetId(UnitOfWork.Encryptor),
                            LastOccurrence = alarmOccurrence.DTO,
                            ManualResolution = null
                        };
                    }
                    catch (Exception exTr)
                    {
                        inTransaction.Cancel = true;
                        UnitOfWork.Logger.WriteError(exTr, $"Cannot create a new event alarm for {alarmDescription}");
                        throw;
                    }
                });

                if (timingInfo == null)
                    timingInfo = new AlarmInProgressTimingInfoV1(); // this should never happen

                return timingInfo;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkForAlarmProcessingCleanup(long marker)
        {
            try
            {
                int affectedItems = M_ALMPDB.UnmarkForCleanup(marker, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public MarkedData<AlarmInProgressV1> MarkNeverCommunicatingProcessingAlarmItems(long marker, int maxItems, Dictionary<string, Dictionary<MdmServiceKind, uint>> thresholdsDaysForIDN)
        {
            try
            {
                List<M_ALMP> malmps = null;

                var markedItemsCount = M_ALMPDB.MarkItems(marker, maxItems, MdmAlarmValue.DeviceNeverCommunicating, thresholdsDaysForIDN, UnitOfWork);
                if (markedItemsCount > 0)
                {
                    malmps = M_ALMPDB.GetMarkedItemsForProcessing(marker, UnitOfWork);
                }

                IEnumerable<AlarmInProgressV1> itemsToBeProcessed;
                if (!malmps.IsNullOrEmpty())
                {
                    itemsToBeProcessed = malmps.Select(item => AlarmV1DbMappingHelper.MapAlarmInProgressV1(item, UnitOfWork.Context));
                }
                else
                {
                    itemsToBeProcessed = new List<AlarmInProgressV1>();
                }

                MarkedData<AlarmInProgressV1> markedData = new()
                {
                    NumericMarker = marker,
                    MarkedCount = markedItemsCount,
                    Items = itemsToBeProcessed,
                };

                return markedData;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkProcessingAlarms(List<long> markers)
        {
            try
            {
                Func<List<long>, ITrnUnitOfWork, int> unmarkFunction = (markers, uow) => M_ALMPDB.Unmark(markers, uow);

                int affectedRowsCount = UnmarkNumericItems(markers, unmarkFunction);
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void CreateAlarm(AlarmInProgressV1 item, string currentConfig)
        {
            try
            {
                M_ALMPKEY alarmKey = TrnModelKey.FromId<M_ALMPKEY>(item.Id, UnitOfWork.Encryptor);

                var alarmDescription = $"never communicating device IDN={alarmKey.IDN}, KSE={alarmKey.KSE}, VAL={alarmKey.VAL}, TYP={alarmKey.TYP}";

                UnitOfWork.Transactional(inTransaction =>
                {
                    try
                    {
                        var now = DateTime.Now;
                        var alarm = new M_ALM()
                        {
                            IDN = alarmKey.IDN,
                            KSE = alarmKey.KSE,
                            SRC = MdmAlarmSource.Device,
                            CAT = MdmAlarmCategory.Communications,
                            TYP = alarmKey.TYP,
                            VAL = alarmKey.VAL,
                            SEV = item.AlarmSeverity,
                            DTS = now, // item.DTS is used to compute the lack of communication, but the alarm starts now
                            DTE = null,
                            FST = MdmAlarmStatus.ToBeSolved,
                            LOKID = -1, // updated here below
                            LSKID = -1, // updated here below
                            OCCN = 1,
                            ACFG = currentConfig,
                            UCD = DateTime.Now,
                            UPS = null,
                            UPD = null,
                        };
                        var createdReportingAlarm = M_ALMDB.Create(alarm, UnitOfWork);
                        if (createdReportingAlarm == null)
                            throw new Exception($"Cannot create a new alarm for {alarmDescription}");

                        var alarmStatus = new M_ALMS()
                        {
                            ID = createdReportingAlarm.ID,
                            DTS = now,
                            FST = MdmAlarmStatus.ToBeSolved,
                        };
                        var createdAlarmStatus = M_ALMSDB.Create(alarmStatus, UnitOfWork);
                        if (createdAlarmStatus == null)
                            throw new Exception($"Cannot create the alarm status for {alarmDescription}");

                        var alarmOccurrence = new M_ALMO()
                        {
                            ID = createdReportingAlarm.ID,
                            DTO = now,
                            DTD = now,
                            FINFO = string.Empty
                        };
                        var createdOccurrence = M_ALMODB.Create(alarmOccurrence, UnitOfWork);
                        if (createdOccurrence == null)
                            throw new Exception($"Cannot create the alarm occurrence for {alarmDescription}");

                        var affectedItems = M_ALMDB.UpdateReferences(createdReportingAlarm, createdAlarmStatus, createdOccurrence, UnitOfWork);
                        if (affectedItems != 1)
                            throw new Exception($"Unexpected number of alarm references updated: {affectedItems}");

                        affectedItems = M_ALMPDB.UpdateReportingReference(alarmKey, createdReportingAlarm.ID, UnitOfWork);
                        if (affectedItems != 1)
                            throw new Exception($"Cannot update the reference in the processing alarm for {alarmDescription}");
                    }
                    catch (Exception exTr)
                    {
                        inTransaction.Cancel = true;
                        UnitOfWork.Logger.WriteError(exTr, $"Cannot create a new alarm for {alarmDescription}");
                        throw;
                    }
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <param name="id"></param>
        /// <param name="timestamp"></param>
        /// <param name="notes"></param>
        /// <param name="processingAlarmId">If provided the M_ALMP record is directly deleted with this ID, otherwise the processing alarm referring the solved alarmId (M_ALMP.KALM) is deleted</param>
        public void SolveAlarmAndDeleteProcessing(string id, DateTime timestamp, string notes, string processingAlarmId = null)
        {
            try
            {
                M_ALMKEY alarmKey = TrnModelKey.FromId<M_ALMKEY>(id, UnitOfWork.Encryptor);
                var alarmId = alarmKey.ID;

                var alarmDescription = $"AlarmId: {alarmId} Timestamp: {timestamp.ToString()} Notes: {notes} Processing Alarm: {processingAlarmId}";

                UnitOfWork.Transactional(inTransaction =>
                {
                    try
                    {
                        var alarmStatus = new M_ALMS()
                        {
                            ID = alarmId,
                            DTS = timestamp,
                            FST = MdmAlarmStatus.Solved,
                            NTE = notes
                        };
                        var createdAlarmStatus = M_ALMSDB.Create(alarmStatus, UnitOfWork);
                        if (createdAlarmStatus == null)
                            throw new Exception($"Cannot create the alarm status for {alarmDescription}");

                        var affectedRows = M_ALMDB.UpdateLastStatusReference(alarmId, createdAlarmStatus.KID, MdmAlarmStatus.Solved, UnitOfWork, timestamp);
                        if (affectedRows != 1)
                            throw new Exception($"Expected 1 updated alarm row, got {affectedRows} for {alarmDescription}");

                        if (!processingAlarmId.IsNullOrEmpty())
                        {
                            DeleteProcessingAlarm(processingAlarmId);
                        }
                        else
                        {
                            DeleteProcessingAlarmFromAlarmId(alarmId);
                        }
                    }
                    catch (Exception exTr)
                    {
                        inTransaction.Cancel = true;
                        UnitOfWork.Logger.WriteError(exTr, $"Cannot solve the alarm for {alarmDescription}");
                        throw;
                    }
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Error solving alarm and deleting processing alarm");
                throw;
            }
        }

        public void DeleteProcessingAlarm(string processingAlarmId)
        {
            try
            {
                var processingAlarm = TrnModelKey.FromId<M_ALMPKEY>(processingAlarmId, UnitOfWork.Encryptor);
                var affectedItems = M_ALMPDB.Delete(processingAlarm, UnitOfWork);
                if (affectedItems != 1)
                    throw new Exception($"Expected 1 M_ALMP row deleted, got {affectedItems} for processingAlarmId {processingAlarmId}");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error deleting processing alarm {processingAlarmId}");
                throw;
            }
        }

        public void CreateProcessingAlarms(List<DeviceAlarmBaseInfoV1> deviceAlarmInfo)
        {
            try
            {
                if (deviceAlarmInfo.IsNullOrEmpty())
                    return;

                var procAlarms = new List<M_ALMP>();

                foreach (var alarmInfo in deviceAlarmInfo)
                {
                    var alarm = MapAlarmInfo(alarmInfo);
                    procAlarms.Add(alarm);
                }

                M_ALMPDB.BulkInsert(procAlarms, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public AlarmInProgressReferenceV1 CreateProcessingAlarm(DeviceAlarmBaseInfoV1 deviceAlarmInfo)
        {
            if (deviceAlarmInfo == null)
                return null;

            var mseKey = TrnModelKey.FromId<MSEKEY>(deviceAlarmInfo.DeviceId, UnitOfWork.Encryptor);
            var alarm = new M_ALMP()
            {
                IDN = mseKey.IDN,
                KSE = mseKey.KSE,
                KALM = null,
                SRC = deviceAlarmInfo.AlarmSource,
                CAT = deviceAlarmInfo.AlarmCategory,
                TYP = MdmAlarmType.NotDefined,
                VAL = deviceAlarmInfo.AlarmValue,
                SEV = deviceAlarmInfo.AlarmSeverity,
                DTS = deviceAlarmInfo.StartDate,
                DTM = null,
                ALMN = deviceAlarmInfo.AlarmCounter,
                DTN = deviceAlarmInfo.CounterDate,
                SLVN = 0,
                ACFG = deviceAlarmInfo.CurrentConfig,
                UCD = DateTime.Now,
                UPD = DateTime.Now,
                PTAG = null
            };

            _ = M_ALMPDB.Create(alarm, UnitOfWork);

            var result = new AlarmInProgressReferenceV1()
            {
                Id = (new M_ALMPKEY() { IDN = alarm.IDN, KSE = alarm.KSE, TYP = alarm.TYP, VAL = alarm.VAL }).GetId(UnitOfWork.Encryptor),
                ReportingAlarmId = null
            };

            return result;
        }

        public bool IsInsideInstallationTolerance(string warehouseDeviceId, DateTime referenceDate, uint daysOfToleranceAfterInstallation)
        {
            try
            {
                if (warehouseDeviceId == null)
                    throw new Exception("Null warehouse device identifier while checking installation tolerance");

                var mseKey = TrnModelKey.FromId<MSEKEY>(warehouseDeviceId, UnitOfWork.Encryptor);

                var installationInfo = MMUDB.LoadInstallationInfo(mseKey, referenceDate, UnitOfWork);
                if (installationInfo == null)
                    throw new Exception($"Cannot find installation info for device with ID: {warehouseDeviceId} for reference date: {referenceDate.PackDateTimeyyyyMMddHHmmss()}");

                var insideTolerance = installationInfo.DMON >= DateTime.Now.AddDays(-daysOfToleranceAfterInstallation);

                return insideTolerance;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Cannot check installation tolerance on device with ID: {warehouseDeviceId} for reference date: {referenceDate.PackDateTimeyyyyMMddHHmmss()}");
                throw;
            }
        }

        public DateTime? LoadInstallationDate(string warehouseDeviceId, DateTime referenceDate)
        {
            DateTime? result = null;
            try
            {
                var mseKey = TrnModelKey.FromId<MSEKEY>(warehouseDeviceId, UnitOfWork.Encryptor);

                var installationInfo = MMUDB.LoadInstallationInfo(mseKey, referenceDate, UnitOfWork);

                result = installationInfo?.DMON;

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Cannot load installation info for device: {warehouseDeviceId}");
                throw;
            }
        }

        public Dictionary<string, AlarmInProgressV1> GetProcessingAlarms(string idn, IEnumerable<string> deviceIds, MdmAlarmType alarmType, int alarmValue)
        {
            try
            {
                var kseList = deviceIds.Select(item => TrnModelKey.FromId<MSEKEY>(item, UnitOfWork.Encryptor).KSE);
                var alarms = M_ALMPDB.GetProcessingAlarms(idn, kseList, alarmType, alarmValue, UnitOfWork);

                var result = new Dictionary<string, AlarmInProgressV1>();
                alarms.ForEach(item =>
                {
                    var alarm = AlarmV1DbMappingHelper.MapAlarmInProgressV1(item, UnitOfWork.Context);
                    var deviceId = GetDeviceIdFromProcessingAlarmId(alarm.Id);
                    if (!result.ContainsKey(deviceId))
                    {
                        result.Add(deviceId, alarm);
                    }
                });

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int DeleteDailyProcessedAlarmDevicesBefore(DateTime clearBefore)
        {
            try
            {
                var affectedItems = M_ALMDLYDB.DeleteBefore(clearBefore, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool IsManualResolutionRecent(string companyId, Dictionary<string, uint> thresholdDaysByIdn, DateTime manualResolutionDate)
        {
            if (companyId.IsNullOrEmpty())
                return false;

            if (thresholdDaysByIdn.IsNullOrEmpty())
                return false;

            var idn = TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor).IDN;
            if (idn.IsNullOrEmpty())
                return false;

            if (!thresholdDaysByIdn.ContainsKey(idn))
                return false;

            var thresholdDays = thresholdDaysByIdn[idn];
            bool result = manualResolutionDate > DateTime.Now.AddDays(-thresholdDays);

            return result;
        }

        private int DeleteProcessingAlarmFromAlarmId(long alarmId)
        {
            try
            {
                var affectedItems = M_ALMPDB.DeleteFromAlarmId(alarmId, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error deleting processing alarm for alarm Id: {alarmId}");
                throw;
            }
        }

        private M_ALMP MapAlarmInfo(DeviceAlarmBaseInfoV1 alarmInfo)
        {
            var mseKey = TrnModelKey.FromId<MSEKEY>(alarmInfo.DeviceId, UnitOfWork.Encryptor);

            var processingAlarm = new M_ALMP()
            {
                IDN = mseKey.IDN,
                KSE = mseKey.KSE,
                KALM = null,
                SRC = alarmInfo.AlarmSource,
                CAT = alarmInfo.AlarmCategory,
                TYP = MdmAlarmType.NotDefined,
                VAL = alarmInfo.AlarmValue,
                SEV = alarmInfo.AlarmSeverity,
                DTS = alarmInfo.StartDate,
                DTM = null,
                ALMN = alarmInfo.AlarmCounter,
                DTN = alarmInfo.CounterDate,
                SLVN = 0,
                ACFG = alarmInfo.CurrentConfig,
                UCD = DateTime.Now,
                UPD = DateTime.Now,
                PTAG = null
            };

            return processingAlarm;
        }

        public int UpdateLastOccurrenceAndDetectionDate(List<string> alarmIDs)
        {
            try
            {
                if (alarmIDs.IsNullOrEmpty())
                    return 0;

                var almKeys = new List<long>();
                foreach (var alarmID in alarmIDs)
                    almKeys.Add(TrnModelKey.FromId<M_ALMKEY>(alarmID, UnitOfWork.Encryptor).ID);

                int affectedItems = M_ALMODB.UpdateLastOccurrenceAndDetectionDate(almKeys, DateTime.Now, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateProcessingAlarmCounter(string processingAlarmId, int counter, DateTime occurrenceTimestamp)
        {
            try
            {
                if (processingAlarmId.IsNullOrEmpty())
                    return 0;

                var almpKey = TrnModelKey.FromId<M_ALMPKEY>(processingAlarmId, UnitOfWork.Context.Encryptor);

                int affectedItems = M_ALMPDB.UpdateProcessingAlarmCounter(almpKey, counter, occurrenceTimestamp, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int CleanupManuallySolvedAlarms(uint thresholdDays, int maxItems)
        {
            try
            {
                var cleanupCount = M_ALMPDB.CleanupOldItems(thresholdDays, maxItems, UnitOfWork);

                return cleanupCount;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}