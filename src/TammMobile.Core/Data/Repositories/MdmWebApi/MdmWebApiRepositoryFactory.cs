using System;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Core.Users;

namespace TammMobile.Core.Data.Repositories.MdmWebApi;

public interface IMdmWebApiRepositoryFactory
{
    Lazy<IMdmWebApiRepository> Use(Func<string> baseAddress, Func<string> eipMode, Func<TimeSpan> timeout, Func<ITrnMobileUser> user, Func<ITMUnitOfWork> parent);
}

public class MdmWebApiRepositoryFactory : IMdmWebApiRepositoryFactory
{
    public Lazy<IMdmWebApiRepository> Use(Func<string> baseAddress, Func<string> eipMode, Func<TimeSpan> timeout, Func<ITrnMobileUser> user, Func<ITMUnitOfWork> parent)
    {
        return new Lazy<IMdmWebApiRepository>(() =>
        {
            IMdmWebApiRepository repository;
#if !DEBUG_TEST_FEATURES
            repository = new MdmWebApiRepository();
#else
            repository = new MdmWebApiRepositoryFake();
#endif
            repository.Use(parent());

            var settings = repository.Settings;
            settings.BaseAddress = baseAddress;
            settings.EipMode = eipMode;
            settings.Timeout = timeout;
            settings.User = user;
            settings.HttpMessageHandler = () => parent().Context.Application.PlatformService.RetrieveHttpMessageHandler();

            return repository;
        });
    }
}
