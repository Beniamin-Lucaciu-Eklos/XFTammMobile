using crypto;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    // It holds the device alarms configuration for all configured companies
    public class DeviceAlarmSettingsHelperV1
    {
        //TODO[ALLARMI]: rivedere tutti i metodi per gestire anche gli altri servizi

        // public get to allow JSON serialization
        public Dictionary<string, DeviceAlarmElectricSettingsV1> SettingsForElectricityService { get; private set; }

        private Func<List<CompanyV1>> _getAllCompanies;
        private Func<string, IAlarmSettingsV1Service, DeviceAlarmElectricSettingsV1> _getDeviceSettingsForElectricityServiceFromCompanyId;
        private Func<string, string> _getInternalId;

        public DeviceAlarmSettingsHelperV1(Func<List<CompanyV1>> getAllCompanies, Func<string, IAlarmSettingsV1Service, DeviceAlarmElectricSettingsV1> getDeviceSettingsForElectricityServiceFromCompanyId, Func<string, string> getInternalId)
        {
            SettingsForElectricityService = null;
            _getAllCompanies = getAllCompanies;
            _getDeviceSettingsForElectricityServiceFromCompanyId = getDeviceSettingsForElectricityServiceFromCompanyId;
            _getInternalId = getInternalId;
        }

        public List<MdmServiceKind> GetAllAlarmManagedServices()
        {
            var result = new List<MdmServiceKind>()
            {
                MdmServiceKind.Electric
            };

            return result;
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
                SettingsForElectricityService = new Dictionary<string, DeviceAlarmElectricSettingsV1>();

                var companies = _getAllCompanies();

                foreach (var company in companies)
                {
                    var settingsForElectricity = _getDeviceSettingsForElectricityServiceFromCompanyId(company.Id, settingService);
                    var idn = _getInternalId(company.Id);
                    SettingsForElectricityService.Add(idn, settingsForElectricity);
                }
            }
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

        public MdmAlarmSeverity GetNeverCommunicatingSeverity(string idn, MdmServiceKind serviceKind)
        {
            MdmAlarmSeverity result = MdmAlarmSeverity.Low;

            switch (serviceKind)
            {
                case MdmServiceKind.Electric:
                    if (SettingsForElectricityService.IsNullOrEmpty() || idn.IsNullOrEmpty())
                        return result;

                    if (SettingsForElectricityService.ContainsKey(idn))
                    {
                        if (SettingsForElectricityService[idn].Communications?.DeviceNeverCommunicating?.IsEnabled ?? false)
                        {
                            result = SettingsForElectricityService[idn].Communications?.DeviceNeverCommunicating?.Severity ?? MdmAlarmSeverity.Low;
                        }
                    }
                    break;
                default:
                    break;
            }

            return result;
        }

        public Dictionary<string, Dictionary<MdmServiceKind, uint>> GetDaysOfNeverCommunicatingToleranceForEnabledIDNs()
        {
            var result = new Dictionary<string, Dictionary<MdmServiceKind, uint>>();

            if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
            {
                foreach (var idn in SettingsForElectricityService.Keys)
                {
                    var commSettings = SettingsForElectricityService[idn]?.Communications;
                    var isEnabled = commSettings?.DeviceNeverCommunicating?.IsEnabled ?? false;
                    if (isEnabled)
                    {
                        uint threshold = commSettings.DaysOfToleranceAfterInstallation ?? 0;
                        if (!result.ContainsKey(idn))
                            result.Add(idn, new Dictionary<MdmServiceKind, uint>());
                        result[idn].Add(MdmServiceKind.Electric, threshold);
                    }
                }
            }

            return result;
        }

        public Dictionary<string, uint> GetDaysOfToleranceForCommunicationStabilityEnabledIdns()
        {
            var result = new Dictionary<string, uint>();

            if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
            {
                foreach (var idn in SettingsForElectricityService.Keys)
                {
                    var commSettings = SettingsForElectricityService[idn]?.Communications;
                    var isEnabled = commSettings?.DeviceCommunicationsStability?.IsEnabled ?? false;
                    if (isEnabled)
                    {
                        uint threshold = commSettings.DaysOfToleranceAfterInstallation ?? 0;
                        if (!result.ContainsKey(idn))
                            result.Add(idn, threshold);
                    }
                }
            }

            return result;
        }

        public Dictionary<string, List<MdmServiceKind>> GetServicesWithEnabledCommunicationAlarmSettingByIdn()
        {
            var result = new Dictionary<string, List<MdmServiceKind>>();

            if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
            {
                foreach (var idn in SettingsForElectricityService.Keys)
                {
                    var commSettings = SettingsForElectricityService[idn]?.Communications;
                    var isAnyAlarmEnabled =
                        (commSettings?.DeviceNeverCommunicating?.IsEnabled ?? false) ||
                        (commSettings?.DeviceCommunicationsStability?.IsEnabled ?? false) ||
                        (commSettings?.FailedDeviceCommunications?.IsEnabled ?? false) ||
                        (commSettings?.MissingDeviceCommunications?.IsEnabled ?? false);

                    if (isAnyAlarmEnabled)
                    {
                        if (!result.ContainsKey(idn))
                            result.Add(idn, new List<MdmServiceKind>());
                        result[idn].Add(MdmServiceKind.Electric);
                    }
                }
            }

            return result;
        }

        public Dictionary<string, List<MdmServiceKind>> GetServicesWithEnabledDeviceDataAlarmSettingByIdn()
        {
            var result = new Dictionary<string, List<MdmServiceKind>>();

            if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
            {
                foreach (var idn in SettingsForElectricityService.Keys)
                {
                    var clockSettings = SettingsForElectricityService[idn]?.Clock;
                    var isAnyAlarmEnabled =
                        (clockSettings?.Misalignment?.IsEnabled ?? false);

                    if (isAnyAlarmEnabled)
                    {
                        if (!result.ContainsKey(idn))
                            result.Add(idn, new List<MdmServiceKind>());
                        result[idn].Add(MdmServiceKind.Electric);
                    }
                }
            }

            return result;
        }

        public List<string> GetAllConfiguredDataCodes()
        {
            var result = new List<string>();

            if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
            {
                foreach (var idn in SettingsForElectricityService.Keys)
                {
                    var clockMisalignmentEnabled = 
                        SettingsForElectricityService[idn]?.Clock?.Misalignment?.IsEnabled ?? false;
                    if (clockMisalignmentEnabled)
                    {
                        if (!result.Contains(MdmDeviceDataCode.ClockMisalignment))
                            result.Add(MdmDeviceDataCode.ClockMisalignment);
                    }
                }
            }

            return result;
        }

        public Dictionary<MdmServiceKind, List<string>> GetClockMisalignmentEnabledIdnByService()
        {
            var result = new Dictionary<MdmServiceKind, List<string>>();

            if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
            {
                foreach (var idn in SettingsForElectricityService.Keys)
                {
                    var clockSettings = SettingsForElectricityService[idn]?.Clock;
                    if (clockSettings?.Misalignment?.IsEnabled ?? false)
                    {
                        if (!result.ContainsKey(MdmServiceKind.Electric))
                            result.Add(MdmServiceKind.Electric, new List<string>());

                        if (!result[MdmServiceKind.Electric].Contains(idn))
                            result[MdmServiceKind.Electric].Add(idn);
                    }
                }
            }

            return result;
        }

        public MdmAlarmSeverity GetClockMisalignmentSeverity(string companyId, MdmServiceKind serviceKind)
        {
            MdmAlarmSeverity severity = MdmAlarmSeverity.Low;
            var idn = _getInternalId(companyId);

            switch (serviceKind)
            {
                case MdmServiceKind.Electric:
                    if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
                    {
                        if (SettingsForElectricityService.ContainsKey(idn))
                        {
                            var clockSettings = SettingsForElectricityService[idn]?.Clock;
                            if (clockSettings?.Misalignment?.IsEnabled ?? false)
                            {
                                severity = clockSettings.Misalignment.Severity ?? MdmAlarmSeverity.Low;
                            }
                        }
                    }
                    break;
                default:
                    break;
            }

            return severity;
        }

        public uint? GetClockMisalignmentThreshold(string companyId, MdmServiceKind serviceKind)
        {
            uint? threshold = null;
            var idn = _getInternalId(companyId);

            switch (serviceKind)
            {
                case MdmServiceKind.Electric:
                    if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
                    {
                        if (SettingsForElectricityService.ContainsKey(idn))
                        {
                            var clockSettings = SettingsForElectricityService[idn]?.Clock;
                            if (clockSettings?.Misalignment?.IsEnabled ?? false)
                            {
                                threshold = clockSettings.Misalignment.SecThreshold;
                            }
                        }
                    }
                    break;
                default:
                    break;
            }

            //TODO[ALLARMI]: use the correct threshold for WATER and GAS services depending on communication technology

            return threshold;
        }

        public Dictionary<MdmServiceKind, List<string>> GetCommunicationStabilityEnabledIdnByService()
        {
            var result = new Dictionary<MdmServiceKind, List<string>>();

            if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
            {
                foreach (var idn in SettingsForElectricityService.Keys)
                {
                    var commSettings = SettingsForElectricityService[idn]?.Communications;
                    if (commSettings?.DeviceCommunicationsStability?.IsEnabled ?? false)
                    {
                        if (!result.ContainsKey(MdmServiceKind.Electric))
                            result.Add(MdmServiceKind.Electric, new List<string>());

                        if (!result[MdmServiceKind.Electric].Contains(idn))
                            result[MdmServiceKind.Electric].Add(idn);
                    }
                }
            }

            return result;
        }

        public Dictionary<string, uint> GetStabilityThresholdDaysByEnabledIdn(MdmServiceKind serviceKind)
        {
            var result = new Dictionary<string, uint>();

            switch (serviceKind)
            {
                case MdmServiceKind.Electric:
                    if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
                    {
                        foreach (var idn in SettingsForElectricityService.Keys)
                        {
                            var commSettings = SettingsForElectricityService[idn]?.Communications;
                            if (commSettings?.DeviceCommunicationsStability?.IsEnabled ?? false)
                            {
                                var thresholdDays = commSettings?.DeviceCommunicationsStability?.DaysThreshold;
                                if (thresholdDays.HasValue && thresholdDays.Value > 0)
                                {
                                    if (!result.ContainsKey(idn))
                                        result.Add(idn, thresholdDays.Value);
                                }
                            }
                        }
                    }
                    break;
                default:
                    break;
            }

            return result;
        }

        public Dictionary<string, uint> GetMissingCommThresholdDaysByEnabledIdn(MdmServiceKind serviceKind)
        {
            var result = new Dictionary<string, uint>();

            switch (serviceKind)
            {
                case MdmServiceKind.Electric:
                    if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
                    {
                        foreach (var idn in SettingsForElectricityService.Keys)
                        {
                            var commSettings = SettingsForElectricityService[idn]?.Communications;
                            if (commSettings?.MissingDeviceCommunications?.IsEnabled ?? false)
                            {
                                var thresholdDays = commSettings?.MissingDeviceCommunications?.CounterThreshold;
                                if (thresholdDays.HasValue && thresholdDays.Value > 0)
                                {
                                    if (!result.ContainsKey(idn))
                                        result.Add(idn, thresholdDays.Value);
                                }
                            }
                        }
                    }
                    break;
                default:
                    break;
            }

            return result;
        }

        public MdmAlarmSeverity GetCommunicationStabilitySeverity(string companyId, MdmServiceKind serviceKind)
        {
            MdmAlarmSeverity severity = MdmAlarmSeverity.Low;
            var idn = _getInternalId(companyId);

            switch (serviceKind)
            {
                case MdmServiceKind.Electric:
                    if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
                    {
                        if (SettingsForElectricityService.ContainsKey(idn))
                        {
                            var commSettings = SettingsForElectricityService[idn]?.Communications;
                            if (commSettings?.DeviceCommunicationsStability?.IsEnabled ?? false)
                            {
                                severity = commSettings.DeviceCommunicationsStability.Severity ?? MdmAlarmSeverity.Low;
                            }
                        }
                    }
                    break;
                default:
                    break;
            }

            return severity;
        }

        public MdmAlarmSeverity GetMissingCommunicationsSeverity(string companyId, MdmServiceKind serviceKind)
        {
            MdmAlarmSeverity severity = MdmAlarmSeverity.Low;
            var idn = _getInternalId(companyId);

            switch (serviceKind)
            {
                case MdmServiceKind.Electric:
                    if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
                    {
                        if (SettingsForElectricityService.ContainsKey(idn))
                        {
                            var commSettings = SettingsForElectricityService[idn]?.Communications;
                            if (commSettings?.MissingDeviceCommunications?.IsEnabled ?? false)
                            {
                                severity = commSettings.MissingDeviceCommunications.Severity ?? MdmAlarmSeverity.Low;
                            }
                        }
                    }
                    break;
                default:
                    break;
            }

            return severity;
        }

        public Dictionary<MdmServiceKind, List<string>> GetMissingCommunicationsEnabledIdnByService()
        {
            var result = new Dictionary<MdmServiceKind, List<string>>();

            if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
            {
                foreach (var idn in SettingsForElectricityService.Keys)
                {
                    var commSettings = SettingsForElectricityService[idn]?.Communications;
                    if (commSettings?.MissingDeviceCommunications?.IsEnabled ?? false)
                    {
                        if (!result.ContainsKey(MdmServiceKind.Electric))
                            result.Add(MdmServiceKind.Electric, new List<string>());

                        if (!result[MdmServiceKind.Electric].Contains(idn))
                            result[MdmServiceKind.Electric].Add(idn);
                    }
                }
            }

            return result;
        }

        public Dictionary<string, uint> GetDaysOfToleranceForMissingCommunicationsEnabledIdns()
        {
            var result = new Dictionary<string, uint>();

            if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
            {
                foreach (var idn in SettingsForElectricityService.Keys)
                {
                    var commSettings = SettingsForElectricityService[idn]?.Communications;
                    var isEnabled = commSettings?.MissingDeviceCommunications?.IsEnabled ?? false;
                    if (isEnabled)
                    {
                        uint threshold = commSettings.DaysOfToleranceAfterInstallation ?? 0;
                        if (!result.ContainsKey(idn))
                            result.Add(idn, threshold);
                    }
                }
            }

            return result;
        }

        public uint GetFailedCommunicationThreshold(string companyId, MdmServiceKind serviceKind)
        {
            uint result = 1;
            var idn = _getInternalId(companyId);

            switch (serviceKind)
            {
                case MdmServiceKind.Electric:
                    if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
                    {
                        if (SettingsForElectricityService.ContainsKey(idn))
                        {
                            var commSettings = SettingsForElectricityService[idn]?.Communications;
                            var isEnabled = commSettings?.FailedDeviceCommunications?.IsEnabled ?? false;
                            if (isEnabled)
                            {
                                result = commSettings.FailedDeviceCommunications.CounterThreshold ?? 1;
                            }
                        }
                    }
                    break;
                default:
                    break;
            }

            return result;
        }

        public MdmAlarmSeverity GetFailedCommunicationSeverity(string companyId, MdmServiceKind serviceKind)
        {
            MdmAlarmSeverity result = MdmAlarmSeverity.Low;
            var idn = _getInternalId(companyId);

            switch (serviceKind)
            {
                case MdmServiceKind.Electric:
                    if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
                    {
                        if (SettingsForElectricityService.ContainsKey(idn))
                        {
                            var commSettings = SettingsForElectricityService[idn]?.Communications;
                            var isEnabled = commSettings?.FailedDeviceCommunications?.IsEnabled ?? false;
                            if (isEnabled)
                            {
                                result = commSettings.FailedDeviceCommunications.Severity ?? MdmAlarmSeverity.Low;
                            }
                        }
                    }
                    break;
                default:
                    break;
            }

            return result;
        }

        public List<MdmServiceKind> GetFailedCommunicationsEnabledServices()
        {
            var result = new List<MdmServiceKind>();

            if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
            {
                foreach (var idn in SettingsForElectricityService.Keys)
                {
                    var commSettings = SettingsForElectricityService[idn]?.Communications;
                    var isEnabled = commSettings?.FailedDeviceCommunications?.IsEnabled ?? false;
                    if (isEnabled && !result.Contains(MdmServiceKind.Electric))
                    {
                        result.Add(MdmServiceKind.Electric);
                    }
                }
            }

            return result;
        }
    }
}
