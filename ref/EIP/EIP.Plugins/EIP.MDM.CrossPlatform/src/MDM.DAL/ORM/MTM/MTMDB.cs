using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.MTM
{
    public static class MTMDB
    {
        public static MTM Load(MTMKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<MTM>();
                qb.AddFilterClause(key);

                MTM item = qb.Load<MTM>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<MTM> Search(TrnEnumArrayFilter<MdmServiceKind> services, TrnStringArrayFilter ttm, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"select * from MTM where 1=1 ");

                qb.AddFilterClause(services, "MTM.KS");
                qb.AddFilterClause(ttm, "MTM.TTM");

                qb.ApplyTopClause(maxItems);

                List<MTM> items = qb.Search<MTM>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MTM>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static MTM Create(MTM item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                item.KTM = qb.NewId(x => x.Idn(item.IDN).Sequence("MTM").Size(2));

                qb.Append(
                    @"insert into MTM (IDN,KTM,KS,DTM,CODMTM,TTM,TTF,CUU,CUI,XRD,KTE)
                    values (@IDN,@KTM,@KS,@DTM,@CODMTM,@TTM,@TTF,@CUU,@CUI,@XRD,@KTE)");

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