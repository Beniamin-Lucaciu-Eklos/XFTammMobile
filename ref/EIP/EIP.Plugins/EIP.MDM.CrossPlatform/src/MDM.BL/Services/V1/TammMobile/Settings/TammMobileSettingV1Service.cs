using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Settings;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.TammMobile.Settings
{
    public class TammMobileSettingV1Service : MdmV1Service<IMdmUnitOfWork>, ITammMobileSettingV1Service
    {
        private readonly ITammMobileSettingV1Repository _repoTammMobileSetting;
        private readonly ICompanyV1Repository _repoCompany;
        private readonly ICompanyProfileV1Repository _repoCompanyProfile;
        private readonly ISwSettingV1Repository _repoSwSetting;

        public TammMobileSettingV1Service(ITammMobileSettingV1Repository repoTammMobileSetting, ICompanyV1Repository repoCompany, ICompanyProfileV1Repository repoCompanyProfile, ISwSettingV1Repository repoSwSetting)
        {
            _repoTammMobileSetting = repoTammMobileSetting;
            _repoCompany = repoCompany;
            _repoCompanyProfile = repoCompanyProfile;
            _repoSwSetting = repoSwSetting;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoTammMobileSetting.UnitOfWork = UnitOfWork;
            _repoCompany.UnitOfWork = UnitOfWork;
            _repoCompanyProfile.UnitOfWork = UnitOfWork;
            _repoSwSetting.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForWebApi(string companyId, TrnSearchSettingsV1 settings)
        {
            try
            {
                TammMobileSettingsV1 item = Load(companyId, MdmWebApiInterface.Web);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TammMobileSettingsV1 LoadForWfm(string wfmId)
        {
            try
            {
                string companyId = _repoTammMobileSetting.ExtractCompanyId(wfmId);

                return Load(companyId, MdmWebApiInterface.Wfm);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TammMobileSettingsV1 Load(string companyId, MdmWebApiInterface? webApiInterface)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                var filters = new InternalTammMobileSettingV1Filters
                {
                    CompanyId = new TrnStringArrayFilter(companyId),
                    
                    Parameters = new TrnStringArrayFilter(
                        MdmSwSettingConstants.TammMobileParamCodeForAssignedLicensesTotalNumber,
                        MdmSwSettingConstants.TammMobileParamCodeForLicenseManualAssignment,
                        MdmSwSettingConstants.TammMobileParamCodeForMobileWebServerUrl,
                        MdmSwSettingConstants.TammMobileParamCodeForNumberOfTokenLicenseValidityDays,
                        MdmSwSettingConstants.TammMobileParamCodeForNumberOfExpiredLicenseTolleranceDays,
                        MdmSwSettingConstants.TammMobileModuleCodeForAndroidPlatform,
                        MdmSwSettingConstants.TammMobileModuleCodeForWindowsPlatform,
                        MdmSwSettingConstants.TammMobileModuleCodeForUniversalWindowsPlatform,
                        MdmSwSettingConstants.TammMobileParamCodeForMeterProgrammerId,
                        MdmSwSettingConstants.TammMobileParamCodeForThresholdMassiveWorkForceDataReading,
                        MdmSwSettingConstants.TammMobileParamCodeForLogRollover)
                };

                List<SwSettingV1> swSettings = _repoTammMobileSetting.Search(filters, new TrnSearchSettingsV1());

                CompanyMainInfoV1 company = _repoCompany.Load(companyId);

                uint? assignedLicensesTotalNumber = GetAssignedLicensesTotalNumber(swSettings);

                uint? activatedLicensesCount = GetActivatedLicensesCount(companyId);

                uint? availableLicensesCount = ComputeAvailableLicensesCount(assignedLicensesTotalNumber, activatedLicensesCount);

                uint numberOfTokenLicenseValidityDays = GetNumberOfTokenLicenseValidityDays(swSettings);

                uint numberOfExpiredLicenseTolleranceDays = GetNumberOfExpiredLicenseTolleranceDays(swSettings);

                string webServerUrl = swSettings.Where(x => x.Key == MdmSwSettingConstants.TammMobileParamCodeForMobileWebServerUrl).FirstOrDefault()?.Value;

                TammMobileLicenseAssignmentMode? licenseAssignmentMode = GetLicenseAssignmentMode(swSettings);

                string androidPlatformParamValue = swSettings.Where(x => x.Key == MdmSwSettingConstants.TammMobileModuleCodeForAndroidPlatform).FirstOrDefault()?.Value;
                bool androidPlatformEnabled = !androidPlatformParamValue.IsNullOrWhiteSpace();

                string windowsPlatformParamValue = swSettings.Where(x => x.Key == MdmSwSettingConstants.TammMobileModuleCodeForWindowsPlatform).FirstOrDefault()?.Value;
                bool windowsPlatformEnabled = !windowsPlatformParamValue.IsNullOrWhiteSpace();

                string universalWindowsPlatformParamValue = swSettings.Where(x => x.Key == MdmSwSettingConstants.TammMobileModuleCodeForUniversalWindowsPlatform).FirstOrDefault()?.Value;
                bool universalWindowsPlatformEnabled = !universalWindowsPlatformParamValue.IsNullOrWhiteSpace();

                var swModuleActivationInfo = UnitOfWork.Framework.SearchSwModuleActivationInfo(new SwModuleActivationInfoV1Filters() { CompanyId = new TrnStringArrayFilter(companyId), SwModuleApplication = new TrnEnumArrayFilter<TrnApplicationKind>(TrnApplicationKind.Mobile) }, new TrnSearchSettingsV1());

                string appId = null;
                string environmentCode = null;

                string meterProgrammerId = swSettings.Where(x => x.Key == MdmSwSettingConstants.TammMobileParamCodeForMeterProgrammerId).FirstOrDefault()?.Value;

                uint? thresholdMwfDataReading = GetThresholdMwfDataReadingPerc(swSettings);

                uint? logRolloverDays = GetLogRolloverDays(swSettings);

                if (webApiInterface.HasValue && webApiInterface.Value == MdmWebApiInterface.Web)
                {
                    try
                    {
                        appId = _repoTammMobileSetting.BuildWfmId(UnitOfWork.Context.User.CompanyProfileId, companyId);
                        environmentCode = WebApiEnvironment.Current?.Mode;
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteWarning(ex);
                    }
                }

                var tammMobileSettings = new TammMobileSettingsV1
                {
                    ActivatedLicensesCount = activatedLicensesCount,
                    AssignedLicensesTotalNumber = assignedLicensesTotalNumber,
                    AvailableLicensesCount = availableLicensesCount,
                    Company = company,
                    LicenseAssignmentMode = licenseAssignmentMode.Wrap(UnitOfWork.Context),
                    NumberOfTokenLicenseValidityDays = numberOfTokenLicenseValidityDays,
                    WebServerUrl = webServerUrl,
                    AndroidPlatformEnabled = androidPlatformEnabled,
                    UniversalWindowsPlatformEnabled = universalWindowsPlatformEnabled,
                    WindowsPlatformEnabled = windowsPlatformEnabled,
                    SwModuleActivationInfo = swModuleActivationInfo.ToReduced(),
                    AppId = appId,
                    EnvironmentCode = environmentCode,
                    NumberOfExpiredLicenseTolleranceDays = numberOfExpiredLicenseTolleranceDays,
                    MeterProgrammerId = meterProgrammerId,
                    ThresholdMassiveWorkForceDataReading = thresholdMwfDataReading,
                    LogRolloverDays = logRolloverDays
                };

                return tammMobileSettings;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForWfmApi(string wfmId)
        {
            try
            {
                IEnumerable<SwSettingV1> items = SearchForWfm(wfmId);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(0);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private uint? GetAssignedLicensesTotalNumber(List<SwSettingV1> licenseSettings)
        {
            uint? assignedLicensesTotalNumber = null;

            SwSettingV1 assignedLicensesTotalNumberParam = licenseSettings.Where(x => x.Key == MdmSwSettingConstants.TammMobileParamCodeForAssignedLicensesTotalNumber).FirstOrDefault();
            if (assignedLicensesTotalNumberParam?.Value != null && !assignedLicensesTotalNumberParam.Value.IsNullOrWhiteSpace())
            {
                try
                {
                    assignedLicensesTotalNumber = Convert.ToUInt32(assignedLicensesTotalNumberParam.Value);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Unable to convert to uint Tamm mobile assigned licenses total number { assignedLicensesTotalNumberParam?.Value }");
                }
            }

            return assignedLicensesTotalNumber;
        }


        private uint? GetThresholdMwfDataReadingPerc(List<SwSettingV1> licenseSettings)
        {
            uint? thresholdMwfDataReadingPerc = null;

            SwSettingV1 thresholdMwfDataReading = licenseSettings.Where(x => x.Key == MdmSwSettingConstants.TammMobileParamCodeForThresholdMassiveWorkForceDataReading).FirstOrDefault();
            if (thresholdMwfDataReading?.Value != null && !thresholdMwfDataReading.Value.IsNullOrWhiteSpace())
            {
                try
                {
                    thresholdMwfDataReadingPerc = Convert.ToUInt32(thresholdMwfDataReading.Value);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Unable to convert to uint Tamm mobile Threshold Massive WorkForce Data Reading {thresholdMwfDataReading?.Value}");
                }
            }

            return thresholdMwfDataReadingPerc;
        }

        private uint? GetLogRolloverDays(List<SwSettingV1> licenseSettings)
        {
            uint? logRolloverDays = null;
            SwSettingV1 logRolloverSetting = licenseSettings.FirstOrDefault(s => s.Key == MdmSwSettingConstants.TammMobileParamCodeForLogRollover);
            if (logRolloverSetting?.Value != null && !logRolloverSetting.Value.IsNullOrWhiteSpace())
            {
                try
                {
                    logRolloverDays = Convert.ToUInt32(logRolloverSetting.Value);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Unable to convert to uint Tamm mobile Log rollover days {logRolloverSetting.Value}");
                }
            }

            return logRolloverDays;
        }

        public uint GetNumberOfTokenLicenseValidityDays(string wfmId)
        {
            SwSettingV1 swSetting = _repoTammMobileSetting.Load(wfmId, MdmSwSettingConstants.TammMobileParamCodeForNumberOfTokenLicenseValidityDays);
            List<SwSettingV1> swSettings = new List<SwSettingV1>();
            if (swSetting != null)
                swSettings.Add(swSetting);

            var numberOfTokenLicenseValidityDays = GetNumberOfTokenLicenseValidityDays(swSettings);
            return numberOfTokenLicenseValidityDays;
        }

        private uint GetNumberOfTokenLicenseValidityDays(List<SwSettingV1> tammMobilesettings)
        {
            uint? numberOfTokenLicenseValidityDays = null;

            SwSettingV1 numberOfTokenLicenseValidityDaysParam = tammMobilesettings.Where(x => x.Key == MdmSwSettingConstants.TammMobileParamCodeForNumberOfTokenLicenseValidityDays).FirstOrDefault();
            if (numberOfTokenLicenseValidityDaysParam?.Value != null && !numberOfTokenLicenseValidityDaysParam.Value.IsNullOrWhiteSpace())
            {
                try
                {
                    numberOfTokenLicenseValidityDays = Convert.ToUInt32(numberOfTokenLicenseValidityDaysParam.Value);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Unable to convert to uint Tamm mobile number of token license validity days { numberOfTokenLicenseValidityDaysParam?.Value }");
                }
            }

            return numberOfTokenLicenseValidityDays ?? MdmConstants.DefaultNumberOfTammMobileTokenLicenseValidityDays;
        }

        private uint GetNumberOfExpiredLicenseTolleranceDays(List<SwSettingV1> tammMobilesettings)
        {
            uint? numberOfExpiredLicenseTolleranceDays = null;

            SwSettingV1 numberOfExpiredLicenseTolleranceDaysParam = tammMobilesettings.Where(x => x.Key == MdmSwSettingConstants.TammMobileParamCodeForNumberOfExpiredLicenseTolleranceDays).FirstOrDefault();
            if (numberOfExpiredLicenseTolleranceDaysParam != null && !numberOfExpiredLicenseTolleranceDaysParam.Value.IsNullOrWhiteSpace())
            {
                try
                {
                    numberOfExpiredLicenseTolleranceDays = Convert.ToUInt32(numberOfExpiredLicenseTolleranceDaysParam.Value);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Unable to convert to uint Tamm mobile number of expired license tollerance days { numberOfExpiredLicenseTolleranceDaysParam?.Value }");
                }
            }

            return numberOfExpiredLicenseTolleranceDays ?? MdmConstants.DefaultNumberOfExpiredLicenseTolleranceDays;
        }

        private uint? GetActivatedLicensesCount(string companyId)
        {
            uint? activatedLicensesCount = null;

            try
            {
                activatedLicensesCount = UnitOfWork.TammMobile.License.GetAlreadyAssignedLicensesCount(companyId);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to compute Tamm mobile activated licenses count for Company Id  { companyId }");
            }

            return activatedLicensesCount;
        }

        private uint? ComputeAvailableLicensesCount(uint? assignedLicensesTotalNumber, uint? activatedLicensesCount)
        {
            uint? availableLicensesCount = null;

            try
            {
                if (assignedLicensesTotalNumber.HasValue && activatedLicensesCount.HasValue)
                    availableLicensesCount = assignedLicensesTotalNumber.Value >= activatedLicensesCount.Value ? (assignedLicensesTotalNumber.Value - activatedLicensesCount.Value) : 0;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to compute Tamm mobile available licenses count with assigned licenses total number { assignedLicensesTotalNumber } and activated licenses count { activatedLicensesCount }");
            }

            return availableLicensesCount;
        }

        private TammMobileLicenseAssignmentMode? GetLicenseAssignmentMode(List<SwSettingV1> licenseSettings)
        {
            TammMobileLicenseAssignmentMode? licenseAssignementMode = null;

            try
            {
                SwSettingV1 swSetting = licenseSettings.Where(x => x.Key == MdmSwSettingConstants.TammMobileParamCodeForLicenseManualAssignment).FirstOrDefault();

                licenseAssignementMode = swSetting != null && swSetting.Value == _repoTammMobileSetting.EnabledParameterFlag ? TammMobileLicenseAssignmentMode.Manual : TammMobileLicenseAssignmentMode.Automatic;

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to compute Tamm mobile license assignment mode");
            }

            return licenseAssignementMode;
        }

        public List<SwSettingV1> SearchForWfm(string wfmId)
        {
            try
            {
                if (wfmId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WfmId);

                List<SwSettingV1> items = _repoTammMobileSetting.Search(wfmId, MdmSwSettingConstants.TammMobileCodes?.ToArray() ?? new string[0]);

                var companies = _repoCompany.SearchForWfm(wfmId);

                if (companies != null && companies.Count > 0 && items != null && items.Any(x => x.Key == MdmSwSettingConstants.TammMobileModuleCodeForSmprIntegration && !x.Value.IsNullOrWhiteSpace()))
                {
                    var enelSecurityKey = UnitOfWork.TammMobile.BuildEnelTwoBeatToken(MdmConstants.NumberOfTokenValidityDaysForTammMobileWorkForceOrder);

                    if (enelSecurityKey != null)
                    {
                        companies.ForEach(x =>
                        {
                            var swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.TammMobileParamCodeForDeviceSecurityKeyToken, Value = enelSecurityKey?.Value }, x);
                            items.Add(swSetting);
                        });
                    }
                }

                if (companies != null && companies.Count > 0)
                {
                    companies.ForEach(x =>
                    {

                        var woSettings = _repoSwSetting.SearchForCompanyDefaultWorkOrderCommandSettings(x.Id);

                        if (woSettings != null)
                        {
                            var swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderBidirectionalSupplyTariffCode, Value = woSettings.BidirectionalSupplyTariffCode }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderUnidirectionalSupplyTariffCode, Value = woSettings.UnidirectionalSupplyTariffCode }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderCalendarCode, Value = woSettings.CalendarCode }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderPegiCode, Value = woSettings.PegiCode }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderMonoPhaseDeviceEngagedPower, Value = woSettings.MonoPhaseDeviceEngagedPower?.ToString(CultureInfo.InvariantCulture) }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderMonoPhaseDeviceAvailablePower, Value = woSettings.MonoPhaseDeviceAvailablePower?.ToString(CultureInfo.InvariantCulture) }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderBidirectionalSupply, Value = woSettings.BidirectionalSupply?.ToString() }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderBillingStartDate, Value = woSettings.BillingStartDate?.PackDateTimeyyyyMMddHHmmss() }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCode, Value = woSettings.DeviceDisplayCode }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomerCode, Value = woSettings.DeviceDisplayCustomerCode }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage1, Value = woSettings.DeviceDisplayCustomMessage1 }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage2, Value = woSettings.DeviceDisplayCustomMessage2 }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage3, Value = woSettings.DeviceDisplayCustomMessage3 }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage4, Value = woSettings.DeviceDisplayCustomMessage4 }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage5, Value = woSettings.DeviceDisplayCustomMessage5 }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplaySupplyContractStartDate, Value = woSettings.DeviceDisplaySupplyContractStartDate?.PackDateTimeyyyyMMddHHmmss() }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayTraderDescription, Value = woSettings.DeviceDisplayTraderDescription }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayTraderPhoneNumber, Value = woSettings.DeviceDisplayTraderPhoneNumber }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderDisconnectableSupply, Value = woSettings.DisconnectableSupply?.ToString() }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderLoadProfileSamplingFrequency, Value = woSettings.LoadProfileSamplingFrequency?.ToString(CultureInfo.InvariantCulture) }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderPrimaryElementRatioTransformer, Value = woSettings.PrimaryElementRatioTransformer?.ToString(CultureInfo.InvariantCulture) }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderSecondaryElementRatioTransformer, Value = woSettings.SecondaryElementRatioTransformer?.ToString(CultureInfo.InvariantCulture) }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderReadingDay, Value = woSettings.ReadingDay?.ToString(CultureInfo.InvariantCulture) }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderReadingMonth, Value = woSettings.ReadingMonth?.ToString(CultureInfo.InvariantCulture) }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderReadingRecurrence, Value = woSettings.ReadingRecurrence?.ToString(CultureInfo.InvariantCulture) }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderReductionFactor, Value = woSettings.ReductionFactor?.ToString(CultureInfo.InvariantCulture) }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderSemiDirectDeviceAvailablePower, Value = woSettings.SemiDirectDeviceAvailablePower?.ToString(CultureInfo.InvariantCulture) }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderSemiDirectDeviceEngagedPower, Value = woSettings.SemiDirectDeviceEngagedPower?.ToString(CultureInfo.InvariantCulture) }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderSupplyEndDate, Value = woSettings.SupplyEndDate?.PackDateTimeyyyyMMddHHmmss() }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderSupplyStartDate, Value = woSettings.SupplyStartDate?.PackDateTimeyyyyMMddHHmmss() }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderThreePhaseDeviceAvailablePower, Value = woSettings.ThreePhaseDeviceAvailablePower?.ToString(CultureInfo.InvariantCulture) }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderThreePhaseDeviceEngagedPower, Value = woSettings.ThreePhaseDeviceEngagedPower?.ToString(CultureInfo.InvariantCulture) }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderTsen, Value = woSettings.Tsen?.ToString(CultureInfo.InvariantCulture) }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderNetworkConnectionKind, Value = woSettings.NetworkConnectionKind?.GetDbValue() }, x);
                            items.Add(swSetting);

                            swSetting = _repoTammMobileSetting.Build(new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.ParamCodeForWorkOrderAlternativeSupplyPointCode, Value = woSettings.AlternativeSupplyPointCode }, x);
                            items.Add(swSetting);
                        }
                    });
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public uint GetAssignedLicensesTotalNumber(string wfmId)
        {
            SwSettingV1 swSetting = _repoTammMobileSetting.Load(wfmId, MdmSwSettingConstants.TammMobileParamCodeForAssignedLicensesTotalNumber);

            List<SwSettingV1> swSettings = new List<SwSettingV1>();
            if (swSetting != null)
                swSettings.Add(swSetting);

            var assignedLicensesTotalNumber = GetAssignedLicensesTotalNumber(swSettings);

            return assignedLicensesTotalNumber.HasValue ? assignedLicensesTotalNumber.Value : 0;
        }

        public TammMobileLicenseAssignmentMode GetLicenseAssignmentMode(string wfmId)
        {
            SwSettingV1 swSetting = _repoTammMobileSetting.Load(wfmId, MdmSwSettingConstants.TammMobileParamCodeForLicenseManualAssignment);
            List<SwSettingV1> swSettings = new List<SwSettingV1>();
            if (swSetting != null)
                swSettings.Add(swSetting);

            var mode = GetLicenseAssignmentMode(swSettings) ?? TammMobileLicenseAssignmentMode.Automatic;
            return mode;
        }

        public TrnDataOutcome<TammMobileSettingsV1> UpdateForWebApi(string companyId, TammMobileSettingsEditV1 dto)
        {
            try
            {
                var updatedDto = Update(companyId, dto, MdmWebApiInterface.Web);
                var outcome = updatedDto.AsCompleted();

                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TammMobileSettingsV1 Update(string companyId, TammMobileSettingsEditV1 dto, MdmWebApiInterface webApiInterface = MdmWebApiInterface.Web)
        {
            try
            {
                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.TammMobileSettingsEdit);

                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                CompanyMainInfoV1 company = _repoCompany.Load(companyId);

                var assignedLicensesTotalNumberSetting = new SwSettingV1()
                {
                    Company = new CompanyMainInfoV1() { Id = companyId },
                    Key = MdmSwSettingConstants.TammMobileParamCodeForAssignedLicensesTotalNumber,
                    Value = dto.AssignedLicensesTotalNumber.HasValue ? dto.AssignedLicensesTotalNumber.Value.ValueToString() : null,
                };

                var numberOfTokenLicenseValidityDaysSetting = new SwSettingV1()
                {
                    Company = new CompanyMainInfoV1() { Id = companyId },
                    Key = MdmSwSettingConstants.TammMobileParamCodeForNumberOfTokenLicenseValidityDays,
                    Value = dto.NumberOfTokenLicenseValidityDays.HasValue ? dto.NumberOfTokenLicenseValidityDays.Value.ValueToString() : null,
                };

                var webServerUrlSetting = new SwSettingV1()
                {
                    Company = new CompanyMainInfoV1() { Id = companyId },
                    Key = MdmSwSettingConstants.TammMobileParamCodeForMobileWebServerUrl,
                    Value = dto.WebServerUrl,
                };

                var licenseAssignmentModeSetting = new SwSettingV1()
                {
                    Company = new CompanyMainInfoV1() { Id = companyId },
                    Key = MdmSwSettingConstants.TammMobileParamCodeForLicenseManualAssignment,
                    Value = dto.LicenseAssignmentMode.HasValue ? (dto.LicenseAssignmentMode.Value == TammMobileLicenseAssignmentMode.Manual ? _repoTammMobileSetting.EnabledParameterFlag : null) : null,
                };

                var numberOfExpiredLicenseTolleranceDaysSetting = new SwSettingV1()
                {
                    Company = new CompanyMainInfoV1() { Id = companyId },
                    Key = MdmSwSettingConstants.TammMobileParamCodeForNumberOfExpiredLicenseTolleranceDays,
                    Value = dto.NumberOfExpiredLicenseTolleranceDays.HasValue ? dto.NumberOfExpiredLicenseTolleranceDays.Value.ValueToString() : null,
                };

                var swMooduleActivationInfoItems = new List<SwModuleActivationInfoV1>();
                if (dto.SwModuleActivationInfo != null && dto.SwModuleActivationInfo.Count() > 0)
                {
                    foreach (var item in dto.SwModuleActivationInfo)
                        swMooduleActivationInfoItems.Add(SwModuleActivationInfoV1.Build(item, company));
                }

                var meterProgrammerId = new SwSettingV1()
                {
                    Company = new CompanyMainInfoV1() { Id = companyId },
                    Key = MdmSwSettingConstants.TammMobileParamCodeForMeterProgrammerId,
                    Value = dto.MeterProgrammerId
                };

                var tresholdMwfDataReading = new SwSettingV1()
                {
                    Company = new CompanyMainInfoV1() { Id = companyId },
                    Key = MdmSwSettingConstants.TammMobileParamCodeForThresholdMassiveWorkForceDataReading,
                    Value = dto.ThresholdMassiveWorkForceDataReading.HasValue ? dto.ThresholdMassiveWorkForceDataReading.Value.ValueToString() : null
                };

                var logRolloverDays = new SwSettingV1()
                {
                    Company = new CompanyMainInfoV1() { Id = companyId },
                    Key = MdmSwSettingConstants.TammMobileParamCodeForLogRollover,
                    Value = dto.LogRolloverDays.HasValue ? dto.LogRolloverDays.Value.ValueToString() : null
                };

                UnitOfWork.Transactional(inTransaction =>
                {
                    _repoTammMobileSetting.Update(assignedLicensesTotalNumberSetting);
                    _repoTammMobileSetting.Update(numberOfTokenLicenseValidityDaysSetting);
                    _repoTammMobileSetting.Update(webServerUrlSetting);
                    _repoTammMobileSetting.Update(licenseAssignmentModeSetting);
                    _repoTammMobileSetting.Update(numberOfExpiredLicenseTolleranceDaysSetting);
                    _repoTammMobileSetting.Update(meterProgrammerId);
                    _repoTammMobileSetting.Update(tresholdMwfDataReading);
                    _repoTammMobileSetting.Update(logRolloverDays);

                    if (swMooduleActivationInfoItems.Count() > 0)
                        UnitOfWork.Framework.UpdateForDataSet(swMooduleActivationInfoItems);
                });

                var updatedDto = Load(companyId, webApiInterface);

                return updatedDto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<string> BuildWfmIdForApi(string companyProfileId, string companyId)
        {
            try
            {
                if (companyProfileId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyProfileId);

                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                string wfmId = _repoTammMobileSetting.BuildWfmId(companyProfileId, companyId);

                return new TrnDataOutcome<string>(wfmId, 1, 0, true, TrnDataOutcomeStatus.Success);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}