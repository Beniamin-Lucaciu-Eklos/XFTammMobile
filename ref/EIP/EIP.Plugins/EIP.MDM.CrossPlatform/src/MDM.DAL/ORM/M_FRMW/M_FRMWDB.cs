using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_FRMW
{
    public partial class M_FRMWDB
    {
        public static M_FRMW Load(M_FRMWKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_FRMW>();
                qb.AddFilterClause(key);

                M_FRMW item = qb.Load<M_FRMW>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_FRMWEx LoadforExtended(M_FRMWKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearchforExtended());

                qb.AddFilterClause(key, "M_FRMW");

                M_FRMWEx item = qb.Load<M_FRMWEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_FRMW> Search(TrnModelKeyArrayFilter<M_FRMWKEY> keyFrmw, TrnStringFilter fileName, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            List<M_FRMW> items = new List<M_FRMW>();

            try
            {
                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                qb.Append($@" select M_FRMW.* from M_FRMW where 1=1");

                if (keyFrmw.IsApplicable())
                    qb.AddFilterClause(keyFrmw, "M_FRMW");
                else
                    qb.AddFilterClause(keySinfo, "M_FRMW");

                qb.AddFilterClause(fileName, "M_FRMW.FLN");

                qb.ApplyTopClause(maxItems);
                items = qb.Search<M_FRMW>();

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_FRMW>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_FRMWEx> SearchforExtended(TrnModelKeyArrayFilter<M_FRMWKEY> keyFrmw, TrnStringFilter fileName, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringFilter description, TrnStringFilter addInfo, TrnStringFilter firmwareId, TrnEnumArrayFilter<MdmDeviceFirmwareStatus> status, TrnStringArrayFilter protocol, TrnEnumArrayFilter<MdmServiceKind> service, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            List<M_FRMWEx> items = new List<M_FRMWEx>();

            try
            {
                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                qb.Append(QueryLoadSearchforExtended());

                qb.AddFilterClause(keyFrmw, "M_FRMW");
                qb.AddFilterClause(fileName, "M_FRMW.FLN");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
                qb.AddFilterClause(description, "M_FRMW.DES", DbType.String);
                qb.AddFilterClause(addInfo, "M_FRMW.INF");
                qb.AddFilterClause(firmwareId, "M_FRMW.IDFW");
                qb.AddFilterClause(status, "M_FRMW.FST");
                qb.AddFilterClause(protocol, "XLUT.DL");
                qb.AddFilterClause(service, "XLUT.LKS");

                qb.ApplyTopClause(maxItems);
                items = qb.Search<M_FRMWEx>();

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_FRMWEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static string QueryLoadSearchforExtended()
        {
            StringBuilder query = new StringBuilder();

            query.Append($@" select M_FRMW.IDN, M_FRMW.FLN, M_FRMW.IDFW, M_FRMW.DES, M_FRMW.FST, M_FRMW.DAT, M_FRMW.PRT
                    , M_FRMW.INFO, M_FRMW.UCD, M_FRMW.UPD, M_FRMW.UPS, M_FRMW.UHD, SINFO.DNE1, XLUT.LKS
                    from M_FRMW 
                    inner join SINFO on SINFO.IDN = M_FRMW.IDN
                    inner join XLUT on XLUT.DL = M_FRMW.PRT and LUT = 'PRT'
                    where 1=1");

            return query.ToString();
        }

        public static M_FRMW Create(M_FRMW item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"insert into M_FRMW (IDN, FLN, IDFW, DES, FST, DAT, PRT, INFO, UCD, UPD, UPS, FHD) values (@IDN, @FLN, @IDFW, @DES, @FST, @DAT, @PRT, @INFO, @UCD, @UPD, @UPS, 'X')");

                qb.AddParams(item);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                throw;
            }
        }

        public static M_FRMW UpdateforDeviceFirmwareEdit(M_FRMW item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_FRMW set DES = @DES, PRT = @PRT, INFO = @INFO, UPD = @UPD, UPS = @UPS, FHD = @FHD where IDN = @IDN and FLN = @FLN and FST = '{MdmDeviceFirmwareStatus.Enabled.GetDbValue()}' ");

                qb.AddParams(item);

                int affectedRowsCount = qb.Execute();
                if (affectedRowsCount != 1)
                    return null;

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb, item);
                throw;
            }
        }

        public static M_FRMW UpdateStatus(M_FRMW item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update M_FRMW set FST = @FST, UPS = @UPS, UPD = @UPD, FHD = 'X' where IDN = @IDN and FLN = @FLN");

                qb.AddParams(item);

                int affectedRowsCount = qb.Execute();
                if (affectedRowsCount != 1)
                    return null;

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb, item);
                throw;
            }
        }

        public static int UpdateAfterHesAlignment(M_FRMW_ALIGN_INFO item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            UpdateAfterHesAlignmentForSql(qb);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            UpdateAfterHesAlignmentForOracle(qb);
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }
                qb.AddParams(item);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_FRMW> MarkToAlign(string marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        return MarkToAlignForSql(marker, maxItems, qb);
                    case TrnDatabaseKind.Oracle:
                        return MarkToAlignForOracle(marker, maxItems, qb);
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int Unmark(List<string> markers, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_FRMW set PTAG = null where PTAG in ('{string.Join("','", markers)}') ");

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(string cleanupMarker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_FRMW set PTAG = null where PTAG <= '{cleanupMarker}' ");

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }
    }
}
