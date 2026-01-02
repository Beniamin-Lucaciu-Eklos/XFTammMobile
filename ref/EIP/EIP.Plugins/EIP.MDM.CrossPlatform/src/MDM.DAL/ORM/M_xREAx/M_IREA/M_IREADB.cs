using Org.BouncyCastle.Crypto.Tls;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx
{
    public static partial class M_IREADB
    {
        private static List<MdmReadingMeasureType> ReadingTypesToExclude = new List<MdmReadingMeasureType>()
            {
                MdmReadingMeasureType.ActiveEn_Wit,
            };

        public static TrnEnumArrayFilter<MdmReadingMeasureType> GetReadingTypeList(MdmServiceKind serviceType)
        {
            var serviceDbValue = serviceType.GetDbValue();
            var serviceItems = serviceDbValue.GetTaggedEntries<MdmReadingMeasureType>();

            var filteredItems = serviceItems.Where(x => !ReadingTypesToExclude.Contains(x));

            var result = new TrnEnumArrayFilter<MdmReadingMeasureType>(filteredItems.ToArray());
            return result;
        }

        public static M_IREA Load(M_IREAKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_IREA>();
                qb.AddFilterClause(key);

                M_IREA item = qb.Load<M_IREA>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }
        public static M_IREA Insert(M_IREA item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"
                    insert into M_IREAP (IDN, KSE, DTCL, TYPL, TLE, TSRC, DTE, FVAL, FVALD, RSRC, VTOT, VR1, VR2, VR3, VR4, VR5, VR6, FSTPV, DTPV, DTIM)
                    values (@IDN, @KSE, @DTCL, @TYPL, @TLE, @TSRC, @DTE, @FVAL, @FVALD, @RSRC, @VTOT, @VR1, @VR2, @VR3, @VR4, @VR5, @VR6, @FSTPV, @DTPV, @DTIM)
                ");

                qb.AddParams(item);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public static List<M_IREAEx> Search(MdmServiceKind service, TrnModelKeyArrayFilter<M_IREAKEY> keyMirea, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringArrayFilter codute, TrnStringFilter dut, TrnStringArrayFilter codmse, TrnStringArrayFilter brand, TrnStringArrayFilter model, TrnStringArrayFilter hesProtocol, TrnEnumArrayFilter<MdmReadingMeasureType> typl, TrnDateTimeFilter dtcl, TrnEnumArrayFilter<MdmReadingType> tle, TrnEnumArrayFilter<MdmExternalDataSource> rsrc, TrnEnumArrayFilter<MdmReadingValidity> fval, 
            TrnEnumArrayFilter<MdmReadingOrigin> tsrc, TrnEnumArrayFilter<MdmSizeClassKind> meterSizeClass, TrnEnumArrayFilter<MdmDeviceStatusKind> deviceStatus, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            List<M_IREAEx> items = new List<M_IREAEx>();

            try
            {
                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildSearchForSql(service, keyMirea, keySinfo, codute, dut, codmse, brand, model, hesProtocol, typl, dtcl, tle, rsrc,fval, tsrc, meterSizeClass, deviceStatus, maxItems, qb);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildSearchForOracle(service, keyMirea, keySinfo, codute, dut, codmse, brand, model, hesProtocol, typl, dtcl, tle, rsrc, fval, tsrc, meterSizeClass, deviceStatus, maxItems, qb);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                items = qb.Search<M_IREAEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IREA>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_IREAEx> SearchForTerranovaReadings(MdmServiceKind service, TrnStringFilter codute, TrnStringFilter codmse, TrnEnumArrayFilter<MdmReadingMeasureType> typl, TrnDateTimeFilter dtcl, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            var items = new List<M_IREAEx>();

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    $@"select M_IREA.*, UTE.CODUTE, UTE.DUT, MMU.CODMSE, SINFO.DNE1
                    from M_IREA   
                    inner join SINFO on SINFO.IDN = M_IREA.IDN                 
                    inner join MMU on MMU.IDN = M_IREA.IDN and MMU.KSE = M_IREA.KSE and substring(M_IREA.DTCL,1,8) between MMU.DMON and MMU.DMOF
                    inner join UTE on UTE.IDN = M_IREA.IDN and UTE.KS = @KS and UTE.KUT = MMU.KUT 
                    where 1=1 ");

                if (dtcl.Mode == TrnFilterMode.Between)
                {
                    qb.AddFilterClause(dtcl, StringDateMode.yyyyMMddHHmm, "M_IREA.DTCL");
                }
                else if (dtcl?.Value.HasValue ?? false)
                {
                    qb.AddLine(" and M_IREA.DTCL between @DTCLFrom  and @DTCLTo ");
                    qb.AddParam("DTCLFrom", dtcl.Value.Value.ToString("yyyyMMdd") + "0000");
                    qb.AddParam("DTCLTo", dtcl.Value.Value.ToString("yyyyMMdd") + "9999");
                }

                qb.AddFilterClause(codute, "UTE.CODUTE");
                qb.AddFilterClause(codmse, "MMU.CODMSE");
                qb.AddFilterClause(typl, "M_IREA.TYPL");

                qb.AddLine("order by UTE.CODUTE, M_IREA.DTCL ");

                qb.AddParam("KS", service.GetDbValue());

                qb.ApplyTopClause(maxItems);

                items = qb.Search<M_IREAEx>();

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IREA>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_IREA Create(M_IREA item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    $@"insert into M_IREA (IDN, KSE, DTCL, TYPL, TLE, DTE, FVAL, FVALD, RSRC, VTOT, VR1, VR2, VR3, VR4, VR5, VR6, TSRC,  FSTPV, DTPV, DTIM) 
                    values (@IDN, @KSE, @DTCL, @TYPL, @TLE, @DTE, @FVAL, @FVALD, @RSRC, @VTOT, @VR1, @VR2, @VR3, @VR4, @VR5, @VR6, @TSRC, @FSTPV, @DTPV, @DTNOW)");

                qb.AddParams(item);
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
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

        public static int BulkCreate(List<M_IREA_INSERT> m_ireas, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var validItems = m_ireas.Where(x => x.Key.IsValid());

                if (validItems.Count() == 0)
                    return 0;

                qb = uow.CreateQueryBuilder();               

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildBulkCreateForSql(validItems, qb);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildBulkCreateForOracle(validItems, qb);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                var createdRowsCount = qb.Execute();
                return createdRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int Create(M_IREA_INSERT item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!item.Key.IsValid())
                    throw new TrnDataInvalidKeyException();

                qb = uow.CreateQueryBuilder();

                string itemValues = $"{item.Key.IDN.GetParamValue()}," +
                    $"{item.Key.KSE.GetParamValue()}, " +
                    $"{item.Key.DTCL.GetParamValue(StringDateMode.yyyyMMddHHmm)}, " +
                    $"{item.Key.TYPL.GetDbValue().GetParamValue()}, " +
                    $"{item.Key.TLE.GetDbValue().GetParamValue()}, " +
                    $"{item.Dte.GetParamValue(StringDateMode.yyyyMMddHHmm)}, " +
                    $"{item.Fval.GetDbValue().GetParamValue()}, " +
                    $"{item.Fvald.GetParamValue()}, " +
                    $"{item.Rsrc.GetDbValue().GetParamValue()}, " +
                    $"{item.Tsrc.GetDbValue().GetParamValue()}, " +                    
                    $"{item.Vtot.GetParamValue()}, " +
                    $"{item.Vr1.GetParamValue()}, " +
                    $"{item.Vr2.GetParamValue()}, " +
                    $"{item.Vr3.GetParamValue()}, " +
                    $"{item.Vr4.GetParamValue()}, " +
                    $"{item.Vr5.GetParamValue()}, " +
                    $"{item.Vr6.GetParamValue()}," +
                    $"{DateTime.Now.GetParamValue(StringDateMode.yyyyMMddHHmm)}"
                    ;

                qb.Append($@"insert into M_IREA (IDN,KSE,DTCL,TYPL,TLE,DTE,FVAL,FVALD,RSRC,TSRC,VTOT,VR1,VR2,VR3,VR4,VR5,VR6,DTIM) values  
                            ({itemValues})");

                var createdRowsCount = qb.Execute();

                return createdRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);

                if (uow.Context.Data.IsUniqueConstraintViolatedException(ex))
                    return 1;
                else
                    throw;

            }
        }

        //public static int UpdateSentAndReturnAffectedRowsCount(string idn, MdmServiceKind serviceType, List<string> codMseItems, DateTime dtcl, bool notImported, ITrnUnitOfWork uow)
        //{
        //    ITrnQueryBuilder qb = null;
        //    try
        //    {
        //        if (serviceType != MdmServiceKind.Gas && serviceType != MdmServiceKind.Electric)
        //            return 0;

        //        qb = uow.CreateQueryBuilder();

        //        if (notImported)
        //            qb.Append("update M_IREA set FEPUSH = NULL");
        //        else
        //            qb.Append("update M_IREA set SENT = 'X'");

        //        //TODO codMseItems.Count Max value validation

        //        qb.AddLine(
        //            @"where M_IREA.IDN = @IDN and M_IREA.KSE in (
        //                select MMU.KSE
        //                from MMU
        //                where MMU.IDN = @IDN and MMU.CODMSE in ('" + string.Join("','", codMseItems) + @"') and substring(MMU.DMOF, 1, 8) = '99999999'
        //                )
        //            and M_IREA.FVAL <> '2' and M_IREA.DTCL = @DTCL and M_IREA.TLE in ('G','C','I') and M_IREA.SENT is null");

        //        if (serviceType == MdmServiceKind.Gas || serviceType == MdmServiceKind.Electric)
        //            qb.AddLine($"and M_IREA.TYPL in {GetReadingTypeList(serviceType)}");

        //        qb.AddParam("IDN", idn);
        //        qb.AddParam("KS", serviceType.GetDbValue());
        //        qb.AddParam("DTCL", dtcl, StringDateMode.yyyyMMddHHmm);

        //        int affectedRowsCount = qb.Execute();
        //        return affectedRowsCount;
        //    }
        //    catch (Exception ex)
        //    {
        //        uow.Logger.WriteDbError<M_IREA>(ex, TrnDataOperation.Update, qb);
        //        throw;
        //    }
        //}

        public static int Delete(M_IREAKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from M_IREA where 1=1").AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }

        public static List<M_IREAPrepaymentBalance> SearchForPrepaymentBalance(TrnStringArrayFilter codmse, TrnStringArrayFilter codute, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            List<M_IREAPrepaymentBalance> result;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select MSE.IDN, MSE.KSE, M_IREA.DTCL, M_IREA.TYPL, M_IREA.TLE, UTE.CODUTE, UTE.DUT, MSE.CODMSE, SINFO.DNE1, ULT.DTCL UDTCL, ULT.VR1 UD1F1, INS.DTCL IDTCL, INS.VR1 ID1F1, RIM.DTCL RDTCL, RIM.VR1 RD1F1
                    from MSE
                    inner join SINFO on SINFO.IDN = MSE.IDN                 
                    inner join MMU on MMU.IDN = MSE.IDN and MMU.KSE = MSE.KSE 
                    inner join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT                     
                    LEFT JOIN M_IREA on MSE.IDN = M_IREA.IDN and MSE.KSE = M_IREA.KSE and substring(M_IREA.DTCL,1,8) between MMU.DMON and MMU.DMOF
                    LEFT JOIN M_IREA ULT ON ULT.IDN = MSE.IDN AND ULT.KSE = MSE.KSE AND ULT.TYPL = 'VTR' AND ULT.TSRC NOT IN ('INS','REM') AND ULT.DTCL = (SELECT MAX(M_IREA.DTCL) FROM M_IREA  WHERE M_IREA.IDN = MSE.IDN AND M_IREA.KSE = MSE.KSE AND M_IREA.TYPL = 'VTR') 
                    LEFT JOIN M_IREA INS ON INS.IDN = MSE.IDN AND INS.KSE = MSE.KSE AND INS.TYPL = 'VTR' AND INS.TLE = 'I' AND INS.TSRC = 'INS' AND INS.DTCL = (SELECT MAX(M_IREA.DTCL) FROM M_IREA  WHERE M_IREA.IDN = MSE.IDN AND M_IREA.KSE = MSE.KSE AND M_IREA.TYPL = 'VTR' AND M_IREA.TLE = 'I' AND M_IREA.TSRC = 'INS') 
                    LEFT JOIN M_IREA RIM ON RIM.IDN = MSE.IDN AND RIM.KSE = MSE.KSE AND RIM.TYPL = 'VTR' AND RIM.TLE = 'I' AND RIM.TSRC = 'REM' AND RIM.DTCL = (SELECT MAX(M_IREA.DTCL) FROM M_IREA  WHERE M_IREA.IDN = MSE.IDN AND M_IREA.KSE = MSE.KSE AND M_IREA.TYPL = 'VTR' AND M_IREA.TLE = 'I' AND M_IREA.TSRC = 'REM') 
                ");
                qb.AddLine("WHERE 1=1 ");

                qb.AddFilterClause(codute, "UTE.CODUTE");
                qb.AddFilterClause(codmse, "MMU.CODMSE");

                result = qb.Search<M_IREAPrepaymentBalance>();

                return result;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IREA>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}