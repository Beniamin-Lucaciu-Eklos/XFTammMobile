using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwCustomReports;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_RPTC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwCustomReports
{
    public class SwCustomReportV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISwCustomReportV1Repository
    {
        private static string[] NotAllowedSqlStatement = new string[] { "create", "insert", "delete", "update", "drop", "alter", "truncate" };

        public SwCustomReportV1 Load(string id)
        {
            try
            {
                M_RPTCKEY keyRptc = TrnModelKey.FromId<M_RPTCKEY>(id, UnitOfWork.Encryptor);
                M_RPTCEx rptc = M_RPTCDB.Load(keyRptc, UnitOfWork);

                SwCustomReportV1 item = null;

                if (rptc != null)
                    item = SwCustomReportV1MappingHelper.MapSwCustomReportV1(rptc, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        //TODO [CR] [AUTH] what in case of no filters provided and user has no idn items?
        public List<SwCustomReportV1> Search(SwCustomReportV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new SwCustomReportV1Filters();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                List<SwCustomReportV1> items = new List<SwCustomReportV1>();

                List<M_RPTCEx> rptcExItems = M_RPTCDB.Search(keySinfo, filters.Description, settings.MaxItems, UnitOfWork);

                foreach (M_RPTCEx rptcEx in rptcExItems)
                    items.Add(SwCustomReportV1MappingHelper.MapSwCustomReportV1(rptcEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public IEnumerable<dynamic> SearchForCustomReport(SwCustomReportV1ExecutionFilters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                IEnumerable<dynamic> items = null;

                filters = filters ?? new SwCustomReportV1ExecutionFilters();

                if (!filters.Id.IsNullOrEmpty())
                {
                    M_RPTCKEY keyRptc = TrnModelKey.FromId<M_RPTCKEY>(filters.Id, UnitOfWork.Encryptor);

                    UserCapabilities.ThrowIfCannotAccessByIdn(keyRptc.IDN);

                    M_RPTCEx rptcEx = M_RPTCDB.Load(keyRptc, UnitOfWork);

                    items = M_RPTCDB.SearchForCustomReport(rptcEx, filters.Interval, settings.MaxItems, UnitOfWork);
                }
                else if (!filters.RawQuery.IsNullOrEmpty())
                {
                    string query = UnitOfWork.Encryptor.Decrypt(filters.RawQuery);

                    if (!query.StartsWith("select", StringComparison.CurrentCultureIgnoreCase))
                    {
                        string message = $"Query must start with SELECT statement";
                        throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, MdmProperty.RawQuery.ToKvp(query));
                    }

                    if (query.IndexOf(";", 0, StringComparison.CurrentCultureIgnoreCase) != -1)
                    {
                        string message = $"Invalid SQL character: ';'";
                        throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, MdmProperty.RawQuery.ToKvp(query));
                    }

                    foreach (string statement in NotAllowedSqlStatement)
                    {
                        if (query.IndexOf(statement, 0, StringComparison.CurrentCultureIgnoreCase) != -1)
                        {
                            string message = $"Invalid SQL statement: {statement}";
                            throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, MdmProperty.RawQuery.ToKvp(query));
                        }
                    }

                    items = M_RPTCDB.ExecuteForCustomReport(query, UnitOfWork);
                }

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