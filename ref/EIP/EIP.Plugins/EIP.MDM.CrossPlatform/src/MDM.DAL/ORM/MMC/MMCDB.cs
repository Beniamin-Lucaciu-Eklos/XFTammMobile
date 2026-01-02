using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.MMC
{
    public static partial class MMCDB
    {
        public static MMC Load(MMCKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<MMC>();
                qb.AddFilterClause(key);

                MMC item = qb.Load<MMC>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static MMCEx Load(MdmServiceKind service, MMCKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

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
                qb.AddFilterClause(key, "MMC");
                DateTime dtDefaultSearchValue = DateTime.Now;
                qb.AddParam("DATE12", dtDefaultSearchValue, StringDateMode.yyyyMMddHHmm);

                MMCEx item = qb.Load<MMCEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MMCEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<MMC> Search(TrnModelKeyArrayFilter<MSEKEY> keyMse, TrnModelKeyArrayFilter<UTEKEY> keyUte, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"select * from MMC where 1=1");

                qb.AddFilterClause(keyMse, "MMC");
                qb.AddFilterClause(keyUte, "MMC");

                qb.ApplyTopClause(maxItems);

                List<MMC> items = qb.Search<MMC>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MMC>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<MMCEx> Search(MdmServiceKind service, TrnModelKeyArrayFilter<MMCKEY> keyMmc, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnModelKeyArrayFilter<MSEKEY> keyMse, TrnStringFilter serialNumber, TrnDateTimeFilter installationDate, TrnDateTimeFilter removalDate, TrnStringFilter supplyPointCode, TrnModelKeyArrayFilter<UTEKEY> keyUte, TrnEnumArrayFilter<MdmConnectedEquipmentKind> connectedEquipmentKind, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                if (serialNumber.IsApplicable())
                {
                    qb.Append("select * from (");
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

                DateTime dtSearch = DateTime.Now; //default value
                qb.AddParam("DATE12", dtSearch, StringDateMode.yyyyMMddHHmm);

                qb.AddFilterEqualClause(service, "UTE.KS");
                qb.AddFilterClause(keyMmc, "MMC");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
                qb.AddFilterClause(installationDate, StringDateMode.yyyyMMddHHmm, "MMC.DCON");
                qb.AddFilterClause(removalDate, StringDateMode.yyyyMMddHHmm, "MMC.DCOF");
                qb.AddFilterClause(supplyPointCode, "UTE.CODUTE");
                qb.AddFilterClause(keyUte, "UTE");
                qb.AddFilterClause(connectedEquipmentKind, "MMC.TYC");

                if (serialNumber.IsApplicable())
                {
                    qb.Append(") MMCEX where 1=1");

                    qb.AddFilterClause(serialNumber, "MMCEX.CODMSE");
                }

                qb.ApplyTopClause(maxItems);

                List <MMCEx> items = qb.Search<MMCEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MMCEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static MMC Create(MMC item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                item.KMC = qb.NewId(x => x.Idn(item.IDN).Sequence("MMC").Size(6));

                qb.Append(
                    @"insert into MMC (IDN, KMC, KUT, KSE, KMU, CODMMC, TYC, DCON, DCOF, TEL, OPE, PIN, PUK, UPS, UPD)
                    values (@IDN, @KMC, @KUT, @KSE, @KMU, @CODMMC, @TYC, @DCON, @DCOF, @TEL, @OPE, @PIN, @PUK, @UPS, @UPD)");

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

        public static MMC Update(MMC item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update MMC set KSE = @KSE, KUT = @KUT, DCON = @DCON, DCOF = @DCOF, CODMMC = @CODMMC, TYC = @TYC, TEL = @TEL, OPE = @OPE, PIN = @PIN, PUK = @PUK, UPS = @UPS, UPD = @UPD where IDN = @IDN and KMC = @KMC");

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

        public static int Delete(MMCKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from MMC where 1=1").AddFilterClause(key);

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