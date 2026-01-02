using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx
{
    public static partial class M_ILPQTDB
    {
        public static M_ILPQT Load(M_ILPQTKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_ILPQT>();
                qb.AddFilterClause(key);

                M_ILPQT item = qb.Load<M_ILPQT>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_ILPQT> Search(ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_ILPQT>();

                List<M_ILPQT> items = qb.Search<M_ILPQT>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_ILPQT Create(M_ILPQT item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_ILPQT (CODMSE, IDTLT, DTQ, TYPQ, DTE, RSRC, H0015,H0030,H0045,H0100,H0115,H0130,H0145,H0200,H0215,H0230,H0245,H0300,H0315,H0330,H0345,H0400,H0415,H0430,H0445,H0500,H0515,H0530,H0545,H0600,H0615,H0630,H0645,H0700,H0715,H0730,H0745,H0800,H0815,H0830,H0845,H0900,H0915,H0930,H0945,H1000,H1015,H1030,H1045,H1100,H1115,H1130,H1145,H1200,H1215,H1230,H1245,H1300,H1315,H1330,H1345,H1400,H1415,H1430,H1445,H1500,H1515,H1530,H1545,H1600,H1615,H1630,H1645,H1700,H1715,H1730,H1745,H1800,H1815,H1830,H1845,H1900,H1915,H1930,H1945,H2000,H2015,H2030,H2045,H2100,H2115,H2130,H2145,H2200,H2215,H2230,H2245,H2300,H2315,H2330,H2345,H2400,H2415,H2430,H2445,H2500,C0015,C0030,C0045,C0100,C0115,C0130,C0145,C0200,C0215,C0230,C0245,C0300,C0315,C0330,C0345,C0400,C0415,C0430,C0445,C0500,C0515,C0530,C0545,C0600,C0615,C0630,C0645,C0700,C0715,C0730,C0745,C0800,C0815,C0830,C0845,C0900,C0915,C0930,C0945,C1000,C1015,C1030,C1045,C1100,C1115,C1130,C1145,C1200,C1215,C1230,C1245,C1300,C1315,C1330,C1345,C1400,C1415,C1430,C1445,C1500,C1515,C1530,C1545,C1600,C1615,C1630,C1645,C1700,C1715,C1730,C1745,C1800,C1815,C1830,C1845,C1900,C1915,C1930,C1945,C2000,C2015,C2030,C2045,C2100,C2115,C2130,C2145,C2200,C2215,C2230,C2245,C2300,C2315,C2330,C2345,C2400,C2415,C2430,C2445,C2500,PTAG) 
                    values (@CODMSE, @IDTLT, @DTQ, @TYPQ, @DTE, @RSRC, @H0015,@H0030,@H0045,@H0100,@H0115,@H0130,@H0145,@H0200,@H0215,@H0230,@H0245,@H0300,@H0315,@H0330,@H0345,@H0400,@H0415,@H0430,@H0445,@H0500,@H0515,@H0530,@H0545,@H0600,@H0615,@H0630,@H0645,@H0700,@H0715,@H0730,@H0745,@H0800,@H0815,@H0830,@H0845,@H0900,@H0915,@H0930,@H0945,@H1000,@H1015,@H1030,@H1045,@H1100,@H1115,@H1130,@H1145,@H1200,@H1215,@H1230,@H1245,@H1300,@H1315,@H1330,@H1345,@H1400,@H1415,@H1430,@H1445,@H1500,@H1515,@H1530,@H1545,@H1600,@H1615,@H1630,@H1645,@H1700,@H1715,@H1730,@H1745,@H1800,@H1815,@H1830,@H1845,@H1900,@H1915,@H1930,@H1945,@H2000,@H2015,@H2030,@H2045,@H2100,@H2115,@H2130,@H2145,@H2200,@H2215,@H2230,@H2245,@H2300,@H2315,@H2330,@H2345,@H2400,@H2415,@H2430,@H2445,@H2500,@C0015,@C0030,@C0045,@C0100,@C0115,@C0130,@C0145,@C0200,@C0215,@C0230,@C0245,@C0300,@C0315,@C0330,@C0345,@C0400,@C0415,@C0430,@C0445,@C0500,@C0515,@C0530,@C0545,@C0600,@C0615,@C0630,@C0645,@C0700,@C0715,@C0730,@C0745,@C0800,@C0815,@C0830,@C0845,@C0900,@C0915,@C0930,@C0945,@C1000,@C1015,@C1030,@C1045,@C1100,@C1115,@C1130,@C1145,@C1200,@C1215,@C1230,@C1245,@C1300,@C1315,@C1330,@C1345,@C1400,@C1415,@C1430,@C1445,@C1500,@C1515,@C1530,@C1545,@C1600,@C1615,@C1630,@C1645,@C1700,@C1715,@C1730,@C1745,@C1800,@C1815,@C1830,@C1845,@C1900,@C1915,@C1930,@C1945,@C2000,@C2015,@C2030,@C2045,@C2100,@C2115,@C2130,@C2145,@C2200,@C2215,@C2230,@C2245,@C2300,@C2315,@C2330,@C2345,@C2400,@C2415,@C2430,@C2445,@C2500,@PTAG)");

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
                    throw;
            }
        }

        public static void BulkInsert(List<M_ILPQT> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.BulkInsert(items, b => b.TargetTable("M_ILPQT"));
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, null);
                throw;
            }
        }

        public static int MarkItems(MdmReadingDestinationType dType, DateTime startSending, long marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

                qb.Append($@"update {queryMaxItems} M_ILPQT set PTAG = @PTAG where PTAG IS NULL and TDEST=@TDEST and DTS <= @DTS");

                qb.AddParam("PTAG", marker);
                qb.AddParam("TDEST", dType.GetDbValue());
                qb.AddParam("DTS", startSending.ToString("yyyyMMddHHmmss"));
                
                return qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPQT>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_ILPQTEx> GetMarkedItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {

                qb = uow.CreateQueryBuilder();
                qb.Append($@"select M_ILPQT.*, UTE.CODUTE, MMU.KAPI, MMU.KASI
                             from M_ILPQT
                             inner join MMU on MMU.IDN = M_ILPQT.IDN
                                and MMU.KSE = M_ILPQT.KSE
                                -- filtro che rimuove le pose non inviate a mdmm
                                and MMU.KMU = M_ILPQT.KMU
                                and substring(M_ILPQT.DTQ, 1, 8) between MMU.DMON and MMU.DMOF
                             inner join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT

                   where M_ILPQT.PTAG = @PTAG;
                ");
                qb.AddParam("PTAG", marker);

                List<M_ILPQTEx> items = qb.Search<M_ILPQTEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_ILPQTEx> GetMarkedItemsForMdmm(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {

                qb = uow.CreateQueryBuilder();
                qb.Append($@"select distinct M_ILPQ.*, UTE.CODUTE, MMU.KAPI, MMU.KASI, MMU.KMU
                             from M_ILPQT
                             inner join MMU on MMU.IDN = M_ILPQT.IDN and MMU.KSE = M_ILPQT.KSE and MMU.KMU = M_ILPQT.KMU and substring(M_ILPQT.DTQ, 1, 8) between MMU.DMON and MMU.DMOF
                             inner join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT
                             inner join M_ILPQ on M_ILPQ.IDN = M_ILPQT.IDN and M_ILPQ.KSE = M_ILPQT.KSE and M_ILPQ.DTQ = M_ILPQT.DTQ 
                                        and M_ILPQ.TYPQ in('{string.Join("','", M_ILPQHelper.MeasureTypesForMdmm.Select(tt => tt.GetDbValue()))}') 

                   where M_ILPQT.PTAG = @PTAG;
                ");
                qb.AddParam("PTAG", marker);

                List<M_ILPQTEx> items = qb.Search<M_ILPQTEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static string BuildCompanyValidityValues(List<KeyValuePair<string, MdmLoadProfileValidityRawData>> validityConfiguration)
        {
            if (validityConfiguration.IsNullOrEmpty())
                return "none";

            var cfgList = new List<string>();
            foreach (var cfg in validityConfiguration)
            {
                cfgList.Add($"{cfg.Key}-{cfg.Value.GetDBValue()};");
            }
            var res = cfgList.SafeJoin();

            return res;
        }

        public static int ExportToM_ILPDE(long marker, List<KeyValuePair<string, MdmLoadProfileValidityRawData>> idnValidityConfiguration, ITrnUnitOfWork uow)
        {
            string valuesToPassDefinition;

            ITrnQueryBuilder qb = null;
            try
            {
                Func<string, string> buildValCondition;

                if (idnValidityConfiguration.IsNullOrEmpty())
                {
                    valuesToPassDefinition = string.Empty;
                    buildValCondition = validity => $"q.{validity} in ('0','4','5')"; // Ok, OutageOfLessThan1Minute, OutageLongerThan1Minute
                }
                else
                {
                    var companyValidityValues = BuildCompanyValidityValues(idnValidityConfiguration);
                    valuesToPassDefinition = $"DECLARE @VALUESTOPASS VARCHAR({companyValidityValues.Length}) = '{companyValidityValues}'";
                    buildValCondition = validity => $"CHARINDEX(CONCAT(q.IDN,'-',q.{validity},';'), @VALUESTOPASS) > 0";
                }

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                qb.Append($@"
                    DECLARE @ProcessedLoadProfiles int;

                    {valuesToPassDefinition}

                    select ex.ID, ex.IDN, ex.KSE,  ex.DTQ, LEFT(ex.DTQ,8) DTQD,
                            MMU.KMU, 
                            case when ex.TYPQ in ('APQ', 'ASQ','IPQ','ISQ','CPQ','CSQ') then MMU.FXC else null end FXC,
                            case when
                                  RIGHT(ex.DTQ,4) = @ZEROHHMM and ex.DTS <= @DTNOW
                            then 'EXP'
                            else 'NOEXP'
                            end as FSTN,
                        
                        case when MMU.FXC = 'X' THEN  
                            case ex.TYPQ
                            when 'APQ' then 'ASQ'
                            when 'ASQ' then 'APQ'
                            when 'IPQ' then 'ISQ'
                            when 'ISQ' then 'IPQ'
                            when 'CPQ' then 'CSQ'
                            when 'CSQ' then 'CPQ'
                            else
                               ex.TYPQ
                            end
                        else
                            ex.TYPQ
                        end 
                        as TYPQ

                    into #T
                    from M_ILPQT ex
                    inner join MMU on MMU.IDN = ex.IDN and ex.KSE = MMU.KSE and LEFT(ex.DTQ,8) between MMU.DMON and MMU.DMOF
                    where ex.PTAG = @PTAG and ex.TDEST = @TDEST;

                    BEGIN TRY
                        delete intQ 
                        from #T T
                        inner join M_ILPDE intQ on intQ.IDN = T.IDN and intQ.KMU = T.KMU and intQ.DTQ = T.DTQD and intQ.TYPQ = T.TYPQ and intQ.VER = 0 and T.FSTN = @FSTEXP;
              
                        insert into M_ILPDE (IDN, KMU, DTQ, TYPQ, VER, FORI, DTE, DTIM, AVOL, H0015, H0030, H0045, H0100, H0115, H0130, H0145, H0200, H0215, H0230, H0245, H0300, H0315, H0330, H0345, H0400, H0415, H0430, H0445, H0500, H0515, H0530, H0545, H0600, H0615, H0630, H0645, H0700, H0715, H0730, H0745, H0800, H0815, H0830, H0845, H0900, H0915, H0930, H0945, H1000, H1015, H1030, H1045, H1100, H1115, H1130, H1145, H1200, H1215, H1230, H1245, H1300, H1315, H1330, H1345, H1400, H1415, H1430, H1445, H1500, H1515, H1530, H1545, H1600, H1615, H1630, H1645, H1700, H1715, H1730, H1745, H1800, H1815, H1830, H1845, H1900, H1915, H1930, H1945, H2000, H2015, H2030, H2045, H2100, H2115, H2130, H2145, H2200, H2215, H2230, H2245, H2300, H2315, H2330, H2345, H2400, H2415, H2430, H2445, H2500, C0015, C0030, C0045, C0100, C0115, C0130, C0145, C0200, C0215, C0230, C0245, C0300, C0315, C0330, C0345, C0400, C0415, C0430, C0445, C0500, C0515, C0530, C0545, C0600, C0615, C0630, C0645, C0700, C0715, C0730, C0745, C0800, C0815, C0830, C0845, C0900, C0915, C0930, C0945, C1000, C1015, C1030, C1045, C1100, C1115, C1130, C1145, C1200, C1215, C1230, C1245, C1300, C1315, C1330, C1345, C1400, C1415, C1430, C1445, C1500, C1515, C1530, C1545, C1600, C1615, C1630, C1645, C1700, C1715, C1730, C1745, C1800, C1815, C1830, C1845, C1900, C1915, C1930, C1945, C2000, C2015, C2030, C2045, C2100, C2115, C2130, C2145, C2200, C2215, C2230, C2245, C2300, C2315, C2330, C2345, C2400, C2415, C2430, C2445, C2500, NCE, FXC, UCD)
                        select distinct q.IDN, q.KMU, q.DTQ, q.TYPQ, 0 as VER, 'X' as FORI, 
                        q.DTE, q.DTIM,
                        ((case when {buildValCondition("C0015")} then (q.H0015/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0030")} then (q.H0030/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0045")} then (q.H0045/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0100")} then (q.H0100/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0115")} then (q.H0115/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0130")} then (q.H0130/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0145")} then (q.H0145/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0200")} then (q.H0200/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0215")} then (q.H0215/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0230")} then (q.H0230/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0245")} then (q.H0245/1000.)*KFACT else 0 end)  + (case when {buildValCondition("C0300")} then (q.H0300/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0315")} then (q.H0315/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0330")} then (q.H0330/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0345")} then (q.H0345/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0400")} then (q.H0400/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0415")} then (q.H0415/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0430")} then (q.H0430/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0445")} then (q.H0445/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0500")} then (q.H0500/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0515")} then (q.H0515/1000.)*KFACT else 0 end) +  (case when {buildValCondition("C0530")} then (q.H0530/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0545")} then (q.H0545/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0600")} then (q.H0600/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0615")} then (q.H0615/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0630")} then (q.H0630/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0645")} then (q.H0645/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0700")} then (q.H0700/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0715")} then (q.H0715/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0730")} then (q.H0730/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0745")} then (q.H0745/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0800")} then (q.H0800/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0815")} then (q.H0815/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0830")} then (q.H0830/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0845")} then (q.H0845/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0900")} then (q.H0900/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0915")} then (q.H0915/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0930")} then (q.H0930/1000.)*KFACT else 0 end) + (case when {buildValCondition("C0945")} then (q.H0945/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1000")} then (q.H1000/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1015")} then (q.H1015/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1030")} then (q.H1030/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1045")} then (q.H1045/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1100")} then (q.H1100/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1115")} then (q.H1115/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1130")} then (q.H1130/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1145")} then (q.H1145/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1200")} then (q.H1200/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1215")} then (q.H1215/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1230")} then (q.H1230/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1245")} then (q.H1245/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1300")} then (q.H1300/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1315")} then (q.H1315/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1330")} then (q.H1330/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1345")} then (q.H1345/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1400")} then (q.H1400/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1415")} then (q.H1415/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1430")} then (q.H1430/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1445")} then (q.H1445/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1500")} then (q.H1500/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1515")} then (q.H1515/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1530")} then (q.H1530/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1545")} then (q.H1545/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1600")} then (q.H1600/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1615")} then (q.H1615/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1630")} then (q.H1630/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1645")} then (q.H1645/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1700")} then (q.H1700/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1715")} then (q.H1715/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1730")} then (q.H1730/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1745")} then (q.H1745/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1800")} then (q.H1800/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1815")} then (q.H1815/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1830")} then (q.H1830/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1845")} then (q.H1845/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1900")} then (q.H1900/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1915")} then (q.H1915/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1930")} then (q.H1930/1000.)*KFACT else 0 end) + (case when {buildValCondition("C1945")} then (q.H1945/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2000")} then (q.H2000/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2015")} then (q.H2015/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2030")} then (q.H2030/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2045")} then (q.H2045/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2100")} then (q.H2100/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2115")} then (q.H2115/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2130")} then (q.H2130/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2145")} then (q.H2145/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2200")} then (q.H2200/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2215")} then (q.H2215/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2230")} then (q.H2230/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2245")} then (q.H2245/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2300")} then (q.H2300/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2315")} then (q.H2315/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2330")} then (q.H2330/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2345")} then (q.H2345/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2400")} then (q.H2400/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2415")} then (q.H2415/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2430")} then (q.H2430/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2445")} then (q.H2445/1000.)*KFACT else 0 end) + (case when {buildValCondition("C2500")} then (q.H2500/1000.)*KFACT else 0 end)) as AVOL,
                        case when {buildValCondition("C0015")} then (q.H0015/1000.)*KFACT else null end as H0015, 
                        case when {buildValCondition("C0030")} then (q.H0030/1000.)*KFACT else null end as H0030, case when {buildValCondition("C0045")} then (q.H0045/1000.)*KFACT else null end as H0045, case when {buildValCondition("C0100")} then (q.H0100/1000.)*KFACT else null end as H0100, case when {buildValCondition("C0115")} then (q.H0115/1000.)*KFACT else null end as H0115, case when {buildValCondition("C0130")} then (q.H0130/1000.)*KFACT else null end as H0130, case when {buildValCondition("C0145")} then (q.H0145/1000.)*KFACT else null end as H0145, case when {buildValCondition("C0200")} then (q.H0200/1000.)*KFACT else null end as H0200, case when {buildValCondition("C0215")} then (q.H0215/1000.)*KFACT else null end as H0215, case when {buildValCondition("C0230")} then (q.H0230/1000.)*KFACT else null end as H0230, case when {buildValCondition("C0245")} then (q.H0245/1000.)*KFACT else null end as H0245, case when {buildValCondition("C0300")} then (q.H0300/1000.)*KFACT else null end as H0300, case when {buildValCondition("C0315")} then (q.H0315/1000.)*KFACT else null end as H0315, case when {buildValCondition("C0330")} then (q.H0330/1000.)*KFACT else null end as H0330, case when {buildValCondition("C0345")} then (q.H0345/1000.)*KFACT else null end as H0345, case when {buildValCondition("C0400")} then (q.H0400/1000.)*KFACT else null end as H0400, case when {buildValCondition("C0415")} then (q.H0415/1000.)*KFACT else null end as H0415, case when {buildValCondition("C0430")} then (q.H0430/1000.)*KFACT else null end as H0430, case when {buildValCondition("C0445")} then (q.H0445/1000.)*KFACT else null end as H0445, case when {buildValCondition("C0500")} then (q.H0500/1000.)*KFACT else null end as H0500, case when {buildValCondition("C0515")} then (q.H0515/1000.)*KFACT else null end as H0515,case when {buildValCondition("C0530")} then (q.H0530/1000.)*KFACT else null end as H0530, case when {buildValCondition("C0545")} then (q.H0545/1000.)*KFACT else null end as H0545, case when {buildValCondition("C0600")} then (q.H0600/1000.)*KFACT else null end as H0600, case when {buildValCondition("C0615")} then (q.H0615/1000.)*KFACT else null end as H0615, case when {buildValCondition("C0630")} then (q.H0630/1000.)*KFACT else null end as H0630, case when {buildValCondition("C0645")} then (q.H0645/1000.)*KFACT else null end as H0645, case when {buildValCondition("C0700")} then (q.H0700/1000.)*KFACT else null end as H0700, case when {buildValCondition("C0715")} then (q.H0715/1000.)*KFACT else null end as H0715, case when {buildValCondition("C0730")} then (q.H0730/1000.)*KFACT else null end as H0730, case when {buildValCondition("C0745")} then (q.H0745/1000.)*KFACT else null end as H0745, case when {buildValCondition("C0800")} then (q.H0800/1000.)*KFACT else null end as H0800, case when {buildValCondition("C0815")} then (q.H0815/1000.)*KFACT else null end as H0815, case when {buildValCondition("C0830")} then (q.H0830/1000.)*KFACT else null end as H0830, case when {buildValCondition("C0845")} then (q.H0845/1000.)*KFACT else null end as H0845, case when {buildValCondition("C0900")} then (q.H0900/1000.)*KFACT else null end as H0900, case when {buildValCondition("C0915")} then (q.H0915/1000.)*KFACT else null end as H0915, case when {buildValCondition("C0930")} then (q.H0930/1000.)*KFACT else null end as H0930, case when {buildValCondition("C0945")} then (q.H0945/1000.)*KFACT else null end as H0945, case when {buildValCondition("C1000")} then (q.H1000/1000.)*KFACT else null end as H1000, case when {buildValCondition("C1015")} then (q.H1015/1000.)*KFACT else null end as H1015, case when {buildValCondition("C1030")} then (q.H1030/1000.)*KFACT else null end as H1030, case when {buildValCondition("C1045")} then (q.H1045/1000.)*KFACT else null end as H1045, case when {buildValCondition("C1100")} then (q.H1100/1000.)*KFACT else null end as H1100, case when {buildValCondition("C1115")} then (q.H1115/1000.)*KFACT else null end as H1115, case when {buildValCondition("C1130")} then (q.H1130/1000.)*KFACT else null end as H1130, case when {buildValCondition("C1145")} then (q.H1145/1000.)*KFACT else null end as H1145, case when {buildValCondition("C1200")} then (q.H1200/1000.)*KFACT else null end as H1200, case when {buildValCondition("C1215")} then (q.H1215/1000.)*KFACT else null end as H1215, case when {buildValCondition("C1230")} then (q.H1230/1000.)*KFACT else null end as H1230, case when {buildValCondition("C1245")} then (q.H1245/1000.)*KFACT else null end as H1245, case when {buildValCondition("C1300")} then (q.H1300/1000.)*KFACT else null end as H1300, case when {buildValCondition("C1315")} then (q.H1315/1000.)*KFACT else null end as H1315, case when {buildValCondition("C1330")} then (q.H1330/1000.)*KFACT else null end as H1330, case when {buildValCondition("C1345")} then (q.H1345/1000.)*KFACT else null end as H1345, case when {buildValCondition("C1400")} then (q.H1400/1000.)*KFACT else null end as H1400, case when {buildValCondition("C1415")} then (q.H1415/1000.)*KFACT else null end as H1415, case when {buildValCondition("C1430")} then (q.H1430/1000.)*KFACT else null end as H1430, case when {buildValCondition("C1445")} then (q.H1445/1000.)*KFACT else null end as H1445, case when {buildValCondition("C1500")} then (q.H1500/1000.)*KFACT else null end as H1500, case when {buildValCondition("C1515")} then (q.H1515/1000.)*KFACT else null end as H1515, case when {buildValCondition("C1530")} then (q.H1530/1000.)*KFACT else null end as H1530, case when {buildValCondition("C1545")} then (q.H1545/1000.)*KFACT else null end as H1545, case when {buildValCondition("C1600")} then (q.H1600/1000.)*KFACT else null end as H1600, case when {buildValCondition("C1615")} then (q.H1615/1000.)*KFACT else null end as H1615, case when {buildValCondition("C1630")} then (q.H1630/1000.)*KFACT else null end as H1630, case when {buildValCondition("C1645")} then (q.H1645/1000.)*KFACT else null end as H1645, case when {buildValCondition("C1700")} then (q.H1700/1000.)*KFACT else null end as H1700, case when {buildValCondition("C1715")} then (q.H1715/1000.)*KFACT else null end as H1715, case when {buildValCondition("C1730")} then (q.H1730/1000.)*KFACT else null end as H1730, case when {buildValCondition("C1745")} then (q.H1745/1000.)*KFACT else null end as H1745, case when {buildValCondition("C1800")} then (q.H1800/1000.)*KFACT else null end as H1800, case when {buildValCondition("C1815")} then (q.H1815/1000.)*KFACT else null end as H1815, case when {buildValCondition("C1830")} then (q.H1830/1000.)*KFACT else null end as H1830, case when {buildValCondition("C1845")} then (q.H1845/1000.)*KFACT else null end as H1845, case when {buildValCondition("C1900")} then (q.H1900/1000.)*KFACT else null end as H1900, case when {buildValCondition("C1915")} then (q.H1915/1000.)*KFACT else null end as H1915, case when {buildValCondition("C1930")} then (q.H1930/1000.)*KFACT else null end as H1930, case when {buildValCondition("C1945")} then (q.H1945/1000.)*KFACT else null end as H1945, case when {buildValCondition("C2000")} then (q.H2000/1000.)*KFACT else null end as H2000, case when {buildValCondition("C2015")} then (q.H2015/1000.)*KFACT else null end as H2015, case when {buildValCondition("C2030")} then (q.H2030/1000.)*KFACT else null end as H2030, case when {buildValCondition("C2045")} then (q.H2045/1000.)*KFACT else null end as H2045, case when {buildValCondition("C2100")} then (q.H2100/1000.)*KFACT else null end as H2100, case when {buildValCondition("C2115")} then (q.H2115/1000.)*KFACT else null end as H2115, case when {buildValCondition("C2130")} then (q.H2130/1000.)*KFACT else null end as H2130, case when {buildValCondition("C2145")} then (q.H2145/1000.)*KFACT else null end as H2145, case when {buildValCondition("C2200")} then (q.H2200/1000.)*KFACT else null end as H2200, case when {buildValCondition("C2215")} then (q.H2215/1000.)*KFACT else null end as H2215, case when {buildValCondition("C2230")} then (q.H2230/1000.)*KFACT else null end as H2230, case when {buildValCondition("C2245")} then (q.H2245/1000.)*KFACT else null end as H2245, case when {buildValCondition("C2300")} then (q.H2300/1000.)*KFACT else null end as H2300, case when {buildValCondition("C2315")} then (q.H2315/1000.)*KFACT else null end as H2315, case when {buildValCondition("C2330")} then (q.H2330/1000.)*KFACT else null end as H2330, case when {buildValCondition("C2345")} then (q.H2345/1000.)*KFACT else null end as H2345, case when {buildValCondition("C2400")} then (q.H2400/1000.)*KFACT else null end as H2400, case when {buildValCondition("C2415")} then (q.H2415/1000.)*KFACT else null end as H2415, case when {buildValCondition("C2430")} then (q.H2430/1000.)*KFACT else null end as H2430, case when {buildValCondition("C2445")} then (q.H2445/1000.)*KFACT else null end as H2445, case when {buildValCondition("C2500")} then (q.H2500/1000.)*KFACT else null end as H2500,
                        q.C0015, q.C0030, q.C0045, q.C0100, q.C0115, q.C0130, q.C0145, q.C0200, q.C0215, q.C0230, q.C0245, q.C0300, q.C0315, q.C0330, q.C0345, q.C0400, q.C0415, q.C0430, q.C0445, q.C0500, q.C0515, q.C0530, q.C0545, q.C0600, q.C0615, q.C0630, q.C0645, q.C0700, q.C0715, q.C0730, q.C0745, q.C0800, q.C0815, q.C0830, q.C0845, q.C0900, q.C0915, q.C0930, q.C0945, q.C1000, q.C1015, q.C1030, q.C1045, q.C1100, q.C1115, q.C1130, q.C1145, q.C1200, q.C1215, q.C1230, q.C1245, q.C1300, q.C1315, q.C1330, q.C1345, q.C1400, q.C1415, q.C1430, q.C1445, q.C1500, q.C1515, q.C1530, q.C1545, q.C1600, q.C1615, q.C1630, q.C1645, q.C1700, q.C1715, q.C1730, q.C1745, q.C1800, q.C1815, q.C1830, q.C1845, q.C1900, q.C1915, q.C1930, q.C1945, q.C2000, q.C2015, q.C2030, q.C2045, q.C2100, q.C2115, q.C2130, q.C2145, q.C2200, q.C2215, q.C2230, q.C2245, q.C2300, q.C2315, q.C2330, q.C2345, q.C2400, q.C2415, q.C2430, q.C2445, q.C2500, 
                        (q.NCE + q.NCK) as NCE, q.FXC, @DTNOW as UCD
                        from (
                        select 
                        case when (MTM.TTM='C') then
                          ((case when COALESCE(MMU.KAPI, 1.0) <> 0.0 then COALESCE(MMU.KAPI * 1.0, 1.0) else 1.0 end)
                            / (case when COALESCE(MMU.KASI,1.0) <> 0.0 then COALESCE(MMU.KASI * 1.0, 1.0) else 1.0 end)) 
                          * 
                          ((case when COALESCE(MMU.KVPI,1.0) <> 0.0 then COALESCE(MMU.KVPI * 1.0, 1.0) else 1.0 end)
                            / (case when COALESCE(MMU.KVSI,1.0) <> 0.0 then COALESCE(MMU.KVSI * 1.0, 1.0) else 1.0 end))
                        else
                          case when (KMTE.CODMTE in ('GESIS','GISS')) then
                            (case when COALESCE(MMU.KAPI, 1.0) <> 0.0 then COALESCE(MMU.KAPI * 1.0, 1.0) else 1.0 end) 
	                         / (case when COALESCE(MMU.KASI,1.0) <> 0.0 then COALESCE(MMU.KASI * 1.0, 1.0) else 1.0 end)
                          else
                            1.0
                          end
                        end KFACT,
                        mmu.IDN, mmu.KSE, mmu.KMU, SUBSTRING(c.DTQ,1,8) as DTQ, T.TYPQ, c.DTE, c.DTIM, c.H0015, c.H0030, c.H0045, c.H0100, c.H0115, c.H0130, c.H0145, c.H0200, c.H0215, c.H0230, c.H0245, c.H0300, c.H0315, c.H0330, c.H0345, c.H0400, c.H0415, c.H0430, c.H0445, c.H0500, c.H0515, c.H0530, c.H0545, c.H0600, c.H0615, c.H0630, c.H0645, c.H0700, c.H0715, c.H0730, c.H0745, c.H0800, c.H0815, c.H0830, c.H0845, c.H0900, c.H0915, c.H0930, c.H0945, c.H1000, c.H1015, c.H1030, c.H1045, c.H1100, c.H1115, c.H1130, c.H1145, c.H1200, c.H1215, c.H1230, c.H1245, c.H1300, c.H1315, c.H1330, c.H1345, c.H1400, c.H1415, c.H1430, c.H1445, c.H1500, c.H1515, c.H1530, c.H1545, c.H1600, c.H1615, c.H1630, c.H1645, c.H1700, c.H1715, c.H1730, c.H1745, c.H1800, c.H1815, c.H1830, c.H1845, c.H1900, c.H1915, c.H1930, c.H1945, c.H2000, c.H2015, c.H2030, c.H2045, c.H2100, c.H2115, c.H2130, c.H2145, c.H2200, c.H2215, c.H2230, c.H2245, c.H2300, c.H2315, c.H2330, c.H2345, c.H2400, c.H2415, c.H2430, c.H2445, c.H2500, c.C0015, c.C0030, c.C0045, c.C0100, c.C0115, c.C0130, c.C0145, c.C0200, c.C0215, c.C0230, c.C0245, c.C0300, c.C0315, c.C0330, c.C0345, c.C0400, c.C0415, c.C0430, c.C0445, c.C0500, c.C0515, c.C0530, c.C0545, c.C0600, c.C0615, c.C0630, c.C0645, c.C0700, c.C0715, c.C0730, c.C0745, c.C0800, c.C0815, c.C0830, c.C0845, c.C0900, c.C0915, c.C0930, c.C0945, c.C1000, c.C1015, c.C1030, c.C1045, c.C1100, c.C1115, c.C1130, c.C1145, c.C1200, c.C1215, c.C1230, c.C1245, c.C1300, c.C1315, c.C1330, c.C1345, c.C1400, c.C1415, c.C1430, c.C1445, c.C1500, c.C1515, c.C1530, c.C1545, c.C1600, c.C1615, c.C1630, c.C1645, c.C1700, c.C1715, c.C1730, c.C1745, c.C1800, c.C1815, c.C1830, c.C1845, c.C1900, c.C1915, c.C1930, c.C1945, c.C2000, c.C2015, c.C2030, c.C2045, c.C2100, c.C2115, c.C2130, c.C2145, c.C2200, c.C2215, c.C2230, c.C2245, c.C2300, c.C2315, c.C2330, c.C2345, c.C2400, c.C2415, c.C2430, c.C2445, c.C2500, 
                        c.NCE, c.NCK, MMU.FXC
	                    from #T T
                        inner join M_ILPQT c ON  c.ID = T.ID 
                        inner join MMU ON MMU.IDN = T.IDN AND MMU.KMU = T.KMU AND MMU.DMON <=  T.DTQD and MMU.DMOF >=  T.DTQD
                        inner join MTM ON MTM.IDN = c.IDN AND MTM.KTM = MMU.KTM
                        left join KMTE on KMTE.KTE = MTM.KTE
                        where T.FSTN = @FSTEXP and (MTM.TTM='C' or KMTE.KTE is not null)
                        ) q; 

                        select @ProcessedLoadProfiles = @@ROWCOUNT;

                        insert into M_ILPQTH (DTP, TDEST, DTS, IDN, KSE, KMU, DTQ, TYPQ, DTE, DTIM, RSRC, NCO, NCK, NCE, NCG, AVOL, FSTPV, DTPV,
                                            {string.Join(",", M_ILPQHelper.loadProfileValues)} ) 
                                        select @DTNOW as DTP, M_ILPQT.TDEST, M_ILPQT.DTS, M_ILPQT.IDN, M_ILPQT.KSE, T.KMU, M_ILPQT.DTQ, M_ILPQT.TYPQ, M_ILPQT.DTE,
                                                M_ILPQT.DTIM, M_ILPQT.RSRC, M_ILPQT.NCO, M_ILPQT.NCK, M_ILPQT.NCE, M_ILPQT.NCG, M_ILPQT.AVOL, M_ILPQT.FSTPV, M_ILPQT.DTPV,
                                        {string.Join(",", M_ILPQHelper.loadProfileValues.Select(tt => "M_ILPQT." + tt))} 
                                        from M_ILPQT inner join #T T on M_ILPQT.ID = T.ID

                        delete from M_ILPQT where M_ILPQT.PTAG = @PTAG and M_ILPQT.TDEST = @TDEST;

                        select @ProcessedLoadProfiles;
                    END TRY
                    BEGIN CATCH
                        THROW
                    END CATCH;
                    ");

                qb.AddParam("ZEROHHMM", "0000");
                qb.AddParam("PTAG", marker);
                qb.AddParam("TDEST", MdmReadingDestinationType.MCDM.GetDbValue());
                qb.AddParam("KS", MdmServiceKind.Electric.GetDbValue());
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("FSTEXP", "EXP");
                qb.AddParam("FSTFIN", "NOEXP");

                int exportedRowsCount = qb.ExecuteScalar<int>();
                return exportedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPQ>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int DeleteItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"delete from M_ILPQT where PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPQT>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(long cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                int affectedRowsCount = 0;

                qb.Append($"update M_ILPQT set PTAG = NULL where PTAG <= @PTAG ");
                qb.AddParam("PTAG", cleanupTag);

                affectedRowsCount += qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

    }
}
