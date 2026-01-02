using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREAT
{
    public static class M_UREATDB
    {
        public static M_UREAT Load(M_UREATKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                {
                    throw new TrnDataInvalidKeyException(uow.Resources, key);
                }

                qb = uow.CreateQueryBuilder();
                qb.AppendSelectQuery<M_UREAT>();
                qb.AddFilterClause(key);

                M_UREAT item = qb.Load<M_UREAT>();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_UREAT Create(M_UREAT item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_UREAT (TDEST, DTS, KS, IDN, CODMSE, IDTLT, CODUTE, DTCL, TYPL, TLE, FVAL, FVALD, VTOT, VR1, VR2, VR3, VR4, VR5, VR6, DTR, RSRC, PTAG, UCD)
                    values (@TDEST, @DTS, @KS, @IDN, @CODMSE, @IDTLT, @CODUTE, @DTCL, @TYPL, @TLE, @FVAL, @FVALD, @VTOT, @VR1, @VR2, @VR3, @VR4, @VR5, @VR6, @DTR, @RSRC, @PTAG, @UCD)");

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

        public static void BulkInsert(List<M_UREAT> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                qb.BulkInsert(items, b => b.TargetTable("M_UREAT"));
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

                qb.Append($"delete from M_UREAT where PTAG = @PTAG ");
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
                uow.Logger.WriteDbError<M_UREAT>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_UREAT> Search(ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(@"SELECT * FROM M_UREAT");

                List<M_UREAT> items = qb.Search<M_UREAT>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_UREAT>(ex, TrnDataOperation.Select, qb);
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

                qb.Append($@"update {queryMaxItems} M_UREAT set PTAG = @PTAG where PTAG is null and TDEST = @TDEST and DTS <= @DTS");

                qb.AddParam("PTAG", marker);
                qb.AddParam("TDEST", dType.GetDbValue());
                qb.AddParam("DTS", startSending.ToString("yyyyMMddHHmmss"));

                return qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_UREAT>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_UREAT> GetMarkedItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {

                qb = uow.CreateQueryBuilder();
                qb.Append($@"select distinct M_UREAT.* from M_UREAT where M_UREAT.PTAG = @PTAG");
                qb.AddParam("PTAG", marker);

                List<M_UREAT> items = qb.Search<M_UREAT>();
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
