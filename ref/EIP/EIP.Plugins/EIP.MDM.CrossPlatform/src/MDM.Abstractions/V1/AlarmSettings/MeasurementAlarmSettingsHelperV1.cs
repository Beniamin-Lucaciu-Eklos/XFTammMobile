using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    // It holds the device measurement alarms configuration for all configured companies
    public class MeasurementAlarmSettingsHelperV1
    {
        //TODO[ALLARMI]: rivedere tutti i metodi per gestire anche gli altri servizi

        // public get to allow JSON serialization
        public Dictionary<string, MeasurementAlarmElectricSettingsV1> SettingsForElectricityService { get; private set; }

        private Func<List<CompanyV1>> _getAllCompanies;
        private Func<string, IAlarmSettingsV1Service, MeasurementAlarmElectricSettingsV1> _getMeasurementElectricSettingsFromCompanyId;
        private Func<string, string> _getInternalId;

        public MeasurementAlarmSettingsHelperV1(Func<List<CompanyV1>> getAllCompanies, Func<string, IAlarmSettingsV1Service, MeasurementAlarmElectricSettingsV1> getMeasurementElectricSettingsFromCompanyId, Func<string, string> getInternalId)
        {
            SettingsForElectricityService = null;
            _getAllCompanies = getAllCompanies;
            _getMeasurementElectricSettingsFromCompanyId = getMeasurementElectricSettingsFromCompanyId;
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
            if (SettingsForElectricityService == null || forceLoad)
            {
                SettingsForElectricityService = new Dictionary<string, MeasurementAlarmElectricSettingsV1>();

                var companies = _getAllCompanies();

                foreach (var company in companies)
                {
                    var electricSettings = _getMeasurementElectricSettingsFromCompanyId(company.Id, settingService);
                    var idn = _getInternalId(company.Id);
                    SettingsForElectricityService.Add(idn, electricSettings);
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

        public Dictionary<string, List<MdmServiceKind>> GetServicesWithEnabledTotalizerAlarmSettingByIdn()
        {
            var result = new Dictionary<string, List<MdmServiceKind>>();

            if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
            {
                foreach (var idn in SettingsForElectricityService.Keys)
                {
                    var invalidTotalizerSettings = SettingsForElectricityService[idn]?.Consumption?.InvalidTotalizer;
                    var anyInvalidTotalizerSettingsEnabled = 
                        (invalidTotalizerSettings?.ActiveEnergyExport?.IsEnabled ?? false) ||
                        (invalidTotalizerSettings?.ActiveEnergyImport?.IsEnabled ?? false);

                    var daysWithoutConsumptionSettings = SettingsForElectricityService[idn]?.Consumption?.DaysWithoutConsumption;
                    var anyDaysWithoutConsumptionSettingsEnabled =
                        (daysWithoutConsumptionSettings?.MonoPhaseDevice?.IsEnabled ?? false) ||
                        (daysWithoutConsumptionSettings?.SemiDirectDevice?.IsEnabled ?? false) ||
                        (daysWithoutConsumptionSettings?.ThreePhaseDevice?.IsEnabled ?? false) ||
                        (daysWithoutConsumptionSettings?.GmeDevice?.IsEnabled ?? false);

                    var isAnyAlarmEnabled = anyInvalidTotalizerSettingsEnabled || anyDaysWithoutConsumptionSettingsEnabled;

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

        public Dictionary<string, List<MdmServiceKind>> GetServicesWithEnabledLoadProfileAlarmSettingByIdn()
        {
            var result = new Dictionary<string, List<MdmServiceKind>>();

            if (SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
            {
                foreach (var idn in SettingsForElectricityService.Keys)
                {
                    var invalidTraceSettings = SettingsForElectricityService[idn]?.Consumption?.InvalidTrace;
                    var anyInvalidTraceSettingsEnabled =
                        (invalidTraceSettings?.ActiveEnergyExport?.IsEnabled ?? false) ||
                        (invalidTraceSettings?.ActiveEnergyImport?.IsEnabled ?? false);

                    var anomalousTraceSettings = SettingsForElectricityService[idn]?.Consumption?.AnomalousTrace;
                    var anomalousTraceSettingsSettingsEnabled =
                        (anomalousTraceSettings?.ActiveEnergyExport?.IsEnabled ?? false) ||
                        (anomalousTraceSettings?.ActiveEnergyImport?.IsEnabled ?? false);

                    var isAnyAlarmEnabled = anyInvalidTraceSettingsEnabled || anomalousTraceSettingsSettingsEnabled;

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

        public Dictionary<string, Dictionary<MdmReadingMeasureType, InvalidSampleAlarmSettingsV1>> GetEnabledInvalidTotalizerAlarmsByIdn(MdmServiceKind serviceKind)
        {
            var result = new Dictionary<string, Dictionary<MdmReadingMeasureType, InvalidSampleAlarmSettingsV1>>();

            if (serviceKind == MdmServiceKind.Electric && SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
            {
                foreach (var idn in SettingsForElectricityService.Keys)
                {
                    var invalidTotalizerSettings = SettingsForElectricityService[idn]?.Consumption?.InvalidTotalizer;

                    if (invalidTotalizerSettings?.ActiveEnergyExport?.IsEnabled ?? false)
                    {
                        if (!result.ContainsKey(idn))
                            result.Add(idn, new Dictionary<MdmReadingMeasureType, InvalidSampleAlarmSettingsV1>());

                        var measureType = MdmReadingMeasureType.Tot_EnActive_Exc;
                        if (!result[idn].ContainsKey(measureType))
                            result[idn].Add(measureType, invalidTotalizerSettings.ActiveEnergyExport);
                    }

                    if (invalidTotalizerSettings?.ActiveEnergyImport?.IsEnabled ?? false)
                    {
                        if (!result.ContainsKey(idn))
                            result.Add(idn, new Dictionary<MdmReadingMeasureType, InvalidSampleAlarmSettingsV1>());

                        var measureType = MdmReadingMeasureType.Tot_EnActive_Wit;
                        if (!result[idn].ContainsKey(measureType))
                            result[idn].Add(measureType, invalidTotalizerSettings.ActiveEnergyImport);
                    }
                }
            }

            return result;
        }

        public Dictionary<string, Dictionary<AlarmSizeClassKind, DaysWithoutConsumptionAlarmSettingsV1>> GetEnabledDaysWithoutConsumptionAlarmsByIdn(MdmServiceKind serviceKind)
        {
            var result = new Dictionary<string, Dictionary<AlarmSizeClassKind, DaysWithoutConsumptionAlarmSettingsV1>>();

            if (serviceKind == MdmServiceKind.Electric && SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
            {
                foreach (var idn in SettingsForElectricityService.Keys)
                {
                    var daysWithoutConsumptionSettings = SettingsForElectricityService[idn]?.Consumption?.DaysWithoutConsumption;

                    if (daysWithoutConsumptionSettings?.MonoPhaseDevice?.IsEnabled ?? false)
                    {
                        if (!result.ContainsKey(idn))
                            result.Add(idn, new Dictionary<AlarmSizeClassKind, DaysWithoutConsumptionAlarmSettingsV1>());

                        var classSize = AlarmSizeClassKind.SinglePhase;
                        if (!result[idn].ContainsKey(classSize))
                            result[idn].Add(classSize, daysWithoutConsumptionSettings.MonoPhaseDevice);
                    }

                    if (daysWithoutConsumptionSettings?.ThreePhaseDevice?.IsEnabled ?? false)
                    {
                        if (!result.ContainsKey(idn))
                            result.Add(idn, new Dictionary<AlarmSizeClassKind, DaysWithoutConsumptionAlarmSettingsV1>());

                        var classSize = AlarmSizeClassKind.ThreePhase;
                        if (!result[idn].ContainsKey(classSize))
                            result[idn].Add(classSize, daysWithoutConsumptionSettings.ThreePhaseDevice);
                    }

                    if (daysWithoutConsumptionSettings?.SemiDirectDevice?.IsEnabled ?? false)
                    {
                        if (!result.ContainsKey(idn))
                            result.Add(idn, new Dictionary<AlarmSizeClassKind, DaysWithoutConsumptionAlarmSettingsV1>());

                        var classSize = AlarmSizeClassKind.ThreePhaseSemiDirect;
                        if (!result[idn].ContainsKey(classSize))
                            result[idn].Add(classSize, daysWithoutConsumptionSettings.SemiDirectDevice);
                    }

                    if (daysWithoutConsumptionSettings?.GmeDevice?.IsEnabled ?? false)
                    {
                        if (!result.ContainsKey(idn))
                            result.Add(idn, new Dictionary<AlarmSizeClassKind, DaysWithoutConsumptionAlarmSettingsV1>());

                        var classSize = AlarmSizeClassKind.Gme;
                        if (!result[idn].ContainsKey(classSize))
                            result[idn].Add(classSize, daysWithoutConsumptionSettings.GmeDevice);
                    }
                }
            }

            return result;
        }

        public Dictionary<string, Dictionary<MdmQuarterHourLoadProfileMeasureType, AnomalousSampleAlarmSettingsV1>> GetEnabledAnomalousTraceAlarmsByIdn(MdmServiceKind serviceKind)
        {
            var result = new Dictionary<string, Dictionary<MdmQuarterHourLoadProfileMeasureType, AnomalousSampleAlarmSettingsV1>>();

            if (serviceKind == MdmServiceKind.Electric && SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
            {
                foreach (var idn in SettingsForElectricityService.Keys)
                {
                    var anomalousTraceSettings = SettingsForElectricityService[idn]?.Consumption?.AnomalousTrace;

                    if (anomalousTraceSettings?.ActiveEnergyExport?.IsEnabled ?? false)
                    {
                        if (!result.ContainsKey(idn))
                            result.Add(idn, new Dictionary<MdmQuarterHourLoadProfileMeasureType, AnomalousSampleAlarmSettingsV1>());

                        var measureType = MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export;
                        if (!result[idn].ContainsKey(measureType))
                            result[idn].Add(measureType, anomalousTraceSettings.ActiveEnergyExport);
                    }

                    if (anomalousTraceSettings?.ActiveEnergyImport?.IsEnabled ?? false)
                    {
                        if (!result.ContainsKey(idn))
                            result.Add(idn, new Dictionary<MdmQuarterHourLoadProfileMeasureType, AnomalousSampleAlarmSettingsV1>());

                        var measureType = MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import;
                        if (!result[idn].ContainsKey(measureType))
                            result[idn].Add(measureType, anomalousTraceSettings.ActiveEnergyImport);
                    }
                }
            }

            return result;
        }

        public Dictionary<string, Dictionary<MdmQuarterHourLoadProfileMeasureType, InvalidSampleAlarmSettingsV1>> GetEnabledInvalidTraceAlarmsByIdn(MdmServiceKind serviceKind)
        {
            var result = new Dictionary<string, Dictionary<MdmQuarterHourLoadProfileMeasureType, InvalidSampleAlarmSettingsV1>>();

            if (serviceKind == MdmServiceKind.Electric && SettingsForElectricityService != null && SettingsForElectricityService.Count > 0)
            {
                foreach (var idn in SettingsForElectricityService.Keys)
                {
                    var invalidTraceSettings = SettingsForElectricityService[idn]?.Consumption?.InvalidTrace;

                    if (invalidTraceSettings?.ActiveEnergyExport?.IsEnabled ?? false)
                    {
                        if (!result.ContainsKey(idn))
                            result.Add(idn, new Dictionary<MdmQuarterHourLoadProfileMeasureType, InvalidSampleAlarmSettingsV1>());

                        var measureType = MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export;
                        if (!result[idn].ContainsKey(measureType))
                            result[idn].Add(measureType, invalidTraceSettings.ActiveEnergyExport);
                    }

                    if (invalidTraceSettings?.ActiveEnergyImport?.IsEnabled ?? false)
                    {
                        if (!result.ContainsKey(idn))
                            result.Add(idn, new Dictionary<MdmQuarterHourLoadProfileMeasureType, InvalidSampleAlarmSettingsV1>());

                        var measureType = MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import;
                        if (!result[idn].ContainsKey(measureType))
                            result[idn].Add(measureType, invalidTraceSettings.ActiveEnergyImport);
                    }
                }
            }

            return result;
        }
    }
}
