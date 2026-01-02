using TammMobile.Core.Activities;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Itron
{
    public class ItronGallusSvgR2DeviceModel : ItronGallusSvgBaseDeviceModel
    {
        public ItronGallusSvgR2DeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.ItronGallusSVGR2;
            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);
            _supportedParams.AddRange(
            new TammDeviceFieldModelParam[]
            {
                TammDeviceFieldModelParam.IM_SETUP,
                TammDeviceFieldModelParam.BATTERY_0,
                TammDeviceFieldModelParam.BATTERY_1,
                TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER,
                TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                TammDeviceFieldModelParam.METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                TammDeviceFieldModelParam.METROLOGICAL_EVENT_RESET,
                TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_CURRENT_COUNTER,
                TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_RESET,
                TammDeviceFieldModelParam.DAILY_TOTALIZERS_STORAGE_MAX_DEPTH,
                TammDeviceFieldModelParam.SAC_COMMUNICATION_TEST,
                TammDeviceFieldModelParam.VE_TOTALIZER,
                TammDeviceFieldModelParam.VALVE_STATE,
                TammDeviceFieldModelParam.VALVE_CONFIGURATION_PGV,
                TammDeviceFieldModelParam.VALVE_ENABLE_PASSWORD,
                TammDeviceFieldModelParam.VALVE_TAMPERING_ATTEMPTS_THRESHOLD,
                TammDeviceFieldModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMUNICATIONS_THRESHOLD,
                TammDeviceFieldModelParam.VALVE_CLOSURE_CAUSE,
                TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,

            });
            _supportedUIParams.AddRange(
            new UIModelParamInfo[]
            {
                new UIModelParamInfo(UIModelParam.UNITS_STATUS),
                new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_ITRON_GALLUS),
                new UIModelParamInfo(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),
                new UIModelParamInfo(UIModelParam.SAC_COMM_TEST),
                new UIModelParamInfo(UIModelParam.RESULT_DETAIL_MESSAGE),
                new UIModelParamInfo(UIModelParam.BATTERY_0_REMAINING_TIME),
                new UIModelParamInfo(UIModelParam.BATTERY_1_REMAINING_TIME),
                new UIModelParamInfo(UIModelParam.IM_SETUP),
                new UIModelParamInfo(UIModelParam.VALVE_CLOSURE_CAUSE),
                new UIModelParamInfo(UIModelParam.VALVE_CONFIGURATION_PGV_UNITS),
                new UIModelParamInfo(UIModelParam.VALVE_ENABLE_PASSWORD),
                new UIModelParamInfo(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD),
                new UIModelParamInfo(UIModelParam.VE),
                new UIModelParamInfo(UIModelParam.LEAKAGE_TEST_FLOW),
                new UIModelParamInfo(UIModelParam.LEAKAGE_TEST_DURATION),
                new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_RESET),
                new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_RESET),

            });
            _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_ITRON_GALLUS_CELL);
            _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_BATTERY_CHANGE_ITRON_GALLUS_CELL_DLMS);
            _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_INSTALLATION_ITRON_GALLUS_SVG_DLMS);
            _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS);
            _supportedActivityCodes.Add(DeviceActivityCode.ValveManagement);
            _supportedActivityCodes.Add(DeviceActivityCode.LeakageTest);
            _supportedActivityCodes.Add(DeviceActivityCode.DataReadings);

            MetrologicalLogbookProfileEntriesMaxCount = 180;
            MetrologicalLogbookMaxEntriesPerRequest = 10;
            EventLogbookProfileEntriesMaxCount = 180;
            EventLogbookMaxEntriesPerRequest = 10;
            DailyLoadProfileEntriesMaxCount = 70;
            DailyLoadProfileMaxEntriesPerRequest = 10;

        }
    }

}