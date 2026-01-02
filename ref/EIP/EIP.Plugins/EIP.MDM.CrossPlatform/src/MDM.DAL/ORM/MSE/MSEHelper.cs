using System.Text;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM
{
    public static class MSEHelper
    {
        public static string GetSelectMse_BRAND_MODELForSql()
        {
            StringBuilder query = new StringBuilder();

            query.Append("(case when MSE.MAM is null then MSE.MOM else (case when MSE.MOM is null then MSE.MAM else MSE.MAM + ' ' + MSE.MOM end) end) BRAND_MODEL");

            return query.ToString();
        }

        public static string GetSelectMse_BRAND_MODELForOracle()
        {
            StringBuilder query = new StringBuilder();

            query.Append("(case when MSE.MAM is null then MSE.MOM else (case when MSE.MOM is null then MSE.MAM else MSE.MAM || ' ' || MSE.MOM end) end) BRAND_MODEL");

            return query.ToString();
        }

        public static string GetSelectMseMmu_BRAND_MODEL(bool addMMC)
        {
            StringBuilder query = new StringBuilder();

            query.Append("(case when coalesce(MSE.MAM, MMU.MAM) is null then coalesce(MSE.MOM, MMU.MOM) else (case when coalesce(MSE.MOM, MMU.MOM) is null then coalesce(MSE.MAM, MMU.MAM) else coalesce(MSE.MAM, MMU.MAM) + ' ' + coalesce(MSE.MOM, MMU.MOM) end) end) BRAND_MODEL");

            return query.ToString();
        }

        public static string GetSelectMseMtmKmte_SIZE_CLASSForSql()
        {
            StringBuilder query = new StringBuilder();

            query.Append("(case when MSE.KS = 'E' then (case when KMTE.KTE is null then MTM.TTM else KMTE.CODMTE end) else cast((MSE.CLM * 10) as VARCHAR) end) as SIZE_CLASS");

            return query.ToString();
        }

        public static string GetSelectMseMtmKmte_SIZE_CLASSForOracle()
        {
            StringBuilder query = new StringBuilder();

            query.Append("(case when MSE.KS = 'E' then (case when KMTE.KTE is null then MTM.TTM else KMTE.CODMTE end) else cast((MSE.CLM * 10) as VARCHAR2(100)) end) as SIZE_CLASS");

            return query.ToString();
        }

        public static string GetSelectMseMmuMtmKmte_SIZE_CLASSForSql()
        {
            StringBuilder query = new StringBuilder();

            query.Append(GetSelectMseMmuMtmKmte_SIZE_CLASSWithoutAliasSql());
            query.Append(" as SIZE_CLASS");

            return query.ToString();
        }

        public static string GetSelectMseMmuMtmKmte_SIZE_CLASSWithoutAliasSql()
        {
            StringBuilder query = new StringBuilder();

            query.Append("(case when MSE.KS = 'E' then (case when KMTE.KTE is null then MTM.TTM else KMTE.CODMTE end) else cast((coalesce(MSE.CLM, MMU.CLM) * 10) as VARCHAR) end) ");

            return query.ToString();
        }

        public static string GetSelectMseMmuMtmKmte_SIZE_CLASSForOracle()
        {
            StringBuilder query = new StringBuilder();

            query.Append(GetSelectMseMmuMtmKmte_SIZE_CLASSWithoutAliasForOracle());
            query.Append(" as SIZE_CLASS");

            return query.ToString();
        }

        public static string GetSelectMseMmuMtmKmte_SIZE_CLASSWithoutAliasForOracle()
        {
            StringBuilder query = new StringBuilder();

            query.Append("(case when MSE.KS = 'E' then (case when KMTE.KTE is null then MTM.TTM else KMTE.CODMTE end) else cast((coalesce(MSE.CLM, MMU.CLM) * 10) as VARCHAR2(4000)) end) ");

            return query.ToString();
        }
    }
}