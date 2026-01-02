using DBEnum;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx
{
    public static partial class M_IREAPDB
    {
        private static void BulkCreateForOracle(List<M_IREAP_INSERT> mireaps, ITrnQueryBuilder qb)
        {
            qb.Append("begin");
            for (int i = 0; i < mireaps.Count(); i++)
            {
                var item = mireaps.ElementAt(i);

                string queryValue = $"insert into M_IREAP (IDN, KSE, DTCL, TYPL, TLE, DTE, FVAL, FVALD, RSRC, VTOT, VR1, VR2, VR3, VR4, VR5, VR6, TSRC, FST, REQID, ORDC, UCD) values ('{item.IDN}', '{item.KSE}', '{item.DTCL.PackDateTimeyyyyMMddHHmm()}', '{item.TYPL.GetDbValue()}', '{item.TLE.GetDbValue()}', '{item.DTE.PackDateTimeyyyyMMddHHmm()}', '{item.FVAL.GetDbValue()}', '{item.FVALD}', '{item.RSRC.GetDbValue()}', '{item.VTOT.GetParamValue()}', {item.VR1.GetParamValue()}, {item.VR2.GetParamValue()}, {item.VR3.GetParamValue()}, {item.VR4.GetParamValue()}, {item.VR5.GetParamValue()}, {item.VR6.GetParamValue()}, '{item.TSRC.GetDbValue()}', '{item.FST.GetDbValue()}', {item.REQID.GetParamValue()}, {item.ORDC.GetParamValue()}, '{item.UCD.TryPackDateTimeyyyyMMddHHmmss()}');";

                qb.AddLine(queryValue);
            }
            qb.Append(@"
commit;
end;");
            qb.Execute();
        }
    }
}