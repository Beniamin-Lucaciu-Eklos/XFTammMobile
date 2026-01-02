using System.Text;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.UTE
{
    public static class UTEHelper
    {
        public static string GetSelectUte_STREET_NUMBER()
        {
            StringBuilder query = new StringBuilder();

            query.Append("(case when UTE.NCA is null then cast(UTE.NCN as VARCHAR) else cast(UTE.NCN as VARCHAR) + ';' + UTE.NCA end) as STREET_NUMBER");

            return query.ToString();
        }

        public static string GetSelectUte_ROOM()
        {
            StringBuilder query = new StringBuilder();

            query.Append("(case when UTE.NSC is null then UTE.NPI else (case when UTE.NPI is null then UTE.NSC else UTE.NSC + ';' + UTE.NPI end) end) as ROOM");

            return query.ToString();
        }

        public static string GetSelectUte_ADDR()
        {
            StringBuilder query = new StringBuilder();

            query.Append(@"(case when STE.KST is null then UTE.IND else ( 
                      (case when CSE.DCOM is null then '' else CSE.DCOM end) + ';' +
                      (case when STE.DST is null then '' else STE.DST end) + ';' +
                      (case when UTE.NCN is null then '' else cast(UTE.NCN as VARCHAR) end) + ';' +
                      (case when UTE.NCA is null then '' else UTE.NCA end) ) end) as ADDR");

            return query.ToString();
        }

        public static string GetSelectUfiUtu_UnicodeDESCRForSql()
        {
            StringBuilder query = new StringBuilder();

            query.Append("cast((case when UFI.KUF is null then UTU.DUU else (case when (UFI.COG is not null and UFI.NOM is not null and (UFI.FTU = 'P' or (UFI.FTU = 'A' and UFI.RAG is null))) then UFI.NOM + ' ' + UFI.COG else UFI.RAG end) end) as NVARCHAR) DESCR");

            return query.ToString();
        }

        public static string GetSelectUfiUtu_UnicodeDESCRForOracle()
        {
            StringBuilder query = new StringBuilder();

            query.Append("cast((case when UFI.KUF is null then UTU.DUU else (case when (UFI.COG is not null and UFI.NOM is not null and (UFI.FTU = 'P' or (UFI.FTU = 'A' and UFI.RAG is null))) then UFI.NOM || ' ' || UFI.COG else UFI.RAG end) end) as NVARCHAR2(200)) DESCR");

            return query.ToString();
        }
    }
}