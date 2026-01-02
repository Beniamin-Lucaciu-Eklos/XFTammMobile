using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Settings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBACT;
using Terranova.WebApi.Query.V1;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class FunctionalTammMobileLicenseTester : MdmNonParallelTester
    {
        [Theory(DisplayName = "0009 - Tamm Mobile liberazione licenza"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0009_TammMobileReleaseLicenseAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    Func<List<TammMobileLogV1>> searchLogs = () =>
                    {
                        var items = (uow.TammMobile.Log.SearchForApi(new TammMobileLogV1Filters(), new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDtoCollection>).Data.ConvertTo<List<TammMobileLogV1>>();
                        return items;
                    };

                    Func<TammMobileLicenseRequestV1, TammMobileLicenseV1> requestLicenseFromWfm = (request) =>
                    {
                        var license = (uow.TammMobile.License.CreateForWfmApi(request) as TrnDataOutcome<TrnDto>).Data.ConvertTo<TammMobileLicenseV1>();
                        return license;
                    };

                    Func<TammMobileLicenseRequestV1, TammMobileLicenseV1> checkLicenseFromWfm = (request) =>
                    {
                        var license = (uow.TammMobile.License.SearchForWfmApi(request) as TrnDataOutcome<TrnDto>).Data.ConvertTo<TammMobileLicenseV1>();
                        return license;
                    };

                    Func<string, TammMobileLicenseV1> searchLicense = licenseId =>
                    {
                         var licenses = uow.TammMobile.License.Search(new TammMobileLicenseV1Filters(), new TrnSearchSettingsV1());
                         return licenses.FirstOrDefault(x => x.Id == licenseId);
                    };

                    Func<string, DateTime, int> setLicenseExpirationDate = (licenseId, expirationDate) =>
                    {
                        M_MOBACTKEY keyMobAct = TrnModelKey.FromId<M_MOBACTKEY>(licenseId, uow.Context.Encryptor);

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($"update M_MOBACT set DTEX = '{expirationDate.GetDbValue(StringDateMode.yyyyMMdd)}' where 1 = 1 ");
                        qb.AddFilterClause(keyMobAct, "M_MOBACT");
                        int rows = qb.Execute();
                        return rows;
                    };

                    string idh = SampleORM.SampleIDH;
                    string idn = SampleORM.SampleIDN;
                    var requestWithoutHandHeldId = SampleStorage.BuildSampleTammMobileLicenseRequest(uow.Context, idh, idn);
                    requestWithoutHandHeldId.Platform = TammMobilePlatform.Android;
                    requestWithoutHandHeldId.HandHeldId = null;

                    var company = SampleDto.CreateSampleCompany(idn, uow);
                    uow.Context.User.CompanyIdItems.Add(company.Id);

                    //Test case 1

                    CleanUpDbTables(uow, "M_MOBACT", "M_MOBLOG", "M_MOBHHT", "CFGNEG");                   

                    ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForTammMobileBasicModule);

                    TammMobileSettingsEditV1 tmmSettings = TammMobile.BuildTammMobileSettingsEditV1(new List<SwModuleActivationInfoV1>());
                    tmmSettings.NumberOfTokenLicenseValidityDays = 2;
                    tmmSettings.NumberOfExpiredLicenseTolleranceDays = 3;//to simulate expiration this date must be greater than the validity of the token
                    tmmSettings.AssignedLicensesTotalNumber = 3;
                    tmmSettings.LicenseAssignmentMode = TammMobileLicenseAssignmentMode.Automatic;

                    uow.TammMobile.Setting.Update(company.Id, tmmSettings);

                    var loadedSettings = uow.TammMobile.Setting.Load(company.Id, MdmWebApiInterface.Web);
                    AssertTrue(loadedSettings.AvailableLicensesCount == 3);

                    //Request license from mobile
                    var firstLicense = requestLicenseFromWfm(requestWithoutHandHeldId);
                    AssertTrue(firstLicense.Status.Value == TammMobileLicenseStatus.Active);
                    var wfmRequestForNextCheck = new TammMobileLicenseRequestV1
                    {
                        ActivationKey = firstLicense.ActivationKey.ToHexString(),
                        ApplicationVersion = firstLicense.ApplicationVersion,
                        DeviceId = requestWithoutHandHeldId.DeviceId,
                        HandHeldId = firstLicense.HandHeldId,
                        HandHeldInfo = requestWithoutHandHeldId.HandHeldInfo,
                        Operator = requestWithoutHandHeldId.Operator,
                        Platform = requestWithoutHandHeldId.Platform,
                        WfmId = requestWithoutHandHeldId.WfmId
                    };

                    loadedSettings = uow.TammMobile.Setting.Load(company.Id, MdmWebApiInterface.Web);
                    AssertTrue(loadedSettings.AvailableLicensesCount == 2);

                    await uow.TammMobile.License.LicenseManagerAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    var licenseForWeb = searchLicense(firstLicense.Id);
                    AssertTrue(licenseForWeb.Status.Value == TammMobileLicenseStatus.Active);

                    var licensefromCheck = checkLicenseFromWfm(wfmRequestForNextCheck);
                    AssertTrue(licensefromCheck.Status.Value == TammMobileLicenseStatus.Active);

                    //Force expired date (mobile offline case)
                    DateTime th = DateTime.Today.AddDays(-(tmmSettings.NumberOfTokenLicenseValidityDays.Value + 1));
                    setLicenseExpirationDate(licensefromCheck.Id, th);

                    await uow.TammMobile.License.LicenseManagerAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    licenseForWeb = searchLicense(firstLicense.Id);
                    AssertTrue(licenseForWeb.Status.Value == TammMobileLicenseStatus.Expired);

                    loadedSettings = uow.TammMobile.Setting.Load(company.Id, MdmWebApiInterface.Web);
                    AssertTrue(loadedSettings.AvailableLicensesCount == 2);

                    //Force expired date for released (mobile offline case)
                    th = th.AddDays(-(tmmSettings.NumberOfExpiredLicenseTolleranceDays.Value + 1));
                    setLicenseExpirationDate(licensefromCheck.Id, th);

                    await uow.TammMobile.License.LicenseManagerAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    licenseForWeb = searchLicense(firstLicense.Id);
                    AssertTrue(licenseForWeb.Status.Value == TammMobileLicenseStatus.Released);

                    licensefromCheck = checkLicenseFromWfm(wfmRequestForNextCheck);
                    AssertTrue(licensefromCheck.Status.Value == TammMobileLicenseStatus.Absent);                    

                    loadedSettings = uow.TammMobile.Setting.Load(company.Id, MdmWebApiInterface.Web);
                    AssertTrue(loadedSettings.AvailableLicensesCount == 3);

                    var renewLicense = requestLicenseFromWfm(wfmRequestForNextCheck);
                    AssertTrue(renewLicense.Status.Value == TammMobileLicenseStatus.Active);

                    licensefromCheck = checkLicenseFromWfm(wfmRequestForNextCheck);
                    AssertTrue(licensefromCheck.Status.Value == TammMobileLicenseStatus.Active);

                    licenseForWeb = searchLicense(firstLicense.Id);
                    AssertTrue(licenseForWeb.Status.Value == TammMobileLicenseStatus.Active);

                    loadedSettings = uow.TammMobile.Setting.Load(company.Id, MdmWebApiInterface.Web);
                    AssertTrue(loadedSettings.AvailableLicensesCount == 2);


                    await uow.TammMobile.License.LicenseManagerAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    licensefromCheck = checkLicenseFromWfm(wfmRequestForNextCheck);
                    AssertTrue(licensefromCheck.Status.Value == TammMobileLicenseStatus.Active);

                    licenseForWeb = searchLicense(firstLicense.Id);
                    AssertTrue(licenseForWeb.Status.Value == TammMobileLicenseStatus.Active);


                    //Test case 2

                    CleanUpDbTables(uow, "M_MOBACT", "M_MOBLOG", "M_MOBHHT", "CFGNEG");

                    ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForTammMobileBasicModule);

                    uow.TammMobile.Setting.Update(company.Id, tmmSettings);

                    loadedSettings = uow.TammMobile.Setting.Load(company.Id, MdmWebApiInterface.Web);
                    AssertTrue(loadedSettings.AvailableLicensesCount == 3);

                    firstLicense = requestLicenseFromWfm(requestWithoutHandHeldId);
                    AssertTrue(firstLicense.Status.Value == TammMobileLicenseStatus.Active);
                    wfmRequestForNextCheck = new TammMobileLicenseRequestV1
                    {
                        ActivationKey = firstLicense.ActivationKey.ToHexString(),
                        ApplicationVersion = firstLicense.ApplicationVersion,
                        DeviceId = requestWithoutHandHeldId.DeviceId,
                        HandHeldId = firstLicense.HandHeldId,
                        HandHeldInfo = requestWithoutHandHeldId.HandHeldInfo,
                        Operator = requestWithoutHandHeldId.Operator,
                        Platform = requestWithoutHandHeldId.Platform,
                        WfmId = requestWithoutHandHeldId.WfmId
                    };

                    loadedSettings = uow.TammMobile.Setting.Load(company.Id, MdmWebApiInterface.Web);
                    AssertTrue(loadedSettings.AvailableLicensesCount == 2);

                    await uow.TammMobile.License.LicenseManagerAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    licenseForWeb = searchLicense(firstLicense.Id);
                    AssertTrue(licenseForWeb.Status.Value == TammMobileLicenseStatus.Active);

                    licensefromCheck = checkLicenseFromWfm(wfmRequestForNextCheck);
                    AssertTrue(licensefromCheck.Status.Value == TammMobileLicenseStatus.Active);

                    //Force expired date (mobile offline case)
                    th = DateTime.Today.AddDays(-(tmmSettings.NumberOfTokenLicenseValidityDays.Value + 1));
                    setLicenseExpirationDate(licensefromCheck.Id, th);

                    await uow.TammMobile.License.LicenseManagerAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    licenseForWeb = searchLicense(firstLicense.Id);
                    AssertTrue(licenseForWeb.Status.Value == TammMobileLicenseStatus.Expired);

                    loadedSettings = uow.TammMobile.Setting.Load(company.Id, MdmWebApiInterface.Web);
                    AssertTrue(loadedSettings.AvailableLicensesCount == 2);

                    //Force expired date for released (mobile offline case)
                    th = th.AddDays(-(tmmSettings.NumberOfExpiredLicenseTolleranceDays.Value + 1));
                    setLicenseExpirationDate(licensefromCheck.Id, th);

                    await uow.TammMobile.License.LicenseManagerAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    licenseForWeb = searchLicense(firstLicense.Id);
                    AssertTrue(licenseForWeb.Status.Value == TammMobileLicenseStatus.Released);

                    licensefromCheck = checkLicenseFromWfm(wfmRequestForNextCheck);
                    AssertTrue(licensefromCheck.Status.Value == TammMobileLicenseStatus.Absent);

                    loadedSettings = uow.TammMobile.Setting.Load(company.Id, MdmWebApiInterface.Web);
                    AssertTrue(loadedSettings.AvailableLicensesCount == 3);

                    for(int i= 1; i <= 3; i++)
                    {
                        var mobact = new M_MOBACT()
                        {
                            IDN = idn,
                            DEVICEID = $"{SampleORM.SampleMOBDEVICEID}{i}",
                            ACTID = SampleORM.SampleMOBACTID,
                            APPV = SampleORM.SampleMOBAPPV,
                            FST = TammMobileLicenseStatus.Active,
                            PLATFORM = TammMobilePlatform.Android,
                            DES = SampleORM.SampleMOBDES,
                            URD = DateTime.Now,
                            UPD = DateTime.Now,
                        };

                        M_MOBACTDB.Create(mobact, uow);
                    }

                    loadedSettings = uow.TammMobile.Setting.Load(company.Id, MdmWebApiInterface.Web);
                    AssertTrue(loadedSettings.AvailableLicensesCount == 0);

                    renewLicense = requestLicenseFromWfm(wfmRequestForNextCheck);
                    AssertTrue(renewLicense.Status.Value == TammMobileLicenseStatus.Requested);

                    inTransaction.Cancel = true;
                }).ConfigureAwait(false);
            }
        }
    }
}
