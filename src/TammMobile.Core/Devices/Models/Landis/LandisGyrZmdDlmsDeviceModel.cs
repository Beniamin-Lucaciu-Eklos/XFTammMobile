using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace TammMobile.Core.Devices
{
    public class LandisGyrZmdDlmsDeviceModel : DeviceModel
    {
        public LandisGyrZmdDlmsDeviceModel()
            : base(MdmServiceKind.Electric,
                  TMManufacturer.LANDISGYR,
                  DeviceModelKind.LandisGyrZmdDlms,
                  TammMobileDeviceKind.GdMEnergy,
                  DeviceModelVersionKind.Undefined,
                  TammMobileDeviceProtocolKind.Dlms,
                  ProtocolVersion.DLMS_LLSCP_LANDISGYR,
                  MdmSecurityKeyKind.Password.EnvelopInArray(),
                  CommunicationProfile.Gprs,
                    new TammDeviceFieldModelParam[]
                    {
                        TammDeviceFieldModelParam.SHORT_NAME_MAP,
                        TammDeviceFieldModelParam.LDN,
                        TammDeviceFieldModelParam.FW,
                        TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                        //ModelParam.AUTO_DLS,
                        TammDeviceFieldModelParam.ENERGY_INSTANTANEOUS,
                        TammDeviceFieldModelParam.IMPORTED_ACTIVE_ENERGY_TOTALIZER,
                        TammDeviceFieldModelParam.DEMAND_ACTIVE_ENERGY_IMPORT_SCALER,
                        TammDeviceFieldModelParam.TOTAL_ACTIVE_ENERGY_IMPORT_SCALER,
                        TammDeviceFieldModelParam.MAX_ACTIVE_ENERGY_IMPORT_SCALER,
                        TammDeviceFieldModelParam.EXPORTED_ACTIVE_ENERGY_TOTALIZER,
                        TammDeviceFieldModelParam.EXPORTED_REACTIVE_ENERGY_TOTALIZER,
                        TammDeviceFieldModelParam.IMPORTED_REACTIVE_ENERGY_TOTALIZER,
                        TammDeviceFieldModelParam.IMPORTED_REACTIVE_INDUCTIVE_ENERGY,
                        TammDeviceFieldModelParam.IMPORTED_REACTIVE_CAPACITIVE_ENERGY,
                        TammDeviceFieldModelParam.EXPORTED_REACTIVE_INDUCTIVE_ENERGY,
                        TammDeviceFieldModelParam.EXPORTED_REACTIVE_CAPACITIVE_ENERGY,
                        TammDeviceFieldModelParam.IMPORTED_ACTIVE_PEAK_POWER,
                        TammDeviceFieldModelParam.EXPORTED_ACTIVE_PEAK_POWER,
                        TammDeviceFieldModelParam.VOLTAGE_L1_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_L2_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_L3_INSTANTANEOUS,
                        TammDeviceFieldModelParam.CURRENT_L1_INSTANTANEOUS,
                        TammDeviceFieldModelParam.CURRENT_L2_INSTANTANEOUS,
                        TammDeviceFieldModelParam.CURRENT_L3_INSTANTANEOUS,
                        TammDeviceFieldModelParam.POWER_FACTOR_L1_INSTANTANEOUS,
                        TammDeviceFieldModelParam.POWER_FACTOR_L2_INSTANTANEOUS,
                        TammDeviceFieldModelParam.POWER_FACTOR_L3_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L1_ANGLE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L2_ANGLE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L3_ANGLE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_DISPLACEMENT_L3L1_ANGLE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_DISPLACEMENT_L3L2_ANGLE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_DISPLACEMENT_L2L1_ANGLE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.ENERGY_TRACE_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                    },
                    new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.SN),
                        new UIModelParamInfo(UIModelParam.FW),
                        new UIModelParamInfo(UIModelParam.CLOCK_DATE_TIME),
                        //new UIModelParamInfo(UIModelParam.AUTO_DLS),
                        new UIModelParamInfo(UIModelParam.IMPORTED_ACTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.EXPORTED_ACTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.IMPORTED_REACTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.EXPORTED_REACTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.IMPORTED_REACTIVE_INDUCTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.IMPORTED_REACTIVE_CAPACITIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.EXPORTED_REACTIVE_INDUCTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.EXPORTED_REACTIVE_CAPACITIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.IMPORTED_ACTIVE_PEAK_POWER),
                        new UIModelParamInfo(UIModelParam.EXPORTED_ACTIVE_PEAK_POWER),
                        new UIModelParamInfo(UIModelParam.INSTANTANEOUS_VOLTAGE_L1),
                        new UIModelParamInfo(UIModelParam.INSTANTANEOUS_VOLTAGE_L2),
                        new UIModelParamInfo(UIModelParam.INSTANTANEOUS_VOLTAGE_L3),
                        new UIModelParamInfo(UIModelParam.INSTANTANEOUS_CURRENT_L1),
                        new UIModelParamInfo(UIModelParam.INSTANTANEOUS_CURRENT_L2),
                        new UIModelParamInfo(UIModelParam.INSTANTANEOUS_CURRENT_L3),
                        new UIModelParamInfo(UIModelParam.INSTANTANEOUS_POWER_FACTOR_L1),
                        new UIModelParamInfo(UIModelParam.INSTANTANEOUS_POWER_FACTOR_L2),
                        new UIModelParamInfo(UIModelParam.INSTANTANEOUS_POWER_FACTOR_L3),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L1_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L2_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L3_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_DISPLACEMENT_L3L1_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_DISPLACEMENT_L3L2_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_DISPLACEMENT_L2L1_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_DISPLACEMENT_L3L1_L3L2_L2L1_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.PHASE_ANGLE_L3L1_L3L2_L2L1_INSTANTANEOUS),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L1_L2_L3_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.PHASE_SEQUENCE_ORDER_FROM_PHASE_ANGLE_L3L1_L3L2_L2L1),

                        new UIModelParamInfo(UIModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOAD_RECORDS),
                        new UIModelParamInfo(UIModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOADED_RECORDS),
                        //new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS_WITH_RANGE),
                        //new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                        new UIModelParamInfo(UIModelParam.ENERGY_TRACE_DOWNLOAD_RECORDS_WITH_RANGE),
                        new UIModelParamInfo(UIModelParam.ENERGY_TRACE_DOWNLOADED_RECORDS),

                        new UIModelParamInfo(UIModelParam.MDM_COMMUNICATION_TEST),
                        new UIModelParamInfo(UIModelParam.MDM_COMMUNICATION_TEST_GPRS),
                        new UIModelParamInfo(UIModelParam.MDM_COMMUNICATION_TEST_GSM),
                        new UIModelParamInfo(UIModelParam.MDM_COMMUNICATION_TEST_ACCESS_SERVER),

                        new UIModelParamInfo(UIModelParam.DEVICE_PASSWORD)
                    },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_IDENTIFICATION,
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_METER_EE_DLMS,
                        SequenceModelParam.SEQUENCE_INSTALLATION_LANDISGYR_EE_DLMS,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_METER_EE_DLMS,
                        SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_EE_DLMS,
                        SequenceModelParam.SEQUENCE_TRACE_PROFILE_DOWNLOAD_LANDIS_EE_DLMS,
                        SequenceModelParam.SEQUENCE_MONTLY_BILLING_PROFILE_DOWNLOAD_LANDIS_EE_DLMS,
                        SequenceModelParam.SEQUENCE_LOGBOOK_EVENTS_DOWNLOAD_LANDIS_EE_DLMS
                    },
                    new DeviceActivityCode[]
                    {
                        DeviceActivityCode.ReadDiagnostics,
                        DeviceActivityCode.Installation,
                        DeviceActivityCode.DataReadings,
                        DeviceActivityCode.CommunicationManagement,
                    },
                    TMSwFeatureCodes.Model_LandisGyrZmdDlms_X809,
                    new Calibro[]
                    {
                    },
                    new CcaCiaAssociations[]
                    {
                    },
                    KnownDeviceModels.ManufacturerLandisGyr)
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForIecModeEAndDlmsEEMediumAndHighVoltageGmeDevice);

            SupportsShortName = true;

            User0Password = KnownDeviceModels.LandisGyrZMDDefaultPassword;

            CommParameters.BaudRates = new uint[] { 9600 };
            CommParameters.SkipReleaseAssociation = true;

            CommParameters.LongOperationResponseTimeout = TimeSpan.FromMinutes(GMEDefaultLongOperationResponseTimeout);

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
            Manufacturer = KnownDeviceModels.ManufacturerLandisGyr;
        }
    }
}
