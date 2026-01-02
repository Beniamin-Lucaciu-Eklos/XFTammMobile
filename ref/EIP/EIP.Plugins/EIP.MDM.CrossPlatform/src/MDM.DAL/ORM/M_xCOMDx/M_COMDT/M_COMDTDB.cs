using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{
    public static class M_COMDTDB
    {
        public static M_COMDTEx LoadForExtended(M_COMDTKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();
                qb.Append(QueryForExtended());
                qb.AddFilterClause(key, "M_COMDT");

                M_COMDTEx item = qb.Load<M_COMDTEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_COMDT Create(M_COMDT item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                Normalize(item);

                qb = uow.CreateQueryBuilder();

                item.KCOMDT = qb.NewId(x => x.Idn(item.IDN).Sequence("M_COMDT").Size(6));

                qb.Append(
                    @"insert into M_COMDT (IDN, KCOMDT, RSRC, FST, KPL, HESTKT, IDTLT, PRT, DAT, DTC, CSRC, DTE, FSTC, GRA, MOD, PRX, PTX, BRX, BTX, DUR, BMK, UCD, UCS)
                        values (@IDN, @KCOMDT, @RSRC, @FST, @KPL, @HESTKT, @IDTLT, @PRT, @DAT, @DTC, @CSRC, @DTE, @FSTC, @GRA, @MOD, @PRX, @PTX, @BRX, @BTX, @DUR, @BMK, @UCD, @UCS)");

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

        public static int UpdateByCommunicationInfo(string hesTkt, M_COMDT_UPDATE comdtUpdate, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update M_COMDT set FST=@FST, CSRC=@CSRC, DTE=@DTE, DTC=@DTC, FSTC=@FSTC, GRA=@GRA, MOD=@MOD, PRX=@PRX, PTX=@PTX, BRX=@BRX, BTX=@BTX, DUR=@DUR, BMK=@BMK
                            where HESTKT = @HESTKT ");

                qb.AddParams(comdtUpdate);
                qb.AddParam("HESTKT", hesTkt);

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb, comdtUpdate);
                throw;
            }
        }

        public static List<M_COMDTEx> SearchForExtended(TrnModelKeyArrayFilter<M_COMDTKEY> keyMcomdt, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringArrayFilter remoteReadingId, TrnEnumArrayFilter<MdmDeviceCommunicationTestStatus> status, TrnEnumArrayFilter<MdmDeviceCommunicationFailReason> deviceCommunicationInfoFailReason, TrnEnumArrayFilter<MdmDeviceCommunicationTestSource> source, TrnDateTimeFilter date, int maxItems, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(QueryForExtended());

                qb.AddFilterClause(keyMcomdt, "M_COMDT");
                qb.AddFilterClause(keySinfo, "M_COMDT");
                qb.AddFilterClause(remoteReadingId, "M_COMDT.IDTLT");
                qb.AddFilterClause(status, "M_COMDT.FST");
                qb.AddFilterClause(deviceCommunicationInfoFailReason, "M_COMDT.GRA");
                qb.AddFilterClause(source, "M_COMDT.RSRC");
                qb.AddFilterClause(date, StringDateMode.yyyyMMddHHmmss, "M_COMDT.UCD");

                qb.ApplyTopClause(maxItems);

                var items = qb.Search<M_COMDTEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_COMDTEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static string QueryForExtended()
        {
            StringBuilder query = new StringBuilder();

            query.Append($@"select M_COMDT.*, SINFO.DNE1, M_PLG.DPL
                    from M_COMDT 
                    inner join SINFO on SINFO.IDN = M_COMDT.IDN
                    left join M_PLG on M_PLG.KPL = M_COMDT.KPL AND M_PLG.IDN = M_COMDT.IDN
                    where 1=1");

            return query.ToString();
        }

        private static void Normalize(M_COMDT item)
        {
            if (item.UCS.IsNullOrWhiteSpace())
                item.UCS = MdmConstants.MdmOperatorDescription;

            if (item.UCD == DateTime.MinValue)
                item.UCD = DateTime.Now;
        }

        internal static int MarkAsFailedPendingCommunicationTests(uint pendingDaysThreshold, int maxItems, IMdmUnitOfWork unitOfWork)
        {
            string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);
            ITrnQueryBuilder qb = null;

            try
            {
                qb = unitOfWork.CreateQueryBuilder();

                var updateBeforeDate = DateTime.Now.AddDays(-pendingDaysThreshold);

                qb.Append($@"update {queryMaxItems} M_COMDT 
                            set FST=@NEWFST
                            where FST=@OLDFST and UCD < @THRESHOLD ");

                qb.AddParam("NEWFST", MdmDeviceCommunicationTestStatus.Failed);
                qb.AddParam("OLDFST", MdmDeviceCommunicationTestStatus.Pending);
                qb.AddParam("THRESHOLD", updateBeforeDate.ToString("yyyyMMddHHmmss"));

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                unitOfWork.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }
    }
}
