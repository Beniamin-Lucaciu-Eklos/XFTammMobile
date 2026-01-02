using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO
{
    public static class SINFOCDB
    {
        public static SINFOC Load(SINFOCKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<SINFOC>();
                qb.AddFilterClause(key);

                SINFOC item = qb.Load<SINFOC>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<SINFOCEx> Search(string idhMaster, TrnStringArrayFilter idh, TrnStringArrayFilter idnItems, TrnEnumArrayFilter<MdmCompanyProfileKind> tyco, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                if (uow.Context.Data.Settings.DatabaseKind == TrnDatabaseKind.SqlServer)
                {
                    string idhQuery = null;
                    if (idhMaster.IsNullOrWhiteSpace())
                    {
                        idhQuery = "select IDH from SINFOC";
                    }
                    else
                    {
                        idhQuery = $"select distinct SINFOC.IDH as IDH from (select IDN from SINFOH where IDH = {idhMaster.GetParamValue()}) as child inner join SINFOH on child.IDN = SINFOH.IDN inner join SINFOC on SINFOH.IDH = SINFOC.IDH and SINFOC.TYCO='C' union select {idhMaster.GetParamValue()} as IDH";
                    }

                    qb.Append(
                        $@"select SINFOC.IDH, SINFOC.DHIE, SINFOC.TYCO, count(*) NCOMP
                    from SINFOC
                    inner join SINFOH on SINFOH.IDH = SINFOC.IDH
                    where SINFOC.IDH in ({idhQuery})");

                    qb.AddFilterClause(tyco, "SINFOC.TYCO");
                    qb.AddFilterClause(idh, "SINFOC.IDH");
                    qb.AddFilterClause(idnItems, "SINFOH.IDN");

                    qb.AddLine("group by SINFOC.IDH, SINFOC.DHIE, SINFOC.TYCO");
                }
                else if (uow.Context.Data.Settings.DatabaseKind == TrnDatabaseKind.Oracle)
                {
                    string idhQuery = null;
                    if (idhMaster.IsNullOrWhiteSpace())
                    {
                        idhQuery = "select IDH from SINFOC";
                    }
                    else
                    {
                        idhQuery = $"select distinct SINFOC.IDH as IDH from (select IDN from SINFOH where IDH = {idhMaster.GetParamValue()}) child inner join SINFOH on child.IDN = SINFOH.IDN inner join SINFOC on SINFOH.IDH = SINFOC.IDH and SINFOC.TYCO='C' union select {idhMaster.GetParamValue()} as IDH from dual";
                    }

                    qb.Append(
                        $@"select SINFOC.IDH, SINFOC.DHIE, SINFOC.TYCO, count(*) as NCOMP
                    from SINFOC
                    inner join SINFOH on SINFOH.IDH = SINFOC.IDH
                    where SINFOC.IDH in ({idhQuery})");

                    qb.AddFilterClause(tyco, "SINFOC.TYCO");
                    qb.AddFilterClause(idh, "SINFOC.IDH");
                    qb.AddFilterClause(idnItems, "SINFOH.IDN");

                    qb.AddLine("group by SINFOC.IDH, SINFOC.DHIE, SINFOC.TYCO");
                }
                else
                {
                    throw new NotImplementedException($"Database Kind {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.ApplyTopClause(maxItems);

                List<SINFOCEx> items = qb.Search<SINFOCEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<SINFOC>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static SINFOC Create(SINFOC item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                item.IDH = qb.NewId(x => x.Idn(null).Sequence("SINFOC").Size(2));

                qb.Append("insert into SINFOC (IDH, DHIE, TYCO) values (@IDH, @DHIE, @TYCO)");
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

        public static SINFOC Update(SINFOC item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update SINFOC set DHIE = @DHIE, TYCO = @TYCO where IDH = @IDH");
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

        public static int Delete(SINFOCKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(@"delete from SINFOC where 1=1").AddFilterClause(key);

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