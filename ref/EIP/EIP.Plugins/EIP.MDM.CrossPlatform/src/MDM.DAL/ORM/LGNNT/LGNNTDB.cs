using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.LGNNT
{
    public static class LGNNTDB
    {
        public static LGNNTEx Load(LGNNTKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select LGNNT.*, LGMOH.FMT, LGMOH.NOM
                    from LGNNT                    
                    left join LGMOH on LGMOH.IDH = LGNNT.IDH and LGMOH.KLGN = LGNNT.KLGN and LGMOH.DTC = LGNNT.DTC");

                qb.AddLine("where 1=1");
                qb.AddFilterClause(key, "LGNNT");

                LGNNTEx item = qb.Load<LGNNTEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<LGNNTEx> Search(string idh, string klgn, TrnStringArrayFilter plugins, TrnDateTimeFilter dtnt, TrnStringFilter msgnt, TrnEnumArrayFilter<TrnNotificationArea> typnt, TrnEnumArrayFilter<TrnNotificationDetail> detnt, TrnBooleanFilter frdnt, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.AddLine(
                    @"select LGNNT.*, LGMOH.FMT, LGMOH.NOM
                    from LGNNT
                    inner join LGN on LGN.IDH = LGNNT.IDH and LGN.KLGN = LGNNT.KLGN
                    left join LGMOH on LGMOH.IDH = LGNNT.IDH and LGMOH.KLGN = LGNNT.KLGN and LGMOH.DTC = LGNNT.DTC");

                qb.AddLine("where 1=1");

                qb.AddFilterClause(plugins, "LGNNT.PLG");

                qb.AddFilterEqualClause(idh, "LGNNT.IDH");
                qb.AddFilterEqualClause(klgn, "LGNNT.KLGN");
                qb.AddFilterClause(dtnt, StringDateMode.yyyyMMddHHmmss, "LGNNT.DTNT");
                qb.AddFilterClause(msgnt, "LGNNT.MSGNT", DbType.String);
                qb.AddFilterClause(typnt, "LGNNT.TYPNT");
                qb.AddFilterClause(detnt, "LGNNT.DETNT");

                if (frdnt.IsApplicable() && !frdnt.Value.Value)
                    qb.AddLine("and LGNNT.FRDNT is null");

                if (frdnt.IsApplicable() && frdnt.Value.Value)
                    qb.AddLine("and LGNNT.FRDNT = 'X'");

                qb.ApplyTopClause(maxItems);
                qb.AddLine("Order by LGNNT.DTNT desc ");
                List<LGNNTEx> items = qb.Search<LGNNTEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<LGNNT>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static LGNNT Create(LGNNT item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!item.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, item);

                qb = uow.CreateQueryBuilder();

                qb.Append("insert into LGNNT (IDH, KLGN, DTNT, TYPNT, PLG, DETNT, MSGNT, FRDNT, DTC) values (@IDH, @KLGN, @DTNT, @TYPNT, @PLG, @DETNT, @MSGNT, @FRDNT, @DTC)");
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
                    throw TrnDataOperationException.Create(TrnDataOperation.Insert, item, uow.Resources);
            }
        }

        public static LGNNT Update(LGNNTKEY currentKey, LGNNT item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!currentKey.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, currentKey);

                if (!item.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, item);

                qb = uow.CreateQueryBuilder();
                qb.Append("update LGNNT set FRDNT = @FRDNT where 1=1");

                qb.AddFilterClause(currentKey);
                qb.AddParam("FRDNT", new StringBool(item.FRDNT));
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

        public static int Delete(LGNNTKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from LGNNT where 1=1").AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }

        public static int Delete(LGNKEY key, TrnNotificationArea area, TrnNotificationDetail detail, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(@"delete LGNNT from LGNNT inner join LGN on LGN.IDH = LGNNT.IDH and  LGN.KLGN = LGNNT.KLGN   
                                    where TYPNT = @TYPNT and DETNT = @DETNT ");

                qb.AddFilterClause(key, "LGN");
                qb.AddParam("TYPNT", area.GetDbValue());
                qb.AddParam("DETNT", detail.GetDbValue());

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