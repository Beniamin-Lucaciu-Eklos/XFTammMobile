using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.MELEX
{
    public static class MELEXDB
    {
        public static MELEX Create(MELEX item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into MELEX (IDN, KUT, KS, FTY, FSP, FVA, FSE, DLE, HLE, FLE, L11, L31, L32, L33, CODUTE, CODMIS, UPS, UPD, UID, TOL, DRI, XUO) 
                    values (@IDN, @KUT, @KS, @FTY, @FSP, @FVA, @FSE, @DLE, @HLE, @FLE, @L11, @L31, @L32, @L33, @CODUTE, @CODMIS, @UPS, @UPD, @UID, @TOL, @DRI, @XUO)");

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

        public static List<MELEX> CreateList(List<MELEX> items, ITrnUnitOfWork uow)
        {
            try
            {
                items.ForEach(item => Create(item, uow));
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MELEX>(ex, TrnDataOperation.Insert);
                throw;
            }
        }

        public static bool CheckExists(string tol, MELEX item, DateTime? from, DateTime? to, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string filter = BuildDleHleFilter(item, from, to, qb);   //Recupero filtro DLE e HLE

                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select MELEX.IDN VAL
                    from MELEX
                    inner join UTE on UTE.IDN = @IDN and UTE.CODUTE = @CODUTE
                    where MELEX.IDN = @IDN and MELEX.KUT = UTE.KUT and MELEX.TOL = @TOL" + filter + @"
                    union
                    select MELEX.DLE VAL from MELEX
                    where MELEX.IDN = @IDN and MELEX.KUT is null and MELEX.CODUTE = @CODUTE and MELEX.TOL = @TOL" + filter);

                qb.AddParam("IDN", item.IDN);
                qb.AddParam("CODUTE", item.CODUTE);
                qb.AddParam("TOL", tol);

                MELEX existing = qb.Load<MELEX>();
                return existing != null;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, item);
                throw;
            }
        }

        private static string BuildDleHleFilter(MELEX melex, DateTime? from, DateTime? to, ITrnQueryBuilder qb)
        {
            StringBuilder sbFilter = new StringBuilder();

            if (from.HasValue && to.HasValue)
            {
                sbFilter.Append(" and MELEX.DLE between @START and @END");
                qb.AddParam("START", from.Value, StringDateMode.yyyyMMdd);
                qb.AddParam("END", to.Value, StringDateMode.yyyyMMdd);
            }
            else
            {
                sbFilter.Append(" and MELEX.DLE = @DLE");
                qb.AddParam("DLE", melex.DLE, StringDateMode.yyyyMMdd);

                if (melex.HLE.IsNullOrWhiteSpace())
                    sbFilter.Append(" and MELEX.HLE is null");
                else
                {
                    sbFilter.Append(" and MELEX.HLE = @HLE");
                    qb.AddParam("HLE", melex.HLE);
                }
            }

            string filter = sbFilter.ToString();
            return filter;
        }

        public static Dictionary<DateTime, List<string>> LoadWrittenMelexByDay(string idn, MdmServiceKind ks, string tol, DateTime dle, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("select MELEX.DLE");

                if (ks == MdmServiceKind.Gas)
                    qb.AddLine("+ isnull(MELEX.HLE, '0600') DLE_HLE,");
                else
                    qb.AddLine("+ isnull(MELEX.HLE, '0000') DLE_HLE,");  /* Per EE ed acqua assumiamo che stiamo inviando la letture delle 00:00 */

                qb.AddLine(
                    @"MELEX.CODMIS
                    from MELEX
                    where MELEX.IDN = @IDN and MELEX.KS = @KS and MELEX.UPS = 'RETIAMM' and MELEX.DLE = @DLE and MELEX.TOL = @TOL 
                    and substring(MELEX.UPD, 1, 8) between @YESTERDAY and @TODAY");

                qb.AddParam("IDN", idn);
                qb.AddParam("DLE", dle, StringDateMode.yyyyMMdd);

                var dtNow = DateTime.Now;
                qb.AddParam("TODAY", dtNow, StringDateMode.yyyyMMdd);
                qb.AddParam("YESTERDAY", dtNow.AddDays(-1), StringDateMode.yyyyMMdd);

                qb.AddParam("KS", ks.GetDbValue());
                qb.AddParam("TOL", tol);

                Dictionary<DateTime, List<string>> items = new Dictionary<DateTime, List<string>>();

                using (IDataReader reader = qb.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime keyDle = DateTime.ParseExact(reader["DLE_HLE"].ToString(), "yyyyMMddHHmm", CultureInfo.InvariantCulture);
                        string codmis = reader["CODMIS"].ToString();

                        if (items.ContainsKey(keyDle.Date) && !items[keyDle.Date].Contains(codmis))
                            items[keyDle.Date].Add(codmis);
                        else if (!items.ContainsKey(keyDle.Date))
                            items.Add(keyDle.Date, new List<string> { codmis });
                    }
                }

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MELEX>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}