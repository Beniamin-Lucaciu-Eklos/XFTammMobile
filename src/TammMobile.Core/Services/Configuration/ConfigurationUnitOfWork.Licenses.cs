using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Data;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;

namespace TammMobile.Core.Services.Configuration
{
    public partial interface IConfigurationUnitOfWork : ITMUnitOfWork
    {
        Task<bool> CheckTSMActivationValidityAndSyncLocalAsync(CancellationToken cancellationToken);

        Task<bool> CheckTSMOnlineActivationValidityAndSyncLocalAsync(CancellationToken cancellationToken);

        Task<ConfigurationCheckResult> CheckOnLineLicenseAndSynchLocalAsync(CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<TammMobileLicenseV1>> CreateAndActivateLicenseAsync(CancellationToken cancellationToken);

        Task RevokeLicenseAsync(TammMobileLicenseV1 license, CancellationToken cancellationToken);

        bool IsLicenseActivated { get; }
    }

    public partial class ConfigurationUnitOfWork : TMUnitOfWork, IConfigurationUnitOfWork
    {
        public async Task<ConfigurationCheckResult> CheckOnLineLicenseAndSynchLocalAsync(CancellationToken cancellationToken)
        {
#if DEBUG_TEST_FEATURES
            if (Context.Application.DebugOptions.IsOnlineLicenseToBeChecked)
                return ConfigurationCheckResult.AsDone();
#endif
            var status = await CheckConfigurationAsync(ConfigurationCheckModes.TSMOnlineActivationValidity, cancellationToken)
                            .ConfigureAwait(false);

            return status;
        }

        //TMBL App License Check TSM And Sync Local
        public async Task<bool> CheckTSMActivationValidityAndSyncLocalAsync(CancellationToken cancellationToken)
        {
#if DEBUG_TEST_FEATURES
            if (Context.Application.DebugOptions.IsFakeLicense)
            {
                if (!TsmService.HasLicenseActivationFile)
                {
                    global::Tsm.Tsm.SaveActivationData(global::Tsm.Tsm.ActivationMode.DataCollectorClient,
                        Tsm.BlackNova.SecretKey(global::Tsm.Tsm.LibraryVersion, global::Tsm.Tsm.ActivationMode.DataCollectorClient));
                }
                return true;
            }
#endif

            bool isValid;

            if (!TsmService.HasLicenseActivationFile
|| Context.Application.Options.HandHeldId.IsNullOrWhiteSpace())
            {
                await TsmService.DeleteLicenseActivationDataAsync(cancellationToken).ConfigureAwait(false);
                await ResetLicenseExpirationDateAsync(cancellationToken).ConfigureAwait(false);
                isValid = false;
            }
            else
            {
                var appSetting = await GetLicenseAppSettingsAsync(cancellationToken).ConfigureAwait(false);

                if (!appSetting.IsValidActivationKey
                    || appSetting.IsLicenseExpired
                    || appSetting.LicenseStatus != TammMobileLicenseStatus.Active)
                {
                    var licenseStatus = appSetting.LicenseStatus == TammMobileLicenseStatus.Absent
                                                        ? TammMobileLicenseStatus.Absent.ToString()
                                                        : TammMobileLicenseStatus.Disabled.ToString();

                    using (HoldConnection())
                    {
                        await TransactionalAsync(async inTransaction =>
                        {
                            await DbService.SaveAppSettingAsync(DbAppSettingKind.LicenseStatus, licenseStatus, false, cancellationToken).ConfigureAwait(false);
                            await DbService.SaveAppSettingAsync(DbAppSettingKind.LicenseExpirationDate, DateTime.MinValue.PackDateTimeyyyyMMddHHmm(), true, cancellationToken).ConfigureAwait(false);
                        })
                        .ConfigureAwait(false);
                    }

                    await TsmService.DeleteLicenseActivationDataAsync(cancellationToken).ConfigureAwait(false);

                    isValid = false;
                }
                else
                {
                    isValid = true;
                }
            }

            return isValid;
        }

        public async Task<bool> CheckTSMOnlineActivationValidityAndSyncLocalAsync(CancellationToken cancellationToken)
        {
            bool isValid = false;

#if DEBUG_TEST_FEATURES
            if (Context.Application.DebugOptions.IsOnlineLicenseToBeChecked)
                return true;
#endif
            try
            {
                if (TsmService.HasLicenseActivationFile)
                {
                    var licenseRequest = Context.BuildTammMobileLicenseRequestV1(TsmService.GetActivationId());
                    var outcome = await MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct) =>
                                    repowebApi.SearchMdmLicenseAsync(licenseRequest, ct), cancellationToken).ConfigureAwait(false);
                    //TMBL App License Check online license
                    var license = outcome.Outcome?.Data ?? new TammMobileLicenseV1 { Status = TammMobileLicenseStatus.Absent.Wrap(Context) };

                    if (outcome.IsSuccess)
                    {
                        switch (license.Status.Value)
                        {
                            case TammMobileLicenseStatus.Active:
                                await SaveLicenseExpirationDateAsync(outcome.Outcome.Data.ExpirationDate, cancellationToken).ConfigureAwait(false);
                                isValid = true;
                                break;

                            default:
                                await RevokeLicenseAsync(license, cancellationToken).ConfigureAwait(false);
                                break;
                        }
                    }
                    else
                    {
                        if (outcome.HasResponse)
                        {
                            await RevokeLicenseAsync(license, cancellationToken).ConfigureAwait(false);
                        }
                        else
                        {
                            isValid = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }

            return isValid;
        }

        //TMBL App License Reset Date Expiration
        private async Task ResetLicenseExpirationDateAsync(CancellationToken cancellationToken)
        {
            using (HoldConnection())
            {
                await SaveLicenseExpirationDateAsync(null, cancellationToken).ConfigureAwait(false);
            }
        }

        private async Task SaveLicenseExpirationDateAsync(DateTime? expirationDate, CancellationToken cancellationToken)
        {
            using (HoldConnection())
            {
                await DbService.SaveAppSettingAsync(DbAppSettingKind.LicenseExpirationDate, expirationDate.TryPackDateTimeyyyyMMddHHmm(), true, cancellationToken)
                    .ConfigureAwait(false);
            }
        }

        public async Task<TrnHttpClientOutcome<TammMobileLicenseV1>> CreateAndActivateLicenseAsync(CancellationToken cancellationToken)
        {
            TammMobileLicenseV1 license = new TammMobileLicenseV1 { Status = TammMobileLicenseStatus.Absent.Wrap(Context) };

            var licenseRequest = Context.BuildTammMobileLicenseRequestV1(TsmService.GetActivationId());

            var outcome = await MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct) =>
                            repowebApi.CreateMdmLicenseAsync(licenseRequest, ct), cancellationToken).ConfigureAwait(false);

            if (outcome.IsCanceled)
            {
                throw new TrnCanceledException(Resources);
            }
            else if (outcome.IsSuccess)
            {
                license = outcome.Outcome.Data;

                //TMBL App License Create 
                switch (license.Status.Value)
                {
                    case TammMobileLicenseStatus.Active:
                        TsmService.ActivateLicense(license.ActivationKey);
                        break;

                    default:
                        await TsmService.DeleteLicenseActivationDataAsync(cancellationToken).ConfigureAwait(false);
                        break;
                }
            }
            else if (outcome.HasResponse && outcome.Response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                await TsmService.DeleteLicenseActivationDataAsync(cancellationToken).ConfigureAwait(false);
                license = new TammMobileLicenseV1 { Status = TammMobileLicenseStatus.Absent.Wrap(Context) };
            }

            using (HoldConnection())
            {
                await DbService.SaveLicenseDataAsync(license, cancellationToken).ConfigureAwait(false);
            }

            return outcome;
        }

        public async Task RevokeLicenseAsync(TammMobileLicenseV1 license, CancellationToken cancellationToken)
        {
            license.Status = TammMobileLicenseStatus.Absent.Wrap(Context);

            await TsmService.DeleteLicenseActivationDataAsync(cancellationToken).ConfigureAwait(false);

            using (HoldConnection())
            {
                await DbService.SaveLicenseDataAsync(license, cancellationToken).ConfigureAwait(false);
            }

            var query = Context.BuildTammMobileLicenseRequestV1(TsmService.GetActivationId());

            await MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct) =>
                    repowebApi.RevokeMdmLicenseAsync(query,ct), cancellationToken).ConfigureAwait(false);
        }

        private class LicenseInfo
        {
            public bool IsValidActivationKey { get; set; }
            public bool IsLicenseExpired { get; set; }
            public TammMobileLicenseStatus LicenseStatus { get; set; }
        }

        private async Task<LicenseInfo> GetLicenseAppSettingsAsync(CancellationToken cancellationToken)
        {
            var licenseInfo = new LicenseInfo();

            using (HoldConnection())
            {
                var appSettings = await DbService.SearchAppSettingsAsync
                (
                    new List<string>{
                    DbAppSettingKind.ActivationKey,
                    DbAppSettingKind.HandHeldId,
                    DbAppSettingKind.LicenseExpirationDate,
                    DbAppSettingKind.LicenseStatus },
                    cancellationToken
                ).ConfigureAwait(false);

                var activationKeyOnDb = appSettings?.FirstOrDefault(x => x.Id == DbAppSettingKind.ActivationKey)?.Value;
                licenseInfo.IsValidActivationKey = activationKeyOnDb == TsmService.GetActivationId();

                var licenseExpirationOnDb = appSettings?.FirstOrDefault(x => x.Id == DbAppSettingKind.LicenseExpirationDate)?.Value;
                licenseInfo.IsLicenseExpired = !licenseExpirationOnDb.IsNullOrWhiteSpace()
                                                && string.Compare(licenseExpirationOnDb, DateTime.Now.PackDateTimeyyyyMMddHHmm(), StringComparison.InvariantCulture) <= 0;

                var licenseStatusOnDb = appSettings?.FirstOrDefault(x => x.Id == DbAppSettingKind.LicenseStatus)?.Value;
                licenseInfo.LicenseStatus = GetLicenseStatus(licenseStatusOnDb);
            }

            return licenseInfo;
        }

        private static TammMobileLicenseStatus GetLicenseStatus(string licenseStatus)
        {
            TammMobileLicenseStatus tammMobileLicenseStatus;

            if (licenseStatus is null || licenseStatus == TammMobileLicenseStatus.Absent.ToString())
            {
                tammMobileLicenseStatus = TammMobileLicenseStatus.Absent;
            }
            else if (licenseStatus == TammMobileLicenseStatus.Active.ToString())
            {
                tammMobileLicenseStatus = TammMobileLicenseStatus.Active;
            }
            else if (licenseStatus == TammMobileLicenseStatus.Disabled.ToString())
            {
                tammMobileLicenseStatus = TammMobileLicenseStatus.Disabled;
            }
            else if (licenseStatus == TammMobileLicenseStatus.Expired.ToString())
            {
                tammMobileLicenseStatus = TammMobileLicenseStatus.Expired;
            }
            else if (licenseStatus == TammMobileLicenseStatus.Requested.ToString())
            {
                tammMobileLicenseStatus = TammMobileLicenseStatus.Requested;
            }
            else
            {
                tammMobileLicenseStatus = TammMobileLicenseStatus.Absent;
            }

            return tammMobileLicenseStatus;
        }

        public bool IsLicenseActivated
        {
            get
            {
                /*  if (Xamarin.Forms.Device.RuntimePlatform== Xamarin.Forms.Device.iOS)
                  {
                      //WORKAROUND TEMPORANEO iOS
                      if (Context.Configuration.HandHeldId.IsNullOrWhiteSpace())
                          return false;
                      return TsmService.IsLicenseActivated;
                  }*/
                return TsmService.IsLicenseActivated;
            }
        }
    }
}