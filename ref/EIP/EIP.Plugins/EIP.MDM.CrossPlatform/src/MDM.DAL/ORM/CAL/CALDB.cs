using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Model.Common;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.CAL
{
    public static partial class CALDB
    {
        public static CAL Create(CAL item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!item.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, item);

                qb = uow.CreateQueryBuilder();

                qb.Append("insert into CAL (IDN, DTG, DG, FTG, WKD, WKN, NHH, XPF) values (@IDN, @DTG, @DG, @FTG, @WKD, @WKN, @NHH, @XPF)");
                qb.AddParams(item);

                qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                throw;
            }

            return item;
        }

        public static CAL Load(CALKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<CAL>().AddFilterClause(key);

                CAL item = qb.Load<CAL>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<DateTime> SearchBackwardDays(string idn, int backwardMonths, bool onlyFirstDayOfMonth, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                        @"select DTG from CAL
                        where CAL.IDN = @IDN and CAL.DTG between @STARTPARAM and @ENDPARAM");

                if (onlyFirstDayOfMonth)
                    qb.AddLine("and substring(CAL.DTG, 7, 2) = '01'");

                qb.AddParam("IDN", idn);
                qb.AddParam("ENDPARAM", DateTime.Now, StringDateMode.yyyyMMdd);
                qb.AddParam("STARTPARAM", DateTime.Now.AddMonths((backwardMonths - 1) * -1).GetDbValue(StringDateMode.yyyyMMdd).Substring(0, 6) + "01");

                List<DateTime> items = new List<DateTime>();

                using (var reader = qb.ExecuteReader())
                {
                    while (reader.Read())
                        items.Add(DateTime.ParseExact(reader["DTG"].ToString(), "yyyyMMdd", CultureInfo.InvariantCulture));
                }

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<CAL>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static DateTime? SearchWorkingDay(string idn, DateTime searchingDay, int workingDay, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            SearchWorkingDayForSql(idn, searchingDay, qb);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {

                            SearchWorkingDayForOracle(idn, searchingDay, qb);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                List<DateTime> items = new List<DateTime>();
                using (IDataReader reader = qb.ExecuteReader())
                {
                    while (reader.Read())
                        items.Add(DateTime.ParseExact(reader["DTG"].ToString(), "yyyyMMdd", CultureInfo.InvariantCulture));
                }

                DateTime? item = items.Count > 0 ? items[workingDay - 1] : (DateTime?)null;
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<CAL>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}