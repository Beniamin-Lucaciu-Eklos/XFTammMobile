using Microsoft.Extensions.DependencyInjection;
using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class TslDataSupportOptionsBuilder : TrnDataSupportOptionsBuilder<TslDataSupportOptionsBuilder>
{
    public TslDataSupportOptionsBuilder(IServiceProvider serviceProvider, TrnDataSupportOptions settings = null)
        : base(serviceProvider, settings)
    {
    }

    public TslDataSupportOptionsBuilder UseLocalSqlServer()
    {
        var dataSupportsSettingsFactory = ServiceProvider.GetRequiredService<ITslDataSupportOptionsServiceFactory>();

        var svcDataSupportSettings = dataSupportsSettingsFactory[TslDataSupportOptionsService.LocalDbSectionKey];
        Use(svcDataSupportSettings().GetOptions());

        return this;
    }

    public TslDataSupportOptionsBuilder UseTMdmDevelop()
    {
        var dataSupportsSettingsFactory = ServiceProvider.GetRequiredService<ITslDataSupportOptionsServiceFactory>();

        var svcDataSupportSettings = dataSupportsSettingsFactory[TslDataSupportOptionsService.TMdmDevelopDbSectionKey];
        Use(svcDataSupportSettings().GetOptions());

        return this;
    }

    public TslDataSupportOptionsBuilder UseTwsURA_LACES()
    {
        var dataSupportsSettingsFactory = ServiceProvider.GetRequiredService<ITslDataSupportOptionsServiceFactory>();

        var svcDataSupportSettings = dataSupportsSettingsFactory[TslDataSupportOptionsService.TwsURA_LACESDbSectionKey];
        Use(svcDataSupportSettings().GetOptions());

        return this;
    }
}
