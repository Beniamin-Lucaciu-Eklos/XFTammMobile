using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBLOG
{
    public static class M_MOBLOGDB
    {
        public static M_MOBLOG Load(M_MOBLOGKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_MOBLOG>();
                qb.AddFilterClause(key, "M_MOBLOG");

                M_MOBLOG item = qb.Load<M_MOBLOG>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_MOBLOGEx LoadForExtended(M_MOBLOGKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearch());

                qb.AddParam("IDN", key.IDN);
                qb.AddParam("DEVICEID", key.DEVICEID);
                qb.AddParam("DTIN", key.DTIN, StringDateMode.yyyyMMddHHmmss);

                M_MOBLOGEx item = qb.Load<M_MOBLOGEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_MOBLOGEx> SearchForExtended(TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringArrayFilter des, TrnDateTimeFilter dtin, TrnStringArrayFilter ups, TrnEnumArrayFilter<TammMobileLogKind> tlog, TrnEnumArrayFilter<TammMobileActivityKind> tdlog, TrnEnumArrayFilter<TammMobileLogResult> fst, TrnStringArrayFilter tid, TrnEnumArrayFilter<MdmInternalWorkOrderCode> code, TrnEnumFilter<MdmServiceKind> ks, TrnStringArrayFilter codute, M_MOBHHTKEY keyHht, TrnModelKeyArrayFilter<OPEKEY> keyOpe, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                bool useSubquery = ups.IsApplicable();

                if (useSubquery)
                {
                    qb.Append("select * from (");
                }

                qb.Append(QueryLoadSearch());

                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(des, "M_MOBLOG.DES", DbType.String);
                qb.AddFilterClause(dtin, StringDateMode.yyyyMMddHHmmss, "M_MOBLOG.DTIN");
                qb.AddFilterClause(tlog, "M_MOBLOG.TLOG");
                qb.AddFilterClause(tdlog, "M_MOBLOG.TDLOG");
                qb.AddFilterClause(fst, "M_MOBLOG.FST");
                qb.AddFilterClause(tid, "M_MOBLOG.TID");
                qb.AddFilterClause(code, "M_MOBLOG.ACTC");
                qb.AddFilterClause(ks, "M_MOBLOG.KS");
                qb.AddFilterClause(codute, "M_MOBLOG.CODUTE");

                if (keyHht != null)
                {
                    qb.AddFilterClause(new TrnStringFilter(keyHht.IDN), "M_MOBLOG.IDN");
                    qb.AddFilterClause(new TrnStringFilter(keyHht.KHHT), "M_MOBLOG.KHHT");
                }

                if (keyOpe.IsApplicable())
                {
                    qb.AddFilterClause(keyOpe, "OPE");
                }

                if (useSubquery)
                {
                    qb.Append(") M_MOBLOGEX where 1=1");
                    qb.AddFilterClause(ups, "M_MOBLOGEX.UPS");
                }

                qb.ApplyTopClause(maxItems);

                var items = qb.Search<M_MOBLOGEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MOBLOGEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static string QueryLoadSearch()
        {
            StringBuilder query = new StringBuilder();

            query.Append($@"
                select M_MOBLOG.IDN, M_MOBLOG.DEVICEID, M_MOBLOG.DTIN, M_MOBLOG.PLATFORM, M_MOBLOG.APPV, M_MOBLOG.DES, M_MOBLOG.TLOG, M_MOBLOG.TDLOG, M_MOBLOG.KHHT
                , M_MOBLOG.FST, M_MOBLOG.KS, M_MOBLOG.TTYP, M_MOBLOG.TID, M_MOBLOG.CODUTE, M_MOBLOG.KOP, M_MOBLOG.SRC, M_MOBLOG.ACTC, M_MOBLOG.DAT
                , coalesce(OPE.DOP, M_MOBLOG.UPS) as UPS 
                , SINFO.DNE1 
                from M_MOBLOG 
                inner join SINFO on SINFO.IDN = M_MOBLOG.IDN
                left join OPE on OPE.IDN = M_MOBLOG.IDN and OPE.KOP = M_MOBLOG.KOP
                where 1=1 ");

            return query.ToString();
        }

        public static M_MOBLOG Create(M_MOBLOG item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                Normalize(item);

                qb = uow.CreateQueryBuilder();
                qb.Append("insert into M_MOBLOG (IDN, DEVICEID, DTIN, PLATFORM, APPV, DES, TLOG, TDLOG, KHHT, UPS, FST, KS, TTYP, TID, CODUTE, KOP, SRC, ACTC, DAT) values (@IDN, @DEVICEID, @DTIN, @PLATFORM, @APPV, @DES, @TLOG, @TDLOG, @KHHT, @UPS, @FST, @KS, @TTYP, @TID, @CODUTE, @KOP, @SRC, @ACTC, @DAT) ");
                qb.AddParams(item);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                if (uow.Context.Data.IsUniqueConstraintViolatedException(ex))
                    return item;
                else
                    throw;
            }
        }

        public static void Normalize(M_MOBLOG item)
        {
            item.UPS = ORMHelper.NormalizeUPS(item.UPS);

            if (item.DEVICEID.IsNullOrEmpty())
                item.DEVICEID = ORMConstants.DefaultTammMobileDEVICEID;

            if (item.APPV.IsNullOrEmpty())
                item.APPV = ORMConstants.DefaultTammMobileAppVersion;

            if (item.DES.IsNullOrEmpty())
                item.DES = ORMConstants.DefaultTammMobileHandHeldDescription;

            if (item.KHHT.IsNullOrWhiteSpace())
                item.KHHT = ORMConstants.DefaultKHHT;
        }
    }
}
