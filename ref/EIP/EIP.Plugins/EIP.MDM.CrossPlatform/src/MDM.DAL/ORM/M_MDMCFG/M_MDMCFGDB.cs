using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMCFG
{
    public static class M_MDMCFGDB
    {
        public static M_MDMCFG Load(M_MDMCFGKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append($"select * from M_MDMCFG where 1=1 ");
                qb.AddFilterEqualClause(key.CORE, "CORE");
                qb.AddFilterEqualClause(key.PARAM, "PARAM");
                qb.AddFilterEqualClause(key.DTIN.ToString("yyyyMMddHHmmss"), "DTIN");

                M_MDMCFG item = qb.Load<M_MDMCFG>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }
        public static M_MDMCFG LoadValidConfiguration(string param, string hostId, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"select * from M_MDMCFG where DTEN = '{ORMConstants.DtenForCurrentMdmConfiguration.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' ");
                qb.AddFilterEqualClause(hostId, "CORE");
                qb.AddFilterEqualClause(param, "PARAM");

                M_MDMCFG item = qb.Load<M_MDMCFG>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_MDMCFG> Search(string param, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"select * from M_MDMCFG where DTEN = '{ORMConstants.DtenForCurrentMdmConfiguration.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' ");
                qb.AddFilterEqualClause(param, "param");

                List<M_MDMCFG> items = qb.Search<M_MDMCFG>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MDMCFG>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<string> LoadCustomConfigurationServers(string param, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"select * from M_MDMCFG where DTEN = '{ORMConstants.DtenForCurrentMdmConfiguration.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' and CORE <> @ALL");
                qb.AddFilterEqualClause(param, "PARAM");
                qb.AddParam("@ALL", MdmConstants.AllHostsId);

                var items = qb.Search<M_MDMCFG>();
                if (items.IsNullOrEmpty())
                    return new List<string>();

                var result = items.Select(item => item.CORE).ToList();

                return result;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_MDMCFG Create(M_MDMCFG item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                item.DTIN = DateTime.Now;
                item.DTEN = ORMConstants.DtenForCurrentMdmConfiguration;

                var current = LoadValidConfiguration(item.PARAM, item.CORE, uow);

                if (current != null && current.VALPARAM == item.VALPARAM)
                    return current;

                uow.Transactional(inTransaction =>
                {
                    if (current != null && current.VALPARAM != item.VALPARAM)
                    {
                        qb.Append($@"update M_MDMCFG set DTEN = '{DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' where PARAM = @PARAM and CORE = @CORE and DTIN = @DTIN");
                        qb.AddParams(current);
                        qb.Execute();
                    }

                    //Create only ValParam is not Empty. Empty used for remove all configuration
                    if (!string.IsNullOrEmpty(item.VALPARAM))
                    {
                        qb.Append(@"delete from M_MDMCFG where PARAM = @PARAM and CORE = @CORE and DTIN = @DTIN");
                        qb.AddParams(item);
                        qb.Execute();

                        qb.Append(@"insert into M_MDMCFG (PARAM, CORE, DTIN, DTEN, VALPARAM) values (@PARAM, @CORE, @DTIN, @DTEN, @VALPARAM)");
                        qb.AddParams(item);
                        qb.Execute();
                    }
                });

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

        public static int InvalidateCustomConfigurationForServer(string param, string hostId, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_MDMCFG set DTEN = @DTEN where DTEN = '{ORMConstants.DtenForCurrentMdmConfiguration.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' and CORE = @CORE");
                qb.AddFilterEqualClause(param, "PARAM");
                qb.AddParam("@DTEN", DateTime.Now.ToString("yyyyMMddHHmmss"));
                qb.AddParam("@CORE", hostId);

                var affectedRows = qb.Execute();
                return affectedRows;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}