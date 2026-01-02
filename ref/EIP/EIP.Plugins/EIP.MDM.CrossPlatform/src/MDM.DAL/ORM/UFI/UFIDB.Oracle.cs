using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM
{
    public static partial class UFIDB
    {
        private static string QueryLoadSearchForOracle(bool coduteFilter, bool addrFilter)
        {
            StringBuilder query = new StringBuilder();

            //TODO: Make in generic for PG and ORA
            query.Append($@"select UFI.*, SINFO.DNE1
                            , (case when (UFI.COG is not null and UFI.NOM is not null and (UFI.FTU = 'P' or (UFI.FTU = 'A' and UFI.RAG is null))) then UFI.NOM || ' ' || UFI.COG else UFI.RAG end) DESCR");

            if (addrFilter)
            {
                //TODO: Make in generic for PG and ORA
                query.Append($@"
                        , (case when STE.KST is null then UTE.IND else ( 
                          (case when CSE.DCOM is null then '' else CSE.DCOM end)  || ';' ||
                          (case when STE.DST is null then '' else STE.DST end)  || ';' ||
	                      (case when UTE.NCN is null then '' else cast(UTE.NCN as VARCHAR2(200)) end)   || ';' ||
	                      (case when UTE.NCA is null then '' else UTE.NCA end) ) end) as ADDR");
            }

            query.AppendLine($" from UFI inner join SINFO on SINFO.IDN = UFI.IDN ");

            if (coduteFilter || addrFilter)
            {
                query.AppendLine($@"
                        inner join UTU on UTU.IDN = UFI.IDN and UTU.KUF = UFI.KUF
                        inner join UTE on UTE.IDN = UTU.IDN and UTE.KUT = UTU.KUT ");

                if (addrFilter)
                {
                    query.AppendLine($@"
                            left join CSE on CSE.IDN = UTE.IDN and CSE.KCOM = UTE.KCOM
                            left join STE on STE.IDN = UTE.IDN and STE.KST = UTE.KST ");
                }
            }

            query.AppendLine($"where 1=1");

            return query.ToString();
        }
    }
}
