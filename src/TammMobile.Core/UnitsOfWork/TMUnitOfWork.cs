using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using TammMobile.Core.App;
using TammMobile.Core.Data;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Db;
using TammMobile.Core.Services.Tsm;
using TammMobile.Core.Services.Web;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.MVVM.Events;

namespace TammMobile.Core.UnitsOfWork
{
    public interface ITMUnitOfWork : ITrnMobileUnitOfWork<ITMContext>
    {
        IDeviceValues ProgrammingDeviceValues { get; }

        IDbService DbService { get; }

        IMdmWebApiService MdmWebApiService { get; }

        ITsmService TsmService { get; }

        ISecureStorageRepository SecureStorage { get; }

        Task<TrnTaskOutcome<TrnBoolOutcome>> Waiting(ITrnNavigationService navigationService, string title, string progressDescription, int secondsDuration);
    }

    [TrnDIRegisterService(typeof(ITMUnitOfWork), Lifetime = ServiceLifetime.Transient)]
    public class TMUnitOfWork : TrnMobileUnitOfWork<ITMContext>, ITMUnitOfWork
    {
        private readonly Lazy<IDbService> _svcDb;
        public IDbService DbService => _svcDb.Value;

        private readonly Lazy<IMdmWebApiService> _svcMdmWebApi;
        public IMdmWebApiService MdmWebApiService => _svcMdmWebApi.Value;

        private readonly Lazy<ITsmService> _svcTsm;
        public ITsmService TsmService => _svcTsm.Value;

        private readonly Lazy<ISecureStorageRepository> _repoSecureStorage;
        public ISecureStorageRepository SecureStorage => _repoSecureStorage.Value;

        private readonly Lazy<SubscriptionToken> _appEventSubscriptionToken;

        private readonly Lazy<IDeviceValues> _programmingDeviceValues;

        public TMUnitOfWork(ITMDI<IDbService> svcDb,
                                ITMDI<ITsmService> svcTsm,
                            ITMDI<IMdmWebApiService> svcMdmWebApi,
                                ITMDI<ISecureStorageRepository> repoSecureStorage)
        {
            _svcDb = svcDb.Use(() => this);
            _svcMdmWebApi = svcMdmWebApi.Use(() => this);
            _svcTsm = svcTsm.Use(() => this);

            _repoSecureStorage = repoSecureStorage.Use(() => this);

            _appEventSubscriptionToken = new Lazy<SubscriptionToken>(() => Context.SubscribeAppEvent(payload => ManageApplicationEvents(payload)));

            _programmingDeviceValues = new Lazy<IDeviceValues>(() => new DeviceValues(nameof(_programmingDeviceValues), new DeviceModel(), Logger));
        }

        private void ManageApplicationEvents(TMAppEventPayload payload)
        {
        }

        public override void CheckCurrentUserAndAcquireIt(string operatorCode, string token, string operatorId, string operatorName)
        {
            //nothing to do here
        }

        public Task<TrnTaskOutcome<TrnBoolOutcome>> Waiting(ITrnNavigationService navigationService, string title, string progressDescription, int secondsDuration)
        {
            var outcome = navigationService.ShowProgressAsync(new TrnDelayTask(title, progressDescription, secondsDuration, Logger), this);
            return outcome;
        }

        public IDeviceValues ProgrammingDeviceValues => _programmingDeviceValues.Value;

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
            {
                try
                {
                    if (_appEventSubscriptionToken.IsValueCreated)
                    {
                        Context.UnSubscribeAppEvent(_appEventSubscriptionToken.Value);
                    }
                }
                catch
                {
                    //nothing to do here
                }
            }
        }
    }
}