using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwCustomReports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwCustomReports;
using Terranova.WebApi.Query.V1;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    public class SwCustomRepositoryTest : MdmNonParallelTester
    {
        [Fact]
        public void SearchForCustomReportWithRawQuery()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SwCustomReportV1DbRepository repo = new SwCustomReportV1DbRepository() { UnitOfWork = uow };

                    var filters = new SwCustomReportV1ExecutionFilters();
                    var settings = new TrnSearchSettingsV1();


                    filters = new SwCustomReportV1ExecutionFilters
                    {
                        RawQuery = uow.Encryptor.Encrypt("create table"),
                    };
                    Assert.Throws<TrnWrongParameterException>(() => repo.SearchForCustomReport(filters, settings));

                    filters = new SwCustomReportV1ExecutionFilters
                    {
                        RawQuery = uow.Encryptor.Encrypt("insert into"),
                    };
                    Assert.Throws<TrnWrongParameterException>(() => repo.SearchForCustomReport(filters, settings));

                    filters = new SwCustomReportV1ExecutionFilters
                    {
                        RawQuery = uow.Encryptor.Encrypt("drop table lgn"),
                    };
                    Assert.Throws<TrnWrongParameterException>(() => repo.SearchForCustomReport(filters, settings));

                    filters = new SwCustomReportV1ExecutionFilters
                    {
                        RawQuery = uow.Encryptor.Encrypt("alter table lgn"),
                    };
                    Assert.Throws<TrnWrongParameterException>(() => repo.SearchForCustomReport(filters, settings));

                    filters = new SwCustomReportV1ExecutionFilters
                    {
                        RawQuery = uow.Encryptor.Encrypt("delete from lgn"),
                    };
                    Assert.Throws<TrnWrongParameterException>(() => repo.SearchForCustomReport(filters, settings));

                    filters = new SwCustomReportV1ExecutionFilters
                    {
                        RawQuery = uow.Encryptor.Encrypt("update lgn"),
                    };
                    Assert.Throws<TrnWrongParameterException>(() => repo.SearchForCustomReport(filters, settings));

                    filters = new SwCustomReportV1ExecutionFilters
                    {
                        RawQuery = uow.Encryptor.Encrypt("truncate table lgn"),
                    };
                    Assert.Throws<TrnWrongParameterException>(() => repo.SearchForCustomReport(filters, settings));

                    filters = new SwCustomReportV1ExecutionFilters
                    {
                        RawQuery = uow.Encryptor.Encrypt("select * from lgn; select * from sinfo"),
                    };
                    Assert.Throws<TrnWrongParameterException>(() => repo.SearchForCustomReport(filters, settings));


                    inTransaction.Cancel = true;
                });
            }
        }
    }
}