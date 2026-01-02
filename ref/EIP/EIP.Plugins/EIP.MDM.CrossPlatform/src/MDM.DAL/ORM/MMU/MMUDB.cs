using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.MMU
{
    public static partial class MMUDB
    {
        public static MMU Load(MMUKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<MMU>();
                qb.AddFilterClause(key);

                MMU item = qb.Load<MMU>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }
        public static List<MMU> SearchByDate(MSEKEY mseKey, DateTime referenceDate, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<MMU>();
                qb.Append(" and IDN = @IDN and KSE = @KSE and @referenceDate between DMON and DMOF");
                qb.AddParam("IDN", mseKey.IDN);
                qb.AddParam("KSE", mseKey.KSE);
                qb.AddParam("referenceDate", referenceDate.ToString("yyyyMMdd"));

                var items = qb.Search<MMU>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static MMUEx Load(MdmServiceKind service, MMUKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            qb.Append(QueryLoadSearchForSql());
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForOracle());
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterEqualClause(service, "UTE.KS");
                qb.AddFilterClause(key, "MMU");

                MMUEx item = qb.Load<MMUEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MMUEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static MMUEx LoadForInternal(MdmServiceKind service, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, string supplyPointCode, string meterSerialNumber, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"select MMU.IDN, MMU.KMU, MMU.KUT, MMU.KSE, MMU.DMON, MMU.DMOF      
                    from UTE
                    inner join SINFO on SINFO.IDN = UTE.IDN
	                inner join (
		                select MMU.IDN, MMU.KUT, max(MMU.KMU) KMU from MMU where @DATE8 between MMU.DMON and MMU.DMOF group by MMU.IDN, MMU.KUT
	                ) MMU_ULT on MMU_ULT.IDN = UTE.IDN and MMU_ULT.KUT = UTE.KUT
	                inner join MMU on MMU.IDN = MMU_ULT.IDN and MMU.KMU = MMU_ULT.KMU
                    inner join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE and MSE.TYP is null
                    where 1=1");

                qb.AddFilterEqualClause(service, "UTE.KS");
                qb.AddFilterEqualClause(service, "MSE.KS");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterEqualClause(supplyPointCode, "UTE.CODUTE");
                qb.AddFilterEqualClause(meterSerialNumber, "MSE.CODMSE");

                DateTime dtSearch = DateTime.Now; //default value
                qb.AddParam("DATE8", dtSearch, StringDateMode.yyyyMMdd);

                MMUEx item = qb.Load<MMUEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MMUEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<MMU> Search(TrnModelKeyArrayFilter<MSEKEY> keyMse, TrnModelKeyArrayFilter<UTEKEY> keyUte, TrnStringArrayFilter codute, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                string query = codute.IsApplicable() ? @"select MMU.* from UTE inner join MMU on UTE.IDN=MMU.IDN and UTE.KUT=MMU.KUT where 1=1" : @"select * from MMU where 1=1";

                qb.Append(query);

                if (codute.IsApplicable())
                    qb.AddFilterClause(codute, "UTE.CODUTE");

                qb.AddFilterClause(keyMse, "MMU");
                qb.AddFilterClause(keyUte, "MMU");

                qb.ApplyTopClause(maxItems);

                List<MMU> items = qb.Search<MMU>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MMU>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<MMU> Search(TrnModelKeyArrayFilter<MSEKEY> keyMse, TrnModelKeyArrayFilter<UTEKEY> keyUte, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"select * from MMU where 1=1");

                qb.AddFilterClause(keyMse, "MMU");
                qb.AddFilterClause(keyUte, "MMU");

                qb.ApplyTopClause(maxItems);

                List<MMU> items = qb.Search<MMU>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MMU>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<MMUEx> Search(MdmServiceKind service, TrnModelKeyArrayFilter<MMUKEY> keyMmu, TrnModelKeyArrayFilter<SINFOKEY> keySinfo,
                                            TrnStringFilter companyDescription, TrnStringFilter serialNumber, TrnEnumArrayFilter<MdmMeterKind> kind,
                                            TrnDateTimeFilter installationDate, TrnDateTimeFilter removalDate, TrnDateTimeFilter enrollmentDate,
                                            TrnDateTimeFilter existenceDate, TrnStringFilter supplyPointCode, TrnModelKeyArrayFilter<UTEKEY> keyUte,
                                            TrnModelKeyArrayFilter<MSEKEY> keyMse, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                //TODO: filters to implement: enrollmentDate

                qb = uow.CreateQueryBuilder();

                if (kind.IsApplicable())
                {
                    qb.Append("select * from ( ");
                }

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            qb.Append(QueryLoadSearchForSql());
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForOracle());
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterEqualClause(service, "UTE.KS");
                qb.AddFilterClause(keyMmu, "MMU");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
                qb.AddFilterClause(serialNumber, "MSE.CODMSE");
                qb.AddFilterClause(installationDate, StringDateMode.yyyyMMdd, "MMU.DMON");
                qb.AddFilterClause(removalDate, StringDateMode.yyyyMMdd, "MMU.DMOF");
                // NOTE: TBD
                //qb.AddFilterClause(enrollmentDate, StringDateMode.yyyyMMdd, "MMU.DTL");
                if (existenceDate.IsApplicable())
                {
                    if (existenceDate.Mode == TrnFilterMode.GreaterOrEqual)
                    {
                        qb.AddLine("and (MMU.DMOF >= @EXISTDATE8 or MMU.DMOF is null) and MMU.DMON <= @EXISTDATE8");
                        qb.AddParam("EXISTDATE8", existenceDate.Value.Value, StringDateMode.yyyyMMdd);
                    }
                    else if (existenceDate.Mode == TrnFilterMode.LesserOrEqual)
                    {
                        qb.AddLine("and MMU.DMON <= @EXISTDATE8");
                        qb.AddParam("EXISTDATE8", existenceDate.Value.Value, StringDateMode.yyyyMMdd);
                    }
                    else if (existenceDate.Mode == TrnFilterMode.Between)
                    {
                        qb.AddLine("and MMU.DMOF >= @EXISTFROMDATE8 and MMU.DMON <= @EXISTTODATE8");
                        qb.AddParam("EXISTFROMDATE8", existenceDate.FromValue.Value, StringDateMode.yyyyMMdd);
                        qb.AddParam("EXISTTODATE8", existenceDate.ToValue.Value, StringDateMode.yyyyMMdd);
                    }
                }
                qb.AddFilterClause(supplyPointCode, "UTE.CODUTE");
                qb.AddFilterClause(keyUte, "UTE");
                qb.AddFilterClause(keyMse, "MSE");

                if (kind.IsApplicable())
                {
                    qb.Append(") MMUEX where 1=1");

                    qb.AddFilterClause(kind, "MMUEX.METER_KIND");
                }

                qb.ApplyTopClause(maxItems);

                List<MMUEx> items = qb.Search<MMUEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MMUEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<MMUEx> DistinctDeviceBrandModel(TrnStringArrayFilter idnItems, TrnEnumArrayFilter<MdmServiceKind> services, bool useSemicolon, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            string separationStr = useSemicolon ? "';'" : "' '";

            try
            {
                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildDistinctDeviceBrandModelForSql(idnItems, services, qb, separationStr);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildDistinctDeviceBrandModelForOracle(idnItems, services, qb, separationStr);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.ApplyTopClause(maxItems);

                List<MMUEx> items = qb.Search<MMUEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MMUEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<MMUEx> DistinctDeviceBrand(TrnStringArrayFilter idnItems, TrnEnumArrayFilter<MdmServiceKind> services, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    select * from (
                    select coalesce(MSE.MAM, MMU.MAM) as MAM, UTE.KS
                    from MMU
                    inner join SINFO on SINFO.IDN = MMU.IDN
                    inner join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT
                    left join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE and MSE.TYP is null
                    where 1=1");

                qb.AddFilterClause(idnItems, "SINFO.IDN");
                qb.AddFilterClause(services, "UTE.KS");

                qb.Append($@"
                    ) MMUEX
                    where MAM is not null
                    group by KS, MAM
                    order by KS, MAM");

                qb.ApplyTopClause(maxItems);

                List<MMUEx> items = qb.Search<MMUEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MMUEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<MMUEx> DistinctDeviceModel(TrnStringArrayFilter idnItems, TrnEnumArrayFilter<MdmServiceKind> services, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    select * from (
                    select coalesce(MSE.MOM, MMU.MOM) as MOM, UTE.KS
                    from MMU
                    inner join SINFO on SINFO.IDN = MMU.IDN
                    inner join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT
                    left join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE and MSE.TYP is null
                    where 1=1");

                qb.AddFilterClause(idnItems, "SINFO.IDN");
                qb.AddFilterClause(services, "UTE.KS");

                qb.Append($@"
                    ) MMUEX
                    where MOM is not null
                    group by KS, MOM
                    order by KS, MOM");

                qb.ApplyTopClause(maxItems);

                List<MMUEx> items = qb.Search<MMUEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MMUEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static MMUInstallation LoadInstallationInfo(MSEKEY mseKey, DateTime referenceDate, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"select top(1) IDN, KSE, DMON, DMOF
                            from MMU
                            where MMU.IDN = @IDN and MMU.KSE = @KSE
                            and @DTEVENT between MMU.DMON and MMU.DMOF
                            order by DMOF desc");

                qb.AddParam("IDN", mseKey.IDN);
                qb.AddParam("KSE", mseKey.KSE);
                qb.AddParam("DTEVENT", referenceDate.ToString("yyyyMMdd"));

                var mmuInfo = qb.Load<MMUInstallation>();

                return mmuInfo;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static MMU Create(MMU item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                item.KMU = qb.NewId(x => x.Idn(item.IDN).Sequence("MMU").Size(6));

                qb.Append(
                    @"insert into MMU (IDN, KMU, KUT, KSE, DMON, DMOF, CODMSE, MAM, MOM, FMS, CLM, POI, POM, NCM, NDM, PRT, TEL, TELD, OPE, FTYM, IDTLT,UPS, UPD, KTM, DTL)
                    values (@IDN, @KMU, @KUT, @KSE, @DMON, @DMOF, @CODMSE, @MAM, @MOM, @FMS, @CLM, @POI, @POM, @NCM, @NDM, @PRT, @TEL, @TELD, @OPE, @FTYM, @IDTLT, @UPS, @UPD, @KTM, @DTL)");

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

        public static MMU Update(MMU item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update MMU set CODMSE = @CODMSE, DMON = @DMON, DMOF = @DMOF, CLM = @CLM, MAM = @MAM, MOM = @MOM, NCM = @NCM, POI = @POI, POM = @POM, PRT = @PRT, IDTLT = @IDTLT, KTM = @KTM, UPS = @UPS, IPA = @IPA, IPP = @IPP, TEL = @TEL, INDFIS = @INDFIS, FCM = @FCM, UPD = @UPD where IDN = @IDN and KMU = @KMU ");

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

        public static int Delete(MMUKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from MMU where 1=1").AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }
    }
}