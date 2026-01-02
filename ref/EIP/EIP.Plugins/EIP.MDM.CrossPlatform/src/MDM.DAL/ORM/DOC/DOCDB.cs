using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.DOC
{
    public static class DOCDB
    {
        public static DOC Load(DOCKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<DOC>();
                qb.AddFilterClause(key);

                DOC item = qb.Load<DOC>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<DOC> Search(TrnModelKeyArrayFilter<DOCKEY> key, TrnStringFilter idn, TrnStringArrayFilter @ref, TrnStringFilter kre, TrnStringArrayFilter fil, TrnStringArrayFilter tit, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select DOC.*
                    from DOC 
                    where 1=1");

                qb.AddFilterClause(key, "DOC");
                qb.AddFilterClause(idn, "DOC.IDN");
                qb.AddFilterClause(kre, "DOC.KRE");
                qb.AddFilterClause(@ref, "DOC.REF");
                qb.AddFilterClause(fil, "DOC.FIL");
                qb.AddFilterClause(tit, "DOC.TIT");

                qb.ApplyTopClause(maxItems);

                List<DOC> items = qb.Search<DOC>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<DOC>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static DOC Create(DOC item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!item.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, item);

                qb = uow.CreateQueryBuilder();

                item.KDO = qb.NewId(x => x.Idn(item.IDN).Sequence("DOC").Size(6));

                qb.Append("insert into DOC (IDN, KDO, REF, KRE, SER, SUB, MES, TYP, TIT, FIL, FST, PUB, KOP, KACCNT, XVWC, XVWA, XVSP, XVMC, DAT, CODDOC, PRT, DTPR) values (@IDN, @KDO, @REF, @KRE, @SER, @SUB, @MES, @TYP, @TIT, @FIL, @FST, @PUB, @KOP, @KACCNT, @XVWC, @XVWA, @XVSP, @XVMC, @DAT, @CODDOC, @PRT, @DTPR)");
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

        public static DOC Update(DOC item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!item.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, item);

                qb = uow.CreateQueryBuilder();

                qb.Append("update DOC set REF = @REF, KRE = @KRE, SER = @SER, SUB = @SUB, MES = @MES, TYP = @TYP, TIT = @TIT, FIL = @FIL, FST = @FST, PUB = @PUB, KOP = @KOP, KACCNT = @KACCNT, XVWC = @XVWC, XVWA = @XVWA, XVSP = @XVSP, XVMC = @XVMC, DAT = @DAT, CODDOC = @CODDOC, PRT = @PRT, DTPR = @DTPR where IDN = @IDN and KDO = @KDO");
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

        public static int Delete(DOCKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(@"delete from DOC where 1=1").AddFilterClause(key);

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
