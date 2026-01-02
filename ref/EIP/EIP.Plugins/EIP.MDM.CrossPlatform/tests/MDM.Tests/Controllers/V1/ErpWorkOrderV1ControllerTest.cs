using EIP.Plugin.MDM.Tests.SampleData.NET46.WorkOrders;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Erp.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.WebApi.Data;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class ErpWorkOrderV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void ErpWorkOrderController_Enqueue()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                    SampleORM.CreateSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, "http://fakeurl", SampleORM.SampleUrlWsSecurityKeysInternalFake, uow);
                    var spm = SampleDto.CreateSampleSupplyPointMeter(MdmServiceKind.Electric, uow);

                    ErpWorkOrderV1Controller controller = new ErpWorkOrderV1Controller(uow).SetupForTest();

                    //Enqueue
                    WorkOrderRequestV1 sampleRequest = WorkOrders
                                                        .Request(MdmServiceKind.Electric, spm.SupplyPoint.Code, spm.Meter.SerialNumber, uow.Context.Data.Settings.Dto)
                                                        .SupplyDisconnectionForFirstGenerationDeviceOfElectricService();

                    var resultCreate = controller.Enqueue(sampleRequest) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseCreate.StatusCode);

                    WorkOrderV1 createdItem = resultCreate.Content.Data;

                    Assert.Equal(sampleRequest.ExternalId, createdItem.ExternalId);

                    sampleRequest.CreationStrategy = MdmWorkOrderCreationStrategy.RetrieveExistingIfAlreadyCreated;

                    resultCreate = controller.Enqueue(sampleRequest) as TrnWebApiResult<WorkOrderV1>;
                    responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseCreate.StatusCode);

                    WorkOrderV1 retrievedItem = resultCreate.Content.Data;

                    Assert.Equal(retrievedItem.Id, createdItem.Id);

                    sampleRequest.CreationStrategy = MdmWorkOrderCreationStrategy.Default;

                    resultCreate = controller.Enqueue(sampleRequest) as TrnWebApiResult<WorkOrderV1>;
                    responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseCreate.StatusCode);

                    createdItem = resultCreate.Content.Data;

                    Assert.NotEqual(retrievedItem.Id, createdItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }


        [Fact]
        public void ErpWorkOrderController_CreateForWfm()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var idn = SampleORM.SampleIDN;
                    SampleDto.CreateSampleCompany(idn, uow);
                    SampleORM.CreateSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, SampleEnelTwoBeat.SERVER_URL_2BUR, SampleORM.SampleUrlWsSecurityKeysInternalFake, uow, idn);

                    ErpWorkOrderV1Controller controller = new ErpWorkOrderV1Controller(uow).SetupForTest();

                    //CreateForWfm
                    WfmWorkOrderRequestV1 sampleRequest = SampleDto.BuildSampleWfmSupplyActivationWorkOrderRequest(uow.Context.Data.Settings.Dto);

                    var resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    byte[] workForceData = resultCreate.Content.Data.ToArray();

                    TammMobileWorkOrderV1 createdItem = Encoding.UTF8.GetString(workForceData, 0, workForceData.Length).DeserializeJson<TammMobileWorkOrderV1>(uow.Context);

                    Assert.Equal(sampleRequest.Code, createdItem.Code);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "For debug use only")]
        public void ErpWorkOrderController_Update()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    string finalize = "{\"Id\":\"fUkAQUFdSXdcWyYdIRQ1KwI6DzA0\",\"RequestId\":\"00D4,000037\",\"Action\":1,\"Content\":{\"Format\":0,\"Raw\":\"{\\\"Outcome\\\":false,\\\"StartDate\\\":\\\"2019-08-30T00:00:00\\\",\\\"EndDate\\\":\\\"2019-08-30T00:00:00\\\",\\\"FinalizeDate\\\":null,\\\"RemovedDeviceSerialNumber\\\":null,\\\"InstalledDeviceSerialNumber\\\":null,\\\"Note\\\":null,\\\"Readings\\\":[{\\\"Format\\\":0,\\\"Raw\\\":\\\"{\\\\\\\"Type\\\\\\\":0,\\\\\\\"ValueRate1\\\\\\\":1.0,\\\\\\\"ValueRate2\\\\\\\":3.0,\\\\\\\"ValueRate3\\\\\\\":5.0,\\\\\\\"ValueRate4\\\\\\\":null,\\\\\\\"ValueRate5\\\\\\\":null,\\\\\\\"ValueRate6\\\\\\\":null,\\\\\\\"ValueTotal\\\\\\\":null,\\\\\\\"ValueMax\\\\\\\":null,\\\\\\\"TimestampValueRate1\\\\\\\":null,\\\\\\\"TimestampValueRate2\\\\\\\":null,\\\\\\\"TimestampValueRate3\\\\\\\":null,\\\\\\\"TimestampValueRate4\\\\\\\":null,\\\\\\\"TimestampValueRate5\\\\\\\":null,\\\\\\\"TimestampValueRate6\\\\\\\":null,\\\\\\\"TimestampValueMax\\\\\\\":null,\\\\\\\"NumberOfTokenValidityDays\\\\\\\":null,\\\\\\\"Timestamp\\\\\\\":null,\\\\\\\"SamplingKind\\\\\\\":0,\\\\\\\"DeviceSerialNumber\\\\\\\":\\\\\\\"\\\\\\\"}\\\"},{\\\"Format\\\":0,\\\"Raw\\\":\\\"{\\\\\\\"Type\\\\\\\":3,\\\\\\\"ValueRate1\\\\\\\":2.0,\\\\\\\"ValueRate2\\\\\\\":4.0,\\\\\\\"ValueRate3\\\\\\\":6.0,\\\\\\\"ValueRate4\\\\\\\":null,\\\\\\\"ValueRate5\\\\\\\":null,\\\\\\\"ValueRate6\\\\\\\":null,\\\\\\\"ValueTotal\\\\\\\":null,\\\\\\\"ValueMax\\\\\\\":null,\\\\\\\"TimestampValueRate1\\\\\\\":null,\\\\\\\"TimestampValueRate2\\\\\\\":null,\\\\\\\"TimestampValueRate3\\\\\\\":null,\\\\\\\"TimestampValueRate4\\\\\\\":null,\\\\\\\"TimestampValueRate5\\\\\\\":null,\\\\\\\"TimestampValueRate6\\\\\\\":null,\\\\\\\"TimestampValueMax\\\\\\\":null,\\\\\\\"NumberOfTokenValidityDays\\\\\\\":null,\\\\\\\"Timestamp\\\\\\\":null,\\\\\\\"SamplingKind\\\\\\\":0,\\\\\\\"DeviceSerialNumber\\\\\\\":\\\\\\\"\\\\\\\"}\\\"},{\\\"Format\\\":0,\\\"Raw\\\":\\\"{\\\\\\\"Type\\\\\\\":4,\\\\\\\"ValueRate1\\\\\\\":10.0,\\\\\\\"ValueRate2\\\\\\\":11.0,\\\\\\\"ValueRate3\\\\\\\":12.0,\\\\\\\"ValueRate4\\\\\\\":null,\\\\\\\"ValueRate5\\\\\\\":null,\\\\\\\"ValueRate6\\\\\\\":null,\\\\\\\"ValueTotal\\\\\\\":null,\\\\\\\"ValueMax\\\\\\\":null,\\\\\\\"TimestampValueRate1\\\\\\\":null,\\\\\\\"TimestampValueRate2\\\\\\\":null,\\\\\\\"TimestampValueRate3\\\\\\\":null,\\\\\\\"TimestampValueRate4\\\\\\\":null,\\\\\\\"TimestampValueRate5\\\\\\\":null,\\\\\\\"TimestampValueRate6\\\\\\\":null,\\\\\\\"TimestampValueMax\\\\\\\":null,\\\\\\\"NumberOfTokenValidityDays\\\\\\\":null,\\\\\\\"Timestamp\\\\\\\":null,\\\\\\\"SamplingKind\\\\\\\":0,\\\\\\\"DeviceSerialNumber\\\\\\\":\\\\\\\"\\\\\\\"}\\\"}],\\\"WorkForceResult\\\":\\\"W3siQWN0aXZpdHlLaW5kIjozLCJBY3Rpdml0eUNvZGUiOm51bGwsIldvcmtPcmRlciI6eyJBY3Rpdml0aWVzIjpbeyJBY3Rpdml0eUtpbmQiOjMsIlJlc3VsdCI6dHJ1ZX1dLCJEZXZpY2UiOnsiU2VjdXJpdHlLZXlzIjp7IlRva2VuIjoiZXlKaGJHY2lPaUpTVXpJMU5pSXNJblI1Y0NJNklrcFhWQ0o5LmV5SnpkV0lpT2pFc0ltNWhiV1VpT2lKVVpYTjBJaXdpWlhod0lqb3hOVFk0TURReU5EQTJMQ0pwWVhRaU9qRTFOamN4TnpnME1EWjkuRC02RkdiWl9sVGFJTVhreER1WGlMOGk2RTVHWFhfajNxbUhUeDJ2eFV6M1NaZl82aWhaR2hmMGhKOHR3QUtSN3ZVbUliMDB2VUdIckpZWWE0ZVJqVjBrUWtsbHpvMm1UODRnSlJneTZ4SlI3SzBYWTg3cnpKRnk1akFGR0E2aGxBWVpGZXRETUtaVHhWNThtMVRvUXM2R1V3T0hwWDhLbDIyMlBYRXEwdG9TMU1OOHZIamlyT2QyT3owbmZXRTdtTlhxR3dGWmNDd0VOXzl6OUhST2FPOTlxa3VyS3pybTJfNlVHSWFna0RxWWptRGdReklqYk9BZ0xqeGFJYlRDVV9XREVTMS0xVU5GUzlKYWVsalNJWEJMTXBwWDYyTUxralFKMlM2Y080UzdnVzlTMWR1RWI0R3YyZlppdGFjLUdtMVlvbjlzNFB1elZOWV9JQzlPOWxyUm5wZnB2OTBYcm9KYm9GdzFKM1AwQ01oSWZONmM4VThFTEhZcmR5TW9hMkdPN1JoVFNwcWtIQ0xDWWRfZXRRR0N4UHAxdmNRSkFDSEwzWUc1Qmt3UGUzcjlYSzBYazRBZGZqWGEyOVdfdURLVkJFVnlyQTFxVmd4YW5SeHE1Q2RkejVLT0dpbGNqRzVpWEgtMVJuakZuNnRqb0dTZHlNeTVSOWVEQ1R3NkVWclBack9GREJNRFhKb0hCcFNNX3A1bzJnbkZnb1o3WEVvdGdGclA5SHBkb0ZzcjdkRjRMZGRJc1AyUWxWRk5lY3BvQmlrcUVoa1Nta2ppYXAtaW9EblhXdVU2dUU5TjV2ckotOTdwWlJmS19OTjlKX0YzMUIxR0daakdqelpGRUNVdS04THBIS0N2MXpnWnZlZEprNzRVc04yQzUtMk9yQ0VSOUVhb3dXX1UiLCJJbnN0YWxsZXJLZXkiOiJRTER5UWNUa01UUWJHc1ExRUZqMmVIRGsydEhrcXNtQnY1UnRlYnlYbitWRDdQcTB0cjJvMk15ZGxKandoYVN3eFg5WG1iYVA3TjMyYTlJVkl5VkJwbVU4c0dQeXlENThERGMvWW5kVllhSGpiRkhvZTZXUmU0eC9OOTFlZTdCRDNFTlJmbldZaEFnd1pCd2VnUnBrYWxWeXpSdEJQazRwQkkxZHp2cjJLMGlyOWNDL3dLcEdhenFxREtSTk9ERVBzV1F0QytmaFhFcitIWTFrWEVrcFIvakViTk5FeWh5aWZuYi95MFNmcEZLdDVZQzErQWVUeHdWbVR2Y1crNTJjR1BRNzNiMWd1M1RyYXFlRVEzVVBGWEI4empoNWlLeGVaZmhsM25xTXNheEkzYzhReFdYR1JBRFErYVNUUFFib2RNN0xWMTRSM3NmYmV3OEpGcWZxREE9PSIsIk1hbmFnZW1lbnRLZXkiOm51bGwsIlBhc3N3b3JkIjpudWxsfSwiU2VydmljZSI6MCwiTW9kZWxDb2RlIjpudWxsLCJTZXJpYWxOdW1iZXIiOiIwOFQ5TTVDMjQxNjYwNDA1MCIsIkhlc1Byb3RvY29sQ29kZSI6IiIsIlJlbW90ZVJlYWRpbmdJZCI6IiJ9LCJFeGVjdXRpb25EYXRhIjp7IlByb2dyYW1taW5nUGFyYW1ldGVycyI6eyJTdXBwbHlQb2ludENvZGUiOiJJVDAwNUUwMDE0MzIwNCIsIlByaW1hcnlFbGVtZW50UmF0aW9UcmFuc2Zvcm1lciI6MTAwLCJTZWNvbmRhcnlFbGVtZW50UmF0aW9UcmFuc2Zvcm1lciI6NSwiRW5nYWdlZFBvd2VyVDEiOjE3MDAsIkVuZ2FnZWRQb3dlclQyIjoxNzAwLCJFbmdhZ2VkUG93ZXJUMyI6MTcwMCwiRW5nYWdlZFBvd2VyVDQiOjE3MDAsIkVuZ2FnZWRQb3dlclQ1IjoxNzAwLCJFbmdhZ2VkUG93ZXJUNiI6MTcwMCwiQXZhaWxhYmxlUG93ZXJUMSI6MjAwMCwiQXZhaWxhYmxlUG93ZXJUMiI6MjAwMCwiQXZhaWxhYmxlUG93ZXJUMyI6MjAwMCwiQXZhaWxhYmxlUG93ZXJUNCI6MjAwMCwiQXZhaWxhYmxlUG93ZXJUNSI6MjAwMCwiQXZhaWxhYmxlUG93ZXJUNiI6MjAwMCwiQWxsb3dhbmNlUG93ZXIiOm51bGwsIkRpc2Nvbm5lY3RhYmxlU3VwcGx5IjpmYWxzZSwiQmlkaXJlY3Rpb25hbFN1cHBseSI6dHJ1ZSwiUmVkdWN0aW9uRmFjdG9yIjoxMDAsIlN1cHBseVN0YXR1cyI6bnVsbH0sIlJlYWRpbmdQYXJhbWV0ZXJzIjpudWxsfSwiQWRkaXRpb25hbERldmljZSI6eyJTZWN1cml0eUtleXMiOnsiVG9rZW4iOm51bGwsIkluc3RhbGxlcktleSI6bnVsbCwiTWFuYWdlbWVudEtleSI6bnVsbCwiUGFzc3dvcmQiOm51bGx9LCJTZXJ2aWNlIjowLCJNb2RlbENvZGUiOm51bGwsIlNlcmlhbE51bWJlciI6bnVsbCwiSGVzUHJvdG9jb2xDb2RlIjpudWxsLCJSZW1vdGVSZWFkaW5nSWQiOm51bGx9LCJBZGRpdGlvbmFsRXhlY3V0aW9uRGF0YSI6bnVsbCwiSWQiOiJmVWtBUVVGZFNYZGNXeVlkSVJRMUt3STZEekEwIiwiQ29tcGFueUlkIjoiZlVrQVFSRS1NQWtxSUNra05RIiwiRXh0ZXJuYWxDb21wYW55Q29kZSI6IjAwRDQiLCJFeHRlcm5hbElkIjoiTEExOTAxNjc2NiIsIkV4dGVybmFsQWN0aXZpdHlDb2RlIjoiUlZBUi1QUiAtIFJpcHJvZ3JhbW1hemlvbmUgdGVjbmljYSBjb250YXRvcmUiLCJDb2RlIjoiRGV2aWNlUmVwcm9ncmFtbWluZyIsIlN1cHBseVBvaW50Q29kZSI6IklUMDA1RTAwMTQzMjA0IiwiU2VydmljZSI6MH0sIlJlc3VsdCI6MSwiRGV2aWNlRGF0YSI6eyJNb2RlbENvZGUiOiJFTkVMXzFHX0dJU1MiLCJIZXNQcm90b2NvbENvZGUiOm51bGwsIk1hbnVmYWN0dXJlciI6IkVORUwiLCJNb2RlbCI6IkVORUxfMUdfR0lTUyIsIlBhcmFtZXRlcnMiOnsiU2VyaWFsTnVtYmVyIjpudWxsLCJTdXBwbHlQb2ludENvZGUiOm51bGwsIkRldmljZUlkIjpudWxsLCJTdGF0dXNXb3JkIjpudWxsLCJFeHRlbmRlZFN0YXR1c1dvcmQiOm51bGwsIkh3VmVyc2lvbiI6bnVsbCwiU3dWZXJzaW9uIjpudWxsLCJGaXhlZFN3VmVyc2lvbiI6bnVsbCwiRGlzY29ubmVjdGFibGVTdXBwbHkiOm51bGwsIkJpZGlyZWN0aW9uYWxTdXBwbHkiOm51bGx9LCJEYXRhIjp7IkN1cnJlbnRSZWFkaW5ncyI6eyJUaW1lc3RhbXAiOm51bGwsIkFjdGl2ZUVuZXJneVQxIjoxLjAsIlJlYWN0aXZlRW5lcmd5VDEiOjIuMCwiQWN0aXZlUGVha1Bvd2VyVDEiOjEwLjAsIkFjdGl2ZVBlYWtQb3dlclQxVGltZXN0YW1wIjpudWxsLCJBY3RpdmVFbmVyZ3lUMiI6My4wLCJSZWFjdGl2ZUVuZXJneVQyIjo0LjAsIkFjdGl2ZVBlYWtQb3dlclQyIjoxMS4wLCJBY3RpdmVQZWFrUG93ZXJUMlRpbWVzdGFtcCI6bnVsbCwiQWN0aXZlRW5lcmd5VDMiOjUuMCwiUmVhY3RpdmVFbmVyZ3lUMyI6Ni4wLCJBY3RpdmVQZWFrUG93ZXJUMyI6MTIuMCwiQWN0aXZlUGVha1Bvd2VyVDNUaW1lc3RhbXAiOm51bGwsIkFjdGl2ZUVuZXJneVQ0IjpudWxsLCJSZWFjdGl2ZUVuZXJneVQ0IjpudWxsLCJBY3RpdmVQZWFrUG93ZXJUNCI6bnVsbCwiQWN0aXZlUGVha1Bvd2VyVDRUaW1lc3RhbXAiOm51bGwsIkFjdGl2ZUVuZXJneVQ1IjpudWxsLCJSZWFjdGl2ZUVuZXJneVQ1IjpudWxsLCJBY3RpdmVQZWFrUG93ZXJUNSI6bnVsbCwiQWN0aXZlUGVha1Bvd2VyVDVUaW1lc3RhbXAiOm51bGwsIkFjdGl2ZUVuZXJneVQ2IjpudWxsLCJSZWFjdGl2ZUVuZXJneVQ2IjpudWxsLCJBY3RpdmVQZWFrUG93ZXJUNiI6bnVsbCwiQWN0aXZlUGVha1Bvd2VyVDZUaW1lc3RhbXAiOm51bGwsIkFjdGl2ZUVuZXJneU91dHB1dFQxIjpudWxsLCJSZWFjdGl2ZUVuZXJneU91dHB1dFQxIjpudWxsLCJBY3RpdmVQZWFrUG93ZXJPdXRwdXRUMSI6bnVsbCwiQWN0aXZlUGVha1Bvd2VyT3V0cHV0VDFUaW1lc3RhbXAiOm51bGwsIkFjdGl2ZUVuZXJneU91dHB1dFQyIjpudWxsLCJSZWFjdGl2ZUVuZXJneU91dHB1dFQyIjpudWxsLCJBY3RpdmVQZWFrUG93ZXJPdXRwdXRUMiI6bnVsbCwiQWN0aXZlUGVha1Bvd2VyT3V0cHV0VDJUaW1lc3RhbXAiOm51bGwsIkFjdGl2ZUVuZXJneU91dHB1dFQzIjpudWxsLCJSZWFjdGl2ZUVuZXJneU91dHB1dFQzIjpudWxsLCJBY3RpdmVQZWFrUG93ZXJPdXRwdXRUMyI6bnVsbCwiQWN0aXZlUGVha1Bvd2VyT3V0cHV0VDNUaW1lc3RhbXAiOm51bGwsIkFjdGl2ZUVuZXJneU91dHB1dFQ0IjpudWxsLCJSZWFjdGl2ZUVuZXJneU91dHB1dFQ0IjpudWxsLCJBY3RpdmVQZWFrUG93ZXJPdXRwdXRUNCI6bnVsbCwiQWN0aXZlUGVha1Bvd2VyT3V0cHV0VDRUaW1lc3RhbXAiOm51bGwsIkFjdGl2ZUVuZXJneU91dHB1dFQ1IjpudWxsLCJSZWFjdGl2ZUVuZXJneU91dHB1dFQ1IjpudWxsLCJBY3RpdmVQZWFrUG93ZXJPdXRwdXRUNSI6bnVsbCwiQWN0aXZlUGVha1Bvd2VyT3V0cHV0VDVUaW1lc3RhbXAiOm51bGwsIkFjdGl2ZUVuZXJneU91dHB1dFQ2IjpudWxsLCJSZWFjdGl2ZUVuZXJneU91dHB1dFQ2IjpudWxsLCJBY3RpdmVQZWFrUG93ZXJPdXRwdXRUNiI6bnVsbCwiQWN0aXZlUGVha1Bvd2VyT3V0cHV0VDZUaW1lc3RhbXAiOm51bGwsIkFjdGl2ZUVuZXJneSI6bnVsbCwiUmVhY3RpdmVFbmVyZ3kiOm51bGwsIkFjdGl2ZVBlYWtQb3dlciI6bnVsbCwiQWN0aXZlUGVha1Bvd2VyVGltZXN0YW1wIjpudWxsLCJBY3RpdmVFbmVyZ3lPdXRwdXQiOm51bGwsIlJlYWN0aXZlRW5lcmd5T3V0cHV0IjpudWxsLCJBY3RpdmVQZWFrUG93ZXJPdXRwdXQiOm51bGwsIkFjdGl2ZVBlYWtQb3dlck91dHB1dFRpbWVzdGFtcCI6bnVsbCwiTWVhc3VyZWRWb2x1bWVzVDEiOm51bGwsIkNvbnZlcnRlZFZvbHVtZXNUMSI6bnVsbCwiTWVhc3VyZWRWb2x1bWVzIjpudWxsLCJDb252ZXJ0ZWRWb2x1bWVzIjpudWxsfX19LCJQcm9ncmFtbWluZ1BhcmFtZXRlcnMiOnsiU3VwcGx5UG9pbnRDb2RlIjpudWxsLCJQcmltYXJ5RWxlbWVudFJhdGlvVHJhbnNmb3JtZXIiOm51bGwsIlNlY29uZGFyeUVsZW1lbnRSYXRpb1RyYW5zZm9ybWVyIjpudWxsLCJBdmFpbGFibGVQb3dlclQxIjpudWxsLCJBdmFpbGFibGVQb3dlclQyIjpudWxsLCJBdmFpbGFibGVQb3dlclQzIjpudWxsLCJBdmFpbGFibGVQb3dlclQ0IjpudWxsLCJBdmFpbGFibGVQb3dlclQ1IjpudWxsLCJBdmFpbGFibGVQb3dlclQ2IjpudWxsLCJFbmdhZ2VkUG93ZXJUMSI6bnVsbCwiRW5nYWdlZFBvd2VyVDIiOm51bGwsIkVuZ2FnZWRQb3dlclQzIjpudWxsLCJFbmdhZ2VkUG93ZXJUNCI6bnVsbCwiRW5nYWdlZFBvd2VyVDUiOm51bGwsIkVuZ2FnZWRQb3dlclQ2IjpudWxsLCJBbGxvd2FuY2VQb3dlciI6bnVsbCwiUmVkdWN0aW9uRmFjdG9yIjpudWxsLCJBdXRvbWF0aWNTdXBwbHlCcmVhayI6bnVsbH19XQ==\\\"}\"},\"ErpCode\":\"W\"}";
                    WorkOrderActionRequestV1 action = finalize.TryDeserializeJson<WorkOrderActionRequestV1>(uow.Context.Data.Settings.Dto.Json, null);
                    //WorkOrderFinalizeActionContentV1 fincont = action.Content.Raw.TryDeserializeJson<WorkOrderFinalizeActionContentV1>(null);

                    ErpWorkOrderV1Controller controller = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultCreate = controller.Update(action) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    inTransaction.Cancel = true;
                });
            }
        }


        [Fact(Skip = "For debug use only")]
        public void ErpWorkOrderController_Cancel()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                WorkOrderUpdateStatusActionContentV1 actionContent = new WorkOrderUpdateStatusActionContentV1();
                actionContent.Status = MdmWorkOrderRequestedStatus.Cancel;
                WorkOrderActionRequestV1 action = new WorkOrderActionRequestV1();
                action.Action = MdmWorkOrderActionKind.UpdateStatus;
                action.Id = (new M_PROCKEY() { IDN = "00D4", KPROC = "00003A" }).GetId(uow.Encryptor);
                action.ErpCode = MdmErpCode.TerranovaWorkForce;
                action.Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = actionContent.SerializeAsJson(uow.Context) };

                ErpWorkOrderV1Controller controller = new ErpWorkOrderV1Controller(uow).SetupForTest();
                var resultCreate = controller.Update(action) as TrnWebApiResult<WorkOrderV1>;
                HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
            }
        }

        [Fact(Skip = "For debug use only")]
        public void ErpWorkOrderController_EnqueueWorkForceOrder()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    string idn = SampleORM.SampleIDN;
                    SampleDto.CreateSampleCompany(idn, uow);
                    SampleORM.CreateSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, SampleEnelTwoBeat.SERVER_URL_2BUR, SampleORM.SampleUrlWsSecurityKeysInternalFake, uow, idn);
                    var spm = SampleDto.CreateSampleSupplyPointMeter(MdmServiceKind.Electric, uow);

                    ErpWorkOrderV1Controller controller = new ErpWorkOrderV1Controller(uow).SetupForTest();

                    //Enqueue
                    WorkOrderRequestV1 sampleRequest = WorkOrders
                                                        .Request(MdmServiceKind.Electric, spm.SupplyPoint.Code, spm.Meter.SerialNumber, uow.Context.Data.Settings.Dto)
                                                        .SupplyDisconnectionForFirstGenerationDeviceOfElectricService();

                    var resultCreate = controller.Enqueue(sampleRequest) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseCreate.StatusCode);

                    WorkOrderV1 createdItem = resultCreate.Content.Data;

                    Assert.Equal(sampleRequest.ExternalId, createdItem.ExternalId);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "For debug use only")]
        public void ErpWorkOrderController_CreateSecondGenerationWorkForceOrders()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                //uow.Transactional(inTransaction =>
                //{
                //SampleEntities.CreateSampleCompany(SampleORM.SampleIDN, uow);
                //SampleEntities.CreateSampleCFGNEG(SampleORM.SampleIDN, JMSEnelTwoBeatContants.SECURITY_KEYS_WS_URL_DB_PARAM, SampleEntitiesEnelTwoBeat.KEY_WEB_SERVICE_2BKW, uow);
                //var spm = SampleEntities.CreateSampleSupplyPointMeter(MdmServiceKind.Electric, uow);
                TammMobileWorkOrderV1 tammMobileWorkOrder = null;
                IEnumerable<byte> createdItem = null;
                HttpResponseMessage responseCreate = null;
                ErpWorkOrderV1Controller controller = new ErpWorkOrderV1Controller(uow).SetupForTest();
                WfmWorkOrderRequestV1Builder sampleRequest = null;
                TrnWebApiResult<IEnumerable<byte>> resultCreate;

                string supplyPointCode = "IT250E32462302";
                string deviceSerialNumber = "04E1E5A2111283676";
                string externalCompanyCode = "0000";
                string serializedTammMobileWorkOrder = null;

                //SPO
                sampleRequest = WorkOrders
                                                   .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                   .DiagnosticsResetForElectricService();

                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                //VOL
                sampleRequest = WorkOrders
                                                    .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                    .AccountTransferForSecondGenerationDeviceOfElectricService();

                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                sampleRequest = WorkOrders
                                                    .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                    .AccountTransferForFirstGenerationDeviceOfElectricService();

                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                //LPC
                sampleRequest = WorkOrders
                                                    .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                    .DataReadingLastBillingPeriodElectricService();

                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                //LPP
                sampleRequest = WorkOrders
                                                   .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                   .DataReadingPreviousBillingPeriodElectricService();

                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                //INS
                sampleRequest = WorkOrders
                                                   .WfmRequest(MdmServiceKind.Electric, supplyPointCode, null, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                   .InstallationForSecondGenerationDeviceOfElectricService();

                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                sampleRequest = WorkOrders
                                                   .WfmRequest(MdmServiceKind.Electric, supplyPointCode, null, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                   .InstallationForFirstGenerationDeviceOfElectricService();

                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                //RIM
                sampleRequest = WorkOrders
                                                  .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                  .RemovalElectricService();

                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                //SPO
                sampleRequest = WorkOrders
                                                   .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                   .ShiftingForSecondGenerationDeviceOfElectricService();

                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                sampleRequest = WorkOrders
                                                   .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                   .ShiftingForFirstGenerationDeviceOfElectricService();

                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                //APM
                sampleRequest = WorkOrders
                                                    .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                    .SupplyActivationPostArrearageForSecondGenerationDeviceOfElectricService();

                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                sampleRequest = WorkOrders
                                                    .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                    .SupplyActivationPostArrearageForFirstGenerationDeviceOfElectricService();
                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);


                //DIS
                sampleRequest = WorkOrders
                                                    .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                    .SupplyDisconnectionForSecondGenerationDeviceOfElectricService();

                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                sampleRequest = WorkOrders
                                                    .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                    .SupplyDisconnectionForFirstGenerationDeviceOfElectricService();
                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                //RPM
                sampleRequest = WorkOrders
                                                    .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                    .SupplyReductionForArrearageForSecondGenerationDeviceOfElectricService();

                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                sampleRequest = WorkOrders
                                                    .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                    .SupplyReductionForArrearageForFirstGenerationDeviceOfElectricService();
                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                //DPM
                sampleRequest = WorkOrders
                                                    .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                    .SupplyDisconnectionForArrearageForSecondGenerationDeviceOfElectricService();

                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                sampleRequest = WorkOrders
                                                    .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                    .SupplyDisconnectionForArrearageForFirstGenerationDeviceOfElectricService();
                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                //RIP
                sampleRequest = WorkOrders
                                                    .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                    .DeviceReprogrammingForSecondGenerationDeviceOfElectricService();

                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                sampleRequest = WorkOrders
                                                    .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                    .DeviceReprogrammingForFirstGenerationDeviceOfElectricService();
                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                //ATT
                sampleRequest = WorkOrders
                                                    .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                    .SupplyActivationForSecondGenerationDeviceOfElectricService();

                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                sampleRequest = WorkOrders
                                                    .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                    .SupplyActivationForFirstGenerationDeviceOfElectricService();
                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                //VDC
                sampleRequest = WorkOrders
                                                    .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                    .ContractDataVariationsForSecondGenerationDeviceOfElectricService();

                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                sampleRequest = WorkOrders
                                                    .WfmRequest(MdmServiceKind.Electric, supplyPointCode, deviceSerialNumber, externalCompanyCode, uow.Context.Data.Settings.Dto)
                                                    .ContractDataVariationsForFirstGenerationDeviceOfElectricService();
                resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                createdItem = resultCreate.Content.Data;
                tammMobileWorkOrder = createdItem.ToArray().SafeDecode(uow.Context);
                serializedTammMobileWorkOrder = tammMobileWorkOrder.SerializeAsJson(uow.Context);

                //inTransaction.Cancel = true;
                //});
            }
        }

        [Fact(Skip = "For debug use only")]
        public void ErpWorkOrderController_CreateForWfmSupplyActivation()
        {
            ErpWorkOrderController_CreateForWfmSupplyActivationCore();
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetOnConsoleLogMessage))]
        public void ErpWorkOrderController_CreateForWfmSupplyActivationCore(OnLogMessage logMessage = null)
        {
            TammMobileWorkOrderV1 createdItem = null;

            var context = CreateDbContext(new TrnLoggerStub() { OnLogMessage = logMessage });

            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(context))
            {
                uow.Logger.WriteInfo(nameof(ErpWorkOrderController_CreateForWfmSupplyActivationCore));

                uow.Transactional(inTransaction =>
                {
                    ErpWorkOrderV1Controller controller = new ErpWorkOrderV1Controller(uow).SetupForTest();

                    //CreateForWfm
                    WfmWorkOrderRequestV1 sampleRequest = SampleDto.BuildSampleWfmSupplyActivationWorkOrderRequest(uow.Context.Data.Settings.Dto);
                    sampleRequest.DeviceSerialNumber = "18B4E5MA800002347";
                    sampleRequest.ExternalCompanyCode = "0025";

                    var resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    byte[] workForceData = resultCreate.Content.Data.ToArray();

                    createdItem = Encoding.UTF8.GetString(workForceData, 0, workForceData.Length).DeserializeJson<TammMobileWorkOrderV1>(uow.Context);

                    Assert.Equal(sampleRequest.Code, createdItem.Code);

                    uow.Logger.WriteInfo($"{nameof(ErpWorkOrderController_CreateForWfmSupplyActivation)} CreatedItem:{createdItem.SerializeAsJson(uow.Context)}");

                    inTransaction.Cancel = true;
                });

                //return createdItem;
            }
        }

        [Fact]
        public void ErpWorkOrderController_CreateForWfmValveClosing()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var idn = SampleORM.SampleIDN;
                    SampleDto.CreateSampleCompany(idn, uow);

                    ErpWorkOrderV1Controller controller = new ErpWorkOrderV1Controller(uow).SetupForTest();

                    //CreateForWfm
                    WfmWorkOrderRequestV1 sampleRequest = new WfmWorkOrderRequestV1()
                    {
                        RequestId = SampleGuid1.ToString(),
                        ExternalId = "ODL - 163123 - E",
                        ExternalActivityCode = "MIS001",
                        Code = MdmWorkOrderCode.ValveClosing,
                        SupplyPointCode = SampleORM.SampleCODUTE,
                        DeviceSerialNumber = SampleORM.SampleCODMSE,
                        ExternalCompanyCode = idn,
                        Service = MdmServiceKind.Gas,
                        OperatorDescription = SampleDto.SampleFirstName,
                        Content = new WorkOrderContentV1()
                        {
                            Format = TrnStringRawContentFormat.Json,
                            Raw = null,
                        }
                    };

                    var resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    byte[] workForceData = resultCreate.Content.Data.ToArray();

                    TammMobileWorkOrderV1 createdItem = Encoding.UTF8.GetString(workForceData, 0, workForceData.Length).DeserializeJson<TammMobileWorkOrderV1>(uow.Context);

                    Assert.Equal(sampleRequest.Code, createdItem.Code);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void ErpWorkOrderController_CreateForWfmValveOpeningAuthorization()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var idn = SampleORM.SampleIDN;
                    SampleDto.CreateSampleCompany(idn, uow);

                    ErpWorkOrderV1Controller controller = new ErpWorkOrderV1Controller(uow).SetupForTest();

                    //CreateForWfm
                    WfmWorkOrderRequestV1 sampleRequest = new WfmWorkOrderRequestV1()
                    {
                        RequestId = SampleGuid1.ToString(),
                        ExternalId = "ODL - 163123 - E",
                        ExternalActivityCode = "MIS001",
                        Code = MdmWorkOrderCode.ValveOpeningAuthorization,
                        SupplyPointCode = SampleORM.SampleCODUTE,
                        DeviceSerialNumber = SampleORM.SampleCODMSE,
                        ExternalCompanyCode = idn,
                        Service = MdmServiceKind.Gas,
                        OperatorDescription = SampleDto.SampleFirstName,
                        Content = new WorkOrderContentV1()
                        {
                            Format = TrnStringRawContentFormat.Json,
                            Raw = null,
                        }
                    };

                    var resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    byte[] workForceData = resultCreate.Content.Data.ToArray();

                    TammMobileWorkOrderV1 createdItem = Encoding.UTF8.GetString(workForceData, 0, workForceData.Length).DeserializeJson<TammMobileWorkOrderV1>(uow.Context);

                    Assert.Equal(sampleRequest.Code, createdItem.Code);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void ErpWorkOrderController_CreateForWfmTotalizersReading269()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var idn = SampleORM.SampleIDN;
                    SampleDto.CreateSampleCompany(idn, uow);

                    ErpWorkOrderV1Controller controller = new ErpWorkOrderV1Controller(uow).SetupForTest();

                    //CreateForWfm
                    WfmWorkOrderRequestV1 sampleRequest = new WfmWorkOrderRequestV1()
                    {
                        RequestId = SampleGuid1.ToString(),
                        ExternalId = "ODL - 163123 - E",
                        ExternalActivityCode = "MIS001",
                        Code = MdmWorkOrderCode.TotalizersReading269,
                        SupplyPointCode = SampleORM.SampleCODUTE,
                        DeviceSerialNumber = SampleORM.SampleCODMSE,
                        ExternalCompanyCode = idn,
                        Service = MdmServiceKind.Gas,
                        OperatorDescription = SampleDto.SampleFirstName,
                        Content = new WorkOrderContentV1()
                        {
                            Format = TrnStringRawContentFormat.Json,
                            Raw = null,
                        }
                    };

                    var resultCreate = controller.CreateForWfm(sampleRequest) as TrnWebApiResult<IEnumerable<byte>>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    byte[] workForceData = resultCreate.Content.Data.ToArray();

                    TammMobileWorkOrderV1 createdItem = Encoding.UTF8.GetString(workForceData, 0, workForceData.Length).DeserializeJson<TammMobileWorkOrderV1>(uow.Context);

                    Assert.Equal(sampleRequest.Code, createdItem.Code);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
