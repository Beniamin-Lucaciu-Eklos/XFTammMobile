using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.CrossPlatform.Core.Tests.App
{
    public class DataSupportOptionsBuilderStub : TrnDataSupportOptionsBuilder<DataSupportOptionsBuilderStub>
    {
        public DataSupportOptionsBuilderStub(IServiceProvider serviceProvider, TrnDataSupportOptions options = null)
            : base(serviceProvider, options)
        {
        }

        public DataSupportOptionsBuilderStub UseLocalSqlServer()
        {
            var dataSupportsOptionsFactory = ServiceProvider.GetRequiredService<IDataSupportOptionsServiceFactoryStub>();

            var svcDataSupportOptions = dataSupportsOptionsFactory[DataSupportOptionsServiceStub.LocalDbSectionKey];
            Use(svcDataSupportOptions().GetOptions());

            return this;
        }

        public DataSupportOptionsBuilderStub UseOracle()
        {
            var dataSupportsOptionsFactory = ServiceProvider.GetRequiredService<IDataSupportOptionsServiceFactoryStub>();

            var svcDataSupportOptions = dataSupportsOptionsFactory[DataSupportOptionsServiceStub.OracleDbSectionKey];
            Use(svcDataSupportOptions().GetOptions());

            return this;
        }

        public DataSupportOptionsBuilderStub UsePostgreSQL()
        {
            var dataSupportsOptionsFactory = ServiceProvider.GetRequiredService<IDataSupportOptionsServiceFactoryStub>();

            var svcDataSupportOptions = dataSupportsOptionsFactory[DataSupportOptionsServiceStub.PostgreSQLDbSectionKey];
            Use(svcDataSupportOptions().GetOptions());

            return this;
        }

        public DataSupportOptionsBuilderStub UseSqLiteInMemory()
        {
            var dataSupportsOptionsFactory = ServiceProvider.GetRequiredService<IDataSupportOptionsServiceFactoryStub>();

            var svcDataSupportOptions = dataSupportsOptionsFactory[DataSupportOptionsServiceStub.SqLiteDbSectionKey];
            Use(svcDataSupportOptions().GetOptions());

            return this;
        }
    }
}
