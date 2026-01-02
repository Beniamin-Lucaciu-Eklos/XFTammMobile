using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.OPE
{
    public static class OPEDB
    {
        public static OPE Load(OPEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("select * from OPE where 1=1");

                qb.AddFilterClause(key, "OPE");

                OPE item = qb.Load<OPE>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static OPEEx LoadExtended(OPEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select OPE.*, SINFO.DNE1, OPC.DOC, OPC.APPN
                    from OPE 
                    inner join SINFO on SINFO.IDN = OPE.IDN
                    left join OPC on OPC.IDN = OPE.IDN and OPC.KOC = OPE.KOCW
                    where 1=1");

                qb.AddFilterClause(key, "OPE");

                OPEEx item = qb.Load<OPEEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<OPEEx> Search(TrnModelKeyArrayFilter<OPEKEY> key, TrnStringFilter dop, TrnStringFilter idh, TrnStringFilter klgn, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter dne1, TrnModelKeyArrayFilter<OPCKEY> keyOpc, TrnStringArrayFilter kocw, TrnEnumArrayFilter<MdmServiceKind> lks, TrnEnumArrayFilter<MdmServiceKind> lkssg, TrnEnumArrayFilter<MdmServiceKind> lksst, TrnEnumArrayFilter<MdmServiceKind> lkssl, TrnEnumArrayFilter<MdmServiceKind> lkssn, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select OPE.*, SINFO.DNE1, OPC.DOC, OPC.APPN
                    from OPE ");

                if (idh != null || klgn != null)
                {
                    qb.AddLine("inner join LGNOPE on LGNOPE.IDN = OPE.IDN and LGNOPE.KOP = OPE.KOP");
                    qb.AddFilterClause(idh, "LGNOPE.IDH");
                    qb.AddFilterClause(klgn, "LGNOPE.KLGN");
                }

                qb.AddLine(
                    @"inner join SINFO on SINFO.IDN = OPE.IDN
                    left join OPC on OPC.IDN = OPE.IDN and OPC.KOC = OPE.KOCW
                    Where 1=1");

                qb.AddFilterClause(key, "OPE");
                qb.AddFilterClause(dop, "OPE.DOP");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(dne1, "SINFO.DNE1", DbType.String);
                qb.AddFilterClause(keyOpc, "OPC");
                qb.AddFilterClause(kocw, "OPE.KOCW");
                qb.AddFilterContainsClause(lks, "OPE.LKS");
                qb.AddFilterContainsClause(lkssg, "OPE.LKSSG");
                qb.AddFilterContainsClause(lksst, "OPE.LKSST");
                qb.AddFilterContainsClause(lkssl, "OPE.LKSSL");
                qb.AddFilterContainsClause(lkssn, "OPE.LKSSN");

                qb.ApplyTopClause(maxItems);

                List<OPEEx> items = qb.Search<OPEEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<OPEEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static OPE Create(OPE item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                NormalizeForReti(item);

                qb = uow.CreateQueryBuilder();

                item.KOP = qb.NewId(x => x.Idn(item.IDN).Sequence("OPE").Size(3));

                qb.Append("insert into OPE (IDN, KOP, FST, DOP, TEL, FAX, IND, CAP, CIT, PRO, NAZ, KOC, KOCW, LKS, LKSSG, LKSST, LKSSL, LKSSN) values (@IDN, @KOP, @FST, @DOP, @TEL, @FAX, @IND, @CAP, @CIT, @PRO, @NAZ, @KOC, @KOCW, @LKS, @LKSSG, @LKSST, @LKSSL, @LKSSN) ");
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

        public static OPE Update(OPE item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update OPE set DOP = @DOP, TEL = @TEL, FAX = @FAX, IND = @IDN, CAP = @CAP, CIT = @CIT, PRO = @PRO, NAZ = @NAZ, KOCW = @KOCW, LKS = @LKS, LKSSG = @LKSSG, LKSST = @LKSST, LKSSL = @LKSSL, LKSSN = @LKSSN where IDN = @IDN and KOP = @KOP ");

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

        public static int Update(OPEKEY key, string dop, string kocw, string lks, string lkssg, string lksst, string lkssl, string lkssn, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update OPE set DOP = @DOP, KOCW = @KOCW, LKS = @LKS, LKSSG = @LKSSG, LKSST = @LKSST, LKSSL = @LKSSL, LKSSN = @LKSSN where IDN = @IDN and KOP = @KOP ");

                qb.AddParam("IDN", key.IDN);
                qb.AddParam("KOP", key.KOP);
                qb.AddParam("DOP", dop);
                qb.AddParam("KOCW", kocw);
                qb.AddParam("LKS", lks);
                qb.AddParam("LKSSG", lkssg);
                qb.AddParam("LKSST", lksst);
                qb.AddParam("LKSSL", lkssl);
                qb.AddParam("LKSSN", lkssn);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb, key);
                throw;
            }
        }

        public static int Delete(OPEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(@"delete from OPE where 1=1").AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }

        private static void NormalizeForReti(OPE item)
        {
            item.FST = "N";
            item.KOC = "#0";
        }
    }
}