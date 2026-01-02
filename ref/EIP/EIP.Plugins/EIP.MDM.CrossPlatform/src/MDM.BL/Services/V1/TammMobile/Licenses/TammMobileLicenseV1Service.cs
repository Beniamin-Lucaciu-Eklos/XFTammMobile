using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.HandHelds;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.TammMobile.Licenses
{
    public partial class TammMobileLicenseV1Service : MdmV1Service<IMdmUnitOfWork>, ITammMobileLicenseV1Service
    {
        private const string Salt = "8768c86444c0d55a0b2b4d0e2a4de106";
        private const int IdSize = 16;
        private const string SharedKey = "10d373c2f6cae0df376d6bb975ab1198af2e7bb1ce5ae0655519b074196af7d33e016bafb4a8720be8a3d07522991efd1bf2c4a62947b682fb2979f5aa190c628a1e9bf582e691422519ccdfbf168fb21148748c1a3f5b4312e3125fd62b27dbadc08456d43499a65a8448a29c958502830c94c51e56c7a34c7450d8a5c05b82";

        private readonly ITammMobileLicenseV1Repository _repoTammMobileLicense;

        public TammMobileLicenseV1Service(ITammMobileLicenseV1Repository repoTammMobileLicense)
        {
            _repoTammMobileLicense = repoTammMobileLicense;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoTammMobileLicense.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(TammMobileLicenseV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<TammMobileLicenseExtendedV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TammMobileLicenseExtendedV1> UpdateForApi(TammMobileLicenseEditV1 dto)
        {
            try
            {
                ValidateIncomingData(dto);

                var existingLicense = _repoTammMobileLicense.LoadForExtended(dto.Id);

                if (existingLicense == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id);

                ValidateBusinessRules(existingLicense, dto);

                TammMobileActivityKind? activityKind = null;

                switch (dto.Status)
                {
                    case TammMobileLicenseStatus.Active:
                        {
                            if (existingLicense.Status.Value == TammMobileLicenseStatus.Disabled || existingLicense.Status.Value == TammMobileLicenseStatus.Requested || existingLicense.Status.Value == TammMobileLicenseStatus.Released)
                                activityKind = TammMobileActivityKind.LicenseEnabling;
                        }
                        break;
                    case TammMobileLicenseStatus.Disabled:
                        {
                            if (existingLicense.Status.Value == TammMobileLicenseStatus.Active || existingLicense.Status.Value == TammMobileLicenseStatus.Expired || existingLicense.Status.Value == TammMobileLicenseStatus.Released)
                                activityKind = TammMobileActivityKind.LicenseDisabling;
                        }
                        break;
                }

                existingLicense.Status = dto.Status.Wrap(UnitOfWork.Context);
                if (dto.Status == TammMobileLicenseStatus.Expired && (!existingLicense.ExpirationDate.HasValue || existingLicense.ExpirationDate.Value > DateTime.Now || existingLicense.Status?.Value != TammMobileLicenseStatus.Expired))
                    existingLicense.ExpirationDate = DateTime.Now;

                existingLicense.Note = dto.Note;

                var licenseUpdated = _repoTammMobileLicense.UpdateForExtended(existingLicense);

                if (licenseUpdated != null && activityKind.HasValue)
                    SafeCreateTammMobileLicenseLog(licenseUpdated, activityKind.Value, DateTime.Now, UnitOfWork.Context.User.OperatorDescription);

                var outcome = licenseUpdated.AsCompleted();
                return outcome;

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> CreateForWfmApi(TammMobileLicenseRequestV1 licenseRequest)
        {
            try
            {
                TammMobileLicenseV1 item = CreateForWfm(licenseRequest);
                TrnDto dto = item.FilterProperties(UnitOfWork.Context.Data.Settings.Dto);

                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> SearchForWfmApi(TammMobileLicenseRequestV1 licenseRequest)
        {
            try
            {
                TammMobileLicenseV1 item = SearchForWfm(licenseRequest);
                TrnDto dto = item.FilterProperties(UnitOfWork.Context.Data.Settings.Dto);

                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> DeleteForApi(TammMobileLicenseRequestV1 licenseRequest)
        {
            try
            {
                TammMobileLicenseV1 item = Delete(licenseRequest);
                TrnDto dto = item.FilterProperties(UnitOfWork.Context.Data.Settings.Dto);

                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void ComputeLicenseStatusForWfm(TammMobileLicenseV1 license)
        {
            if (license != null && license.Status != null && license.Status.Value == TammMobileLicenseStatus.Released)
                license.Status = TammMobileLicenseStatus.Absent.Wrap(UnitOfWork.Context);
        }

        private TammMobileLicenseV1 CreateForWfm(TammMobileLicenseRequestV1 wfmRequest)
        {
            try
            {
                ValidateIncomingDataForCreateLicense(wfmRequest);

                ValidateBusinessRules(wfmRequest);

                var licenses = _repoTammMobileLicense.Search(wfmRequest.WfmId, wfmRequest.DeviceId, null, null);

                TammMobileLicenseV1 existingLicense = licenses != null && licenses.Count == 1 ? licenses.First() : null;

                if (existingLicense != null && existingLicense.Status?.Value == TammMobileLicenseStatus.Active && existingLicense.ExpirationDate.Expired(DateTime.Now))
                {
                    existingLicense = ProcessExpiredLicense(existingLicense);
                }

                TammMobileLicenseV1 requestedLicense = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    if (existingLicense == null)
                        requestedLicense = ProcessNewLicenseRequest(wfmRequest);
                    else
                        requestedLicense = UpdateLicenseInfoByWfmRequestIfNeeded(existingLicense, wfmRequest);
                });

                ComputeLicenseStatusForWfm(requestedLicense);

                return requestedLicense;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private TammMobileLicenseV1 ProcessExpiredLicense(TammMobileLicenseV1 license)
        {
            UnitOfWork.Transactional(inTransaction =>
            {
                license.Status = TammMobileLicenseStatus.Expired.Wrap(UnitOfWork.Context);
                license = _repoTammMobileLicense.Update(license);

                SafeCreateTammMobileLicenseLog(license, TammMobileActivityKind.LicenseExpired);
            });

            return license;
        }

        private void ReconcileHandHeldInfo(TammMobileLicenseV1 license, TammMobileLicenseRequestV1 request)
        {
            if (request.HandHeldId.IsNullOrWhiteSpace())
                request.HandHeldId = license.HandHeldId;

            TammMobileHandHeldV1 hht = CreateOrUpdateHandHeldInfoByLicenseRequest(request);

            license.HandHeldId = hht.Id;
            request.HandHeldId = hht.Id;
        }

        private bool MustActivateLicense(TammMobileLicenseV1 lic)
        {
            return lic == null || (lic.ActivationKey == null || lic.ActivationKey.Length == 0);
        }

        private TammMobileLicenseV1 ActivateOrRenewExistingLicense(TammMobileLicenseV1 existingLicense, TammMobileLicenseRequestV1 request)
        {
            if (MustActivateLicense(existingLicense))
                existingLicense = ActivateLicense(existingLicense, request);
            else
                existingLicense = RenewLicense(existingLicense, request);

            return existingLicense;
        }

        private TammMobileLicenseV1 UpdateLicenseInfoByWfmRequestIfNeeded(TammMobileLicenseV1 existingLicense, TammMobileLicenseRequestV1 request)
        {
            if (existingLicense.Status.Value != TammMobileLicenseStatus.Absent)
                ReconcileHandHeldInfo(existingLicense, request);

            switch (existingLicense.Status.Value)
            {
                case TammMobileLicenseStatus.Expired:
                case TammMobileLicenseStatus.Active:
                    {
                        existingLicense = ActivateOrRenewExistingLicense(existingLicense, request);
                    }
                    break;

                case TammMobileLicenseStatus.Disabled:
                    {
                        SafeCreateTammMobileLicenseLogByWfmRequest(request, TammMobileActivityKind.RefusalLicenseAssignment);
                    }
                    break;

                case TammMobileLicenseStatus.Requested:
                    {
                        existingLicense = ActivateLicenseInRequestStatusIfAllowed(existingLicense, request);
                    }
                    break;

                case TammMobileLicenseStatus.Released:
                    {
                        existingLicense = ActivateLicenseInReleasedStatusIfAllowed(existingLicense, request);
                    }
                    break;
            }

            return existingLicense;
        }

        private TammMobileHandHeldV1 CreateOrUpdateHandHeldInfoByLicenseRequest(TammMobileLicenseRequestV1 request)
        {
            TammMobileHandHeldV1 hht = null;

            if (!request.HandHeldId.IsNullOrWhiteSpace())
                hht = UnitOfWork.TammMobile.UpdateHandHeldInfo(request);

            if (hht == null)
            {
                hht = UnitOfWork.TammMobile.CreateHandHeldInfo(request);
                request.HandHeldId = hht.Id;
                SafeCreateTammMobileLicenseLogByWfmRequest(request, TammMobileActivityKind.DeviceRegistration);
            }

            return hht;
        }

        private TammMobileLicenseV1 ProcessNewLicenseRequest(TammMobileLicenseRequestV1 request)
        {
            TammMobileHandHeldV1 hht = CreateOrUpdateHandHeldInfoByLicenseRequest(request);

            var license = CreateLicenseInRequestedStatus(request);

            license = ActivateLicenseInRequestStatusIfAllowed(license, request);

            return license;
        }

        private TammMobileLicenseV1 ActivateLicenseInRequestStatusIfAllowed(TammMobileLicenseV1 license, TammMobileLicenseRequestV1 request)
        {
            TammMobileLicenseAssignmentMode assignementMode = UnitOfWork.TammMobile.GetLicenseAssignmentMode(request.WfmId);

            if (assignementMode == TammMobileLicenseAssignmentMode.Automatic)
            {
                bool isAvailable = IsNewLicenseAvailable(request.WfmId);

                if (isAvailable)
                {
                    license = ActivateLicense(license, request);
                }
                else
                {
                    SafeCreateTammMobileLicenseLogByWfmRequest(request, TammMobileActivityKind.RefusalLicenseAssignment);
                }
            }
            else
            {
                SafeCreateTammMobileLicenseLogByWfmRequest(request, TammMobileActivityKind.LicenseRequest, license.LastAccessDate);
            }

            return license;
        }

        private TammMobileLicenseV1 ActivateLicenseInReleasedStatusIfAllowed(TammMobileLicenseV1 license, TammMobileLicenseRequestV1 request)
        {
            TammMobileLicenseAssignmentMode assignementMode = UnitOfWork.TammMobile.GetLicenseAssignmentMode(request.WfmId);

            if (assignementMode == TammMobileLicenseAssignmentMode.Automatic)
            {
                bool isAvailable = IsNewLicenseAvailable(request.WfmId);

                if (isAvailable)
                {
                    license = ActivateOrRenewExistingLicense(license, request);
                }
                else
                {
                    license.Status = TammMobileLicenseStatus.Requested.Wrap(UnitOfWork.Context);
                    _repoTammMobileLicense.Update(license);

                    SafeCreateTammMobileLicenseLogByWfmRequest(request, TammMobileActivityKind.LicenseRequest, license.LastAccessDate);
                }
            }
            else
            {
                license.Status = TammMobileLicenseStatus.Requested.Wrap(UnitOfWork.Context);
                _repoTammMobileLicense.Update(license);

                SafeCreateTammMobileLicenseLogByWfmRequest(request, TammMobileActivityKind.LicenseRequest, license.LastAccessDate);
            }

            return license;
        }

        private TammMobileLicenseV1 ActivateLicense(TammMobileLicenseV1 license, TammMobileLicenseRequestV1 request)
        {
            license = FillWithActivationDataByWfmRequest(license, request);

            license = _repoTammMobileLicense.Update(license);

            SafeCreateTammMobileLicenseLogByWfmRequest(request, TammMobileActivityKind.LicenseEnabling, license.LastAccessDate);

            return license;
        }

        private TammMobileLicenseV1 RenewLicense(TammMobileLicenseV1 license, TammMobileLicenseRequestV1 request)
        {
            var lastStatus = license.Status?.Value ?? TammMobileLicenseStatus.Released;

            license = FillForLicenseRenew(license, request.WfmId, request.Operator);

            license = _repoTammMobileLicense.Update(license);

            SafeCreateTammMobileLicenseLogByWfmRequest(request, lastStatus != TammMobileLicenseStatus.Released ? TammMobileActivityKind.TokenRenew : TammMobileActivityKind.LicenseEnabling, DateTime.Now);

            return license;
        }

        private TammMobileLicenseV1 SearchForWfm(TammMobileLicenseRequestV1 request)
        {
            try
            {
                ValidateIncomingDataForSearchLicense(request);

                TammMobileLicenseV1 license = _repoTammMobileLicense.Search(request.WfmId, request.DeviceId, request.ActivationKey, null).FirstOrDefault();

                if (license == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.TammMobileLicense.ToKvp(request.WfmId));

                if (license.Status?.Value == TammMobileLicenseStatus.Active || license.Status?.Value == TammMobileLicenseStatus.Expired)
                {
                    license = FillForLicenseRenew(license, request.WfmId, request.Operator);

                    ReconcileHandHeldInfo(license, request);

                    license = _repoTammMobileLicense.Update(license);

                    SafeCreateTammMobileLicenseLog(license, TammMobileActivityKind.TokenRenew, DateTime.Now, request.Operator);
                }

                ComputeLicenseStatusForWfm(license);

                return license;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private TammMobileLicenseV1 FillForLicenseRenew(TammMobileLicenseV1 license, string wfmId, string operatorDescription)
        {
            license.Status = TammMobileLicenseStatus.Active.Wrap(UnitOfWork.Context);
            license.LastAccessDate = DateTime.Now;
            license.OperatorDescription = operatorDescription.IfNullOrWhiteSpace(() => MdmConstants.DefaultOperatorDescriptionForScheduler);

            license = ComputeNewLicenseExpirationDate(license, wfmId);

            return license;
        }

        public TammMobileLicenseV1 Delete(TammMobileLicenseRequestV1 request)
        {
            try
            {
                ValidateIncomingDataForDeleteLicense(request);

                var licenses = _repoTammMobileLicense.Search(request.WfmId, request.DeviceId, request.ActivationKey, null);

                if (licenses == null || licenses.Count > 1)
                {
                    UnitOfWork.Logger.WriteError($"Unable to revoke license (WfmId:{request.WfmId}|HandHeldId:{request.DeviceId}|ActivationKey:{request.ActivationKey}): found {licenses?.Count ?? 0} items", TammMobileLogTags.License);
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.TammMobileLicense.ToKvp(request.WfmId));
                }

                TammMobileLicenseV1 license = licenses.First();

                license.Status = TammMobileLicenseStatus.Disabled.Wrap(UnitOfWork.Context);
                license.ExpirationDate = null;
                license.LastAccessDate = DateTime.Now;
                license.HandHeldDescription = request.HandHeldInfo.ToHandHeldDescriptionV1(UnitOfWork.Context);
                license.OperatorDescription = request.Operator;

                if (request.HandHeldId.IsNullOrWhiteSpace())
                    request.HandHeldId = license.HandHeldId;

                int affectedRows = _repoTammMobileLicense.Delete(license.Id);

                SafeCreateTammMobileLicenseLogByWfmRequest(request, TammMobileActivityKind.LicenseDisabling, license.LastAccessDate);

                return license;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<TammMobileLicenseExtendedV1> Search(TammMobileLicenseV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                var tammMobileLicenseWebItems = _repoTammMobileLicense.SearchForExtended(filters, settings);
                return tammMobileLicenseWebItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void ValidateIncomingDataForSearchLicense(TammMobileLicenseRequestMainInfoV1 license)
        {
            if (license.WfmId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WfmId);

            if (license.DeviceId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceId);
        }

        private void ValidateIncomingData(TammMobileLicenseEditV1 dto)
        {
            if (dto == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.TammMobileLicense);

            if (dto.Id.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (!dto.Status.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Status.ToKvp(dto.Status));
        }

        private void ValidateBusinessRules(TammMobileLicenseExtendedV1 existingLicense, TammMobileLicenseEditV1 request)
        {
            if (existingLicense != null && request != null)
            {
                if (existingLicense.Status?.Value != TammMobileLicenseStatus.Released && request.Status == TammMobileLicenseStatus.Released)
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Status.ToKvp(request.Status));
            }
        }

        private void ValidateIncomingDataForCreateLicense(TammMobileLicenseRequestV1 licenseRequest)
        {
            if (licenseRequest.WfmId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WfmId);

            if (licenseRequest.DeviceId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceId);

            if (!IsValidDeviceId(licenseRequest.DeviceId))
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.DeviceId.ToKvp(licenseRequest.DeviceId));

            if (licenseRequest.HandHeldInfo == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.HandHeldInfo);

            if (licenseRequest.Platform.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Platform);
        }

        private void ValidateIncomingDataForDeleteLicense(TammMobileLicenseRequestV1 licenseRequest)
        {
            if (licenseRequest.WfmId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WfmId);

            if (licenseRequest.DeviceId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceId);
        }

        private void ValidateBusinessRules(TammMobileLicenseRequestV1 licenseRequest)
        {
            string companyId = _repoTammMobileLicense.ExtractCompanyId(licenseRequest.WfmId);

            if (!IsTammMobileBasicModuleEnabled(companyId))
            {
                UnitOfWork.Framework.ThrowForAbsenceOfModule("T-XMMP001");
            }
        }

        private bool IsNewLicenseAvailable(string wfmId)
        {
            var assignedLicensesTotalNumber = UnitOfWork.TammMobile.GetAssignedLicensesTotalNumber(wfmId);

            string companyId = _repoTammMobileLicense.ExtractCompanyId(wfmId);

            uint alreadyAssignedLicensesCount = GetAlreadyAssignedLicensesCount(companyId);

            bool isLicenseAvailable = assignedLicensesTotalNumber > alreadyAssignedLicensesCount;
            return isLicenseAvailable;
        }

        public uint GetAlreadyAssignedLicensesCountByWfmId(string wfmId)
        {
            string companyId = _repoTammMobileLicense.ExtractCompanyId(wfmId);

            uint alreadyAssignedLicensesCount = GetAlreadyAssignedLicensesCount(companyId);
            return alreadyAssignedLicensesCount;
        }

        public uint GetAlreadyAssignedLicensesCount(string companyId)
        {
            uint alreadyAssignedLicensesCount = _repoTammMobileLicense.Count(companyId, new TrnEnumArrayFilter<TammMobileLicenseStatus>(new TammMobileLicenseStatus[] { TammMobileLicenseStatus.Active, TammMobileLicenseStatus.Expired }));
            return alreadyAssignedLicensesCount;
        }

        private void SafeCreateTammMobileLicenseLogByWfmRequest(TammMobileLicenseRequestV1 request, TammMobileActivityKind activity, DateTime? timestamp = null)
        {
            var log = new TammMobileLicenseLogRawDataV1
            {
                HandHeldId = request.HandHeldId,
                WfmId = request.WfmId,
                HandHeldInfo = request.HandHeldInfo,
                Timestamp = timestamp ?? DateTime.Now,
                Platform = request.Platform,
                LogKind = TammMobileLogKind.License,
                ActivityKind = activity,
                OperatorDescription = request.Operator.IfNullOrEmpty(() => UnitOfWork.Context.User.OperatorDescription),
                ApplicationVersion = request.ApplicationVersion,
                Result = TammMobileLogResult.Success,
                DeviceId = request.DeviceId,
            };

            try
            {
                UnitOfWork.TammMobile.CreateLog(log);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteWarning(ex, $"Unable to create Tamm Mobile License log {log.TrySerializeAsJson(UnitOfWork.Context)}");
            }
        }

        private void SafeCreateTammMobileLicenseLog(TammMobileLicenseV1 license, TammMobileActivityKind activity, DateTime? timestamp = null, string operatorDescription = MdmConstants.DefaultOperatorDescriptionForScheduler)
        {
            var log = new TammMobileLicenseLogRawDataV1
            {
                HandHeldId = license.HandHeldId,
                LicenseId = license.Id,
                HandHeldInfo = license.HandHeldDescription.ToHandHeldInfoV1(UnitOfWork.Context),
                Timestamp = timestamp ?? DateTime.Now,
                Platform = license.Platform,
                LogKind = TammMobileLogKind.License,
                ActivityKind = activity,
                OperatorDescription = operatorDescription,
                ApplicationVersion = license.ApplicationVersion,
                Result = TammMobileLogResult.Success,
            };

            try
            {
                UnitOfWork.TammMobile.CreateLog(log);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteWarning(ex, $"Unable to create Tamm Mobile License log {log.TrySerializeAsJson(UnitOfWork.Context)}");
            }
        }

        private TammMobileLicenseV1 CreateLicenseInRequestedStatus(TammMobileLicenseRequestV1 request)
        {
            var license = _repoTammMobileLicense.CreateForWfm(request.WfmId, request, TammMobileLicenseStatus.Requested, null, null);

            return license;
        }

        private TammMobileLicenseV1 FillWithActivationDataByWfmRequest(TammMobileLicenseV1 license, TammMobileLicenseRequestV1 request)
        {
            byte[] activationKey = GenerateActivationKey(request.DeviceId, MdmLibraryMode.HandHeldTerminal.GetDbValue()[0]);

            license.ActivationKey = activationKey;
            license.Status = TammMobileLicenseStatus.Active.Wrap(UnitOfWork.Context);

            license = ComputeNewLicenseExpirationDate(license, request.WfmId);

            license.LastAccessDate = DateTime.Now;
            license.OperatorDescription = request.Operator.IfNullOrWhiteSpace(() => MdmConstants.DefaultOperatorDescriptionForScheduler);

            return license;
        }

        private TammMobileLicenseV1 ComputeNewLicenseExpirationDate(TammMobileLicenseV1 license, string wfmId)
        {
            var numberOfTokenLicenseValidityDays = UnitOfWork.TammMobile.GetNumberOfTokenLicenseValidityDays(wfmId);
            DateTime expirationDate = DateTime.Now.AddDays(numberOfTokenLicenseValidityDays);

            license.ExpirationDate = expirationDate;

            return license;
        }

        private bool IsValidDeviceId(string deviceId)
        {
            byte[] deviceIdBytes = deviceId.ParseHexStringAsByteArray();

            if (deviceIdBytes.Length < 32)
            {
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.DeviceId.ToKvp(deviceId));
            }

            byte[] key = SharedKey.ParseHexStringAsByteArray();
            byte[] proof = new byte[16];
            byte[] originalNodeId = new byte[16];
            Array.Copy(deviceIdBytes, 16, proof, 0, 16);
            Array.Copy(deviceIdBytes, 0, originalNodeId, 0, 16);

            byte[] hashArg = new byte[128 + 16];
            originalNodeId.CopyTo(hashArg, 0);
            key.CopyTo(hashArg, 16);

            // step 1, calculate MD5 hash from input
            MD5 md5 = System.Security.Cryptography.MD5.Create();
            byte[] hash = md5.ComputeHash(hashArg);

            return hash.SequenceEqual(proof);
        }

        private byte[] GenerateActivationKey(string deviceId, char activationMode)
        {
            byte[] deviceIdBytes = deviceId.ParseHexStringAsByteArray();

            byte[] originalDeviceId = new byte[16];
            Array.Copy(deviceIdBytes, 0, originalDeviceId, 0, 16);

            byte[] salt = Salt.ParseHexStringAsByteArray();
            byte[] activation_id = new byte[16];

            int i;
            for (i = 0; i < IdSize; i++)
            {
                activation_id[i] = (byte)(originalDeviceId[i] ^ salt[i % salt.Length]);
            }

            activation_id[0] ^= (byte)activationMode;

            UInt32 tmp;

            for (int j = 3; j >= 0; j--)
            {
                tmp = Djb2(activation_id, 16);
                for (i = 0; i < 4; i++)
                {
                    activation_id[j * 4 + i] = (byte)(tmp & 0xFF);
                    tmp >>= 8;
                }
            }

            return activation_id;
        }

        private static UInt32 Djb2(byte[] p, int n)
        {
            UInt32 hash = 5381;
            int i;
            for (i = 0; i < n; i++)
            {
                //hash = ((hash << 5) + hash) + p[i];
                hash = hash * 33 + p[i];
            }
            return hash;
        }

        public void ValidateSearchFilters(TammMobileLicenseV1Filters filters)
        {
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
        }

        protected bool IsTammMobileBasicModuleEnabled(string companyId)
        {
            bool isEnabled = UnitOfWork.Framework.IsModuleCodeEnabled(companyId, MdmSwSettingConstants.ModuleCodeForTammMobileBasicModule);
            return isEnabled;
        }
    }
}
