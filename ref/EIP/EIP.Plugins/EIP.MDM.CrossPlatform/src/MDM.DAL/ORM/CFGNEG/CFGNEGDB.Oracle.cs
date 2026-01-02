using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG
{
    public static partial class CFGNEGDB
    {
        private static void BuildBulkCreateForOracle(List<CFGNEG> items, ITrnQueryBuilder qb)
        {
            qb.Append("insert all ");
            for (int i = 0; i < items.Count(); i++)
            {
                var item = items.ElementAt(i);

                string queryValue = $"into CFGNEG values (@IDN{i}, @PARAM{i}, @VALPARAM{i})";

                qb.Append(queryValue);
                qb.AddParam($"IDN{i}", item.IDN);
                qb.AddParam($"PARAM{i}", item.PARAM);
                qb.AddParam($"VALPARAM{i}", item.VALPARAM);

                if (i < items.Count() - 1)
                    qb.Append(Environment.NewLine);
            }
            qb.Append("select 1 from dual");
        }
    }
}
