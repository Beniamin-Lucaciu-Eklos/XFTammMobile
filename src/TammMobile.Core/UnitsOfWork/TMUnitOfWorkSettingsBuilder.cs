using System;
using TammMobile.Core.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace TammMobile.Core.UnitsOfWork;

public class TMUnitOfWorkSettingsBuilder : TrnUnitOfWorkOptionsBuilder<TMDataSupportOptionsBuilder,
                                                                        ITMContext,
                                                                        TMContextSettings,
                                                                        TMContextBuilder,
                                                                        TMUnitOfWorkSettings,
                                                                        TMUnitOfWorkSettingsBuilder>
{
    public TMUnitOfWorkSettingsBuilder(IServiceProvider serviceProvider, TMUnitOfWorkSettings settings = null)
        : base(serviceProvider, settings)
    {
    }

    protected override TMContextBuilder CreateContextBuilder()
    {
        return new TMContextBuilder(new TMDataSupportOptionsBuilder(ServiceProvider));
    }
}