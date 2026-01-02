using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_EPROCD
{
    public static class M_EPROCDDB
    {
        public static M_EPROCD Load(TrnGuidFilter key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid)
                    throw new TrnDataInvalidKeyException(uow.Resources, key.Value.ToString());

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_EPROCD>();
                qb.AddFilterClause(key, "HESTKT");

                M_EPROCD item = qb.Load<M_EPROCD>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_EPROCD> Search(TrnGuidFilter keyM_Procd, TrnGuidFilter keyM_GroupProc, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_EPROCD>();

                qb.AddFilterClause(keyM_Procd, "HESTKT");
                qb.AddFilterClause(keyM_GroupProc, "HESTKTGRP");

                qb.ApplyTopClause(maxItems);

                List<M_EPROCD> items = qb.Search<M_EPROCD>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_EPROCD>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static void Normalize(M_EPROCD item)
        {
            if (!item.DTOR.HasValue)
                item.DTOR = DateTime.Now;
        }

        public static M_EPROCD Create(M_EPROCD item, ITrnUnitOfWork uow)
        {
            Normalize(item);

            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(
                    @"insert into M_EPROCD (HESTKT, DTOR, DATOR, HESTKTGRP) 
                        values (@HESTKT, @DTOR, @DATOR, @HESTKTGRP)");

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

        public static int Mark(long marker, int maxItems, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {               
                qb = uow.CreateQueryBuilder();
                string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

                qb.Append($@"update {queryMaxItems} M_EPROCD set PTAG = @PTAG where PTAG IS NULL");

                qb.AddParam("PTAG", marker);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int Import(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append($@"   
                    update D set D.DTOR = E.DTOR, D.DATOR = E.DATOR, D.FST='R'
                    from M_EPROCD E 
                    inner join M_PROCD D on E.HESTKT = D.HESTKT 
                    where E.PTAG = @PTAG and D.FST in ('N', 'P') ");

                qb.AddParam("PTAG", marker);

                var affectedItems = qb.Execute();

                return affectedItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(long cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_EPROCD set PTAG = NULL where PTAG <= @PTAG ");
                qb.AddParam("PTAG", cleanupTag);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int Delete(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"delete from M_EPROCD where PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_EPROCD>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }
    }
}