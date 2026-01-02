using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.UTE
{
    public static class MdmOrmPhysicalDeliveryPointCategoryExtension
    {
        public static void ComposeWhereConditionString(this MdmOrmPhysicalDeliveryPointCategory pdpc, ITrnQueryBuilder qb)
        {
            if (pdpc == null) return;

            if (pdpc.Electric.IsApplicable() || pdpc.Gas.IsApplicable() || pdpc.Water.IsApplicable())
            {
                qb.Append(" and (");
                List<string> filters = new List<string>();

                if (pdpc.Electric.IsApplicable())
                {
                    filters.Add($@"( UTE.KS = 'E' and PPR.FCAT in ({ string.Join(",", pdpc.Electric.Value.Select((t, i) =>
                    {
                        qb.AddParam("PPRFCAT" + i, t);
                        return "@PPRFCAT" + i;
                    }
                    ).ToArray()) }) ) ");
                }

                if (pdpc.Water.IsApplicable())
                {
                    filters.Add($@"(UTE.KS = 'H' AND UTE.RUT in ({ string.Join(",", pdpc.Water.Value.Select((t, i) =>
                    {
                        qb.AddParam("RUTH" + i, t);
                        return "@RUTH" + i;
                    }
                    ).ToArray()) })) ");
                }
                if (pdpc.Gas.IsApplicable())
                {
                    filters.Add($@"(UTE.KS = 'G' AND UTE.RUT in ({ string.Join(",", pdpc.Gas.Value.Select((t, i) =>
                    {
                        qb.AddParam("RUTG" + i, t);
                        return "@RUTG" + i;
                    }
                    ).ToArray()) })) ");
                }

                qb.Append(string.Join(" or ", filters) + ")");
            }
        }
    }
    public class MdmOrmPhysicalDeliveryPointCategory
    {
        public TrnStringArrayFilter Electric { get; set; }
        public TrnStringArrayFilter Gas { get; set; }
        public TrnStringArrayFilter Water { get; set; }

       
    }
}
