using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_IUTD
{
    public static class M_IUTDDB
    {
        public static M_IUTD Load(M_IUTDKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_IUTD>();
                qb.AddFilterClause(key);

                M_IUTD item = qb.Load<M_IUTD>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_IUTD LoadNextValidTariff(string idn, string kut, string code, DateTime dta, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {

                qb = uow.CreateQueryBuilder();

                qb.Append($@"select * from M_IUTD inner join (select IDN, KUT, CODE, min(DTA) DTA from M_IUTD where IDN = @IDN and KUT = @KUT and CODE = @CODE and DTA > @DTA group by IDN, KUT, CODE) M_IUTDMax
                        on M_IUTD.IDN = M_IUTDMax.IDN and M_IUTD.KUT = M_IUTDMax.KUT and M_IUTD.CODE = M_IUTDMax.CODE and M_IUTD.DTA = M_IUTDMax.DTA");
                qb.AddParam("IDN", idn);
                qb.AddParam("KUT", kut);
                qb.AddParam("CODE", code);
                qb.AddParam("DTA", dta.ToString("yyyyMMddHHmmss"));

                M_IUTD item = qb.Load<M_IUTD>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
        public static List<M_IUTD> SearchGreaterOrEqualThanDay(string idn, string kut, string code, DateTime dta, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {

                qb = uow.CreateQueryBuilder();

                qb.Append("select * from M_IUTD where IDN = @IDN and KUT = @KUT and CODE = @CODE and DTA >= @DTA");
                qb.AddParam("IDN", idn);
                qb.AddParam("KUT", kut);
                qb.AddParam("CODE", code);
                qb.AddParam("DTA", dta.ToString("yyyyMMdd") + "000000");

                List<M_IUTD> item = qb.Search<M_IUTD>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_IUTD> SearchLesserOrEqualThanDay(TrnStringFilter codute, string code, DateTime dta, int maxItems, ITrnUnitOfWork uow)
        {
            return SearchLesserOrEqualThanDay(null, null, codute, code, dta, maxItems, uow);
        }

        public static List<M_IUTD> SearchLesserOrEqualThanDay(string idn, string kut, string code, DateTime dta, int maxItems, ITrnUnitOfWork uow)
        {
            return SearchLesserOrEqualThanDay(idn, kut, null, code, dta, maxItems, uow);
        }

        private static List<M_IUTD> SearchLesserOrEqualThanDay(string idn, string kut, TrnStringFilter codute, string code, DateTime dta, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"select * from M_IUTD inner join UTE on M_IUTD.IDN = UTE.IDN and M_IUTD.KUT = UTE.KUT where M_IUTD.DTA <= @DTA and M_IUTD.CODE = @CODE ");

                if (!string.IsNullOrEmpty(idn))
                {
                    qb.Append($" and M_IUTD.IDN = @IDN ");
                    qb.AddParam("IDN", idn);
                }

                if (!string.IsNullOrEmpty(kut))
                {
                    qb.Append($" and M_IUTD.KUT = @KUT ");
                    qb.AddParam("KUT", kut);
                }

                qb.AddParam("CODE", code);
                qb.AddParam("DTA", dta.ToString("yyyyMMdd") + "999999");
                qb.AddFilterClause(codute, "UTE.CODUTE");

                qb.Append($" order by M_IUTD.DTA desc");

                qb.ApplyTopClause(maxItems);

                List<M_IUTD> item = qb.Search<M_IUTD>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
        /// <summary>
        /// Search Valid tariff to the Date parameter passed
        /// </summary>
        /// <param name="idn"></param>
        /// <param name="kut"></param>
        /// <param name="code"></param>
        /// <param name="date"></param>
        /// <param name="uow"></param>
        /// <returns></returns>
        public static List<M_IUTD> Search(string idn, string kut, string code, DateTime date, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();


                qb.Append($@"select * from M_IUTD inner join (select IDN, KUT, CODE, max(DTA) DTA from M_IUTD where IDN = @IDN and KUT = @KUT and CODE = @CODE and DTA <= @DTA group by IDN, KUT, CODE) M_IUTDMax
                        on M_IUTD.IDN = M_IUTDMax.IDN and M_IUTD.KUT = M_IUTDMax.KUT and M_IUTD.CODE = M_IUTDMax.CODE and M_IUTD.DTA = M_IUTDMax.DTA  ");
                qb.AddParam("IDN", idn);
                qb.AddParam("KUT", kut);
                qb.AddParam("CODE", code);
                qb.AddParam("DTA", date.ToString("yyyyMMddHHmmss")); //qb.AddParam("DTA", date.ToString("yyyyMMdd") + "999999");

                List<M_IUTD> item = qb.Search<M_IUTD>();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_IUTD LoadValidByDate(string idn, string kut, string code, DateTime dta, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (string.IsNullOrEmpty(idn) || string.IsNullOrEmpty(kut) || string.IsNullOrEmpty(code))
                    throw new Exception("Key not valid");

                qb = uow.CreateQueryBuilder();

                qb.Append(@"select M_IUTD.* from M_IUTD inner join ( 
                        select IDN,KUT, CODE, max(DTA) DTA from M_IUTD where IDN = @IDN and KUT = @KUT and CODE = @CODE and DTA betWeen @DTAS and @DTAE group by IDN, KUT, CODE) M_IUTDMax
                        on M_IUTD.IDN = M_IUTDMax.IDN and M_IUTD.KUT = M_IUTDMax.KUT and M_IUTD.CODE = M_IUTDMax.CODE and M_IUTD.DTA = M_IUTDMax.DTA  ");

                qb.AddParam("IDN", idn);
                qb.AddParam("KUT", kut);
                qb.AddParam("CODE", code);
                qb.AddParam("DTAS", dta.ToString("yyyyMMdd") + "000000");
                qb.AddParam("DTAE", dta.ToString("yyyyMMdd") + "999999");
                M_IUTD item = qb.Load<M_IUTD>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, null);
                throw;
            }
        }

        public static M_IUTD LoadCurrent(string idn, string kut, string code, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (string.IsNullOrEmpty(idn) || string.IsNullOrEmpty(kut) || string.IsNullOrEmpty(code))
                    throw new Exception("Key not valid");

                qb = uow.CreateQueryBuilder();

                qb.Append(@"select M_IUTD.* from M_IUTD inner join ( select IDN,KUT, CODE, max(DTA) DTA from M_IUTD where IDN = @IDN and KUT = @KUT and CODE = @CODE group by IDN, KUT, CODE) M_IUTDMax
                        on M_IUTD.IDN = M_IUTDMax.IDN and M_IUTD.KUT = M_IUTDMax.KUT and M_IUTD.CODE = M_IUTDMax.CODE and M_IUTD.DTA = M_IUTDMax.DTA  ");

                qb.AddParam("IDN", idn);
                qb.AddParam("KUT", kut);
                qb.AddParam("CODE", code);

                M_IUTD item = qb.Load<M_IUTD>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, null);
                throw;
            }
        }

        public static M_IUTD Create(M_IUTD item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"insert into M_IUTD (IDN, KUT, CODE, DTA, DTU, DTE, DTC, RSRC, TSRC, VAL, KSE, CAT, DSENTE) values (@IDN, @KUT, @CODE, @DTA, @DTU, @DTE, @DTC, @RSRC, @TSRC, @VAL, @KSE, @CAT, @DSENTE)");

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
        public static bool Delete(string idn, string kut, string code , DateTime from, DateTime to, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"delete from M_IUTD where IDN = @IDN and KUT = @KUT and DTA Between @from and @to and CODE = @CODE");

                qb.AddParam("IDN", idn);
                qb.AddParam("KUT", kut);
                qb.AddParam("CODE", code);
                qb.AddParam("from", from, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("to", to, StringDateMode.yyyyMMddHHmmss);


                return qb.Execute() > 0;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, $"idn={idn},kut={kut},code={code},from={from.PackDateTimeyyyyMMddHHmmss()},to={to.PackDateTimeyyyyMMddHHmmss()}");
                throw;
            }
        }
       
        public static int UpdateInfo(M_IUTD_UPDATE_INFO item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update M_IUTD set DTU=@DTU, DTE=@DTE, RSRC=@RSRC, TSRC=@TSRC, KSE=@KSE where IDN=@IDN and KUT=@KUT and CODE=@CODE and DTA=@DTA");

                qb.AddParams(item);

                int affectedRows = qb.Execute();
                return affectedRows;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb, item);
                throw;
            }
        }

        public static List<M_IUTD> MarkNewItemsForSendToMcdm(long marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

                qb.Append($@"update {queryMaxItems} M_IUTD set M_IUTD.PTAG = {marker}  where PTAG IS NULL and DSENTE IS NULL ");

                qb.Execute();

                qb.Append($"select * from M_IUTD where PTAG = {marker} ");

                List<M_IUTD> items = qb.Search<M_IUTD>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IUTD>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static void UnMarkForItemSentToMcdm(M_IUTD item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_IUTD set DSENTE={DateTime.Now.PackDateTimeyyyyMMddHHmmss()}, PTAG=NULL where IDN=@IDN and KUT=@KUT and CODE=@CODE and DTA=@DTA");

                qb.AddParams(item);

                int affectedRows = qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb, item);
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

                qb.Append($"update M_IUTD set PTAG = NULL where PTAG <= {cleanupTag} and dsente is null; ");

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