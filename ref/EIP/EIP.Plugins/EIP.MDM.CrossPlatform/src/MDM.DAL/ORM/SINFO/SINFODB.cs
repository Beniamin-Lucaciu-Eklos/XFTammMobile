using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO
{
    public static class SINFODB
    {
        public static SINFO Load(SINFOKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<SINFO>();
                qb.AddFilterClause(key);

                SINFO item = qb.Load<SINFO>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<SINFO> LoadAll(ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<SINFO>();

                List<SINFO> items = qb.Search<SINFO>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<SINFO>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<SINFO> Search(TrnStringArrayFilter idn, TrnStringArrayFilter idnex, TrnStringArrayFilter disco, TrnStringFilter idh, TrnStringFilter dne1, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                string query = @"select distinct SINFO.IDN, SINFO.IDNEX, SINFO.DNE1, SINFO.DISCO, SINFO.LNG, SINFO.LHC, SINFO.TMZ, SINFO.OFG, SINFO.OFE, SINFO.OFH from SINFO";
                if (idh.IsApplicable())
                    query = $"{query} inner join SINFOH on SINFO.IDN = SINFOH.IDN";

                query = $"{query} where 1=1";

                qb.Append(query);

                qb.AddFilterClause(idh, "SINFOH.IDH");
                qb.AddFilterClause(idn, "SINFO.IDN");
                qb.AddFilterClause(idnex, "SINFO.IDNEX");
                qb.AddFilterClause(disco, "SINFO.DISCO");
                qb.AddFilterClause(dne1, "SINFO.DNE1", DbType.String);

                qb.ApplyTopClause(maxItems);

                List<SINFO> items = qb.Search<SINFO>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<SINFO>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static SINFO Create(SINFO item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("insert into SINFO (IDN, DNE1, IDNEX, DISCO, LNG, TMZ, LHC, OFG, OFE, OFH) values (@IDN, @DNE1, @IDNEX, @DISCO, @LNG, @TMZ, @LHC, @OFG, @OFE, @OFH)");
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

        public static SINFO Update(SINFO item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("update SINFO set DNE1 = @DNE1, IDNEX = @IDNEX, DISCO = @DISCO, LNG = @LNG, TMZ = @TMZ, LHC = @LHC, OFG = @OFG, OFE = @OFE, OFH = @OFH where IDN = @IDN");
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

        public static string GetIDNFilter(string idh, string idn, string tableName)
        {
            StringBuilder res = new StringBuilder();

            if (idh.IsNullOrWhiteSpace() && !idn.IsNullOrWhiteSpace())
            {
                res.Append(string.Format(@" AND {0}.IDN = '" + idn.Replace("'", "''") + "'", tableName));
            }
            else
            {
                res.Append(string.Format(@" AND {0}.IDN IN (
                select distinct SINFO.IDN
                from SINFO
                inner join SINFOH on SINFOH.IDN = SINFO.IDN
                inner join SINFOC on SINFOC.IDH = SINFOH.IDH and SINFOH.IDH = '{1}'", tableName, idh.Replace("'", "''")));

                if (!idn.IsNullOrWhiteSpace())
                    res.Append(" AND SINFO.IDN = '" + idn.Replace("'", "''") + "'");

                res.Append(" ) ");
            }

            return res.ToString();
        }

        public static int Delete(SINFOKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from SINFO where 1=1").AddFilterClause(key);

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