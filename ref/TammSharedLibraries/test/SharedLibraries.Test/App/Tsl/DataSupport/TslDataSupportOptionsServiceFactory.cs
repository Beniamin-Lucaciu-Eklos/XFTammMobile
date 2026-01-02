using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public interface ITslDataSupportOptionsServiceFactory : ITrnOptionsServiceFactory<ITslDataSupportOptionsService, string, TrnDataSupportOptions>
{
}

public class TslDataSupportOptionsServiceFactory : TrnOptionsServiceFactory<ITslDataSupportOptionsService, string, TrnDataSupportOptions>, ITslDataSupportOptionsServiceFactory
{
    public TslDataSupportOptionsServiceFactory(IServiceProvider serviceProvider)
    {
        var optionsMonitor = serviceProvider.GetRequiredService<IOptionsSnapshot<TrnDataSupportOptions>>();

        void add(string key) => Factories.Add(key, () => new TslDataSupportOptionsService(optionsMonitor.Get(key)));

        add(TslDataSupportOptionsService.LocalDbSectionKey);
        add(TslDataSupportOptionsService.TMdmDevelopDbSectionKey);
        add(TslDataSupportOptionsService.TwsURA_LACESDbSectionKey);
    }
}