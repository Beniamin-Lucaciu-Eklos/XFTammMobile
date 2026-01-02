using Moq;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.AccessLogs;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Users.AccessLogs;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebFrameworkUserAccessLogV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void UserAccessLogV1Service_SearchNoFilters()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var mockAccessLogs = new Mock<IUserAccessLogV1Repository>();
                    var mockRepoUsers = new Mock<IUserV1Repository>();

                    TrnSearchSettingsV1 settings = new TrnSearchSettingsV1();
                    List<UserAccessLogV1> expectedAccessLogs = SampleDto.BuildSampleUserAccessLogsV1();
                    UserAccessLogV1Filters logFilters = new UserAccessLogV1Filters();
                    List<UserV1> expectedUsers = new List<UserV1>()
                    {
                        SampleDto.BuildSampleUserV1(uow.Context)
                    };

                    mockAccessLogs.Setup(x => x.Search(logFilters, settings)).Returns(expectedAccessLogs);
                    mockRepoUsers.Setup(x => x.Search(It.IsAny<UserV1Filters>(), It.IsAny<TrnSearchSettingsV1>())).Returns(expectedUsers);

                    var userAccessLogService = new UserAccessLogV1Service(mockAccessLogs.Object, mockRepoUsers.Object)
                    { UnitOfWork = uow };
                    var actual = userAccessLogService.Search(logFilters, settings);

                    Assert.True(actual != null && actual.Count == 3);
                    for (int i = 0; i < actual.Count; i++)
                    {
                        if (actual[i].LoginResult != TrnLoginResult.Failed)
                            Assert.True(expectedUsers[0].UserName == actual[i].UserName
                                && expectedUsers[0].InternalId == actual[i].InternalId);
                    }
                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void UserAccessLogV1Service_SearchReturnsFailedAttempts()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var mockAccessLogs = new Mock<IUserAccessLogV1Repository>();
                    var mockRepoUsers = new Mock<IUserV1Repository>();

                    TrnSearchSettingsV1 settings = new TrnSearchSettingsV1();
                    List<UserAccessLogV1> expectedAccessLogs = SampleDto.BuildSampleUserAccessLogsV1();
                    UserAccessLogV1Filters logFilters = new UserAccessLogV1Filters();
                    List<UserV1> expectedUsers = new List<UserV1>()
                    {
                        SampleDto.BuildSampleUserV1(uow.Context)
                    };
                    expectedUsers[0].InternalId = "";

                    mockAccessLogs.Setup(x => x.Search(logFilters, settings)).Returns(expectedAccessLogs);
                    mockRepoUsers.Setup(x => x.Search(It.IsAny<UserV1Filters>(), It.IsAny<TrnSearchSettingsV1>())).Returns(expectedUsers);

                    var userAccessLogService = new UserAccessLogV1Service(mockAccessLogs.Object, mockRepoUsers.Object)
                    { UnitOfWork = uow };
                    var actual = userAccessLogService.Search(logFilters, settings);

                    Assert.True(actual.Count == 1);
                    Assert.True(actual[0].LoginResult == TrnLoginResult.Failed);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory]
        [InlineData(TrnFilterMode.NotEqual)]
        [InlineData(TrnFilterMode.Like)]
        [InlineData(TrnFilterMode.EndsWith)]
        [InlineData(TrnFilterMode.StartsWith)]
        [InlineData(TrnFilterMode.Null)]
        [InlineData(TrnFilterMode.NotNull)]
        public void UserAccessLogV1Service_SearchWrongFilterException(TrnFilterMode filterMode)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var mockAccessLogs = new Mock<IUserAccessLogV1Repository>();
                    var mockRepoUsers = new Mock<IUserV1Repository>();

                    TrnSearchSettingsV1 settings = new TrnSearchSettingsV1();
                    List<UserAccessLogV1> expectedAccessLogs = SampleDto.BuildSampleUserAccessLogsV1();
                    UserAccessLogV1Filters logFilters = new UserAccessLogV1Filters()
                    {
                        LoginDate = new TrnDateTimeFilter(),
                    };
                    logFilters.LoginDate.Mode = filterMode;



                    mockAccessLogs.Setup(x => x.Search(logFilters, settings));
                    mockRepoUsers.Setup(x => x.Search(It.IsAny<UserV1Filters>(), It.IsAny<TrnSearchSettingsV1>()));

                    var userAccessLogService = new UserAccessLogV1Service(mockAccessLogs.Object, mockRepoUsers.Object)
                    { UnitOfWork = uow };

                    Assert.Throws<TrnWrongParameterException>(() => userAccessLogService.Search(logFilters, settings));

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
