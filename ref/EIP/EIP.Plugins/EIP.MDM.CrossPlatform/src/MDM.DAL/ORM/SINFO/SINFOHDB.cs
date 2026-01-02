using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO
{
    public static class SINFOHDB
    {
        public static List<SINFOH> Search(string idh, string idn, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<SINFOH>();
                qb.AddFilterEqualClause(idh, "IDH");
                qb.AddFilterEqualClause(idn, "IDN");

                List<SINFOH> item = qb.Search<SINFOH>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, new SINFOHKEY() { IDH = idh, IDN = idn });
                throw;
            }
        }

        public static SINFOH Create(SINFOH item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("insert into SINFOH (IDN, IDH) values (@IDN, @IDH)");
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

        public static int Delete(string idh, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (idh.IsNullOrEmpty())
                    throw new TrnDataInvalidKeyException(uow.Resources, "IDH");

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from SINFOH where IDH = @IDH").AddParam("IDH", idh);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }
    }
}