using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    public class UserRepositoryTest : MdmNonParallelTester
    {
        [Fact]
        public void UserRepositoryV1_AuthAccount()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    UserV1DbRepository repoUser = new UserV1DbRepository() { UnitOfWork = uow };

                    string idn = SampleORM.SampleIDN;
                    string idh = SampleORM.SampleIDH;
                    string koc = SampleORM.SampleKOC;
                    string klgn = SampleORM.SampleKLGN;
                    string kop = SampleORM.SampleKOP;
                    string kauth = SampleORM.SampleKAUTH;

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    switch (uow.Context.Data.Settings.DatabaseKind)
                    {
                        case TrnDatabaseKind.Oracle:
                            qb.Append($"insert into sinfoc (idh, dhie, tyco) values ('{idh}', 'Terranova Holding', 'O')");
                            qb.Execute();

                            qb.Append($"insert into sinfo(IDN, DNE1, IDNEX) select '{idn}', 'Terranova', '{idn}' from dual where not exists(select IDN from SINFO where IDN = '{idn}')");
                            qb.Execute();

                            qb.Append($"insert into sinfoh(idh, idn) select '{idh}', IDN from SINFO");
                            qb.Execute();

                            qb.Append($"insert into opc (idn, koc, appn, typp, doc) select '{idn}', '{koc}', 'W', 'A', 'Owner' from dual");
                            qb.Execute();

                            qb.Append($"insert into ocf (idn, koc, ffu, fab) values('{idn}', '{koc}', 'HADM', 'A')");
                            qb.Execute();

                            qb.Append($"insert into lgn (idh, klgn, nom, cog, eml, usn, psw, dtexp, fst, lng, dtla, pswcnt, kauth, lcper) values ('{idh}', '{klgn}', 'MasterUser', 'Terranova', 'auth@terranovasoftware.eu', 'sistemi', 'JUSTASAMPLEVALUE________________', '20991231','Y','EN','20010101000101',0, '{kauth}', 'HADM')");
                            qb.Execute();

                            qb.Append($"insert into ope(idn, kop, dop, usn, eml, fst, lks, koc, kocw) select '{idn}', '{kop}', 'MasterUser Terranova', 'sistemi', 'auth@terranovasoftware.eu', 'Y', 'G$E', '#0', '{koc}' from dual");
                            qb.Execute();

                            qb.Append($"insert into lgnope(idn, kop, idh, klgn) select '{idn}', '{kop}', '{idh}', '{klgn}' from dual");
                            qb.Execute();
                            break;

                        case TrnDatabaseKind.SqlServer:
                            qb.Append($"insert into sinfoc (idh, dhie, tyco) values ('{idh}', 'Terranova Holding', 'O');" +
                      $"insert into sinfo(IDN, DNE1, IDNEX) select '{idn}', 'Terranova', '{idn}' where not exists(select IDN from SINFO where IDN = '{idn}');" +
                      $"insert into sinfoh(idh, idn) select '{idh}', IDN from SINFO;" +
                      $"insert into opc (idn, koc, appn, typp, doc) select '{idn}', '{koc}', 'W', 'A', 'Owner';" +
                      $"insert into ocf (idn, koc, ffu, fab) values('{idn}', '{koc}', 'HADM', 'A');" +
                      $"insert into lgn (idh, klgn, nom, cog, eml, usn, psw, dtexp, fst, lng, dtla, pswcnt, kauth, lcper) values ('{idh}', '{klgn}', 'MasterUser', 'Terranova', 'auth@terranovasoftware.eu', 'sistemi', 'JUSTASAMPLEVALUE________________', '20991231','Y','EN','20010101000101',0, '{kauth}', 'HADM');" +
                      $"insert into ope(idn, kop, dop, usn, eml, fst, lks, koc, kocw) select '{idn}', '{kop}', 'MasterUser Terranova', 'sistemi', 'auth@terranovasoftware.eu', 'Y', 'G$E', '#0', '{koc}';" +
                      $"insert into lgnope(idn, kop, idh, klgn) select '{idn}', '{kop}', '{idh}', '{klgn}'; ");
                            qb.Execute();
                            break;

                        default:
                            throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                    }

                    string userId = new LGNKEY { IDH = idh, KLGN = klgn, KAUTH = kauth }.GetId(uow.Encryptor);

                    var user = repoUser.Load(userId);

                    AssertTrue(user.SwFeatures.Where(x => x.Code == MdmConstants.TrnPermissionExtendedCode).Count() == 1);
                    AssertTrue(user.SwFeatures.Where(x => x.Code == MdmConstants.AccountPermissionExtendedCode).Count() == 1);

                    qb = uow.CreateQueryBuilder();
                    qb.Append($"update lgn set lcper = null where idh='{idh}' and klgn='{klgn}'");
                    qb.Execute();

                    user = repoUser.Load(userId);

                    AssertTrue(user.SwFeatures?.Count() == 0);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}