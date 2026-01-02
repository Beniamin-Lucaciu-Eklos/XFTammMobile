using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFO
{
    public static partial class M_WFODB
    {
        public const string OrderByConditionForProcessing = "order by M_WFO.DTEXW ASC, M_WFO.DTC ASC";

        public static M_WFO_M_CMD_Ex LoadForExtended(M_WFOKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                List<M_WFO_M_CMD_Ex> mwfoExItems = SearchForExtended(new TrnModelKeyArrayFilter<M_WFOKEY>(key, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);

                if (mwfoExItems == null || mwfoExItems.Count == 0)
                    return null;

                return mwfoExItems.First();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        private static void AppendOperatorQuery(List<OPEKEY> keys, string kopColumnName, ITrnQueryBuilder qb)
        {
            List<string> coupleItemsQuery = new List<string>();

            keys.Each(x =>
            {
                string coupleQuery = $"(M_WFO.IDN={x.IDN.GetParamValue()} and M_WFO.{kopColumnName} ={x.KOP.GetParamValue()})";
                coupleItemsQuery.Add(coupleQuery);
            });

            string requestOperatorCondition = coupleItemsQuery.SafeJoin(" or ");
            qb.Append($" and ( {requestOperatorCondition} )");
        }

        public static List<M_WFOEx> Search(TrnModelKeyArrayFilter<M_WFOKEY> key, TrnEnumArrayFilter<MdmInternalWorkOrderCode> code, TrnStringArrayFilter supplyPointCode, TrnStringArrayFilter deviceSerialNumber, TrnEnumFilter<MdmServiceKind> service, TrnModelKeyArrayFilter<OPEKEY> requestOperatorKey, TrnModelKeyArrayFilter<OPEKEY> assignedOperatorKey, TrnEnumArrayFilter<MdmWorkForceOrderStatus> overallStatus, TrnEnumArrayFilter<MdmWorkForceOrderPhaseResult> executionStatus, TrnEnumArrayFilter<MdmWorkForceOrderPhaseResult> hesCommunicationStatus, TrnDateTimeFilter creationDate, TrnDateTimeFilter assignmentDate, TrnDateTimeFilter downloadDate, TrnDateTimeFilter executionOutcomeReceivedDate, TrnDateTimeFilter executionDate, TrnDateTimeFilter hesCommunicationSentDate, TrnDateTimeFilter hesCommunicationOutcomeDate, TrnDateTimeFilter endDate, TrnStringFilter processingMarker, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter externalId, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearch());

                qb.AddFilterClause(key, "M_WFO");
                qb.AddFilterClause(code, "M_WFO.ACTC");
                qb.AddFilterClause(supplyPointCode, "M_WFO.CODUTE");
                qb.AddFilterClause(deviceSerialNumber, "M_WFO.CODMSE");
                qb.AddFilterClause(service, "M_WFO.KS");
                qb.AddFilterClause(overallStatus, "M_WFO.FST");
                qb.AddFilterClause(executionStatus, "M_WFO.FSTW");
                qb.AddFilterClause(hesCommunicationStatus, "M_WFO.FSTH");
                qb.AddFilterClause(creationDate, StringDateMode.yyyyMMddHHmmss, "M_WFO.DTC");
                qb.AddFilterClause(assignmentDate, StringDateMode.yyyyMMddHHmmss, "M_WFO.DTA");
                qb.AddFilterClause(downloadDate, StringDateMode.yyyyMMddHHmmss, "M_WFO.DTD");
                qb.AddFilterClause(executionOutcomeReceivedDate, StringDateMode.yyyyMMddHHmmss, "M_WFO.DTORW");
                qb.AddFilterClause(executionDate, StringDateMode.yyyyMMddHHmmss, "M_WFO.DTEXW");
                qb.AddFilterClause(hesCommunicationSentDate, StringDateMode.yyyyMMddHHmmss, "M_WFO.DTRSH");
                qb.AddFilterClause(hesCommunicationOutcomeDate, StringDateMode.yyyyMMddHHmmss, "M_WFO.DTORH");
                qb.AddFilterClause(endDate, StringDateMode.yyyyMMddHHmmss, "M_WFO.DTF");
                qb.AddFilterClause(processingMarker, "M_WFO.PTAG");
                qb.AddFilterClause(externalId, "M_WFO.EXTID");

                if (requestOperatorKey.IsApplicable())
                {
                    AppendOperatorQuery(requestOperatorKey.Value, "KOPR", qb);
                }

                if (assignedOperatorKey.IsApplicable())
                {
                    AppendOperatorQuery(assignedOperatorKey.Value, "KOPW", qb);
                }

                if (!key.IsApplicable())
                    qb.AddFilterClause(keySinfo, "M_WFO");

                qb.ApplyTopClause(maxItems);

                List<M_WFOEx> items = qb.Search<M_WFOEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_WFOEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_WFO_M_CMD_Ex> SearchForExtended(TrnModelKeyArrayFilter<M_WFOKEY> key, TrnEnumArrayFilter<MdmInternalWorkOrderCode> code, TrnStringArrayFilter supplyPointCode, TrnStringArrayFilter deviceSerialNumber, TrnEnumFilter<MdmServiceKind> service, TrnModelKeyArrayFilter<OPEKEY> requestOperatorKey, TrnModelKeyArrayFilter<OPEKEY> assignedOperatorKey, TrnEnumArrayFilter<MdmWorkForceOrderStatus> overallStatus, TrnEnumArrayFilter<MdmWorkForceOrderPhaseResult> executionStatus, TrnEnumArrayFilter<MdmWorkForceOrderPhaseResult> hesCommunicationStatus, TrnDateTimeFilter creationDate, TrnDateTimeFilter assignmentDate, TrnDateTimeFilter downloadDate, TrnDateTimeFilter executionOutcomeReceivedDate, TrnDateTimeFilter executionDate, TrnDateTimeFilter hesCommunicationSentDate, TrnDateTimeFilter hesCommunicationOutcomeDate, TrnDateTimeFilter endDate, TrnStringFilter processingMarker, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter externalId, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearchForExtended());

                qb.AddFilterClause(key, "M_WFO");
                qb.AddFilterClause(code, "M_WFO.ACTC");
                qb.AddFilterClause(supplyPointCode, "M_WFO.CODUTE");
                qb.AddFilterClause(deviceSerialNumber, "M_WFO.CODMSE");
                qb.AddFilterClause(service, "M_WFO.KS");
                qb.AddFilterClause(overallStatus, "M_WFO.FST");
                qb.AddFilterClause(executionStatus, "M_WFO.FSTW");
                qb.AddFilterClause(hesCommunicationStatus, "M_WFO.FSTH");
                qb.AddFilterClause(creationDate, StringDateMode.yyyyMMddHHmmss, "M_WFO.DTC");
                qb.AddFilterClause(assignmentDate, StringDateMode.yyyyMMddHHmmss, "M_WFO.DTA");
                qb.AddFilterClause(downloadDate, StringDateMode.yyyyMMddHHmmss, "M_WFO.DTD");
                qb.AddFilterClause(executionOutcomeReceivedDate, StringDateMode.yyyyMMddHHmmss, "M_WFO.DTORW");
                qb.AddFilterClause(executionDate, StringDateMode.yyyyMMddHHmmss, "M_WFO.DTEXW");
                qb.AddFilterClause(hesCommunicationSentDate, StringDateMode.yyyyMMddHHmmss, "M_WFO.DTRSH");
                qb.AddFilterClause(hesCommunicationOutcomeDate, StringDateMode.yyyyMMddHHmmss, "M_WFO.DTORH");
                qb.AddFilterClause(endDate, StringDateMode.yyyyMMddHHmmss, "M_WFO.DTF");
                qb.AddFilterClause(processingMarker, "M_WFO.PTAG");
                qb.AddFilterClause(externalId, "M_WFO.EXTID");

                if (requestOperatorKey.IsApplicable())
                {
                    AppendOperatorQuery(requestOperatorKey.Value, "KOPR", qb);
                }

                if (assignedOperatorKey.IsApplicable())
                {
                    AppendOperatorQuery(assignedOperatorKey.Value, "KOPW", qb);
                }

                if (!key.IsApplicable())
                    qb.AddFilterClause(keySinfo, "M_WFO");

                qb.ApplyTopClause(maxItems);

                List<M_WFO_M_CMD_Ex> items = qb.Search<M_WFO_M_CMD_Ex>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_WFO_M_CMD_Ex>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static string QueryLoadSearchForExtended()
        {
            string query = $@" select M_WFO.*, ROPE.USN R_OPE_USN, ROPE.DOP R_OPE_DOP, WOPE.USN W_OPE_USN, WOPE.DOP W_OPE_DOP,
                        M_CMD.KCMD H_CMD_KCMD, M_CMD.DKEY H_CMD_DKEY, M_CMD.FST H_CMD_FST, M_CMD.FSTD H_CMD_FSTD, M_CMD.DTRS H_CMD_DTRS, M_CMD.DTEX H_CMD_DTEX, M_CMD.DATRS H_CMD_DATRS, M_CMD.DATAR H_CMD_DATAR, M_CMD.DTOR H_CMD_DTOR, M_CMD.DATOR H_CMD_DATOR, M_CMD.DTR H_CMD_DTR, M_CMD.HESTKT H_CMD_HESTKT, M_CMD.HESTKTGRP H_CMD_HESTKTGRP, M_CMD.DTR H_CMD_DTR  
                        from M_WFO
                        left join OPE ROPE on ROPE.IDN=M_WFO.IDN and ROPE.KOP=M_WFO.KOPR
                        left join OPE WOPE on WOPE.IDN=M_WFO.IDN and WOPE.KOP=M_WFO.KOPW
                        left join M_CMD on M_CMD.IDN=M_WFO.IDN and M_CMD.KCMD=M_WFO.KWFO and M_CMD.TSRC={MdmCommandSource.WorkForceOrder.GetDbValue().GetParamValue()}
		                where 1=1";

            return query;
        }

        private static string QueryLoadSearch()
        {
            string query = $@" select M_WFO.*, ROPE.USN R_OPE_USN, ROPE.DOP R_OPE_DOP, WOPE.USN W_OPE_USN, WOPE.DOP W_OPE_DOP 
                        from M_WFO
                        left join OPE ROPE on ROPE.IDN=M_WFO.IDN and ROPE.KOP=M_WFO.KOPR
                        left join OPE WOPE on WOPE.IDN=M_WFO.IDN and WOPE.KOP=M_WFO.KOPW
		                where 1=1";

            return query;
        }

        public static List<M_WFO> Mark(string marker, TrnEnumArrayFilter<MdmWorkForceOrderStatus> status, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        return MarkForSql(marker, status, maxItems, qb);
                    case TrnDatabaseKind.Oracle:
                        return MarkForOracle(marker, status, maxItems, qb);
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int Unmark(List<string> markers, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_WFO set PTAG = NULL where PTAG in ('{string.Join("','", markers)}') ");

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(string cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_WFO set PTAG = NULL where PTAG <= {cleanupTag.GetParamValue()} ");

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static M_WFO Update(M_WFO item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                Normalize(item);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_WFO set EXTID=@EXTID, EXTIDL=@EXTIDL, ACTC=@ACTC, FWOC=@FWOC, CODUTE=@CODUTE, CODMSE=@CODMSE, KS=@KS, KOPR=@KOPR, KOPW=@KOPW, DEVICEID=@DEVICEID, FST=@FST, FSTD=@FSTD, FSTW=@FSTW, FSTWD=@FSTWD, FSTH=@FSTH, DTC=@DTC, DTE=@DTE, DTA=@DTA, DTD=@DTD, DTORW=@DTORW, DTEXW=@DTEXW, DTRSH=@DTRSH, DTORH=@DTORH, DTF=@DTF, DAT=@DAT, NTER=@NTER, NTEW=@NTEW, PTAG=@PTAG, UPS=@UPS, UPD=@UPD where IDN = {item.IDN.GetParamValue()} and KWFO = {item.KWFO.GetParamValue()} ");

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

        public static M_WFO Create(M_WFO item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                NormalizeForCreate(item, uow);

                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_WFO (IDN, KWFO, EXTID, EXTIDL, ACTC, FWOC, CODUTE, CODMSE, KS, KOPR, KOPW, DEVICEID, FST, FSTD, FSTW, FSTWD, FSTH, DTC, DTE, DTA, DTD, DTORW, DTEXW, DTRSH, DTORH, DTF, DAT, NTER, NTEW, PTAG, UPS, UPD) 
                    values (@IDN, @KWFO, @EXTID, @EXTIDL, @ACTC, @FWOC, @CODUTE, @CODMSE, @KS, @KOPR, @KOPW, @DEVICEID, @FST, @FSTD, @FSTW, @FSTWD, @FSTH, @DTC, @DTE, @DTA, @DTD, @DTORW, @DTEXW, @DTRSH, @DTORH, @DTF, @DAT, @NTER, @NTEW, @PTAG, @UPS, @UPD)");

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

        public static int Delete(M_WFOKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();
                qb.Append("delete from M_WFO where IDN = @IDN and KWFO = @KWFO ");
                qb.AddParams(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }

        private static void NormalizeForCreate(M_WFO item, ITrnUnitOfWork uow)
        {
            if (item.KWFO.IsNullOrEmpty())
            {
                var key = BuildNewKey(item.IDN, uow);
                item.KWFO = key.KWFO;
            }

            Normalize(item);
        }

        private static void Normalize(M_WFO item)
        {
            item.FSTD = NormalizeStatusDetailValue(item.FSTD);

            item.FSTWD = NormalizeStatusDetailValue(item.FSTWD);

            item.UPS = NormalizeUpsValue(item.UPS);

            item.UPD = NormalizeUpdValue(item.UPD);

            item.NTER = NormalizeNoteValue(item.NTER);

            item.NTEW = NormalizeNoteValue(item.NTEW);
        }

        private static string NormalizeStatusDetailValue(string fstd)
        {
            if (!fstd.IsNullOrWhiteSpace() && fstd.Length > 255)
                fstd = fstd.Substring(0, 252) + "...";

            return fstd;
        }

        private static string NormalizeNoteValue(string note)
        {
            if (!note.IsNullOrWhiteSpace() && note.Length > 255)
                note = note.Substring(0, 252) + "...";

            return note;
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

        public static M_WFOKEY BuildNewKey(string idn, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                string kwfo = qb.NewId(x => x.Idn(idn).Sequence("M_WFO").Size(6));

                return new M_WFOKEY
                {
                    IDN = idn,
                    KWFO = kwfo,
                };
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, idn);
                throw;
            }
        }

        public static int UpdateStatusInfo(M_WFOKEY key, MdmWorkForceOrderStatus fst, string fstd, MdmWorkForceOrderPhaseResult? fstw, MdmWorkForceOrderPhaseResult? fsth, DateTime? dtd, DateTime? dtorw, DateTime? dtf, DateTime upd, string ntew, string ups, DateTime? dtrsh, DateTime? dtorh, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                fstd = NormalizeStatusDetailValue(fstd);

                ups = NormalizeUpsValue(ups);

                ntew = NormalizeNoteValue(ntew);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_WFO set FST = @FST, FSTD = @FSTD, FSTW = @FSTW, FSTH = @FSTH, DTD= {dtd.GetParamValue(StringDateMode.yyyyMMddHHmmss)}, DTORW= {dtorw.GetParamValue(StringDateMode.yyyyMMddHHmmss)}, DTF= {dtf.GetParamValue(StringDateMode.yyyyMMddHHmmss)}, NTEW = @NTEW, UPS = @UPS, UPD = @UPD, DTRSH= {dtrsh.GetParamValue(StringDateMode.yyyyMMddHHmmss)}, DTORH= {dtorh.GetParamValue(StringDateMode.yyyyMMddHHmmss)} where IDN = {key.IDN.GetParamValue()} and KWFO = {key.KWFO.GetParamValue()}");

                qb.AddParam("FST", fst);
                qb.AddParam("FSTD", fstd);
                qb.AddParam("FSTW", fstw);
                qb.AddParam("FSTH", fsth);
                qb.AddParam("NTEW", ntew);
                qb.AddParam("UPS", ups);
                qb.AddParam("UPD", upd.GetDbValue(StringDateMode.yyyyMMddHHmmss));


                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int UpdateDat(M_WFOKEY key, string dat, DateTime upd, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_WFO set DAT = @DAT, UPD = @UPD where IDN = {key.IDN.GetParamValue()} and KWFO = {key.KWFO.GetParamValue()}");

                qb.AddParam("DAT", dat);
                qb.AddParam("UPD", upd.GetDbValue(StringDateMode.yyyyMMddHHmmss));

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }
    }
}
