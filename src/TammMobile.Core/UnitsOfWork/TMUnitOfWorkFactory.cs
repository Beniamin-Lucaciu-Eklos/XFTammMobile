using System;
using TammMobile.Core.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace TammMobile.Core.UnitsOfWork;

public interface ITMUnitOfWorkFactory<TUnitOfWork> : ITrnUnitOfWorkFactory<TMDataSupportOptionsBuilder,
                                                                            ITMContext,
                                                                            TMContextSettings,
                                                                            TMContextBuilder,
                                                                            TMUnitOfWorkSettings,
                                                                            TUnitOfWork,
                                                                            TMUnitOfWorkSettingsBuilder>
    where TUnitOfWork : ITMUnitOfWork
{
}

public class TMUnitOfWorkFactory<TUnitOfWork> : TrnUnitOfWorkFactory<TMDataSupportOptionsBuilder,
                                                                        ITMContext,
                                                                        TMContextSettings,
                                                                        TMContextBuilder,
                                                                        TMUnitOfWorkSettings,
                                                                        TUnitOfWork,
                                                                        TMUnitOfWorkSettingsBuilder>,
                                                    ITMUnitOfWorkFactory<TUnitOfWork>
    where TUnitOfWork : ITMUnitOfWork
{

    public TMUnitOfWorkFactory(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
    }

    protected override TMUnitOfWorkSettingsBuilder CreateBuilder()
    {
        var builder = new TMUnitOfWorkSettingsBuilder(ServiceProvider);
        return builder;
    }
}
