using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public static class TrnQueryBuilderExtensions
    {
        /// <summary>
        /// Generate a like datatable
        /// </summary>
        /// <param name="queryBuilder">typeof ITrnQueryBuilder</param>
        /// <param name="mapper">
        ///     it allows to transform data, 
        ///     example below, for field CAT, the lamba expression convert db value cell in enum MdmAlarmCategory value
        ///     mapper.Add("CAT", (val) => DBEnum<MdmAlarmCategory>.ParseDBValue(val.ToString()));
        /// </param>
        /// <returns></returns>
        public static MdmDataTable ToMdmDataTable(this ITrnQueryBuilder queryBuilder, Dictionary<string, Func<object, object>> mapper)
        {
            mapper = mapper ?? new();
            MdmDataTable result = new();
            var arrayMapper = new List<Func<object, object>>();
            var data = queryBuilder.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(data);

            result.Data = new();
            result.ColumnsName = new();

            for (int i = 0; i < table.Columns.Count; i++)
            {
                result.ColumnsName.Add(table.Columns[i].ColumnName);
                arrayMapper.Add(mapper.ContainsKey(result.ColumnsName[i]) ? mapper[result.ColumnsName[i]] : (val) => val);
            }
            for (int i = 0; i < table.Rows.Count; i++)
            {
                var values = new List<object>();
                DataRow row = table.Rows[i];
                for (int e = 0; e < result.ColumnsName.Count; e++)
                {
                    values.Add(arrayMapper[e](row[e]));
                }
                result.Data.Add(values);
            }
            return result;
        }
    }
}
