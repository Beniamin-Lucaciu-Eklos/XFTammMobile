using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPOx.M_ULPOTH
{
    public static partial class M_ULPOTHDB
    {
        public static M_ULPOTH Load(M_ULPOTHKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_ULPOTH>();
                qb.AddFilterClause(key);

                M_ULPOTH item = qb.Load<M_ULPOTH>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_ULPOTH> Search(ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"select * 
                    from M_ULPOTH 
                    where 1=1");

                List<M_ULPOTH> item = qb.Search<M_ULPOTH>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_ULPOTH Create(M_ULPOTH item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_ULPOTH (DTP, TDEST, DTS, KS, IDN, CODMSE, IDTLT, CODUTE, DTO, TYPO, H01, H02, H03, H04, H05, H06, H07, H08, H09, H10, H11, H12, H13, H14, H15, H16, H17, H18, H19, H20, H21, H22, H23, H24, H25, C01, C02, C03, C04, C05, C06, C07, C08, C09, C10, C11, C12, C13, C14, C15, C16, C17, C18, C19, C20, C21, C22, C23, C24, C25, DTR, RSRC)
                    values (@DTP, @TDEST, @DTS, @KS, @IDN, @CODMSE, @IDTLT, @CODUTE, @DTO, @TYPO, @H01, @H02, @H03, @H04, @H05, @H06, @H07, @H08, @H09, @H10, @H11, @H12, @H13, @H14, @H15, @H16, @H17, @H18, @H19, @H20, @H21, @H22, @H23, @H24, @H25, @C01, @C02, @C03, @C04, @C05, @C06, @C07, @C08, @C09, @C10, @C11, @C12, @C13, @C14, @C15, @C16, @C17, @C18, @C19, @C20, @C21, @C22, @C23, @C24, @C25, @DTR, @RSRC)");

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

        public static int BulkCreate(List<M_ULPOTH> items, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                int affectedItems;

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            affectedItems = BulkCreateForSql(items, qb);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            affectedItems = BulkCreateForOracle(items, qb);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                return affectedItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public static int CleanUp(uint thresholdDays, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    delete {queryMaxItems} M_ULPOTH
                    from M_ULPOTH 
                    where DTP < @DELETE_BEFORE
                ");
                qb.AddParam("DELETE_BEFORE", DateTime.Now.Date.AddDays(-thresholdDays), StringDateMode.yyyyMMddHHmmss);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ULPOTH>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }
    }
}
