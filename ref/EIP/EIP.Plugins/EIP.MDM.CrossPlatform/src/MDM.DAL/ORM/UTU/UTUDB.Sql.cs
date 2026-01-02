using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.UTU
{
    public static partial class UTUDB
    {
        private static string QueryLoadSearchForSql()
        {
            return $@"select UTU.IDN, UTU.KUU, UTU.KUT, UTU.KUF, UTU.DTIN, UTU.DTEN
	                , coalesce(UFI.CODUFI, UTU.CODUU) as CODUU, coalesce(UFI.RAG, UTU.DUU) as DUU, coalesce(UFI.TEL, UTU.TEL) as TEL
	                , coalesce(UFI.CF, UTU.UCF) as UCF, coalesce(UFI.NOM, UTU.NOM) as NOM, coalesce(UFI.COG, UTU.COG) as COG
	                , cast((case when UFI.KUF is null then UTU.DUU else (case when (UFI.COG is not null and UFI.NOM is not null and (UFI.FTU = 'P' or (UFI.FTU = 'A' and UFI.RAG is null))) then UFI.NOM + ' ' + UFI.COG else UFI.RAG end) end) as NVARCHAR) DESCR	
	                , UFI.FST, UFI.FTU, UFI.EML, UFI.NTE, coalesce(UFI.DTIN, UTU.DTIN) as REGISTER_DATE   
	                , UTE.CODUTE, coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE, SINFO.DNE1
	                from UTU
                    inner join SINFO on SINFO.IDN = UTU.IDN
	                inner join UTE on UTE.IDN = UTU.IDN and UTE.KUT = UTU.KUT
	                left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP
	                left join UFI on UFI.IDN = UTE.IDN and UFI.KUF = UTU.KUF  
	                where 1=1";
        }
    }
}
