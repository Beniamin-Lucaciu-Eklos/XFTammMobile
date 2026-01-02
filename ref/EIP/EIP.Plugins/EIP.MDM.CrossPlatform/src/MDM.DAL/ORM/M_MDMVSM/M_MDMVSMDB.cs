using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMVSM
{
    public static class M_MDMVSMDB
    {
        public static List<M_MDMVSM> Search(string virtualServiceName, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"select * from M_MDMVSM where SERV = @SERV ");
                qb.AddParam("SERV", virtualServiceName);

                List<M_MDMVSM> items = qb.Search<M_MDMVSM>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MDMVSM>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_MDMVSM Create(M_MDMVSM item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"select * from M_MDMVSM where SERV = @SERV and TASK = @TASK AND CORE = @CORE");
                qb.AddParam("SERV", item.SERV);
                qb.AddParam("TASK", item.TASK);
                qb.AddParam("CORE", item.CORE);

                List<M_MDMVSM> items = qb.Search<M_MDMVSM>();

                qb = uow.CreateQueryBuilder();
                if (items.Count == 0)
                {
                    qb.Append(@"insert into M_MDMVSM (SERV, TASK, CORE, DTL, VALPARAM, FST, ACTID, MSG, UPD) values (@SERV, @TASK, @CORE, @DTL, @VALPARAM, @FST, @ACTID, @MSG, @UPD)");
                    qb.AddParams(item);
                    qb.AddParam("UPD", DateTime.Now.ToString("yyyyMMddHHmmss"));
                    qb.Execute();
                }
                else
                {
                    qb.Append($@"update M_MDMVSM set DTL = @DTL, VALPARAM = @VALPARAM, FST = @FST, ACTID = @ACTID, MSG = @MSG, UPD=@UPD where SERV = @SERV and TASK = @TASK AND CORE = @CORE ");
                    qb.AddParam("UPD", DateTime.Now.ToString("yyyyMMddHHmmss"));
                    qb.AddParams(item);
                    qb.Execute();
                }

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
        public static int Delete(string virtualServiceName, string taskName, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"delete from M_MDMVSM where SERV = @SERV ");
                qb.AddParam("SERV", virtualServiceName);
                if (taskName != null) {
                    qb.Append($" and TASK = @TASK ");
                    qb.AddParam("TASK", taskName);
                }
                

                var result = qb.Execute();
                return result;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }
    }
}