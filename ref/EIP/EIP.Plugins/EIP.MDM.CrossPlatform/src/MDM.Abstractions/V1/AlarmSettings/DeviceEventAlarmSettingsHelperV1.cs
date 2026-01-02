using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    // It holds the event alarms configuration for all configured companies
    public class DeviceEventAlarmSettingsHelperV1
    {
        //TODO[ALLARMI]: rivedere tutti i metodi per gestire anche gli altri servizi

        // public get to allow JSON serialization
        public Dictionary<string, DeviceEventAlarmElectricSettingsV1> SettingsForElectricityService { get; private set; }

        private Func<List<CompanyV1>> _getAllCompanies;
        private Func<string, IAlarmSettingsV1Service, DeviceEventAlarmElectricSettingsV1> _getCompanySettingsForElectricityService;
        private Func<string, string> _getInternalId;

        public DeviceEventAlarmSettingsHelperV1(Func<List<CompanyV1>> getAllCompanies, Func<string, IAlarmSettingsV1Service, DeviceEventAlarmElectricSettingsV1> getCompanySettingsForElectricityService, Func<string, string> getInternalId, Dictionary<string, DeviceEventAlarmElectricSettingsV1> settingsForElectricity = null)
        {
            SettingsForElectricityService = settingsForElectricity;
            _getAllCompanies = getAllCompanies;
            _getCompanySettingsForElectricityService = getCompanySettingsForElectricityService;
            _getInternalId = getInternalId;
        }

        public string SerializeSettingsForService(MdmServiceKind serviceKind, ITrnContext context)
        {
            string result = null;

            switch (serviceKind)
            {
                case MdmServiceKind.Electric:
                    if (SettingsForElectricityService != null)
                        result = SettingsForElectricityService.TrySerializeAsJson(context);
                    break;
                default:
                    break;
            }

            return result;
        }

        public void LoadIfNecessary(IAlarmSettingsV1Service settingService, bool forceLoad = false)
        {
            //TODO[ALLARMI]: check null sui setting degli altri servizi
            if (SettingsForElectricityService == null || forceLoad)
            {
                SettingsForElectricityService = new Dictionary<string, DeviceEventAlarmElectricSettingsV1>();

                var companies = _getAllCompanies();

                foreach (var company in companies)
                {
                    var electricSettings = _getCompanySettingsForElectricityService(company.Id, settingService);
                    var idn = _getInternalId(company.Id);
                    SettingsForElectricityService.Add(idn, electricSettings);
                }
            }
        }

        public bool ExistsEnabledRuleForService(MdmServiceKind service)
        {
            bool result = false;

            switch (service)
            {
                case MdmServiceKind.Electric:
                    if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
                    {
                        foreach (var idn in SettingsForElectricityService.Keys)
                        {
                            result = ExistsEnabledRule(SettingsForElectricityService[idn]?.Settings);
                            if (result)
                                break;
                        }
                    }
                    break;
                default:
                    break;
            }

            return result;
        }

        public bool ExistsEnabledRuleForAlarm(MdmServiceKind service, string companyId, int alarmValue)
        {
            bool result = false;

            MdmDeviceEvent eventToCheck = (MdmDeviceEvent)alarmValue;
            var idn = _getInternalId(companyId);

            switch (service)
            {
                case MdmServiceKind.Electric:
                    if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0 && SettingsForElectricityService.ContainsKey(idn))
                    {
                        result = ExistsEnabledRule(SettingsForElectricityService[idn]?.Settings, eventToCheck);
                    }
                    break;
                default:
                    break;
            }

            return result;
        }

        public uint GetDaysOfToleranceAfterInstallation(string companyId, MdmServiceKind service)
        {
            uint result = 0;
            var idn = _getInternalId(companyId);

            switch (service)
            {
                case MdmServiceKind.Electric:
                    if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0 && SettingsForElectricityService.ContainsKey(idn) && SettingsForElectricityService[idn] != null)
                    {
                        if (SettingsForElectricityService[idn].DaysOfToleranceAfterInstallation.HasValue)
                            result = SettingsForElectricityService[idn].DaysOfToleranceAfterInstallation.Value;
                    }
                    break;
                default:
                    break;
            }

            return result;
        }

        private bool ExistsEnabledRule(List<DeviceEventAlarmSettingsV1> settings)
        {
            bool result = false;

            if (!settings.IsNullOrEmpty())
            {
                foreach (var alarmSetting in settings)
                {
                    if (alarmSetting.IsEnabled)
                    {
                        result = true;
                        break;
                    }
                }
            }

            return result;
        }

        private bool ExistsEnabledRule(List<DeviceEventAlarmSettingsV1> companySettings, MdmDeviceEvent eventToCheck)
        {
            bool result = false;

            if (companySettings != null)
            {
                foreach (var setting in companySettings)
                {
                    result = setting.IsEnabled && setting.Events != null && setting.Events.Contains(eventToCheck);
                    if (result)
                        break;
                }
            }

            return result;
        }

        public DeviceEventAlarmCategoryAndSeverityInfo GetCategoryAndSeverity(string companyId, MdmServiceKind service, int alarmValueToCheck)
        {
            MdmAlarmCategory? category = null;
            MdmAlarmSeverity? severity = null;

            MdmDeviceEvent eventToCheck = (MdmDeviceEvent)alarmValueToCheck;
            var idn = _getInternalId(companyId);

            switch (service)
            {
                case MdmServiceKind.Electric:
                    if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0 && SettingsForElectricityService.ContainsKey(idn) && SettingsForElectricityService[idn] != null)
                    {
                        var settings = SettingsForElectricityService[idn].Settings;
                        if (!settings.IsNullOrEmpty()) {
                            foreach (var setting in settings) {
                                if (setting.Events != null && setting.Events.Contains(eventToCheck))
                                {
                                    category = setting.Category;
                                    severity = setting.Severity;
                                    break;
                                }
                            }
                        }
                    }
                    break;
                default:
                    break;
            }

            if (!category.HasValue)
                category = MdmAlarmCategory.Others;

            if (!severity.HasValue)
                severity = MdmAlarmSeverity.Low;

            var result = new DeviceEventAlarmCategoryAndSeverityInfo()
            {
                Category = category.Value,
                Severity = severity.Value
            };
            return result;
        }

        public Dictionary<string, List<MdmServiceKind>> GetEnabledAutoresolutionServicesByIdn()
        {
            var result = new Dictionary<string, List<MdmServiceKind>>();

            if (SettingsForElectricityService.IsNullOrEmpty())
                return result;

            foreach (string idn in SettingsForElectricityService.Keys)
            {
                if (SettingsForElectricityService[idn].AutoResolutionInCaseOfDeviceRemoval)
                    result.Add(idn, new List<MdmServiceKind>() { MdmServiceKind.Electric });
            }

            return result;
        }
    }
}
