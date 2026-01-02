using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx
{
    public partial class M_ALMDB
    {
        public static M_ALMEx Load(M_ALMKEY key, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            qb.Append(QueryLoadSearchForSql(false));
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForOracle(false));
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterClause(key, "M_ALM");

                M_ALMEx item = qb.Load<M_ALMEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
        public static List<M_ALMEx> Search(
            TrnModelKeyArrayFilter<SINFOKEY> sinfoKey, TrnStringArrayFilter deviceSerialNumber,
            TrnStringArrayFilter supplyPointCode, TrnStringArrayFilter hesProtocolCode,
            MdmOrmPhysicalDeliveryPointCategory physicalDeliveryPointsCategory,
            TrnEnumArrayFilter<MdmMeterCategoryForElectricServiceKind> electricMeterCategory,
            TrnEnumArrayFilter<MdmAlarmSource> source, TrnEnumArrayFilter<MdmAlarmStatus> status,
            TrnEnumArrayFilter<MdmAlarmCategory> category,
            TrnIntArrayFilter value, TrnDateTimeFilter startDate,
            TrnBooleanFilter includeActiveAlarmsOnStartDate,
            MdmServiceKind service, bool includeOccurrences, int maxItems, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            qb.Append(QueryLoadSearchForSql(includeOccurrences));
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForOracle(includeOccurrences));
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }               

                qb.AddFilterEqualClause(service, "MSE.KS");

                if (electricMeterCategory.IsApplicable())
                {
                    qb.Append($@" and (" + string.Join(" or ", ORMHelper.GetMeterCategoryForElectricService(electricMeterCategory)) + ")");
                }

                if (startDate.IsApplicable())
                {
                    if (includeActiveAlarmsOnStartDate.IsApplicable() && includeActiveAlarmsOnStartDate.Value.Value == true)
                    {
                        qb.Append(" and ( 1=1 ");

                        qb.AddFilterClause(startDate, StringDateMode.yyyyMMddHHmmss, "M_ALM.DTS");
                        qb.Append($@" or (M_ALM.DTS <= @DTS and M_ALM.DTE between @DTS and @DTE)");
                        qb.Append($@" or (M_ALM.DTS between @DTS and @DTE and M_ALM.DTE between @DTS and @DTE)");
                        qb.Append($@" or ((M_ALM.DTE >= @DTE or M_ALM.DTE is null) and M_ALM.DTS between @DTS and @DTE)");
                        qb.Append($@" or (M_ALM.DTS <= @DTS and (M_ALM.DTE >= @DTE or M_ALM.DTE is null))");

                        qb.AddParam("DTS", startDate.FromValue.Value, StringDateMode.yyyyMMddHHmmss);
                        qb.AddParam("DTE", startDate.ToValue.Value, StringDateMode.yyyyMMddHHmmss);
                        qb.Append(")");
                    }
                    else
                        qb.AddFilterClause(startDate, StringDateMode.yyyyMMddHHmmss, "M_ALM.DTS");
                }

                qb.AddFilterClause(sinfoKey, "MSE");
                qb.AddFilterClause(deviceSerialNumber, "MSE.CODMSE");
                qb.AddFilterClause(supplyPointCode, "UTE.CODUTE");
                qb.AddFilterClause(hesProtocolCode, "XLUT.DL");


                physicalDeliveryPointsCategory.ComposeWhereConditionString(qb);


                qb.AddFilterClause(source, "M_ALM.SRC");
                qb.AddFilterClause(status, "M_ALM.FST");
                qb.AddFilterClause(category, "M_ALM.CAT");
                qb.AddFilterClause(value, "M_ALM.VAL");

                qb.ApplyTopClause(maxItems);

                List<M_ALMEx> item = qb.Search<M_ALMEx>();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static M_ALM Normalize(M_ALM item)
        {
            if (item != null)
            {
                item.UPS = item.UPS.NormalizeUPS();
                item.UPD = item.UPD.NormalizeUPD();
                item.DTS = NormalizeDTS(item.DTS);
                item.UCD = NormalizeUCD(item.UCD);
            }

            return item;
        }

        private static DateTime NormalizeDTS(DateTime dts)
        {
            if (dts == DateTime.MinValue)
                dts = DateTime.Now;

            return dts;
        }

        private static DateTime NormalizeUCD(DateTime ucd)
        {
            if (ucd == DateTime.MinValue)
                ucd = DateTime.Now;

            return ucd;
        }

        public static int UpdateStatusInfo(M_ALMKEY key, MdmAlarmStatus status, long lskid, string ups, DateTime? upd, ITrnUnitOfWork uow, DateTime? endDate = null)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                var endDateQuery = string.Empty;
                if (endDate.HasValue)
                    endDateQuery = ", DTE = @DTE";

                qb = uow.CreateQueryBuilder();

                ups = ups.NormalizeUPS();
                var updn = upd.NormalizeUPD();

                qb.Append(@$"update M_ALM set FST = @FST, UPS = @UPS, UPD = @UPD, LSKID = @LSKID {endDateQuery}
                            where 1=1 ");

                qb.AddFilterClause(key, "M_ALM");
                qb.AddParam("FST", status.GetDbValue());
                qb.AddParam("UPS", ups);
                qb.AddParam("UPD", updn, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("LSKID", lskid);
                if (endDate.HasValue)
                    qb.AddParam("DTE", endDate.Value, StringDateMode.yyyyMMddHHmmss);

                int affectedRows = qb.Execute();
                return affectedRows;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        // Update M_ALM.LOKID only if the new occurrence has a newer timestmamp and increment M_ALM.OCCN in any case.
        public static int SetNewOccurrence(M_ALMO createdOccurrence, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!createdOccurrence.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, createdOccurrence);

                // update the OCCN counter.
                // update the M_ALM.LOKID only if the new occurrence has a DTO greater than the current one
                qb = uow.CreateQueryBuilder();
                qb.Append(@"update alm
                            set alm.LOKID = case 
                                              when almo.DTO < @DTNEWOCCUR then @NEWOCCURID
			                                  else alm.LOKID
			                                end,
                                alm.OCCN = alm.OCCN + 1
                            from M_ALMO as almo inner join M_ALM as alm on alm.ID = almo.ID and alm.LOKID = almo.KID
                            where alm.ID = @ID");

                qb.AddParam("DTNEWOCCUR", createdOccurrence.DTO, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("NEWOCCURID", createdOccurrence.KID);
                qb.AddParam("ID", createdOccurrence.ID);

                int affectedRows = qb.Execute();

                if (affectedRows != 1)
                {
                    throw new Exception($"Unexpected number of alarms updates for a new alarm occurence: {affectedRows}");
                }

                return affectedRows;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static M_ALM Create(M_ALM alarm, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("insert into M_ALM (IDN, KSE, SRC, CAT, TYP, VAL, SEV, DTS, DTE, FST, LOKID, LSKID, OCCN, ACFG, UCD, UPS, UPD) output inserted.* values (@IDN, @KSE, @SRC, @CAT, @TYP, @VAL, @SEV, @DTS, @DTE, @FST, @LOKID, @LSKID, @OCCN, @ACFG, @UCD, @UPS, @UPD)");
                qb.AddParams(alarm);
                var createdItem = qb.ExecuteWithOutput<M_ALM>().First();

                return createdItem;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public static int UpdateReferences(M_ALMKEY alarmKey, M_ALMS alarmStatus, M_ALMO alarmOccurrence, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update M_ALM 
                            set LOKID = @LOKID, LSKID = @LSKID, FST = @FST 
                            where 1=1 ");

                qb.AddFilterClause(alarmKey, "M_ALM");
                qb.AddParam("LOKID", alarmOccurrence.KID);
                qb.AddParam("LSKID", alarmStatus.KID);
                qb.AddParam("FST", alarmStatus.FST);
                int affectedItems = qb.Execute();

                return affectedItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int UpdateLastStatusReference(long alarmId, long alarmStatusId, MdmAlarmStatus alarmStatus, IMdmUnitOfWork uow, DateTime? endDate = null)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                if (alarmStatus == MdmAlarmStatus.Solved && endDate.HasValue)
                {
                    qb.Append(@"update M_ALM 
                            set LSKID = @LSKID, FST = @FST, DTE = @DTE 
                            where ID = @ID ");
                    qb.AddParam("DTE", endDate.Value.ToString("yyyyMMddHHmmss"));
                }
                else
                {
                    qb.Append(@"update M_ALM 
                            set LSKID = @LSKID, FST = @FST 
                            where ID = @ID ");
                }

                qb.AddParam("ID", alarmId);
                qb.AddParam("LSKID", alarmStatusId);
                qb.AddParam("FST", alarmStatus);
                int affectedItems = qb.Execute();

                return affectedItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }
    }
}