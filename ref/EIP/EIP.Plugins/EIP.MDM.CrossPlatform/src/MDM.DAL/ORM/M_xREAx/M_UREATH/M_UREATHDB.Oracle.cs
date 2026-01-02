using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREATH
{
    public static partial class M_UREATHDB
    {
        private static int BulkCreateForOracle(List<M_UREATH> items, ITrnQueryBuilder qb)
        {
            qb.Append("insert all ");
            for (int i = 0; i < items.Count(); i++)
            {
                var item = items.ElementAt(i);

                string queryValue = $"into M_UREATH values (@DTP{i}, @TDEST{i}, @DTS{i}, @KS{i}, @IDN{i}, @CODMSE{i}, @IDTLT{i}, @CODUTE{i}, @DTCL{i}, @TYPL{i}, @TLE{i}, @FVAL{i}, @FVALD{i}, @VTOT{i}, @VR1{i}, @VR2{i}, @VR3{i}, @VR4{i}, @VR5{i}, @VR6{i}, @DTR{i}, @RSRC{i})";

                qb.Append(queryValue);
                qb.AddParam($"DTP{i}", item.DTP, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam($"TDEST{i}", item.TDEST.GetDbValue());
                qb.AddParam($"DTS{i}", item.DTS, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam($"KS{i}", item.KS.GetDbValue());
                qb.AddParam($"IDN{i}", item.IDN);
                qb.AddParam($"CODMSE{i}", item.CODMSE);
                qb.AddParam($"IDTLT{i}", item.IDTLT);
                qb.AddParam($"CODUTE{i}", item.CODUTE);
                qb.AddParam($"@DTCL{i}", item.DTCL, StringDateMode.yyyyMMddHHmm);
                qb.AddParam($"@TYPL{i}", item.TYPL.GetDbValue());
                qb.AddParam($"@TLE{i}", item.TLE.GetDbValue());
                qb.AddParam($"@FVAL{i}", item.FVAL.GetDbValue());
                qb.AddParam($"@FVALD{i}", item.FVALD);
                qb.AddParam($"@VTOT{i}", item.VTOT);
                qb.AddParam($"@VR1{i}", item.VR1);
                qb.AddParam($"@VR2{i}", item.VR2);
                qb.AddParam($"@VR3{i}", item.VR3);
                qb.AddParam($"@VR4{i}", item.VR4);
                qb.AddParam($"@VR5{i}", item.VR5);
                qb.AddParam($"@VR6{i}", item.VR6);
                qb.AddParam($"@DTR{i}", item.DTR, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam($"RSRC{i}", item.RSRC.GetDbValue());

                if (i < items.Count() - 1)
                    qb.Append(Environment.NewLine);
            }
            qb.Append("select 1 from dual");

            var affectedItems = qb.Execute();
            return affectedItems;
        }
    }
}
