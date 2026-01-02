using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.XMDL
{
    public static class XMDLEXDB
    {
        public static XMDLEX Load(XMDLEXKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(
                    @"select A.*, SINFO.DNE1, CFGNEG.VALPARAM
                    from ( select @IDN IDN, XMDL.* from XMDL ) A
                    inner join SINFO on SINFO.IDN = A.IDN
                    left join CFGNEG on CFGNEG.PARAM = A.CMDL and CFGNEG.IDN = A.IDN
					where 1=1");

                qb.AddFilterEqualClause(key.APPN.GetDbValue(), "A.APPN");
                qb.AddFilterEqualClause(key.CMDL, "A.CMDL");
                qb.AddFilterEqualClause(key.LNG.GetDbValue(), "A.LNG");
                qb.AddParam("IDN", key.IDN);

                XMDLEX item = qb.Load<XMDLEX>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<XMDLEX> Search(string idn, TrnEnumArrayFilter<TrnLanguage> lng, TrnStringArrayFilter cmdl, TrnStringFilter nmdl, TrnStringFilter dmdl, TrnEnumArrayFilter<TrnApplicationKind> appn, TrnStringFilter dne1, TrnBooleanFilter isActive, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(
                    @"select A.*, SINFO.DNE1, CFGNEG.VALPARAM
                    from ( select @IDN IDN, XMDL.* from XMDL where 1=1");

                qb.AddFilterClause(cmdl, "XMDL.CMDL");
                qb.AddFilterClause(nmdl, "XMDL.NMDL");
                qb.AddFilterClause(dmdl, "XMDL.DMDL");
                qb.AddFilterClause(appn, "XMDL.APPN");
                qb.AddFilterClause(lng, "XMDL.LNG");

                qb.Append(
                    @" ) A
                    inner join SINFO on SINFO.IDN = A.IDN
                    left join CFGNEG on CFGNEG.PARAM = A.CMDL and CFGNEG.IDN = A.IDN
					where 1=1 ");

                qb.AddFilterClause(dne1, "SINFO.DNE1", DbType.String);

                if (isActive.IsApplicable() && !isActive.Value.Value)
                    qb.AddLine("and CFGNEG.VALPARAM is null");

                if (isActive.IsApplicable() && isActive.Value.Value)
                    qb.AddLine("and CFGNEG.VALPARAM = 'X'");

                qb.AddParam("IDN", idn);

                qb.ApplyTopClause(maxItems);

                List<XMDLEX> items = qb.Search<XMDLEX>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<XMDLEX>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<SINFO.SINFO> SearchForCompaniesWithModuleEnabled(string code, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(
                    @"select SINFO.IDN, SINFO.DNE1
                    from SINFO
                    inner join CFGNEG on SINFO.IDN=CFGNEG.IDN 
                    where CFGNEG.PARAM = @CMDL and CFGNEG.VALPARAM='X' ");

                qb.AddParam("CMDL", code);

                qb.ApplyTopClause(maxItems);

                List<SINFO.SINFO> items = qb.Search<SINFO.SINFO>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<SINFO.SINFO>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<SINFOKEY> SearchForCompaniesWithModuleEnabled(string[] codes, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(
                    @"select SINFO.IDN 
            from SINFO
            inner join CFGNEG on SINFO.IDN=CFGNEG.IDN 
            where 1=1 ");

                var filter = new TrnStringArrayFilter(codes);
                qb.AddFilterClause(filter, "CFGNEG.PARAM");

                qb.Append(@" and CFGNEG.VALPARAM='X' ");
                qb.Append(@" group by SINFO.IDN");

                qb.ApplyTopClause(maxItems);

                List<SINFOKEY> items = qb.Search<SINFOKEY>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<SINFO.SINFO>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}
