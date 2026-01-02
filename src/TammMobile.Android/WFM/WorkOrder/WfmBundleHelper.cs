using Android.OS;
using System;
using System.Text;
using TammMobile.Core.App;
using TammMobile.Core.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HandHeld;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;

namespace TammMobile.Droid.WFM.WorkOrder
{
    public static class WfmBundleHelper
    {
        public static AppToAppIncomingData ExtractIncomingAppToAppData(this Bundle bundle)
        {
            var incoming = new AppToAppIncomingData(WorkForceActivityOrigin.AppToApp);

            if (bundle is null)
                return null;

            Bundle bundleExecutionSettings = bundle.GetBundle("EXECUTION_SETTINGS");

            if (bundleExecutionSettings is not null)
            {
                incoming.SkipActivityOutcomeConfirmationFromUser = bundleExecutionSettings.GetBoolean("SKIP_ACTIVITY_OUTCOME_CONFIRMATION_FROM_USER", false);
                incoming.EnableDeviceSecurityKeysDownload = bundleExecutionSettings.GetBoolean("ENABLE_DEVICE_SECURITY_KEYS_DOWNLOAD", false);
            }

            Bundle bundleSecurity = bundle.GetBundle("SECURITY");
            if (bundleSecurity is not null)
            {
                incoming.WFMCode = bundleSecurity.GetString("WFM_CODE")?.Trim();
                incoming.UserName = bundleSecurity.GetString("USERNAME")?.Trim();
                incoming.Password = bundleSecurity.GetString("PASSWORD")?.Trim();
                incoming.ExternalCompanyId = bundleSecurity.GetString("EXTERNAL_COMPANY_CODE")?.Trim();
            }

            Bundle bundleWorkOrder = bundle.GetBundle("WORK_ORDER");
            if (bundleWorkOrder is not null)
            {
                incoming.RawContent = bundleWorkOrder.GetByteArray("RAW_CONTENT");
                incoming.ActivityCode = bundleWorkOrder.GetString("ACTIVITY_CODE");
                incoming.ExternalId = bundleWorkOrder.GetString("EXTERNAL_ID");
                if (incoming.RawContent is not null)
                {
                    string jsonWorkOrder = Encoding.UTF8.GetString(incoming.RawContent);
                    incoming.WorkOrder = jsonWorkOrder.TryDeserializeJson<TammMobileWorkOrderV1>(TrnJsonSettings.Default);
                }
            }

            Bundle bundleDevice = bundle.GetBundle("DEVICE");
            if (bundleDevice is not null)
            {
                incoming.SerialNumber = bundleDevice.GetString("SERIAL_NUMBER");
                incoming.HesProtocolCode = bundleDevice.GetString("HES_PROTOCOL_CODE");
            }

            Bundle bundleRemovedDevice = bundle.GetBundle("REMOVED_DEVICE");
            if (bundleRemovedDevice is not null)
            {
                incoming.RemovedDeviceInfo.SerialNumber = bundleRemovedDevice.GetString("SERIAL_NUMBER");

                Bundle bundleRemovalReadings = bundleRemovedDevice.GetBundle("REMOVAL_READINGS");
                if (bundleRemovalReadings is not null)
                    incoming.RemovedDeviceInfo.CurrentReadings = ExtractDeviceCurrentReadings(bundleRemovalReadings);

                Bundle bundleLastBillingReadings = bundleRemovedDevice.GetBundle("LAST_BILLING_READINGS");
                if (bundleLastBillingReadings is not null)
                    incoming.RemovedDeviceInfo.LastBillingReadings = ExtractDeviceBillingReadings(bundleLastBillingReadings);
            }

            Bundle bundleProgrammingParameters = bundle.GetBundle("PROGRAMMING_PARAMETERS");

            if (bundleProgrammingParameters is not null)
            {
                Func<string, uint?> getUIntParameterIfNeeded = parameter =>
                {
                    return bundleProgrammingParameters.ContainsKey(parameter) ? (uint?)bundleProgrammingParameters.GetInt(parameter) : null;
                };

                incoming.AllowancePower = getUIntParameterIfNeeded("ALLOWANCE_POWER");

                incoming.EngagedPowerT1 = getUIntParameterIfNeeded("ENGAGED_POWER_T1");
                incoming.EngagedPowerT2 = getUIntParameterIfNeeded("ENGAGED_POWER_T2");
                incoming.EngagedPowerT3 = getUIntParameterIfNeeded("ENGAGED_POWER_T3");
                incoming.EngagedPowerT4 = getUIntParameterIfNeeded("ENGAGED_POWER_T4");
                incoming.EngagedPowerT5 = getUIntParameterIfNeeded("ENGAGED_POWER_T5");
                incoming.EngagedPowerT6 = getUIntParameterIfNeeded("ENGAGED_POWER_T6");

                incoming.AvailablePowerT1 = getUIntParameterIfNeeded("AVAILABLE_POWER_T1");
                incoming.AvailablePowerT2 = getUIntParameterIfNeeded("AVAILABLE_POWER_T2");
                incoming.AvailablePowerT3 = getUIntParameterIfNeeded("AVAILABLE_POWER_T3");
                incoming.AvailablePowerT4 = getUIntParameterIfNeeded("AVAILABLE_POWER_T4");
                incoming.AvailablePowerT5 = getUIntParameterIfNeeded("AVAILABLE_POWER_T5");
                incoming.AvailablePowerT6 = getUIntParameterIfNeeded("AVAILABLE_POWER_T6");

                incoming.SupplyPointCode = bundleProgrammingParameters.GetString("SUPPLY_POINT_CODE");

                incoming.PrimaryElementRatioTransformer = getUIntParameterIfNeeded("PRIMARY_ELEMENT_RATIO_TRANSFORMER");
                incoming.SecondaryElementRatioTransformer = getUIntParameterIfNeeded("SECONDARY_ELEMENT_RATIO_TRANSFORMER");
            }

            return incoming;
        }

        public static Bundle BuildAppToAppOutputBundle(this AppToAppOutcomingData outcoming)
        {
            Bundle bundleOutcome = new Bundle();

            bundleOutcome.PutString("WORK_ORDER_ID", outcoming.WorkOrderId);
            bundleOutcome.PutString("WORK_ORDER_EXTERNAL_ID", outcoming.WorkOrderExternalId);

            if (outcoming.Result == AppToAppExecutionResult.Executed && outcoming.Activities?.Count > 0)
            {
                var rawContent = AppToAppOutcomingData.GetRawContent(outcoming.Activities, TrnJsonSettings.Default);
                bundleOutcome.PutByteArray("RAW_CONTENT", rawContent);

                Bundle bundleActivities = new Bundle();

                foreach (var activity in outcoming.Activities)
                {
                    Bundle bundleActivity = new Bundle();

                    bundleActivity.PutInt("RESULT", activity.Result);
                    if (activity.ExecutionTimestamp.HasValue)
                        bundleActivity.PutString("EXECUTION_TIMESTAMP", activity.ExecutionTimestamp.TryPackDateTimeyyyyMMddHHmmss());

                    bundleActivity.PutBundle("DEVICE", BuildDeviceBundle(activity.DeviceData));

                    bundleActivity.PutBundle("DEVICE_PARAMETERS", BuildDeviceParametersBundle(activity.ProgrammingParameters));

                    if (activity.DeviceData?.Data?.CurrentReadings is not null)
                        bundleActivity.PutBundle("READINGS", BuildCurrentReadingsBundle(activity.DeviceData.Data.CurrentReadings));

                    if (activity.DeviceData?.Data?.LastBillingReadings is not null)
                        bundleActivity.PutBundle("LAST_BILLING_READINGS", BuildBillingReadingsBundle(activity.DeviceData.Data.LastBillingReadings));

                    bundleActivity.PutBundle("APPLICATION_INFO", BuildApplicationInfoBundle(activity.ApplicationInfo));

                    var activityBundleName = GetActivityBundleName(activity.ActivityCode);
                    bundleActivities.PutBundle(activityBundleName, bundleActivity);
                }

                bundleOutcome.PutBundle("ACTIVITIES", bundleActivities);
            }

            return bundleOutcome;
        }

        private static string GetActivityBundleName(string activityCode)
        {
            switch (activityCode)
            {
                case MdmCommandCode.Installation:
                    return "INSTALLATION";
                case MdmCommandCode.SupplyActivation:
                    return "SUPPLY_ACTIVATION";
                case MdmCommandCode.DeviceReprogramming:
                    return "DEVICE_REPROGRAMMING";
                case MdmCommandCode.TariffReprogramming:
                    return "TARIFF_REPROGRAMMING";
                case MdmCommandCode.DeviceDisplayReprogramming:
                    return "DEVICE_DISPLAY_REPROGRAMMING";
                case MdmCommandCode.DeviceDisplayLanguageReprogramming:
                    return "DEVICE_DISPLAY_LANGUAGE_REPROGRAMMING";
                case MdmCommandCode.SupplyActivationPostArrearage:
                    return "SUPPLY_ACTIVATION_POST_ARREARAGE";
                case MdmCommandCode.SupplyDisconnection:
                    return "SUPPLY_DISCONNECTION";
                case MdmCommandCode.SupplyDisconnectionForArrearage:
                    return "SUPPLY_DISCONNECTION_FOR_ARREARAGE";
                case MdmCommandCode.ContractDataVariations:
                    return "CONTRACT_DATA_VARIATIONS";
                case MdmCommandCode.SupplyReductionForArrearage:
                    return "SUPPLY_REDUCTION_FOR_ARREARAGE";
                case MdmCommandCode.Removal:
                    return "REMOVAL";
                case MdmCommandCode.TotalizersReading:
                    return "DATA_READING";
                case MdmCommandCode.AccountTransfer:
                    return "ACCOUNT_TRANSFER";
                case MdmCommandCode.DiagnosticsReset:
                    return "DIAGNOSTICS_RESET";
                default:
                    throw new ArgumentException($"Activity Code: {activityCode}");
            }
        }

        private static Bundle BuildDeviceBundle(TammMobileActivityDeviceDataV1 deviceData)
        {
            Bundle bundleDevice = new Bundle();

            if (deviceData.Parameters?.SerialNumber is not null)
                bundleDevice.PutString("SERIAL_NUMBER", deviceData.Parameters.SerialNumber);

            if (deviceData.HesProtocolCode is not null)
                bundleDevice.PutString("HES_PROTOCOL_CODE", deviceData.HesProtocolCode);

            if (deviceData.Manufacturer is not null)
                bundleDevice.PutString("MANUFACTURER", deviceData.Manufacturer);

            if (deviceData.Model is not null)
                bundleDevice.PutString("MODEL", deviceData.Model);

            return bundleDevice;
        }

        private static Bundle BuildDeviceParametersBundle(TammMobileActivityProgrammingParametersV1 programmingParameters)
        {
            Bundle bundleParameters = new Bundle();

            if (programmingParameters.PrimaryElementRatioTransformer.HasValue)
                bundleParameters.PutInt("PRIMARY_ELEMENT_RATIO_TRANSFORMER", (int)programmingParameters.PrimaryElementRatioTransformer);

            if (programmingParameters.SecondaryElementRatioTransformer.HasValue)
                bundleParameters.PutInt("SECONDARY_ELEMENT_RATIO_TRANSFORMER", (int)programmingParameters.SecondaryElementRatioTransformer);

            return bundleParameters;
        }

        private static Bundle BuildCurrentReadingsBundle(TammMobileDeviceCurrentReadingsV1 readings)
        {
            Bundle bundleCurrentReadings = BuildReadingsBundle(readings);

            return bundleCurrentReadings;
        }

        private static Bundle BuildBillingReadingsBundle(TammMobileDeviceBillingReadingsV1 readings)
        {
            Bundle bundleBillingReadings = BuildReadingsBundle(readings);

            return bundleBillingReadings;
        }

        private static Bundle BuildApplicationInfoBundle(TammMobileInfoV1 applicationInfo)
        {
            Bundle bundleApplicationInfo = new Bundle();
            bundleApplicationInfo.PutString("HAND_HELD_ID", applicationInfo.HandHeldId);
            bundleApplicationInfo.PutString("DEVICE_ID", applicationInfo.DeviceId);

            if (!applicationInfo.HandHeldInfo.IsNullOrWhiteSpace())
                bundleApplicationInfo.PutString("HAND_HELD_INFO", applicationInfo.HandHeldInfo?.SerializeAsJson(TrnJsonSettings.ForLog));

            bundleApplicationInfo.PutString("APPLICATION_VERSION", applicationInfo.ApplicationVersion);
            if (applicationInfo.Platform is not null)
                bundleApplicationInfo.PutString("PLATFORM", applicationInfo.Platform.ToString());
            return bundleApplicationInfo;
        }

        private static Bundle BuildReadingsBundle(ITammMobileDeviceReadingsV1 readings)
        {
            Bundle bundleReadings = new Bundle();

            if (readings.Timestamp.HasValue)
                bundleReadings.PutString("TIMESTAMP", readings.Timestamp.TryPackDateTimeyyyyMMddHHmmss());

            if (readings.ActiveEnergyT1.HasValue)
                bundleReadings.PutDouble("ACTIVE_ENERGY_T1", readings.ActiveEnergyT1.Value);
            if (readings.ReactiveEnergyT1.HasValue)
                bundleReadings.PutDouble("REACTIVE_ENERGY_T1", readings.ReactiveEnergyT1.Value);
            if (readings.ActivePeakPowerT1.HasValue)
                bundleReadings.PutDouble("ACTIVE_PEAK_POWER_T1", readings.ActivePeakPowerT1.Value);
            if (readings.ActivePeakPowerT1Timestamp.HasValue)
                bundleReadings.PutString("ACTIVE_PEAK_POWER_T1_TIMESTAMP", readings.ActivePeakPowerT1Timestamp.TryPackDateTimeyyyyMMddHHmmss());

            if (readings.ActiveEnergyT2.HasValue)
                bundleReadings.PutDouble("ACTIVE_ENERGY_T2", readings.ActiveEnergyT2.Value);
            if (readings.ReactiveEnergyT2.HasValue)
                bundleReadings.PutDouble("REACTIVE_ENERGY_T2", readings.ReactiveEnergyT2.Value);
            if (readings.ActivePeakPowerT2.HasValue)
                bundleReadings.PutDouble("ACTIVE_PEAK_POWER_T2", readings.ActivePeakPowerT2.Value);
            if (readings.ActivePeakPowerT2Timestamp.HasValue)
                bundleReadings.PutString("ACTIVE_PEAK_POWER_T2_TIMESTAMP", readings.ActivePeakPowerT2Timestamp.TryPackDateTimeyyyyMMddHHmmss());

            if (readings.ActiveEnergyT3.HasValue)
                bundleReadings.PutDouble("ACTIVE_ENERGY_T3", readings.ActiveEnergyT3.Value);
            if (readings.ReactiveEnergyT3.HasValue)
                bundleReadings.PutDouble("REACTIVE_ENERGY_T3", readings.ReactiveEnergyT3.Value);
            if (readings.ActivePeakPowerT3.HasValue)
                bundleReadings.PutDouble("ACTIVE_PEAK_POWER_T3", readings.ActivePeakPowerT3.Value);
            if (readings.ActivePeakPowerT3Timestamp.HasValue)
                bundleReadings.PutString("ACTIVE_PEAK_POWER_T3_TIMESTAMP", readings.ActivePeakPowerT3Timestamp.TryPackDateTimeyyyyMMddHHmmss());

            if (readings.ActiveEnergyT4.HasValue)
                bundleReadings.PutDouble("ACTIVE_ENERGY_T4", readings.ActiveEnergyT4.Value);
            if (readings.ReactiveEnergyT4.HasValue)
                bundleReadings.PutDouble("REACTIVE_ENERGY_T4", readings.ReactiveEnergyT4.Value);
            if (readings.ActivePeakPowerT4.HasValue)
                bundleReadings.PutDouble("ACTIVE_PEAK_POWER_T4", readings.ActivePeakPowerT4.Value);
            if (readings.ActivePeakPowerT4Timestamp.HasValue)
                bundleReadings.PutString("ACTIVE_PEAK_POWER_T4_TIMESTAMP", readings.ActivePeakPowerT4Timestamp.TryPackDateTimeyyyyMMddHHmmss());

            if (readings.ActiveEnergyT5.HasValue)
                bundleReadings.PutDouble("ACTIVE_ENERGY_T5", readings.ActiveEnergyT5.Value);
            if (readings.ReactiveEnergyT5.HasValue)
                bundleReadings.PutDouble("REACTIVE_ENERGY_T5", readings.ReactiveEnergyT5.Value);
            if (readings.ActivePeakPowerT5.HasValue)
                bundleReadings.PutDouble("ACTIVE_PEAK_POWER_T5", readings.ActivePeakPowerT5.Value);
            if (readings.ActivePeakPowerT5Timestamp.HasValue)
                bundleReadings.PutString("ACTIVE_PEAK_POWER_T5_TIMESTAMP", readings.ActivePeakPowerT5Timestamp.TryPackDateTimeyyyyMMddHHmmss());

            if (readings.ActiveEnergyT6.HasValue)
                bundleReadings.PutDouble("ACTIVE_ENERGY_T6", readings.ActiveEnergyT6.Value);
            if (readings.ReactiveEnergyT6.HasValue)
                bundleReadings.PutDouble("REACTIVE_ENERGY_T6", readings.ReactiveEnergyT6.Value);
            if (readings.ActivePeakPowerT6.HasValue)
                bundleReadings.PutDouble("ACTIVE_PEAK_POWER_T6", readings.ActivePeakPowerT6.Value);
            if (readings.ActivePeakPowerT6Timestamp.HasValue)
                bundleReadings.PutString("ACTIVE_PEAK_POWER_T6_TIMESTAMP", readings.ActivePeakPowerT6Timestamp.TryPackDateTimeyyyyMMddHHmmss());

            if (readings.ActiveEnergyOutputT1.HasValue)
                bundleReadings.PutDouble("ACTIVE_ENERGY_OUTPUT_T1", readings.ActiveEnergyOutputT1.Value);
            if (readings.ReactiveEnergyOutputT1.HasValue)
                bundleReadings.PutDouble("REACTIVE_ENERGY_OUTPUT_T1", readings.ReactiveEnergyOutputT1.Value);
            if (readings.ActivePeakPowerOutputT1.HasValue)
                bundleReadings.PutDouble("ACTIVE_PEAK_POWER_OUTPUT_T1", readings.ActivePeakPowerOutputT1.Value);
            if (readings.ActivePeakPowerOutputT1Timestamp.HasValue)
                bundleReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_T1_TIMESTAMP", readings.ActivePeakPowerOutputT1Timestamp.TryPackDateTimeyyyyMMddHHmmss());

            if (readings.ActiveEnergyOutputT2.HasValue)
                bundleReadings.PutDouble("ACTIVE_ENERGY_OUTPUT_T2", readings.ActiveEnergyOutputT2.Value);
            if (readings.ReactiveEnergyOutputT2.HasValue)
                bundleReadings.PutDouble("REACTIVE_ENERGY_OUTPUT_T2", readings.ReactiveEnergyOutputT2.Value);
            if (readings.ActivePeakPowerOutputT2.HasValue)
                bundleReadings.PutDouble("ACTIVE_PEAK_POWER_OUTPUT_T2", readings.ActivePeakPowerOutputT2.Value);
            if (readings.ActivePeakPowerOutputT2Timestamp.HasValue)
                bundleReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_T2_TIMESTAMP", readings.ActivePeakPowerOutputT2Timestamp.TryPackDateTimeyyyyMMddHHmmss());

            if (readings.ActiveEnergyOutputT3.HasValue)
                bundleReadings.PutDouble("ACTIVE_ENERGY_OUTPUT_T3", readings.ActiveEnergyOutputT3.Value);
            if (readings.ReactiveEnergyOutputT3.HasValue)
                bundleReadings.PutDouble("REACTIVE_ENERGY_OUTPUT_T3", readings.ReactiveEnergyOutputT3.Value);
            if (readings.ActivePeakPowerOutputT3.HasValue)
                bundleReadings.PutDouble("ACTIVE_PEAK_POWER_OUTPUT_T3", readings.ActivePeakPowerOutputT3.Value);
            if (readings.ActivePeakPowerOutputT3Timestamp.HasValue)
                bundleReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_T3_TIMESTAMP", readings.ActivePeakPowerOutputT3Timestamp.TryPackDateTimeyyyyMMddHHmmss());

            if (readings.ActiveEnergyOutputT4.HasValue)
                bundleReadings.PutDouble("ACTIVE_ENERGY_OUTPUT_T4", readings.ActiveEnergyOutputT4.Value);
            if (readings.ReactiveEnergyOutputT4.HasValue)
                bundleReadings.PutDouble("REACTIVE_ENERGY_OUTPUT_T4", readings.ReactiveEnergyOutputT4.Value);
            if (readings.ActivePeakPowerOutputT4.HasValue)
                bundleReadings.PutDouble("ACTIVE_PEAK_POWER_OUTPUT_T4", readings.ActivePeakPowerOutputT4.Value);
            if (readings.ActivePeakPowerOutputT4Timestamp.HasValue)
                bundleReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_T4_TIMESTAMP", readings.ActivePeakPowerOutputT4Timestamp.TryPackDateTimeyyyyMMddHHmmss());

            if (readings.ActiveEnergyOutputT5.HasValue)
                bundleReadings.PutDouble("ACTIVE_ENERGY_OUTPUT_T5", readings.ActiveEnergyOutputT5.Value);
            if (readings.ReactiveEnergyOutputT5.HasValue)
                bundleReadings.PutDouble("REACTIVE_ENERGY_OUTPUT_T5", readings.ReactiveEnergyOutputT5.Value);
            if (readings.ActivePeakPowerOutputT5.HasValue)
                bundleReadings.PutDouble("ACTIVE_PEAK_POWER_OUTPUT_T5", readings.ActivePeakPowerOutputT5.Value);
            if (readings.ActivePeakPowerOutputT5Timestamp.HasValue)
                bundleReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_T5_TIMESTAMP", readings.ActivePeakPowerOutputT5Timestamp.TryPackDateTimeyyyyMMddHHmmss());

            if (readings.ActiveEnergyOutputT6.HasValue)
                bundleReadings.PutDouble("ACTIVE_ENERGY_OUTPUT_T6", readings.ActiveEnergyOutputT6.Value);
            if (readings.ReactiveEnergyOutputT6.HasValue)
                bundleReadings.PutDouble("REACTIVE_ENERGY_OUTPUT_T6", readings.ReactiveEnergyOutputT6.Value);
            if (readings.ActivePeakPowerOutputT6.HasValue)
                bundleReadings.PutDouble("ACTIVE_PEAK_POWER_OUTPUT_T6", readings.ActivePeakPowerOutputT6.Value);
            if (readings.ActivePeakPowerOutputT6Timestamp.HasValue)
                bundleReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_T6_TIMESTAMP", readings.ActivePeakPowerOutputT6Timestamp.TryPackDateTimeyyyyMMddHHmmss());

            if (readings.ActiveEnergy.HasValue)
                bundleReadings.PutDouble("ACTIVE_ENERGY", readings.ActiveEnergy.Value);
            if (readings.ReactiveEnergy.HasValue)
                bundleReadings.PutDouble("REACTIVE_ENERGY", readings.ReactiveEnergy.Value);
            if (readings.ActivePeakPower.HasValue)
                bundleReadings.PutDouble("ACTIVE_PEAK_POWER", readings.ActivePeakPower.Value);
            if (readings.ActivePeakPowerTimestamp.HasValue)
                bundleReadings.PutString("ACTIVE_PEAK_POWER_TIMESTAMP", readings.ActivePeakPowerTimestamp.TryPackDateTimeyyyyMMddHHmmss());

            if (readings.ActiveEnergyOutput.HasValue)
                bundleReadings.PutDouble("ACTIVE_ENERGY_OUTPUT", readings.ActiveEnergyOutput.Value);
            if (readings.ReactiveEnergyOutput.HasValue)
                bundleReadings.PutDouble("REACTIVE_ENERGY_OUTPUT", readings.ReactiveEnergyOutput.Value);
            if (readings.ActivePeakPowerOutput.HasValue)
                bundleReadings.PutDouble("ACTIVE_PEAK_POWER_OUTPUT", readings.ActivePeakPowerOutput.Value);
            if (readings.ActivePeakPowerOutputTimestamp.HasValue)
                bundleReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_TIMESTAMP", readings.ActivePeakPowerOutputTimestamp.TryPackDateTimeyyyyMMddHHmmss());

            //if (readings.MeasuredVolumesT1.HasValue)
            //    bundleReadings.PutDouble("MEASURED_VOLUMES_T1", readings.MeasuredVolumesT1.Value);
            //if (readings.ConvertedVolumesT1.HasValue)
            //    bundleReadings.PutDouble("CONVERTED_VOLUMES_T1", readings.ConvertedVolumesT1.Value);
            //if (readings.MeasuredVolumes.HasValue)
            //    bundleReadings.PutDouble("MEASURED_VOLUMES", readings.MeasuredVolumes.Value);
            //if (readings.ConvertedVolumes.HasValue)
            //    bundleReadings.PutDouble("CONVERTED_VOLUMES", readings.ConvertedVolumes.Value);

            if (readings.ReactiveCapacitiveEnergyT1.HasValue)
                bundleReadings.PutDouble("REACTIVE_CAPACITIVE_ENERGY_T1", readings.ReactiveCapacitiveEnergyT1.Value);
            if (readings.ReactiveCapacitiveEnergyT2.HasValue)
                bundleReadings.PutDouble("REACTIVE_CAPACITIVE_ENERGY_T2", readings.ReactiveCapacitiveEnergyT2.Value);
            if (readings.ReactiveCapacitiveEnergyT3.HasValue)
                bundleReadings.PutDouble("REACTIVE_CAPACITIVE_ENERGY_T3", readings.ReactiveCapacitiveEnergyT3.Value);
            if (readings.ReactiveCapacitiveEnergyT4.HasValue)
                bundleReadings.PutDouble("REACTIVE_CAPACITIVE_ENERGY_T4", readings.ReactiveCapacitiveEnergyT4.Value);
            if (readings.ReactiveCapacitiveEnergyT5.HasValue)
                bundleReadings.PutDouble("REACTIVE_CAPACITIVE_ENERGY_T5", readings.ReactiveCapacitiveEnergyT5.Value);
            if (readings.ReactiveCapacitiveEnergyT6.HasValue)
                bundleReadings.PutDouble("REACTIVE_CAPACITIVE_ENERGY_T6", readings.ReactiveCapacitiveEnergyT6.Value);
            if (readings.ReactiveCapacitiveEnergy.HasValue)
                bundleReadings.PutDouble("REACTIVE_CAPACITIVE_ENERGY", readings.ReactiveCapacitiveEnergy.Value);

            if (readings.ReactiveCapacitiveEnergyOutputT1.HasValue)
                bundleReadings.PutDouble("REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T1", readings.ReactiveCapacitiveEnergyOutputT1.Value);
            if (readings.ReactiveCapacitiveEnergyOutputT2.HasValue)
                bundleReadings.PutDouble("REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T2", readings.ReactiveCapacitiveEnergyOutputT2.Value);
            if (readings.ReactiveCapacitiveEnergyOutputT3.HasValue)
                bundleReadings.PutDouble("REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T3", readings.ReactiveCapacitiveEnergyOutputT3.Value);
            if (readings.ReactiveCapacitiveEnergyOutputT4.HasValue)
                bundleReadings.PutDouble("REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T4", readings.ReactiveCapacitiveEnergyOutputT4.Value);
            if (readings.ReactiveCapacitiveEnergyOutputT5.HasValue)
                bundleReadings.PutDouble("REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T5", readings.ReactiveCapacitiveEnergyOutputT5.Value);
            if (readings.ReactiveCapacitiveEnergyOutputT6.HasValue)
                bundleReadings.PutDouble("REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T6", readings.ReactiveCapacitiveEnergyOutputT6.Value);
            if (readings.ReactiveCapacitiveEnergyOutput.HasValue)
                bundleReadings.PutDouble("REACTIVE_CAPACITIVE_ENERGY_OUTPUT", readings.ReactiveCapacitiveEnergyOutput.Value);

            return bundleReadings;
        }

        private static TammMobileDeviceCurrentReadingsV1 ExtractDeviceCurrentReadings(Bundle currentReadingsBundle)
        {
            var deviceCurrentReadings = new TammMobileDeviceCurrentReadingsV1();

            FillDeviceReadings(deviceCurrentReadings, currentReadingsBundle);

            return deviceCurrentReadings;
        }

        private static TammMobileDeviceBillingReadingsV1 ExtractDeviceBillingReadings(Bundle billingReadingsBundle)
        {
            var deviceBillingReadings = new TammMobileDeviceBillingReadingsV1();

            FillDeviceReadings(deviceBillingReadings, billingReadingsBundle);

            return deviceBillingReadings;
        }

        private static void FillDeviceReadings(ITammMobileDeviceReadingsV1 readings, Bundle deviceReadingsBundle)
        {
            if (deviceReadingsBundle.ContainsKey("TIMESTAMP"))
            {
                readings.Timestamp = deviceReadingsBundle.GetString("TIMESTAMP").TryUnPackDateTimeyyyyMMddHHmmss();
            }

            if (deviceReadingsBundle.ContainsKey("ACTIVE_ENERGY_T1"))
            {
                readings.ActiveEnergyT1 = deviceReadingsBundle.GetDouble("ACTIVE_ENERGY_T1");
            }
            if (deviceReadingsBundle.ContainsKey("REACTIVE_ENERGY_T1"))
            {
                readings.ReactiveEnergyT1 = deviceReadingsBundle.GetDouble("REACTIVE_ENERGY_T1");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_T1"))
            {
                readings.ActivePeakPowerT1 = deviceReadingsBundle.GetDouble("ACTIVE_PEAK_POWER_T1");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_T1_TIMESTAMP"))
            {
                readings.ActivePeakPowerT1Timestamp = deviceReadingsBundle.GetString("ACTIVE_PEAK_POWER_T1_TIMESTAMP").TryUnPackDateTimeyyyyMMddHHmmss();
            }

            if (deviceReadingsBundle.ContainsKey("ACTIVE_ENERGY_T2"))
            {
                readings.ActiveEnergyT2 = deviceReadingsBundle.GetDouble("ACTIVE_ENERGY_T2");
            }
            if (deviceReadingsBundle.ContainsKey("REACTIVE_ENERGY_T2"))
            {
                readings.ReactiveEnergyT2 = deviceReadingsBundle.GetDouble("REACTIVE_ENERGY_T2");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_T2"))
            {
                readings.ActivePeakPowerT2 = deviceReadingsBundle.GetDouble("ACTIVE_PEAK_POWER_T2");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_T2_TIMESTAMP"))
            {
                readings.ActivePeakPowerT2Timestamp = deviceReadingsBundle.GetString("ACTIVE_PEAK_POWER_T2_TIMESTAMP").TryUnPackDateTimeyyyyMMddHHmmss();
            }

            if (deviceReadingsBundle.ContainsKey("ACTIVE_ENERGY_T3"))
            {
                readings.ActiveEnergyT3 = deviceReadingsBundle.GetDouble("ACTIVE_ENERGY_T3");
            }
            if (deviceReadingsBundle.ContainsKey("REACTIVE_ENERGY_T3"))
            {
                readings.ReactiveEnergyT3 = deviceReadingsBundle.GetDouble("REACTIVE_ENERGY_T3");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_T3"))
            {
                readings.ActivePeakPowerT3 = deviceReadingsBundle.GetDouble("ACTIVE_PEAK_POWER_T3");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_T3_TIMESTAMP"))
            {
                readings.ActivePeakPowerT3Timestamp = deviceReadingsBundle.GetString("ACTIVE_PEAK_POWER_T3_TIMESTAMP").TryUnPackDateTimeyyyyMMddHHmmss();
            }

            if (deviceReadingsBundle.ContainsKey("ACTIVE_ENERGY_T4"))
            {
                readings.ActiveEnergyT4 = deviceReadingsBundle.GetDouble("ACTIVE_ENERGY_T4");
            }
            if (deviceReadingsBundle.ContainsKey("REACTIVE_ENERGY_T4"))
            {
                readings.ReactiveEnergyT4 = deviceReadingsBundle.GetDouble("REACTIVE_ENERGY_T4");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_T4"))
            {
                readings.ActivePeakPowerT4 = deviceReadingsBundle.GetDouble("ACTIVE_PEAK_POWER_T4");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_T4_TIMESTAMP"))
            {
                readings.ActivePeakPowerT4Timestamp = deviceReadingsBundle.GetString("ACTIVE_PEAK_POWER_T4_TIMESTAMP").TryUnPackDateTimeyyyyMMddHHmmss();
            }

            if (deviceReadingsBundle.ContainsKey("ACTIVE_ENERGY_T5"))
            {
                readings.ActiveEnergyT5 = deviceReadingsBundle.GetDouble("ACTIVE_ENERGY_T5");
            }
            if (deviceReadingsBundle.ContainsKey("REACTIVE_ENERGY_T5"))
            {
                readings.ReactiveEnergyT5 = deviceReadingsBundle.GetDouble("REACTIVE_ENERGY_T5");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_T5"))
            {
                readings.ActivePeakPowerT5 = deviceReadingsBundle.GetDouble("ACTIVE_PEAK_POWER_T5");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_T5_TIMESTAMP"))
            {
                readings.ActivePeakPowerT5Timestamp = deviceReadingsBundle.GetString("ACTIVE_PEAK_POWER_T5_TIMESTAMP").TryUnPackDateTimeyyyyMMddHHmmss();
            }

            if (deviceReadingsBundle.ContainsKey("ACTIVE_ENERGY_T6"))
            {
                readings.ActiveEnergyT6 = deviceReadingsBundle.GetDouble("ACTIVE_ENERGY_T6");
            }
            if (deviceReadingsBundle.ContainsKey("REACTIVE_ENERGY_T6"))
            {
                readings.ReactiveEnergyT6 = deviceReadingsBundle.GetDouble("REACTIVE_ENERGY_T6");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_T6"))
            {
                readings.ActivePeakPowerT6 = deviceReadingsBundle.GetDouble("ACTIVE_PEAK_POWER_T6");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_T6_TIMESTAMP"))
            {
                readings.ActivePeakPowerT6Timestamp = deviceReadingsBundle.GetString("ACTIVE_PEAK_POWER_T6_TIMESTAMP").TryUnPackDateTimeyyyyMMddHHmmss();
            }

            if (deviceReadingsBundle.ContainsKey("ACTIVE_ENERGY_OUTPUT_T1"))
            {
                readings.ActiveEnergyOutputT1 = deviceReadingsBundle.GetDouble("ACTIVE_ENERGY_OUTPUT_T1");
            }
            if (deviceReadingsBundle.ContainsKey("REACTIVE_ENERGY_OUTPUT_T1"))
            {
                readings.ReactiveEnergyOutputT1 = deviceReadingsBundle.GetDouble("REACTIVE_ENERGY_OUTPUT_T1");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_OUTPUT_T1"))
            {
                readings.ActivePeakPowerOutputT1 = deviceReadingsBundle.GetDouble("ACTIVE_PEAK_POWER_OUTPUT_T1");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_OUTPUT_T1_TIMESTAMP"))
            {
                readings.ActivePeakPowerOutputT1Timestamp = deviceReadingsBundle.GetString("ACTIVE_PEAK_POWER_OUTPUT_T1_TIMESTAMP").TryUnPackDateTimeyyyyMMddHHmmss();
            }

            if (deviceReadingsBundle.ContainsKey("ACTIVE_ENERGY_OUTPUT_T2"))
            {
                readings.ActiveEnergyOutputT2 = deviceReadingsBundle.GetDouble("ACTIVE_ENERGY_OUTPUT_T2");
            }
            if (deviceReadingsBundle.ContainsKey("REACTIVE_ENERGY_OUTPUT_T2"))
            {
                readings.ReactiveEnergyOutputT2 = deviceReadingsBundle.GetDouble("REACTIVE_ENERGY_OUTPUT_T2");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_OUTPUT_T2"))
            {
                readings.ActivePeakPowerOutputT2 = deviceReadingsBundle.GetDouble("ACTIVE_PEAK_POWER_OUTPUT_T2");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_OUTPUT_T2_TIMESTAMP"))
            {
                readings.ActivePeakPowerOutputT2Timestamp = deviceReadingsBundle.GetString("ACTIVE_PEAK_POWER_OUTPUT_T2_TIMESTAMP").TryUnPackDateTimeyyyyMMddHHmmss();
            }

            if (deviceReadingsBundle.ContainsKey("ACTIVE_ENERGY_OUTPUT_T3"))
            {
                readings.ActiveEnergyOutputT3 = deviceReadingsBundle.GetDouble("ACTIVE_ENERGY_OUTPUT_T3");
            }
            if (deviceReadingsBundle.ContainsKey("REACTIVE_ENERGY_OUTPUT_T3"))
            {
                readings.ReactiveEnergyOutputT3 = deviceReadingsBundle.GetDouble("REACTIVE_ENERGY_OUTPUT_T3");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_OUTPUT_T3"))
            {
                readings.ActivePeakPowerOutputT3 = deviceReadingsBundle.GetDouble("ACTIVE_PEAK_POWER_OUTPUT_T3");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_OUTPUT_T3_TIMESTAMP"))
            {
                readings.ActivePeakPowerOutputT3Timestamp = deviceReadingsBundle.GetString("ACTIVE_PEAK_POWER_OUTPUT_T3_TIMESTAMP").TryUnPackDateTimeyyyyMMddHHmmss();
            }

            if (deviceReadingsBundle.ContainsKey("ACTIVE_ENERGY_OUTPUT_T4"))
            {
                readings.ActiveEnergyOutputT4 = deviceReadingsBundle.GetDouble("ACTIVE_ENERGY_OUTPUT_T4");
            }
            if (deviceReadingsBundle.ContainsKey("REACTIVE_ENERGY_OUTPUT_T4"))
            {
                readings.ReactiveEnergyOutputT4 = deviceReadingsBundle.GetDouble("REACTIVE_ENERGY_OUTPUT_T4");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_OUTPUT_T4"))
            {
                readings.ActivePeakPowerOutputT4 = deviceReadingsBundle.GetDouble("ACTIVE_PEAK_POWER_OUTPUT_T4");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_OUTPUT_T4_TIMESTAMP"))
            {
                readings.ActivePeakPowerOutputT4Timestamp = deviceReadingsBundle.GetString("ACTIVE_PEAK_POWER_OUTPUT_T4_TIMESTAMP").TryUnPackDateTimeyyyyMMddHHmmss();
            }

            if (deviceReadingsBundle.ContainsKey("ACTIVE_ENERGY_OUTPUT_T5"))
            {
                readings.ActiveEnergyOutputT5 = deviceReadingsBundle.GetDouble("ACTIVE_ENERGY_OUTPUT_T5");
            }
            if (deviceReadingsBundle.ContainsKey("REACTIVE_ENERGY_OUTPUT_T5"))
            {
                readings.ReactiveEnergyOutputT5 = deviceReadingsBundle.GetDouble("REACTIVE_ENERGY_OUTPUT_T5");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_OUTPUT_T5"))
            {
                readings.ActivePeakPowerOutputT5 = deviceReadingsBundle.GetDouble("ACTIVE_PEAK_POWER_OUTPUT_T5");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_OUTPUT_T5_TIMESTAMP"))
            {
                readings.ActivePeakPowerOutputT5Timestamp = deviceReadingsBundle.GetString("ACTIVE_PEAK_POWER_OUTPUT_T5_TIMESTAMP").TryUnPackDateTimeyyyyMMddHHmmss();
            }

            if (deviceReadingsBundle.ContainsKey("ACTIVE_ENERGY_OUTPUT_T6"))
            {
                readings.ActiveEnergyOutputT6 = deviceReadingsBundle.GetDouble("ACTIVE_ENERGY_OUTPUT_T6");
            }
            if (deviceReadingsBundle.ContainsKey("REACTIVE_ENERGY_OUTPUT_T6"))
            {
                readings.ReactiveEnergyOutputT6 = deviceReadingsBundle.GetDouble("REACTIVE_ENERGY_OUTPUT_T6");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_OUTPUT_T6"))
            {
                readings.ActivePeakPowerOutputT6 = deviceReadingsBundle.GetDouble("ACTIVE_PEAK_POWER_OUTPUT_T6");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_OUTPUT_T6_TIMESTAMP"))
            {
                readings.ActivePeakPowerOutputT6Timestamp = deviceReadingsBundle.GetString("ACTIVE_PEAK_POWER_OUTPUT_T6_TIMESTAMP").TryUnPackDateTimeyyyyMMddHHmmss();
            }

            if (deviceReadingsBundle.ContainsKey("ACTIVE_ENERGY"))
            {
                readings.ActiveEnergy = deviceReadingsBundle.GetDouble("ACTIVE_ENERGY");
            }
            if (deviceReadingsBundle.ContainsKey("REACTIVE_ENERGY"))
            {
                readings.ReactiveEnergy = deviceReadingsBundle.GetDouble("REACTIVE_ENERGY");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER"))
            {
                readings.ActivePeakPower = deviceReadingsBundle.GetDouble("ACTIVE_PEAK_POWER");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_TIMESTAMP"))
            {
                readings.ActivePeakPowerTimestamp = deviceReadingsBundle.GetString("ACTIVE_PEAK_POWER_TIMESTAMP").TryUnPackDateTimeyyyyMMddHHmmss();
            }

            if (deviceReadingsBundle.ContainsKey("ACTIVE_ENERGY_OUTPUT"))
            {
                readings.ActiveEnergyOutput = deviceReadingsBundle.GetDouble("ACTIVE_ENERGY_OUTPUT");
            }
            if (deviceReadingsBundle.ContainsKey("REACTIVE_ENERGY_OUTPUT"))
            {
                readings.ReactiveEnergyOutput = deviceReadingsBundle.GetDouble("REACTIVE_ENERGY_OUTPUT");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_OUTPUT"))
            {
                readings.ActivePeakPowerOutput = deviceReadingsBundle.GetDouble("ACTIVE_PEAK_POWER_OUTPUT");
            }
            if (deviceReadingsBundle.ContainsKey("ACTIVE_PEAK_POWER_OUTPUT_TIMESTAMP"))
            {
                readings.ActivePeakPowerOutputTimestamp = deviceReadingsBundle.GetString("ACTIVE_PEAK_POWER_OUTPUT_TIMESTAMP").TryUnPackDateTimeyyyyMMddHHmmss();
            }

            //if (deviceReadingsBundle.ContainsKey("MEASURED_VOLUMES_T1"))
            //{
            //    readings.MeasuredVolumesT1 = deviceReadingsBundle.GetDouble("MEASURED_VOLUMES_T1");
            //}
            //if (deviceReadingsBundle.ContainsKey("CONVERTED_VOLUMES_T1"))
            //{
            //    readings.ConvertedVolumesT1 = deviceReadingsBundle.GetDouble("CONVERTED_VOLUMES_T1");
            //}
            //if (deviceReadingsBundle.ContainsKey("MEASURED_VOLUMES"))
            //{
            //    readings.MeasuredVolumes = deviceReadingsBundle.GetDouble("MEASURED_VOLUMES");
            //}
            //if (deviceReadingsBundle.ContainsKey("CONVERTED_VOLUMES"))
            //{
            //    readings.ConvertedVolumes = deviceReadingsBundle.GetDouble("CONVERTED_VOLUMES");
            //}

            if (deviceReadingsBundle.ContainsKey("REACTIVE_CAPACITIVE_ENERGY_T1"))
                readings.ReactiveCapacitiveEnergyT1 = deviceReadingsBundle.GetDouble("REACTIVE_CAPACITIVE_ENERGY_T1");

            if (deviceReadingsBundle.ContainsKey("REACTIVE_CAPACITIVE_ENERGY_T2"))
                readings.ReactiveCapacitiveEnergyT2 = deviceReadingsBundle.GetDouble("REACTIVE_CAPACITIVE_ENERGY_T2");

            if (deviceReadingsBundle.ContainsKey("REACTIVE_CAPACITIVE_ENERGY_T3"))
                readings.ReactiveCapacitiveEnergyT3 = deviceReadingsBundle.GetDouble("REACTIVE_CAPACITIVE_ENERGY_T3");

            if (deviceReadingsBundle.ContainsKey("REACTIVE_CAPACITIVE_ENERGY_T4"))
                readings.ReactiveCapacitiveEnergyT4 = deviceReadingsBundle.GetDouble("REACTIVE_CAPACITIVE_ENERGY_T4");

            if (deviceReadingsBundle.ContainsKey("REACTIVE_CAPACITIVE_ENERGY_T5"))
                readings.ReactiveCapacitiveEnergyT5 = deviceReadingsBundle.GetDouble("REACTIVE_CAPACITIVE_ENERGY_T5");

            if (deviceReadingsBundle.ContainsKey("REACTIVE_CAPACITIVE_ENERGY_T6"))
                readings.ReactiveCapacitiveEnergyT6 = deviceReadingsBundle.GetDouble("REACTIVE_CAPACITIVE_ENERGY_T6");

            if (deviceReadingsBundle.ContainsKey("REACTIVE_CAPACITIVE_ENERGY"))
                readings.ReactiveCapacitiveEnergy = deviceReadingsBundle.GetDouble("REACTIVE_CAPACITIVE_ENERGY");

            if (deviceReadingsBundle.ContainsKey("REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T1"))
                readings.ReactiveCapacitiveEnergyOutputT1 = deviceReadingsBundle.GetDouble("REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T1");

            if (deviceReadingsBundle.ContainsKey("REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T2"))
                readings.ReactiveCapacitiveEnergyOutputT2 = deviceReadingsBundle.GetDouble("REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T2");

            if (deviceReadingsBundle.ContainsKey("REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T3"))
                readings.ReactiveCapacitiveEnergyOutputT3 = deviceReadingsBundle.GetDouble("REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T3");

            if (deviceReadingsBundle.ContainsKey("REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T4"))
                readings.ReactiveCapacitiveEnergyOutputT4 = deviceReadingsBundle.GetDouble("REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T4");

            if (deviceReadingsBundle.ContainsKey("REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T5"))
                readings.ReactiveCapacitiveEnergyOutputT5 = deviceReadingsBundle.GetDouble("REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T5");

            if (deviceReadingsBundle.ContainsKey("REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T6"))
                readings.ReactiveCapacitiveEnergyOutputT6 = deviceReadingsBundle.GetDouble("REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T6");

            if (deviceReadingsBundle.ContainsKey("REACTIVE_CAPACITIVE_ENERGY_OUTPUT"))
                readings.ReactiveCapacitiveEnergyOutput = deviceReadingsBundle.GetDouble("REACTIVE_CAPACITIVE_ENERGY_OUTPUT");
        }
    }
}
