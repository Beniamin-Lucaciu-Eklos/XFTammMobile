using Microsoft.Extensions.DependencyInjection;
using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace TammMobile.Core.Data;

public class TMDataSupportOptionsBuilder : TrnDataSupportOptionsBuilder<TMDataSupportOptionsBuilder>
{
    public TMDataSupportOptionsBuilder(IServiceProvider serviceProvider, TrnDataSupportOptions settings = null)
        : base(serviceProvider, settings)
    {
    }

    public TMDataSupportOptionsBuilder UseSqLite()
    {
        var dataSupportsOptionsFactory = ServiceProvider.GetRequiredService<ITMDataSupportOptionsServiceFactory>();

        var svcDataSupportOptions = dataSupportsOptionsFactory[TMDataSupportOptionsService.SqLiteDbSectionKey];
        Use(svcDataSupportOptions().GetOptions());

        return this;
    }
}
