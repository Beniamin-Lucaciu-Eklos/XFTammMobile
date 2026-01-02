using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwNotifications;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwNotifications;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNNT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwNotifications;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class SwNotificationServiceTest : MdmNonParallelTester
    {
        [Fact(Skip = "Not Implemented yet")]
        public void ValidateSearchFilters()
        {
            //
        }

        //TODO 
        [Fact(Skip = "test to complete")]
        public void CreateUpdateLoadSearchDelete_ExceptionTest()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var repoNotification = new SwNotificationV1DbRepository() { UnitOfWork = uow };

                    SwNotificationV1Service svcNotification = new SwNotificationV1Service(repoNotification) { UnitOfWork = uow };

                    var settings = new TrnSearchSettingsV1()
                                    .AddProperties(MdmProperty.Id, MdmProperty.Description);

                    //Test Load - #1: Missing Parameter
                    Assert.Throws<TrnMissingParameterException>(() => { TrnDataOutcome<TrnDto> test1 = svcNotification.LoadForApi(null, settings) as TrnDataOutcome<TrnDto>; });

                    //Test Load - #2: SwNotificationV1 not found
                    LGNNT lgnnt = SampleORM.CreateSampleLGNNT(uow);
                    SwNotificationV1 swNotification = SampleDto.BuildSampleSwNotificationV1(lgnnt, uow.Context);
                    Assert.Throws<TrnResourceNotFoundException>(() => { TrnDataOutcome<TrnDto> test1 = svcNotification.LoadForApi(swNotification.Id, settings) as TrnDataOutcome<TrnDto>; });

                    //Test Update - #1: Missing Parameter                    
                    Assert.Throws<TrnMissingParameterException>(() => { svcNotification.Update(null); });

                    swNotification.Id = null;
                    Assert.Throws<TrnMissingParameterException>(() => { svcNotification.Update(swNotification); });

                    inTransaction.Cancel = true;
                });
            }
        }

        //TODO 
        [Fact(Skip = "test to complete")]
        public void CreateUpdateLoadSearchDelete_RunTest()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {


                    inTransaction.Cancel = true;
                });
            }
        }

        private bool NotNullAndEquals(SwNotificationV1 a, SwNotificationV1 b)
        {
            return (a != null && b != null);
        }

        [Fact]
        public void ReplaceAndCreateNotification_Test()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var repoNotification = new SwNotificationV1DbRepository() { UnitOfWork = uow };

                    SwNotificationV1Service svcNotification = new SwNotificationV1Service(repoNotification) { UnitOfWork = uow };

                    //Create LGNTest
                    var lgn1 = LGNDB.Create(new LGN() { IDH = "11", KLGN = "111", KAUTH = "KAUTH1", EML = "test@Test1.it", FST = TrnUserStatus.Enabled, LNG = TrnLanguage.IT }, uow);
                    var lgn2 = LGNDB.Create(new LGN() { IDH = "11", KLGN = "112", KAUTH = "KAUTH2", EML = "test@Test2.it", FST = TrnUserStatus.Enabled, LNG = TrnLanguage.IT }, uow);
                    string UserId1 = lgn1.GetId(uow.Encryptor);
                    string UserId2 = lgn2.GetId(uow.Encryptor);
                    //Setup filter search
                    var filterSearch = new SwNotificationV1Filters()
                    {
                        Area = new TrnEnumArrayFilter<TrnNotificationArea>() { Value = new System.Collections.Generic.List<TrnNotificationArea>() { TrnNotificationArea.Processing } },
                        Detail = new TrnEnumArrayFilter<TrnNotificationDetail>() { Value = new System.Collections.Generic.List<TrnNotificationDetail>() { TrnNotificationDetail.CredentialsExpired } },
                        Read = new TrnBooleanFilter() { Value = false }
                    };
                    var filterSettings = new TrnSearchSettingsV1();

                    //First Notification userID
                    var ni = new NotificationInfoV1()
                    {
                        Detail = TrnNotificationDetail.CredentialsExpired.Wrap(),
                        Message = "Test",
                        PluginCode = "TST",
                        Area = TrnNotificationArea.Processing.Wrap(),
                    };
                    svcNotification.CreateAndDispatch(UserId1, ni,true, null);

                    //First Notification userID2

                    ni = new NotificationInfoV1()
                    {
                        Detail = TrnNotificationDetail.CredentialsExpired.Wrap(),
                        Message = "Test",
                        PluginCode = "TST",
                        Area = TrnNotificationArea.Processing.Wrap(),
                    };
                    svcNotification.CreateAndDispatch(UserId2, ni, true, null);
                    filterSearch.Plugins = new TrnStringArrayFilter("TST");
                    var result = repoNotification.Search( UserId1, filterSearch, filterSettings);
                    AssertTrue(result.Count == 1);
                    result = repoNotification.Search(UserId2, filterSearch, filterSettings);
                    AssertTrue(result.Count == 1);

                    //Second Notification userID
                    ni = new NotificationInfoV1()
                    {
                        Detail = TrnNotificationDetail.CredentialsExpired.Wrap(),
                        Message = "Test",
                        PluginCode = "TST",
                        Area = TrnNotificationArea.Processing.Wrap(),
                    };
                    svcNotification.CreateAndDispatch(UserId1, ni, true, null);
                   
                    result = repoNotification.Search(UserId1, filterSearch, filterSettings);
                    AssertTrue(result.Count == 1);
                    result = repoNotification.Search(UserId2, filterSearch, filterSettings);
                    AssertTrue(result.Count == 1);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}