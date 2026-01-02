using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVET
{
    public static class M_UEVETDB
    {
        public static M_UEVET Load(M_UEVETKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                {
                    throw new TrnDataInvalidKeyException(uow.Resources, key);
                }

                qb = uow.CreateQueryBuilder();
                qb.AppendSelectQuery<M_UEVET>();
                qb.AddFilterClause(key);

                M_UEVET item = qb.Load<M_UEVET>();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_UEVET Create(M_UEVET item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_UEVET (TDEST, DTS, KS, IDN, CODMSE, IDTLT, CODUTE, DTE, EGID, MCODE, EQUE, MDES, TMG, FINFO, PROG, DTR, RSRC, PTAG, UCD) 
                    values (@TDEST, @DTS, @KS, @IDN, @CODMSE, @IDTLT, @CODUTE, @DTE, @EGID, @MCODE, @EQUE, @MDES, @TMG, @FINFO, @PROG, @DTR, @RSRC, @PTAG, @UCD)");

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
                {
                    throw;
                }
            }
        }

        public static void BulkInsert(List<M_UEVET> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                qb.BulkInsert(items, b => b.TargetTable("M_UEVET"));
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, null);
                throw;
            }
        }

        public static int DeleteItems(long marker, long? id, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"delete from M_UEVET where PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                if (id.HasValue)
                {
                    qb.Append($" and ID = @ID ");
                    qb.AddParam("ID", id);
                }

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_UEVET>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_UEVET> Search(ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(@"SELECT * FROM M_UEVET");

                List<M_UEVET> items = qb.Search<M_UEVET>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_UEVET>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static int MarkItems(MdmDeviceDataDestinationType dType, DateTime startSending, long marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

                qb.Append($@"update {queryMaxItems} M_UEVET set PTAG = @PTAG where PTAG is null and TDEST = @TDEST and DTS <= @DTS");

                qb.AddParam("PTAG", marker);
                qb.AddParam("TDEST", dType.GetDbValue());
                qb.AddParam("DTS", startSending.ToString("yyyyMMddHHmmss"));

                return qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_UEVET>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_UEVET> GetMarkedItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {

                qb = uow.CreateQueryBuilder();
                qb.Append($@"select distinct M_UEVET.* from M_UEVET where M_UEVET.PTAG = @PTAG");
                qb.AddParam("PTAG", marker);

                List<M_UEVET> items = qb.Search<M_UEVET>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}
