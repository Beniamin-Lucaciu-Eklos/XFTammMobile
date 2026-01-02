using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBACT
{
    public static class M_MOBACTDB
    {
        public static M_MOBACTEx LoadForExtended(M_MOBACTKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select M_MOBACT.*, SINFO.DNE1, M_MOBHHT.PLATFORM as M_MOBHHT_PLATFORM, M_MOBHHT.APPV as M_MOBHHT_APPV, M_MOBHHT.DES as M_MOBHHT_DES 
                    from M_MOBACT 
                    inner join SINFO on SINFO.IDN = M_MOBACT.IDN 
                    left join M_MOBHHT on M_MOBACT.IDN = M_MOBHHT.IDN and M_MOBACT.KHHT = M_MOBHHT.KHHT
                    Where 1=1");

                qb.AddFilterClause(key, "M_MOBACT");

                M_MOBACTEx item = qb.Load<M_MOBACTEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static void Normalize(M_MOBACT item)
        {
            if (item.UPS.IsNullOrWhiteSpace())
                item.UPS = MdmConstants.MdmOperatorDescription;

            if (!item.UPS.IsNullOrWhiteSpace() && item.UPS.Length > 16)
                item.UPS = item.UPS.Substring(0, 13) + "...";

            if (item.UPD == DateTime.MinValue || item.UPD == DateTime.MaxValue)
                item.UPD = DateTime.Now;

            if (item.KHHT.IsNullOrWhiteSpace())
                item.KHHT = ORMConstants.DefaultKHHT;

            if (item.APPV.IsNullOrEmpty())
                item.APPV = ORMConstants.DefaultTammMobileAppVersion;
        }

        public static M_MOBACT Load(M_MOBACTKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_MOBACT>();
                qb.AddFilterClause(key);

                M_MOBACT item = qb.Load<M_MOBACT>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_MOBACT Create(M_MOBACT item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                Normalize(item);

                qb = uow.CreateQueryBuilder();
                qb.Append(@"insert into M_MOBACT (IDN, DEVICEID, FST, KHHT, PLATFORM, APPV, DES, ACTID, DTEX, NTE, URD, UPD, UPS) 
                                values (@IDN, @DEVICEID, @FST, @KHHT, @PLATFORM, @APPV, @DES, @ACTID, @DTEX, @NTE, @URD, @UPD, @UPS)");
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

        public static M_MOBACT Update(M_MOBACT item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                Normalize(item);

                qb = uow.CreateQueryBuilder();

                qb.Append(@"update M_MOBACT 
                            set FST = @FST, KHHT = @KHHT, PLATFORM = @PLATFORM, APPV = @APPV, DES = @DES, ACTID = @ACTID, DTEX = @DTEX, NTE = @NTE, URD = @URD, UPD = @UPD, UPS = @UPS
                            where IDN = @IDN and DEVICEID = @DEVICEID ");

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

        public static List<M_MOBACTEx> SearchForExtended(TrnModelKeyArrayFilter<SINFOKEY> keySinfo, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select M_MOBACT.*, SINFO.DNE1, M_MOBHHT.PLATFORM as M_MOBHHT_PLATFORM, M_MOBHHT.APPV as M_MOBHHT_APPV, M_MOBHHT.DES as M_MOBHHT_DES 
                    from M_MOBACT 
                    inner join SINFO on SINFO.IDN = M_MOBACT.IDN 
                    left join M_MOBHHT on M_MOBACT.IDN = M_MOBHHT.IDN and M_MOBACT.KHHT = M_MOBHHT.KHHT 
                    where 1=1");

                qb.AddFilterClause(keySinfo, "SINFO");
                qb.ApplyTopClause(maxItems);

                var items = qb.Search<M_MOBACTEx>();

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MOBACTEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_MOBACTEx> SearchForWfm(TrnStringFilter idn, TrnStringFilter deviceId, TrnStringFilter activationKey, TrnEnumArrayFilter<TammMobileLicenseStatus> status, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select M_MOBACT.*, M_MOBHHT.PLATFORM as M_MOBHHT_PLATFORM, M_MOBHHT.APPV as M_MOBHHT_APPV, M_MOBHHT.DES as M_MOBHHT_DES 
                    from M_MOBACT 
                    left join M_MOBHHT on M_MOBACT.IDN = M_MOBHHT.IDN and M_MOBACT.KHHT = M_MOBHHT.KHHT 
                    where 1=1");

                qb.AddFilterClause(idn, "M_MOBACT.IDN");
                qb.AddFilterClause(deviceId, "M_MOBACT.DEVICEID");
                qb.AddFilterClause(activationKey, "M_MOBACT.ACTID");
                qb.AddFilterClause(status, "M_MOBACT.FST");

                qb.ApplyTopClause(maxItems);

                var items = qb.Search<M_MOBACTEx>();

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MOBACTEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static int Delete(M_MOBACTKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(@"delete from M_MOBACT where 1=1").AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }

        public static int UpdateExpiredLicenses(int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                string dtexThreshold = DateTime.Now.GetDbValue(StringDateMode.yyyyMMdd);

                string upd = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);
                string ups = MdmConstants.MdmOperatorDescription;

                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    update {queryMaxItems} M_MOBACT set FST = {TammMobileLicenseStatus.Expired.GetDbValue().GetParamValue()}, UPD={upd.GetParamValue()}, UPS={ups.GetParamValue()}  
	                where FST = '{TammMobileLicenseStatus.Active.GetDbValue()}' and DTEX < '{dtexThreshold}'");

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int ReleaseExpiredLicenses(string idn, uint tolleranceDays, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                DateTime tolleranceDay = DateTime.Today.AddDays(-tolleranceDays);

                string dtexThreshold = tolleranceDay.GetDbValue(StringDateMode.yyyyMMdd);

                string upd = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);
                string ups = MdmConstants.MdmOperatorDescription;

                qb = uow.CreateQueryBuilder();

                qb.Append($@"
            update {queryMaxItems} M_MOBACT set FST = {TammMobileLicenseStatus.Released.GetDbValue().GetParamValue()}, UPD={upd.GetParamValue()}, UPS={ups.GetParamValue()}  
         where FST = '{TammMobileLicenseStatus.Expired.GetDbValue()}' and DTEX < '{dtexThreshold}' and IDN = {idn.GetParamValue()}");

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static uint Count(SINFOKEY keyIdn, TrnEnumArrayFilter<TammMobileLicenseStatus> status, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" select count(*) from M_MOBACT  where 1=1");

                qb.AddFilterClause(keyIdn, "M_MOBACT");
                qb.AddFilterClause(status, "M_MOBACT.FST");

                var actualRowsCount = qb.ExecuteScalar<uint>();
                return actualRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }
    }
}
