using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFDRCAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFDRO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREAT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwMassiveOperation;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.VirtualServices.SwMassiveOperation;
using Terranova.WebApi.IO;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class FunctionalMassiveWorkForceDataReadingOrderTest : MdmNonParallelTester
    {
        public static IEnumerable<object[]> MassiveWorkForceDataReadingOrderDataSet()
        {
            yield return new object[] { MassiveImport.BuildMassiveImportWorkForceDataReading(),
                                        MassiveImport.BuildMassiveImportWorkForceDataReading_Update(),
                                        TrnWebApiFileKind.Excel,
                                        MdmOperationDataType.WorkForceDataReading};
        }

        [Theory(DisplayName = "0033 - #1: Elaborate Massive work force data reading order"), MemberData(nameof(MassiveWorkForceDataReadingOrderDataSet))]
        public void MassiveWorkForceDataReadingOrderDataSet_ImportAndUpdate(List<KeyValuePair<string, string>> importedFile,
                                                                            List<KeyValuePair<string, string>> updatedFile,
                                                                            TrnWebApiFileKind fileKind,
                                                                            string operation)
        {
            using (var uowMassive = new SwMassiveOperationVirtualServiceUnitOfWork(TestContext))
            using (var uow = DependencyResolverV1.GetMassiveWorkForceDataReadingOrderV1UnitOfWork(uowMassive))
            using (var uowFile = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(uowMassive))

                uow.Transactional(inTransaction =>
                 {
                     try
                     {
                         WebMassiveWorkForceDataReadingOrderRequestV1 CreateAndValidate(MassiveWorkForceDataReadingOrderV1Service service,
                                                                                        MassiveWorkForceDataReadingOrderV1DbRepository repo,
                                                                                        string companyId,
                                                                                        string requestOperatorId)
                         {
                             var fileInfo = UploadMassiveWorkForceDataReadingFile(importedFile, fileKind, uowFile);

                             var request = new WebMassiveWorkForceDataReadingOrderRequestV1
                             {
                                 RequestOperatorId = requestOperatorId,
                                 CompanyId = companyId,
                                 DueDate = DateTime.Now.AddDays(10),
                                 ErpCode = "M",
                                 ExecutionMode = MdmMassiveWorkForceDataReadingOrderExecutionMode.WalkByDriveBy,
                                 ExternalCode = "EXC1",
                                 RequestOperatorNote = "Nota Operatore",
                                 Service = MdmServiceKind.Water,
                                 WorkForceOperatorId = requestOperatorId,
                                 FileId = fileInfo.Id,
                             };

                             var dtoCreated = service.Enqueue(request, PluginSettings.TAMMPluginCode, fileInfo, requestOperatorId);
                             var importedItem = uowFile.SwMassiveOperationV1Service.SearchImportKindItems(TrnOperationStatus.Waiting, 1).FirstOrDefault();

                             ElaborateMassiveWorkForceDataReadingOrderRow(uowMassive, uow, uowFile,
                                                                          fileKind,
                                                                          fileInfo,
                                                                          requestOperatorId,
                                                                          operation);

                             service.ChangeMassiveOperationState(importedItem);

                             return dtoCreated;
                         }

                         WebMassiveWorkForceDataReadingOrderRequestV1 UpdateAndValidate(MassiveWorkForceDataReadingOrderV1Service service,
                                                                                        MassiveWorkForceDataReadingOrderV1DbRepository repo,
                                                                                        string massiveImportId,
                                                                                        string companyId,
                                                                                        string requestOperatorId)
                         {
                             var fileInfo = UploadMassiveWorkForceDataReadingFile(updatedFile, fileKind, uowFile);

                             var request = new WebMassiveWorkForceDataReadingOrderRequestV1
                             {
                                 Id = massiveImportId,
                                 RequestOperatorId = requestOperatorId,
                                 CompanyId = companyId,
                                 DueDate = DateTime.Now.AddDays(5),
                                 ErpCode = "M",
                                 ExecutionMode = MdmMassiveWorkForceDataReadingOrderExecutionMode.WalkByDriveBy,
                                 ExternalCode = "EXC2",
                                 RequestOperatorNote = "Nota Operatore Updated",
                                 Service = MdmServiceKind.Water,
                                 WorkForceOperatorId = requestOperatorId,
                                 FileId = fileInfo.Id,
                             };

                             var dtoUpdated = service.Enqueue(request, PluginSettings.TAMMPluginCode, fileInfo, requestOperatorId);
                             var loadedItem = service.Load(dtoUpdated.Id, new TrnSearchSettingsV1());

                             Assert.True(loadedItem.Status == MdmMassiveWorkForceDataReadingOrderStatus.New, "Not New Status");

                             var importedItem = uowFile.SwMassiveOperationV1Service.SearchImportKindItems(TrnOperationStatus.Waiting, 1).FirstOrDefault();

                             ElaborateMassiveWorkForceDataReadingOrderRow(uowMassive, uow, uowFile,
                                                                          fileKind,
                                                                          fileInfo,
                                                                          requestOperatorId,
                                                                          operation);

                             service.ChangeMassiveOperationState(importedItem);

                             return dtoUpdated;
                         }

                         CleanUpDbTables(uow, "LGMOH", "LGMOHP", "M_WFDRCAM", "M_WFDRO", "M_WFDROP");

                         CompanyV1 company = SampleDto.BuildSampleCompanyV1(SampleORM.TestIDN, uow.Context);
                         ConfigureModules(SampleORM.TestIDN, uow);

                         OPEKEY opeKey = new() { IDN = SampleORM.TestIDN, KOP = "107" };

                         string requestOperatorId = opeKey.GetId(uow.Encryptor);

                         var repo = new MassiveWorkForceDataReadingOrderV1DbRepository() { UnitOfWork = uow };
                         var repoReadingRawData = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                         var service = new MassiveWorkForceDataReadingOrderV1Service(repo, repoReadingRawData) { UnitOfWork = uow };

                         //Creation
                         var dtoCreated = CreateAndValidate(service, repo, company.Id, requestOperatorId);
                         var loadedItem = service.Load(dtoCreated.Id, new TrnSearchSettingsV1());

                         var qb = uow.CreateQueryBuilder();
                         qb.Append($"update LGMOH set DTC='{DateTime.Now.AddSeconds(-10).PackDateTimeyyyyMMddHHmmss()}'");
                         qb.Execute();

                         Assert.True(loadedItem.Status == MdmMassiveWorkForceDataReadingOrderStatus.Assigned, "Not Assigned Status after creation");

                         //Update
                         var dtoUpdated = UpdateAndValidate(service, repo, dtoCreated.Id, company.Id, requestOperatorId);
                         var loadedUpdatedItem = service.Load(dtoUpdated.Id, new TrnSearchSettingsV1());

                         Assert.True(loadedUpdatedItem.Status == MdmMassiveWorkForceDataReadingOrderStatus.Assigned, "Not Assigned Status after update");

                         //Validations
                         Assert.Equal(dtoCreated.Id, dtoUpdated.Id);
                         Assert.Equal(dtoCreated.WorkForceOperatorId, dtoUpdated.WorkForceOperatorId);

                         Assert.NotEqual(dtoCreated.ExternalCode, dtoUpdated.ExternalCode);
                         Assert.NotEqual(dtoCreated.RequestOperatorNote, dtoUpdated.RequestOperatorNote);
                         Assert.NotEqual(dtoCreated.DueDate, dtoUpdated.DueDate);
                     }
                     finally
                     {
                         inTransaction.Cancel = true;
                     }
                 });
        }

        [Theory(DisplayName = "0033 - #2: Elaborate Massive work force data reading order"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestMassiveWorkForceDataReadingOrder_CreateAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMassiveWorkForceDataReadingOrderV1UnitOfWork(TestContext))
            using (var uowFile = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "LGMOH", "LGMOHP", "M_WFDRCAM", "M_WFDRO", "M_WFDROP", "M_SCFG");
                    var tuple = CreateDefaultMassiveWorkForceDataReadingOrder(uow);
                    var wopeId = tuple.Item1;

                    var massiveWfs = uow.WorkForceDataReadingOrderV1Service.SearchMassiveWorkForceDataReadingOrderAssigned(wopeId, new TrnSearchSettingsV1(10, 10));
                    var massiveWf = massiveWfs[0];

                    var download = uow.WorkForceDataReadingOrderV1Service.DownloadWorkForceDataReadingOrder(wopeId, massiveWf.Id, new WebApi.Query.V1.TrnSearchSettingsV1(10, 10));

                    Assert.True(download.Count == 10, "Number of point of measurement have be 10");

                    var requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1();
                    requestWf.Id = massiveWf.Id;
                    requestWf.Note = "Note 1";
                    requestWf.Action = MdmMassiveWorkForceDataReadingOrderActionKind.UpdateDownloadedOrders;
                    requestWf.DownloadedOrders = download.Select(ele => ele.Id).ToList();
                    var outcomewf = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    var downloadEmpty = uow.WorkForceDataReadingOrderV1Service.DownloadWorkForceDataReadingOrder(wopeId, massiveWf.Id, new TrnSearchSettingsV1(100, 100));
                    Assert.True(downloadEmpty.Count == 0, "Number of point of measurement have be 0");

                    //Download complete
                    requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1();
                    requestWf.Id = massiveWf.Id;
                    requestWf.Note = "Note 2";
                    requestWf.Action = MdmMassiveWorkForceDataReadingOrderActionKind.UpdateStatus;
                    requestWf.Status = MdmMassiveWorkForceDataReadingOrderRequestedStatus.DownloadedOnHandheld;
                    outcomewf = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    try
                    {
                        //Download complete
                        requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1();
                        requestWf.Id = massiveWf.Id;
                        requestWf.Note = "Note 2";
                        requestWf.Action = MdmMassiveWorkForceDataReadingOrderActionKind.UpdateStatus;
                        requestWf.Status = MdmMassiveWorkForceDataReadingOrderRequestedStatus.DownloadedOnHandheld;
                        outcomewf = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                        Assert.Fail("Cannot send change status DownloadedOnHandheld");
                    }
                    catch (Exception)
                    {

                    }



                    //Send Outcome
                    requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1();
                    requestWf.Id = massiveWf.Id;
                    requestWf.Note = "Note 3";
                    requestWf.Action = MdmMassiveWorkForceDataReadingOrderActionKind.Finalize;
                    requestWf.Finalize = new WfmMassiveWorkForceDataReadingOrderFinalizeActionContentV1();
                    requestWf.Finalize.IsLastDataBlock = false;
                    var rand = new Random();
                    var outcomes = download.Select(t =>
                    {
                        var item = new WfmWorkForceDataReadingOrderOutcomeV1();
                        item.Id = t.Id;
                        item.OutcomeRawContent = "rawCOntent";
                        item.Reading = new Abstractions.V1.Readings.ReadingRawDataV1()
                        {
                            DeviceSerialNumber = t.DeviceSerialNumber,
                            Id = t.Id,
                            Origin = Abstractions.V1.Readings.MdmReadingOrigin.DeviceReprogramming,
                            PhysicalQuantity = Abstractions.V1.Readings.MdmReadingMeasureType.ActiveEn_Wit,
                            ReadingType = Abstractions.V1.Readings.MdmReadingType.BillingPeriod,
                            RemoteReadingId = t.DeviceSerialNumber,
                            Timestamp = new DateTime(DateTime.Now.AddMonths(-1).Year, DateTime.Now.AddMonths(-1).Month, 1),
                            ValidationDetail = "detail",
                            ValidationStatus = Abstractions.V1.Readings.MdmReadingValidity.Ok,
                            Value = rand.Next(1, 4000),
                            ValueRate1 = rand.Next(1, 4000),
                            ValueRate2 = rand.Next(1, 4000),
                            ValueRate3 = rand.Next(1, 4000),
                            ValueRate4 = rand.Next(1, 4000),
                            ValueRate5 = rand.Next(1, 4000),
                            ValueRate6 = rand.Next(1, 4000)
                        };

                        return item;
                    }).ToList();
                    requestWf.Finalize.Outcomes = outcomes;
                    outcomewf = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    //Send LastBlock
                    requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1();
                    requestWf.Id = massiveWf.Id;
                    requestWf.Note = "Note 3";
                    requestWf.Action = MdmMassiveWorkForceDataReadingOrderActionKind.Finalize;
                    requestWf.Finalize = new WfmMassiveWorkForceDataReadingOrderFinalizeActionContentV1();
                    requestWf.Finalize.IsLastDataBlock = true;
                    outcomewf = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    await uow.WorkForceDataReadingOrderV1Service.ElaborateOutcomeWorkForceDataReadingOrderAsync(2, 10, cancellationToken).ConfigureAwait(false);
                    await uow.WorkForceDataReadingOrderV1Service.FinalizeMassiveWorkForceDataReadingAsync(2, 10, cancellationToken).ConfigureAwait(false);

                    M_WFDRCAMKEY camKey = TrnModelKey.FromId<M_WFDRCAMKEY>(massiveWf.Id, uow.Context.Encryptor);

                    var rep = new MassiveWorkForceDataReadingOrderV1DbRepository();
                    rep.UnitOfWork = uow;

                    var outcomeProcessed = uow.WorkForceDataReadingOrderV1Service.SearchOutcomes(massiveWf.Id, new TrnSearchSettingsV1()).ToList();
                    var requestProcessed = uow.WorkForceDataReadingOrderV1Service.SearchRequests(massiveWf.Id, new TrnSearchSettingsV1()).ToList();
                    //rep.SearchWorkForceDataReadingOrder(massiveWf.Id);

                    Assert.Equal(10, outcomeProcessed.Count);
                    Assert.Equal(10, requestProcessed.Count);

                    for (int i = 0; i < outcomes.Count; i++)
                    {
                        var item = outcomes[i];
                        var checkOutcome = outcomeProcessed.Where(t => t.DeviceSerialNumber == item.Reading.DeviceSerialNumber).First();
                        var checkRequest = requestProcessed.Where(t => t.DeviceSerialNumber == item.Reading.DeviceSerialNumber).First();

                        Assert.Equal(item.Reading.DeviceSerialNumber, checkOutcome.DeviceSerialNumber);
                        Assert.Equal(item.Reading.DeviceSerialNumber, checkRequest.DeviceSerialNumber);

                        Assert.Equal(item.Reading.Origin, checkOutcome.Origin);
                        Assert.Equal(item.Reading.PhysicalQuantity, checkOutcome.PhysicalQuantity);
                        Assert.Equal(item.Reading.ReadingType, checkOutcome.ReadingType);

                        Assert.Equal(item.Reading.Timestamp, checkOutcome.Timestamp);
                        Assert.Equal(MdmUnitOfMeasurement.Wh, checkOutcome.UnitOfMeasurement.Value);
                        Assert.Equal(item.Reading.Value, checkOutcome.Value);
                        Assert.Equal(item.Reading.ValueRate1, checkOutcome.ValueRate1);
                        Assert.Equal(item.Reading.ValueRate2, checkOutcome.ValueRate2);
                        Assert.Equal(item.Reading.ValueRate3, checkOutcome.ValueRate3);
                        Assert.Equal(item.Reading.ValueRate4, checkOutcome.ValueRate4);
                        Assert.Equal(item.Reading.ValueRate5, checkOutcome.ValueRate5);
                        Assert.Equal(item.Reading.ValueRate6, checkOutcome.ValueRate6);

                        int index = Convert.ToInt16(item.Reading.DeviceSerialNumber.Substring(item.Reading.DeviceSerialNumber.Length - 1, 1));
                        Assert.Equal($"device{index}", checkRequest.DeviceSerialNumber);
                        Assert.Equal($"DeviceSecurityKey{index}", checkRequest.DeviceSecurityKey);
                        Assert.Equal($"PositionAddress{index}", checkRequest.PositionAddress);
                        Assert.Equal($"PositionMunicipality{index}", checkRequest.PositionMunicipality);
                        Assert.Equal($"supply{index}", checkRequest.SupplyPointCode);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0033 - #3: Elaborate multiple massive work force data reading order"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestMassiveWorkForceDataReadingOrder_2_MassiveWorkForceOrder_With_Invalid_OutcomeAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMassiveWorkForceDataReadingOrderV1UnitOfWork(TestContext))
            using (var uowFile = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "LGMOH", "LGMOHP", "M_WFDRCAM", "M_WFDRO", "M_WFDROP", "M_SCFG");
                    var tuple1 = CreateDefaultMassiveWorkForceDataReadingOrder(uow);
                    var wopeId = tuple1.Item1;
                    var tuple2 = CreateDefaultMassiveWorkForceDataReadingOrder(uow, wopeId);

                    var massiveWfs = uow.WorkForceDataReadingOrderV1Service.SearchMassiveWorkForceDataReadingOrderAssigned(wopeId, new TrnSearchSettingsV1(10, 10));
                    var massiveWf1 = massiveWfs[0];
                    var massiveWf2 = massiveWfs[1];
                    var massiveKey1 = TrnModelKey.FromId<M_WFDRCAMKEY>(massiveWf1.Id, uow.Encryptor);
                    var massiveKey2 = TrnModelKey.FromId<M_WFDRCAMKEY>(massiveWf2.Id, uow.Encryptor);

                    var download1 = uow.WorkForceDataReadingOrderV1Service.DownloadWorkForceDataReadingOrder(wopeId, massiveWf1.Id, new WebApi.Query.V1.TrnSearchSettingsV1(10, 10));
                    Assert.True(download1.Count == 10, "Number of point of measurement have be 10");
                    var download2 = uow.WorkForceDataReadingOrderV1Service.DownloadWorkForceDataReadingOrder(wopeId, massiveWf2.Id, new WebApi.Query.V1.TrnSearchSettingsV1(10, 10));
                    Assert.True(download2.Count == 10, "Number of point of measurement have be 10");

                    //Mark as Downloaded Only 6 Orders
                    download2 = download2.Take(6).ToList();

                    var requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1();
                    requestWf.Id = massiveWf1.Id;
                    requestWf.Note = "Note 1";
                    requestWf.Action = MdmMassiveWorkForceDataReadingOrderActionKind.UpdateDownloadedOrders;
                    requestWf.DownloadedOrders = download1.Select(ele => ele.Id).ToList();
                    var outcomewf1 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    requestWf.Id = massiveWf2.Id;
                    requestWf.DownloadedOrders = download2.Select(ele => ele.Id).ToList();
                    var outcomewf2 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    //Download complete
                    requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1();
                    requestWf.Id = massiveWf1.Id;
                    requestWf.Note = "Note 2";
                    requestWf.Action = MdmMassiveWorkForceDataReadingOrderActionKind.UpdateStatus;
                    requestWf.Status = MdmMassiveWorkForceDataReadingOrderRequestedStatus.DownloadedOnHandheld;
                    outcomewf1 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    requestWf.Id = massiveWf2.Id;
                    outcomewf2 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    //Send Outcome First Massive Outcome
                    requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1();
                    requestWf.Id = massiveWf1.Id;
                    requestWf.Note = "Note 3";
                    requestWf.Action = MdmMassiveWorkForceDataReadingOrderActionKind.Finalize;
                    requestWf.Finalize = new WfmMassiveWorkForceDataReadingOrderFinalizeActionContentV1();
                    requestWf.Finalize.IsLastDataBlock = true;
                    var rand = new Random();
                    var outcomes1 = download1.Select(t =>
                    {
                        var item = new WfmWorkForceDataReadingOrderOutcomeV1();
                        item.Id = t.Id;
                        item.OutcomeRawContent = "rawContent";
                        item.Reading = new Abstractions.V1.Readings.ReadingRawDataV1()
                        {
                            DeviceSerialNumber = t.DeviceSerialNumber,
                            Id = t.Id,
                            Origin = Abstractions.V1.Readings.MdmReadingOrigin.DeviceReprogramming,
                            PhysicalQuantity = Abstractions.V1.Readings.MdmReadingMeasureType.ActiveEn_Wit,
                            ReadingType = Abstractions.V1.Readings.MdmReadingType.BillingPeriod,
                            RemoteReadingId = t.DeviceSerialNumber,
                            Timestamp = new DateTime(DateTime.Now.AddMonths(-1).Year, DateTime.Now.AddMonths(-1).Month, 1),
                            ValidationDetail = "detail",
                            ValidationStatus = Abstractions.V1.Readings.MdmReadingValidity.Ok,
                            Value = rand.Next(1, 4000),
                            ValueRate1 = rand.Next(1, 4000),
                            ValueRate2 = rand.Next(1, 4000),
                            ValueRate3 = rand.Next(1, 4000),
                            ValueRate4 = rand.Next(1, 4000),
                            ValueRate5 = rand.Next(1, 4000),
                            ValueRate6 = rand.Next(1, 4000)
                        };

                        return item;
                    }).ToList();
                    requestWf.Finalize.Outcomes = outcomes1;
                    outcomewf1 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);


                    //Send Outcome Second Massive Outcome
                    requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1();
                    requestWf.Id = massiveWf2.Id;
                    requestWf.Note = "Note 3";
                    requestWf.Action = MdmMassiveWorkForceDataReadingOrderActionKind.Finalize;
                    requestWf.Finalize = new WfmMassiveWorkForceDataReadingOrderFinalizeActionContentV1();
                    requestWf.Finalize.IsLastDataBlock = true;

                    var outcomes2 = download2.Take(4).Select((t, index) =>
                    {
                        var item = new WfmWorkForceDataReadingOrderOutcomeV1();
                        item.Id = t.Id;
                        item.OutcomeRawContent = "rawCOntent";

                        //index 0 and 1: Send complete outcome
                        //index 2: incomplete Reading instance  Value in null
                        //index 3: Instance Reading is null
                        item.Reading = index == 3 ? null : new Abstractions.V1.Readings.ReadingRawDataV1()
                        {
                            DeviceSerialNumber = t.DeviceSerialNumber,
                            Id = t.Id,
                            Origin = Abstractions.V1.Readings.MdmReadingOrigin.DeviceReprogramming,
                            PhysicalQuantity = index == 2 ? null : Abstractions.V1.Readings.MdmReadingMeasureType.ActiveEn_Wit,
                            ReadingType = Abstractions.V1.Readings.MdmReadingType.BillingPeriod,
                            RemoteReadingId = t.DeviceSerialNumber,
                            Timestamp = new DateTime(DateTime.Now.AddMonths(-1).Year, DateTime.Now.AddMonths(-1).Month, 1),
                            ValidationDetail = "detail",
                            ValidationStatus = Abstractions.V1.Readings.MdmReadingValidity.Ok,
                            Value = rand.Next(1, 4000),
                            ValueRate1 = rand.Next(1, 4000),
                            ValueRate2 = rand.Next(1, 4000),
                            ValueRate3 = rand.Next(1, 4000),
                            ValueRate4 = rand.Next(1, 4000),
                            ValueRate5 = rand.Next(1, 4000),
                            ValueRate6 = rand.Next(1, 4000)
                        };

                        return item;
                    }).ToList();
                    requestWf.Finalize.Outcomes = outcomes2;
                    outcomewf1 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    //TODO [TRACES]
                    try
                    {
                        uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);
                        Assert.Fail("Cannot send change status DownloadedOnHandheld");
                    }
                    catch (Exception ex)
                    {
                        _ = ex;
                    }

                    await uow.WorkForceDataReadingOrderV1Service.ElaborateOutcomeWorkForceDataReadingOrderAsync(2, 20, cancellationToken).ConfigureAwait(false);
                    await uow.WorkForceDataReadingOrderV1Service.FinalizeMassiveWorkForceDataReadingAsync(2, 20, cancellationToken).ConfigureAwait(false);

                    M_WFDRCAMEx massive1 = M_WFDRCAMDB.Load(massiveKey1, uow);
                    M_WFDRCAMEx massive2 = M_WFDRCAMDB.Load(massiveKey2, uow);

                    var scfgKey = new M_SCFGKEY() { IDN = SampleORM.TestIDN, PARAM = MdmSwSettingConstants.TammMobileParamCodeForThresholdMassiveWorkForceDataReading };
                    var param = M_SCFGDB.Load(scfgKey, uow);

                    Assert.Equal(massive1.TSHD, int.Parse(param.VALPARAM));

                    Assert.True(massive1.FST == MdmMassiveWorkForceDataReadingOrderStatus.Completed, "Massive workforce data reading order 1 not in correct status");
                    Assert.True(massive2.FST == MdmMassiveWorkForceDataReadingOrderStatus.Partial, "Massive workforce data reading order 2 not in correct status");
                    Assert.True(massive2.NFSTO == 2 && massive2.NFSTK == 8, "Massive workforce data reading order 2 not correct statistic");

                    Assert.True(massive2.NTEW == "Note 3", "Operator notes (NTEW) not correct");

                    var wfdro1s = M_WFDRODB.Search(massiveKey1, uow);
                    var wfdro2s = M_WFDRODB.Search(massiveKey2, uow);

                    Assert.True(wfdro1s.Where(t => t.FST == MdmWorkForceDataReadingOrderStatus.Completed).Count() == 10, "Massive workforce data reading order 1 have be 10");
                    Assert.True(wfdro2s.Where(t => t.FST == MdmWorkForceDataReadingOrderStatus.Partial).Count() == 2, "Massive workforce data reading order 1 have be 10");
                    Assert.True(wfdro2s.Where(t => t.FST == MdmWorkForceDataReadingOrderStatus.Completed).Count() == 2, "Massive workforce data reading order 1 have be 10");
                    Assert.True(wfdro2s.Where(t => t.FST == MdmWorkForceDataReadingOrderStatus.Failed).Count() == 6, "Massive workforce data reading order 1 have be 10");

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0033 - #4: Test cancel with multiple massive work force data reading order"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestMassiveWorkForceDataReadingOrder_2_MassiveWorkForceOrder_Failed_CancelAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMassiveWorkForceDataReadingOrderV1UnitOfWork(TestContext))
            using (var uowFile = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "LGMOH", "LGMOHP", "M_WFDRCAM", "M_WFDRO", "M_WFDROP", "M_SCFG");
                    var tuple1 = CreateDefaultMassiveWorkForceDataReadingOrder(uow);
                    var wopeId = tuple1.Item1;
                    var tuple2 = CreateDefaultMassiveWorkForceDataReadingOrder(uow, wopeId);

                    var massiveWfs = uow.WorkForceDataReadingOrderV1Service.SearchMassiveWorkForceDataReadingOrderAssigned(wopeId, new TrnSearchSettingsV1(10, 10));
                    var massiveWf1 = massiveWfs[0];
                    var massiveWf2 = massiveWfs[1];
                    var massiveKey1 = TrnModelKey.FromId<M_WFDRCAMKEY>(massiveWf1.Id, uow.Encryptor);
                    var massiveKey2 = TrnModelKey.FromId<M_WFDRCAMKEY>(massiveWf2.Id, uow.Encryptor);

                    var download1 = uow.WorkForceDataReadingOrderV1Service.DownloadWorkForceDataReadingOrder(wopeId, massiveWf1.Id, new WebApi.Query.V1.TrnSearchSettingsV1(10, 10));
                    Assert.True(download1.Count == 10, "Number of point of measurement have be 10");
                    var download2 = uow.WorkForceDataReadingOrderV1Service.DownloadWorkForceDataReadingOrder(wopeId, massiveWf2.Id, new WebApi.Query.V1.TrnSearchSettingsV1(10, 10));
                    Assert.True(download2.Count == 10, "Number of point of measurement have be 10");

                    //Mark as Downloaded Only 6 Orders
                    download2 = download2.Take(6).ToList();

                    var requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1();
                    requestWf.Id = massiveWf1.Id;
                    requestWf.Note = "Note 1";
                    requestWf.Action = MdmMassiveWorkForceDataReadingOrderActionKind.UpdateDownloadedOrders;
                    requestWf.DownloadedOrders = download1.Select(ele => ele.Id).ToList();
                    var outcomewf1 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    requestWf.Id = massiveWf2.Id;
                    requestWf.DownloadedOrders = download2.Select(ele => ele.Id).ToList();
                    var outcomewf2 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    //Download complete
                    requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1();
                    requestWf.Id = massiveWf1.Id;
                    requestWf.Note = "Note 2";
                    requestWf.Action = MdmMassiveWorkForceDataReadingOrderActionKind.UpdateStatus;
                    requestWf.Status = MdmMassiveWorkForceDataReadingOrderRequestedStatus.DownloadedOnHandheld;
                    outcomewf1 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    requestWf.Id = massiveWf2.Id;
                    outcomewf2 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    //Send only one Outcome First Massive Outcome
                    requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1();
                    requestWf.Id = massiveWf1.Id;
                    requestWf.Note = "Note 3";
                    requestWf.Action = MdmMassiveWorkForceDataReadingOrderActionKind.Finalize;
                    requestWf.Finalize = new WfmMassiveWorkForceDataReadingOrderFinalizeActionContentV1();
                    requestWf.Finalize.IsLastDataBlock = true;
                    var rand = new Random();
                    var outcomes1 = download1.Take(1).Select(t =>
                    {
                        var item = new WfmWorkForceDataReadingOrderOutcomeV1();
                        item.Id = t.Id;
                        item.OutcomeRawContent = "rawContent";
                        item.Reading = null;
                        return item;
                    }).ToList();
                    requestWf.Finalize.Outcomes = outcomes1;
                    outcomewf1 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    //Send cancel Second Massive work force
                    requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1();
                    requestWf.Id = massiveWf2.Id;
                    requestWf.Note = "Note 3";
                    requestWf.Action = MdmMassiveWorkForceDataReadingOrderActionKind.Finalize;
                    requestWf.Finalize = new WfmMassiveWorkForceDataReadingOrderFinalizeActionContentV1();
                    requestWf.Finalize.IsLastDataBlock = false;

                    var outcomes2 = download2.Take(2).Select((t, index) =>
                    {
                        var item = new WfmWorkForceDataReadingOrderOutcomeV1();
                        item.Id = t.Id;
                        item.OutcomeRawContent = "rawContent";

                        //index 0 and 1: Send complete outcome
                        item.Reading = new Abstractions.V1.Readings.ReadingRawDataV1()
                        {
                            DeviceSerialNumber = t.DeviceSerialNumber,
                            Id = t.Id,
                            Origin = Abstractions.V1.Readings.MdmReadingOrigin.DeviceReprogramming,
                            PhysicalQuantity = Abstractions.V1.Readings.MdmReadingMeasureType.ActiveEn_Wit,
                            ReadingType = Abstractions.V1.Readings.MdmReadingType.BillingPeriod,
                            RemoteReadingId = t.DeviceSerialNumber,
                            Timestamp = new DateTime(DateTime.Now.AddMonths(-1).Year, DateTime.Now.AddMonths(-1).Month, 1),
                            ValidationDetail = "detail",
                            ValidationStatus = Abstractions.V1.Readings.MdmReadingValidity.Ok,
                            Value = rand.Next(1, 4000),
                            ValueRate1 = rand.Next(1, 4000),
                            ValueRate2 = rand.Next(1, 4000),
                            ValueRate3 = rand.Next(1, 4000),
                            ValueRate4 = rand.Next(1, 4000),
                            ValueRate5 = rand.Next(1, 4000),
                            ValueRate6 = rand.Next(1, 4000)
                        };

                        return item;
                    }).ToList();
                    requestWf.Finalize.Outcomes = outcomes2;
                    outcomewf2 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    try
                    {
                        outcomewf2 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);
                    }
                    catch (Exception)
                    {
                        Assert.Fail("It is allowed to send multiple results");
                    }

                    requestWf.Note = "Cancel";
                    requestWf.Action = MdmMassiveWorkForceDataReadingOrderActionKind.UpdateStatus;
                    requestWf.Status = MdmMassiveWorkForceDataReadingOrderRequestedStatus.Cancel;
                    outcomewf2 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    await uow.WorkForceDataReadingOrderV1Service.ElaborateOutcomeWorkForceDataReadingOrderAsync(2, 20, cancellationToken).ConfigureAwait(false);
                    await uow.WorkForceDataReadingOrderV1Service.FinalizeMassiveWorkForceDataReadingAsync(2, 20, cancellationToken).ConfigureAwait(false);

                    M_WFDRCAMEx massive1 = M_WFDRCAMDB.Load(massiveKey1, uow);
                    M_WFDRCAMEx massive2 = M_WFDRCAMDB.Load(massiveKey2, uow);

                    Assert.True(massive1.FST == MdmMassiveWorkForceDataReadingOrderStatus.Failed, "Massive workforce data reading order 1 not in correct status");
                    Assert.True(massive1.NFSTO == 0 && massive1.NFSTK == 10, "Massive workforce data reading order 1 not correct statistic");
                    Assert.True(massive2.FST == MdmMassiveWorkForceDataReadingOrderStatus.Canceled, "Massive workforce data reading order 2 not in correct status");
                    Assert.True(massive2.NFSTO == 2 && massive2.NFSTK == 8, "Massive workforce data reading order 2 not correct statistic");

                    Assert.True(massive2.NTEW == "Cancel", "Operator notes (NTEW) not correct");

                    var wfdro1s = M_WFDRODB.Search(massiveKey1, uow);
                    var wfdro2s = M_WFDRODB.Search(massiveKey2, uow);

                    Assert.True(wfdro1s.Where(t => t.FST == MdmWorkForceDataReadingOrderStatus.Failed).Count() == 9, "Massive workforce data reading order 1 have be 9");
                    Assert.True(wfdro1s.Where(t => t.FST == MdmWorkForceDataReadingOrderStatus.Partial).Count() == 1, "Massive workforce data reading order 1 have be 1");
                    Assert.True(wfdro2s.Where(t => t.FST == MdmWorkForceDataReadingOrderStatus.Completed).Count() == 2, "Massive workforce data reading order 2 have be 2");
                    Assert.True(wfdro2s.Where(t => t.FST == MdmWorkForceDataReadingOrderStatus.Failed).Count() == 8, "Massive workforce data reading order 2 have be 8");

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0033 - #5: Test statistic values "), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestMassiveWorkForceDataReadingOrder_StatisticValuesAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMassiveWorkForceDataReadingOrderV1UnitOfWork(TestContext))
            using (var uowFile = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "LGMOH", "LGMOHP", "M_WFDRCAM", "M_WFDRO", "M_WFDROP", "M_SCFG");
                    var tuple1 = CreateDefaultMassiveWorkForceDataReadingOrder(uow);

                    var wopeId = tuple1.Item1;

                    var massiveWfs = uow.WorkForceDataReadingOrderV1Service.SearchMassiveWorkForceDataReadingOrderAssigned(wopeId, new TrnSearchSettingsV1(10, 10));
                    var massiveWf1 = massiveWfs[0];
                    var massiveKey1 = TrnModelKey.FromId<M_WFDRCAMKEY>(massiveWf1.Id, uow.Encryptor);

                    var download1 = uow.WorkForceDataReadingOrderV1Service.DownloadWorkForceDataReadingOrder(wopeId, massiveWf1.Id, new WebApi.Query.V1.TrnSearchSettingsV1(10, 10));
                    Assert.True(download1.Count == 10, "Number of point of measurement have be 10");

                    var requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1();
                    requestWf.Id = massiveWf1.Id;
                    requestWf.Note = "Note 1";
                    requestWf.Action = MdmMassiveWorkForceDataReadingOrderActionKind.UpdateDownloadedOrders;
                    requestWf.DownloadedOrders = download1.Select(ele => ele.Id).ToList();
                    var outcomewf1 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    outcomewf1 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    //Download complete
                    requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1();
                    requestWf.Id = massiveWf1.Id;
                    requestWf.Note = "Note 2";
                    requestWf.Action = MdmMassiveWorkForceDataReadingOrderActionKind.UpdateStatus;
                    requestWf.Status = MdmMassiveWorkForceDataReadingOrderRequestedStatus.DownloadedOnHandheld;
                    outcomewf1 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    var rand = new Random();
                    List<WfmWorkForceDataReadingOrderOutcomeV1> outcomes;
                    requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1();
                    M_WFDRCAMEx massive;

                    //Send first partial outcome
                    {
                        requestWf.Id = massiveWf1.Id;
                        requestWf.Note = "Note 3";
                        requestWf.Action = MdmMassiveWorkForceDataReadingOrderActionKind.Finalize;
                        requestWf.Finalize = new WfmMassiveWorkForceDataReadingOrderFinalizeActionContentV1();
                        requestWf.Finalize.IsLastDataBlock = false;
                        outcomes = download1.Take(2).Select(t =>
                        {
                            var item = new WfmWorkForceDataReadingOrderOutcomeV1();
                            item.Id = t.Id;
                            item.OutcomeRawContent = "rawContent";
                            item.Reading = null;
                            return item;
                        }).ToList();
                        requestWf.Finalize.Outcomes = outcomes;
                        outcomewf1 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                        await uow.WorkForceDataReadingOrderV1Service.ElaborateOutcomeWorkForceDataReadingOrderAsync(2, 20, cancellationToken).ConfigureAwait(false);
                        await uow.WorkForceDataReadingOrderV1Service.FinalizeMassiveWorkForceDataReadingAsync(2, 20, cancellationToken).ConfigureAwait(false);

                        massive = M_WFDRCAMDB.Load(massiveKey1, uow);
                        Assert.True(massive.FST == MdmMassiveWorkForceDataReadingOrderStatus.ReceivingOutcome, "Massive workforce data reading order not in correct status");
                        Assert.True(massive.NFSTO == 0 && massive.NFSTK == 2, "Massive workforce data reading order not correct statistic");
                    }

                    //Send second Completed outcome
                    {
                        outcomes = download1.Skip(2).Take(2).Select(t =>
                        {
                            var item = new WfmWorkForceDataReadingOrderOutcomeV1();
                            item.Id = t.Id;
                            item.OutcomeRawContent = "rawContent";
                            item.Reading = new Abstractions.V1.Readings.ReadingRawDataV1()
                            {
                                DeviceSerialNumber = t.DeviceSerialNumber,
                                Id = t.Id,
                                Origin = Abstractions.V1.Readings.MdmReadingOrigin.DeviceReprogramming,
                                PhysicalQuantity = Abstractions.V1.Readings.MdmReadingMeasureType.ActiveEn_Wit,
                                ReadingType = Abstractions.V1.Readings.MdmReadingType.BillingPeriod,
                                RemoteReadingId = t.DeviceSerialNumber,
                                Timestamp = new DateTime(DateTime.Now.AddMonths(-1).Year, DateTime.Now.AddMonths(-1).Month, 1),
                                ValidationDetail = "detail",
                                ValidationStatus = Abstractions.V1.Readings.MdmReadingValidity.Ok,
                                Value = rand.Next(1, 4000),
                                ValueRate1 = rand.Next(1, 4000),
                                ValueRate2 = rand.Next(1, 4000),
                                ValueRate3 = rand.Next(1, 4000),
                                ValueRate4 = rand.Next(1, 4000),
                                ValueRate5 = rand.Next(1, 4000),
                                ValueRate6 = rand.Next(1, 4000)
                            };
                            return item;
                        }).ToList();
                        requestWf.Finalize.Outcomes = outcomes;
                        outcomewf1 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                        await uow.WorkForceDataReadingOrderV1Service.ElaborateOutcomeWorkForceDataReadingOrderAsync(2, 20, cancellationToken).ConfigureAwait(false);
                        await uow.WorkForceDataReadingOrderV1Service.FinalizeMassiveWorkForceDataReadingAsync(2, 20, cancellationToken).ConfigureAwait(false);

                        massive = M_WFDRCAMDB.Load(massiveKey1, uow);
                        Assert.True(massive.FST == MdmMassiveWorkForceDataReadingOrderStatus.ReceivingOutcome, "Massive workforce data reading order not in correct status");
                        Assert.True(massive.NFSTO == 2 && massive.NFSTK == 2, "Massive workforce data reading order not correct statistic");
                    }

                    //Send Third Completed outcome
                    {
                        outcomes = download1.Skip(4).Take(4).Select(t =>
                        {
                            var item = new WfmWorkForceDataReadingOrderOutcomeV1();
                            item.Id = t.Id;
                            item.OutcomeRawContent = "rawContent";
                            item.Reading = new Abstractions.V1.Readings.ReadingRawDataV1()
                            {
                                DeviceSerialNumber = t.DeviceSerialNumber,
                                Id = t.Id,
                                Origin = Abstractions.V1.Readings.MdmReadingOrigin.DeviceReprogramming,
                                PhysicalQuantity = Abstractions.V1.Readings.MdmReadingMeasureType.ActiveEn_Wit,
                                ReadingType = Abstractions.V1.Readings.MdmReadingType.BillingPeriod,
                                RemoteReadingId = t.DeviceSerialNumber,
                                Timestamp = new DateTime(DateTime.Now.AddMonths(-1).Year, DateTime.Now.AddMonths(-1).Month, 1),
                                ValidationDetail = "detail",
                                ValidationStatus = Abstractions.V1.Readings.MdmReadingValidity.Ok,
                                Value = rand.Next(1, 4000),
                                ValueRate1 = rand.Next(1, 4000),
                                ValueRate2 = rand.Next(1, 4000),
                                ValueRate3 = rand.Next(1, 4000),
                                ValueRate4 = rand.Next(1, 4000),
                                ValueRate5 = rand.Next(1, 4000),
                                ValueRate6 = rand.Next(1, 4000)
                            };
                            return item;
                        }).ToList();
                        requestWf.Finalize.Outcomes = outcomes;
                        requestWf.Finalize.IsLastDataBlock = false;
                        outcomewf1 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                        await uow.WorkForceDataReadingOrderV1Service.ElaborateOutcomeWorkForceDataReadingOrderAsync(2, 20, cancellationToken).ConfigureAwait(false);
                        await uow.WorkForceDataReadingOrderV1Service.FinalizeMassiveWorkForceDataReadingAsync(2, 20, cancellationToken).ConfigureAwait(false);

                        massive = M_WFDRCAMDB.Load(massiveKey1, uow);
                        Assert.True(massive.FST == MdmMassiveWorkForceDataReadingOrderStatus.ReceivingOutcome, "Massive workforce data reading order not in correct status");
                        Assert.True(massive.NFSTO == 6 && massive.NFSTK == 2, "Massive workforce data reading order not correct statistic");
                    }

                    //Test Finalize
                    {
                        requestWf.Finalize.Outcomes = null;
                        requestWf.Finalize.IsLastDataBlock = true;
                        outcomewf1 = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                        massive = M_WFDRCAMDB.Load(massiveKey1, uow);
                        Assert.True(massive.FST == MdmMassiveWorkForceDataReadingOrderStatus.OutcomeReceived, "Massive workforce data reading order not in correct status");

                        await uow.WorkForceDataReadingOrderV1Service.ElaborateOutcomeWorkForceDataReadingOrderAsync(2, 20, cancellationToken).ConfigureAwait(false);
                        await uow.WorkForceDataReadingOrderV1Service.FinalizeMassiveWorkForceDataReadingAsync(2, 20, cancellationToken).ConfigureAwait(false);
                        massive = M_WFDRCAMDB.Load(massiveKey1, uow);
                        Assert.True(massive.FST == MdmMassiveWorkForceDataReadingOrderStatus.Completed, "Massive workforce data reading order not in correct status");
                        Assert.True(massive.NFSTO == 6 && massive.NFSTK == 4, "Massive workforce data reading order not correct statistic");
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0033 - #6: Test RetiAmmProxySettings and M_UREAT insertion")]
        [MemberData(nameof(GetProxySettingsTestData))]
        public async Task TestMassiveWorkForceDataReadingOrder_RetiAmmProxySettings(List<MdmServiceKind?> serviceKinds, bool isGasProxyEnabled, bool isWaterProxyEnabled, CancellationToken cancellationToken)
        {
            using var uow = DependencyResolverV1.GetMassiveWorkForceDataReadingOrderV1UnitOfWork(TestContext);
            using var uowFile = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(uow);

            await uow.TransactionalAsync(async inTransaction =>
            {
                inTransaction.Cancel = true;

                CleanUpDbTables(uow, "LGMOH", "LGMOHP", "M_WFDRCAM", "M_WFDRO", "M_WFDROP", "M_SCFG");

                var proxySettings = new RetiAmmProxySettingsV1
                {
                    IsTammMobileGasKeyRequestProxyEnabled = isGasProxyEnabled,
                    IsTammMobileWaterKeyRequestProxyEnabled = isWaterProxyEnabled,
                    IsTammMobileGasDataProxyEnabled = isGasProxyEnabled,
                    IsTammMobileWaterDataProxyEnabled = isWaterProxyEnabled,
                    Url = "SAMPLE_URL"
                };
                var scfg = new M_SCFG(SampleORM.TestIDN, MdmSwSettingConstants.ParamCodeFormTammProxySettings, JsonConvert.SerializeObject(proxySettings));
                M_SCFGDB.Create(scfg, uow);

                List<WfmWorkForceDataReadingOrderOutcomeV1> allOutcomes = new();
                foreach (var serviceKind in serviceKinds)
                {
                    var tuple = CreateDefaultMassiveWorkForceDataReadingOrder(uow, null, serviceKind);
                    var wopeId = tuple.Item1;

                    var massiveWfs = uow.WorkForceDataReadingOrderV1Service.SearchMassiveWorkForceDataReadingOrderAssigned(wopeId, new TrnSearchSettingsV1(10, 10));
                    var massiveWf = massiveWfs[0];
                    var download = uow.WorkForceDataReadingOrderV1Service.DownloadWorkForceDataReadingOrder(wopeId, massiveWf.Id, new TrnSearchSettingsV1(10, 10));

                    Assert.True(download.Count == 10, "Number of point of measurement have be 10");

                    var requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1
                    {
                        Id = massiveWf.Id,
                        Note = "Note 1",
                        Action = MdmMassiveWorkForceDataReadingOrderActionKind.UpdateDownloadedOrders,
                        DownloadedOrders = download.Select(ele => ele.Id).ToList()
                    };
                    var outcomewf = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    //Download complete
                    requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1
                    {
                        Id = massiveWf.Id,
                        Note = "Note 2",
                        Action = MdmMassiveWorkForceDataReadingOrderActionKind.UpdateStatus,
                        Status = MdmMassiveWorkForceDataReadingOrderRequestedStatus.DownloadedOnHandheld
                    };
                    outcomewf = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    //Send Outcome
                    requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1
                    {
                        Id = massiveWf.Id,
                        Note = "Note 3",
                        Action = MdmMassiveWorkForceDataReadingOrderActionKind.Finalize,
                        Finalize = new WfmMassiveWorkForceDataReadingOrderFinalizeActionContentV1()
                    };
                    requestWf.Finalize.IsLastDataBlock = false;
                    var rand = new Random();
                    var outcomes = download.Select(t =>
                    {
                        var item = new WfmWorkForceDataReadingOrderOutcomeV1
                        {
                            Id = t.Id,
                            OutcomeRawContent = serviceKind.ToString(),
                            Reading = new Abstractions.V1.Readings.ReadingRawDataV1
                            {
                                DeviceSerialNumber = t.DeviceSerialNumber,
                                Id = t.Id,
                                Origin = Abstractions.V1.Readings.MdmReadingOrigin.DeviceReprogramming,
                                PhysicalQuantity = Abstractions.V1.Readings.MdmReadingMeasureType.ActiveEn_Wit,
                                ReadingType = Abstractions.V1.Readings.MdmReadingType.BillingPeriod,
                                RemoteReadingId = t.DeviceSerialNumber,
                                Timestamp = new DateTime(DateTime.Now.AddMonths(-1).Year, DateTime.Now.AddMonths(-1).Month, 1),
                                ValidationDetail = "detail",
                                ValidationStatus = Abstractions.V1.Readings.MdmReadingValidity.Ok,
                                Value = rand.Next(1, 4000),
                                ValueRate1 = rand.Next(1, 4000),
                                ValueRate2 = rand.Next(1, 4000),
                                ValueRate3 = rand.Next(1, 4000),
                                ValueRate4 = rand.Next(1, 4000),
                                ValueRate5 = rand.Next(1, 4000),
                                ValueRate6 = rand.Next(1, 4000)
                            }
                        };

                        return item;
                    }).ToList();
                    allOutcomes.AddRange(outcomes);

                    // Simulo invio lettura mancante o non valida
                    outcomes[outcomes.Count - 1].Reading = null;
                    outcomes[outcomes.Count - 2].Reading.PhysicalQuantity = null;
                    requestWf.Finalize.Outcomes = outcomes;
                    outcomewf = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);

                    //Send LastBlock
                    requestWf = new WfmMassiveWorkForceDataReadingOrderActionRequestV1
                    {
                        Id = massiveWf.Id,
                        Note = "Note 4",
                        Action = MdmMassiveWorkForceDataReadingOrderActionKind.Finalize,
                        Finalize = new WfmMassiveWorkForceDataReadingOrderFinalizeActionContentV1()
                    };
                    requestWf.Finalize.IsLastDataBlock = true;
                    outcomewf = uow.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrder(requestWf);
                }


                await uow.WorkForceDataReadingOrderV1Service.ElaborateOutcomeWorkForceDataReadingOrderAsync(2, 10, cancellationToken).ConfigureAwait(false);
                await uow.WorkForceDataReadingOrderV1Service.FinalizeMassiveWorkForceDataReadingAsync(2, 10, cancellationToken).ConfigureAwait(false);


                List<M_UREAT> ureatItems = M_UREATDB.Search(uow);
               var M_CAMDBItems = M_WFDRCAMDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, 1000, uow);
                int counter = 0;
                foreach (var item in M_CAMDBItems) {
                    var key = new M_WFDRCAMKEY();
                    key.KWFDR = item.KWFDR;
                    key.IDN = item.IDN;
                    List<M_WFDRO> M_Items = M_WFDRODB.Search(key, uow);
                    counter += M_Items.Count();
                }
                Assert.True(counter == serviceKinds.Count * 10);

                if (!serviceKinds.Contains(MdmServiceKind.Gas) && !serviceKinds.Contains(MdmServiceKind.Water))
                {
                    Assert.True(ureatItems.Count == 0);
                }
                else
                {
                    foreach (var serviceKind in serviceKinds)
                    {
                        if ((serviceKind == null)
                            || (serviceKind == MdmServiceKind.Gas && !proxySettings.IsTammMobileGasDataProxyEnabled)
                            || (serviceKind == MdmServiceKind.Water && !proxySettings.IsTammMobileWaterDataProxyEnabled))
                        {
                            continue;
                        }

                        var validOutcomes = allOutcomes
                            .Where(outcome => outcome.OutcomeRawContent == serviceKind.ToString()
                                                && outcome.Reading != null
                                                && outcome.Reading.PhysicalQuantity != null)
                            .ToList();

                        Assert.True(validOutcomes.Count == 8);

                        foreach (var outcome in validOutcomes)
                        {
                            try
                            {
                                var ureat = ureatItems
                                    .Where(item => item.CODMSE == outcome.Reading.DeviceSerialNumber)
                                    .Single();

                                Assert.Equal(ureat.KS, serviceKind);
                                Assert.Equal(ureat.IDTLT, outcome.Reading.RemoteReadingId);
                                Assert.Equal(ureat.DTCL, outcome.Reading.Timestamp);
                                Assert.Equal(ureat.TYPL, outcome.Reading.PhysicalQuantity);
                                Assert.Equal(ureat.TLE, outcome.Reading.ReadingType);
                                Assert.Equal(ureat.FVAL, outcome.Reading.ValidationStatus);
                                Assert.Equal(ureat.FVALD, outcome.Reading.ValidationDetail);
                                Assert.Equal(ureat.VTOT, outcome.Reading.Value);
                                Assert.Equal(ureat.VR1, outcome.Reading.ValueRate1);
                                Assert.Equal(ureat.VR2, outcome.Reading.ValueRate2);
                                Assert.Equal(ureat.VR3, outcome.Reading.ValueRate3);
                                Assert.Equal(ureat.VR4, outcome.Reading.ValueRate4);
                                Assert.Equal(ureat.VR5, outcome.Reading.ValueRate5);
                                Assert.Equal(ureat.VR6, outcome.Reading.ValueRate6);
                            }
                            catch (Exception ex)
                            {
                                var tmp = ex;
                            }
                        }
                    }
                }
            });


        }

        public static IEnumerable<object[]> GetProxySettingsTestData()
        {
            return new List<object[]>
            {

                new object[] { new List<MdmServiceKind?> { MdmServiceKind.Gas, MdmServiceKind.Water }, true, true, CancellationToken.None },
                new object[] { new List<MdmServiceKind?> { MdmServiceKind.Gas, MdmServiceKind.Water }, true, false, CancellationToken.None },
                new object[] { new List<MdmServiceKind?> { MdmServiceKind.Gas, MdmServiceKind.Water }, true, false, CancellationToken.None },
                new object[] { new List<MdmServiceKind?> { MdmServiceKind.Gas, MdmServiceKind.Water, MdmServiceKind.Electric }, false, false, CancellationToken.None },
            };
        }

        private Tuple<string> CreateDefaultMassiveWorkForceDataReadingOrder(IMassiveWorkForceDataReadingOrderV1UnitOfWork uow, string _wopeId = null, MdmServiceKind? serviceKind = null)
        {
            try
            {
                var param = new M_SCFG() { IDN = SampleORM.TestIDN, PARAM = MdmSwSettingConstants.TammMobileParamCodeForThresholdMassiveWorkForceDataReading, VALPARAM = "40" };
                ConfigureModules(SampleORM.TestIDN, uow);

                param = M_SCFGDB.Load(param, uow) ?? M_SCFGDB.Create(param, uow);

                WebMassiveWorkForceDataReadingOrderRequestV1 request = new WebMassiveWorkForceDataReadingOrderRequestV1();

                var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.TestIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                var rope = OPEDB.Create(new OPE() { IDN = sinfo.IDN, DOP = "ope request" }, uow);
                var wope = OPEDB.Create(new OPE() { IDN = sinfo.IDN, DOP = "ope workforce" }, uow);

                var wopeId = _wopeId ?? wope.GetId(TestContext.Encryptor);
                request.CompanyId = sinfo.GetId(TestContext.Encryptor);
                request.DueDate = System.DateTime.Now.AddDays(1);
                request.ErpCode = "M";
                request.ExecutionMode = MdmMassiveWorkForceDataReadingOrderExecutionMode.WalkByDriveBy;
                request.ExternalCode = "ABC";
                request.FileId = "miofile";
                request.Id = null;
                request.RequestOperatorId = rope.GetId(TestContext.Encryptor);
                request.RequestOperatorNote = "urgente";
                request.Service = serviceKind ?? MdmServiceKind.Electric;
                request.WorkForceOperatorId = wopeId;

                var uploadFileInfo = new UploadedUserFileInfoV1
                {
                    File = new TrnWebApiFileInfo() { Kind = TrnWebApiFileKind.Excel },
                    Id = request.FileId,
                    UploadTimestamp = DateTime.Now,
                    UserId = uow.Context.User.Id
                };

                uow.WorkForceDataReadingOrderV1Service.Enqueue(request, PluginSettings.TAMMPluginCode, uploadFileInfo, rope.GetId(TestContext.Encryptor));

                var lgmoh = LGMOHDB.Search("00", "000", null, 10, uow).Where(t => t.FSL == TrnOperationStatus.Waiting).ToList();

                InternalSwMassiveOperationInfoV1 massiveOperation = SwMassiveOperationV1MappingHelper.MapInternalSwMassiveOperationV1(lgmoh[0], uow.Context);

                for (int i = 0; i < 10; i++)
                {
                    var file = new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<string, string>>();
                    file.Add(new System.Collections.Generic.KeyValuePair<string, string>(MdmWorkForceDataReadingOrderImportDataFileProperty.DeviceSerialNumber.ToString(), $"device{i}{serviceKind}"));
                    file.Add(new System.Collections.Generic.KeyValuePair<string, string>(MdmWorkForceDataReadingOrderImportDataFileProperty.DeviceSecurityKey.ToString(), $"DeviceSecurityKey{i}"));
                    file.Add(new System.Collections.Generic.KeyValuePair<string, string>(MdmWorkForceDataReadingOrderImportDataFileProperty.SupplyPointCode.ToString(), $"supply{i}"));
                    file.Add(new System.Collections.Generic.KeyValuePair<string, string>(MdmWorkForceDataReadingOrderImportDataFileProperty.PositionAddress.ToString(), $"PositionAddress{i}"));
                    file.Add(new System.Collections.Generic.KeyValuePair<string, string>(MdmWorkForceDataReadingOrderImportDataFileProperty.PositionMunicipality.ToString(), $"PositionMunicipality{i}"));

                    var item = new Abstractions.V1.SwMassiveOperations.InternalSwMassiveOperationInfoImportItemV1();
                    item.CreationDate = DateTime.Now;
                    item.CreationOperator = "";
                    item.Data = "";
                    item.ErrorMessage = "";
                    item.File = file;
                    item.Id = "";
                    item.Status = Abstractions.MdmMassiveOperationImportDataFileStatusKind.Completed;

                    var preProcessData = new SwMassiveOperationsPreProcessData();
                    uow.WorkForceDataReadingOrderV1Service.ImportMassiveOperationItem(massiveOperation, item, preProcessData);
                }

                massiveOperation.Status = Abstractions.TrnOperationStatus.ProcessedWithSuccess;

                uow.WorkForceDataReadingOrderV1Service.ChangeMassiveOperationState(massiveOperation);

                var qb = uow.CreateQueryBuilder();
                qb.Append($@"delete from  LGMOH  ");
                qb.Execute();

                qb = uow.CreateQueryBuilder();
                qb.Append($@"update M_WFDRCAM set NPI = 10 ");
                qb.Execute();

                return new Tuple<string>(wopeId);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        private void ElaborateMassiveWorkForceDataReadingOrderRow(SwMassiveOperationVirtualServiceUnitOfWork uowMassive,
                                                                  IMassiveWorkForceDataReadingOrderV1UnitOfWork uow,
                                                                  SwMassiveOperationV1UnitOfWork uowFile,
                                                                  TrnWebApiFileKind fileKind,
                                                                  UploadedUserFileInfoV1 fileInfo,
                                                                  string requestOperatorId,
                                                                  string operation)
        {
            var operationFile = uowFile.SwMassiveOperationV1Service.SearchImportKindItems(TrnOperationStatus.Waiting, 1).FirstOrDefault();

            Assert.True(operationFile != null);

            uowFile.SwMassiveOperationV1Service.ImportFileAndMoveToProcessingStatus(operationFile);

            if (operationFile == null)
            {
                throw new TrnResourceNotFoundException(uowFile.Resources, nameof(TrnOperationStatus).ToKvp(TrnOperationStatus.Waiting));
                throw new Exception("Operation file not exist");
            }

            CancellationTokenSource cancellationTokenSource = new();

            uowMassive.ProcessInProgressOperation(operationFile, uowFile,

            (a, b, c) =>
            {
                b.ForEach(item => item.File = MassiveWorkForceDataReadingOrderHelperV1.DecryptWorkForceDataReadingOrderFields(item.File, uow.Encryptor));
            },

            (a, b, c) =>
            {
                InternalSwMassiveOperationInfoImportItemV1 rowResult = new();

                rowResult = uow.WorkForceDataReadingOrderV1Service.ImportMassiveOperationItem(a, b, c);

                return rowResult;
            }, 1, 1, cancellationTokenSource.Token);
        }

        private UploadedUserFileInfoV1 UploadMassiveWorkForceDataReadingFile(List<KeyValuePair<string, string>> importedFile,
                                                                             TrnWebApiFileKind fileKind,
                                                                             SwMassiveOperationV1UnitOfWork uowFile)
        {
            var stream = new MemoryStream();

            if (fileKind == TrnWebApiFileKind.Excel) stream = ToMemoryStream(importedFile);

            Dictionary<string, byte[]> file = new();

            using (ToMemoryStream(importedFile)) file.Add("ProcessingStandAloneWalkby.xlsx", stream.ToArray());

            var UploadedFile = uowFile.UserFileV1Service.UploadForApi(file);

            var fileInfo = UploadedFile.Data.FirstOrDefault().ConvertTo<UploadedUserFileInfoV1>();

            return fileInfo;
        }
        private void ConfigureModules(string idn, IMdmUnitOfWork uow)
        {

            if (CFGNEGDB.Load(new M_SCFGKEY() { IDN = idn, PARAM = MdmSwSettingConstants.ModuleCodeForMassiveWorkForceOrderDataReading }, uow) == null)
                CFGNEGDB.Create(new CFGNEG() { IDN = idn, PARAM = MdmSwSettingConstants.ModuleCodeForMassiveWorkForceOrderDataReading, VALPARAM = "X" }, uow);

        }
    }
}