using DBEnum;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFDRCAM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFDRO
{
    public static class M_WFDRODB
    {
        public static List<M_WFDRO> Search(M_WFDRCAMKEY keyWfdr, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!keyWfdr.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, keyWfdr);

                qb = uow.CreateQueryBuilder();

                qb.Append($@" select * from M_WFDRO
                              left join SINFO on SINFO.IDN = M_WFDRO.IDN 
		                      where M_WFDRO.IDN = @IDN and M_WFDRO.KWFDR = @KWFDR ");

                qb.AddParam("IDN", keyWfdr.IDN);
                qb.AddParam("KWFDR", keyWfdr.KWFDR);

                List<M_WFDRO> items = qb.Search<M_WFDRO>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_WFDRO>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_WFDRO Create(M_WFDRO item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (item.KWFDRO.IsNullOrEmpty())
                {
                    qb = uow.CreateQueryBuilder();

                    item.KWFDRO = qb.NewId(x => x.Idn(item.IDN).Sequence("WFDRO").Size(6));
                }

                item.UPS = NormalizeUpsValue(item.UPS);
                item.UCD = DateTime.Now;
                item.UPD = NormalizeUpdValue(item.UPD);

                qb = uow.CreateQueryBuilder();

                qb.Append(@"insert into M_WFDRO (IDN, KWFDRO, KWFDR, CODMSE, CODUTE, FST, DAT, UCD, UPS, UPD) values (@IDN, @KWFDRO, @KWFDR, @CODMSE, @CODUTE, @FST, @DAT, @UCD, @UPS, @UPD)");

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

        public static int Delete(M_WFDRCAMKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from M_WFDRO where 1=1").AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }

        public static M_WFDRO_Stat StatisticsByMassiveWorkForceDataReading(M_WFDRCAMKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    select sum(case when M_WFDRO.FST = @FSTO then 1 else 0 end) NFSTO,
                           sum(case when M_WFDRO.FST = @FSTK then 1 else 0 end) NFSTP,
                           sum(case when M_WFDRO.FST = @FSTP then 1 else 0 end) NFSTK,
                           sum(case when M_WFDRO.FST = @FSTN then 1 else 0 end) NFSTN,
                           sum(case when M_WFDRO.IDN is not null then 1 else 0 end) NPI, M_WFDRCAM.IDN, M_WFDRCAM.KWFDR
                           from M_WFDRCAM
                           left join M_WFDRO on M_WFDRCAM.IDN = M_WFDRO.IDN and M_WFDRCAM.KWFDR = M_WFDRO.KWFDR
                           where M_WFDRCAM.IDN = @IDN and M_WFDRCAM.KWFDR = @KWFDR
                           group by M_WFDRCAM.IDN, M_WFDRCAM.KWFDR
                ");
                qb.AddParam("IDN", key.IDN);
                qb.AddParam("KWFDR", key.KWFDR);
                qb.AddParam("FSTO", MdmWorkForceDataReadingOrderStatus.Completed.GetDBValue());
                qb.AddParam("FSTK", MdmWorkForceDataReadingOrderStatus.Failed.GetDBValue());
                qb.AddParam("FSTP", MdmWorkForceDataReadingOrderStatus.Partial.GetDBValue());
                qb.AddParam("FSTN", MdmWorkForceDataReadingOrderStatus.New.GetDBValue());
            
                return qb.Load<M_WFDRO_Stat>();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_WFDRO_Stat>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        private static string NormalizeUpsValue(string ups)
        {
            if (ups.IsNullOrWhiteSpace())
                ups = "MDM";

            if (ups.Length > 16)
                ups = ups.Substring(0, 16);

            return ups;
        }

        private static DateTime NormalizeUpdValue(DateTime? upd)
        {
            return upd.HasValue ? upd.Value : DateTime.Now;
        }
    }
}