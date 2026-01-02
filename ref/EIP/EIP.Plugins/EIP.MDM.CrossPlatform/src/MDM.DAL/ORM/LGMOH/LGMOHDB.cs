using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.WebApi;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOH
{
    public static class LGMOHDB
    {
        private const string SearchBaseQuery = "select LGMOH.*, LGN.KAUTH from LGMOH inner join LGN on LGMOH.IDH = LGN.IDH and LGMOH.KLGN = LGN.KLGN where 1=1";

        public static LGMOH Load(LGMOHKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(SearchBaseQuery);
                qb.AddFilterEqualClause(key.IDH, "LGMOH.IDH");
                qb.AddFilterEqualClause(key.DTC.ToString("yyyyMMddHHmmss"), "LGMOH.DTC");
                qb.AddFilterEqualClause(key.KLGN, "LGMOH.KLGN");

                LGMOH item = qb.Load<LGMOH>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<LGMOH> Search(string idh, string klgn, TrnEnumArrayFilter<TrnOperationStatus> status, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(SearchBaseQuery);
                qb.AddFilterEqualClause(idh, "LGMOH.IDH");
                qb.AddFilterEqualClause(klgn, "LGMOH.KLGN");
                qb.AddFilterClause(status, "LGMOH.FSL");

                List<LGMOH> items = qb.Search<LGMOH>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<LGMOH>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<LGMOH> Search(string idh, string klgn, TrnModelKeyArrayFilter<LGMOHKEY> key, TrnEnumArrayFilter<TrnOperationKind> kind, TrnDateTimeFilter requestTimestamp,
            TrnStringArrayFilter dataCode, TrnEnumArrayFilter<TrnOperationTarget> target, TrnEnumArrayFilter<TrnOperationStatus> status, TrnTimeSpanFilter elapsed,
            TrnBooleanFilter hasAttachment, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(SearchBaseQuery);

                if (hasAttachment != null)
                {
                    if (hasAttachment.Value != null && hasAttachment.Value.Value == true)
                        qb.AddLine("and LGMOH.NOM is not null");
                    else
                        qb.AddLine("and LGMOH.NOM is null");
                }

                qb.AddFilterClause(key, "LGMOH");

                qb.AddFilterEqualClause(idh, "LGMOH.IDH");
                qb.AddFilterEqualClause(klgn, "LGMOH.KLGN");
                qb.AddFilterClause(kind, "LGMOH.ACCT");
                qb.AddFilterClause(requestTimestamp, StringDateMode.yyyyMMddHHmmss, "LGMOH.DTC");
                qb.AddFilterClause(dataCode, "LGMOH.MODT");
                qb.AddFilterClause(target, "LGMOH.TRGT");
                qb.AddFilterClause(status, "LGMOH.FSL");
                qb.AddFilterClause(elapsed, "LGMOH.ELP");

                List<LGMOH> items = qb.Search<LGMOH>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<LGMOH>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<LGMOH> SearchImportKindItems(TrnOperationStatus status, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"{SearchBaseQuery} and LGMOH.ACTT = '{TrnOperationKind.Import.GetDbValue()}' and LGMOH.FSL = '{status.GetDbValue()}' order by LGMOH.DTC asc");

                qb.ApplyTopClause(maxItems);

                List<LGMOH> items = qb.Search<LGMOH>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<LGMOH>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<LGMOH> SearchImportKindWithProcessingItemsInProgress(int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"{SearchBaseQuery} and LGMOH.ACTT = '{TrnOperationKind.Import.GetDbValue()}' and LGMOH.FSL = '{TrnOperationStatus.Processing.GetDbValue()}' and
                           Exists(select IDH from LGMOHP WHERE LGMOH.IDH = LGMOHP.IDH and LGMOH.KLGN = LGMOHP.KLGN and LGMOH.DTC = LGMOHP.DTC
                           and LGMOHP.FSL = '{MdmMassiveOperationImportDataFileStatusKind.Waiting.GetDbValue()}' and  LGMOHP.ptag is null)
                           order by LGMOH.DTC asc");

                qb.ApplyTopClause(maxItems);

                List<LGMOH> items = qb.Search<LGMOH>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<LGMOH>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static LGMOH Create(LGMOH item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                item.UPD = item.UPD.NormalizeUPD();

                qb.Append(
                    @"insert into LGMOH (IDH, KLGN, DTC, PLG, MODT, IDN, KOP, LNG, KS, ENV, FMT, ACTT, TRGT, EML, FSL, SETTINGS, ENTITIES, FILTERS, NOM, ERC, ERM, ELP, NROW, UPS, UPD) values (@IDH, @KLGN, @DTC, @PLG, @MODT, @IDN, @KOP, @LNG, @KS, @ENV, @FMT, @ACTT, @TRGT, @EML, @FSL, @SETTINGS, @ENTITIES, @FILTERS, @NOM, @ERC, @ERM, @ELP, @NROW, @UPS, @UPD)");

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

        public static LGMOH Update(LGMOHKEY currentKey, LGMOH item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                item.UPD = item.UPD.NormalizeUPD();

                qb = uow.CreateQueryBuilder();

                qb.Append("update LGMOH set PLG=@PLG, MODT=@MODT, IDN=@IDN, KOP=@KOP, LNG=@LNG, KS=@KS, ENV=@ENV, FMT=@FMT, ACTT=@ACTT, TRGT=@TRGT, EML=@EML, FSL=@FSL, SETTINGS=@SETTINGS, FILTERS=@FILTERS, NOM=@NOM, ERC=@ERC, ERM=@ERM, ELP=@ELP, NROW=@NROW, NROWE=@NROWE, UPS=@UPS, UPD=@UPD where IDH=@currentIDH and KLGN=@currentKLGN and DTC=@currentDTC");

                qb.AddParam("currentIDH", currentKey.IDH);
                qb.AddParam("currentKLGN", currentKey.KLGN);
                qb.AddParam("currentDTC", currentKey.DTC, StringDateMode.yyyyMMddHHmmss);

                qb.AddParam("DTC", item.DTC, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("PLG", item.PLG);
                qb.AddParam("MODT", item.MODT);
                qb.AddParam("IDN", item.IDN);
                qb.AddParam("KOP", item.KOP);
                qb.AddParam("LNG", item.LNG.GetDbValue());
                qb.AddParam("KS", item.KS.GetDbValue());

                qb.AddParam("ENV", item.ENV.GetDbValue());

                qb.AddParam("FMT", item.FMT.GetDbValue());
                qb.AddParam("ACTT", item.ACTT.GetDbValue());
                qb.AddParam("TRGT", item.TRGT.GetDbValue());
                qb.AddParam("EML", item.EML);
                qb.AddParam("FSL", item.FSL.GetDbValue());
                qb.AddParam("SETTINGS", item.SETTINGS);
                qb.AddParam("FILTERS", item.FILTERS, DbType.String);
                qb.AddParam("NOM", item.NOM);
                qb.AddParam("ERC", item.ERC);
                qb.AddParam("ERM", item.ERM);
                qb.AddParam("ELP", item.ELP);
                qb.AddParam("NROW", item.NROW);
                qb.AddParam("NROWE", item.NROWE);
                qb.AddParam("UPS", item.UPS);
                qb.AddParam("UPD", DateTime.Now, StringDateMode.yyyyMMddHHmm);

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

        public static int CalculateProcessingInfo(LGMOHKEY currentKey, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"update LGMOH set NROWE= coalesce(NROWECount,0) 
                                        from LGMOH 
                                        left join ( select IDH, KLGN, DTC , count(*) NROWECount from LGMOHP where fsl in ('{MdmMassiveOperationImportDataFileStatusKind.Completed.GetDbValue()}', '{MdmMassiveOperationImportDataFileStatusKind.Error.GetDbValue()}') 
                                            group by IDH, KLGN, DTC 
                                        ) LGMOHP on LGMOH.IDH = LGMOHP.IDH and  LGMOH.KLGN = LGMOHP.KLGN and  LGMOH.DTC = LGMOHP.DTC
                        where  LGMOH.FSL = '{TrnOperationStatus.Processing.GetDbValue()}' and LGMOH.IDH = @IDH and LGMOH.KLGN = @KLGN  and LGMOH.DTC = @DTC");

                qb.AddParam("IDH", currentKey.IDH);
                qb.AddParam("KLGN", currentKey.KLGN);
                qb.AddParam("DTC", currentKey.DTC, StringDateMode.yyyyMMddHHmmss);

                return qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int ChangeStatus(LGMOHKEY id, TrnOperationStatus currentStatus, TrnOperationStatus newStatus, string message, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                string msg = ORMHelper.NormalizeValue(message, 1000);
                string ups = string.Empty.NormalizeUPS();

                qb.Append($@" 
                    update LGMOH set LGMOH.FSL='{newStatus.GetDbValue()}', ERM = @ERM, UPD = @UPD, UPS = @UPS
                    from LGMOH 
                    where LGMOH.FSL='{currentStatus.GetDbValue()}' 
                ");
                qb.AddFilterClause(id);
                qb.AddParam("ERM", msg);
                qb.AddParam("UPD", DateTime.Now, StringDateMode.yyyyMMddHHmm);
                qb.AddParam("UPS", ups);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<LGMOH>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        //TODO: [CR] scheduler?
        public static int UpdateAbortingPendingItemsOlderThan(int hour, string idh, string klgn, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                string ups = string.Empty.NormalizeUPS();

                qb.Append(
                    @"update LGMOH SET FSL ='E', ERC='09', ERM = 'interrupted thread', UPD = @UPD, UPS = @UPS
                    where IDH = @IDH AND KLGN = @KLGN AND DTC <= @DTC  AND  FSL IN ('A', 'L')");

                qb.AddParam("DTC", DateTime.Now.AddHours(hour * -1), StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("IDH", idh);
                qb.AddParam("KLGN", klgn);
                qb.AddParam("UPD", DateTime.Now, StringDateMode.yyyyMMddHHmm);
                qb.AddParam("UPS", ups);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int Delete(LGMOHKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from LGMOH where 1=1").AddFilterClause(key);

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