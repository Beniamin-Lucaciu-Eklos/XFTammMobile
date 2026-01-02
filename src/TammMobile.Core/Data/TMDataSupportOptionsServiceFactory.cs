using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace TammMobile.Core.Data;

public interface ITMDataSupportOptionsServiceFactory : ITrnOptionsServiceFactory<ITMDataSupportOptionsService, string, TrnDataSupportOptions>
{
}

public class TMDataSupportOptionsServiceFactory : TrnOptionsServiceFactory<ITMDataSupportOptionsService, string, TrnDataSupportOptions>, ITMDataSupportOptionsServiceFactory
{
    public TMDataSupportOptionsServiceFactory(IServiceProvider serviceProvider)
    {
        var optionsSnaphot = serviceProvider.GetRequiredService<IOptionsSnapshot<TrnDataSupportOptions>>();

        void add(string key) => Factories.Add(key, () => new TMDataSupportOptionsService(optionsSnaphot.Get(key)));

        add(TMDataSupportOptionsService.SqLiteDbSectionKey);
    }
}