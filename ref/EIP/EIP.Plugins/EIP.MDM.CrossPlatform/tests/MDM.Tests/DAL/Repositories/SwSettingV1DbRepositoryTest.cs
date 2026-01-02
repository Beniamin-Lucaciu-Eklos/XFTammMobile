using System;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    public class SwSettingV1DbRepositoryTest : MdmNonParallelTester
    {
        [Fact(Skip = "For debug use only")]
        public void QueryForDefaultCommandSettings()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var repo = new SwSettingV1DbRepository() { UnitOfWork = uow };

                Func<string, string> getQuery = (idn) =>
                {
                    StringBuilder str = new StringBuilder();

                    string companyId = new SINFOKEY { IDN = idn }.GetId(uow.Encryptor);
                    var settings = repo.SearchForCompanyDefaultWorkOrderCommandSettings(companyId, true);

                    var cfgnegs = SwSettingV1MappingHelper.MapDefaultWorkOrderCommandSettingsToCFGNEGV1(companyId, settings, uow.Context).Where(x => !x.VALPARAM.IsNullOrEmpty() && x.VALPARAM != "|").ToList();
                    var cfgnegParams = cfgnegs.Select(x => $"'{x.PARAM}'").ToList();

                    str.AppendLine($"if exists(select * from SINFO where idn = '{idn}')");
                    str.AppendLine("begin");
                    str.AppendLine($"delete from CFGNEG where IDN='{idn}' and PARAM in ({cfgnegParams.SafeJoin(",")});");

                    foreach (var cfgneg in cfgnegs)
                    {
                        str.AppendLine($"insert into CFGNEG (IDN, PARAM, VALPARAM) values ('{cfgneg.IDN}','{cfgneg.PARAM}',{cfgneg.VALPARAM.GetParamValue()});");
                    }

                    str.AppendLine("end");
                    str.AppendLine("go");

                    return str.ToString();
                };

                string IdnEdyna = "00D4";
                string IdnVEK = "00J9";
                string IdnSIT = "00JA";
                string IdnMGS = "00JB";
                string IdnMegareti = "001E";

                StringBuilder builder = new StringBuilder();

                builder.AppendLine(getQuery(IdnEdyna));
                builder.AppendLine(getQuery(IdnVEK));
                builder.AppendLine(getQuery(IdnSIT));
                builder.AppendLine(getQuery(IdnMGS));
                builder.AppendLine(getQuery(IdnMegareti));

                string totQUery = builder.ToString();
            }
        }
    }
}
