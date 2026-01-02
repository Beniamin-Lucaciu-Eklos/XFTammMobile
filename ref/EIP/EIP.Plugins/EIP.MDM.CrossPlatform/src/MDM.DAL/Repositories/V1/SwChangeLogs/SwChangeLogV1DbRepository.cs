using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwChangeLogs;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XCHANGELOG;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwChangeLogs
{
    public class SwChangeLogV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISwChangeLogV1Repository
    {
        public List<SwChangeLogV1> Search(SwChangeLogV1Filters filters, TrnEnumArrayFilter<TrnLanguage> language, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SwChangeLogV1> items = new List<SwChangeLogV1>();
                List<XCHANGELOG> xChangeLogs = XCHANGELOGDB.Search(filters.Application, filters.Date, filters.DeploymentDate, language, settings.MaxItems, UnitOfWork);

                if (xChangeLogs != null && xChangeLogs.Count > 0)
                    foreach (XCHANGELOG xChangeLog in xChangeLogs)
                        items.Add(SwChangeLogV1MappingHelper.MapSwChangeLogV1(xChangeLog, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}