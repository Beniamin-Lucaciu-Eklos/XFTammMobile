using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_LOCK;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MSEEX
{
    public static partial class M_MSEEXDB
    {
        private static void BuildCreateMissingRowsFromMSEForOracle(int maxItems,
            string enabledServiceFilter, ITrnQueryBuilder qb)
        {
            var queryMaxItems = maxItems > 0 ? $" and rownum<={maxItems}" : string.Empty;

            qb.Append($@"update M_LOCK set MRK = '{DateTime.Now.ToString("yyyyMMddHHmmssfff")}' WHERE 
                        CODE = '{M_LOCKConstants.MSE_M_MSEEX_Synchronization}'");
            qb.Execute();

            qb.Append($@"
insert into M_MSEEX (IDN, KSE, VCHECK, PRT, UPD, DTXLYCOMD)
                    select  MSE.IDN, MSE.KSE, '{{}}' as VCHECK, XLUT.DL as PRT, 0 as UPD, @DTXLYCOMD as DTXLYCOMD
                    from MSE 
                    inner join XLUT on XLUT.LUT='PRT' and XLUT.LKS=MSE.KS and XLUT.KLU=MSE.PRT
                    left join M_MSEEX ex on MSE.IDN=ex.IDN and MSE.KSE=ex.KSE
                    where ex.IDN is null and {enabledServiceFilter} {queryMaxItems}
                ");
        }

        private static void BuildMarkNewItemsForOracle(long marker, string enabledServiceFilter, int maxItems, int updateTresholdInHours, ITrnQueryBuilder qb)
        {
            var upd = DateTime.Now.AddHours(-updateTresholdInHours).ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);

            var queryMaxItems = maxItems > 0 ? $" and rownum<={maxItems}" : string.Empty;

            qb.Append($@" 
                    update M_MSEEX set PTAG = @PTAG
                    from M_MSEEX
                    left join MSE on M_MSEEX.IDN = MSE.IDN and M_MSEEX.KSE = MSE.KSE
                    where M_MSEEX.PTAG is null and M_MSEEX.UPD < @UPD and (MSE.IDN is null or {enabledServiceFilter}) {queryMaxItems}");
            qb.AddParam("PTAG", marker);
            qb.AddParam("UPD", long.Parse(upd));
        }
    }
}