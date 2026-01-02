using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Auth;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class AuthV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void AuthV1Controller_Login()
        {
            using (var uow = DependencyResolverV1.GetAuthV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    AuthV1Controller controller = new AuthV1Controller(uow).SetupForTest();

                    LoginInfoV1 loginInfo = SampleDto.BuildSampleLoginInfoV1();
                    var result = controller.Login(loginInfo) as TrnWebApiResult<TrnDto>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                    var loggedUser = result.Content.Data.ConvertTo<LoggedUserV1>();
                    AssertTrue(!loggedUser.Token.IsNullOrWhiteSpace());

                    result = controller.ApplicationLogin(loginInfo) as TrnWebApiResult<TrnDto>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                    var loggedApplication = result.Content.Data.ConvertTo<LoggedApplicationV1>();
                    AssertTrue(!loggedApplication.Token.IsNullOrWhiteSpace());

                    loginInfo.Password = "wrongpassword";
                    result = controller.ApplicationLogin(loginInfo) as TrnWebApiResult<TrnDto>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.NotEqual(HttpStatusCode.OK, response.StatusCode);


                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void AuthV1Controller_Load()
        {
            using (var uow = DependencyResolverV1.GetAuthV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    AuthV1Controller controller = new AuthV1Controller(uow).SetupForTest();

                    SampleDto.PerformSampleLogin(uow);

                    var dt1 = DateTime.Now;

                    var result = controller.Load(SampleDto.SampleToken, new TrnSearchSettingsV1()) as TrnWebApiResult<TrnDto>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    var dt2 = DateTime.Now;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    var loggedUser = result.Content.Data.ConvertTo<LoggedUserV1>();

                    AssertTrue(loggedUser.LastAccessDate.HasValue && ((dt2 - loggedUser.LastAccessDate.Value).TotalSeconds <= (dt2 - dt1).TotalSeconds));

                    var lgnKey = TrnModelKey.FromId<LGNKEY>(loggedUser.Id, uow.Encryptor);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"update lgn set fst='{TrnUserStatus.Disabled.GetDbValue()}' where idh='{lgnKey.IDH}' and klgn='{lgnKey.KLGN}'; ");
                    qb.Execute();

                    result = controller.Load(SampleDto.SampleToken, new TrnSearchSettingsV1()) as TrnWebApiResult<TrnDto>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void AuthV1Controller_Logout()
        {
            using (var uow = DependencyResolverV1.GetAuthV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    AuthV1Controller controller = new AuthV1Controller(uow).SetupForTest();

                    SampleDto.PerformSampleLogin(uow);

                    var resultLogout = controller.Logout(SampleDto.SampleToken) as TrnWebApiResult<TrnDto>;
                    var response = resultLogout.ExecuteAsync(CancellationToken.None).Result;
                    // https://www.w3.org/Protocols/rfc2616/rfc2616-sec9.html
                    /* A successful response SHOULD be
                     * 200 (OK) if the response includes an entity describing the status
                     * 202 (Accepted) if the action has not yet been enacted
                     * 204 (No Content) if the action has been enacted but the response does not include an entity
                    */
                    Assert.True((response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.Accepted || response.StatusCode == HttpStatusCode.NoContent));

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "Debug use only")]
        public void AuthV1Controller_LoginMDM()
        {
            using (var uow = DependencyResolverV1.GetAuthV1UnitOfWork(TestContext))
            {
                AuthV1Controller controller = new AuthV1Controller(uow).SetupForTest();

                LoginInfoV1 loginInfo = new LoginInfoV1()
                {
                    Application = "@AMM",
                    AuthenticationKind = TrnAuthenticationKind.Form,
                    UserName = "tammdemo",
                    Password = "Terranova2019!",
                };
                var result = controller.Login(loginInfo) as TrnWebApiResult<TrnDto>;
                HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                string id1 = result.Content.Data.ConvertTo<LoggedUserV1>().Id;

                result = controller.Login(loginInfo) as TrnWebApiResult<TrnDto>;
                response = result.ExecuteAsync(CancellationToken.None).Result;

                string id2 = result.Content.Data.ConvertTo<LoggedUserV1>().Id;

                Assert.Equal(id1, id2);
            }
        }

        //Skip = ""Debug use only")]
        //public void AuthV1Controller_ChangePassword()
        //{
        //    using (var uow = DependencyResolverV1.GetAuthV1UnitOfWork(TestContext))
        //    {
        //        AuthV1Controller controller = new AuthV1Controller(uow).SetupForTest();

        //        var loggedUser = PerformSampleLogin(uow);

        //        controller.Request.Headers.Add(ControllersHelper.TokenHeaderName, loggedUser.Token);

        //        var repoUser = new UserV1DBRepository(uow);
        //        var mockEip = new Mock<IAuthV1Repository>();
        //        var repoOperator = new OperatorV1DBRepository(uow);

        //        var svcUser = new UserV1Service(uow, repoUser, mockEip.Object, repoOperator);
        //        var users = svcUser.Search(new UserV1Filters() { Email = new TrnStringFilter("acallori@terranovasoftware.eu") }, null, new TrnSearchSettingsV1());

        //        var result = controller.ChangePassword("fUloRVxcVXdUXVJQVX8mS3RPfDZcWzgDXF4mHSAMKzIIIA") as TrnApiResult<TrnApiDto>;
        //        var response = result.ExecuteAsync(CancellationToken.None).Result;

        //        Assert.True((response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.Accepted || response.StatusCode == HttpStatusCode.NoContent));
        //    }
        //}
    }
}