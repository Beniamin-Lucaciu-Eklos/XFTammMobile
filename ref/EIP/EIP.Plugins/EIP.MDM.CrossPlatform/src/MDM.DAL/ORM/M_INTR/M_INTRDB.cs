using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_INTR
{
    public static class M_INTRDB
    {
        public static List<M_INTR> Search(string idn, string kut, string kse, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("select * from M_INTR  where IDN = @IDN and KUT = @KUT and kse = @kse");
                qb.AddParam("IDN", idn);
                qb.AddParam("KUT", kut);
                qb.AddParam("KSE", kse);

                List<M_INTR> item = qb.Search<M_INTR>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_INTREx> Search(TrnModelKeyArrayFilter<SINFOKEY> company, TrnStringArrayFilter serialNumber, TrnStringArrayFilter supplyPoint,
             TrnEnumArrayFilter<MdmElectricInterruptionKind> kind, TrnDateTimeFilter startDate, TrnIntFilter durationSecs, int maxItems, ITrnUnitOfWork uow)
        {

            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"select *, SINFO.DNE1, UTE.CODUTE, MSE.CODMSE 
                    from M_INTR 
                    inner join SINFO on M_INTR.IDN = SINFO.IDN
                    inner join UTE on UTE.IDN = M_INTR.IDN and UTE.KUT = M_INTR.KUT 
                    inner join MSE on MSE.IDN = M_INTR.IDN and MSE.KSE = M_INTR.KSE ");

                qb.AddFilterClause(company, "SINFO");
                qb.AddFilterClause(serialNumber, "MSE.CODMSE");
                qb.AddFilterClause(supplyPoint, "UTE.CODUTE");
                qb.AddFilterClause(startDate, StringDateMode.yyyyMMddHHmmss, "DTS");
                qb.AddFilterClause(durationSecs, "M_INTR.DUR");
                qb.AddFilterClause(kind, "M_INTR.TYP");

                qb.ApplyTopClause(maxItems);

                List<M_INTREx> item = qb.Search<M_INTREx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static void BulkInsert(List<M_INTR> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.BulkInsert(items, b => b.TargetTable("M_INTR"));
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, null);
                throw;
            }
        }

        public static M_INTR Insert(M_INTR item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_INTR (IDN, KUT, KSE, PHS, TYP, DTS, DUR, DAT, DTA, DTE, KSCMD) 
                    values (@IDN, @KUT, @KSE, @PHS, @TYP, @DTS, @DUR, @DAT, @DTA, @DTE, @KSCMD)");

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
    }
}
