using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.CrossPlatform.Core.Tests.App;

public interface IDataSupportOptionsServiceFactoryStub : ITrnOptionsServiceFactory<IDataSupportOptionsServiceStub, string, TrnDataSupportOptions>
{
}

public class DataSupportOptionsServiceFactoryStub : TrnOptionsServiceFactory<IDataSupportOptionsServiceStub, string, TrnDataSupportOptions>, IDataSupportOptionsServiceFactoryStub
{
    public DataSupportOptionsServiceFactoryStub(IServiceProvider serviceProvider)
    {
        var optionsSnaphot = serviceProvider.GetRequiredService<IOptionsSnapshot<TrnDataSupportOptions>>();

        void add(string key) => Factories.Add(key, () => new DataSupportOptionsServiceStub(optionsSnaphot.Get(key)));

        add(DataSupportOptionsServiceStub.LocalDbSectionKey);
        add(DataSupportOptionsServiceStub.OracleDbSectionKey);
        add(DataSupportOptionsServiceStub.PostgreSQLDbSectionKey);
        add(DataSupportOptionsServiceStub.SqLiteDbSectionKey);
    }
}