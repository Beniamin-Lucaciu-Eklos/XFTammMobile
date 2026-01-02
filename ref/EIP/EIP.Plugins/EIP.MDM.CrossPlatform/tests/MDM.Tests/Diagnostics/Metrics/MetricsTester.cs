using Microsoft.AspNet.SignalR.Hosting;
using Newtonsoft.Json.Linq;
using OpenTelemetry.Metrics;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Diagnostics;
using Terranova.EIP.Model.Unit;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Diagnostics.Metrics;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Diagnostics.Metrics
{
    [Collection(NonParallelCollection)]
    public partial class MetricsTester : MdmNonParallelTester
    {
        [Fact]
        public async Task LoadProfileMetricsAsync()
        {
            string hostId = $"{MdmConstants.AllHostsId}_Test";
            string serviceName = $"{MdmConstants.MetricsMdmServiceName}_Test";

            const string CompanyInternalId = "Test Company";
            const string CompanyMode = "Test Mode";
            const string QueueName = "Queue 1";

            var settingsBuilder = new MdmMetricsSettingsBuilder(new MdmMetricsSettings())
                                    .HostId(hostId)
                                    .ServiceName(serviceName)
                                    .ServiceVersion(MdmConstants.MetricsMdmServiceVersion1)
                                    .ProcessingAndExportEnabled(true)
                                    .EnelMeterLoadProfileAcquiredMessagesMetricEnabled(true)
                                    .EnelMeterLoadProfileInsertedItemsMetricEnabled(true)
                                    .McdmLoadProfileProcessedItemsMetricEnabled(true)
                                    .GMELoadProfileAcquiredMessagesMetricEnabled(true)
                                    .GMELoadProfileInsertedMessagesMetricEnabled(true)
                                    .EnelMeterReadingAcquiredMessagesMetricEnabled(true)
                                    .EnelMeterReadingInsertedItemsMetricEnabled(true)
                                    .GMEReadingAcquiredMessagesMetricEnabled(true)
                                    .GMEReadingInsertedMessagesMetricEnabled(true)
                                    .McdmReadingProcessedItemsMetricEnabled(true)
                                    .EnelMeterCmoSentRequestMessagesMetricEnabled(true)
                                    .EnelMeterCmoAcquiredResponseMessagesMetricEnabled(true)
                                    .EnelMeterCmoAcquiredPublishMessagesMetricEnabled(true)
                                    .MdmwCmoSentItemsMetricEnabled(true);

            var settings = settingsBuilder.Build();

            var exportedMetrics = new List<Metric>();

            var metricsBuilder = new MdmMetricsBuilder(settings)
                                    .AddInMemoryExporter(exportedMetrics);

            using IMdmMetrics metrics = metricsBuilder.Build();

            const int ItemsToExportCount = 123;

            const int LoadProfileAcquiredCounterDelta = 200;
            const int LoadProfileInsertedCounterDelta = 300;
            const int LoadProfileMcdmCounterDelta = 100;
            const int LoadProfileGMEAcquiredCounterDelta = 400;
            const int LoadProfileGMEInsertedCounterDelta = 500;

            const int ReadingAcquiredCounterDelta = 11;
            const int ReadingInsertedCounterDelta = 12;
            const int ReadingProcessedCounterDelta = 13;
            const int ReadingGMEAcquiredCounterDelta = 14;
            const int ReadingGMEInsertedCounterDelta = 15;

            const int CustomerManagementOrderSentRequestCounterDelta = 35;
            const int CustomerManagementOrderReceivedResponseCounterDelta = 36;
            const int CustomerManagementOrderReceivedPublishCounterDelta = 37;
            const int CustomerManagementOrderSentItemsCounterDelta = 38;

            const int MiminumPauseBetweenMetricsMilliseconds = 1;

            // PERFORM 2 METRIC UPDATES WITH DIFFERENT DATES
            var startExportDate = new DateTimeOffset(2024, 09, 02, 13, 17, 00, new TimeSpan());
            var oneSecBeforeStartExportDate = startExportDate.AddSeconds(-1);
            foreach (var exportDate in new DateTimeOffset[] { oneSecBeforeStartExportDate, startExportDate })
                for (int i = 1; i <= ItemsToExportCount; i++)
                {
                    var pointExportDate = exportDate.AddMilliseconds(i);

                    metrics.LoadProfiles.EnelMeterAcquiredMessages.Add(QueueName, LoadProfileAcquiredCounterDelta, pointExportDate, hostId, CompanyInternalId, CompanyMode);
                    metrics.LoadProfiles.EnelMeterInsertedItems.Add(QueueName, LoadProfileInsertedCounterDelta, pointExportDate, hostId, CompanyInternalId, CompanyMode);
                    metrics.LoadProfiles.McdmProcessedItems.Add(LoadProfileMcdmCounterDelta, pointExportDate, hostId, CompanyInternalId, CompanyMode);
                    metrics.LoadProfiles.GMEAcquiredMessages.Add(LoadProfileGMEAcquiredCounterDelta, pointExportDate, hostId, CompanyInternalId, CompanyMode);
                    metrics.LoadProfiles.GMEInsertedItems.Add(LoadProfileGMEInsertedCounterDelta, pointExportDate, hostId, CompanyInternalId, CompanyMode);

                    metrics.Readings.EnelMeterAcquiredMessages.Add(QueueName, ReadingAcquiredCounterDelta, pointExportDate, hostId, CompanyInternalId, CompanyMode);
                    metrics.Readings.EnelMeterInsertedItems.Add(QueueName, ReadingInsertedCounterDelta, pointExportDate, hostId, CompanyInternalId, CompanyMode);
                    metrics.Readings.McdmProcessedItems.Add(ReadingProcessedCounterDelta, pointExportDate, hostId, CompanyInternalId, CompanyMode);
                    metrics.Readings.GMEAcquiredMessages.Add(ReadingGMEAcquiredCounterDelta, pointExportDate, hostId, CompanyInternalId, CompanyMode);
                    metrics.Readings.GMEInsertedItems.Add(ReadingGMEInsertedCounterDelta, pointExportDate, hostId, CompanyInternalId, CompanyMode);

                    metrics.WorkOrders.EnelMeterCmoSentRequestMessages.Add(QueueName, CustomerManagementOrderSentRequestCounterDelta, pointExportDate, hostId, CompanyInternalId, CompanyMode);
                    metrics.WorkOrders.EnelMeterCmoAcquiredResponseMessages.Add(QueueName, CustomerManagementOrderReceivedResponseCounterDelta, pointExportDate, hostId, CompanyInternalId, CompanyMode);
                    metrics.WorkOrders.EnelMeterCmoAcquiredPublishMessages.Add(QueueName, CustomerManagementOrderReceivedPublishCounterDelta, pointExportDate, hostId, CompanyInternalId, CompanyMode);
                    metrics.WorkOrders.MdmwCmoSentItems.Add(CustomerManagementOrderSentItemsCounterDelta, pointExportDate, hostId, CompanyInternalId, CompanyMode);

                    await Task.Delay(MiminumPauseBetweenMetricsMilliseconds);
                }

            metrics.ForceFlush();

            long totalLoadProfileInserted = 0;
            long totalLoadProfileAcquired = 0;
            long totalLoadProfileMcdm = 0;
            long totalLoadProfileGMEAcquired = 0;
            long totalLoadProfileGMEInserted = 0;

            long totalReadingAcquired = 0;
            long totalReadingInserted = 0;
            long totalReadingProcessed = 0;
            long totalReadingGMEAcquired = 0;
            long totalReadingGMEInserted = 0;

            long totalWorkOrderSentRequest = 0;
            long totalWorkOrderReceivedResponse = 0;
            long totalWorkOrderReceivedPublish = 0;
            long totalWorkOrderSentItems = 0;

            foreach (var metric in exportedMetrics)
            {
                foreach (var metricPoint in metric.GetMetricPoints())
                {
                    if (metric.Name == metrics.LoadProfiles.EnelMeterAcquiredMessages.Key.Id)
                    {
                        Assert.Equal(ItemsToExportCount * LoadProfileAcquiredCounterDelta, metricPoint.GetSumLong());
                        totalLoadProfileAcquired += metricPoint.GetSumLong();
                    }
                    else if (metric.Name == metrics.LoadProfiles.EnelMeterInsertedItems.Key.Id)
                    {
                        Assert.Equal(ItemsToExportCount * LoadProfileInsertedCounterDelta, metricPoint.GetSumLong());
                        totalLoadProfileInserted += metricPoint.GetSumLong();
                    }
                    else if (metric.Name == metrics.LoadProfiles.McdmProcessedItems.Key.Id)
                    {
                        Assert.Equal(ItemsToExportCount * LoadProfileMcdmCounterDelta, metricPoint.GetSumLong());
                        totalLoadProfileMcdm += metricPoint.GetSumLong();
                    }
                    else if (metric.Name == metrics.LoadProfiles.GMEAcquiredMessages.Key.Id)
                    {
                        Assert.Equal(ItemsToExportCount * LoadProfileGMEAcquiredCounterDelta, metricPoint.GetSumLong());
                        totalLoadProfileGMEAcquired += metricPoint.GetSumLong();
                    }
                    else if (metric.Name == metrics.LoadProfiles.GMEInsertedItems.Key.Id)
                    {
                        Assert.Equal(ItemsToExportCount * LoadProfileGMEInsertedCounterDelta, metricPoint.GetSumLong());
                        totalLoadProfileGMEInserted += metricPoint.GetSumLong();
                    }
                    else if (metric.Name == metrics.Readings.EnelMeterAcquiredMessages.Key.Id)
                    {
                        Assert.Equal(ItemsToExportCount * ReadingAcquiredCounterDelta, metricPoint.GetSumLong());
                        totalReadingAcquired += metricPoint.GetSumLong();
                    }
                    else if (metric.Name == metrics.Readings.EnelMeterInsertedItems.Key.Id)
                    {
                        Assert.Equal(ItemsToExportCount * ReadingInsertedCounterDelta, metricPoint.GetSumLong());
                        totalReadingInserted += metricPoint.GetSumLong();
                    }
                    else if (metric.Name == metrics.Readings.McdmProcessedItems.Key.Id)
                    {
                        Assert.Equal(ItemsToExportCount * ReadingProcessedCounterDelta, metricPoint.GetSumLong());
                        totalReadingProcessed += metricPoint.GetSumLong();
                    }
                    else if (metric.Name == metrics.Readings.GMEAcquiredMessages.Key.Id)
                    {
                        Assert.Equal(ItemsToExportCount * ReadingGMEAcquiredCounterDelta, metricPoint.GetSumLong());
                        totalReadingGMEAcquired += metricPoint.GetSumLong();
                    }
                    else if (metric.Name == metrics.Readings.GMEInsertedItems.Key.Id)
                    {
                        Assert.Equal(ItemsToExportCount * ReadingGMEInsertedCounterDelta, metricPoint.GetSumLong());
                        totalReadingGMEInserted += metricPoint.GetSumLong();
                    }
                    else if (metric.Name == metrics.WorkOrders.EnelMeterCmoSentRequestMessages.Key.Id)
                    {
                        Assert.Equal(ItemsToExportCount * CustomerManagementOrderSentRequestCounterDelta, metricPoint.GetSumLong());
                        totalWorkOrderSentRequest += metricPoint.GetSumLong();
                    }
                    else if (metric.Name == metrics.WorkOrders.EnelMeterCmoAcquiredResponseMessages.Key.Id)
                    {
                        Assert.Equal(ItemsToExportCount * CustomerManagementOrderReceivedResponseCounterDelta, metricPoint.GetSumLong());
                        totalWorkOrderReceivedResponse += metricPoint.GetSumLong();
                    }
                    else if (metric.Name == metrics.WorkOrders.EnelMeterCmoAcquiredPublishMessages.Key.Id)
                    {
                        Assert.Equal(ItemsToExportCount * CustomerManagementOrderReceivedPublishCounterDelta, metricPoint.GetSumLong());
                        totalWorkOrderReceivedPublish += metricPoint.GetSumLong();
                    }
                    else if (metric.Name == metrics.WorkOrders.MdmwCmoSentItems.Key.Id)
                    {
                        Assert.Equal(ItemsToExportCount * CustomerManagementOrderSentItemsCounterDelta, metricPoint.GetSumLong());
                        totalWorkOrderSentItems += metricPoint.GetSumLong();
                    }
                    else
                        Assert.True(false, $"Unexpected metric: {metric.Name}");
                }
            }

            // CONSIDER 2 METRIC UPDATES WITH DIFFERENT DATES

            Assert.Equal(2 * ItemsToExportCount * LoadProfileAcquiredCounterDelta, totalLoadProfileAcquired);
            Assert.Equal(2 * ItemsToExportCount * LoadProfileInsertedCounterDelta, totalLoadProfileInserted);
            Assert.Equal(2 * ItemsToExportCount * LoadProfileMcdmCounterDelta, totalLoadProfileMcdm);
            Assert.Equal(2 * ItemsToExportCount * LoadProfileGMEAcquiredCounterDelta, totalLoadProfileGMEAcquired);
            Assert.Equal(2 * ItemsToExportCount * LoadProfileGMEInsertedCounterDelta, totalLoadProfileGMEInserted);

            Assert.Equal(2 * ItemsToExportCount * ReadingAcquiredCounterDelta, totalReadingAcquired);
            Assert.Equal(2 * ItemsToExportCount * ReadingInsertedCounterDelta, totalReadingInserted);
            Assert.Equal(2 * ItemsToExportCount * ReadingProcessedCounterDelta, totalReadingProcessed);
            Assert.Equal(2 * ItemsToExportCount * ReadingGMEAcquiredCounterDelta, totalReadingGMEAcquired);
            Assert.Equal(2 * ItemsToExportCount * ReadingGMEInsertedCounterDelta, totalReadingGMEInserted);

            Assert.Equal(2 * ItemsToExportCount * CustomerManagementOrderSentRequestCounterDelta, totalWorkOrderSentRequest);
            Assert.Equal(2 * ItemsToExportCount * CustomerManagementOrderReceivedResponseCounterDelta, totalWorkOrderReceivedResponse);
            Assert.Equal(2 * ItemsToExportCount * CustomerManagementOrderReceivedPublishCounterDelta, totalWorkOrderReceivedPublish);
            Assert.Equal(2 * ItemsToExportCount * CustomerManagementOrderSentItemsCounterDelta, totalWorkOrderSentItems);
        }

        [Fact(Skip = "Manual Test")]
        public async Task MetaMetricsTestAsync()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {                
                MdmMetaMetricsFactoryStub metricsFactory = (MdmMetaMetricsFactoryStub)uow.Context.MetaMetricsFactory;
                metricsFactory.Settings.ProcessingAndExportEnabled = true;

                ManualResetEvent mre = new ManualResetEvent(false);

                var taskUpdate = Task.Run(async () => 
                {
                    for (int i = 0; i < 2000; i++)
                    {
                        if (i % 10 == 0)
                            uow.Framework.RecreateMetricsExporters();

                        uow.Framework.UpdateMetaMetricsCounters();

                        await Task.Delay(1000);
                    }

                    mre.Set();
                });

                mre.WaitOne();
                await taskUpdate;
            }
        }

        [Fact(Skip = "Manual Test")]
        public void UpdateMetricTest()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var now = DateTimeOffset.Now;
                var hostId = uow.Context.Settings?.HostId;

                uow.Metrics.LoadProfiles.EnelMeterAcquiredMessages.Add(
                            StandardHesIntegrationConstants.PublishLoadProfileQueueName,
                            1,
                            now,
                            uow.Context.Settings.HostId,
                            "TestLP", "TestMD");
                var res = uow.Metrics.ForceFlush();
            }
        }

        [Fact(Skip = "Manual only")]
        public async Task LoadProfileMetricsExportToHostAsync()
        {
            string hostId = $"{MdmConstants.AllHostsId}_Test";
            string serviceName = $"{MdmConstants.MetricsMdmServiceName}_Test";

            const string CompanyInternalId = "Test Company";
            const string CompanyMode = "Test Mode";
            const string QueueName = "Queue 1";

            var settingsBuilder = new MdmMetricsSettingsBuilder(new MdmMetricsSettings())
                                    .HostId(hostId)
                                    .ServiceName(serviceName)
                                    .ServiceVersion(MdmConstants.MetricsMdmServiceVersion1)
                                    .ProcessingAndExportEnabled(true)
                                    .EnelMeterLoadProfileAcquiredMessagesMetricEnabled(false)
                                    .EnelMeterLoadProfileInsertedItemsMetricEnabled(false)
                                    .McdmLoadProfileProcessedItemsMetricEnabled(false)
                                    .GMELoadProfileAcquiredMessagesMetricEnabled(true)
                                    .GMELoadProfileInsertedMessagesMetricEnabled(true)
                                    .EnelMeterReadingAcquiredMessagesMetricEnabled(false)
                                    .EnelMeterReadingInsertedItemsMetricEnabled(false)
                                    .McdmReadingProcessedItemsMetricEnabled(false)
                                    .GMEReadingAcquiredMessagesMetricEnabled(true)
                                    .GMEReadingInsertedMessagesMetricEnabled(true)
                                    .EnelMeterCmoSentRequestMessagesMetricEnabled(false)
                                    .EnelMeterCmoAcquiredResponseMessagesMetricEnabled(false)
                                    .EnelMeterCmoAcquiredPublishMessagesMetricEnabled(false)
                                    .MdmwCmoSentItemsMetricEnabled(false);

            var settings = settingsBuilder.Build();

            settings.ExportSettings.Endpoint = new Uri("http://lab-web:4320");//new Uri("http://192.168.68.82:4317");
            settings.ExportSettings.Protocol = TrnMetricsProtocol.Grpc;
            settings.ExportSettings.PeriodMilliseconds = 60000;

            var exportedMetrics = new List<Metric>();

            var metricsBuilder = new MdmMetricsBuilder(settings)
                                    .AddInMemoryExporter(exportedMetrics);

            using IMdmMetrics metrics = metricsBuilder.Build();

            const int ItemsToExportCount = 900;

            //var dataLog = new Dictionary<DateTime, int>();
            for (int i = 1; i <= ItemsToExportCount; i++)
            {
                var pointExportDate = DateTimeOffset.Now;

                var value = 1 + ((i / 60) % 2);
                //    switch
                //{
                //    0 => 1,
                //    1 => 5,
                //    2 => 100,
                //    _ => 1000
                //};
                //metrics.LoadProfiles.EnelMeterAcquiredMessages.Add(QueueName, value, pointExportDate, hostId, CompanyInternalId);
                metrics.LoadProfiles.GMEAcquiredMessages.Add(value, pointExportDate, hostId, CompanyInternalId, CompanyMode);
                metrics.LoadProfiles.GMEInsertedItems.Add(value, pointExportDate, hostId, CompanyInternalId, CompanyMode);
                metrics.Readings.GMEAcquiredMessages.Add(value, pointExportDate, hostId, CompanyInternalId, CompanyMode);
                metrics.Readings.GMEInsertedItems.Add(value, pointExportDate, hostId, CompanyInternalId, CompanyMode);

                metrics.ForceFlush();

                //dataLog.Add(pointExportDate, value);

                await Task.Delay(1000);
            }

            //var count = ItemsToExportCount;
        }

        // NOTE: FOR MANUAL TESTS, ENABLE THE METRICS IN THE EXPORT STUB
        [Fact(Skip = "Manual only")]
        public async Task AddZeroToMetricsTest()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "M_SCFG", "M_MDMCFG");

                    var idn1 = "IDN1";
                    var mode1 = "M001";
                    var idn2 = "IDN2";
                    var mode2 = "M002";

                    var sinfo1 = SINFODB.Load(new SINFOKEY { IDN = idn1 }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(idn: idn1), uow);
                    var sinfo2 = SINFODB.Load(new SINFOKEY { IDN = idn2 }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(idn: idn2), uow);

                    uow.Framework.CreateOrUpdateCompanySwSetting(sinfo1.GetId(uow.Encryptor), MdmSwSettingConstants.ParamCodeForMetricsEipMode, mode1);

                    uow.Framework.CreateOrUpdateCompanySwSetting(sinfo2.GetId(uow.Encryptor), MdmSwSettingConstants.ParamCodeForMetricsEipMode, mode2);

                    uow.Framework.SaveMetricsSettings(new MdmMetricsSettings() {

                        // NOTE: FOR MANUAL TESTS, ENABLE THE METRICS IN THE EXPORT STUB

                        ProcessingAndExportEnabled = true,

                        EnelMeterLoadProfileAcquiredMessagesMetricEnabled = true,
                        EnelMeterLoadProfileInsertedItemsMetricEnabled = true,
                        McdmLoadProfileProcessedItemsMetricEnabled = true,
                        GMELoadProfileAcquiredMessagesMetricEnabled = true,
                        GMELoadProfileInsertedItemsMetricEnabled = true,

                        EnelMeterReadingAcquiredMessagesMetricEnabled = true,
                        EnelMeterReadingInsertedItemsMetricEnabled = true,
                        McdmReadingProcessedItemsMetricEnabled = true,
                        GMEReadingAcquiredMessagesMetricEnabled = true,
                        GMEReadingInsertedItemsMetricEnabled = true,

                        EnelMeterCmoSentRequestMessagesMetricEnabled = true,
                        EnelMeterCmoAcquiredResponseMessagesMetricEnabled = true,
                        EnelMeterCmoAcquiredPublishMessagesMetricEnabled = true,
                        MdmwCmoSentItemsMetricEnabled = true,

                        StartValidityDate = DateTime.Now,

                        MetricsDefaultIDN = sinfo2.IDN 
                    }, "ALL");

                    var nIterations = 120;
                    for (var iter = 0; iter < nIterations; iter++)
                    {
                        uow.Framework.AddZeroToMetricsCounters();
                        uow.Metrics.ForceFlush();

                        await Task.Delay(60000);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "Manual test")]
        public async Task SendMetricsUpdateRequestsTest()
        {
            var metricsToUpdate = new List<string>
            {
                "EnelMeterLoadProfileAcquiredMessages",
                "EnelMeterLoadProfileInsertedItems",
                "McdmLoadProfileProcessedItems",
                "GMELoadProfileAcquiredMessages",
                "GMELoadProfileInsertedItems",
                "EnelMeterReadingAcquiredMessages",
                "EnelMeterReadingInsertedItems",
                "McdmReadingProcessedItems",
                "GMEReadingAcquiredMessages",
                "GMEReadingInsertedItems",
                "EnelMeterCmoSentRequestMessages",
                "EnelMeterCmoAcquiredResponseMessages",
                "EnelMeterCmoAcquiredPublishMessages",
                "MdmwCmoSentItems"
            };

            try
            {
                var context = TestContext;

                var loginResult = await LoginForMetrics(context);
                Assert.NotEmpty(loginResult.data.token);

                var nIterations = 600;
                var currIter = 0;
                while (currIter < nIterations)
                {
                    foreach (var metricName in metricsToUpdate)
                    {
                        await UpdateMetric(metricName, loginResult.data.token, context);
                    }

                    await Task.Delay(5000);

                    currIter++;
                }
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        private async Task UpdateMetric(string metricName, string token, IMdmContext context)
        {
            try
            {
                var httpClient = new HttpClient();

                var updateUrl = $"http://172.31.60.54:8081/api/mdm/v1/diagnostics/metrics/{metricName}/increment/1/0025/TestMode01";

                httpClient.DefaultRequestHeaders.Add("mde", "MDM");
                httpClient.DefaultRequestHeaders.Add("token", token);
                var content = new StringContent(string.Empty, Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync(updateUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Failed to update metric '{metricName}'. Status Code: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating metric '{metricName}': {ex.Message}", ex);
            }
        }

        private async Task<LoginResponse> LoginForMetrics(IMdmContext context)
        {
            HttpResponseMessage loginResponse;
            LoginResponse loginResult;
            var httpClient = new HttpClient();

            var loginUrl = "http://twswebtest.terranovasoftware.eu/tamm3/api/mdm/v1/auth/login";

            var loginRequest = new LoginRequest()
            {
                username = "auth@terranovasoftware.eu",
                password = "auth#EIP#99999",
                application = "@AMM",
                authenticationkind = "Form"
            };

            httpClient.DefaultRequestHeaders.Add("mde", "MDM");
            var stringContent = loginRequest.TrySerializeAsJson(context);
            var content = new StringContent(stringContent, Encoding.UTF8, "application/json");
            loginResponse = await httpClient.PostAsync(loginUrl, content);

            var loginResponseBody = await loginResponse.Content.ReadAsStringAsync();
            loginResult = loginResponseBody.DeserializeJson<LoginResponse>(context);

            return loginResult;
        }
    }

    public class LoginRequest
    {
        public string username { get; set; }
        public string password { get; set; }
        public string application { get; set; }
        public string authenticationkind { get; set; }
    }

    public class LoginResponse
    {
        public DataResponse data { get; set; }
    }

    public class DataResponse
    {
        public string token { get; set; }
    }
}
