using Moq;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Users;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Operators;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users.Auth;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class UserServiceTest : MdmNonParallelTester
    {
        [Fact(Skip = "test to complete")]
        public void CreateUpdateLoadSearchDelete_ExceptionTest()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var repoUser = new UserV1DbRepository() { UnitOfWork = uow };
                    var mockEip = new Mock<IAuthV1Repository>();
                    var repoOperator = new OperatorV1DbRepository() { UnitOfWork = uow };
                    var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };

                    UserV1Service svcUser = new UserV1Service(repoUser, mockEip.Object, repoCompanies, repoOperator) { UnitOfWork = uow };

                    var settings = new TrnSearchSettingsV1()
                                    .AddProperties(MdmProperty.Id, MdmProperty.Description);

                    //Test Load - #1: Missing Parameter
                    Assert.Throws<TrnMissingParameterException>(() => { TrnDataOutcome<TrnDto> test1 = svcUser.LoadForApi(null, settings) as TrnDataOutcome<TrnDto>; });

                    //Test Load - #2: UserV1 not found
                    Assert.Throws<TrnResourceNotFoundException>(() => { TrnDataOutcome<TrnDto> test1 = svcUser.LoadForApi(SampleDto.BuildSampleUserV1(uow.Context).Id, settings) as TrnDataOutcome<TrnDto>; });

                    //Test Update - #1: Missing Parameter

                    Assert.Throws<TrnMissingParameterException>(() => { svcUser.Update(null); });

                    UserV1 user = SampleDto.BuildSampleUserV1(uow.Context);
                    user.Id = null;
                    Assert.Throws<TrnMissingParameterException>(() => { svcUser.Update(user); });

                    user = SampleDto.BuildSampleUserV1(uow.Context);
                    user.UserName = null;
                    Assert.Throws<TrnMissingParameterException>(() => { svcUser.Update(user); });

                    user = SampleDto.BuildSampleUserV1(uow.Context);
                    user.Email = null;
                    Assert.Throws<TrnMissingParameterException>(() => { svcUser.Update(user); });

                    user = SampleDto.BuildSampleUserV1(uow.Context);
                    user.CompanyProfile = null;
                    Assert.Throws<TrnMissingParameterException>(() => { svcUser.Update(user); });

                    user = SampleDto.BuildSampleUserV1(uow.Context);
                    user.CompanyProfile.Id = null;
                    Assert.Throws<TrnMissingParameterException>(() => { svcUser.Update(user); });

                    user = SampleDto.BuildSampleUserV1(uow.Context);
                    user.Operators[0].Id = null;
                    Assert.Throws<TrnMissingParameterException>(() => { svcUser.Update(user); });

                    //Test Create - #1: Missing Parameter
                    Assert.Throws<TrnMissingParameterException>(() => { svcUser.Create(null); });

                    UserExtendedV1 userEx = SampleDto.BuildSampleUserExtendedV1(uow.Context);
                    Assert.Throws<TrnWrongParameterException>(() => { svcUser.Create(userEx); });

                    userEx = SampleDto.BuildSampleUserExtendedV1(uow.Context);
                    userEx.UserName = null;
                    Assert.Throws<TrnMissingParameterException>(() => { svcUser.Create(userEx); });

                    userEx = SampleDto.BuildSampleUserExtendedV1(uow.Context);
                    userEx.Email = null;
                    Assert.Throws<TrnMissingParameterException>(() => { svcUser.Create(userEx); });

                    userEx = SampleDto.BuildSampleUserExtendedV1(uow.Context);
                    userEx.FirstName = null;
                    Assert.Throws<TrnMissingParameterException>(() => { svcUser.Create(userEx); });

                    userEx = SampleDto.BuildSampleUserExtendedV1(uow.Context);
                    userEx.LastName = null;
                    Assert.Throws<TrnMissingParameterException>(() => { svcUser.Create(userEx); });

                    userEx = SampleDto.BuildSampleUserExtendedV1(uow.Context);
                    userEx.AuthenticationKinds = null;
                    Assert.Throws<TrnMissingParameterException>(() => { svcUser.Create(userEx); });

                    userEx = SampleDto.BuildSampleUserExtendedV1(uow.Context);
                    userEx.CompanyProfile = null;
                    Assert.Throws<TrnMissingParameterException>(() => { svcUser.Create(userEx); });

                    userEx = SampleDto.BuildSampleUserExtendedV1(uow.Context);
                    userEx.CompanyProfile.Id = null;
                    Assert.Throws<TrnMissingParameterException>(() => { svcUser.Create(userEx); });

                    //Test Delete - #1: Missing Parameter
                    Assert.Throws<TrnMissingParameterException>(() => { var rows = svcUser.Delete(null); });

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void CreateUpdateLoadSearchDelete_RunTest()
        {
            using (var uow = DependencyResolverV1.GetCompanyProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    uow.Context.User.CompanyProfileKind = MdmCompanyProfileKind.Owner;

                    UserV1 user = SampleDto.BuildSampleUserV1(uow.Context);
                    user.SwFeatures = null;
                    user.Language = TrnLanguage.IT.Wrap(uow.Context);
                    user.Email = "ut@terranovasoftware.eu";
                    user.UserName = "ut";

                    if (user.Email.IsNullOrWhiteSpace())
                        Assert.True(false, "Inconsistent test UserV1");

                    string eipToken = uow.Context.User.Token;
                    string eipUsercode = SampleORM.SampleKAUTH;
                    string eipUsername = string.Empty;
                    var eipAuthInfo = new AuthInfoV1
                    {
                        InternalId = eipUsercode,
                        Email = user.Email,
                        AuthenticationKinds = new TrnEnumCollection<TrnAuthenticationKind>(uow.Context, TrnAuthenticationKind.ActiveDirectory, TrnAuthenticationKind.Form),
                        AllowedAuthenticationKinds = new TrnEnumCollection<TrnAuthenticationKind>(uow.Context, TrnAuthenticationKind.ActiveDirectory, TrnAuthenticationKind.Form),
                        UserName = user.UserName,
                    };
                    var mockEip = new Mock<IAuthV1Repository>();
                    //Mock Eip for only MdmAuthenticationKind.ActiveDirectory
                    mockEip.Setup(load => load.FindUserCode(eipToken, user.Email)).Returns(eipUsercode);
                    mockEip.Setup(load => load.IsFormAuthenticationActiveForUser(eipToken, eipUsercode, ref eipUsername)).Returns(false);
                    mockEip.Setup(load => load.LoadAuthInfoByEmail(eipToken, user.Email)).Returns(eipAuthInfo);
                    mockEip.Setup(load => load.LoadAuthInfo(eipToken, eipUsercode)).Returns(eipAuthInfo);

                    var repoUser = new UserV1DbRepository() { UnitOfWork = uow };
                    var repoOperator = new OperatorV1DbRepository() { UnitOfWork = uow };
                    var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                    UserV1Service svcUser = new UserV1Service(repoUser, mockEip.Object, repoCompanies, repoOperator) { UnitOfWork = uow };

                    //Test #1: Create
                    CompanyProfileV1DbRepository repoCompanyProfiles = new CompanyProfileV1DbRepository() { UnitOfWork = uow };
                    CompanyProfileV1Service svcCompany = new CompanyProfileV1Service(repoCompanyProfiles, repoCompanies) { UnitOfWork = uow };
                    CompanyProfileV1 companyProfile = SampleDto.BuildSampleCompanyProfileV1(uow.Context);

                    foreach (var company in companyProfile.LinkedCompanies)
                        repoCompanies.Create(company);
                    var cp = repoCompanyProfiles.Create(companyProfile);
                    user.CompanyProfile = cp;
                    UserExtendedV1 userEx = new UserExtendedV1(user);
                    userEx.AuthenticationKinds = new TrnEnumCollection<TrnAuthenticationKind>(uow.Context, TrnAuthenticationKind.ActiveDirectory);
                    var userSaved = svcUser.Create(userEx).Data;
                    userEx.Id = userSaved.Id;
                    user.Id = userSaved.Id;
                    if (!NotNullAndEquals(userEx, userSaved))
                        Assert.True(false, "Create UserV1 failed!");

                    //Test #2: Update
                    //(!!!) No Update Username 
                    user.Language = TrnLanguage.EN.Wrap(uow.Context);
                    user.SwFeatures = new List<Abstractions.V1.SwFeatures.SwFeatureV1>();
                    string permissionCode = MdmConstants.AccountPermissionExtendedCode;
                    user.SwFeatures.Add(new Abstractions.V1.SwFeatures.SwFeatureV1 { Code = permissionCode });

                    var updatedUser = svcUser.Update(user).Data;
                    if (!NotNullAndEquals(user, updatedUser))
                        Assert.True(false, "Update UserV1 failed");

                    var settings = new TrnSearchSettingsV1();

                    //Test #3: Load
                    var resultLoad = svcUser.LoadForApi(user.Id, settings) as TrnDataOutcome<TrnDto>;

                    UserV1 loadedUser = resultLoad.Data.ConvertTo<UserV1>();

                    if (!NotNullAndEquals(user, loadedUser))
                        Assert.True(false, "UserV1 is not equal to UserV1 in DB");

                    //Test #4: Search by firstname
                    var filters = new UserV1Filters()
                    {
                        FirstName = new TrnStringFilter(user.FirstName)
                    };

                    Assert.True(svcUser.Search(false, filters, settings).Any(x => NotNullAndEquals(user, x)), "UserV1 was not found by Search method");

                    //Test #5: Delete
                    if (svcUser.Delete(user.Id).Data != 1)
                        Assert.True(false, "Delete UserV1 failed");

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void GetUsersByXPermission_RunTest()
        {
            using (var uow = DependencyResolverV1.GetUserV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var users = uow.UserV1Service.SearchForApi(new UserV1Filters() { SwFeatureCode = new TrnStringFilter() { Value = "EALC" } }, new TrnSearchSettingsV1());
                    Assert.True(users.Data.Count > 0 && users.Data.Where(tt => tt.ConvertTo<UserV1>().Email == "auth@terranovasoftware.eu").ToList().Count == 1);
                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void UpdateDelete_AuthAccount()
        {
            using (var uow = DependencyResolverV1.GetCompanyProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    uow.Context.User.CompanyProfileKind = MdmCompanyProfileKind.Owner;

                    string idn = SampleORM.SampleIDN;
                    string idh = SampleORM.SampleIDH;
                    string koc = SampleORM.SampleKOC;
                    string klgn = SampleORM.SampleKLGN;
                    string kop = SampleORM.SampleKOP;
                    string kauth = SampleORM.SampleKAUTH;
                    string email = "auth@terranovasoftware.eu";

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"insert into sinfoc (idh, dhie, tyco) values ('{idh}', 'Terranova Holding', 'O');" +
                        $"insert into sinfo(IDN, DNE1, IDNEX) select '{idn}', 'Terranova', '{idn}' where not exists(select IDN from SINFO where IDN = '{idn}');" +
                        $"insert into sinfoh(idh, idn) select '{idh}', IDN from SINFO;" +
                        $"insert into opc (idn, koc, appn, typp, doc) select '{idn}', '{koc}', 'W', 'A', 'Owner';" +
                        $"insert into ocf (idn, koc, ffu, fab) values('{idn}', '{koc}', 'HADM', 'A');" +
                        $"insert into lgn (idh, klgn, nom, cog, eml, usn, psw, dtexp, fst, lng, dtla, pswcnt, kauth, lcper) values ('{idh}', '{klgn}', 'MasterUser', 'Terranova', 'auth@terranovasoftware.eu', 'sistemi', 'JUSTASAMPLEVALUE________________', '20991231','Y','EN','20010101000101',0, '{kauth}', 'HADM');" +
                        $"insert into ope(idn, kop, dop, usn, eml, fst, lks, koc, kocw) select '{idn}', '{kop}', 'MasterUser Terranova', 'sistemi', '{email}', 'Y', 'G$E', '#0', '{koc}';" +
                        $"insert into lgnope(idn, kop, idh, klgn) select '{idn}', '{kop}', '{idh}', '{klgn}'; ");
                    qb.Execute();

                    string userId = new LGNKEY { IDH = idh, KLGN = klgn, KAUTH = kauth }.GetId(uow.Encryptor);

                    var eipAuthInfo = new AuthInfoV1
                    {
                        InternalId = kauth,
                        Email = email,
                        AuthenticationKinds = new TrnEnumCollection<TrnAuthenticationKind>(uow.Context, TrnAuthenticationKind.ActiveDirectory, TrnAuthenticationKind.Form),
                        AllowedAuthenticationKinds = new TrnEnumCollection<TrnAuthenticationKind>(uow.Context, TrnAuthenticationKind.ActiveDirectory, TrnAuthenticationKind.Form),
                        UserName = "auth",
                    };
                    string eipToken = uow.Context.User.Token;
                    var mockEip = new Mock<IAuthV1Repository>();
                    mockEip.Setup(load => load.LoadAuthInfo(eipToken, kauth)).Returns(eipAuthInfo);

                    var repoUser = new UserV1DbRepository() { UnitOfWork = uow };
                    var repoOperator = new OperatorV1DbRepository() { UnitOfWork = uow };
                    var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                    UserV1Service svcUser = new UserV1Service(repoUser, mockEip.Object, repoCompanies, repoOperator) { UnitOfWork = uow };

                    var authUser = (svcUser.LoadForApi(userId, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDto>).Data.ConvertTo<UserV1>();

                    AssertTrue(authUser.SwFeatures?.Count() > 0);

                    string originLastName = authUser.LastName;
                    string requestedLastName = originLastName + "x";
                    string kop2 = "XXX";
                    string dop2 = "DOP2";
                    qb.Append($"insert into ope(idn, kop, dop, usn, eml, fst, lks, koc, kocw) select '{idn}', '{kop2}', '{dop2}', 'dop2', 'dop2@terranovasoftware.eu', 'Y', 'G$E', '#0', '{koc}';");
                    qb.Execute();

                    var newOpe = repoOperator.Load(new OPEKEY { IDN = idn, KOP = kop2 }.GetId(uow.Encryptor));
                    authUser.Operators = new List<OperatorV1> { newOpe };
                    authUser.LastName = requestedLastName;

                    var updatedAuth = svcUser.Update(authUser).Data;

                    AssertTrue(updatedAuth.LastName == originLastName);
                    AssertTrue(updatedAuth.Operators.Where(x => x.Id == newOpe.Id).Count() == 1);

                    Assert.Throws<TrnUnauthorizedResourceException>(() => { svcUser.Delete(userId); });

                    inTransaction.Cancel = true;
                });
            }
        }


        [Fact]
        public void VerifyLoggedUserContext()
        {
            using (var uow = DependencyResolverV1.GetCompanyProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var mockEip = new Mock<IAuthV1Repository>();
                    var repoUser = new UserV1DbRepository() { UnitOfWork = uow };
                    var repoOperator = new OperatorV1DbRepository() { UnitOfWork = uow };
                    var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                    UserV1Service svcUser = new UserV1Service(repoUser, mockEip.Object, repoCompanies, repoOperator) { UnitOfWork = uow };

                    var user = svcUser.Search(true, new UserV1Filters() { Email = new TrnStringFilter(uow.Context.User.Email) }, new TrnSearchSettingsV1()).FirstOrDefault();

                    AssertTrue(user.Email == uow.Context.User.Email && user.CompanyProfile.Id == uow.Context.User.CompanyProfileId && user.CompanyProfile.Kind.Value.Value == uow.Context.User.CompanyProfileKind);
                });
            }
        }

        [Fact(Skip = "Debug use only")]
        public void ResetPassword()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var loggedUser = SampleDto.PerformSampleLogin(uow);

                var repoUser = new UserV1DbRepository() { UnitOfWork = uow };
                var auth = new AuthV1EIPRepository() { UnitOfWork = uow };
                var repoOperator = new OperatorV1DbRepository() { UnitOfWork = uow };
                var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };

                UserV1Service svcUser = new UserV1Service(repoUser, auth, repoCompanies, repoOperator)
                { UnitOfWork = uow };

                var users = svcUser.Search(false, new UserV1Filters() { Email = new TrnStringFilter("acallori@terranovasoftware.eu") }, new TrnSearchSettingsV1());

                var result = svcUser.ResetPassword(users.First().Id);

                Assert.True(result.Info.Status == TrnDataOutcomeStatus.Success);
            }
        }

        [Fact(Skip = "Debug use only")]
        public void ChangeUsername()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var loggedUser = SampleDto.PerformSampleLogin(uow);

                var repoUser = new UserV1DbRepository() { UnitOfWork = uow };
                var auth = new AuthV1EIPRepository() { UnitOfWork = uow };
                var repoOperator = new OperatorV1DbRepository() { UnitOfWork = uow };
                var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };

                UserV1Service svcUser = new UserV1Service(repoUser, auth, repoCompanies, repoOperator)
                { UnitOfWork = uow };

                var users = svcUser.Search(false, new UserV1Filters() { Email = new TrnStringFilter("acallori@terranovasoftware.eu") }, new TrnSearchSettingsV1());

                var result = svcUser.ChangePassword(new UserPasswordEditV1() { Id = users.First().Id, NewPassword = "", CurrentPassword = "" });

                Assert.True(result.Info.Status == TrnDataOutcomeStatus.Success);
            }
        }

        [Fact(Skip = "Debug use only")]
        public void UserWorkFlow()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    UserV1 user = SampleDto.BuildSampleUserV1(uow.Context);
                    user.SwFeatures = null;
                    user.Email = "acallori@terranovasoftware.eu";
                    user.Language = TrnLanguage.IT.Wrap(uow.Context);
                    user.CompanyProfile.Id = uow.Context.User.CompanyProfileId;
                    user.UserName = "acallori";

                    var loggedUser = SampleDto.PerformSampleLogin(uow);
                    uow.Context.User.Token = loggedUser.Token;

                    var repoUser = new UserV1DbRepository() { UnitOfWork = uow };
                    var auth = new AuthV1EIPRepository() { UnitOfWork = uow };
                    var repoOperator = new OperatorV1DbRepository() { UnitOfWork = uow };
                    var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };

                    UserV1Service svcUser = new UserV1Service(repoUser, auth, repoCompanies, repoOperator)
                    { UnitOfWork = uow };

                    var createdDto = svcUser.Create(user).Data;

                    var resultAuthInfo = svcUser.LoadForAuthInfoApi(user.Email, new TrnSearchSettingsV1());


                    createdDto.Language = TrnLanguage.EN.Wrap(uow.Context);
                    var updatedDto = svcUser.Update(createdDto);

                    var usernameInfo = new UserUsernameEditV1 { Id = createdDto.Id, NewUsername = "acallorinewuser" };
                    var resultChangeUsername = svcUser.ChangeUsername(usernameInfo);

                    var passwordInfo = new UserPasswordEditV1 { Id = createdDto.Id, CurrentPassword = "XXXXX", NewPassword = "YYYYY" };
                    var resultChangePassword = svcUser.ChangePassword(passwordInfo);

                    svcUser.ResetPassword(createdDto.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void TestAuthInfo()
        {
            using (var uow = DependencyResolverV1.GetAuthV1UnitOfWork(TestContext))
            {
                var loggedUser = SampleDto.PerformSampleLogin(uow);

                var repoUser = new UserV1DbRepository() { UnitOfWork = uow };
                var auth = new AuthV1EIPRepository() { UnitOfWork = uow };
                var repoOperator = new OperatorV1DbRepository() { UnitOfWork = uow };
                var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };

                UserV1Service svcUser = new UserV1Service(repoUser, auth, repoCompanies, repoOperator)
                { UnitOfWork = uow };

                uow.Context.User.Token = loggedUser.Token;

                string email = "auth@terranovasoftware.eu";

                var authInfo = svcUser.LoadForAuthInfoApi(email, new TrnSearchSettingsV1()).Data.ConvertTo<UserAuthInfoV1>();

                AssertTrue(!authInfo.Id.IsNullOrWhiteSpace());
                AssertTrue(!authInfo.AuthInfo.InternalId.IsNullOrWhiteSpace());
                Validate(authInfo.AuthInfo.Email, email);
                AssertTrue(authInfo.AuthInfo.AuthenticationKinds.Count() >= 1);
                AssertTrue(authInfo.AuthInfo.AllowedAuthenticationKinds.Count() >= authInfo.AuthInfo.AuthenticationKinds.Count());
            }
        }


        private bool NotNullAndEquals(UserV1 a, UserV1 b)
        {
            var swCodesA = !a.SwFeatures.IsNullOrEmpty() ? a.SwFeatures.Select(x => x.Code).ToList() : new List<string>();
            var swCodesB = !b.SwFeatures.IsNullOrEmpty() ? b.SwFeatures.Select(x => x.Code).ToList() : new List<string>();

            return (a != null && b != null &&
                a.Id == b.Id &&
                a.UserName == b.UserName &&
                a.FirstName == b.FirstName &&
                a.LastName == b.LastName &&
                a.Email == b.Email &&
                a.Language.Value == b.Language.Value &&
                a.Status.Value == b.Status.Value &&
                swCodesA.Count() == swCodesB.Count() &&
                swCodesA.Where(x => !swCodesB.Contains(x)).Count() == 0 &&
                swCodesB.Where(x => !swCodesA.Contains(x)).Count() == 0);
        }
    }
}