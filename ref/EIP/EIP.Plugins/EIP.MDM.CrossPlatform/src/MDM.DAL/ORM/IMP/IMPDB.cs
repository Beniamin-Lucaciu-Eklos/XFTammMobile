using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.IMP
{
    public static class IMPDB
    {
        public static IMP Load(IMPKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<IMP>();
                qb.AddFilterClause(key);

                IMP item = qb.Load<IMP>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static IMPEx Load(MdmServiceKind service, IMPKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("select IMP.*, SINFO.DNE1 from IMP inner join SINFO on SINFO.IDN = IMP.IDN where 1=1");

                qb.AddFilterEqualClause(service, "IMP.KS");
                qb.AddFilterClause(key);

                IMPEx item = qb.Load<IMPEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<IMP> Search(TrnStringArrayFilter idnItems, TrnStringFilter dia, TrnEnumArrayFilter<MdmServiceKind> services, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("select * from IMP where 1=1");
                qb.AddFilterClause(idnItems, "IDN");
                qb.AddFilterClause(dia, "DIA");
                qb.AddFilterClause(services, "KS");

                qb.AddLine("order by DIA");

                qb.ApplyTopClause(maxItems);

                List<IMP> items = qb.Search<IMP>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<IMP>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<IMPEx> Search(MdmServiceKind service, TrnModelKeyArrayFilter<IMPKEY> keyImp, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringFilter description, TrnDateTimeFilter existenceDate, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("select IMP.*, SINFO.DNE1 from IMP inner join SINFO on SINFO.IDN = IMP.IDN where 1=1");

                qb.AddFilterEqualClause(service, "IMP.KS");
                qb.AddFilterClause(keyImp, "IMP");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
                qb.AddFilterClause(description, "IMP.DIA", DbType.String);

                if (existenceDate.IsApplicable())
                {
                    if (existenceDate.Mode == TrnFilterMode.GreaterOrEqual)
                    {
                        qb.AddLine("and (IMP.AMENIA >= @EXISTDATE6) and IMP.AMINIA <= @EXISTDATE6");
                        qb.AddParam("EXISTDATE6", existenceDate.Value.Value, StringDateMode.yyyyMM);
                    }
                    else if (existenceDate.Mode == TrnFilterMode.LesserOrEqual)
                    {
                        qb.AddLine("and IMP.AMINIA <= @EXISTDATE6");
                        qb.AddParam("EXISTDATE6", existenceDate.Value.Value, StringDateMode.yyyyMM);
                    }
                    else if (existenceDate.Mode == TrnFilterMode.Between)
                    {
                        qb.AddLine("and IMP.AMENIA >= @EXISTFROMDATE6 and IMP.AMINIA <= @EXISTTODATE6");
                        qb.AddParam("EXISTFROMDATE6", existenceDate.FromValue.Value, StringDateMode.yyyyMM);
                        qb.AddParam("EXISTTODATE6", existenceDate.ToValue.Value, StringDateMode.yyyyMM);
                    }
                }

                qb.ApplyTopClause(maxItems);

                List<IMPEx> items = qb.Search<IMPEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<IMPEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}