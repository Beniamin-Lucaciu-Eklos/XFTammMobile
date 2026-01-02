using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.OPC
{
    public static class OPCDB
    {
        public static List<OPCEx> Search(TrnModelKeyArrayFilter<OPCKEY> key, TrnStringFilter doc, TrnEnumArrayFilter<TrnApplicationKind> appn, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter idh, TrnStringFilter dhie, TrnStringFilter kauth, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select distinct OPC.*, SINFO.DNE1
                    from OPC
                    inner join SINFO on SINFO.IDN = OPC.IDN");

                if (!kauth.IsNullOrWhiteSpace() || !idh.IsNullOrWhiteSpace() || !dhie.IsNullOrWhiteSpace())
                {
                    qb.AddLine(
                        @"inner join OPE on OPC.IDN = OPE.IDN and OPC.KOC = OPE.KOCW
                        inner join LGNOPE on lGNOPE.IDN = OPE.IDN and LGNOPE.KOP = OPE.KOP
                        inner join LGN on LGN.IDH = LGNOPE.IDH and LGN.KLGN = LGNOPE.KLGN
                        inner join SINFOC on SINFOC.IDH = LGN.IDH");
                    qb.AddFilterClause(kauth, "LGN.KAUTH");
                    qb.AddFilterClause(idh, "LGN.IDH");
                    qb.AddFilterClause(dhie, "SINFOC.DHIE", DbType.String);
                }

                qb.AddLine("where 1=1");

                qb.AddFilterClause(key, "OPC");
                qb.AddFilterClause(appn, "OPC.APPN");
                qb.AddFilterClause(doc, "OPC.DOC", DbType.String);
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);

                qb.ApplyTopClause(maxItems);

                List<OPCEx> items = qb.Search<OPCEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<OPCEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static OPCEx Create(OPCEx item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                item.KOC = qb.NewId(x => x.Idn(item.IDN).Sequence("OPC").Size(2));
                qb.Append("insert into OPC (IDN, KOC, DOC, DOCEX, TYPP, APPN) values (@IDN, @KOC, @DOC, @DOCEX, @TYPP, @APPN)");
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

        public static OPCEx Update(OPCEx item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("update OPC set DOC = @DOC, DOCEX = @DOC ");

                if (item.TYPP.HasValue)
                    qb.Append(", TYPP = @TYPP");

                qb.AddLine("where IDN = @IDN and KOC = @KOC");

                qb.AddParam("IDN", item.IDN);
                qb.AddParam("KOC", item.KOC);

                if (item.TYPP.HasValue)
                    qb.AddParam("TYPP", item.TYPP.GetDbValue());

                qb.AddParam("DOC", item.DOC, DbType.String);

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

        public static int Delete(OPCKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append($"delete from OPC where 1=1").AddFilterClause(key);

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