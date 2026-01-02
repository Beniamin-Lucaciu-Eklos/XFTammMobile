using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.LNG
{
    public static class LGNDB
    {
        public static LGN LoadByKauth(string kauth, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (kauth.IsNullOrEmpty())
                    throw new TrnDataInvalidKeyException(uow.Resources, "KAUTH");

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<LGN>().AddFilterEqualClause(kauth, "KAUTH");

                LGN item = qb.Load<LGN>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, kauth);
                throw;
            }
        }

        public static LGN Load(LGNKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<LGN>();

                qb.AddFilterClause(key, "LGN");

                LGN item = qb.Load<LGN>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static LGNEx Load(string idh, string klgn, string kauth, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                bool byUser = !idh.IsNullOrEmpty() && !klgn.IsNullOrEmpty();
                bool byOperatorCode = !kauth.IsNullOrEmpty();

                if (!byUser && !byOperatorCode)
                    throw new TrnDataInvalidKeyException(uow.Resources, new LGNKEY() { IDH = idh, KLGN = klgn, KAUTH = kauth });

                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select LGN.IDH, LGN.KLGN, LGN.KAUTH, LGN.NOM, LGN.COG, LGN.EML, LGN.USN, LGN.PSW, LGN.PSWP1, LGN.PSWP2
					, LGN.PSWP3, LGN.PSWP4, LGN.DTLCH, LGN.DTEXP, LGN.FST, LGN.LNG, LGN.DTLA, LGN.FEXP, LGN.PSWCNT, LGN.LCPER  
					, SINFOC.DHIE, SINFOC.TYCO, count(*) NCOMP
                    from LGN 
                    inner join SINFOH on SINFOH.IDH = LGN.IDH
					inner join SINFOC on SINFOH.IDH = SINFOC.IDH
					left join SINFO on SINFO.IDN = SINFOH.IDN
                    where 1=1");

                qb.AddFilterEqualClause(idh, "LGN.IDH");
                qb.AddFilterEqualClause(klgn, "LGN.KLGN");
                qb.AddFilterEqualClause(kauth, "LGN.KAUTH");

                qb.AddLine(
                    @"group by LGN.IDH, LGN.KLGN, LGN.KAUTH, LGN.NOM, LGN.COG, LGN.EML, LGN.USN, LGN.PSW, LGN.PSWP1, LGN.PSWP2
					, LGN.PSWP3, LGN.PSWP4, LGN.DTLCH, LGN.DTEXP, LGN.FST, LGN.LNG, LGN.DTLA, LGN.FEXP, LGN.PSWCNT, LGN.LCPER  
					, SINFOC.DHIE, SINFOC.TYCO");

                LGNEx item = qb.Load<LGNEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<LGNEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<LGNEx> Search(TrnModelKeyArrayFilter<LGNKEY> lgnKey, TrnStringArrayFilter kauth, TrnStringFilter username, TrnStringFilter firstName, TrnStringFilter lastName, TrnStringFilter email, 
            TrnEnumArrayFilter<TrnLanguage> language, TrnModelKeyArrayFilter<SINFOCKEY> keySinfoc, TrnDateTimeFilter lastAccessDate, TrnEnumArrayFilter<TrnUserStatus> status,
            TrnStringFilter xPermissionCode, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select LGN.IDH, LGN.KLGN, LGN.KAUTH, LGN.NOM, LGN.COG, LGN.EML, LGN.USN, LGN.PSW, LGN.PSWP1, LGN.PSWP2
					, LGN.PSWP3, LGN.PSWP4, LGN.DTLCH, LGN.DTEXP, LGN.FST, LGN.LNG, LGN.DTLA, LGN.FEXP, LGN.PSWCNT, LGN.LCPER 
					, SINFOC.DHIE, SINFOC.TYCO, count(*) NCOMP
                    from LGN 
                    inner join SINFOC on LGN.IDH = SINFOC.IDH
					inner join SINFOH on SINFOH.IDH = LGN.IDH
					left join SINFO on SINFO.IDN = SINFOH.IDN
                    where 1=1");

                qb.AddFilterClause(lgnKey, "LGN");
                qb.AddFilterClause(kauth, "LGN.KAUTH");
                qb.AddFilterClause(username, "LGN.USN");
                qb.AddFilterClause(firstName, "LGN.NOM");
                qb.AddFilterClause(lastName, "LGN.COG");
                qb.AddFilterClause(email, "LGN.EML");
                qb.AddFilterClause(language, "LGN.LNG");
                qb.AddFilterClause(lastAccessDate, StringDateMode.yyyyMMddHHmmss, "LGN.DTLA");
                qb.AddFilterClause(status, "LGN.FST");
                qb.AddFilterClause(keySinfoc, "SINFOC");

                if (xPermissionCode.IsApplicable()) {
                    //@Perm must be XPER.TYP + XPER.IDPER example EALC
                    qb.Append($@" and EXISTS(
                            SELECT LGNOPE.IDN from LGNOPE 
                            inner join OPE on LGNOPE.IDN = OPE.IDN and LGNOPE.KOP = OPE.KOP
                            inner join OPC on OPC.IDN = OPE.IDN and OPC.KOC = OPE.KOCW
                            inner join OCF on OCF.IDN = OPC.IDN and OCF.KOC = OPC.KOC and OCF.FAB = 'A' 
                            where LGN.IDH = LGNOPE.IDH and LGN.KLGN = LGNOPE.KLGN 
                            and  OCF.FFU = @Perm
                            ) ");
                    qb.AddParam("@Perm", xPermissionCode.Value);
                }
                

                qb.Append(
                    @" group by LGN.IDH, LGN.KLGN, LGN.KAUTH, LGN.NOM, LGN.COG, LGN.EML, LGN.USN, LGN.PSW, LGN.PSWP1, LGN.PSWP2
					, LGN.PSWP3, LGN.PSWP4, LGN.DTLCH, LGN.DTEXP, LGN.FST, LGN.LNG, LGN.DTLA, LGN.FEXP, LGN.PSWCNT, LGN.LCPER  
					, SINFOC.DHIE, SINFOC.TYCO");

                qb.ApplyTopClause(maxItems);

                List<LGNEx> items = qb.Search<LGNEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<LGNEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static void Normalize(LGN item)
        {
            if (!item.NOM.IsNullOrWhiteSpace() && item.NOM.Length > 50)
                item.NOM = item.NOM.Substring(0, 50);

            if (!item.COG.IsNullOrWhiteSpace() && item.COG.Length > 50)
                item.COG = item.COG.Substring(0, 50);

            item.USN = NormalizeUSN(item.USN);
        }

        private static string NormalizeUSN(string usn)
        {
            return ORMHelper.NormalizeValue(usn, 16);
        }

        public static LGN Create(LGN item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                Normalize(item);

                qb = uow.CreateQueryBuilder();

                item.KLGN = qb.NewId(x => x.Idn(null).Sequence("LGN").Size(3));

                if (!item.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, item);

                qb.Append(@"insert into LGN (IDH, KLGN, KAUTH, NOM, COG, EML, USN, PSW, PSWP1, PSWP2, PSWP3, PSWP4, DTLCH, DTEXP, FST, LNG, DTLA, FEXP, PSWCNT, LGN.LCPER) 
                            values (@IDH, @KLGN, @KAUTH, @NOM, @COG, @EML, @USN, @PSW, @PSWP1, @PSWP2, @PSWP3, @PSWP4, @DTLCH, @DTEXP, @FST, @LNG, @DTLA, @FEXP, @PSWCNT, @LCPER)");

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

        public static LGN Update(LGN item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                Normalize(item);

                if (!item.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, item);

                qb = uow.CreateQueryBuilder();
                qb.Append("update LGN set USN = @USN, NOM = @NOM, COG = @COG, LNG = @LNG, FST= @FST, LCPER = @LCPER where IDH = @IDH and KLGN = @KLGN");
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

        public static int Delete(LGNKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from LGN where 1=1").AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }

        public static int UpdateUserName(LGNKEY key, string userName, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                string usn = NormalizeUSN(userName);

                qb = uow.CreateQueryBuilder();

                qb.Append("update LGN set USN = @USN where 1=1");
                qb.AddParam("USN", usn);
                qb.AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb, key, userName);
                throw;
            }
        }

        public static int UpdateLastAccessInfo(LGNKEY key, DateTime lastAccess, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("update LGN set DTLA = @DTLA where 1=1");
                qb.AddParam("DTLA", lastAccess, StringDateMode.yyyyMMddHHmmss);
                qb.AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb, key, lastAccess.ToString());
                throw;
            }
        }
    }
}