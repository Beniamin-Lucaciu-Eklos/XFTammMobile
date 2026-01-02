using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.CrossPlatform.Core.Tests.App
{
    public interface IDataSupportOptionsServiceStub : ITrnDataSupportOptionsService//, ITrnOptionsService<DataSupportOptionsStub>
    {
    }

    public class DataSupportOptionsServiceStub : TrnDataSupportOptionsService, IDataSupportOptionsServiceStub
    {
        public const string LocalDbSectionKey = "MSSQLLocalDB";
        public const string OracleDbSectionKey = "Oracle";
        public const string PostgreSQLDbSectionKey = "PostgreSQL";
        public const string SqLiteDbSectionKey = "SqLite";

        public DataSupportOptionsServiceStub(TrnDataSupportOptions options)
            : base(options)
        {
        }
    }
}
