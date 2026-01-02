//using System.Threading;
//using TammMobile.Core;
//using TammMobile.Core.App;
//using TammMobile.Core.Data;
//using TammMobile.Core.Services.Configuration;
//using Terranova.CrossPlatform.Core.Abstractions.Tap;
//using Xunit;

//namespace TammMobile.Tests.Core.Devices
//{
//    public class ActivityTests : IExclusiveAccessConsumer
//    {
//        public string ExclusiveAccessCaller { get { return "TESTER"; } }

//        public TimeSpan? ExclusiveAccessTimeout => TimeSpan.MaxValue;

//        public bool ExclusiveAccessSilently { get { return false; } }

//        public ManualResetEvent ExclusiveAccessQueryCancel { get; private set; }

//        [Fact()]
//        public async void TestTMDeviceActivityTaskBaseForDlms()
//        {
//            try
//            {



//                //#if WINDOWS_UWP
//                //                await TammMobile.App.Init(false, Windows.Storage.ApplicationData.Current.LocalFolder.Path);
//                //                var initializer = new UWP.UwpInitializer();
//                //#else
//                //                await TammMobile.App.Init(false,Android.OS.Environment.ExternalStorageDirectory.AbsolutePath);
//                //                var initializer = new TammMobile.Droid.AndroidInitializer();
//                //#endif

//                //                ITMApplication app = new TammMobile.App(initializer);

//                //                app.DependencyResolver.RegisterType<ITrnNavigationService, PageNavigationServiceMock>();

//                //                var context = new Lazy<ITMContext>(() => TMAppInitializer.BuildContext(app));

//                //                app.DependencyResolver.RegisterFactory<ITMContext>(c => context.Value);

//                //                _uow = app.DependencyResolver.Resolve<IConfigurationUnitOfWork>();

//                //                //DeviceConnectorPageViewModel vmConnector = new DeviceConnectorPageViewModel(app.NavigationService);
//                //                //vmConnector.Initialize(new NavigationParameters());

//                //                //var identifyReason = IdentifyReason.Detect;
//                //                //SequenceModelParam smpRead = SequenceModelParam.SequenceDefault;

//                //                //await vmConnector.IdentifyDeviceAsync(identifyReason, smpRead);

//                //                await _uow.DbService.LoadAndConsolidateConfigurationAsync();

//                //                ITrnQueryBuilder qb = _uow.CreateQueryBuilder();
//                //                var tblProfileFeaturesExists = await qb.QueryTableExistsAsync("ProfileFeatures");
//                //                Assert.True(tblProfileFeaturesExists);

//                //                int expectedRowsCount = 20;
//                //                await _uow.DbService.SyncProfileFeaturesAsync("0001", Enumerable.Range(0, expectedRowsCount).Select(x => new SwFeatureBaseInfoV1 { Code = $"Code for 0001-{x}" }));

//                //                qb.Append("select count(*) from ProfileFeatures");
//                //                var profileFeaturesCount = await qb.ExecuteScalarAsync<int>();
//                //                Assert.Equal(expectedRowsCount, profileFeaturesCount);

//                //var taskWrite = TMDeviceActivityTaskFactory.Create(activity, holder.Session.Adapter);
//            }
//            catch
//            {
//            }

//            //
//            Assert.True(true);
//        }

//        IConfigurationUnitOfWork _uow;

//        ITMContext _context;

//        private static ITMContext BuildContext(ITMApplication application, string databasePathFileName)
//        {
//            var databaseName = application.Initializer.DatabaseName;
//            //var databasePathFileName = Path.Combine(application.StorageInfo.DatabasePath.FullPath, databaseName);
//            var connectionString = $"Data Source={databasePathFileName}";

//            var dataContext = new TMDataContext(connectionString, databaseName);
//            var context = new TMContext(application, dataContext);

//            return context;
//        }
//    }
//}
