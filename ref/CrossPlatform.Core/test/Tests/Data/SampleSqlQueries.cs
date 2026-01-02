using Terranova.CrossPlatform.Core.Abstractions.Data;
using static Terranova.CrossPlatform.Core.Tests.SampleConstants;

namespace Terranova.CrossPlatform.Core.Tests.Data
{
    public static class SampleSqlQueries
    {
        public static void AppendInsertCFGNEGQuery(ITrnQueryBuilder qb)
        {
            qb.Append($"insert into CFGNEG (IDN, PARAM, VALPARAM) values ('{SampleIDN}','{SamplePARAM}','{SampleVALPARAM}')");
        }

        public static string AppendInsertOPEQuery(ITrnQueryBuilder qb)
        {
            var kop = qb.NewId(x => x.Idn(SampleIDN).Sequence("OPE").Size(3).HexFormat(true));

            qb.Append($"insert into OPE (IDN, KOP, DOP, USN, FST) values ('{SampleIDN}','{kop}','{SampleUserName}','{SampleUserName}','Y')");

            return kop;
        }

        public static void AppendSelectOPEQuery(ITrnQueryBuilder qb, string kop)
        {
            qb.Append($"select USN from OPE where IDN = '{SampleIDN}' and KOP ='{kop}'");
        }

        public static void AppendCountOPEQuery(ITrnQueryBuilder qb, string kop)
        {
            qb.Append($"select count(*) from OPE where IDN = '{SampleIDN}' and KOP = '{kop}'");
        }
    }
}
