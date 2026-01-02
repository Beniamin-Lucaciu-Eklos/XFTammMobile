using DBEnum;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOH;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOHP
{
    public static class LGMOHPDB
    {
        public static LGMOHP Load(LGMOHPKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<LGMOHP>();
                qb.AddFilterClause(key);

                LGMOHP item = qb.Load<LGMOHP>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<LGMOHP> SearchByMassiveOperation(LGMOHKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<LGMOHP>();
                qb.AddFilterClause(key);


                return qb.Search<LGMOHP>();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<LGMOHP> Mark(LGMOHKEY massiveOpe, MdmMassiveOperationImportDataFileStatusKind status, long marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update {queryMaxItems} LGMOHP set LGMOHP.PTAG = {marker}
                    from LGMOHP 
                    where IDH= '{massiveOpe.IDH}' and KLGN= '{massiveOpe.KLGN}' and DTC= '{massiveOpe.DTC:yyyyMMddHHmmss}' and LGMOHP.PTAG is null and FSL= '{status.GetDbValue()}'
                ");
                int affectedRowsCount = qb.Execute();
                //return affectedRowsCount;
                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    select *
                    from LGMOHP 
                    where LGMOHP.PTAG = {marker} and FSL= '{status.GetDbValue()}'
                ");
                return qb.Search<LGMOHP>();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<LGMOHP>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int ChangeStatusByMarker(long marker, MdmMassiveOperationImportDataFileStatusKind currentStatus, MdmMassiveOperationImportDataFileStatusKind newStatus, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                string ups = string.Empty.NormalizeUPS();

                qb.Append($@" 
                    update LGMOHP set LGMOHP.PTAG = null, LGMOHP.FSL='{newStatus.GetDbValue()}', UPD = @UPD, UPS = @UPS
                    from LGMOHP 
                    where LGMOHP.PTAG = {marker} and FSL= '{currentStatus.GetDbValue()}'
                ");
                qb.AddParam("UPD", DateTime.Now, StringDateMode.yyyyMMddHHmm);
                qb.AddParam("UPS", ups);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<LGMOHP>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int ChangeStatusInfo(LGMOHPKEY id, MdmMassiveOperationImportDataFileStatusKind newStatus, string errorMessage, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                errorMessage = ORMHelper.NormalizeValue(errorMessage, 1000);
                string ups = string.Empty.NormalizeUPS();

                qb.Append($@" 
                    update LGMOHP set LGMOHP.PTAG = null, LGMOHP.FSL='{newStatus.GetDbValue()}', ERM = @ERM, UPD = @UPD, UPS = @UPS
                    from LGMOHP 
                    where 1 = 1 
                ");
                qb.AddFilterClause(id);
                qb.AddParam("ERM", errorMessage);
                qb.AddParam("UPD", DateTime.Now, StringDateMode.yyyyMMddHHmm);
                qb.AddParam("UPS", ups);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<LGMOHP>(ex, TrnDataOperation.Undefined, qb);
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

                string ups = string.Empty.NormalizeUPS();

                qb.Append($"update LGMOHP set PTAG = NULL, UPD = @UPD, UPS = @UPS where FSL = '{MdmMassiveOperationImportDataFileStatusKind.Waiting.GetDBValue()}' and LGMOHP.PTAG <= {cleanupTag}; ");
                qb.AddParam("UPD", DateTime.Now, StringDateMode.yyyyMMddHHmm);
                qb.AddParam("UPS", ups);

                affectedRowsCount += qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static LGMOHP Create(LGMOHP item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                item.UPD = item.UPD.NormalizeUPD();
                item.UPS = item.UPS.NormalizeUPS();

                qb.Append(
                    @"insert into LGMOHP (IDH, KLGN, DTC, IDR, ROW, FSL, ERM, UPS, UPD) values (@IDH, @KLGN, @DTC, @IDR, @ROW, @FSL, @ERM, @UPS, @UPD)");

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

        public static LGMOHP Update(LGMOHPKEY currentKey, LGMOHP item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                item.UPD = item.UPD.NormalizeUPD();
                item.UPS = item.UPS.NormalizeUPS();

                qb = uow.CreateQueryBuilder();

                qb.Append("update LGMOHP set ERM=@ERM, FSL=@FSL, ROW=@ROW, UPD=@UPD, UPS=@UPS where IDH=@currentIDH and KLGN=@currentKLGN and DTC=@currentDTC and IDR=@currentIDR");

                qb.AddParam("currentIDH", currentKey.IDH);
                qb.AddParam("currentKLGN", currentKey.KLGN);
                qb.AddParam("currentDTC", currentKey.DTC, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("currentIDR", currentKey.IDR);

                qb.AddParam("ERM", item.ERM);
                qb.AddParam("FSL", item.FSL.GetDbValue());
                qb.AddParam("ROW", item.ROW);
                qb.AddParam("UPD", item.UPD.Value, StringDateMode.yyyyMMddHHmm);
                qb.AddParam("UPS", item.UPS);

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


        public static int Delete(LGMOHKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            qb = uow.CreateQueryBuilder();

            qb.Append(
                @"delete from LGMOHP where  IDH= @IDH and KLGN = @KLGN and DTC = @DTC ");

            qb.AddParams(key);

            return qb.Execute();
        }

    }
}