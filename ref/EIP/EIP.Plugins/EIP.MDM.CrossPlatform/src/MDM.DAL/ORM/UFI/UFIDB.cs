using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTU;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM
{
    public static partial class UFIDB
    {
        public static UFIEx Load(UFIKEY key, ITrnUnitOfWork uow)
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
                            qb.Append(QueryLoadSearchForSql(false, false));
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForOracle(false, false));
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterClause(key, "UFI");

                UFIEx item = qb.Load<UFIEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static UFIEx LoadJoinUTU(UTUKEY key, ITrnUnitOfWork uow)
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
                            qb.Append(QueryLoadSearchForSql(true, false));
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForOracle(true, false));
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterClause(key, "UTU");

                UFIEx item = qb.Load<UFIEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static UFI LoadJoinUTU(UFIKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(@"
                    select UFI.*
                    from UFI 
                    inner join UTU on UTU.IDN = UFI.IDN and UTU.KUF = UFI.KUF");

                qb.AddFilterClause(key, "UFI");

                UFI item = qb.Load<UFI>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<UFI>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<UFIEx> Search(TrnModelKeyArrayFilter<UFIKEY> key, TrnStringArrayFilter codufi, TrnStringFilter description, TrnStringFilter cf, TrnDateTimeFilter dtin, TrnStringFilter nom, TrnStringFilter cog, TrnEnumArrayFilter<MdmCustomerKind> ftu, TrnStringFilter tel, TrnStringFilter eml, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringArrayFilter dne1, TrnStringArrayFilter codute, TrnStringFilter ind, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                bool useSubquery = description.IsApplicable() || ind.IsApplicable();

                if (useSubquery)
                {
                    qb.Append("select * from (");
                }

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            qb.Append(QueryLoadSearchForSql(codute.IsApplicable(), ind.IsApplicable()));
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForOracle(codute.IsApplicable(), ind.IsApplicable()));
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterClause(key, "UFI");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(codufi, "UFI.CODUFI");
                qb.AddFilterClause(cf, "UFI.CF");
                qb.AddFilterClause(dtin, StringDateMode.yyyyMMdd, "UFI.DTIN");
                qb.AddFilterClause(nom, "UFI.NOM");
                qb.AddFilterClause(cog, "UFI.COG");
                qb.AddFilterClause(ftu, "UFI.FTU");
                qb.AddFilterClause(tel, "UFI.TEL");
                qb.AddFilterClause(eml, "UFI.EML");

                if (codute.IsApplicable() || ind.IsApplicable())
                {
                    qb.AddFilterClause(codute, "UTE.CODUTE");
                }

                if (useSubquery)
                {
                    qb.Append(") UFIEX where 1=1");
                    qb.AddFilterClause(description, "UFIEX.DESCR");
                    qb.AddFilterClause(ind, "UFIEX.ADDR");
                }

                qb.ApplyTopClause(maxItems);

                List<UFIEx> items = qb.Search<UFIEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<UFI>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }       

        public static UFI Create(UFI item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                item.KUF = qb.NewId(x => x.Idn(item.IDN).Sequence("UFI").Size(6));

                qb.Append("insert into UFI (IDN, KUF, CODUFI, RAG, NOM, COG, CF, FST, FTU, DTIN, TEL, EML, NTE) values (@IDN, @KUF, @CODUFI, @RAG, @NOM, @COG, @CF, @FST, @FTU, @DTIN, @TEL, @EML, @NTE)");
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

        public static UFI Update(UFI item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update UFI set CODUFI = @CODUFI, RAG = @RAG, NOM = @NOM, COG = @COG, CF = @CF, FST = @FST, FTU = @FTU, DTIN = @DTIN, TEL = @TEL, EML = @EML, NTE = @NTE where IDN = @IDN and KUF = @KUF");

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

        public static int Delete(UFIKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(@"delete from UFI where 1=1").AddFilterClause(key);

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
