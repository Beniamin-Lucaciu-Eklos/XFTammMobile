using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx
{
    public static partial class M_ELPQDB
    {
        public static M_ELPQ Load(M_ELPQKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_ELPQ>();
                qb.AddFilterClause(key);

                M_ELPQ item = qb.Load<M_ELPQ>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }
        public static M_ELPQ Create(M_ELPQ item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_ELPQ (CODMSE, IDTLT, DTQ, TYPQ, DTE, RSRC, TMZ, H0015,H0030,H0045,H0100,H0115,H0130,H0145,H0200,H0215,H0230,H0245,H0300,H0315,H0330,H0345,H0400,H0415,H0430,H0445,H0500,H0515,H0530,H0545,H0600,H0615,H0630,H0645,H0700,H0715,H0730,H0745,H0800,H0815,H0830,H0845,H0900,H0915,H0930,H0945,H1000,H1015,H1030,H1045,H1100,H1115,H1130,H1145,H1200,H1215,H1230,H1245,H1300,H1315,H1330,H1345,H1400,H1415,H1430,H1445,H1500,H1515,H1530,H1545,H1600,H1615,H1630,H1645,H1700,H1715,H1730,H1745,H1800,H1815,H1830,H1845,H1900,H1915,H1930,H1945,H2000,H2015,H2030,H2045,H2100,H2115,H2130,H2145,H2200,H2215,H2230,H2245,H2300,H2315,H2330,H2345,H2400,H2415,H2430,H2445,H2500,C0015,C0030,C0045,C0100,C0115,C0130,C0145,C0200,C0215,C0230,C0245,C0300,C0315,C0330,C0345,C0400,C0415,C0430,C0445,C0500,C0515,C0530,C0545,C0600,C0615,C0630,C0645,C0700,C0715,C0730,C0745,C0800,C0815,C0830,C0845,C0900,C0915,C0930,C0945,C1000,C1015,C1030,C1045,C1100,C1115,C1130,C1145,C1200,C1215,C1230,C1245,C1300,C1315,C1330,C1345,C1400,C1415,C1430,C1445,C1500,C1515,C1530,C1545,C1600,C1615,C1630,C1645,C1700,C1715,C1730,C1745,C1800,C1815,C1830,C1845,C1900,C1915,C1930,C1945,C2000,C2015,C2030,C2045,C2100,C2115,C2130,C2145,C2200,C2215,C2230,C2245,C2300,C2315,C2330,C2345,C2400,C2415,C2430,C2445,C2500,PTAG) 
                    values (@CODMSE, @IDTLT, @DTQ, @TYPQ, @DTE, @RSRC, @TMZ, @H0015,@H0030,@H0045,@H0100,@H0115,@H0130,@H0145,@H0200,@H0215,@H0230,@H0245,@H0300,@H0315,@H0330,@H0345,@H0400,@H0415,@H0430,@H0445,@H0500,@H0515,@H0530,@H0545,@H0600,@H0615,@H0630,@H0645,@H0700,@H0715,@H0730,@H0745,@H0800,@H0815,@H0830,@H0845,@H0900,@H0915,@H0930,@H0945,@H1000,@H1015,@H1030,@H1045,@H1100,@H1115,@H1130,@H1145,@H1200,@H1215,@H1230,@H1245,@H1300,@H1315,@H1330,@H1345,@H1400,@H1415,@H1430,@H1445,@H1500,@H1515,@H1530,@H1545,@H1600,@H1615,@H1630,@H1645,@H1700,@H1715,@H1730,@H1745,@H1800,@H1815,@H1830,@H1845,@H1900,@H1915,@H1930,@H1945,@H2000,@H2015,@H2030,@H2045,@H2100,@H2115,@H2130,@H2145,@H2200,@H2215,@H2230,@H2245,@H2300,@H2315,@H2330,@H2345,@H2400,@H2415,@H2430,@H2445,@H2500,@C0015,@C0030,@C0045,@C0100,@C0115,@C0130,@C0145,@C0200,@C0215,@C0230,@C0245,@C0300,@C0315,@C0330,@C0345,@C0400,@C0415,@C0430,@C0445,@C0500,@C0515,@C0530,@C0545,@C0600,@C0615,@C0630,@C0645,@C0700,@C0715,@C0730,@C0745,@C0800,@C0815,@C0830,@C0845,@C0900,@C0915,@C0930,@C0945,@C1000,@C1015,@C1030,@C1045,@C1100,@C1115,@C1130,@C1145,@C1200,@C1215,@C1230,@C1245,@C1300,@C1315,@C1330,@C1345,@C1400,@C1415,@C1430,@C1445,@C1500,@C1515,@C1530,@C1545,@C1600,@C1615,@C1630,@C1645,@C1700,@C1715,@C1730,@C1745,@C1800,@C1815,@C1830,@C1845,@C1900,@C1915,@C1930,@C1945,@C2000,@C2015,@C2030,@C2045,@C2100,@C2115,@C2130,@C2145,@C2200,@C2215,@C2230,@C2245,@C2300,@C2315,@C2330,@C2345,@C2400,@C2415,@C2430,@C2445,@C2500,@PTAG)");

                qb.AddParams(item);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);

                if (uow.Context.Data.IsUniqueConstraintViolatedException(ex))
                    return item;
                else
                    throw;
            }
        }

        public static void BulkInsert(List<M_ELPQ> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.BulkInsert(items, b => b.TargetTable("M_ELPQ"));
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, null);
                throw;
            }
        }

        public static int MarkNewItems(long marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

                qb.Append($@"update {queryMaxItems} M_ELPQ set PTAG = @PTAG where PTAG IS NULL ");

                qb.AddParam("PTAG", marker);

                return qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ELPQ>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_ELPQRaw> GetMarkedItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                qb.Append(@$"
                    select distinct 
                        M_ELPQ.CODMSE, M_ELPQ.IDTLT, M_ELPQ.DTQ, M_ELPQ.TYPQ, M_ELPQ.DTE, M_ELPQ.RSRC, M_ELPQ.TMZ,
                        coalesce(MSE_IDTLT.KSE, MSE_CODMSE.KSE, @NOKEY) KSE, coalesce(SINFO_IDTLT.IDN, SINFO_CODMSE.IDN, @NOIDN) IDN,
                        {string.Join(",", M_ILPQHelper.loadProfileValues.Select(tt => "M_ELPQ." + tt))} 
                    from M_ELPQ 
                    left join MSE MSE_CODMSE on MSE_CODMSE.CODMSE = M_ELPQ.CODMSE 
                    left join SINFO SINFO_CODMSE on MSE_CODMSE.IDN = SINFO_CODMSE.IDN
                    left join MSE MSE_IDTLT on MSE_IDTLT.IDTLT = M_ELPQ.IDTLT
                    left join SINFO SINFO_IDTLT on MSE_IDTLT.IDN = SINFO_IDTLT.IDN
                    where M_ELPQ.PTAG = @PTAG;
                    ");

                qb.AddParam("PTAG", marker);
                qb.AddParam("NOIDN", ORMConstants.IDNForUnmappedItems);
                qb.AddParam("NOKEY", ORMConstants.Key6DigitsForUnmappedItems);

                return qb.Search<M_ELPQRaw>();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ELPQ>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }

        }

        public static int DeleteItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"delete from M_ELPQ where PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ELPQ>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(long cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                int affectedRowsCount = 0;

                qb.Append($"update M_ELPQ set PTAG = NULL where PTAG <= @PTAG ");
                qb.AddParam("PTAG", cleanupTag);

                affectedRowsCount += qb.Execute();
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
