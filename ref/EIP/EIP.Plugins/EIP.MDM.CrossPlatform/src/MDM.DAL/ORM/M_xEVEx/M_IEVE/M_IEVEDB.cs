using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.Tamm.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx
{
    public static class M_IEVEDB
    {
        public static M_IEVE Insert(M_IEVE item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"
                    insert into M_IEVE (IDN, KSE, EGID, DTE, MCODE, MDES, TMG, EQUE, DTR, RSRC, DTC, FINFO, PROG, DTIM)
                    values (@IDN, @KSE, @EGID, @DTE, @MCODE, @MDES, @TMG, @EQUE, @DTR, @RSRC, @DTC, @FINFO, @PROG, @DTIM)
                ");

                qb.AddParams(item);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        public static void BulkInsert(List<M_IEVE> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.BulkInsert(items, b => b.TargetTable("M_IEVE"));
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, null);
                throw;
            }
        }

        public static List<M_IEVEEx> Search(TrnEnumFilter<MdmServiceKind> service, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringArrayFilter deviceSerialNumber, TrnStringArrayFilter supplyPointCode, TrnDateTimeFilter timestamp, TrnEnumArrayFilter<MdmDeviceEvent> value, TrnStringArrayFilter hesProtocolCode, TrnEnumArrayFilter<MdmDeviceEventTiming> timing, TrnStringArrayFilter rawCode, TrnStringArrayFilter rawDescription, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"
                    select M_IEVE.IDN, M_IEVE.KSE, M_IEVE.KUT, M_IEVE.EGID, M_IEVE.MCODE, M_IEVE.MDES, M_IEVE.EQUE, M_IEVE.TMG, M_IEVE.RSRC
                    , M_IEVE.FINFO, M_IEVE.DTE, M_IEVE.DTR, M_IEVE.DTC, M_IEVE.PROG
                    , SINFO.DNE1, UTE.CODUTE, coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE, MSE.CODMSE, MSE.IDTLT, XLUT.DL as PROTOCOL 
                    from M_IEVE
                    inner join SINFO on SINFO.IDN = M_IEVE.IDN
                    inner join MSE on MSE.IDN = M_IEVE.IDN and MSE.KSE = M_IEVE.KSE
                    left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS
                    left join UTE on UTE.IDN = M_IEVE.IDN and UTE.KUT = M_IEVE.KUT
                    left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP      
                    where 1=1 
                ");

                qb.AddFilterClause(timestamp, StringDateMode.yyyyMMddHHmmss, "M_IEVE.DTE");

                if (value != null && value.Value != null)
                {
                    List<string> egids = new List<string>();

                    for (int i = 0; i < value.Value.Count; i++)
                    {

                        egids.Add($"@EGID_{i}");
                        qb.AddParam($"@EGID_{i}", (int)(value.Value[i]), System.Data.DbType.Int16);

                    }
                    if (egids.Count > 0)
                        qb.Append($" and M_IEVE.EGID in ({string.Join(",", egids.ToArray())})");
                }
                qb.AddFilterClause(timing, "M_IEVE.TMG");
                qb.AddFilterClause(service, "MSE.KS");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(deviceSerialNumber, "MSE.CODMSE");
                qb.AddFilterClause(supplyPointCode, "UTE.CODUTE");
                qb.AddFilterClause(hesProtocolCode, "XLUT.DL");
                qb.AddFilterClause(rawCode, "M_IEVE.MCODE");
                qb.AddFilterClause(rawDescription, "M_IEVE.MDES");

                qb.ApplyTopClause(maxItems);

                List<M_IEVEEx> items = qb.Search<M_IEVEEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IEVEEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}
