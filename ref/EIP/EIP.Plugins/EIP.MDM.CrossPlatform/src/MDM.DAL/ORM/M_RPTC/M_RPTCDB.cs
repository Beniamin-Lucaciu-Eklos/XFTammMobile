using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;
using TUFramework.TerranovaORM.StringDateTimeModes;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_RPTC
{
    public static class M_RPTCDB
    {
        private static bool IsIdnFilterSupported(string query)
        {
            return !query.IsNullOrEmpty() && query.Contains("@IDN");
        }

        private static bool IsFromDateFilterSupported(string query)
        {
            return !query.IsNullOrEmpty() && query.Contains("@FROMDATE");
        }

        private static bool IsToDateFilterSupported(string query)
        {
            return !query.IsNullOrEmpty() && query.Contains("@TODATE");
        }

        private static bool IsReferenceDateFilterSupported(string query)
        {
            return !query.IsNullOrEmpty() && query.Contains("@REFDATE");
        }

        private static void BuildSupportedFilters(M_RPTCEx rptcEx)
        {
            if (rptcEx != null)
            {
                if (IsFromDateFilterSupported(rptcEx.QRY))
                    rptcEx.SupportedFilters.Add(MdmCustomReportFilter.FromDate);

                if (IsToDateFilterSupported(rptcEx.QRY))
                    rptcEx.SupportedFilters.Add(MdmCustomReportFilter.ToDate);

                if (IsReferenceDateFilterSupported(rptcEx.QRY))
                    rptcEx.SupportedFilters.Add(MdmCustomReportFilter.ReferenceDate);

                if (IsIdnFilterSupported(rptcEx.QRY))
                    rptcEx.SupportedFilters.Add(MdmCustomReportFilter.CompanyId);
            }
        }

        public static M_RPTCEx Load(M_RPTCKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(@"
                    select M_RPTC.*, SINFO.DNE1
                    from M_RPTC 
                    inner join SINFO on M_RPTC.IDN=SINFO.IDN");

                qb.AddLine("where 1=1");
                qb.AddFilterClause(key, "M_RPTC");

                M_RPTCEx item = qb.Load<M_RPTCEx>();
                BuildSupportedFilters(item);

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_RPTCEx> Search(TrnModelKeyArrayFilter<SINFOKEY> idn, TrnStringFilter drptc, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"
                    select M_RPTC.*, SINFO.DNE1
                    from M_RPTC 
                    inner join SINFO on M_RPTC.IDN = SINFO.IDN where 1=1");

                qb.AddFilterClause(idn, "M_RPTC");
                qb.AddFilterClause(drptc, "M_RPTC.DRPTC", DbType.String);

                List<M_RPTCEx> items = qb.Search<M_RPTCEx>();
                foreach (var item in items)
                    BuildSupportedFilters(item);

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_RPTCEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static IEnumerable<dynamic> SearchForCustomReport(M_RPTC rptc, TrnDateTimeFilter interval, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string fromDate = interval?.FromValue.HasValue ?? false ? interval.FromValue.Value.GetDbValue(StringDateMode.yyyyMMdd) : StringDateTime_yyyyMMdd.MIN_VALUE;
                string toDate = interval?.ToValue.HasValue ?? false ? interval.ToValue.Value.GetDbValue(StringDateMode.yyyyMMdd) : StringDateTime_yyyyMMdd.MAX_VALUE;
                string refDate = interval?.Value.HasValue ?? false ? interval.Value.Value.GetDbValue(StringDateMode.yyyyMMdd) : null;

                qb = uow.CreateQueryBuilder();

                qb.Append(rptc.QRY);
                qb.AddParam("@IDN", rptc.IDN);
                qb.AddParam("@FROMDATE", fromDate);
                qb.AddParam("@TODATE", toDate);
                qb.AddParam("@REFDATE", refDate);

                IEnumerable<dynamic> items = qb.Query();

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_RPTC>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static IEnumerable<dynamic> ExecuteForCustomReport(string rawQuery, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(rawQuery);

                IEnumerable<dynamic> items = qb.Query();

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}