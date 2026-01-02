using Prism.Events;
using System;
using System.Threading.Tasks;
using TammMobile.Comm;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Tasks.Dlms.LLSCP.Landis;
using TammMobile.Comm.Tasks.Dlms.Meter;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.App;
using TammMobile.Core.Comm;
using TammMobile.Core.Data;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Db;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.Services.Tsm;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Tests.App;
using TammMobile.Tests.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Data.Sqlite;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Mobile.Core.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace TammMobile.Tests
{
    public class LandisHistoricalTester
    {
        public async Task Landis_QuarterHour_ShouldSuccess()
        {
            var databasePathFileName = "Path.Combine(StorageInfo.DatabasePath.FullPath, Configuration.DatabaseName)";
            var connectionString = $"Data Source={databasePathFileName}";

            var dbSupport = new TrnSqliteSupport(new TrnSQLiteDataSettings()
            {
                ConnectionString = connectionString,
                DatabaseName = "Configuration.DatabaseName",
                MapperBehaviourKind = TrnMapperBehaviourKind.TerranovaMapperBehaviour,
                Dto = TrnDtoSettings.Default
            });

            var user = new TrnMobileUser();
            user.LanguageTag = "en-US";

            var context = new TMContext
                (
                    new Lazy<ITrnMobileUser>(() => user),
                    new Lazy<ITMApplication>(() => new TMApplicationForTests()),
                    new Lazy<ITrnDataSupport>(() => dbSupport),
                    new Lazy<ITrnLogger>(() => TrnLogger.Instance),
                    new Lazy<IEventAggregator>(() => new EventAggregator())
                );

            var dbService = new DbService(
                new TrnDIFactory<IAppSettingsRepository, ITMUnitOfWork>(
                    new Lazy<IAppSettingsRepository>(() => new AppSettingsRepository())),

                 new TrnDIFactory<ISwSettingsRepository, ITMUnitOfWork>(
                     new Lazy<ISwSettingsRepository>(() => new SwSettingsRepository())),

                   new TrnDIFactory<ICompanyRepository, ITMUnitOfWork>(
                       new Lazy<ICompanyRepository>(() => new CompanyRepository())),

                   new TrnDIFactory<IUsersRepository, ITMUnitOfWork>(
                       new Lazy<IUsersRepository>(() => new UsersRepository())),

                   new TrnDIFactory<IWorkForceActivitiesRepository, ITMUnitOfWork>(
                       new Lazy<IWorkForceActivitiesRepository>(() => new WorkForceActivitiesRepository())),

                    new TrnDIFactory<ISwFeatureRepository, ITMUnitOfWork>(
                        new Lazy<ISwFeatureRepository>(() => new SwFeatureRepository())),

                    new TrnDIFactory<IFirmwareVersionRepository, ITMUnitOfWork>(
                        new Lazy<IFirmwareVersionRepository>(() => new FirmwareVersionRepository())),

                    new TrnDIFactory<IHesPluginRepository, ITMUnitOfWork>(
                        new Lazy<IHesPluginRepository>(() => new HesPluginRepository())),

                    new TrnDIFactory<IDeviceQuarterHourLoadProfilesRawDataRepository, ITMUnitOfWork>(
                        new Lazy<IDeviceQuarterHourLoadProfilesRawDataRepository>(
                            () => new DeviceQuarterHourLoadProfilesRawDataRepository())),

                    new TrnDIFactory<IDeviceReadingsRawDataRepository, ITMUnitOfWork>(
                        new Lazy<IDeviceReadingsRawDataRepository>(() =>
                        new DeviceReadingsRawDataRepository())),

                    new TrnDIFactory<IDeviceEventsRawDataRepository, ITMUnitOfWork>(
                        new Lazy<IDeviceEventsRawDataRepository>(() =>
                        new DeviceEventsRawDataRepository())),

                    new TrnDIFactory<IWorkForceDataReadingActivityRepository, ITMUnitOfWork>(
                        new Lazy<IWorkForceDataReadingActivityRepository>(
                            () => new WorkForceDataReadingActivityRepository())),

                    new TrnDIFactory<IMassiveWorkForceDataReadingOrderRepository, ITMUnitOfWork>(
                        new Lazy<IMassiveWorkForceDataReadingOrderRepository>(
                            () => new MassiveWorkForceDataReadingOrderRepository())),

                    new TrnDIFactory<IDbSchemaRepository, ITMUnitOfWork>(
                        new Lazy<IDbSchemaRepository>(() => new DbSchemaRepository()))
                 );

            var svcDb = new TrnDIFactory<IDbService, ITMUnitOfWork>(new Lazy<IDbService>(() => dbService));
            var svcTsm = new TrnDIFactory<ITsmService, ITMUnitOfWork>(
                                 new Lazy<ITsmService>(() => new TsmService()));
            var repoMdmWebApi = new MdmWebApiFactory(new Lazy<IMdmWebApiRepository>(
                                 () => new MdmWebApiRepository()));
            var repoSecureStorage = new TrnDIFactory<ISecureStorageRepository, ITMUnitOfWork>(
                                new Lazy<ISecureStorageRepository>(() => new SecureStorageRepository()));

            var unitOfWork = new TMDeviceUnitOfWork(context, svcDb, svcTsm, repoMdmWebApi,
                repoSecureStorage);

            unitOfWork.Name = nameof(LandisDeviceActivityPerformerViewModel);
            unitOfWork.Context.SwitchStage(TMStageKind.GMEStandalone, TammMobileHandHeldRequestSource.StandAlone);

            var landisDeviceViewModel = new LandisDeviceActivityPerformerViewModel(unitOfWork);

            IDeviceActivity activity = landisDeviceViewModel.Activity;
            var opeCurrent = activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DLE_R);

            var commUnitOfWork = new CommUnitOfWork(landisDeviceViewModel.UnitOfWork.Context,
                svcDb, svcTsm, repoMdmWebApi, repoSecureStorage,
                new Lazy<IPhysicalLayer>(() => new PhysicalLayer(new PhysicalConnectionSettings(), unitOfWork.Logger)));

            var device = new TMDevice(new LandisGyrZMDDeviceModel(), commUnitOfWork.Logger);

            //device.SerialNumber.SetValue("LGZ50973315");
            //device.FirmwareVersion.SetValue("B32");

            var adapter = new DLMSDeviceAdapter(device, commUnitOfWork);

            var taskHistoricalDataDownload = new HistoricalDataDownloadForMeterEEDLMSActivityTask(adapter,
                activity);

            var downloader = new QuarterHourlyLoadProfileCaptureObjectsForLandisGyrZMDDownloader(taskHistoricalDataDownload, opeCurrent);

            await downloader.DoItAsync().ConfigureAwait(false);

        }
    }
}
