using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG
{
    public static class M_PROCACTDB
    {
        public static M_PROCACT Create(M_PROCACT item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_PROCACT (TYPA,TYPPLG,DAT,IDN,KPROC,DKEY,UCD) 
                    values (@TYPA,@TYPPLG,@DAT,@IDN,@KPROC,@DKEY,@UCD)");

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

        public static List<M_PROCACTEx> Mark(long marker, TrnEnumArrayFilter<MdmWorkOrderAction> actions, TrnEnumFilter<MdmHesPluginKind> hesPluginKind, int maxItems, ITrnUnitOfWork uow, string companyInternalId = null)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                bool markByIdn = false;
                string idnFilter = string.Empty;
                if (!companyInternalId.IsNullOrEmpty())
                {
                    markByIdn = true;
                    idnFilter = " M_PROCACT.IDN = @IDN AND ";
                }

                var queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update {queryMaxItems} M_PROCACT set PTAG = @PTAG 
                    from M_PROCACT 
                    where {idnFilter} PTAG is null");

                if (markByIdn)
                {
                    qb.AddParam("IDN", companyInternalId);
                }

                qb.AddParam("PTAG", marker);
                qb.AddFilterClause(actions, "TYPA");
                qb.AddFilterClause(hesPluginKind, "TYPPLG");

                int affectedRows = qb.Execute();

                var markedItems = new List<M_PROCACTEx>();

                if (affectedRows > 0)
                {
                    qb = uow.CreateQueryBuilder();

                    qb.Append($@"select M_PROCACT.*, M_PROC.KS as M_PROC_KS  
                       from M_PROCACT left join M_PROC on M_PROCACT.IDN = M_PROC.IDN and M_PROCACT.KPROC = M_PROC.KPROC 
                       where M_PROCACT.PTAG = @PTAG");
                    qb.AddParam("PTAG", marker);

                    markedItems = qb.Search<M_PROCACTEx>();
                }

                return markedItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PROCACT>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int Archiviate(M_PROCACTKEY key, string dato, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                 int affectedRows = 0;

                qb = uow.CreateQueryBuilder();

                qb.Append($@"BEGIN TRY
                        BEGIN TRANSACTION

                    insert into M_PROCACTH (ID,TYPA,TYPPLG,DAT,DATO,IDN,KPROC,DKEY,UCD,DTP)  
                    select src.ID,src.TYPA,src.TYPPLG,src.DAT,@DATO as DATO,src.IDN,src.KPROC,src.DKEY,src.UCD,@DTNOW as DTP 
                    from M_PROCACT src 
                    left join M_PROCACTH on src.ID = M_PROCACTH.ID 
                    where src.ID=@M_PROCACTID and M_PROCACTH.ID is null ");
                    qb.AddParam("M_PROCACTID",key.ID);
                    qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                    qb.AddParam("DATO", dato);

                    qb.Append($@";
                                delete from M_PROCACT where M_PROCACT.ID=@M_PROCACTID");
                    qb.AddParam("M_PROCACTID", key.ID);

                qb.Append($@";
                        COMMIT TRANSACTION
                    END TRY
                    BEGIN CATCH
                        ROLLBACK;
	                    THROW;
                    END CATCH;");

                affectedRows = qb.Execute();

                uow.Logger.WriteDebug($"Archiviate affectedRows={affectedRows}");

                return affectedRows;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PROCACT>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }


        public static int UnmarkForCleanup(long cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_PROCACT set PTAG = NULL where PTAG <= @PTAG");
                qb.AddParam("PTAG", cleanupTag);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PROCACT>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }
    }
}