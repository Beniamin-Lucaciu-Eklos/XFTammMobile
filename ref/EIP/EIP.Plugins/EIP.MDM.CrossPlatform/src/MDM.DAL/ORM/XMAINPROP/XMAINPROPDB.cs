using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.XMAINPROP
{
    public static class XMAINPROPDB
    {
        public static XMAINPROP Load(string param, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<XMAINPROP>();
                qb.AddFilterEqualClause(param, "PARAM");

                XMAINPROP item = qb.Load<XMAINPROP>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, param);
                throw;
            }
        }
    }
}