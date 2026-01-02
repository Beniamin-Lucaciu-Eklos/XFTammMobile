using System;
using TammMobile.Comm.Ctr;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Comm.Fiorentini.Nfc.Layers;
using TammMobile.Comm.IEC21;
using TammMobile.Comm.Tasks.Ctr;
using TammMobile.Comm.Tasks.Ctr.Fiorentini;
using TammMobile.Comm.Tasks.Dlms;
using TammMobile.Comm.Tasks.Dlms.LLSCP.ItronGallus;
using TammMobile.Comm.Tasks.Dlms.LLSCP.ItronRF1sVG;
using TammMobile.Comm.Tasks.Dlms.LLSCP.WaterTech;
using TammMobile.Comm.Tasks.Dlms.Meter;
using TammMobile.Comm.Tasks.Dlms.Readings.Totalizers;
using TammMobile.Comm.Tasks.Dlms.UniTS;
using TammMobile.Comm.Tasks.Dlms.UniTS.Gateway;
using TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Aem;
using TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Fiorentini;
using TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Itron;
using TammMobile.Comm.Tasks.Dlms.UniTS.Meter.LandisGyr;
using TammMobile.Comm.Tasks.Dlms.UniTS.Meter.MeterItalia;
using TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Metersit;
using TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Samgas;
using TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Siconia;
using TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Zenner;
using TammMobile.Comm.Tasks.Enel;
using TammMobile.Comm.Tasks.IEC21;
using TammMobile.Comm.Tasks.IEC21.Metersit;
using TammMobile.Comm.Tasks.Nfc;
using TammMobile.Comm.Tasks.Nfc.Fiorentini;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Tap;

namespace TammMobile.Comm.Device
{
    public static class DeviceActivityTaskFactory
    {
        public static IDeviceTask CreateForPing(IDeviceActivity activity, IDeviceAdapter adapter)
        {
            switch (adapter.Device.Model.Protocol)
            {
                case TammMobileDeviceProtocolKind.Dlms:
                    return new PingDeviceForDlmsActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter));

                case TammMobileDeviceProtocolKind.Iec:
                    return new PingDeviceForIEC21ActivityTask(DeviceAdapterFactory.Unbox<IEC21DeviceAdapter>(adapter), activity);

                default:
                    throw new NotImplementedException($"Protocol: {adapter.Device.Model.Protocol}");
            }
        }

        public static IDeviceTask CreateForIdentifying(IDeviceAdapter adapter)
        {
            switch (adapter.Protocol)
            {
                case TammMobileDeviceProtocolKind.EnelSmpr:
                    return new IdentifyDeviceForEnelActivityTask(DeviceAdapterFactory.Unbox<SMPRDeviceAdapter>(adapter));

                case TammMobileDeviceProtocolKind.Dlms:
                    return new IdentifyDeviceForDlmsActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter));

                case TammMobileDeviceProtocolKind.Iec:
                    if (adapter.Device.Model.Supports(SequenceModelParam.SEQUENCE_IDENTIFICATION_METERSIT_IEC))
                        return new IdentifyDeviceForIEC21MetersitActivityTask(DeviceAdapterFactory.Unbox<IEC21DeviceAdapter>(adapter));
                    else
                        return new IdentifyDeviceForIEC21ActivityTask(DeviceAdapterFactory.Unbox<IEC21DeviceAdapter>(adapter));

                case TammMobileDeviceProtocolKind.FiorentiniNfc:
                    return new IdentifyDeviceForFiorentiniNfcActivityTask(DeviceAdapterFactory.Unbox<FiorentiniNfcDeviceAdapter>(adapter));

                //case TammMobileDeviceProtocolKind.MODBUS:
                //    return new IdentifyDeviceForFIOActivityTask(DeviceAdapterFactory.Unbox<ModbusDeviceAdapter>(adapter));

                case TammMobileDeviceProtocolKind.Ctr:
                    return new IdentifyDeviceForCtrActivityTask(DeviceAdapterFactory.Unbox<CtrDeviceAdapter>(adapter));

                //case TammMobileDeviceProtocolKind.ENIGMA:
                //    return new IdentifyDeviceForEnigmaActivityTask(DeviceAdapterFactory.Unbox<EnigmaDeviceAdapter>(adapter));

                default:
                    throw new NotImplementedException($"Protocol: {adapter.Protocol}");
            }
        }

        public static IDeviceTask CreateForReadingFirmwareOrDefault(IDeviceActivity activity, IDeviceAdapter adapter)
        {
            switch (adapter.Protocol)
            {
                case TammMobileDeviceProtocolKind.Dlms:
                    return new ReadFirmwareForDlmsTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity);
                case TammMobileDeviceProtocolKind.Iec:
                    return new ReadFirmwareForIEC21ActivityTask(DeviceAdapterFactory.Unbox<IEC21DeviceAdapter>(adapter), activity);
                default:
                    return null;
            }
        }

        public static IDeviceTask CreateForCommunicationTestOrDefault(IDeviceActivity activity, IDeviceAdapter adapter, bool isCritical)
        {
            IDeviceTask taskActivity = null;

            switch (activity.Device.Model.Protocol)
            {
                case TammMobileDeviceProtocolKind.Dlms:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_SAMGAS_GSM_DIGICOM_GATEWAY_DLMS_UNITS))
                        taskActivity = new SacCommunicationTestForSamgasGSMDigicomGatewayDLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_SAMGAS_NBIOT_GEN2_DLMS_UNITS))
                        taskActivity = new SacCommunicationTestForSamgasNBIoTGen2DLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_SAMGAS_NBIOT_GEN3_DLMS_UNITS))
                        taskActivity = new SacCommunicationTestForSamgasNBIoTGen3DLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_FIORENTINI_SSM_ICON250_DLMS_UNITS))
                        taskActivity = new SacCommunicationTestForFiorentiniSSMIcon250LteDLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_ITRON_GALLUS_CELL))
                        taskActivity = new SacCommunicationTestForItronGallusCellDLMSLLSCPActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_FIORENTINI_NBIOT_DLMS_UNITS))
                        taskActivity = new SacCommunicationTestForFiorentiniNBIoTDLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_START_DLMS_UNITS))
                        taskActivity = new SacCommunicationTestStartForDLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_FIORENTINI_HME_GSM_DLMS_UNITS))
                        taskActivity = new SacCommunicationTestForFiorentiniHMEGsmDLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_METERITALIA_DLMS_UNITS))
                        taskActivity = new SacCommunicationTestForMeterItaliaDLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_METERITALIA_250801_OR_LATEST))
                        taskActivity = new SacCommunicationTestForMeterItaliaFW250801OrLatestActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_SICONIA_NBIOT_DLMS_UNITS))
                        taskActivity = new SacCommunicationTestForSiconiaNBIoTDLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_GSM_DLMS_UNITS))
                        taskActivity = new SacCommunicationTestForGsmUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_ZENNER_GSM_OR_NBIOT_DLMS_UNITS))
                        taskActivity = new SacCommunicationTestForZennerGsmOrNBIoTDLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_WATERTECH_WTGS))
                        taskActivity = new SacCommunicationTestForWaterTechWtgsActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_NBIOT_DLMS_UNITS))
                        taskActivity = new SacCommunicationTestForNBIoTDLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);
                    break;

                case TammMobileDeviceProtocolKind.Ctr:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_CTR))
                        taskActivity = new SacCommunicationTestForCtrActivityTask(DeviceAdapterFactory.Unbox<CtrDeviceAdapter>(adapter), activity, isCritical);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_FIORENTINI_EXPLORER))
                        taskActivity = new SacCommunicationTestForFiorentiniExplorerActivityTask(DeviceAdapterFactory.Unbox<CtrDeviceAdapter>(adapter), activity, isCritical);
                    //else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_WITH_ONLY_MDM_CHECK_CTR))
                    //    taskActivityCtr = new SacCommunicationTestwithonlymdmcheckforctractivitytask(DeviceAdapterFactory.Unbox<CtrDeviceAdapter>(adapter), activity, isCritical);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_START_CTR))
                        taskActivity = new SacCommunicationTestStartForCtrActivityTask(DeviceAdapterFactory.Unbox<CtrDeviceAdapter>(adapter), activity, isCritical);

                    break;

                    //case TammMobileDeviceProtocolKind.MODBUS:
                    //    taskActivity = new SacCommunicationTestForMiniDLActivityTask(DeviceAdapterFactory.Unbox<ModbusDeviceAdapter>(adapter), activity, isCritical);
                    //    break;
            }

            return taskActivity;
        }

        public static IDeviceTask CreateForAffiliationOrDefault(IDeviceActivity activity, IDeviceAdapter adapter, bool isCritical)
        {
            IDeviceTask taskActivity = null;

            switch (activity.Device.Model.Protocol)
            {
                case TammMobileDeviceProtocolKind.Dlms:
                    DLMSDeviceAdapter adrDlms = DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter);

                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_AFFILIATION_SAMGAS_169_DLMS_UNITS))
                        taskActivity = new TMDeviceAffiliationForSamgas169DLMSUniTSActivityTask(adrDlms, activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_AFFILIATION_LANDISGYR_169_DLMS_UNITS))
                        taskActivity = new TMDeviceAffiliationForLandisGyr169DLMSUniTSActivityTask(adrDlms, activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_AFFILIATION_METERITALIA_EF4EG4_DLMS_UNITS))
                        taskActivity = new DeviceAffiliationForMeteritalia169DLMSUniTSActivityTask(adrDlms, activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_AFFILIATION_ITRON_GALLUS_NET_DLMS_UNITS))
                        taskActivity = new DeviceAffiliationForItronGallusNetDLMSUniTSActivityTask(adrDlms, activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_AFFILIATION_AEM_169_DLMS_UNITS))
                        taskActivity = new DeviceAffiliationForAemEus169DLMSUniTSActivityTask(adrDlms, activity, isCritical);

                    break;
            }

            return taskActivity;
        }

        public static IDeviceTask Create(IDeviceActivity activity, IDeviceAdapter adapter)
        {
            IDeviceTask taskActivity;

            switch (activity.Device.Model.Protocol)
            {
                case TammMobileDeviceProtocolKind.EnelSmpr:
                    taskActivity = CreateTaskForEnel(activity, DeviceAdapterFactory.Unbox<SMPRDeviceAdapter>(adapter));
                    break;

                case TammMobileDeviceProtocolKind.Dlms:
                    taskActivity = CreateTaskForDLMS(activity, DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter));
                    break;

                case TammMobileDeviceProtocolKind.Iec:
                    taskActivity = CreateTaskForIEC21(activity, DeviceAdapterFactory.Unbox<IEC21DeviceAdapter>(adapter));
                    break;

                case TammMobileDeviceProtocolKind.FiorentiniNfc:
                    taskActivity = CreateTaskForWater(activity, DeviceAdapterFactory.Unbox<FiorentiniNfcDeviceAdapter>(adapter));
                    break;

                //case TammMobileDeviceProtocolKind.MODBUS:
                //    taskActivity = CreateTaskForModbus(activity, DeviceAdapterFactory.Unbox<ModbusDeviceAdapter>(adapter));
                //    break;

                case TammMobileDeviceProtocolKind.Ctr:
                    taskActivity = CreateTaskForCtr(activity, DeviceAdapterFactory.Unbox<CtrDeviceAdapter>(adapter));
                    break;

                //case TammMobileDeviceProtocolKind.ENIGMA:
                //    taskActivity = CreateTaskForEnigma(activity, DeviceAdapterFactory.Unbox<EnigmaDeviceAdapter>(adapter));
                //    break;

                default:
                    throw new NotImplementedException("Protocol " + activity.Device.Model.Protocol.ToString());
            }

            return taskActivity;
        }

        private static IDeviceTask CreateTaskForCtr(IDeviceActivity activity, CtrDeviceAdapter adapter)
        {
            IDeviceTask taskActivity = null;

            switch (activity.Code)
            {
                case DeviceActivityCode.ReadDiagnostics:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_CTR))
                        taskActivity = new ReadDeviceContentForCtrActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.AdvancedSettings:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_CTR))
                        taskActivity = new AdvancedSettingsForCtrActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.BatteryChange:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_BATTERY_CHANGE_CTR))
                        taskActivity = new BatteryChangeForCtrActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_BATTERY_CHANGE_FIORENTINI_HM_CTR))
                        taskActivity = new BatteryChangeForFiorentiniHMActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.CommunicationManagement:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_CTR))
                        taskActivity = new CommunicationManagementForCtrActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.FirmwareUpdate:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_CTR))
                        taskActivity = new FirmwareUpdateForCtrActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.DataReadings:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_CTR))
                        taskActivity = new HistoricalDataDownloadForCtrActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.Installation:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_CTR))
                        taskActivity = new InstallationForCtrActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.CommunicationTest:
                    taskActivity = CreateForCommunicationTestOrDefault(activity, adapter, false);
                    if (taskActivity is null)
                        throw new NotImplementedException("DeviceActivityCode.CommunicationTest not implemented");
                    break;

                case DeviceActivityCode.DiagnosticsReset:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_CTR))
                        taskActivity = new ResetDiagnosticsForCtrActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.VolumesAlignment:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VOLUMES_ALIGNMENT_CTR))
                        taskActivity = new VolumesAlignmentForCtrActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VOLUMES_ALIGNMENT_METERITALIA_ECOR4))
                        taskActivity = new VolumesAlignmentForMeterItaliaEcor4ActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.ValveManagement:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_CTR))
                        taskActivity = new ValveConfigurationForCtrActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.ValveStateManagement:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_CTR))
                        taskActivity = new ValveStateManagementForCtrActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException("DeviceActivityCode.ValveStateManagement not implemented");
                    break;
                default:
                    throw new NotImplementedException("Not implemented Code: " + activity.Code.ToString());
            }

            return taskActivity;
        }

        private static IDeviceTask CreateTaskForEnel(IDeviceActivity activity, SMPRDeviceAdapter adapter)
        {
            IDeviceTask taskActivity = null;

            switch (activity.Code)
            {
                default:
                    taskActivity = new ReadDeviceContentForEnelActivityTask(adapter, activity);
                    break;
            }

            return taskActivity;
        }

        private static IDeviceTask CreateTaskForDLMS(IDeviceActivity activity, DLMSDeviceAdapter adapter)
        {
            IDeviceTask taskActivity = null;

            switch (activity.Code)
            {
                case DeviceActivityCode.ReadDiagnostics:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS))
                        taskActivity = new ReadDeviceContentForDLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_METER_DLMS))
                        taskActivity = new ReadDeviceContentForMeterDLMSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_METER_EE_DLMS))
                        taskActivity = new ReadDeviceContentForMeterEEDLMSActivityTask(adapter, activity);

                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.Installation:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS))
                        taskActivity = new InstallationForDLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_METER_DLMS))
                        taskActivity = new InstallationForMeterDLMSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_ITRON_GALLUS_SVG_DLMS))
                        taskActivity = new InstallationForItronGallusSVGActivityTask(adapter, activity);

                    //TMBL [CR] fondere insieme i task per GME?
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_ISKRA_MT880_EE_DLMS))
                        taskActivity = new InstallationForIskraEEDLMSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_ACTARIS_EE_DLMS))
                        taskActivity = new InstallationForActarisEEDLMSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_LANDISGYR_EE_DLMS))
                        taskActivity = new InstallationForLandisGyrEEDLMSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_EMH_EE_DLMS))
                        taskActivity = new InstallationForEmhEEDLMSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_METERSIT_NBIOT_DLMS))
                        taskActivity = new InstallationForMetersitDnNBIoTActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.PushData:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_PUSH_DATA_DLMS_UNITS))
                        taskActivity = new PM1PushSetupForDLMSUniTSActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.CommunicationManagement:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DLMS_UNITS))
                        taskActivity = new CommunicationManagementForDLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_METER_DLMS))
                        taskActivity = new CommunicationManagementForMeterDLMSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_METER_EE_DLMS))
                        taskActivity = new CommunicationManagementForMeterEEDLMSActivityTask(adapter, activity);

                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.ValveManagement:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS))
                        taskActivity = new ValveConfigurationForDLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_FOR_FIORENTINI_SSM_ICON250_DLMS_UNITS))
                        taskActivity = new ValveConfigurationForFiorentiniIcon250LteDLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_FOR_FIORENTINI_SSM_ICON250_GEN3_DLMS_UNITS))
                        taskActivity = new ValveConfigurationForFiorentiniIcon250LteGen3DLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_METER_DLMS))
                        taskActivity = new ValveConfigurationForMeterDLMSActivityTask(adapter, activity);

                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.LeakageTest:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_LEAKAGE_TEST_DLMS_UNITS))
                        taskActivity = new LeakageTestForDLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_LEAKAGE_TEST_METER_DLMS))
                        taskActivity = new LeakageTestForMeterDLMSActivityTask(adapter, activity);

                    else
                        throw new NotImplementedException("DeviceActivityCode.ValveLeakageTest not implemented");
                    break;

                case DeviceActivityCode.ValveStateManagement:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS))
                        taskActivity = new ValveStateManagementForDLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_METER_DLMS))
                        taskActivity = new ValveStateManagementForMeterDLMSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_METER_EE_DLMS))
                        taskActivity = new ValveStateManagementForMeterEEDLMSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_METERSIT_DN_GPRS_NBIOT))
                        taskActivity = new ValveStateManagementForMetersitDnGprsActivityTask(adapter, activity);

                    else
                        throw new NotImplementedException("DeviceActivityCode.ValveStateManagement not implemented");
                    break;

                case DeviceActivityCode.AlarmManagement:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_ALARM_MASK_CONFIGURATION_FOR_FIORENTINI_SSM_ICON250_DLMS_UNITS))
                        taskActivity = new AlarmMaskConfigurationForFiorentiniIcon250LteActivityTask(adapter, activity);
                    break;

                case DeviceActivityCode.DiagnosticsReset:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS))
                        taskActivity = new ResetDiagnosticsForDLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_METER_DLMS))
                        taskActivity = new ResetDiagnosticsForMeterDLMSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_METERSIT_DN))
                        taskActivity = new ResetDiagnosticsForMetersitDnActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_METERSIT_DN_GPRS))
                        taskActivity = new ResetDiagnosticsForMetersitDnGprsActivityTask(adapter, activity);

                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.FirmwareUpdate:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_FIORENTINI_AND_SAMGAS_169_DLMS_UNITS))
                        taskActivity = new FirmwareUpdateForFiorentiniAndSamgas169DLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_FIORENTINI_AND_SAMGAS_GSM_DLMS_UNITS))
                        taskActivity = new FirmwareUpdateForFiorentiniAndSamgasGSMDLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_FIORENTINI_AND_SAMGAS_NBIOT_DLMS_UNITS))
                        taskActivity = new FirmwareUpdateForFiorentiniAndSamgasNBIoTDLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_FIORENTINI_SSM_ICON250_DLMS_UNITS))
                        taskActivity = new FirmwareUpdateForFiorentiniIcon250LteDLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_LANDISGYR_169_DLMS_UNITS))
                        taskActivity = new FirmwareUpdateForLandisGyr169DLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_STANDARD_METER_DLMS_UNITS))
                        taskActivity = new FirmwareUpdateForDLMSUnitsActivityTask(adapter, activity);

                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.DataReadings:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS))
                        taskActivity = new HistoricalDataDownloadForMeterDLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_EE_DLMS))
                        taskActivity = new HistoricalDataDownloadForMeterEEDLMSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_GATEWAY_DLMS_UNITS))
                        taskActivity = new HistoricalDataDownloadForGatewayDLMSUniTSActivityTask(adapter, activity);

                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.TotalizersReadings:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_TOTALIZERS_READINGS_DOWNLOAD_DLMS))
                        taskActivity = new TotalizersReadingsForDLMSActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.CommunicationTest:
                    taskActivity = CreateForCommunicationTestOrDefault(activity, adapter, false);
                    if (taskActivity is null)
                        throw new NotImplementedException("DeviceActivityCode.CommunicationTest not implemented");
                    break;

                case DeviceActivityCode.PM1Affiliation:
                    taskActivity = CreateForAffiliationOrDefault(activity, adapter, false);
                    if (taskActivity is null)
                        throw new NotImplementedException("DeviceActivityCode.PM1Affiliation not implemented");
                    break;

                case DeviceActivityCode.AdvancedSettings:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_UNITS))
                        taskActivity = new AdvancedSettingsForDLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_FIORENTINI_SSM_ICON250))
                        taskActivity = new AdvancedSettingsForFiorentiniIcon250LteDLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_METER_DLMS))
                        taskActivity = new AdvancedSettingsForMeterDLMSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_METERSIT_DN))
                        taskActivity = new AdvancedSettingsForMetersitDnDLMSActivityTask(adapter, activity);

                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.BatteryChange:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_BATTERY_CHANGE_DLMS_UNITS))
                        taskActivity = new BatteryChangeForMeterDLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_BATTERY_1_CHANGE_CAPACITY))
                        taskActivity = new BatteryChangeSecondaryCapacityDLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_BATTERY_CHANGE_ITRON_GALLUS_CELL_DLMS))
                        taskActivity = new BatteryChangeForItronGallusCellActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_BATTERY_CHANGE_ITRON_RF1sVG_DLMS))
                        taskActivity = new BatteryChangeForItronRF1sVGActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_BATTERY_CHANGE_SICONIA_NBIOT_DLMS_UNITS))
                        taskActivity = new BatteryChangeForSiconiaNBIoTDLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_BATTERY_CHANGE_METER_ITALIA_GSM))
                        taskActivity = new BatteryChangeForMeterItaliaGsmActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_BATTERY_CHANGE_AEM_EUS_DLMS_UNITS))
                        taskActivity = new BatteryChangeForAemEusDLMSUniTSActivityTask(adapter, activity);

                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.VolumesAlignment:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VOLUMES_ALIGNMENT_ITRON_CORUS_DLMS))
                        taskActivity = new VolumesAlignmentForItronCorusActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                default:
                    throw new NotImplementedException("Not implemented Code: " + activity.Code.ToString());
            }

            return taskActivity;
        }

        private static IDeviceTask CreateTaskForIEC21(IDeviceActivity activity, IEC21DeviceAdapter adapter)
        {
            IDeviceTask taskActivity = null;

            switch (activity.Code)
            {
                case DeviceActivityCode.ReadDiagnostics:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_GME_IEC))
                    {
                        taskActivity = new ReadDeviceContentForIEC21GMEActivityTask(adapter, activity);
                    }
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_GME_IEC_READOUT))
                    {
                        taskActivity = new ReadDeviceContentForIEC21GMEReadoutActivityTask(adapter, activity);
                    }
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_METERSIT_IEC))
                    {
                        taskActivity = new ReadDeviceContentForIEC21MetersitActivityTask(adapter, activity);
                    }
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.Installation:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_METERSIT_IEC))
                        taskActivity = new InstallationForIEC21MetersitGprsActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_METERSIT_169_IEC))
                        taskActivity = new InstallationForIEC21Metersit169ActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_METERSIT_NBIOT_IEC))
                        taskActivity = new InstallationForIEC21MetersitNBIoTActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_GME_IEC))
                        taskActivity = new InstallationForIEC21GMEActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.CommunicationManagement:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_METERSIT_IEC))
                        taskActivity = new CommunicationManagementForIEC21MetersitActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_METERSIT_NBIOT_IEC))
                        taskActivity = new CommunicationManagementForIEC21MetersitNBIoTActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.CommunicationTest:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_METERSIT_IEC))
                        taskActivity = new SacCommunicationTestForIEC21MetersitActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;


                case DeviceActivityCode.ValveManagement:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_METERSIT_IEC))
                        taskActivity = new ValveConfigurationForIEC21MetersitActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.ValveStateManagement:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_METERSIT_IEC))
                        taskActivity = new ValveStateManagementForIEC21MetersitActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.AdvancedSettings:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_METERSIT_IEC))
                        taskActivity = new AdvancedSettingsForIEC21MetersitActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.DiagnosticsReset:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_METERSIT_IEC))
                        taskActivity = new ResetCurrentDiagnosticsForIEC21MetersitActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.DataReadings:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_EE_IEC))
                        taskActivity = new HistoricalDataDownloadForIEC21GMEActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METERSIT_IEC))
                        taskActivity = new HistoricalDataDownloadForIEC21MetersitActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.TotalizersReadings:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_TOTALIZERS_READINGS_DOWNLOAD_METERSIT_IEC))
                        taskActivity = new HistoricalDataDownloadForIEC21MetersitActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                default:
                    throw new NotImplementedException("Not implemented Code: " + activity.Code.ToString());
            }

            return taskActivity;
        }

        private static IDeviceTask CreateTaskForWater(IDeviceActivity activity, FiorentiniNfcDeviceAdapter adapter)
        {
            if (activity.Device.Model.Kind == DeviceModelKind.FiorentiniSsmAquoEv ||
                activity.Device.Model.Kind == DeviceModelKind.FiorentiniAquoLora ||
                activity.Device.Model.Kind == DeviceModelKind.FiorentiniAquoNBIoT
                )
                return CreateTasksForFiorentiniAquo(activity, adapter);

            throw new NotImplementedException($"Activities for model {activity.Device.Model.Kind} have not been implemented");
        }

        private static IDeviceTask CreateTasksForFiorentiniAquo(IDeviceActivity activity, FiorentiniNfcDeviceAdapter adapter)
        {
            IDeviceTask taskActivity = null;

            switch (activity.Code)
            {
                case DeviceActivityCode.ReadDiagnostics:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_FIORENTINI_AQUO))
                        taskActivity = new ReadDeviceContentForFiorentiniAquoActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.Installation:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_FIORENTINI_AQUO))
                        taskActivity = new InstallationForFiorentiniAquoActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.DiagnosticsReset:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_FIORENTINI_AQUO))
                        taskActivity = new ResetCurrentDiagnosticsForFiorentiniAquoActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.ValveManagement:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_FIORENTINI_SSM_AQUO))
                        taskActivity = new ValveConfigurationForFiorentiniSSMAquoActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                //case DeviceActivityCode.ValveStateManagement:
                //    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_FIORENTINI_SSM_AQUO))
                //        taskActivity = new ValveStateManagementForFiorentiniSSMAquoActivityTask(adapter, activity);
                //    else
                //        throw new NotImplementedException();
                //    break;

                case DeviceActivityCode.CommunicationManagement:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_FIORENTINI_AQUO))
                        taskActivity = new CommunicationManagementForFiorentiniAquoActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.CommunicationTest:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_FIORENTINI_AQUO_LORA))
                        taskActivity = new CommunicationTestForFiorentiniAquoLoraActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_FIORENTINI_AQUO_NBIOT))
                        taskActivity = new CommunicationTestForFiorentiniAquoNBIoTActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCode.ForceLoraJoin:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_FORCE_LORA_JOIN))
                        taskActivity = new ForceLoraJoinForFiorentiniAquoActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException("DeviceActivityCode.ForceLoraJoin not implemented");
                    break;

                case DeviceActivityCode.ForceRadioOn:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_FORCE_RADIO_ON))
                        taskActivity = new ForceRadioOnForFiorentiniAquoActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException("DeviceActivityCode.ForceRadioOn not implemented");
                    break;

                default:
                    throw new NotImplementedException("Not implemented Code: " + activity.Code.ToString());
            }

            return taskActivity;
        }
    }
}
