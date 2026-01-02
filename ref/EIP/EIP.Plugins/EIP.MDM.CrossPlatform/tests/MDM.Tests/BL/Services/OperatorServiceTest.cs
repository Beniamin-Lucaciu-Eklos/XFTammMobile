using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Operators;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Operators;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwProfiles;
using Terranova.WebApi;
using Terranova.WebApi.IO;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class OperatorServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void OperatorServiceV1_Create()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    OperatorV1DbRepository repoOperators = new OperatorV1DbRepository() { UnitOfWork = uow };

                    SwProfileV1DbRepository repoSwProfiles = new SwProfileV1DbRepository() { UnitOfWork = uow };

                    OperatorV1Service svcOperators = new OperatorV1Service(repoOperators, repoSwProfiles)
                    { UnitOfWork = uow };

                    SwProfileV1 swProfile = SampleDto.BuildSampleSwProfileV1(uow.Context);

                    var createdSwProfile = repoSwProfiles.Create(swProfile);

                    OperatorV1 sampleItem = SampleDto.BuildSampleOperatorV1(createdSwProfile, uow.Context);

                    OperatorV1 savedItem = svcOperators.Create(sampleItem).Data;

                    var settings = new TrnSearchSettingsV1()
                                    .AddProperties(MdmProperty.Id, MdmProperty.Description);

                    var resultLoad = svcOperators.LoadForApi(savedItem.Id, settings) as TrnDataOutcome<TrnDto>;

                    OperatorV1 loadedItem = resultLoad.Data.ConvertTo<OperatorV1>();

                    Assert.Equal(savedItem.Id, loadedItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void OperatorServiceV1_EnqueueExcelReport()
        {
            OperatorServiceV1_EnqueueReport(TrnWebApiFileKind.Excel);
        }

        [Fact]
        public void OperatorServiceV1_EnqueuePdfReport()
        {
            OperatorServiceV1_EnqueueReport(TrnWebApiFileKind.Pdf);
        }

        [Fact]
        public void OperatorServiceV1_EnqueueXmlReport()
        {
            OperatorServiceV1_EnqueueReport(TrnWebApiFileKind.Xml);
        }

        [Fact]
        public void OperatorServiceV1_EnqueueCsvReport()
        {
            OperatorServiceV1_EnqueueReport(TrnWebApiFileKind.Csv);
        }

        private void OperatorServiceV1_EnqueueReport(TrnWebApiFileKind fileKind)
        {
            using (OperatorV1UnitOfWork uow = DependencyResolverV1.GetOperatorV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var filters = new OperatorV1Filters();

                    var settings = new TrnReportSettingsV1()
                    {
                        FileKind = fileKind,
                        Target = TrnOperationTarget.ReportForDownload,
                        Properties = new TrnPropertyInfo[]
                        {
                            new TrnPropertyInfo(MdmProperty.Id, "Id from Client"),
                            new TrnPropertyInfo(MdmProperty.Description, null),
                            new TrnPropertyInfo($"Company.{MdmProperty.Description}", "Company Description from Client"),
                            new TrnPropertyInfo(MdmProperty.SwProfile, null),
                            new TrnPropertyInfo(MdmProperty.SmartMeteringEnabledServices, "SmartMeteringEnabledServices from Client"),
                        }
                    };

                    var result = uow.CreateReport(PluginSettings.TAMMPluginCode, TrnConstraints.Empty, filters, settings, null, null, false);

                    SwMassiveOperationInfoV1 operationInfo = result.Data;
                    Assert.Equal(TrnOperationStatus.ProcessedWithSuccess, operationInfo.Status.Value);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}