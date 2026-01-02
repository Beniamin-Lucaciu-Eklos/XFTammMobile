using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HandHeld;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.HandHelds;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Settings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.TammMobile.HandHelds;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.TammMobile.Settings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.RegisteredMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.HandHelds;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.Log;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.Settings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.WorkOrders;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1
{
    public class TammMobileServices : ITammMobileServices
    {
        private Lazy<ITammMobileLicenseV1Service> _svcTammMobileLicenseV1;

        private Lazy<ITammMobileSettingV1Service> _svcTammMobileSettingV1;

        private Lazy<IDeviceSecurityKeysV1Service> _svcDeviceSecurityKeysV1;

        private Lazy<ITammMobileHandHeldV1Service> _svcTammMobileHandHeldV1;

        private Lazy<ITammMobileLogV1Service> _svcTammMobileLogV1;

        private Lazy<ITammMobileWorkOrderV1Service> _svcTammMobileWorkOrderV1;

        public ITammMobileLicenseV1Service License => _svcTammMobileLicenseV1.Value;

        public ITammMobileSettingV1Service Setting => _svcTammMobileSettingV1.Value;

        public IDeviceSecurityKeysV1Service DeviceSecurityKeys => _svcDeviceSecurityKeysV1.Value;

        public ITammMobileHandHeldV1Service HandHeld => _svcTammMobileHandHeldV1.Value;

        public ITammMobileLogV1Service Log => _svcTammMobileLogV1.Value;

        public ITammMobileWorkOrderV1Service WorkOrder => _svcTammMobileWorkOrderV1.Value;

        public void Use(Lazy<IMdmUnitOfWork> dependency)
        {
            var repoTammMobileLicense = new Lazy<ITammMobileLicenseV1Repository>(() => new TammMobileLicenseV1DbRepository());
            var repoTammMobileSettings = new Lazy<ITammMobileSettingV1Repository>(() => new TammMobileSettingV1DbRepository());
            var repoCompany = new Lazy<ICompanyV1Repository>(() => new CompanyV1DbRepository());
            var repoCompanyProfile = new Lazy<ICompanyProfileV1Repository>(() => new CompanyProfileV1DbRepository());
            var repoSwSeSetting = new Lazy<ISwSettingV1Repository>(() => new SwSettingV1DbRepository());
            var registeredMeterRepository = new Lazy<IRegisteredMeterV1Repository>(() => new RegisteredMeterV1DbRepository());
            var repoEnelTwoBeatSecurity = new Lazy<IEnelTwoBeatSecurityMaterialV1Repository>(() => new EnelTwoBeatV1SecurityMaterialRepository());
            var repoCompanySettings = new Lazy<ICompanySettingV1Repository>(() => new CompanySettingV1DbRepository());
            var repoPlugin = new Lazy<IHesPluginV1Repository>(() => new HesPluginV1DbRepository());
            var repoSwModuleActivationInfo = new Lazy<ISwModuleActivationInfoV1Repository>(() => new SwModuleActivationInfoV1DbRepository());
            var repoTammMobileHandHeld = new Lazy<ITammMobileHandHeldV1Repository>(() => new TammMobileHandHeldV1DbRepository());
            var repoTammMobileLog = new Lazy<ITammMobileLogV1Repository>(() => new TammMobileLogV1DbRepository());
            var repoTammMobileWorkOrder = new Lazy<ITammMobileWorkOrderV1Repository>(() => new TammMobileWorkOrderV1Repository());

            _svcTammMobileLicenseV1 = new Lazy<ITammMobileLicenseV1Service>(() =>
            {
                var service = new TammMobileLicenseV1Service(repoTammMobileLicense.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });

            _svcTammMobileSettingV1 = new Lazy<ITammMobileSettingV1Service>(() =>
            {
                var service = new TammMobileSettingV1Service(repoTammMobileSettings.Value, repoCompany.Value, repoCompanyProfile.Value, repoSwSeSetting.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });

            _svcDeviceSecurityKeysV1 = new Lazy<IDeviceSecurityKeysV1Service>(() =>
            {
                var service = new DeviceSecurityKeysV1Service
                (
                    registeredMeterRepository.Value,
                    repoEnelTwoBeatSecurity.Value,
                    repoCompanySettings.Value,
                    repoPlugin.Value,
                    dependency.Value.Context.Application.Services.GetRequiredService<IDeviceSecurityKeysRepositoryFactory>(),
                    dependency.Value.Context.Application.Services.GetRequiredService<IDeviceSecurityTokenRepositoryFactory>()
                )
                { UnitOfWork = dependency.Value };
                return service;
            });

            _svcTammMobileHandHeldV1 = new Lazy<ITammMobileHandHeldV1Service>(() =>
            {
                var service = new TammMobileHandHeldV1Service(repoTammMobileHandHeld.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });

            _svcTammMobileLogV1 = new Lazy<ITammMobileLogV1Service>(() =>
            {
                var service = new TammMobileLogV1Service(repoTammMobileLog.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });

            _svcTammMobileWorkOrderV1 = new Lazy<ITammMobileWorkOrderV1Service>(() =>
            {
                var service = new TammMobileWorkOrderV1Service(repoTammMobileWorkOrder.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });
        }

        public void Use(IMdmUnitOfWork dependency)
        {
            Use(dependency.AsLazy());
        }

        public uint GetAssignedLicensesTotalNumber(string wfmId)
        {
            var assignedLicensesTotalNumber = _svcTammMobileSettingV1.Value.GetAssignedLicensesTotalNumber(wfmId);
            return assignedLicensesTotalNumber;
        }

        public TammMobileLicenseAssignmentMode GetLicenseAssignmentMode(string wfmId)
        {
            var mode = _svcTammMobileSettingV1.Value.GetLicenseAssignmentMode(wfmId);
            return mode;
        }

        public List<TammMobileLicenseExtendedV1> SearchLicenses(TammMobileLicenseV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammMobileLicenseExtendedV1> licenseItems = _svcTammMobileLicenseV1.Value.Search(filters, settings);
            return licenseItems;
        }

        public TammMobileSettingsV1 LoadForWfm(string wfmId)
        {
            var settings = _svcTammMobileSettingV1.Value.LoadForWfm(wfmId);
            return settings;
        }

        public uint GetNumberOfTokenLicenseValidityDays(string wfmId)
        {
            var numberOfTokenLicenseValidityDays = _svcTammMobileSettingV1.Value.GetNumberOfTokenLicenseValidityDays(wfmId);
            return numberOfTokenLicenseValidityDays;
        }

        public SecurityKeyV1 BuildEnelTwoBeatToken(uint? numberOfValidityDays)
        {
            var deviceSecurityKey = _svcDeviceSecurityKeysV1.Value.BuildEnelTwoBeatToken(numberOfValidityDays);
            return deviceSecurityKey;
        }

        public TammMobileHandHeldV1 UpdateHandHeldInfo(ITammMobileHandHeldRequestV1 request)
        {
            var handHeld = _svcTammMobileHandHeldV1.Value.UpdateHandHeldInfoByRequest(request);
            return handHeld;
        }

        public TammMobileHandHeldV1 CreateHandHeldInfo(TammMobileLicenseRequestV1 licenseRequest)
        {
            var handHeld = _svcTammMobileHandHeldV1.Value.CreateHandHeldInfoByRequest(licenseRequest);
            return handHeld;
        }

        public TammMobileLogV1 CreateLog(TammMobileLicenseLogRawDataV1 dto)
        {
            var log = _svcTammMobileLogV1.Value.Create(dto);
            return log;
        }

        public TammMobileLogV1 CreateLog(TammMobileDeviceSecurityKeysLogRawDataV1 dto)
        {
            var log = _svcTammMobileLogV1.Value.Create(dto);
            return log;
        }
    }
}
