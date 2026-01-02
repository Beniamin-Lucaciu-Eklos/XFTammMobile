using System;
using TammMobile.Comm.Ctr.Attributes;
using TammMobile.Comm.Ctr.Attributes.Cpl;
using TammMobile.Comm.Ctr.Attributes.DeD;
using TammMobile.Comm.Ctr.Attributes.Fiorentini;
using TammMobile.Comm.Ctr.Methods;
using TammMobile.Comm.Ctr.Methods.Fiorentini;
using TammMobile.Comm.Ctr.Methods.MeterItalia;
using TammMobile.Comm.Ctr.Methods.Tecnosystem;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Ctr.Maps
{
    public sealed class CtrDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<CtrDeviceOperationMap> _map = new Lazy<CtrDeviceOperationMap>(() => new CtrDeviceOperationMap());

        public static CtrDeviceOperationMap Instance => _map.Value;

        private CtrDeviceOperationMap()
        {
            //Operazioni standard
            AddModelOpeParams(DeviceOperationKind.PDR_G, PdrAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PDR_S, PdrAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.GDI_G, MeterInfoAttribute.CreateInfo());

            ////AddModelOpeParams(DeviceOperationKind.CLA_G, ClassAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.BTR_G, BatteriesRemainingUseTimeAttribute.CreateInfo(),
                                                         BatteriesRemainingUseTimeImpFCAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FWV_G, MetrologicalFirmwareVersionAttribute.CreateInfo(), NonMetrologicalFirmwareVersionAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TEL_G, Tel1Attribute.CreateInfo(), Tel2Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TEL_S, Tel1Attribute.CreateInfo(), Tel2Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RCR_G, AutoConnectDestination1ListAttribute.CreateInfo(), AutoConnectDestination2ListAttribute.CreateInfo(),
                                                         AutoConnectDestination1ListEcor3Attribute.CreateInfo(), AutoConnectDestination2ListEcor3Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.RCR_S, AutoConnectDestination1ListAttribute.CreateInfo(), AutoConnectDestination2ListAttribute.CreateInfo(),
                                                         AutoConnectDestination1ListEcor3Attribute.CreateInfo(), AutoConnectDestination2ListEcor3Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LBM_G, MetrologicalLogBookEntriesInUseAttribute.CreateInfo(),
                                                         EmSizeAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DLM_G, MetrologicalLogBookAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.RLM_A, SbloccaSigilloResetMetrologicalLogDeviceMethod.CreateInfo(),
                                                         ResetMetrologicalLogDeviceMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_G, ClockAndTimeZoneMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CLO_A, ClockAndTimeZoneMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DST_G, ClockDaylightSavingsEnabledAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DST_S, ClockDaylightSavingsEnabledAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TVB_G, CurrentIndexOfConvertedVolumeAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DLP_R, DailyTotalConvertedVolumeAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TVB_S, CurrentIndexOfConvertedVolumeAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TVA_G, CurrentIndexOfConvertedVolumeUnderAlarmAttribute.CreateInfo(), CurrentIndexOfNonConvertedVolumeUnderAlarmAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TVM_G, CurrentIndexOfNonConvertedVolumeAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TVM_S, SbloccaSigilloVolumeConversionMethod.CreateInfo(), 
                                                         CurrentIndexOfNonConvertedVolumeAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DIS_G, DiscoAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DIS_S, DiscoAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DCO_G, CurrentDiagnosticsAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SRN_G, AnCorrAttribute.CreateInfo(),
                                                         AnContCplEGAttribute.CreateInfo());
            //                                             //SNFromCCODEAttribute.CreateInfo(), 
            //                                             //SNFiotecAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SRC_G, AnContAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SRC_S, AnContAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.GAS_G, StartOfConventionalGasDayAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.GAS_S, StartOfConventionalGasDayAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.STA_G, DeviceStatusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PIN_G, PinAttribute.CreateInfo(), Pin2Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PIN_S, PinAttribute.CreateInfo(), Pin2Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.APN_G, APNAndPPPAttribute.CreateInfo(), APNAndPPP2Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.APN_S, APNAndPPPAttribute.CreateInfo(), APNAndPPP2Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.ICC_G, ICCIDFiotecAttribute.CreateInfo(), ICCID2FiotecAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.ICC_S, ICCID2FiotecAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CAL_G, WakeUpStrategyAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CAL_S, WakeUpStrategyAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CST_A, SbloccaSigilloDeviceStatusMethod.CreateInfo(),
                                                         DeviceStatusMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SCN_A, SbloccaSigilloDeviceStatusMethod.CreateInfo(), 
                                                         DeviceStatusMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SMN_A, SbloccaSigilloDeviceStatusMethod.CreateInfo(), 
                                                         DeviceStatusMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SNM_A, SbloccaSigilloDeviceStatusMethod.CreateInfo(), 
                                                         DeviceStatusMethod.CreateInfo(),
                                                         BloccaSigilloDeviceStatusMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TCO_A, ForceCallToSacMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.COM_G, CommunicationStatusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SMO_G, ModemStatusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.GSM_G, GsmDbAttribute.CreateInfo(), GsmSignalFiorentiniExplorerAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DTH_G, TraceThAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DQM_G, TraceQmhAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DQB_G, TraceQbhAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DPH_G, TracerPhAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.QMI_G, QmAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.QMH_G, QmhAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.QBI_G, QbAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.QBH_G, QbhAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PRI_G, PAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PRH_G, PhAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TEI_G, TAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TEH_G, ThAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FBT_T, FirmwareUpdateMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.BTC_A, FiorentiniExplorerMiniBatteryChangeMethod.CreateInfo(),
                                                         MeterItaliaEcor4F4BatteryChangeMethod.CreateInfo(),
                                                         FiorentiniHMBatteryChangeMethod.CreateInfo(), 
                                                         BatteryChangeTecnosystemPitagoraMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.HMS_A, SbloccaSigilloTaraturaSostituzioneModuliMethod.CreateInfo(),
                                                         FSostSensDeviceMethod.CreateInfo(),
                                                         BloccaSigilloTaraturaSostituzioneModuliMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RSD_A, ResetDiagnosticDeviceMethod.CreateInfo());

            //AddModelOpeParams(DeviceOperationKind.DAN_G, CO2Attribute.CreateInfo(), H2Attribute.CreateInfo(),
            //                                             PCSAttribute.CreateInfo(), DGASAttribute.CreateInfo());

            //AddModelOpeParams(DeviceOperationKind.DAN_S, CO2Attribute.CreateInfo(), H2Attribute.CreateInfo(),
            //                                             PCSAttribute.CreateInfo(), DGASAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PIV_G, PulseWeightVMAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PIV_S, PulseWeightVMAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.E41_A, SbloccaSigilloTotVmEcor4Method.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.E42_A, BloccaSigilloTotVmEcor4Method.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PGS_A, SbloccaSigilloValveConfigurationPGVFieldMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PGB_A, BloccaSigilloValveConfigurationPGVFieldMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SVL_G, ValveStateAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SVL_A, ValveStateDeviceFieldMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CVL_A, ValveStateDeviceFieldMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PGV_G, ValveConfigurationPGVAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PGV_S, ValveConfigurationPGVAttribute.CreateInfo());

        }
    }
}
