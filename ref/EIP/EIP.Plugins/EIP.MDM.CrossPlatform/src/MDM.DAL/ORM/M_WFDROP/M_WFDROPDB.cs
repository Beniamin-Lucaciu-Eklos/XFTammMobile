using DBEnum;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFDRCAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFDRO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFDROP
{
    public static class M_WFDROPDB
    {
        public const int BulkUpdateForDownloadMaxItems = 100;
        public const int BulkUpdateForFinalizeMaxItems = 10;


        public static M_WFDROP Create(M_WFDROP item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (item.KWFDRO.IsNullOrEmpty())
                {
                    qb = uow.CreateQueryBuilder();

                    item.KWFDRO = qb.NewId(x => x.Idn(item.IDN).Sequence("WFDROP").Size(6));
                }

                item.UPS = NormalizeUpsValue(item.UPS);
                item.UCD = DateTime.Now;
                item.UPD = NormalizeUpdValue(item.UPD);

                qb = uow.CreateQueryBuilder();

                qb.Append(@"insert into M_WFDROP (IDN, KWFDRO, KWFDR, CODMSE, CODUTE, FST, DAT, UCD, UPS, UPD) values (@IDN, @KWFDRO, @KWFDR, @CODMSE, @CODUTE, @FST, @DAT, @UCD, @UPS, @UPD)");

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

        public static int Delete(M_WFDRCAMKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from M_WFDROP where 1=1").AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }

        public static List<M_WFDROP> WorkForceDataReadingOrderReadyToDownload(M_WFDRCAMKEY drkey, OPE.OPEKEY opeKey, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    select M_WFDROP.*, M_WFDRCAM.DAT
                    from M_WFDROP inner join M_WFDRCAM on M_WFDROP.IDN = M_WFDRCAM.IDN and M_WFDROP.KWFDR = M_WFDRCAM.KWFDR
                    where M_WFDROP.KWFDR = @KWFDR and M_WFDROP.IDN = @IDN and M_WFDROP.FST = @FSTDROP
                          and M_WFDRCAM.KOPW = @KOP and M_WFDRCAM.FST in (@FSTCAMA, @FSTCAMD)
                ");
                qb.AddParam("IDN", drkey.IDN);
                qb.AddParam("KOP", opeKey.KOP);
                qb.AddParam("KWFDR", drkey.KWFDR);
                qb.AddParam("FSTDROP", MdmWorkForceDataReadingOrderStatusProcessing.New.GetDBValue());
                qb.AddParam("FSTCAMA", MdmMassiveWorkForceDataReadingOrderStatus.Assigned.GetDBValue());
                qb.AddParam("FSTCAMD", MdmMassiveWorkForceDataReadingOrderStatus.DownloadingOnHandheld.GetDBValue());
                qb.ApplyTopClause(maxItems);

                return qb.Search<M_WFDROP>();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_WFDROP>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UpdateStatusWorkForceDataReadingOrderToDownloaded(List<M_WFDROKEY> items, string ups, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            
            try
            {
                qb = uow.CreateQueryBuilder();
                string queryHeader = @$"update M_WFDROP_TO_UPDATE set
                        M_WFDROP_TO_UPDATE.FST = M_WFDROP_ITEMS.FST,
                        M_WFDROP_TO_UPDATE.UPD = M_WFDROP_ITEMS.UPD,
                        M_WFDROP_TO_UPDATE.DTD = M_WFDROP_ITEMS.DTD,
                        M_WFDROP_TO_UPDATE.UPS = M_WFDROP_ITEMS.UPS
                    from M_WFDROP as M_WFDROP_TO_UPDATE
                    inner join (";
                qb.Append(queryHeader);
                for (int i = 0; i < items.Count; i++)
                {
                    var item = items[i];

                    string querySelect = $@"SELECT @UPD as DTD, @FSTD as FST, @UPS as UPS, @UPD as UPD,  @KWFDRO{i} as KWFDRO, @IDN{i} as IDN";

                    qb.Append(querySelect);

                    qb.AddParam($"KWFDRO{i}", item.KWFDRO);
                    qb.AddParam($"IDN{i}", item.IDN);

                    if (i < items.Count - 1)
                        qb.Append(" union all ");
                }

                string queryFooter = $@") as M_WFDROP_ITEMS
                    on M_WFDROP_TO_UPDATE.IDN = M_WFDROP_ITEMS.IDN and M_WFDROP_TO_UPDATE.KWFDRO = M_WFDROP_ITEMS.KWFDRO
                    where M_WFDROP_TO_UPDATE.FST in ('{MdmWorkForceDataReadingOrderStatusProcessing.New.GetDBValue()}')";
                qb.Append(queryFooter);

                qb.AddParam("FSTD", MdmWorkForceDataReadingOrderStatusProcessing.DownloadedOnHandheld.GetDBValue());
                qb.AddParam("UPD", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("UPS", ups);

                return qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_WFDROP>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UpdateWorkForceDataReadingOrder_Finalize(List<M_WFDROP_Finalize> items, string ups, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            
            try
            {
                qb = uow.CreateQueryBuilder();
                string queryHeader = @$"update M_WFDROP_TO_UPDATE set
                        M_WFDROP_TO_UPDATE.FST = M_WFDROP_ITEMS.FST,
                        M_WFDROP_TO_UPDATE.DTO = M_WFDROP_ITEMS.DTO,
                        M_WFDROP_TO_UPDATE.TLE = M_WFDROP_ITEMS.TLE,
                        M_WFDROP_TO_UPDATE.TYPL = M_WFDROP_ITEMS.TYPL,
                        M_WFDROP_TO_UPDATE.TSRC = M_WFDROP_ITEMS.TSRC,
                        M_WFDROP_TO_UPDATE.VTOT = M_WFDROP_ITEMS.VTOT,
                        M_WFDROP_TO_UPDATE.DTCL = M_WFDROP_ITEMS.DTCL,
                        M_WFDROP_TO_UPDATE.DATOR = M_WFDROP_ITEMS.DATOR,
                        M_WFDROP_TO_UPDATE.UPS = M_WFDROP_ITEMS.UPS,
                        M_WFDROP_TO_UPDATE.UPD = M_WFDROP_ITEMS.UPD
                    from M_WFDROP as M_WFDROP_TO_UPDATE
                    inner join (";
                qb.Append(queryHeader);
                for (int i = 0; i < items.Count; i++)
                {
                    var item = items[i];

                    string querySelect = $@"SELECT @UPD as DTO, @FSTD as FST, @UPS as UPS, @UPD as UPD,
                                @KWFDRO{i} as KWFDRO, @IDN{i} as IDN, @TLE{i} as TLE, @TSRC{i} as TSRC, @TYPL{i} as TYPL, @VTOT{i} as VTOT, @DTCL{i} as DTCL, @DATOR{i} as DATOR";

                    qb.Append(querySelect);

                    qb.AddParam($"KWFDRO{i}", item.KWFDRO);
                    qb.AddParam($"IDN{i}", item.IDN);
                    qb.AddParam($"TLE{i}", item.TLE.GetDbValue());
                    qb.AddParam($"TYPL{i}", item.TYPL.GetDbValue());
                    qb.AddParam($"TSRC{i}", item.TSRC.GetDbValue());
                    qb.AddParam($"VTOT{i}", item.VTOT);
                    qb.AddParam($"DTCL{i}", item.DTCL?.ToString("yyyyMMddHHmm"));
                    qb.AddParam($"DATOR{i}", item.DATOR);
                    
                    if (i < items.Count - 1)
                        qb.Append(" union all ");
                }

                string queryFooter = $@") as M_WFDROP_ITEMS
                    on M_WFDROP_TO_UPDATE.IDN = M_WFDROP_ITEMS.IDN and M_WFDROP_TO_UPDATE.KWFDRO = M_WFDROP_ITEMS.KWFDRO
                    where M_WFDROP_TO_UPDATE.FST in ('{MdmWorkForceDataReadingOrderStatusProcessing.DownloadedOnHandheld.GetDBValue()}')";
                qb.Append(queryFooter);

                qb.AddParam("FSTD", MdmWorkForceDataReadingOrderStatusProcessing.OutcomeReceived.GetDBValue());
                qb.AddParam("UPD", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("UPS", ups);

                return qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_WFDROP>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MarkOutcomeReceivedItems(long marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    update {queryMaxItems} M_WFDROP set PTAG = @PTAG
                    from M_WFDROP
                    where PTAG is null and FST = @FST
                ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("FST", MdmWorkForceDataReadingOrderStatusProcessing.OutcomeReceived.GetDBValue());

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_WFDROP>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int ProcessOutcomeReceivedItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    update H set FST = case when P.DATOR is null
                                            then @FSTK
                                            else
                                               case when P.VTOT is null or P.DTCL is null or P.TYPL is null or P.TLE is null
                                               then @FSTP
                                               else @FSTO
                                               end
                                            end,
                                DTCL = P.DTCL, TYPL = P.TYPL, TLE = P.TLE, TSRC = P.TSRC, VTOT = P.VTOT, DTD = P.DTD,
                                DTO = P.DTO, DTP = @Now, DATOR = P.DATOR, UPS = @UPS, UPD = @Now
                    from M_WFDROP P inner join M_WFDRO H on P.IDN = H.IDN and P.KWFDRO = H.KWFDRO
                    where P.PTAG = @PTAG
                ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("Now", DateTime.Now, StringDateMode.yyyyMMddHHmmss);

                qb.AddParam("FSTO", MdmWorkForceDataReadingOrderStatus.Completed.GetDBValue());
                qb.AddParam("FSTK", MdmWorkForceDataReadingOrderStatus.Failed.GetDBValue());
                qb.AddParam("FSTP", MdmWorkForceDataReadingOrderStatus.Partial.GetDBValue());
                qb.AddParam("UPS", MdmConstants.MdmOperatorDescription);



                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_WFDROP>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MarkForFailedItems(long marker, M_WFDRCAMKEY key, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    update {queryMaxItems} M_WFDROP set PTAG = @PTAG
                    from M_WFDROP
                    where PTAG is null and FST in (@FSTPN, @FSTPD) and IDN = @IDN and KWFDR = @KWFDR
                ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("FSTPN", MdmWorkForceDataReadingOrderStatusProcessing.New.GetDBValue());
                qb.AddParam("FSTPD", MdmWorkForceDataReadingOrderStatusProcessing.DownloadedOnHandheld.GetDBValue());
                qb.AddParam("IDN", key.IDN);
                qb.AddParam("KWFDR", key.KWFDR);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_WFDROP>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int ProcessForFailedItems(long marker,  ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update H set FST = @FSTK, DTP = @Now, DATOR = P.DATOR, UPS = @UPS, UPD = @Now, DTD = P.DTD, DTO = P.DTO,
                        DTCL = P.DTCL, TYPL = P.TYPL, TLE = P.TLE, TSRC = P.TSRC, VTOT = P.VTOT
                    from M_WFDROP P inner join M_WFDRO H on P.IDN = H.IDN and P.KWFDRO = H.KWFDRO
                    where P.PTAG = @PTAG
                ");
               
                qb.AddParam("Now", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("PTAG", marker);
                qb.AddParam("FSTK", MdmWorkForceDataReadingOrderStatus.Failed.GetDBValue());
                qb.AddParam("UPS", MdmConstants.MdmOperatorDescription);
                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_WFDROP>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int DeleteMarkedItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    delete from M_WFDROP
                    where PTAG = @PTAG
                ");
                qb.AddParam("PTAG", marker);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_WFDROP>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(long cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_WFDROP set PTAG = NULL where  PTAG <= @PTAG ");
                qb.AddParam("PTAG", cleanupTag);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_WFDROP> GetMarkedOutcomeWorkForceDataReadingOrder(long marker, string idn, MdmServiceKind serviceKind, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"
                    select M_WFDROP.*
                    from M_WFDROP
                    inner join M_WFDRO on M_WFDRO.IDN = M_WFDROP.IDN and M_WFDRO.KWFDRO = M_WFDROP.KWFDRO
                    inner join M_WFDRCAM on M_WFDRCAM.IDN = M_WFDRO.IDN and M_WFDRCAM.KWFDR = M_WFDRO.KWFDR
                    where M_WFDROP.PTAG = @PTAG
                        and M_WFDROP.IDN = @IDN
                        and M_WFDRO.FST = @FSTO
                        and M_WFDRCAM.KS = @KS
                ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("IDN", idn);
                qb.AddParam("FSTO", MdmWorkForceDataReadingOrderStatus.Completed.GetDBValue());
                qb.AddParam("KS", serviceKind);

                return qb.Search<M_WFDROP>();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_WFDROP>(ex, TrnDataOperation.Select, qb);
                throw;
            }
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

    }
}