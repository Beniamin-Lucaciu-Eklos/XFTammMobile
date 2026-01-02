using Org.BouncyCastle.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_FRMW
{
    public partial class M_FRMWDB
    {
        public static List<M_FRMW> MarkToAlignForSql(string marker, int maxItems, ITrnQueryBuilder qb)
        {
            string topClause = ORMHelper.BuildMaxItemsQuery(maxItems);

            qb.Append($@"update {topClause} M_FRMW set PTAG = '{marker}' output inserted.* where FHD = 'X' and PTAG is null ");

            var items = qb.ExecuteWithOutput<M_FRMW>();
            return items;
        }

        private static void UpdateAfterHesAlignmentForSql(ITrnQueryBuilder qb)
        {
            qb.Append($@" update M_FRMW set UHD = @UHD, FHD = null
                    from M_FRMW
                    inner join (
	                    select M_FRMW.IDN, M_FRMW.FLN
	                    from ( 
		                    select IDN, FLN, coalesce(UHD, '00000000000000') as UHD 
		                    from M_FRMW
                            where IDN = @IDN and FLN = @FLN
	                    ) M_FRMW
	                    inner join
	                    (
		                    select IDN, FLN, min(coalesce(UHD, '00000000000000')) as MIN_UHD 
		                    from M_PLGFRMW
                            where IDN = @IDN and FLN = @FLN
		                    group by IDN, FLN
	                    ) M_PLGFRMW on M_PLGFRMW.IDN = M_FRMW.IDN and M_PLGFRMW.FLN = M_FRMW.FLN
	                    where M_PLGFRMW.MIN_UHD > M_FRMW.UHD
                    ) A on A.IDN = M_FRMW.IDN and A.FLN = M_FRMW.FLN ");
        }
    }
}
