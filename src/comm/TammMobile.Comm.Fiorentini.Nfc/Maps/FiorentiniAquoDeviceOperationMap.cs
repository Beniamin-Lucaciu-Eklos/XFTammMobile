using System;
using TammMobile.Comm.Fiorentini.Nfc.Attributes;
using TammMobile.Comm.Fiorentini.Nfc.Attributes.Clock;
using TammMobile.Comm.Fiorentini.Nfc.Attributes.Communication;
using TammMobile.Comm.Fiorentini.Nfc.Attributes.Diagnostics;
using TammMobile.Comm.Fiorentini.Nfc.Attributes.Events;
using TammMobile.Comm.Fiorentini.Nfc.Attributes.Firmware;
using TammMobile.Comm.Fiorentini.Nfc.Attributes.General;
using TammMobile.Comm.Fiorentini.Nfc.Attributes.Measures;
using TammMobile.Comm.Fiorentini.Nfc.Attributes.Valve;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Maps
{
    public class FiorentiniAquoDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<FiorentiniAquoDeviceOperationMap> _map = new Lazy<FiorentiniAquoDeviceOperationMap>(() => new FiorentiniAquoDeviceOperationMap());

        public static FiorentiniAquoDeviceOperationMap Instance { get { return _map.Value; } }

        private FiorentiniAquoDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.SRN_G, FiorentiniAquoLdnUIBoardAttribute.CreateInfo(),
                                                         FiorentiniAquoSerialNumberAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.Q3_G, FiorentiniAquoRangeAndQ3Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FWV_G, FiorentiniAquoFirmwareVersionAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DV_G, FiorentiniAquoDisplayDataVisualizationAttribute.CreateInfo());
            
            AddModelOpeParams(DeviceOperationKind.DV_S, FiorentiniAquoDisplayDataVisualizationAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_G, FiorentiniSsmAquoDateTimeAttribute.CreateInfo(),
                                                         FiorentiniAquoGmtAttribute.CreateInfo(),
                                                         FiorentiniAquoDstAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_S, FiorentiniSsmAquoDateTimeAttribute.CreateInfo(),
                                                         FiorentiniAquoGmtAttribute.CreateInfo(),
                                                         FiorentiniAquoDstAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.VGI_G, FiorentiniAquoInstantaneousFlowAttribute.CreateInfo(),
                                                         FiorentiniAquoAirAndWaterTemperatureAttribute.CreateInfo(),
                                                         FiorentiniAquoMetrologicalVolumeAttribute.CreateInfo(),
                                                         FiorentiniAquoBackwardVolumeAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LEC_G, FiorentiniAquoCurrentDiagnosticsAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RSD_A, FiorentiniAquoCurrentDiagnosticsResetMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.WT_S, FiorentiniAquoLoraThresholdsAttribute.CreateInfo(),
                                                        FiorentiniAquoNBIoTThresholdsAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LEE_G, FiorentiniAquoLeakageEventStartDateAttribute.CreateInfo(),
                                                         FiorentiniAquoLeakageEventEndDateAttribute.CreateInfo());
            
            AddModelOpeParams(DeviceOperationKind.BRS_G, FiorentiniAquoBurstEventStartDateAttribute.CreateInfo(),
                                                         FiorentiniAquoBurstEventEndDateAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.OVE_G, FiorentiniAquoOverflowEventStartDateAttribute.CreateInfo(),
                                                         FiorentiniAquoOverflowEventEndDateAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.IFE_G, FiorentiniAquoInverseFluxEventStartDateAttribute.CreateInfo(),
                                                         FiorentiniAquoInverseFluxEventEndDateAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.BTE_G, FiorentiniAquoBatteryEventStartDateAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TAE_G, FiorentiniAquoTamperingEventStartDateAttribute.CreateInfo(),
                                                         FiorentiniAquoTamperingEventEndDateAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.ICE_G, FiorentiniAquoIceEventStartDateAttribute.CreateInfo(),
                                                         FiorentiniAquoIceEventEndDateAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RIE_G, FiorentiniAquoReverseInstallationStartDateAttribute.CreateInfo(),
                                                         FiorentiniAquoReverseInstallationEndDateAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.ZCE_G, FiorentiniAquoZeroConsumptionEventDatesAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.WT_G, FiorentiniAquoLoraThresholdsAttribute.CreateInfo(),
                                                        FiorentiniAquoNBIoTThresholdsAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CVL_G, FiorentiniAquoValveStateInfoAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PGV_S, FiorentiniAquoValveLimitsCommandAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.WBE_S, FiorentiniAquoEnableWMbusCommand.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.WBD_S, FiorentiniAquoDisableWMbusCommand.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LCO_G, FiorentiniAquoLoRaCommunicationAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LCO_S, FiorentiniAquoLoRaCommunicationAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.WCO_G, FiorentiniAquoWMbusCommunicationAttribute.CreateInfo());
            
            AddModelOpeParams(DeviceOperationKind.WCO_S, FiorentiniAquoWMbusCommunicationAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.WLT_S, FiorentiniAquoPushLoraAttribute.CreateInfo());
            
            AddModelOpeParams(DeviceOperationKind.WBT_S, FiorentiniAquoPushWMbusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.NBT_S, FiorentiniAquoPushNBIoTAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.NBT_G, MonitoringCommunicationDataForAquoNBIoTAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FLJ_A, FiorentiniAquoForceLoRaJoinAttribute.CreateInfo());
            
            AddModelOpeParams(DeviceOperationKind.FRO_A, FiorentiniAquoForceRadioOnAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PLM_G, FiorentiniAquoPlmnAttribute.CreateInfo());
            
            AddModelOpeParams(DeviceOperationKind.PLM_S, FiorentiniAquoPlmnAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.APN_G, FiorentiniAquoApnAttribute.CreateInfo());
            
            AddModelOpeParams(DeviceOperationKind.APN_S, FiorentiniAquoApnAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SAC_G, FiorentiniAquoRemoteIpAddressAttribute.CreateInfo(),
                                                         FiorentiniAquoRemotePortAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SAC_S, FiorentiniAquoRemoteIpAddressAttribute.CreateInfo(),
                                                         FiorentiniAquoRemotePortAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.NCS_G, FiorentiniAquoNightConsumptionAttribute.CreateInfo());
            
            AddModelOpeParams(DeviceOperationKind.NCS_S, FiorentiniAquoNightConsumptionAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.WCS_G, FiorentiniAquoConsumptionAttribute.CreateInfo());
            
            AddModelOpeParams(DeviceOperationKind.WCS_S, FiorentiniAquoConsumptionAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.NBC_G, FiorentiniAquoNBIoTConfigAttribute.CreateInfo());
            
            AddModelOpeParams(DeviceOperationKind.NBC_S, FiorentiniAquoNBIoTConfigAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RMI_G, FiorentiniAquoRadioModuleInfoAttribute.CreateInfo());
        }
    }
}
