using Moq;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Users.Auth;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class AuthServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void TestLoginV1MockAuthMockUser()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var mockAuth = new Mock<IAuthV1Repository>();

                    LoginInfoV1 sampleLoginInfo = SampleDto.BuildSampleLoginInfoV1();
                    LoginResultV1 sampleLoginResult = SampleDto.BuildSampleLoginResultV1();
                    TokenInfoResultV1 sampleTokenInfoResult = SampleDto.BuildSampleTokenInfoResultV1();

                    mockAuth.Setup(login => login.Login(sampleLoginInfo)).Returns(sampleLoginResult);
                    mockAuth.Setup(tokenInfo => tokenInfo.LoadTokenInfo(SampleDto.SampleToken)).Returns(sampleTokenInfoResult);

                    var mockUser = new Mock<IUserV1Repository>();

                    LoggedUserV1 sampleLoggedUser = SampleDto.BuildSampleLoggedUserV1(uow.Context);
                    mockUser.Setup(load => load.LoadLoggedUser(SampleORM.SampleKAUTH)).Returns(sampleLoggedUser);

                    var mockOperator = new Mock<IOperatorV1Repository>();
                    mockOperator.Setup(load => load.SearchByUser(sampleLoggedUser.Id)).Returns(new List<OperatorV1>());

                    AuthV1Service svcAuth = new AuthV1Service(mockUser.Object, mockAuth.Object, mockOperator.Object)
                    { UnitOfWork = uow };

                    var resultLogin = svcAuth.LoginForApi(sampleLoginInfo) as TrnDataOutcome<TrnDto>;
                    LoggedUserV1 loggedUser = resultLogin.Data.ConvertTo<LoggedUserV1>();

                    Assert.Equal(sampleLoggedUser.Token, loggedUser.Token);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}