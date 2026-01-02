using Org.BouncyCastle.Utilities;
using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_FRMW
{
    public partial class M_FRMWDB
    {
        public static List<M_FRMW> MarkToAlignForOracle(string marker, int maxItems, ITrnQueryBuilder qb)
        {
            string maxItemsClause = maxItems > 0 ? $" and rownum<={maxItems}" : string.Empty;

            string temporaryTableName = $"{nameof(M_FRMW)}_Update";
            try
            {
                qb.Append($"CREATE TABLE {temporaryTableName} (IDN CHAR(4), FLN VARCHAR2(255))");
                qb.Execute();

                qb.Append($@"
    insert into {temporaryTableName} 
SELECT IDN,FLN FROM M_FRMW where FHD = 'X' and PTAG is null{maxItemsClause}");
                qb.Execute();

                qb.Append($@"
            update M_FRMW set PTAG = '{marker}' where FHD = 'X' and PTAG is null{maxItemsClause}");
                qb.Execute();

                qb.Append($@"SELECT x.* FROM M_FRMW x 
                INNER JOIN {temporaryTableName} y 
                ON x.IDN =y.IDN and x.FLN= y.FLN");

                var items = qb.ExecuteWithOutput<M_FRMW>();
                return items;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                try
                {
                    qb.Append($"drop table {temporaryTableName}");
                    qb.Execute();
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        private static void UpdateAfterHesAlignmentForOracle(ITrnQueryBuilder qb)
        {
            qb.Append("MERGE into M_FRMW x");
            qb.Append($@" USING (
                          SELECT M_FRMW_TO_UPDATE.IDN,
                                 M_FRMW_TO_UPDATE.FLN
                    from M_FRMW M_FRMW_TO_UPDATE 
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
                    ) A on A.IDN = M_FRMW_TO_UPDATE.IDN and A.FLN = M_FRMW_TO_UPDATE.FLN");

            qb.Append(" ) y");
            qb.AddLine($@"on (x.IDN = y.IDN and x.FLN = y.FLN)
                        when matched then
                        update set x.UHD = @UHD,
                                   x.FHD = null");
        }
    }
}
