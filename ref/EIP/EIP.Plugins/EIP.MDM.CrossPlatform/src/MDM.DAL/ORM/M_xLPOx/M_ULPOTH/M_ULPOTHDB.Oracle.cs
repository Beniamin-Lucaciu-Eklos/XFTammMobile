using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPOx.M_ULPOTH
{
    public static partial class M_ULPOTHDB
    {
        private static int BulkCreateForOracle(List<M_ULPOTH> items, ITrnQueryBuilder qb)
        {
            qb.Append("insert all ");
            for (int i = 0; i < items.Count(); i++)
            {
                var item = items.ElementAt(i);

                string queryValue = $"into M_ULPOTH values (@DTP{i}, @TDEST{i}, @DTS{i}, @KS{i}, @IDN{i}, @CODMSE{i}, @IDTLT{i}, @CODUTE{i}, @DTO{i}, @TYPO{i}, @H01{i}, @H02{i}, @H03{i}, @H04{i}, @H05{i}, @H06{i}, @H07{i}, @H08{i}, @H09{i}, @H10{i}, @H11{i}, @H12{i}, @H13{i}, @H14{i}, @H15{i}, @H16{i}, @H17{i}, @H18{i}, @H19{i}, @H20{i}, @H21{i}, @H22{i}, @H23{i}, @H24{i}, @H25{i}, @C01{i}, @C02{i}, @C03{i}, @C04{i}, @C05{i}, @C06{i}, @C07{i}, @C08{i}, @C09{i}, @C10{i}, @C11{i}, @C12{i}, @C13{i}, @C14{i}, @C15{i}, @C16{i}, @C17{i}, @C18{i}, @C19{i}, @C20{i}, @C21{i}, @C22{i}, @C23{i}, @C24{i}, @C25{i}, @DTR{i}, @RSRC{i})";

                qb.Append(queryValue);
                qb.AddParam($"DTP{i}", item.DTP, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam($"TDEST{i}", item.TDEST.GetDbValue());
                qb.AddParam($"DTS{i}", item.DTS, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam($"KS{i}", item.KS.GetDbValue());
                qb.AddParam($"IDN{i}", item.IDN);
                qb.AddParam($"CODMSE{i}", item.CODMSE);
                qb.AddParam($"IDTLT{i}", item.IDTLT);
                qb.AddParam($"CODUTE{i}", item.CODUTE);
                qb.AddParam($"DTO{i}", item.DTO, StringDateMode.yyyyMMdd);
                qb.AddParam($"TYPO{i}", item.TYPO.GetDbValue());
                qb.AddParam($"H01{i}", item.H01);
                qb.AddParam($"H02{i}", item.H02);
                qb.AddParam($"H03{i}", item.H03);
                qb.AddParam($"H04{i}", item.H04);
                qb.AddParam($"H05{i}", item.H05);
                qb.AddParam($"H06{i}", item.H06);
                qb.AddParam($"H07{i}", item.H07);
                qb.AddParam($"H08{i}", item.H08);
                qb.AddParam($"H09{i}", item.H09);
                qb.AddParam($"H10{i}", item.H10);
                qb.AddParam($"H11{i}", item.H11);
                qb.AddParam($"H12{i}", item.H12);
                qb.AddParam($"H13{i}", item.H13);
                qb.AddParam($"H14{i}", item.H14);
                qb.AddParam($"H15{i}", item.H15);
                qb.AddParam($"H16{i}", item.H16);
                qb.AddParam($"H17{i}", item.H17);
                qb.AddParam($"H18{i}", item.H18);
                qb.AddParam($"H19{i}", item.H19);
                qb.AddParam($"H20{i}", item.H20);
                qb.AddParam($"H21{i}", item.H21);
                qb.AddParam($"H22{i}", item.H22);
                qb.AddParam($"H23{i}", item.H23);
                qb.AddParam($"H24{i}", item.H24);
                qb.AddParam($"H25{i}", item.H25);
                qb.AddParam($"C01{i}", item.C01.GetDbValue());
                qb.AddParam($"C02{i}", item.C02.GetDbValue());
                qb.AddParam($"C03{i}", item.C03.GetDbValue());
                qb.AddParam($"C04{i}", item.C04.GetDbValue());
                qb.AddParam($"C05{i}", item.C05.GetDbValue());
                qb.AddParam($"C06{i}", item.C06.GetDbValue());
                qb.AddParam($"C07{i}", item.C07.GetDbValue());
                qb.AddParam($"C08{i}", item.C08.GetDbValue());
                qb.AddParam($"C09{i}", item.C09.GetDbValue());
                qb.AddParam($"C10{i}", item.C10.GetDbValue());
                qb.AddParam($"C11{i}", item.C11.GetDbValue());
                qb.AddParam($"C12{i}", item.C12.GetDbValue());
                qb.AddParam($"C13{i}", item.C13.GetDbValue());
                qb.AddParam($"C14{i}", item.C14.GetDbValue());
                qb.AddParam($"C15{i}", item.C15.GetDbValue());
                qb.AddParam($"C16{i}", item.C16.GetDbValue());
                qb.AddParam($"C17{i}", item.C17.GetDbValue());
                qb.AddParam($"C18{i}", item.C18.GetDbValue());
                qb.AddParam($"C19{i}", item.C19.GetDbValue());
                qb.AddParam($"C20{i}", item.C20.GetDbValue());
                qb.AddParam($"C21{i}", item.C21.GetDbValue());
                qb.AddParam($"C22{i}", item.C22.GetDbValue());
                qb.AddParam($"C23{i}", item.C23.GetDbValue());
                qb.AddParam($"C24{i}", item.C24.GetDbValue());
                qb.AddParam($"C25{i}", item.C25.GetDbValue());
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
