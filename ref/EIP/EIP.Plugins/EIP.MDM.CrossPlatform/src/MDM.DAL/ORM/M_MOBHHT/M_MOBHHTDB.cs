using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBLOG
{
    public static class M_MOBHHTDB
    {
        public static M_MOBHHT Load(M_MOBHHTKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key?.IDN, key?.KHHT);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_MOBHHT>();

                qb.AddFilterClause(new TrnStringFilter(key.IDN), "IDN");
                qb.AddFilterClause(new TrnStringFilter(key.KHHT), "KHHT");

                M_MOBHHT item = qb.Load<M_MOBHHT>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_MOBHHT Create(M_MOBHHT item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                NormalizeForCreate(item);

                qb = uow.CreateQueryBuilder();

                item.KHHT = qb.NewId(x => x.Idn(item.IDN).Sequence("M_MOBHHT").Size(3));

                qb.Append("insert into M_MOBHHT (IDN, KHHT, PLATFORM, APPV, DES, UCD, UPD) values (@IDN, @KHHT, @PLATFORM, @APPV, @DES, @UCD, @UPD) ");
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

        public static M_MOBHHT Update(M_MOBHHT item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                NormalizeForUpdate(item);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_MOBHHT set PLATFORM = @PLATFORM, APPV = @APPV, DES = @DES, UCD = @UCD, UPD = @UPD where IDN = {item.IDN.GetParamValue()} and KHHT = {item.KHHT.GetParamValue()}");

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

        public static void NormalizeForCreate(M_MOBHHT item)
        {
            if (item.APPV.IsNullOrEmpty())
                item.APPV = ORMConstants.DefaultTammMobileAppVersion;

            if (item.UCD == DateTime.MinValue)
                item.UCD = DateTime.Now;

            if (!item.DES.IsNullOrEmpty() && item.DES.Length > 255)
                item.DES = item.DES.Substring(0, 255);
        }

        public static void NormalizeForUpdate(M_MOBHHT item)
        {
            if (item.APPV.IsNullOrEmpty())
                item.APPV = ORMConstants.DefaultTammMobileAppVersion;

            if (!item.DES.IsNullOrEmpty() && item.DES.Length > 255)
                item.DES = item.DES.Substring(0, 255);

            if (!item.UPD.HasValue)
                item.UPD = DateTime.Now;
        }
    }
}
