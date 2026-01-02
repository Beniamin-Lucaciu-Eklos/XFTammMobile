using TammMobile.Comm.Modbus.Attributes.FIO.MiniDL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Methods.FIO.MiniDL;
using TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Logging;
using TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Communication;
using TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.DigitalOutputs;
using TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.FlowComputer;
using TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Calibration;
using TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Batteries;
using TammMobile.Comm.Modbus.Attributes.FIO;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Modbus
{
    public sealed class MiniDLDeviceOperationMap : TMDeviceOperationMap
    {
        private static readonly Lazy<MiniDLDeviceOperationMap> _map = new Lazy<MiniDLDeviceOperationMap>(() => new MiniDLDeviceOperationMap());

        public static MiniDLDeviceOperationMap Instance { get { return _map.Value; } }

        private MiniDLDeviceOperationMap()
        {
            AddModelOpeParams(TMDeviceOperationKind.SrnG, FIOModbusSerialNumberAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.StaG, MiniDLMaintenanceStatusAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.PtcG, MiniDLPlantCodeAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.PtcS, MiniDLPlantCodeAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.CloG, FIOModbusClockTimeAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.CloS, MiniDLInstallationDateTimeAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.ClxA, MiniDLImmediateClockAlignmentMethod.CreateInfo());
        
            AddModelOpeParams(TMDeviceOperationKind.DstG, MiniDLDLSEnableAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.DstS, MiniDLDLSEnableAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.GasG, MiniDLStartOfConventionalDayAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.GasS, MiniDLStartOfConventionalDayAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.CalG, MiniDLModemWakeUpAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.CalS, MiniDLModemWakeUpAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.Lt1G, MiniDLSensor1LowerThresholdAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.Lt1S, MiniDLSensor1LowerThresholdAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.Lt2G, MiniDLSensor2LowerThresholdAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.Lt2S, MiniDLSensor2LowerThresholdAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.Ut1G, MiniDLSensor1UpperThresholdAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.Ut1S, MiniDLSensor1UpperThresholdAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.Ut2G, MiniDLSensor2UpperThresholdAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.Ut2S, MiniDLSensor2UpperThresholdAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.RcsG, MiniDLRetryStrategyAttribute.CreateInfo(),
                                                            MiniDLPeriodicStrategyDelayBetweenCallsAttribute.CreateInfo(),
                                                            MiniDLPeriodicStrategyDelayBetweenCallRetriesAttribute.CreateInfo(),
                                                            MiniDLPeriodicStrategyNumberOfCallRetriesAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.RcsS, MiniDLRetryStrategyAttribute.CreateInfo(),
                                                            MiniDLPeriodicStrategyDelayBetweenCallsAttribute.CreateInfo(),
                                                            MiniDLPeriodicStrategyDelayBetweenCallRetriesAttribute.CreateInfo(),
                                                            MiniDLPeriodicStrategyNumberOfCallRetriesAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.CasG, MiniDLCallStrategyAttribute.CreateInfo(), MiniDLCalendarStrategyAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.CasS, MiniDLCallStrategyAttribute.CreateInfo(), MiniDLCalendarStrategyAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.DesG, MiniDLAddressTypeSet1Attribute.CreateInfo(), MiniDLAddressSet1Attribute.CreateInfo(),
                                                         MiniDLAddressTypeSet2Attribute.CreateInfo(), MiniDLAddressSet2Attribute.CreateInfo(),
                                                         MiniDLAddressTypeSet3Attribute.CreateInfo(), MiniDLAddressSet3Attribute.CreateInfo(),
                                                         MiniDLAddressTypeSet4Attribute.CreateInfo(), MiniDLAddressSet4Attribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.DesS, MiniDLAddressTypeSet1Attribute.CreateInfo(), MiniDLAddressSet1Attribute.CreateInfo(),
                                                         MiniDLAddressTypeSet2Attribute.CreateInfo(), MiniDLAddressSet2Attribute.CreateInfo(),
                                                         MiniDLAddressTypeSet3Attribute.CreateInfo(), MiniDLAddressSet3Attribute.CreateInfo(),
                                                         MiniDLAddressTypeSet4Attribute.CreateInfo(), MiniDLAddressSet4Attribute.CreateInfo());
        
            AddModelOpeParams(TMDeviceOperationKind.Al1G, MiniDLSensor1AlarmAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.Al1S, MiniDLSensor1AlarmAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.Al2G, MiniDLSensor2AlarmAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.Al2S, MiniDLSensor2AlarmAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.ApnG, MiniDLGPRSAPNAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.ApnS, MiniDLGPRSAPNAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.PinG, MiniDLSimPinAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.PinS, MiniDLSimPinAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.IccG, MiniDLSimICCIDAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.IccS, MiniDLSimICCIDAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.PppG, MiniDLGPRSUsernameAttribute.CreateInfo(), MiniDLGPRSPasswordAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.PppS, MiniDLGPRSUsernameAttribute.CreateInfo(), MiniDLGPRSPasswordAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.DcoG, MiniDLCurrentDiagnosticsAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.FwhG, MiniDLFirmwareHAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.FwlG, MiniDLFirmwareLAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.S1vG, MiniDLSensor1CurrentValueAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.S2vG, MiniDLSensor2CurrentValueAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.S1tG, MiniDLSensor1TypeAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.S2tG, MiniDLSensor2TypeAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.LgsG, MiniDLLoggingStatusAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.DivG, MiniDLDigitalInputValueAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.BreG, MiniDLEVCDBatteryRemainAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.BrmG, MiniDLModemBatteryRemainAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.GsmG, MiniDLGSMSignalAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.S1sG, MiniDLSensor1AlarmStatusAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.S2sG, MiniDLSensor2AlarmStatusAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.CstA, MiniDLDeviceStatusMethod.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.ScnA, MiniDLEnterNormalStatusMethod.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.SnmA, MiniDLEnterMaintenanceStatusMethod.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.TcoA, MiniDLModemCallMethod.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.LgiG, MiniDLLoggingStatusSlave3Attribute.CreateInfo(),
                                                            MiniDLMaxNumberOfRecordsLogSlave3Attribute.CreateInfo(),
                                                            MiniDLLoggingRateSlave3Attribute.CreateInfo(),
                                                            MiniDLLoggingTypeSlave3Attribute.CreateInfo(),
                                                            MiniDLLoggingStrategySlave3Attribute.CreateInfo(),
                                                            MiniDLLoggingParametersSlave3Attribute.CreateInfo(),
                                                            MiniDLLoggingStatusSlave4Attribute.CreateInfo(),
                                                            MiniDLMaxNumberOfRecordsLogSlave4Attribute.CreateInfo(),
                                                            MiniDLLoggingRateSlave4Attribute.CreateInfo(),
                                                            MiniDLLoggingTypeSlave4Attribute.CreateInfo(),
                                                            MiniDLLoggingStrategySlave4Attribute.CreateInfo(),
                                                            MiniDLLoggingParametersSlave4Attribute.CreateInfo(),
                                                            MiniDLLoggingStatusSlave5Attribute.CreateInfo(),
                                                            MiniDLMaxNumberOfRecordsLogSlave5Attribute.CreateInfo(),
                                                            MiniDLLoggingRateSlave5Attribute.CreateInfo(),
                                                            MiniDLLoggingTypeSlave5Attribute.CreateInfo(),
                                                            MiniDLLoggingStrategySlave5Attribute.CreateInfo(),
                                                            MiniDLLoggingParametersSlave5Attribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.LgiS, MiniDLLoggingRateSlave3Attribute.CreateInfo(),
                                                            MiniDLLoggingTypeSlave3Attribute.CreateInfo(),
                                                            MiniDLLoggingStrategySlave3Attribute.CreateInfo(),
                                                            MiniDLLoggingParametersSlave3Attribute.CreateInfo(),
                                                            MiniDLLoggingRateSlave4Attribute.CreateInfo(),
                                                            MiniDLLoggingTypeSlave4Attribute.CreateInfo(),
                                                            MiniDLLoggingStrategySlave4Attribute.CreateInfo(),
                                                            MiniDLLoggingParametersSlave4Attribute.CreateInfo(),
                                                            MiniDLLoggingRateSlave5Attribute.CreateInfo(),
                                                            MiniDLLoggingTypeSlave5Attribute.CreateInfo(),
                                                            MiniDLLoggingStrategySlave5Attribute.CreateInfo(),
                                                            MiniDLLoggingParametersSlave5Attribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.LoeS,
               MiniDLLogSlave3StopMethod.CreateInfo(),
               MiniDLLogSlave3EraseMethod.CreateInfo(),
               MiniDLLogSlave4StopMethod.CreateInfo(),
               MiniDLLogSlave4EraseMethod.CreateInfo(),
               MiniDLLogSlave5StopMethod.CreateInfo(),
               MiniDLLogSlave5EraseMethod.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.LosS, MiniDLLogSlave3StartMethod.CreateInfo(), MiniDLLogSlave4StartMethod.CreateInfo(), MiniDLLogSlave5StartMethod.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.BtcA, MiniDLBatteryChangeMethod.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.BtcG, MiniDLBatteryChangeMethod.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.C1sS,
                MiniDLLogSlave3StopMethod.CreateInfo(),
                MiniDLLogSlave3EraseMethod.CreateInfo(),
                MiniDLLogSlave4StopMethod.CreateInfo(),
                MiniDLLogSlave4EraseMethod.CreateInfo(),
                MiniDLLogSlave5StopMethod.CreateInfo(),
                MiniDLLogSlave5EraseMethod.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.C1eG, MiniDLLogSlave4StartMethod.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.C1eS, MiniDLLogSlave4StartMethod.CreateInfo());

            // unused at the moment: AddModelOpeParams(DeviceOperationKind.CLV_G, MiniDLCalibrationValueAttribute.CreateInfo(), MiniDLCalibrationSensorAttribute.CreateInfo(), MiniDLCalibrationCommandAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.ClbA, MiniDLCalibrationStartCommandAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.ClfA, MiniDLCalibrationSensorAttribute.CreateInfo(),
                                                            MiniDLCalibrationValueAttribute.CreateInfo(),
                                                            MiniDLCalibrationFirstPointCommandAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.ClsA, MiniDLCalibrationSensorAttribute.CreateInfo(),
                                                            MiniDLCalibrationValueAttribute.CreateInfo(),
                                                            MiniDLCalibrationSecondPointCommandAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.CleA, MiniDLCalibrationSaveCommandAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.ClcA, MiniDLCalibrationCancelCommandAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.DiaG, MiniDLDigitalInputsAlarmsAndEventsSettingsAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.DiaS, MiniDLDigitalInputsAlarmsAndEventsSettingsAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.Do1G, MiniDLDigitalOutput1PrescalerAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1ModeAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1CurrentDiagnosticsFlagAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1CommandLengthAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1CommandPeriodAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1CommandStateAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1VolumeIdentifierAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.Do1S, MiniDLDigitalOutput1PrescalerAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1ModeAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1CurrentDiagnosticsFlagAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1CommandLengthAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1CommandPeriodAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1CommandStateAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1VolumeIdentifierAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.Do2G, MiniDLDigitalOutput2PrescalerAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2ModeAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2CurrentDiagnosticsFlagAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2CommandLengthAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2CommandPeriodAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2CommandStateAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2VolumeIdentifierAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.Do2S, MiniDLDigitalOutput2PrescalerAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2ModeAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2CurrentDiagnosticsFlagAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2CommandLengthAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2CommandPeriodAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2CommandStateAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2VolumeIdentifierAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.DanG, MiniDLTSCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLPSCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLTHSCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLTGRCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLPGRCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLCO2CurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLCOCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLGRGRCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLH2CurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLHVCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLN2CurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLPDCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLRHOSCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLTDCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLTHCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLZFormulaCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLZSPAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.DanS, MiniDLFlowComputerResetConfigurationToCurrentSettingsMethod.CreateInfo(),
                                                            MiniDLTSModificationAreaAttribute.CreateInfo(),
                                                            MiniDLPSModificationAreaAttribute.CreateInfo(),
                                                            MiniDLTHSModificationAreaAttribute.CreateInfo(),
                                                            MiniDLTGRModificationAreaAttribute.CreateInfo(),
                                                            MiniDLPGRModificationAreaAttribute.CreateInfo(),
                                                            MiniDLCO2ModificationAreaAttribute.CreateInfo(),
                                                            MiniDLCOModificationAreaAttribute.CreateInfo(),
                                                            MiniDLGRGRModificationAreaAttribute.CreateInfo(),
                                                            MiniDLH2ModificationAreaAttribute.CreateInfo(),
                                                            MiniDLHVModificationAreaAttribute.CreateInfo(),
                                                            MiniDLN2ModificationAreaAttribute.CreateInfo(),
                                                            MiniDLPDModificationAreaAttribute.CreateInfo(),
                                                            MiniDLRHOSModificationAreaAttribute.CreateInfo(),
                                                            MiniDLTDModificationAreaAttribute.CreateInfo(),
                                                            MiniDLTHModificationAreaAttribute.CreateInfo(),
                                                            MiniDLZFormulaModificationAreaAttribute.CreateInfo(),
                                                            MiniDLZSPAttribute.CreateInfo(),
                                                            MiniDLFlowComputerSetConfigurationMethod.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.QbiG, MiniDLQBAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.QmiG, MiniDLQMAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.TvbG, MiniDLVBAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.TvmG, MiniDLVMAttribute.CreateInfo(), MiniDLVMSetAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.TvmS, MiniDLVMSetAttribute.CreateInfo(),
                                                            MiniDLApplyVMSetMethod.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.TvaG, MiniDLVEAttribute.CreateInfo(),
                                                            MiniDLVMEAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.RvbA, MiniDLClearVBMethod.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.RveA, MiniDLClearVErrAndVBEMethod.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.TelG, MiniDLSimTelephoneNumberAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.TelS, MiniDLSimTelephoneNumberAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.UmsG, MiniDLPressureUnitAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.UmsS, MiniDLPressureUnitAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.PivG, MiniDLPulseWeightVMAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.PivS, MiniDLPulseWeightVMAttribute.CreateInfo());
        }
    }
}