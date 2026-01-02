using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBACT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBLOG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.WFM;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class TammMobileLogV1ServiceTest : MdmNonParallelTester
    {
        [Fact()]
        public void TammMobileLogV1ServiceTest_Create()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_MOBLOG");

                    string idh = SampleORM.SampleIDH;
                    string idn = SampleORM.SampleIDN;
                    string licenseId = new M_MOBACTKEY { IDN = idn, DEVICEID = SampleORM.SampleMOBDEVICEID }.GetId(uow.Encryptor);
                    string wfmId = new WFMKEY { IDH = idh, IDN = idn }.GetId();
                    var handHeldId = new M_MOBHHTKEY { IDN = idn, KHHT = SampleORM.SampleKey3Digit }.GetId();
                    var hendHeldInfo = SampleORM.SampleMOBDES.DeserializeJson<HandHeldInfoV1>(uow.Context);
                    string deviceId = SampleORM.SampleMOBDEVICEID;

                    Action<ITammMobileLogRawDataV1, TammMobileLogV1> verifyBaseLogConsistency = (req, log) =>
                    {
                        if (!req.HandHeldId.IsNullOrEmpty())
                            AssertTrue(log.HandHeldId == req.HandHeldId);
                        if (!req.ApplicationVersion.IsNullOrEmpty())
                            Validate(log.ApplicationVersion, req.ApplicationVersion);
                        if (req.HandHeldInfo != null)
                            Validate(log.HandHeldDescription, req.HandHeldInfo.TrySerializeAsJson(uow.Context));
                        if (req.Platform != null)
                            AssertTrue(log.Platform == req.Platform);
                        if (!req.OperatorDescription.IsNullOrEmpty())
                            Validate(log.OperatorDescription, req.OperatorDescription);
                        Validate(req.Timestamp, log.Timestamp);

                        AssertTrue(log.LogKind == req.LogKind);
                        AssertTrue(log.ActivityKind.Value.Value == req.ActivityKind);
                        AssertTrue(log.Result.Value.Value == req.Result);

                        var key = TrnModelKey.FromId<M_MOBLOGKEY>(log.Id, uow.Encryptor);

                        Validate(req.DeviceId, key.DEVICEID);
                    };

                    Func<List<TammMobileLogExtendedV1>> searchLogs = () =>
                    {
                        var items = (uow.TammMobile.Log.SearchForApi(new TammMobileLogV1Filters(), new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDtoCollection>).Data.ConvertTo<List<TammMobileLogExtendedV1>>();
                        return items;
                    };

                    Action<TammMobileLicenseLogRawDataV1> createAndValidateLicenseLog = (req) =>
                    {
                        var createdLog = uow.TammMobile.Log.Create(req);
                        verifyBaseLogConsistency(req, createdLog);
                        var logFromSearch = searchLogs().First();
                        verifyBaseLogConsistency(req, logFromSearch);
                    };

                    var company = SampleDto.CreateSampleCompany(idn, uow);

                    uow.Context.User.CompanyIdItems.Add(company.Id);

                    var logRequestFromTammMobileFirstLicenseRequest = new TammMobileLicenseLogRawDataV1()
                    {
                        DeviceId = deviceId,
                        Timestamp = DateTime.Now,
                        Platform = TammMobilePlatform.Windows,
                        ApplicationVersion = "2.2.3.4",
                        HandHeldInfo = hendHeldInfo,
                        LogKind = TammMobileLogKind.License,
                        ActivityKind = TammMobileActivityKind.DeviceRegistration,
                        Result = TammMobileLogResult.Success,
                        OperatorDescription = "OPETEST",
                        WfmId = wfmId,
                    };

                    createAndValidateLicenseLog(logRequestFromTammMobileFirstLicenseRequest);

                    CleanUpDbTables(uow, "M_MOBLOG");

                    logRequestFromTammMobileFirstLicenseRequest.HandHeldId = handHeldId;
                    logRequestFromTammMobileFirstLicenseRequest.ActivityKind = TammMobileActivityKind.LicenseRequest;

                    createAndValidateLicenseLog(logRequestFromTammMobileFirstLicenseRequest);

                    CleanUpDbTables(uow, "M_MOBLOG");

                    logRequestFromTammMobileFirstLicenseRequest.WfmId = null;
                    logRequestFromTammMobileFirstLicenseRequest.LicenseId = new M_MOBACTKEY { IDN = idn, DEVICEID = SampleORM.SampleMOBDEVICEID }.GetId(uow.Encryptor);
                    logRequestFromTammMobileFirstLicenseRequest.ActivityKind = TammMobileActivityKind.LicenseEnabling;

                    createAndValidateLicenseLog(logRequestFromTammMobileFirstLicenseRequest);

                    CleanUpDbTables(uow, "M_MOBLOG");

                    var rejectedRequest = new TammMobileLicenseLogRawDataV1()
                    {
                        Timestamp = DateTime.Now,
                        Platform = TammMobilePlatform.Windows,
                        ApplicationVersion = "2.2.3.4",
                        HandHeldInfo = hendHeldInfo,
                        LogKind = TammMobileLogKind.License,
                        ActivityKind = TammMobileActivityKind.DeviceRegistration,
                        Result = TammMobileLogResult.Success,
                        OperatorDescription = "OPETEST",
                    };

                    Assert.Throws<TrnMissingParameterException>(() => createAndValidateLicenseLog(rejectedRequest));

                    CleanUpDbTables(uow, "M_MOBLOG");

                    var mainRequest = new TammMobileLicenseLogRawDataV1()
                    {
                        DeviceId = deviceId,
                        Timestamp = DateTime.Now,
                        LogKind = TammMobileLogKind.License,
                        ActivityKind = TammMobileActivityKind.DeviceRegistration,
                        Result = TammMobileLogResult.Success,
                        WfmId = wfmId,
                    };

                    createAndValidateLicenseLog(mainRequest);

                    CleanUpDbTables(uow, "M_MOBLOG");

                    Action<TammMobileDeviceSecurityKeysLogRawDataV1, TammMobileLogExtendedV1> verifyDeviceSecurityKeysLogConsistency = (req, log) =>
                    {
                        verifyBaseLogConsistency(req, log);

                        var wfmInfo = req.WfmSearchInfo;
                        var wfmReq = wfmInfo.Request;

                        AssertTrue(wfmInfo.Service == log.Service);
                        if (wfmReq != null)
                        {
                            Validate(wfmReq.SupplyPointCode, log.SupplyPointCode);
                            Validate(wfmReq.DeviceSerialNumber, log.TargetExternalId);
                            AssertTrue(wfmReq.Source == log.Source.Value);
                            Validate(wfmReq.SourceCode, log.SourceCode);

                            if (!log.SourceCode.IsNullOrEmpty())
                                AssertTrue(!log.SourceCodeDescription.IsNullOrEmpty());

                            Validate(wfmReq.SourceActivityCode, log.SourceActivityCode);

                            if (!log.SourceActivityCode.IsNullOrEmpty())
                                AssertTrue(!log.SourceActivityCodeDescription.IsNullOrEmpty());

                            var idnLog = TrnModelKey.FromId<SINFOKEY>(log.Company.Id, uow.Encryptor).IDN;
                            Validate(idn, idnLog);
                        }
                    };

                    Action<TammMobileDeviceSecurityKeysLogRawDataV1> createAndValidateDeviceSecurityKeysLog = (req) =>
                    {
                        var createdLog = uow.TammMobile.Log.Create(req);
                        verifyBaseLogConsistency(req, createdLog);
                        var logFromSearch = searchLogs().First();
                        verifyDeviceSecurityKeysLogConsistency(req, logFromSearch);
                    };

                    var searchInfo = new DeviceSecurityKeysWfmSearchInfoV1()
                    {
                        Service = MdmServiceKind.Electric,
                        Request = new TammMobileDeviceSecurityKeysRequestExtendedV1
                        {
                            DeviceSerialNumber = "1214243221",
                            SupplyPointCode = "IT78784t784",
                            DeviceModelCode = "ModelCode",
                            DeviceKind = TammMobileDeviceKind.GdM,
                            Source = TammMobileHandHeldRequestSource.WorkOrder,
                            SourceId = "235423523",
                            SourceExternalId = "EXTID",
                            SourceCode = MdmWorkOrderCode.DeviceReprogramming,
                            SourceActivityCode = MdmCommandCode.DiagnosticsReset,
                            HandHeldId = handHeldId,
                            HandHeldInfo = hendHeldInfo,
                            ApplicationVersion = "333.55.666",
                            Platform = TammMobilePlatform.Android,
                            DeviceId = deviceId,
                            OperatorId = uow.Context.User.OperatorId,
                        }
                    };
                    var keyRequest = new TammMobileDeviceSecurityKeysLogRawDataV1(searchInfo);

                    createAndValidateDeviceSecurityKeysLog(keyRequest);

                    CleanUpDbTables(uow, "M_MOBLOG");

                    searchInfo.Request.Source = TammMobileHandHeldRequestSource.WorkForceOrder;
                    searchInfo.Request.SourceCode = MdmWorkOrderCode.ContractDataVariations;

                    createAndValidateDeviceSecurityKeysLog(keyRequest);

                    CleanUpDbTables(uow, "M_MOBLOG");

                    searchInfo.Request.Source = TammMobileHandHeldRequestSource.StandAlone;
                    searchInfo.Request.SourceId = null;
                    searchInfo.Request.SourceExternalId = null;
                    searchInfo.Request.SourceCode = null;
                    searchInfo.Request.SourceActivityCode = null;

                    createAndValidateDeviceSecurityKeysLog(keyRequest);

                    CleanUpDbTables(uow, "M_MOBLOG");

                    keyRequest = new TammMobileDeviceSecurityKeysLogRawDataV1(null);

                    Assert.Throws<TrnMissingParameterException>(() => createAndValidateDeviceSecurityKeysLog(keyRequest));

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
