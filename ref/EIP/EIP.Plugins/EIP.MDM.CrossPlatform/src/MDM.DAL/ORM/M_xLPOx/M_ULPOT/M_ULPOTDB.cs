using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPOx.M_ULPOT
{
    public static class M_ULPOTDB
    {
        public static M_ULPOT Load(M_ULPOTKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                {
                    throw new TrnDataInvalidKeyException(uow.Resources, key);
                }

                qb = uow.CreateQueryBuilder();
                qb.AppendSelectQuery<M_ULPOT>();
                qb.AddFilterClause(key);

                M_ULPOT item = qb.Load<M_ULPOT>();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_ULPOT Create(M_ULPOT item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_ULPOT (TDEST, DTS, KS, IDN, CODMSE, IDTLT, CODUTE, DTO, TYPO, H01, H02, H03, H04, H05, H06, H07, H08, H09, H10, H11, H12, H13, H14, H15, H16, H17, H18, H19, H20, H21, H22, H23, H24, H25, C01, C02, C03, C04, C05, C06, C07, C08, C09, C10, C11, C12, C13, C14, C15, C16, C17, C18, C19, C20, C21, C22, C23, C24, C25, DTR, RSRC, PTAG, UCD)
                    values (@TDEST, @DTS, @KS, @IDN, @CODMSE, @IDTLT, @CODUTE, @DTO, @TYPO, @H01, @H02, @H03, @H04, @H05, @H06, @H07, @H08, @H09, @H10, @H11, @H12, @H13, @H14, @H15, @H16, @H17, @H18, @H19, @H20, @H21, @H22, @H23, @H24, @H25, @C01, @C02, @C03, @C04, @C05, @C06, @C07, @C08, @C09, @C10, @C11, @C12, @C13, @C14, @C15, @C16, @C17, @C18, @C19, @C20, @C21, @C22, @C23, @C24, @C25, @DTR, @RSRC, @PTAG, @UCD)");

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

        public static void BulkInsert(List<M_ULPOT> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                qb.BulkInsert(items, b => b.TargetTable("M_ULPOT"));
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

                qb.Append($"delete from M_ULPOT where PTAG = @PTAG ");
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
                uow.Logger.WriteDbError<M_ULPOT>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_ULPOT> Search(ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(@"SELECT * FROM M_ULPOT");

                List<M_ULPOT> items = qb.Search<M_ULPOT>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ULPOT>(ex, TrnDataOperation.Select, qb);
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

                qb.Append($@"update {queryMaxItems} M_ULPOT set PTAG = @PTAG where PTAG is null and TDEST = @TDEST and DTS <= @DTS");

                qb.AddParam("PTAG", marker);
                qb.AddParam("TDEST", dType.GetDbValue());
                qb.AddParam("DTS", startSending.ToString("yyyyMMddHHmmss"));

                return qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ULPOT>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_ULPOT> GetMarkedItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {

                qb = uow.CreateQueryBuilder();
                qb.Append($@"select distinct M_ULPOT.* from M_ULPOT where M_ULPOT.PTAG = @PTAG");
                qb.AddParam("PTAG", marker);

                List<M_ULPOT> items = qb.Search<M_ULPOT>();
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
