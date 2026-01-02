using TammMobile.Comm.Fiorentini.Nfc.Layers;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Tasks.Nfc.Fiorentini
{
    public class CommunicationManagementForFiorentiniAquoActivityTask : DeviceActivityTaskForNfc
    {
        public CommunicationManagementForFiorentiniAquoActivityTask(FiorentiniNfcDeviceAdapter adapter, IDeviceActivity activity) : base(adapter, activity)
        {
        }


        protected override void PreparePendingOperations()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            ITMDevice device = Activity.Device;

            if (valuesForWriting.Water.WMbusRadioModuleEnabled.Value)
                PreparePendingOperation(DeviceOperationKind.WBE_S, valuesForWriting.Water.WMbusRadioModuleEnabled.Value != device.Water.WMbusRadioModuleEnabled.Value);
            else
                PreparePendingOperation(DeviceOperationKind.WBD_S, valuesForWriting.Water.WMbusRadioModuleEnabled.Value != device.Water.WMbusRadioModuleEnabled.Value);


            PreparePendingOperation(DeviceOperationKind.WCO_S,
                valuesForWriting.Water.WMBusTransmissionInterval.Value != device.Water.WMBusTransmissionInterval.Value ||
                valuesForWriting.Water.WMBusTransmissionStartHour.Value != device.Water.WMBusTransmissionStartHour.Value ||
                valuesForWriting.Water.WMBusTransmissionEndHour.Value != device.Water.WMBusTransmissionEndHour.Value ||
                valuesForWriting.Water.WMBusDaysOfTransmission.Value != device.Water.WMBusDaysOfTransmission.Value ||
                valuesForWriting.Water.WMBusMonthsOfTransmission.Value != device.Water.WMBusMonthsOfTransmission.Value) 
                ;

            PreparePendingOperation(DeviceOperationKind.LCO_S, 
                valuesForWriting.Water.LoRaRadioModuleEnabled.Value != device.Water.LoRaRadioModuleEnabled.Value ||
                valuesForWriting.Water.LoraSpreadingFactorEnabled.Value != device.Water.LoraSpreadingFactorEnabled.Value ||
                valuesForWriting.Water.LoraHourlyDataTransmissionEnabled.Value != device.Water.LoraHourlyDataTransmissionEnabled.Value ||
                valuesForWriting.Water.LoraDailyTransmission.Value != device.Water.LoraDailyTransmission.Value);

            PreparePendingOperation(DeviceOperationKind.APN_S, valuesForWriting.Apn.Value != device.Apn.Value);
            
            PreparePendingOperation(DeviceOperationKind.SAC_S, (valuesForWriting.IPAddress.Value != device.IPAddress.Value
                                                                || valuesForWriting.Port.Value != device.Port.Value));
            
            PreparePendingOperation(DeviceOperationKind.PLM_S, valuesForWriting.PLMN.Value != device.PLMN.Value);

            PreparePendingOperation(DeviceOperationKind.NBC_S, valuesForWriting.Water.NBIoTCommunicationEnabled != device.Water.NBIoTCommunicationEnabled);

        }
    }
}
