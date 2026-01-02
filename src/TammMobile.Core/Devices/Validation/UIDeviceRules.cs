using TammMobile.Core.Activities;
using TammMobile.Core.SoftwareOptions;

namespace TammMobile.Core.Devices
{
    public static class UIDeviceRules
    {
        public static bool IsPendingActivityCountdownSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PENDING_ACTIVITY_COUNTDOWN);
        }

        public static bool IsPendingActivityCountdownEndingCapabilitySupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PENDING_ACTIVITY_COUNTDOWN_ENDING_CAPABILITY);
        }

        public static bool IsWarningStatusNCMNDependentSequenceSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WARNING_STATUS_NC_MN_DEPENDENT_SEQUENCE);
        }

        public static bool IsWarningStatusNOMNDependentSequenceSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WARNING_STATUS_NO_MN_DEPENDENT_SEQUENCE);
        }

        public static bool IsHostAddressSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SAC_IP)
                    && model.Supports(UIModelParam.SAC_PORT)
                    && !model.Supports(UIModelParam.CLIENT1)
                    && !model.Supports(UIModelParam.CLIENT2);
        }

        public static bool IsClient1Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CLIENT1)
                && IsClientSupported(model);
        }

        public static bool IsClient2Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CLIENT2)
                && IsClientSupported(model);
        }

        private static bool IsClientSupported(IDeviceModel model)
        {
            return IsClientGPRSSupported(model) || IsClientGSMSupported(model);
        }

        private static bool IsClientGPRSSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SAC_IP) && model.Supports(UIModelParam.SAC_PORT);
        }

        private static bool IsClientGSMSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TEL);
        }

        public static bool IsCommunicationPriorityFiorentiniSSMIcon250LTESupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.COMMUNICATION_PRIORITY_FIORENTINI_SSM_ICON250_LTE);
        }

        public static bool IsSimICCIDSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIM_ICCID);
        }

        public static bool IsSimOnChipSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIM_ON_CHIP);
        }

        //Measures
        public static bool IsPhaseVoltageInstantaneousSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PHASE_VOLTAGE_INSTANTANEOUS);
        }

        public static bool IsPhaseCurrentInstantaneousSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PHASE_CURRENT_INSTANTANEOUS);
        }

        public static bool IsPhasePowerFactorInstantaneousSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PHASE_POWER_FACTOR_INSTANTANEOUS);
        }

        public static bool IsVoltageCurrentDisplacementPhaseAngleL1_L2_L3Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L1_L2_L3_ANGLE_VALUE);
        }

        public static bool IsVoltageDisplacementPhaseAngleL3L1_L3L2_L2L1Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VOLTAGE_DISPLACEMENT_L3L1_L3L2_L2L1_ANGLE_VALUE);
        }

        public static bool IsPhaseSequenceFromPhaseAngleL1_L2_L3Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PHASE_SEQUENCE_ORDER_FROM_PHASE_ANGLE_L3L1_L3L2_L2L1);
        }
        //End measures

        public static bool IsSimTelephoneSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIM_TEL);
        }

        public static bool IsBattery0RemainingUseTimeSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_0_REMAINING_TIME);
        }

        public static bool IsBattery0RemainingUsePercentageSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_0_REMAINING_PERCENTAGE);
        }

        public static bool IsBattery1RemainingUseTimeSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_1_REMAINING_TIME);
        }

        public static bool IsBattery1RemainingUsePercentageSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_1_REMAINING_PERCENTAGE);
        }

        public static bool IsBatteryChangeAllowedInMaintenanceStatusOnlySupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_ALLOWED_IN_MAINTENANCE_STATUS_ONLY);
        }

        public static bool IsBatteryChangeCTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_CTR);
        }

        public static bool IsBatteryChangeDlmsUniTSMessageSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_DLMS_UNITS_MESSAGE);
        }

        public static bool IsBatteryCapacityReadOnlySupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CAPACITY_READONLY);
        }

        public static bool IsBattery0ChangeSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_0_CHANGE);
        }

        public static bool IsBattery0ChangeCapacitySupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_0_CHANGE_CAPACITY);
        }

        public static bool IsBattery1ChangeSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_1_CHANGE);
        }

        public static bool IsBattery1ChangeCapacitySupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_1_CHANGE_CAPACITY);
        }

        public static bool IsBatteryChangeDurationMinutesSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_DURATION_MINUTES);
        }

        public static bool IsBatteryChangeFiorentiniExplorerMiniSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_FIORENTINI_EXPLORER_MINI);
        }

        public static bool IsBatteryChangeFiorentiniExplorerPlusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_FIORENTINI_EXPLORER_PLUS);
        }

        public static bool IsBatteryChangeFiorentiniFastModusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_FIORENTINI_FAST_MODUS);
        }

        public static bool IsBatteryChangeFiorentiniHMSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_FIORENTINI_HM);
        }

        public static bool IsBatteryChangeSiconiaNBIoTSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_SICONIA_NBIOT);
        }

        public static bool IsBatteryChangeItronGallusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_ITRON_GALLUS);
        }

        public static bool IsBatteryChangeAemEus169Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_AEM_EUS_169);
        }

        public static bool IsBatteryChangeAemEus2169Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_AEM_EUS2_169);
        }

        public static bool IsBatteryChangeAemEusGSMSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_AEM_EUS_GSM);
        }

        public static bool IsBatteryChangeTecnosystemPitagoraSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_TECNOSYSTEM_PITAGORA);
        }

        public static bool IsBatteryChangeItronCorusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_ITRON_CORUS);
        }

        public static bool IsBattery0Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_0_REMAINING_TIME);
        }

        public static bool IsBattery1Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_1_REMAINING_TIME);
        }

        public static bool IsBatteryM1CTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_M1_REMAINING_TIME_CTR);
        }

        public static bool IsBatteryM2CTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_M2_REMAINING_TIME_CTR);
        }

        public static bool IsBatteryM3CTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_M3_REMAINING_TIME_CTR);
        }

        public static bool IsBatteryM4CTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_M4_REMAINING_TIME_CTR);
        }

        public static bool IsBatteryM1ChangeCTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_M1_CHANGE_CTR );
        }
        
        public static bool IsBatteryM2ChangeCTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_M2_CHANGE_CTR);
        }

        public static bool IsBatteryM3ChangeCTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_M3_CHANGE_CTR);
        }

        public static bool IsBatteryM4ChangeCTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_M4_CHANGE_CTR);
        }

        public static bool IsBatteryChangeRF1sVGDLMSSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_ITRON_RF1_sVG_DLMS);
        }

        public static bool IsBatteryRemainingItronCorusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_REMAINING_TIME_ITRON_CORUS);
        }

        public static bool IsVBSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VB);
        }

        public static bool IsVESupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VE);
        }

        public static bool IsVMSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VM);
        }

        public static bool IsVMESupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VME);
        }

        public static bool IsVMSetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VM_S);
        }

        public static bool IsVBSetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VB_S);
        }

        public static bool IsVMESetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VME_S);
        }

        public static bool IsStartOfConventionalGasDaySupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.GAS_HOD);
        }

        public static bool IsClockDateTimeSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CLOCK_DATE_TIME);
        }

        public static bool IsDaylightSavingsEnabledReadSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.AUTO_DLS);
        }

        public static bool IsTimeZoneSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TIMEZONE);
        }

        public static bool IsGmtOffsetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.GMT_OFFSET);
        }

        public static bool IsDstOffsetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DST_OFFSET);
        }

        public static bool IsTimeZoneForDaylightSavingsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TIMEZONE_FOR_DLS);
        }

        public static bool IsAtLeastTimeZoneFeaturesSupported(IDeviceModel model)
        {
            return IsTimeZoneSupported(model) || IsTimeZoneForDaylightSavingsSupported(model);
        }

        public static bool IsApnPasswordSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.APN_PWD);
        }

        public static bool IsApnUserNameSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.APN_USN);
        }

        public static bool IsPLMNSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PLMN);
        }

        public static bool IsPLMNUniTS12OrLatestSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PLMN_UNITS_12_OR_LATEST);
        }

        public static bool IsAPNSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.APN);
        }

        public static bool IsGSMSignalLastCommunicationSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.GSM_SIGNAL_DBM_LAST_COM);
        }

        public static bool IsGSMSignalInstantSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.GSM_SIGNAL_DB_INSTANT);
        }

        public static bool IsPM1ChannelSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_CHANNEL);
        }

        public static bool IsPhysicalChannelInformationPlanSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_CHANNEL_PLAN_DLMS_UNITS);
        }

        public static bool IsPhysicalChannelInformationPlan2Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_CHANNEL_PLAN_2_DLMS_UNITS);
        }

        public static bool IsPhysicalChannelInformationPlan3Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_CHANNEL_PLAN_3_DLMS_UNITS);
        }

        public static bool IsPhysicalChannelInformationPlan4Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_CHANNEL_PLAN_4_DLMS_UNITS);
        }

        public static bool IsPhysicalChannelInformationPlan5Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_CHANNEL_PLAN_5_DLMS_UNITS);
        }

        public static bool IsPhysicalChannelInformationPlan6Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_CHANNEL_PLAN_6_DLMS_UNITS);
        }

        public static bool IsPushFrequency1Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PUSH_FREQUENCY1);
        }
        public static bool IsPushFrequency2Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PUSH_FREQUENCY2);
        }

        public static bool IsPinSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PIN);
        }

        public static bool IsPM1PushSupported(IDeviceModel model, string companyId, ITMSoftwareOptionsService softwareSettings)
        {
            bool isSupported = model.Supports(DeviceActivityCode.PushData, companyId, softwareSettings);
            return isSupported && model.Supports(UIModelParam.PM1_PUSH);
        }

        public static bool IsPM1AffiliationSupported(IDeviceModel model, string companyId, ITMSoftwareOptionsService softwareSettings)
        {
            bool isSupported = model.Supports(DeviceActivityCode.PM1Affiliation, companyId, softwareSettings);
            return isSupported && model.Supports(UIModelParam.PM1_AFFILIATION);
        }

        public static bool IsPM1AffiliationMetersitSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_AFFILIATION_METERSIT);
        }

        public static bool IsPM1AffiliationStatusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_AFFILIATION_STATUS);
        }

        public static bool IsPM1PushMetersitSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_PUSH_METERSIT);
        }

        public static bool IsPM1OrfanoSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_ORFANO);
        }

        public static bool IsPM1TransmittingERPower2Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_TX_POWER_2);
        }

        public static bool IsPM1TransmittingERPower3Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_TX_POWER_3);
        }

        public static bool IsPM1TransmittingERPower4Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_TX_POWER_4);
        }

        public static bool IsPM1TransmittingERPower5Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_TX_POWER_5);
        }

        public static bool IsPM1TransmittingERPower6Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_TX_POWER_6);
        }

        public static bool IsPM1TransmittingERPowerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_TX_POWER);
        }

        public static bool IsNBIoTModeSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NBIOT_MODE_FIORENTINI_SSM_ICON250_LTE);
        }

        public static bool IsCommunicationTechnologySupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.COMMUNICATION_TECHNOLOGY_FIORENTINI_SSM_ICON250_LTE);
        }

        public static bool IsCommunicationModulePairingSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.COMMUNICATION_MODULE_PAIRING_FIORENTINI_SSM_ICON250_LTE);
        }

        public static bool IsCommunicationModuleCurrentPairingSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.COMMUNICATION_MODULE_CURRENT_PAIRING_FIORENTINI_SSM_ICON250_LTE);
        }

        public static bool IsProverPulsesNumberSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PROVER_PULSES_NUMBER)
                   || model.Supports(UIModelParam.PROVER_PULSES_NUMBER_WITH_KEYC);
        }

        public static bool IsProverPulsesNumberOnlyWithKeyCSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PROVER_PULSES_NUMBER_WITH_KEYC);
        }

        public static bool IsProverPulseDurationSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PROVER_PULSE_DURATION)
                   || model.Supports(UIModelParam.PROVER_PULSE_DURATION_WITH_KEYC);
        }

        public static bool IsProverPulseDurationOnlyWithKeyCSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PROVER_PULSE_DURATION_WITH_KEYC);
        }

        public static bool IsEnableSACCommunicationSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENABLE_SAC_COMMUNICATION);
        }

        public static bool IsEnableAutoConnectSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENABLE_AUTO_CONNECT);
        }

        public static bool IsCommunicationTestSupported(IDeviceModel model, string companyId, ITMSoftwareOptionsService softwareSettings)
        {
            bool isSupported = model.Supports(DeviceActivityCode.CommunicationTest, companyId, softwareSettings);
            return isSupported && model.Supports(UIModelParam.SAC_COMM_TEST);
        }

        public static bool IsCommunicationTestWithZennerAdditionalMessageSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SAC_COMM_TEST_WITH_COMMUNICATION_PARAMETERS_ADDITIONAL_MESSAGE_ZENNER);
        }

        public static bool IsSacCommunicationTestItronCorusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SAC_COMM_TEST_ITRON_CORUS);
        }

        public static bool IsSacComTestDisplayInfoWatertechNbiot(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SAC_COMM_TEST_DISPLAY_RESULT_INFO_WATERTECH_NBIOT);
        }

        public static bool IsCurrentDiagnosticCTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CURRENT_DIAGNOSTICS_CTR);
        }

        public static bool IsCurrentDiagnosticUnitsGatewaySupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_GATEWAY);
        }

        public static bool IsCurrentDiagnosticUnitsMeterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER);
        }

        public static bool IsCurrentDiagnosticFiorentiniSsmIcon250LteMeterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CURRENT_DIAGNOSTICS_FIORENTINI_SSM_ICON250_LTE);
        }

        public static bool IsFirmwareUpdateUniTSManagementSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_UNITS_MG);
        }

        public static bool IsFirmwareUpdateUniTSInstallerMaintainerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_UNITS_IM);
        }

        public static bool IsFirmwareUpdateUniTSInstallerMaintainerForSsmIcon250LteSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_UNITS_IM_FOR_FIORENTINI_SSM_ICON250_LTE);
        }

        public static bool IsFirmwareHSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_H);
        }

        public static bool IsFirmwareHImageFileNameSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_H_UPDATE_FILENAME);
        }

        public static bool IsFirmwareImageFileNameSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_FILENAME);
        }

        public static bool IsFirmwareLSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_L);
        }

        public static bool IsFirmwareLImageFileNameSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_L_UPDATE_FILENAME);
        }

        public static bool IsFirmwareUpdateHashTagSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_HASHTAG);
        }

        public static bool IsFirmwareUpdateHashTagForSsmIcon250LteSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_HASHTAG_IM_MODALITY_FOR_FIORENTINI_SSM_ICON250_LTE);
        }

        public static bool IsFirmwareUpdateKDLSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_KDL);
        }

        public static bool IsFirmwareUpdateKDLForSsmIcon250LteSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_KDL_IM_MODALITY_FOR_FIORENTINI_SSM_ICON250_LTE);
        }

        public static bool IsKeyCSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.KEYC);
        }

        public static bool IsFirmwareUpdateTransferModeSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_TRANSFER_MODE);
        }

        public static bool IsFWUpdateVersionDescriptionSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_VERSION_DESCRIPTION);
        }

        public static bool IsFWUpdateVersionSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_VERSION);
        }

        public static bool IsFWVersionSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW);
        }

        public static bool IsMetrologicalFirmwareVersionSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_METROLOGICAL);
        }

        public static bool IsNonMetrologicalFirmwareVersionSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_NON_METROLOGICAL);
        }

        public static bool IsPM1InstallationModeSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_INSTALLATION_MODE);
        }

        public static bool IsDiscoCTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DISCO_CTR);
        }

        public static bool IsDiscoDLMSSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DISCO_DLMS);
        }

        public static bool IsDiscoEnigmaSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DISCO_ENIGMA);
        }

        public static bool IsAtLeastDiscoSupported(IDeviceModel model)
        {
            return IsDiscoDLMSSupported(model) || IsDiscoCTRSupported(model);
        }

        public static bool IsPDRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PDR);
        }

        public static bool IsSerialNumberSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SN);
        }

        public static bool IsAssociatedMeterSerialNumberSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SN_CONT);
        }

        public static bool IsRadioModuleSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.RADIO_MODULE);
        }

        public static bool IsRadioModuleMetersitSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.RADIO_MODULE_METERSIT);
        }

        public static bool IsDailyTotalizerDownloadRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS);
        }

        public static bool IsDailyTotalizerDownloadedRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS);
        }

        public static bool IsTotalizersReadingsDownloadRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TOTALIZERS_READINGS_DOWNLOAD_RECORDS);
        }
        
        public static bool IsHourlyTraceDownloadRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.HOURLY_TRACE_DOWNLOAD_RECORDS);
        }

        public static bool IsHourlyTraceDownloadedRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.HOURLY_TRACE_DOWNLOADED_RECORDS);
        }

        public static bool IsDailyVbSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DAILY_VB);
        }

        public static bool IsEnrolledDetectedListDownloadedRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENROLLED_DETECTED_LIST_DOWNLOADED_RECORDS);
        }

        public static bool IsEnrolledDetectedListDownloadableRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENROLLED_DETECTED_LIST_DOWNLOADABLE_RECORDS);
        }

        public static bool IsEnrolledDetectedListResetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENROLLED_DETECTED_LIST_RESET);
        }

        public static bool IsNotEnrolledDetectedListDownloadedRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NOT_ENROLLED_DETECTED_LIST_DOWNLOADED_RECORDS);
        }

        public static bool IsNotEnrolledDetectedListDownloadableRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NOT_ENROLLED_DETECTED_LIST_DOWNLOADABLE_RECORDS);
        }

        public static bool IsNotEnrolledDetectedListResetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NOT_ENROLLED_DETECTED_LIST_RESET);
        }

        public static bool IsNonMetrologicalEventDownloadableRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS);
        }

        public static bool IsAlarmEventDownloadableRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ALARM_EVENT_DOWNLOADABLE_RECORDS);
        }

        public static bool IsAlarmEventDownloadRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ALARM_EVENT_DOWNLOAD_RECORDS);
        }

        public static bool IsAlarmEventDownloadedRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ALARM_EVENT_DOWNLOADED_RECORDS);
        }

        public static bool IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ALARM_MASK_CONFIGURATION_FIORENTINI_SSM_ICON250_LTE);
        }

        public static bool IsAlarmMaskConfigurationFiorentiniSsmIcon250LteGen3Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ALARM_MASK_CONFIGURATION_FIORENTINI_SSM_ICON250_LTE_GEN3);
        }

        public static bool IsNonMetrologicalEventResetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NON_METROLOGICAL_EVENT_RESET);
        }

        public static bool IsMetrologicalEventDownloadRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS);
        }

        public static bool IsMetrologicalEventDownloadedRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS);
        }

        public static bool IsMetrologicalEventDownloadableRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS);
        }

        public static bool IsMetrologicalEventResetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.METROLOGICAL_EVENT_RESET);
        }

        public static bool IsSigilloMetrologicalLogbookResetCPLEcor3Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.METROLOGICAL_LOGBOOK_RESET_CPL_ECOR3);
        }

        public static bool IsTracePHDownloadRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TRACE_P_H_DOWNLOAD_RECORDS);
        }

        public static bool IsTracePHDownloadedRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TRACE_P_H_DOWNLOADED_RECORDS);
        }

        public static bool IsTraceQBHDownloadRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TRACE_QB_H_DOWNLOAD_RECORDS);
        }

        public static bool IsTraceQBHDownloadedRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TRACE_QB_H_DOWNLOADED_RECORDS);
        }

        public static bool IsTraceQMHDownloadRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TRACE_QM_H_DOWNLOAD_RECORDS);
        }

        public static bool IsTraceQMHDownloadedRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TRACE_QM_H_DOWNLOADED_RECORDS);
        }

        public static bool IsTraceTHDownloadedRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TRACE_T_H_DOWNLOADED_RECORDS);
        }

        public static bool IsTraceTHDownloadRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TRACE_T_H_DOWNLOAD_RECORDS);
        }

        public static bool IsWarningConnectionTimeoutActarisSL7000Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WARNING_CONNECTION_TIMEOUT_ACTARIS_SL7000);
        }

        public static bool IsWhiteListDownloadedRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WHITE_LIST_DOWNLOADED_RECORDS);
        }

        public static bool IsWhiteListDownloadableRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WHITE_LIST_DOWNLOADABLE_RECORDS);
        }

        public static bool IsWhiteListResetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WHITE_LIST_RESET);
        }

        public static bool IsBlackListDownloadedRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BLACK_LIST_DOWNLOADED_RECORDS);
        }

        public static bool IsBlackListDownloadableRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BLACK_LIST_DOWNLOADABLE_RECORDS);
        }

        public static bool IsBlackListResetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BLACK_LIST_RESET);
        }

        public static bool IsSigilloHWEcorSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_ECOR);
        }

        public static bool IsSigilloHwSwitch11FiorentiniExplorerMiniSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_SWITCH11_FIORENTINI_EXPLORER_MINI);
        }

        public static bool IsSigilloHwSwitch11FiorentiniExplorerPlusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_SWITCH11_FIORENTINI_EXPLORER_PLUS);
        }

        public static bool IsSigilloHWSwitchProgItronCorusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_SWITCHPROG_ITRON_CORUS);
        }

        public static bool IsSigilloHWSwitchServizioCPLEcor3Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_SWITCHSERVIZIO_CPL_ECOR3);
        }

        public static bool IsSigilloHWSwitchProgFiorentiniExplorerMiniSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_SWITCH_PROG_FIORENTINI_EXPLORER_MINI);
        }

        public static bool IsSigilloHWSwitchProgFiorentiniExplorerPlusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_SWITCH_PROG_FIORENTINI_EXPLORER_PLUS);
        }

        public static bool IsSigilloHWTastoProgTecnosystemPitagoraSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_TASTO_PROG_TECNOSYSTEM_PITAGORA);
        }

        public static bool IsSigilloHWSwitchProgTecnosystemPitagoraSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_SWITCH_PROG_TECNOSYSTEM_PITAGORA);
        }

        public static bool IsSigilloHWSwitchProgMetrixMX3000Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_SWITCH_PROG_METRIX_MX3000);
        }
        public static bool IsSigilloHWSwitchProgDedImpFcSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_SWITCH_PROG_DED_IMP_FC);
        }

        public static bool IsSigilloHwSwitchProgFastModusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_SWITCH_PROG_FAST_MODUS);
        }

        public static bool IsPHSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.P_H);
        }

        public static bool IsPSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.P);
        }

        public static bool IsPPsiSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.P_PSI);
        }

        public static bool IsQBHSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.QB_H);
        }

        public static bool IsQBSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.QB);
        }

        public static bool IsQMHSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.QM_H);
        }

        public static bool IsQMSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.QM);
        }

        public static bool IsTHSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.T_H);
        }

        public static bool IsTSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.T);
        }

        public static bool IsTCelsiusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.T_CELSIUS);
        }

        public static bool IsIMSetupSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.IM_SETUP);
        }

        public static bool IsCurrentDiagnosticsResetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CURRENT_DIAGNOSTICS_RESET);
        }

        public static bool IsDeviceStatusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.UNITS_STATUS);
        }

        public static bool IsLeakageTestDurationSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LEAKAGE_TEST_DURATION);
        }

        public static bool IsReadonlyLeakageTestDurationSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LEAKAGE_TEST_DURATION_READONLY);
        }

        public static bool IsLeakageTestFlowSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LEAKAGE_TEST_FLOW);
        }

        public static bool IsValveClosureCauseSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_CLOSURE_CAUSE);
        }

        public static bool IsValveLastClosureCauseSsmIcon250LteSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_LAST_CLOSURE_CAUSE_SSM_ICON250_LTE);
        }

        public static bool IsValveConfigurationPGVSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_CONFIGURATION_PGV_UNITS);
        }

        public static bool IsValveConfigurationPGVSsmIcon250LteSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_CONFIGURATION_PGV_FIORENTINI_SSM_ICON250_LTE);
        }

        public static bool IsValveConfigurationPGVSsmIcon250LteGen3Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_CONFIGURATION_PGV_FIORENTINI_SSM_ICON250_LTE_GEN3);
        }

        public static bool IsValveConfigurationPGVCtrF4Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_CONFIGURATION_PGV_CTR_F4);
        }

        public static bool IsValveTamperingAttemptsThresholdSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_TAMPERING_ATTEMPTS_THRESHOLD) ||
                   model.Supports(UIModelParam.VALVE_TAMPERING_ATTEMPTS_THRESHOLD_WRITE_ONLY_WITH_KEYC);
        }

        public static bool IsValveTamperingAttemptsThresholdWriteOnlyWithKeyCSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_TAMPERING_ATTEMPTS_THRESHOLD_WRITE_ONLY_WITH_KEYC);
        }

        public static bool IsItronValveConfigurationAdditionalSettingsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_CONFIGURATION_ADDITIONAL_SETTINGS_ITRON);
        }

        public static bool IsValveEnablePasswordSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_ENABLE_PASSWORD);
        }

        public static bool IsValveNumberOfDaysWithoutCommsThresholdSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD);
        }

        public static bool IsValveControlStateSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_REMOTE_CONTROL);
        }

        public static bool IsValveOutputStateSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_STATE);
        }

        public static bool IsValveManagementCplConcordiaF4Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_MANAGEMENT_CPL_CONCORDIA_F4);
        }

        public static bool IsCloseValveOutputStateWriteSupported(IDeviceModel model, string companyId, ITMSoftwareOptionsService softwareSettings)
        {
            bool isSupported = model.Supports(DeviceActivityCode.ValveStateManagement, companyId, softwareSettings);
            return isSupported && model.Supports(UIModelParam.VALVE_REMOTE_DISCONNECT);
        }

        public static bool IsOpenValveOutputStateWriteSupported(IDeviceModel model, string companyId, ITMSoftwareOptionsService softwareSettings)
        {
            bool isSupported = model.Supports(DeviceActivityCode.ValveStateManagement, companyId, softwareSettings);
            return isSupported && model.Supports(UIModelParam.VALVE_REMOTE_RECONNECT);
        }

        public static bool IsWakeUp1Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WAKE_UP1);
        }

        public static bool IsWakeUp2Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WAKE_UP2);
        }

        public static bool IsWakeUp3Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WAKE_UP3);
        }

        public static bool IsWakeUp4Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WAKE_UP4);
        }

        public static bool IsWakeUp5Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WAKE_UP5);
        }

        public static bool IsWakeUpDurationSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WAKE_UP_DURATION);
        }

        public static bool IsWakeUpRandomisationStartIntervalSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL);
        }

        public static bool IsPushScheduler1Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PUSH_SCHEDULER_1);
        }

        public static bool IsPushScheduler2Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PUSH_SCHEDULER_2);
        }

        public static bool IsPushScheduler3Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PUSH_SCHEDULER_3);
        }

        public static bool IsPushScheduler4Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PUSH_SCHEDULER_4);
        }

        public static bool IsPushSchedulerOnOpenedAndClosedValveSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PUSH_SCHEDULER_ON_OPENED_AND_CLOSED_VALVE);
        }

        public static bool IsPushSchedulerOnClosedValveSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PUSH_SCHEDULER_ON_CLOSED_VALVE);
        }

        public static bool IsPushSchedulerOnOrphanStateSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PUSH_SCHEDULER_ON_ORPHAN_STATE);
        }

        public static bool IsMDMCommunicationTest(IDeviceModel model)
        {
            return model.Supports(UIModelParam.MDM_COMMUNICATION_TEST);
        }

        public static bool IsMDMCommunicationTestGPRS(IDeviceModel model)
        {
            return model.Supports(UIModelParam.MDM_COMMUNICATION_TEST_GPRS);
        }

        public static bool IsMDMCommunicationTestGSM(IDeviceModel model)
        {
            return model.Supports(UIModelParam.MDM_COMMUNICATION_TEST_GSM);
        }

        public static bool IsMDMCommunicationTestAccessServer(IDeviceModel model)
        {
            return model.Supports(UIModelParam.MDM_COMMUNICATION_TEST_ACCESS_SERVER);
        }

        public static bool IsCommunicationBandsSetupSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.COMMUNICATION_BANDS_SETUP_FIORENTINI_SSM_ICON250_LTE);
        }

        public static bool IsVmsFiorentiniExplorerPlusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VM_S_FIORENTINI_EXPLORER_PLUS);
        }

        public static bool IsMiniEVCDSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.MINIEVCD);
        }

        public static bool IsCurrentDiagnosticsModemItronGallusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CURRENT_DIAGNOSTICS_MODEM_ITRON_GALLUS);
        }

        public static bool IsPostCardSMSDeviceActivitySupported(IDeviceModel model, string companyId, ITMSoftwareOptionsService softwareSettings)
        {
            bool isSupported = model.Supports(DeviceActivityCode.PostcardSMS, companyId, softwareSettings);
            return isSupported;
        }

        public static bool IsBatteryChangeMeterItaliaEcor4Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_METERITALIA_ECOR4);
        }

        public static bool IsBatteryChangeElgasPicoelcorSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_ELGAS_PICOELCOR);
        }

        public static bool IsBatteryChangeCplConcordiaF4Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_CPL_CONCORDIA_F4);
        }

        public static bool IsBatteryChangeDeDImpFcSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_DED_IMP_FC);
        }

        public static bool IsPulseWeightVmSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PULSE_WEIGHT_VM);
        }

        public static bool IsSizeContSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIZE_CONT);
        }

        public static bool IsCO2CTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CO2_CTR);
        }

        public static bool IsH2CTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.H2_CTR);
        }

        public static bool IsPCSCTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PCS_CTR);
        }

        public static bool IsDGasCTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DGAS_CTR);
        }

        public static bool IsSupplyControlStateSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SUPPLY_REMOTE_CONTROL);
        }

        public static bool IsSupplyOutputStateSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SUPPLY_STATE);
        }

        public static bool IsCloseSupplyOutputStateWriteSupported(IDeviceModel model, string companyId, ITMSoftwareOptionsService softwareOptions)
        {
            bool isSupported = model.Supports(DeviceActivityCode.ValveStateManagement, companyId, softwareOptions);
            return isSupported && model.Supports(UIModelParam.SUPPLY_REMOTE_DISCONNECT);
        }

        public static bool IsOpenSupplyOutputStateWriteSupported(IDeviceModel model, string companyId, ITMSoftwareOptionsService softwareOptions)
        {
            bool isSupported = model.Supports(DeviceActivityCode.ValveStateManagement, companyId, softwareOptions);
            return isSupported && model.Supports(UIModelParam.SUPPLY_REMOTE_RECONNECT);
        }

        public static bool IsPODSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.POD);
        }

        public static bool IsSupplyPointCodeSupported(IDeviceModel model)
        {
            return IsPDRSupported(model) || IsPODSupported(model);
        }

        public static bool IsImportedActiveEnergyTotalizerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.IMPORTED_ACTIVE_ENERGY_TOTALIZER);
        }

        public static bool IsExportedActiveEnergyTotalizerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.EXPORTED_ACTIVE_ENERGY_TOTALIZER);
        }

        public static bool IsImportedReactiveInductiveEnergyTotalizerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.IMPORTED_REACTIVE_INDUCTIVE_ENERGY_TOTALIZER);
        }

        public static bool IsImportedReactiveCapacitiveEnergyTotalizerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.IMPORTED_REACTIVE_CAPACITIVE_ENERGY_TOTALIZER);
        }

        public static bool IsExportedReactiveInductiveEnergyTotalizerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.EXPORTED_REACTIVE_INDUCTIVE_ENERGY_TOTALIZER);
        }

        public static bool IsExportedReactiveCapacitiveEnergyTotalizerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.EXPORTED_REACTIVE_CAPACITIVE_ENERGY_TOTALIZER);
        }

        public static bool IsImportedApparentEnergyTotalizerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.IMPORTED_APPARENT_ENERGY_TOTALIZER);
        }

        public static bool IsExportedApparentEnergyTotalizerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.EXPORTED_APPARENT_ENERGY_TOTALIZER);
        }

        public static bool IsImportedReactiveEnergyTotalizerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.IMPORTED_REACTIVE_ENERGY_TOTALIZER);
        }

        public static bool IsExportedReactiveEnergyTotalizerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.EXPORTED_REACTIVE_ENERGY_TOTALIZER);
        }

        public static bool IsReactiveInductiveEnergyTotalizerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.REACTIVE_INDUCTIVE_ENERGY_TOTALIZER);
        }

        public static bool IsReactiveCapacitiveEnergyTotalizerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.REACTIVE_CAPACITIVE_ENERGY_TOTALIZER);
        }

        public static bool IsImportedActiveEnergyL1TotalizerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.IMPORTED_ACTIVE_ENERGY_L1_TOTALIZER);
        }

        public static bool IsImportedActiveEnergyL2TotalizerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.IMPORTED_ACTIVE_ENERGY_L2_TOTALIZER);
        }

        public static bool IsImportedActiveEnergyL3TotalizerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.IMPORTED_ACTIVE_ENERGY_L3_TOTALIZER);
        }

        public static bool IsExportedActiveEnergyL1TotalizerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.EXPORTED_ACTIVE_ENERGY_L1_TOTALIZER);
        }

        public static bool IsExportedActiveEnergyL2TotalizerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.EXPORTED_ACTIVE_ENERGY_L2_TOTALIZER);
        }

        public static bool IsExportedActiveEnergyL3TotalizerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.EXPORTED_ACTIVE_ENERGY_L3_TOTALIZER);
        }

        public static bool IsHistoricalEnergyTotalizersSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.HISTORICAL_ENERGY);
        }

        public static bool IsImportedActivePeakPowerWithTimestampSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.IMPORTED_ACTIVE_PEAK_POWER_WITH_TIMESTAMP);
        }

        public static bool IsExportedActivePeakPowerWithTimestampSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.EXPORTED_ACTIVE_PEAK_POWER_WITH_TIMESTAMP);
        }

        public static bool IsImportedActivePeakPowerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.IMPORTED_ACTIVE_PEAK_POWER);
        }

        public static bool IsExportedActivePeakPowerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.EXPORTED_ACTIVE_PEAK_POWER);
        }

        public static bool IsInstantaneousActivePowerExportSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INSTANTANEOUS_ACTIVE_POWER_EXPORT);
        }

        public static bool IsInstantaneousActivePowerImportSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INSTANTANEOUS_ACTIVE_POWER_IMPORT);
        }

        public static bool IsLoadProfileSettingsISKRAMT880Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LOAD_PROFILE_SETTINGS_ISKRA);
        }

        public static bool IsLoadProfileSettingsActarisSL7000Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LOAD_PROFILE_SETTINGS_ACTARIS);
        }

        public static bool IsInstantaneousVoltageL1Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INSTANTANEOUS_VOLTAGE_L1);
        }

        public static bool IsInstantaneousVoltageL2Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INSTANTANEOUS_VOLTAGE_L2);
        }

        public static bool IsInstantaneousVoltageL3Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INSTANTANEOUS_VOLTAGE_L3);
        }

        public static bool IsInstantaneousCurrentL1Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INSTANTANEOUS_CURRENT_L1);
        }

        public static bool IsInstantaneousCurrentL2Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INSTANTANEOUS_CURRENT_L2);
        }

        public static bool IsInstantaneousCurrentL3Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INSTANTANEOUS_CURRENT_L3);
        }

        public static bool IsVoltageCurrentDisplacementL1Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L1_ANGLE_VALUE);
        }

        public static bool IsVoltageCurrentDisplacementL2Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L2_ANGLE_VALUE);
        }

        public static bool IsVoltageCurrentDisplacementL3Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L3_ANGLE_VALUE);
        }

        public static bool IsVoltageDisplacementL3L1Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VOLTAGE_DISPLACEMENT_L3L1_ANGLE_VALUE);
        }

        public static bool IsVoltageDisplacementL3L2Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VOLTAGE_DISPLACEMENT_L3L2_ANGLE_VALUE);
        }

        public static bool IsVoltageDisplacementL2L1Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VOLTAGE_DISPLACEMENT_L2L1_ANGLE_VALUE);
        }

        public static bool IsInstantaneousPowerFactorSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INSTANTANEOUS_POWER_FACTOR);
        }

        public static bool IsInstantaneousPowerFactorL1Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INSTANTANEOUS_POWER_FACTOR_L1);
        }

        public static bool IsInstantaneousPowerFactorL2Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INSTANTANEOUS_POWER_FACTOR_L2);
        }

        public static bool IsInstantaneousPowerFactorL3Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INSTANTANEOUS_POWER_FACTOR_L3);
        }

        public static bool IsLoggerSettingsCewePrometerSupported(IDeviceModel model)
        {
            return IsLoggerSettingsCewePrometerV1Supported(model)
                || IsLoggerSettingsCewePrometerV2Supported(model);
        }

        public static bool IsLoggerSettingsCewePrometerV1Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LOGGER_SETTINGS_CEWE_PROMETER_V1);
        }

        public static bool IsLoggerSettingsCewePrometerV2Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LOGGER_SETTINGS_CEWE_PROMETER_V2);
        }

        public static bool IsPowerContractEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.POWER_CONTRACT_EVENT);
        }

        public static bool IsDownloadPowerContractEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsPowerContractEventSupported(model) && model.Supports(UIModelParam.POWER_CONTRACT_EVENT_DATE_RANGE);
        }

        public static bool IsFirmwareEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FIRMWARE_EVENT);
        }

        public static bool IsDownloadFirmwareEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsFirmwareEventSupported(model) && model.Supports(UIModelParam.FIRMWARE_EVENT_DATE_RANGE);
        }

        public static bool IsSynchronizationEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SYNCHRONIZATION_EVENT);
        }

        public static bool IsDownloadSynchronizationEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsSynchronizationEventSupported(model) && model.Supports(UIModelParam.SYNCHRONIZATION_EVENT_DATE_RANGE);
        }

        public static bool IsConfigurationEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CONFIGURATION_EVENT);
        }

        public static bool IsDownloadConfigurationEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsConfigurationEventSupported(model) && model.Supports(UIModelParam.CONFIGURATION_EVENT_DATE_RANGE);
        }

        public static bool IsDisconnectControlEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DISCONNECT_CONTROL_EVENT);
        }

        public static bool IsDownloadDisconnectControlEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsDisconnectControlEventSupported(model) && model.Supports(UIModelParam.DISCONNECT_CONTROL_EVENT_DATE_RANGE);
        }

        public static bool IsPowerFailuresEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.POWER_FAILURES_EVENT);
        }

        public static bool IsDownloadPowerFailuresEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsPowerFailuresEventSupported(model) && model.Supports(UIModelParam.POWER_FAILURES_EVENT_DATE_RANGE);
        }

        public static bool IsQualityOfServicesEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.QUALITY_OF_SERVICES_EVENT);
        }

        public static bool IsDownloadQualityOfServicesEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsQualityOfServicesEventSupported(model) && model.Supports(UIModelParam.QUALITY_OF_SERVICES_EVENT_DATE_RANGE);
        }

        public static bool IsFraudEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FRAUD_EVENT);
        }

        public static bool IsDownloadFraudEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsFraudEventSupported(model) && model.Supports(UIModelParam.FRAUD_EVENT_DATE_RANGE);
        }

        public static bool IsDemandManagementEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DEMAND_MANAGEMENT_EVENT);
        }

        public static bool IsDownloadDemandManagementEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsDemandManagementEventSupported(model) && model.Supports(UIModelParam.DEMAND_MANAGEMENT_EVENT_DATE_RANGE);
        }

        public static bool IsCommonEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.COMMON_EVENT);
        }

        public static bool IsDownloadCommonEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsCommonEventSupported(model) && model.Supports(UIModelParam.COMMON_EVENT_DATE_RANGE);
        }

        public static bool IsJanzTraceLoadProfilePeriodSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.JANZ_TRACE_LOAD_PROFILE_PERIOD);
        }

        public static bool IsDailyEnergySamplesSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DAILY_ENERGY_SAMPLES);
        }

        public static bool IsEnergyTraceDownloadRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENERGY_TRACE_DOWNLOAD_RECORDS);
        }

        public static bool IsEnergyTraceDownloadRecordsWithRangeSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENERGY_TRACE_DOWNLOAD_RECORDS_WITH_RANGE);
        }

        public static bool IsEnergyBillingPeriodTotalizerDownloadRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOAD_RECORDS);
        }

        public static bool IsEnergyBillingPeriodTotalizerDownloadRecordsWithRangeSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOAD_RECORDS_WITH_RANGE);
        }

        public static bool IsEnergyBillingPeriodTotalizerDownloadedRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOADED_RECORDS);
        }

        public static bool IsNonMetrologicalEventDownloadRecordsWithRangeSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS_WITH_RANGE);
        }

        public static bool IsNonMetrologicalEventDownloadRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS);
        }

        public static bool IsNonMetrologicalEventDownloadedRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS);
        }

        public static bool AnyGmeBillingPeriodTotalizerSupported(IDeviceModel model)
        {
            return IsEnergyBillingPeriodTotalizerDownloadRecordsSupported(model)
                || IsEnergyBillingPeriodTotalizerDownloadRecordsWithRangeSupported(model);
        }

        public static bool IsEnergyTraceDownloadedRecordsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENERGY_TRACE_DOWNLOADED_RECORDS);
        }

        public static bool IsModemNetworkStatusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.MODEM_NETWORK_STATUS);
        }

        public static bool IsModemStatusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.MODEM_STATUS);
        }

        public static bool IsPP4ModemStatusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PP4_MODEM_STATUS);
        }

        public static bool IsNetworkStatusOrphanStateSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NETWORK_STATUS_ORPHAN_STATE);
        }

        public static bool IsPPNetworkCommunicationStatusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PP_NETWORK_COMMUNICATION_STATUS);
        }

        public static bool IsPPNetworkCommunicationStatusForFiorentiniSsmIcon250LteSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PP_NETWORK_COMMUNICATION_STATUS_FIORENTINI_SSM_ICON_250_LTE);
        }

        public static bool IsNetworkStatusCommunicationSessionSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NETWORK_STATUS_COMMUNICATION_SESSION);
        }

        public static bool IsNetworkStatusStrategySupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NETWORK_STATUS_STRATEGY);
        }

        public static bool IsRadioSignalQualitySupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.RADIO_SIGNAL_QUALITY);
        }

        public static bool IsInternalIPSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INTERNAL_IP);
        }

        public static bool IsInternalPortSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INTERNAL_PORT);
        }

        public static bool IsJANZInternalIPPortSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.JANZ_INTERNAL_IP_PORT);
        }

        public static bool IsDevicePasswordSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DEVICE_PASSWORD);
        }

        public static bool IsLteRsrqSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LTE_RSRQ);
        }

        public static bool IsLteRsrpSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LTE_RSRP);
        }

        public static bool IsLteEclSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LTE_ECL);
        }

        public static bool IsSacCommunicationTestWithCommunicationParametersSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SAC_COMM_TEST_WITH_COMMUNICATION_PARAMETERS);
        }

        public static bool IsSacCommunicationTestFiorentiniSsmIcon250LteSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SAC_COMM_TEST_FIORENTINI_SSM_ICON250_LTE);
        }

        public static bool IsSacCommunicationTestMetersitDnGprsDlmsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SAC_COMM_TEST_METERSIT_GPRS_DLMS);
        }

        public static bool IsGasPressureThresholdsFiorentiniSsmIcon250LteSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.GAS_PRESSURE_THRESHOLDS_FIORENTINI_SSM_ICON250_LTE);
        }

        public static bool IsFlowratePressureThresholdsFiorentiniSsmIcon250LteSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FLOWRATE_PRESSURE_THRESHOLDS_FIORENTINI_SSM_ICON250_LTE);
        }

        public static bool IsRemoteCommunicationActivationDateFiorentiniSsmIcon250LteSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.REMOTE_COMMUNICATION_ACTIVATION_DATE_FIORENTINI_SSM_ICON250_LTE);
        }

        public static bool IsDeviceSecurityKeysChangeSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DEVICE_SECURITY_KEYS_CHANGE);
        }

        public static bool IsMonitoringCommunicationDataSupported(IDeviceModel model, DeviceActivityCode activityCode)
        {
            return activityCode == DeviceActivityCode.CommunicationTest
                && model.Supports(UIModelParam.MONITORING_COMMUNICATION_DATA);
        }

        public static bool IsResultDetailMessageForCommunicationTestSupported(IDeviceModel model, DeviceActivityCode activityCode)
        {
            return activityCode == DeviceActivityCode.CommunicationTest
                && model.Supports(UIModelParam.RESULT_DETAIL_MESSAGE);
        }

        public static bool IsResultDetailMessageFiorentiniHmIconNbioTForCommunicationTestSupported(IDeviceModel model, DeviceActivityCode activityCode)
        {
            return activityCode == DeviceActivityCode.CommunicationTest
                && model.Supports(UIModelParam.RESULT_DETAIL_MESSAGE_FIORENTINI_HM_ICON_NBIOT);
        }

        public static bool IsWarningEnsureOpticalPortIsReadySupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WARNING_ENSURE_OPTICAL_PORT_IS_READY);
        }

        public static bool IsWarningBatteryChangeNoOperationNeededSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WARNING_BATTERY_CHANGE_NO_OPERATION_NEEDED);
        }

        public static bool IsWarningStatusNcDependentMetrixMX3000Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WARNING_STATUS_NC_DEPENDENT_SEQUENCE_MX3000);
        }

        public static bool IsLdnUIBoardSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LDN_UI_BOARD);
        }

        public static bool IsDNSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DN);
        }

        public static bool IsFlowSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FLOW);
        }

        public static bool IsInstantaneousFlowWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INSTANTANEOUS_FLOW_WATER);
        }

        public static bool IsAirTemperatureSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.AIR_TEMPERATURE);
        }

        public static bool IsWaterTemperatureSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WATER_TEMPERATURE);
        }

        public static bool IsIstantaneousTotalizerWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ISTANTANEOUS_TOTALIZER_WATER);
        }

        public static bool IsInverseFlowTotalizerWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INVERSE_FLOW_TOTALIZER_WATER);
        }

        public static bool IsLeakageEventStartDateWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LEAKAGE_EVENT_START_DATE_WATER);
        }

        public static bool IsLeakageEventEndDateWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LEAKAGE_EVENT_END_DATE_WATER);
        }

        public static bool IsLeakageThresholdWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LEAKAGE_THRESHLOD_WATER);
        }

        public static bool IsBurstEventStartDateWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BURST_EVENT_START_DATE_WATER);
        }

        public static bool IsBurstEventEndDateWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BURST_EVENT_END_DATE_WATER);
        }

        public static bool IsOverflowEventStartDateWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.OVERFLOW_EVENT_START_DATE_WATER);
        }

        public static bool IsOverflowEventEndDateWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.OVERFLOW_EVENT_END_DATE_WATER);
        }

        public static bool IsInverseFluxEventStartDateWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INVERSE_FLUX_EVENT_START_DATE_WATER);
        }

        public static bool IsInverseFluxEventEndDateWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INVERSE_FLUX_EVENT_END_DATE_WATER);
        }

        public static bool IsInverseFluxThresholdWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INVERSE_FLUX_THRESHLOD_WATER);
        }

        public static bool IsBatteryEventStartDateWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_EVENT_START_DATE_WATER);
        }

        public static bool IsTamperingEventStartDateWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TAMPERING_EVENT_START_DATE_WATER);
        }

        public static bool IsTamperingEventEndDateWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TAMPERING_EVENT_END_DATE_WATER);
        }

        public static bool IsIceEventStartDateWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ICE_EVENT_START_DATE_WATER);
        }

        public static bool IsReverseInstallationEventStartDateWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.REVERSE_INSTALLATION_EVENT_START_DATE_WATER);
        }

        public static bool IsReverseInstallationEventEndDateWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.REVERSE_INSTALLATION_EVENT_END_DATE_WATER);
        }

        public static bool IsZeroConsumptionEventStartDateWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ZERO_CONSUMPTION_EVENT_START_DATE_WATER);
        }

        public static bool IsZeroConsumptionEventEndDateWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ZERO_CONSUMPTION_EVENT_END_DATE_WATER);
        }

        public static bool IsDisplayDataVisualizationWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DISPLAY_DATA_VISUALIZATION_WATER);
        }

        public static bool IsValveAllowedDailyConsumptionWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_ALLOWED_DAILY_CONSUMPTION_WATER);
        }

        public static bool IsValveLimitationDaysRemainingWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_LIMITATION_DAYS_REMAINING_WATER);
        }

        public static bool IsCurrentDiagnosticFiorentiniWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CURRENT_DIAGNOSTICS_FIORENTINI_AQUO);
        }

        public static bool IsValveDecalitersLimitWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_DECALITERS_LIMIT_WATER);
        }

        public static bool IsValveRemainingDaysLimitWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_REMAINING_DAYS_LIMIT_WATER);
        }

        public static bool IsPushFiorentiniWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PUSH_FIORENTINI_AQUO);
        }

        public static bool IsWMBusRadioModuleSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENABLE_RADIO_SIGNAL_MBUS_AQUO_LORA);
        }

        public static bool IsWMBusTransmissionSetupSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WMBUS_TRASMISSIONS_SETUP_AQUO_LORA);
        }

        public static bool IsLoraRadioSignalSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENABLE_RADIO_SIGNAL_LORA);
        }

        public static bool IsLoraSpreadingFactorSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENABLE_SPREADING_FACTOR_LORA);
        }

        public static bool IsLoraHourlyDataTransmissionSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENABLE_HOURLY_DATA_TRANSMISSION_LORA);
        }

        public static bool IsLoraDailyTransmissionsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DAILY_TRASMISSIONS_LORA);
        }

        public static bool IsLoRaRssiSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.RSSI_LORA);
        }

        public static bool IsLoRaSpreadingFactorInfoSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SPREADING_FACTOR_LORA);
        }

        public static bool IsCommunicationInsideInstallationSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.COMMUNICATION_INSIDE_INSTALLATION);
        }

        public static bool IsFreezingThresholdSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FREEZING_THRESHOLD_WATER);
        }

        public static bool IsNightConsumptionThresholdSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NIGHT_CONSUMPTION_THRESHOLD_WATER);
        }

        public static bool IsNightConsumptionStartHourSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NIGHT_CONSUMPTION_START_HOUR_WATER);
        }

        public static bool IsNightConsumptionEndHourSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NIGHT_CONSUMPTION_END_HOUR_WATER);
        }

        public static bool IsNightConsumptionRemainingDaysOfLimitationSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NIGHT_CONSUMPTION_REMAINING_DAYS_OF_LIMITATION_WATER);
        }

        public static bool IsHourlyConsumptionThresholdSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.HOURLY_CONSUMPTION_THRESHOLD_WATER);
        }

        public static bool IsZeroConsumptionThresholdSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ZERO_CONSUMPTION_THRESHOLD_WATER);
        }

        public static bool IsZeroConsumptionDaysSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ZERO_CONSUMPTION_DAYS_WATER);
        }

        public static bool IsNBIoTConfigWaterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NBIOT_CONFIG_WATER);
        }

        public static bool IsPushFiorentiniAquoWithParametersSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PUSH_FIORENTINI_AQUO_WITH_PARAMETERS);
        }

        public static bool IsForceRadioOnSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FORCE_RADIO_ON);
        }

        public static bool IsForceLoraJoinSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FORCE_LORA_JOIN);
        }

        public static bool IsDailyTotalizerTemplateFiorentiniSsmIcon250LteSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DAILY_TOTALIZER_TEMPLATE_FIORENTINI_SSM_ICON250_LTE);
        }

        public static bool IsEventBufferFullUiIgnoreSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.IS_EVENT_BUFFER_FULL_UI_IGNORE);
        }
    }
}
