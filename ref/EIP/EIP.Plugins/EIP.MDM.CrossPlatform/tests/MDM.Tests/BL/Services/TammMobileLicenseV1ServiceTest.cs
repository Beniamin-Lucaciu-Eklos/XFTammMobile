using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBACT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBLOG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.WFM;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.Licenses;
using Terranova.WebApi.Query.V1;
using TUFramework.TerranovaORM.StringDateTimeModes;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class TammMobileLicenseV1ServiceTest : MdmNonParallelTester
    {
        [Fact(Skip = "For debug use only")]
        public void TammMobileSettingV1ServiceTest_LoadAndUpdate()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                string companyId = (new SINFOKEY() { IDN = "0025" }).GetId(uow.Encryptor);
                string wfmId = (new WFMKEY() { IDN = "0025", IDH = "00" }).GetId();

                var outcome = uow.TammMobile.License.Search(new TammMobileLicenseV1Filters() { CompanyId = new TrnStringArrayFilter(companyId) }, new TrnSearchSettingsV1() { });

                var firstLicense = outcome.FirstOrDefault();

                var edit = new TammMobileLicenseEditV1() { Id = firstLicense.Id, Note = "note", Status = TammMobileLicenseStatus.Disabled };

                var updateOutcome = uow.TammMobile.License.UpdateForApi(edit);

                outcome = uow.TammMobile.License.Search(new TammMobileLicenseV1Filters() { CompanyId = new TrnStringArrayFilter(companyId) }, new TrnSearchSettingsV1() { });

                var revokeRequest = new TammMobileLicenseRequestV1()
                {
                    WfmId = wfmId,
                    DeviceId = firstLicense.HandHeldId,
                    HandHeldInfo = new HandHeldInfoV1() { Brand = "Samsung", Model = "Note9", Imei = "213812321", OsVersion = "android", SerialNumber = "21423423421" },
                    ApplicationVersion = "1.1.1.1",
                    Platform = TammMobilePlatform.Android,
                    Operator = "Test",
                    ActivationKey = firstLicense.ActivationKey.ToHexString(),
                };
            }
        }

        [Fact()]
        public void TammMobileLicenseV1ServiceTest_CompleteWorkFlow()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_MOBACT", "M_MOBLOG", "M_MOBHHT");

                    string idh = SampleORM.SampleIDH;
                    string idn = SampleORM.SampleIDN;
                    var requestWithoutHandHeldId = SampleStorage.BuildSampleTammMobileLicenseRequest(uow.Context, idh, idn);
                    requestWithoutHandHeldId.Platform = TammMobilePlatform.Android;
                    requestWithoutHandHeldId.HandHeldId = null;

                    Action<TammMobileLicenseRequestV1, TammMobileLicenseV1> VerifyDataConsistency = (req, lic) =>
                    {
                        AssertTrue(!lic.HandHeldId.IsNullOrWhiteSpace());
                        if (!req.HandHeldId.IsNullOrWhiteSpace())
                            AssertTrue(lic.HandHeldId == req.HandHeldId);
                        if (lic.Status.Value == TammMobileLicenseStatus.Active || lic.Status.Value == TammMobileLicenseStatus.Expired)
                            AssertTrue(lic.ActivationKey.ToHexString() == req.ActivationKey);
                        AssertTrue(lic.ApplicationVersion == req.ApplicationVersion);
                        AssertTrue(lic.HandHeldDescription == req.HandHeldInfo.ToHandHeldDescriptionV1(uow.Context));
                        AssertTrue(lic.Platform == req.Platform);
                        if (!req.Operator.IsNullOrWhiteSpace())
                            AssertTrue(lic.OperatorDescription == req.Operator);
                    };

                    Action<TammMobileLicenseRequestV1, TammMobileLogV1> VerifyLogConsistency = (req, log) =>
                    {
                        if (!req.HandHeldId.IsNullOrWhiteSpace())
                            AssertTrue(log.HandHeldId == req.HandHeldId);
                        AssertTrue(log.ApplicationVersion == req.ApplicationVersion);
                        AssertTrue(log.HandHeldDescription == req.HandHeldInfo.TrySerializeAsJson(uow.Context));
                        AssertTrue(log.Platform == req.Platform);
                        if (!req.Operator.IsNullOrWhiteSpace())
                            AssertTrue(log.OperatorDescription == req.Operator);

                        AssertTrue(log.LogKind == TammMobileLogKind.License);
                        AssertTrue(log.ActivityKind.HasValue());
                        AssertTrue(log.Result.Value.Value == TammMobileLogResult.Success);

                        var key = TrnModelKey.FromId<M_MOBLOGKEY>(log.Id, uow.Encryptor);

                        AssertTrue(req.DeviceId == key.DEVICEID);
                    };

                    Func<List<TammMobileLogV1>> SearchLogs = () =>
                    {
                        var items = (uow.TammMobile.Log.SearchForApi(new TammMobileLogV1Filters(), new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDtoCollection>).Data.ConvertTo<List<TammMobileLogV1>>();
                        return items;
                    };

                    var company = SampleDto.CreateSampleCompany(idn, uow);

                    uow.Context.User.CompanyIdItems.Add(company.Id);

                    int numberOfTokenLicenseValidityDays = 3;
                    int assignedLicensesTotalNumber = 1;

                    var qb = uow.CreateQueryBuilder();
                    qb.Append($@"insert into CFGNEG(idn, param, valparam) values ('{idn}','{MdmSwSettingConstants.TammMobileParamCodeForNumberOfTokenLicenseValidityDays}','{numberOfTokenLicenseValidityDays}');");
                    qb.Append($@"insert into CFGNEG(idn, param, valparam) values ('{idn}','{MdmSwSettingConstants.TammMobileParamCodeForAssignedLicensesTotalNumber}','{assignedLicensesTotalNumber}');");
                    qb.Execute();

                    ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForTammMobileBasicModule);

                    //Create license
                    var license = (uow.TammMobile.License.CreateForWfmApi(requestWithoutHandHeldId) as TrnDataOutcome<TrnDto>).Data.ConvertTo<TammMobileLicenseV1>();
                    VerifyDataConsistency(requestWithoutHandHeldId, license);
                    AssertTrue(license.Status.Value == TammMobileLicenseStatus.Active);

                    var licenses = uow.TammMobile.License.Search(new TammMobileLicenseV1Filters(), new TrnSearchSettingsV1());
                    AssertTrue(licenses.Count() == 1);

                    var logs = SearchLogs();
                    var logLicenseEnabling = logs.Where(x => x.ActivityKind.Value == TammMobileActivityKind.LicenseEnabling).First();
                    VerifyLogConsistency(requestWithoutHandHeldId, logLicenseEnabling);
                    var logDeviceRegistration = logs.Where(x => x.ActivityKind.Value == TammMobileActivityKind.DeviceRegistration).First();
                    VerifyLogConsistency(requestWithoutHandHeldId, logDeviceRegistration);

                    CleanUpDbTables(uow, "M_MOBLOG");

                    //Check
                    license = (uow.TammMobile.License.SearchForWfmApi(requestWithoutHandHeldId) as TrnDataOutcome<TrnDto>).Data.ConvertTo<TammMobileLicenseV1>();
                    VerifyDataConsistency(requestWithoutHandHeldId, license);

                    logs = SearchLogs();
                    var logTokenRenew = logs.Where(x => x.ActivityKind.Value == TammMobileActivityKind.TokenRenew).First();
                    VerifyLogConsistency(requestWithoutHandHeldId, logTokenRenew);

                    var request1 = new TammMobileLicenseRequestV1
                    {
                        ActivationKey = requestWithoutHandHeldId.ActivationKey,
                        ApplicationVersion = "New version",
                        DeviceId = requestWithoutHandHeldId.DeviceId,
                        HandHeldId = license.HandHeldId,
                        HandHeldInfo = requestWithoutHandHeldId.HandHeldInfo,
                        Operator = requestWithoutHandHeldId.Operator,
                        Platform = TammMobilePlatform.AndroidXamarin,
                        WfmId = requestWithoutHandHeldId.WfmId,
                    };

                    license = (uow.TammMobile.License.SearchForWfmApi(request1) as TrnDataOutcome<TrnDto>).Data.ConvertTo<TammMobileLicenseV1>();
                    VerifyDataConsistency(request1, license);

                    //Re-Create license
                    license = (uow.TammMobile.License.CreateForWfmApi(request1) as TrnDataOutcome<TrnDto>).Data.ConvertTo<TammMobileLicenseV1>();
                    VerifyDataConsistency(request1, license);
                    AssertTrue(license.Status.Value == TammMobileLicenseStatus.Active);

                    licenses = uow.TammMobile.License.Search(new TammMobileLicenseV1Filters(), new TrnSearchSettingsV1());
                    AssertTrue(licenses.Count() == 1);

                    //set license expired 
                    M_MOBACT mmobact = TammMobileLicenseV1MappingHelper.MapTammMobileLicenseV1(license, uow.Context);
                    mmobact.FST = TammMobileLicenseStatus.Expired;
                    mmobact.DTEX = DateTime.Now.AddDays(-1);

                    M_MOBACTDB.Update(mmobact, uow);

                    //Verify expiration of license
                    licenses = uow.TammMobile.License.Search(new TammMobileLicenseV1Filters(), new TrnSearchSettingsV1());
                    license = licenses.First();
                    AssertTrue(license.Status.Value == TammMobileLicenseStatus.Expired);
                    Validate(license.ExpirationDate, mmobact.DTEX, false);

                    CleanUpDbTables(uow, "M_MOBLOG");

                    //renew token
                    DateTime expectedExDate = DateTime.Now.AddDays(numberOfTokenLicenseValidityDays);
                    license = (uow.TammMobile.License.SearchForWfmApi(request1) as TrnDataOutcome<TrnDto>).Data.ConvertTo<TammMobileLicenseV1>();
                    AssertTrue(license.Status.Value == TammMobileLicenseStatus.Active);
                    Validate(license.ExpirationDate, expectedExDate, false);

                    logs = SearchLogs();
                    logTokenRenew = logs.Where(x => x.ActivityKind.Value == TammMobileActivityKind.TokenRenew).First();
                    VerifyLogConsistency(request1, logTokenRenew);

                    M_MOBACTDB.Update(mmobact, uow);

                    CleanUpDbTables(uow, "M_MOBLOG");

                    license = (uow.TammMobile.License.CreateForWfmApi(request1) as TrnDataOutcome<TrnDto>).Data.ConvertTo<TammMobileLicenseV1>();
                    VerifyDataConsistency(request1, license);
                    AssertTrue(license.Status.Value == TammMobileLicenseStatus.Active);
                    Validate(license.ExpirationDate, expectedExDate, false);

                    logs = SearchLogs();
                    logTokenRenew = logs.Where(x => x.ActivityKind.Value == TammMobileActivityKind.TokenRenew).First();
                    VerifyLogConsistency(request1, logTokenRenew);


                    //Change deviceid license
                    string otherDeviceId = "#####";
                    qb.Append($@"update m_mobact set deviceid='{otherDeviceId}' where idn='{mmobact.IDN}' and deviceid='{mmobact.DEVICEID}';");
                    qb.Execute();
                    mmobact.DEVICEID = otherDeviceId;

                    //Create license
                    CleanUpDbTables(uow, "M_MOBLOG");

                    license = (uow.TammMobile.License.CreateForWfmApi(request1) as TrnDataOutcome<TrnDto>).Data.ConvertTo<TammMobileLicenseV1>();
                    VerifyDataConsistency(request1, license);
                    AssertTrue(license.Status.Value == TammMobileLicenseStatus.Requested);

                    logs = SearchLogs();
                    var logRefusalLicenseAssignment = logs.Where(x => x.ActivityKind.Value == TammMobileActivityKind.RefusalLicenseAssignment).First();
                    VerifyLogConsistency(request1, logRefusalLicenseAssignment);

                    CleanUpDbTables(uow, "M_MOBLOG");

                    mmobact.FST = TammMobileLicenseStatus.Disabled;
                    M_MOBACTDB.Update(mmobact, uow);

                    license = (uow.TammMobile.License.CreateForWfmApi(request1) as TrnDataOutcome<TrnDto>).Data.ConvertTo<TammMobileLicenseV1>();
                    VerifyDataConsistency(request1, license);
                    AssertTrue(license.Status.Value == TammMobileLicenseStatus.Active);

                    logs = SearchLogs();
                    logLicenseEnabling = logs.Where(x => x.ActivityKind.Value == TammMobileActivityKind.LicenseEnabling).First();
                    VerifyLogConsistency(request1, logLicenseEnabling);

                    mmobact.DEVICEID = request1.DeviceId;
                    mmobact.FST = TammMobileLicenseStatus.Disabled;
                    M_MOBACTDB.Update(mmobact, uow);

                    CleanUpDbTables(uow, "M_MOBLOG");

                    license = (uow.TammMobile.License.CreateForWfmApi(request1) as TrnDataOutcome<TrnDto>).Data.ConvertTo<TammMobileLicenseV1>();
                    VerifyDataConsistency(request1, license);
                    AssertTrue(license.Status.Value == TammMobileLicenseStatus.Disabled);

                    logs = SearchLogs();
                    var logLicenseRefusalLicenseAssignment = logs.Where(x => x.ActivityKind.Value == TammMobileActivityKind.RefusalLicenseAssignment).First();
                    VerifyLogConsistency(request1, logLicenseRefusalLicenseAssignment);

                    //Request with manual assignment                    
                    qb.Append($@"insert into CFGNEG(idn, param, valparam) values ('{idn}','{MdmSwSettingConstants.TammMobileParamCodeForLicenseManualAssignment}','X');");
                    qb.Execute();

                    CleanUpDbTables(uow, "M_MOBACT", "M_MOBLOG");

                    license = (uow.TammMobile.License.CreateForWfmApi(request1) as TrnDataOutcome<TrnDto>).Data.ConvertTo<TammMobileLicenseV1>();
                    VerifyDataConsistency(request1, license);
                    AssertTrue(license.Status.Value == TammMobileLicenseStatus.Requested);

                    logs = SearchLogs();
                    var logLicenseRequest = logs.Where(x => x.ActivityKind.Value == TammMobileActivityKind.LicenseRequest).First();
                    VerifyLogConsistency(request1, logLicenseRequest);

                    //Retry request with manual assignment

                    CleanUpDbTables(uow, "M_MOBLOG");

                    license = (uow.TammMobile.License.CreateForWfmApi(request1) as TrnDataOutcome<TrnDto>).Data.ConvertTo<TammMobileLicenseV1>();
                    VerifyDataConsistency(request1, license);
                    AssertTrue(license.Status.Value == TammMobileLicenseStatus.Requested);

                    logs = SearchLogs();
                    logLicenseRequest = logs.Where(x => x.ActivityKind.Value == TammMobileActivityKind.LicenseRequest).First();
                    VerifyLogConsistency(request1, logLicenseRequest);


                    //Disable from web
                    var updateDto = new TammMobileLicenseEditV1
                    {
                        Id = license.Id,
                        Note = "Disable from web",
                        Status = TammMobileLicenseStatus.Disabled,
                    };
                    var updatedLicense = (uow.TammMobile.License.UpdateForApi(updateDto) as TrnDataOutcome<TammMobileLicenseExtendedV1>).Data;
                    AssertTrue(updatedLicense.Status.Value == updateDto.Status);
                    AssertTrue(updatedLicense.Note == updateDto.Note);


                    CleanUpDbTables(uow, "M_MOBLOG");

                    license = (uow.TammMobile.License.CreateForWfmApi(request1) as TrnDataOutcome<TrnDto>).Data.ConvertTo<TammMobileLicenseV1>();
                    VerifyDataConsistency(request1, license);
                    AssertTrue(license.Status.Value == TammMobileLicenseStatus.Disabled);

                    logs = SearchLogs();
                    logLicenseRefusalLicenseAssignment = logs.Where(x => x.ActivityKind.Value == TammMobileActivityKind.RefusalLicenseAssignment).First();
                    VerifyLogConsistency(request1, logLicenseRefusalLicenseAssignment);

                    CleanUpDbTables(uow, "M_MOBLOG");

                    //Activate from web
                    updateDto = new TammMobileLicenseEditV1
                    {
                        Id = license.Id,
                        Note = "Activate from web",
                        Status = TammMobileLicenseStatus.Active,
                    };
                    updatedLicense = (uow.TammMobile.License.UpdateForApi(updateDto) as TrnDataOutcome<TammMobileLicenseExtendedV1>).Data;
                    AssertTrue(updatedLicense.Status.Value == updateDto.Status);
                    AssertTrue(updatedLicense.Note == updateDto.Note);

                    logs = SearchLogs();
                    AssertTrue(logs.Where(x => x.ActivityKind.Value == TammMobileActivityKind.LicenseEnabling).Count() == 1);

                    CleanUpDbTables(uow, "M_MOBLOG");

                    license = (uow.TammMobile.License.CreateForWfmApi(request1) as TrnDataOutcome<TrnDto>).Data.ConvertTo<TammMobileLicenseV1>();
                    VerifyDataConsistency(request1, license);
                    AssertTrue(license.Status.Value == TammMobileLicenseStatus.Active);

                    logs = SearchLogs();
                    logLicenseEnabling = logs.Where(x => x.ActivityKind.Value == TammMobileActivityKind.LicenseEnabling).First();
                    VerifyLogConsistency(request1, logLicenseEnabling);

                    CleanUpDbTables(uow, "M_MOBLOG");

                    //Disable from web
                    updateDto = new TammMobileLicenseEditV1
                    {
                        Id = license.Id,
                        Note = "Disable from web",
                        Status = TammMobileLicenseStatus.Disabled,
                    };
                    updatedLicense = (uow.TammMobile.License.UpdateForApi(updateDto) as TrnDataOutcome<TammMobileLicenseExtendedV1>).Data;
                    AssertTrue(updatedLicense.Status.Value == updateDto.Status);

                    logs = SearchLogs();
                    AssertTrue(logs.Where(x => x.ActivityKind.Value == TammMobileActivityKind.LicenseDisabling).Count() == 1);

                    //Search fo company
                    string otherCompanyId = new SINFOKEY { IDN = "1111" }.GetId(uow.Encryptor);
                    uow.Context.User.CompanyIdItems.Add(otherCompanyId);

                    logs = (uow.TammMobile.Log.SearchForApi(new TammMobileLogV1Filters() { CompanyId = new TrnStringArrayFilter(company.Id) }, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDtoCollection>).Data.ConvertTo<List<TammMobileLogV1>>();
                    AssertTrue(logs.Count() == 1);

                    logs = (uow.TammMobile.Log.SearchForApi(new TammMobileLogV1Filters() { CompanyId = new TrnStringArrayFilter(otherCompanyId) }, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDtoCollection>).Data.ConvertTo<List<TammMobileLogV1>>();
                    AssertTrue(logs.Count() == 0);

                    licenses = (uow.TammMobile.License.SearchForApi(new TammMobileLicenseV1Filters(), new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDtoCollection>).Data.ConvertTo<List<TammMobileLicenseExtendedV1>>();
                    AssertTrue(licenses.Count() == 1);

                    licenses = (uow.TammMobile.License.SearchForApi(new TammMobileLicenseV1Filters() { CompanyId = new TrnStringArrayFilter(company.Id) }, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDtoCollection>).Data.ConvertTo<List<TammMobileLicenseExtendedV1>>();
                    AssertTrue(licenses.Count() == 1);

                    licenses = (uow.TammMobile.License.SearchForApi(new TammMobileLicenseV1Filters() { CompanyId = new TrnStringArrayFilter(otherCompanyId) }, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDtoCollection>).Data.ConvertTo<List<TammMobileLicenseExtendedV1>>();
                    AssertTrue(licenses.Count() == 0);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        public static IEnumerable<object[]> GetTammMobileLicenseV1ServiceSchedulerTest_LicenseManager()
        {
            yield return new object[] { false, TammMobileLicenseStatus.Active, TammMobileLicenseStatus.Active, CancellationToken.None };
            yield return new object[] { false, TammMobileLicenseStatus.Disabled, TammMobileLicenseStatus.Disabled, CancellationToken.None };
            yield return new object[] { false, TammMobileLicenseStatus.Expired, TammMobileLicenseStatus.Expired, CancellationToken.None };
            yield return new object[] { false, TammMobileLicenseStatus.Requested, TammMobileLicenseStatus.Requested, CancellationToken.None };
            yield return new object[] { true, TammMobileLicenseStatus.Active, TammMobileLicenseStatus.Expired, CancellationToken.None };
            yield return new object[] { true, TammMobileLicenseStatus.Disabled, TammMobileLicenseStatus.Disabled, CancellationToken.None };
            yield return new object[] { true, TammMobileLicenseStatus.Expired, TammMobileLicenseStatus.Expired, CancellationToken.None };
            yield return new object[] { true, TammMobileLicenseStatus.Requested, TammMobileLicenseStatus.Requested, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetTammMobileLicenseV1ServiceSchedulerTest_LicenseManager))]
        public async Task TammMobileLicenseV1ServiceSchedulerTest_LicenseManagerAsync(bool isExpired, TammMobileLicenseStatus status, TammMobileLicenseStatus expectedStatus, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_MOBACT");
                    string idn = SampleORM.SampleIDN;

                    var dtNow = new StringDateTime_yyyyMMddHHmmss(DateTime.Now).ToString();
                    var dtVal = new StringDateTime_yyyyMMdd(DateTime.Now.AddDays(100)).ToString();
                    var dtExp = new StringDateTime_yyyyMMdd(DateTime.Now.AddDays(-1)).ToString();

                    ITrnQueryBuilder qb = null;
                    qb = uow.CreateQueryBuilder();

                    // insert M_MOBACT for test
                    qb.Append($@"
                        insert into M_MOBACT (IDN, DEVICEID, FST, KHHT, APPV, DTEX, PLATFORM, DES, ACTID, NTE, URD, UPD, UPS) values ('{idn}', '{SampleORM.SampleMOBDEVICEID}','{status.GetDbValue()}', '{SampleORM.SampleKey3Digit}', 'VER' ,'{(isExpired ? dtExp : dtVal)}', 'A', '{SampleORM.SampleMOBDES}', '{SampleORM.SampleMOBACTID}',  NULL, '{dtNow}', '{dtNow}', 'MDM'); ");

                    qb.Execute();

                    await uow.TammMobile.License.LicenseManagerAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    //select all M_MOBACT
                    qb.Reset();
                    qb.Append("select * from M_MOBACT ");
                    var mobactItems = qb.Search<M_MOBACT>();

                    // check #1: M_MOBACT items count equals 1
                    Assert.True(mobactItems != null && mobactItems.Count == 1);

                    // check #2: M_MOBACT FST
                    Assert.True(mobactItems[0].FST == expectedStatus);

                    inTransaction.Cancel = true;
                },
                afterCommit => Task.CompletedTask,
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                    return Task.CompletedTask;
                })
                .ConfigureAwait(false);
            }
        }

        [Fact(Skip = "For debug use only")]
        public void TammMobileLicenseV1ServiceTest_CreateForWfm()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var request = new TammMobileLicenseRequestV1()
                    {
                        DeviceId = "test",
                        HandHeldInfo = new HandHeldInfoV1 { Brand = "test" },
                        WfmId = new WFMKEY { IDH = "00", IDN = "0025" }.GetId(),
                    };

                    ITrnQueryBuilder qb = null;
                    qb = uow.CreateQueryBuilder();

                    // insert M_MOBACT for test
                    qb.Append($@"
                        insert into SINFO (IDN) values ('0025');
                        insert into CFGNEG (IDN, PARAM, VALPARAM) values ('0025', 'TXP1', 'X');
                    ");

                    qb.Execute();

                    var outcome = uow.TammMobile.License.CreateForWfmApi(request) as TrnDataOutcome<TrnDto>;
                    var license = outcome.Data.ConvertTo<TammMobileLicenseV1>();

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }
    }
}
