using System;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.Comm.Enel.SMPR
{
    //TMBL SM-PR SIMULATE Response Builder
    public class SMPRSimulationResponseBuilder : TrnBundleBuilder
    {
        public SMPRSimulationResponseBuilder(ITrnBundleFactory bundleFactory)
            : base(bundleFactory)
        {
        }

        public void SetResult(SMPRResultCode resultCode, string resultErrorMessage, DateTime dtExecution)
        {
            Bundle.PutInt("MT_RESULT_CODE", (int)resultCode);
            Bundle.PutStringIfNotNull(() => "MT_RESULT_ERROR", resultErrorMessage);
            Bundle.PutString("EXECUTION_DATE", dtExecution.AsExecutionDate());
        }

        public void AddMeterBundle(ISMPRMeterContent content)
        {
            ITrnSerializableBundle bundleMeter = BundleFactory.CreateSerializableBundle();

            bundleMeter.PutStringIfNotNull(() => "METER_SERIAL_NUMBER", content.METER_SERIAL_NUMBER);
            bundleMeter.PutStringIfNotNull(() => "METER_CODE", content.METER_CODE);
            bundleMeter.PutStringIfNotNull(() => "CUST_ID_INFORCE", content.CUST_ID_INFORCE);
            bundleMeter.PutStringIfNotNull(() => "NORMAL_STATUS_WORD", content.NORMAL_STATUS_WORD);
            bundleMeter.PutStringIfNotNull(() => "EXTENDED_STATUS_WORD", content.EXTENDED_STATUS_WORD);
            bundleMeter.PutStringIfNotNull(() => "EXTENDED_STATUS_WORD_2", content.EXTENDED_STATUS_WORD_2);
            bundleMeter.PutStringIfNotNull(() => "EXTENDED_STATUS_WORD_3", content.EXTENDED_STATUS_WORD_3);
            bundleMeter.PutStringIfNotNull(() => "HARDWARE_VERSION", content.HARDWARE_VERSION);
            bundleMeter.PutStringIfNotNull(() => "SOFTWARE_VERSION", content.SOFTWARE_VERSION);
            bundleMeter.PutStringIfNotNull(() => "APP2_SOFTWARE_VERSION", content.APP2_SOFTWARE_VERSION);
            bundleMeter.PutStringIfNotNull(() => "SWVRFIXED", content.SWVRFIXED);
            bundleMeter.PutBooleanIfNotNull(() => "DISI_INFORCE", content.DISI_INFORCE);
            bundleMeter.PutIntIfNotNull(() => "BIDIR", content.BIDIR);
            bundleMeter.PutStringIfNotNull(() => "METER_TYPE", content.METER_TYPE);
            bundleMeter.PutStringIfNotNull(() => "TSEN", content.TSEN);
            bundleMeter.PutStringIfNotNull(() => "ADCE", content.ADCE);
            bundleMeter.PutStringIfNotNull(() => "NETWORK_VOLTAGE", content.NETWORK_VOLTAGE);

            FillMeterReadingsBundle(bundleMeter, content.PreviousReadings, isPreviousReadings: true);
            FillMeterReadingsBundle(bundleMeter, content.CurrentReadings, isPreviousReadings: false);

            bundleMeter.PutStringIfNotNull(() => "DT_EXECUTION_PREVIOUS", content.DT_EXECUTION_PREVIOUS.AsPreviousReadingsTimestamp());

            Bundle.PutSerializableItem("METER", bundleMeter);
        }

        private static void FillMeterReadingsBundle(ITrnSerializableBundle bundle, ISMPRReadingsMeterContent readings, bool isPreviousReadings)
        {
            string currentOrPrevious = isPreviousReadings ? "PREVIOUS" : "CURRENT";

            bundle.PutDoubleIfNotNull(() => $"ET_{currentOrPrevious}", readings.ACTIVE_ENERGY);
            bundle.PutDoubleIfNotNull(() => $"RAT_{currentOrPrevious}", readings.REACTIVE_ENERGY);
            bundle.PutDoubleIfNotNull(() => $"W_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER);
            bundle.PutddMMyyHHmmssIfNotNull(() => $"DT_W_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_TIMESTAMP);

            bundle.PutDoubleIfNotNull(() => $"ET1_{currentOrPrevious}", readings.ACTIVE_ENERGY_T1);
            bundle.PutDoubleIfNotNull(() => $"RAT1_{currentOrPrevious}", readings.REACTIVE_ENERGY_T1);
            bundle.PutDoubleIfNotNull(() => $"W1_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_T1);
            bundle.PutddMMyyHHmmssIfNotNull(() => $"DT_W1_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_T1_TIMESTAMP);

            bundle.PutDoubleIfNotNull(() => $"ET2_{currentOrPrevious}", readings.ACTIVE_ENERGY_T2);
            bundle.PutDoubleIfNotNull(() => $"RAT2_{currentOrPrevious}", readings.REACTIVE_ENERGY_T2);
            bundle.PutDoubleIfNotNull(() => $"W2_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_T2);
            bundle.PutddMMyyHHmmssIfNotNull(() => $"DT_W2_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_T2_TIMESTAMP);

            bundle.PutDoubleIfNotNull(() => $"ET3_{currentOrPrevious}", readings.ACTIVE_ENERGY_T3);
            bundle.PutDoubleIfNotNull(() => $"RAT3_{currentOrPrevious}", readings.REACTIVE_ENERGY_T3);
            bundle.PutDoubleIfNotNull(() => $"W3_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_T3);
            bundle.PutddMMyyHHmmssIfNotNull(() => $"DT_W3_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_T3_TIMESTAMP);

            bundle.PutDoubleIfNotNull(() => $"ET4_{currentOrPrevious}", readings.ACTIVE_ENERGY_T4);
            bundle.PutDoubleIfNotNull(() => $"RAT4_{currentOrPrevious}", readings.REACTIVE_ENERGY_T4);
            bundle.PutDoubleIfNotNull(() => $"W4_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_T4);
            bundle.PutddMMyyHHmmssIfNotNull(() => $"DT_W4_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_T4_TIMESTAMP);

            bundle.PutDoubleIfNotNull(() => $"ET5_{currentOrPrevious}", readings.ACTIVE_ENERGY_T5);
            bundle.PutDoubleIfNotNull(() => $"RAT5_{currentOrPrevious}", readings.REACTIVE_ENERGY_T5);
            bundle.PutDoubleIfNotNull(() => $"W5_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_T5);
            bundle.PutddMMyyHHmmssIfNotNull(() => $"DT_W5_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_T5_TIMESTAMP);

            bundle.PutDoubleIfNotNull(() => $"ET6_{currentOrPrevious}", readings.ACTIVE_ENERGY_T6);
            bundle.PutDoubleIfNotNull(() => $"RAT6_{currentOrPrevious}", readings.REACTIVE_ENERGY_T6);
            bundle.PutDoubleIfNotNull(() => $"W6_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_T6);
            bundle.PutddMMyyHHmmssIfNotNull(() => $"DT_W6_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_T6_TIMESTAMP);

            bundle.PutDoubleIfNotNull(() => $"ET_NEG_{currentOrPrevious}", readings.ACTIVE_ENERGY_OUTPUT);
            bundle.PutDoubleIfNotNull(() => $"ERI_PROD_{currentOrPrevious}", readings.REACTIVE_ENERGY_OUTPUT);
            bundle.PutDoubleIfNotNull(() => $"W_PRODOTTA_T_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_OUTPUT);
            bundle.PutddMMyyHHmmssIfNotNull(() => $"DT_W_PRODOTTA_T_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_OUTPUT_TIMESTAMP);

            bundle.PutDoubleIfNotNull(() => $"ET1_NEG_{currentOrPrevious}", readings.ACTIVE_ENERGY_OUTPUT_T1);
            bundle.PutDoubleIfNotNull(() => $"ERI1_PROD_{currentOrPrevious}", readings.REACTIVE_ENERGY_OUTPUT_T1);
            bundle.PutDoubleIfNotNull(() => $"W_PRODOTTA_T1_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_OUTPUT_T1);
            bundle.PutddMMyyHHmmssIfNotNull(() => $"DT_W_PRODOTTA_T1_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_OUTPUT_T1_TIMESTAMP);

            bundle.PutDoubleIfNotNull(() => $"ET2_NEG_{currentOrPrevious}", readings.ACTIVE_ENERGY_OUTPUT_T2);
            bundle.PutDoubleIfNotNull(() => $"ERI2_PROD_{currentOrPrevious}", readings.REACTIVE_ENERGY_OUTPUT_T2);
            bundle.PutDoubleIfNotNull(() => $"W_PRODOTTA_T2_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_OUTPUT_T2);
            bundle.PutddMMyyHHmmssIfNotNull(() => $"DT_W_PRODOTTA_T2_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_OUTPUT_T2_TIMESTAMP);

            bundle.PutDoubleIfNotNull(() => $"ET3_NEG_{currentOrPrevious}", readings.ACTIVE_ENERGY_OUTPUT_T3);
            bundle.PutDoubleIfNotNull(() => $"ERI3_PROD_{currentOrPrevious}", readings.REACTIVE_ENERGY_OUTPUT_T3);
            bundle.PutDoubleIfNotNull(() => $"W_PRODOTTA_T3_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_OUTPUT_T3);
            bundle.PutddMMyyHHmmssIfNotNull(() => $"DT_W_PRODOTTA_T3_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_OUTPUT_T3_TIMESTAMP);

            bundle.PutDoubleIfNotNull(() => $"ET4_NEG_{currentOrPrevious}", readings.ACTIVE_ENERGY_OUTPUT_T4);
            bundle.PutDoubleIfNotNull(() => $"ERI4_PROD_{currentOrPrevious}", readings.REACTIVE_ENERGY_OUTPUT_T4);
            bundle.PutDoubleIfNotNull(() => $"W_PRODOTTA_T4_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_OUTPUT_T4);
            bundle.PutddMMyyHHmmssIfNotNull(() => $"DT_W_PRODOTTA_T4_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_OUTPUT_T4_TIMESTAMP);

            bundle.PutDoubleIfNotNull(() => $"ET5_NEG_{currentOrPrevious}", readings.ACTIVE_ENERGY_OUTPUT_T5);
            bundle.PutDoubleIfNotNull(() => $"ERI5_PROD_{currentOrPrevious}", readings.REACTIVE_ENERGY_OUTPUT_T5);
            bundle.PutDoubleIfNotNull(() => $"W_PRODOTTA_T5_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_OUTPUT_T5);
            bundle.PutddMMyyHHmmssIfNotNull(() => $"DT_W_PRODOTTA_T5_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_OUTPUT_T5_TIMESTAMP);

            bundle.PutDoubleIfNotNull(() => $"ET6_NEG_{currentOrPrevious}", readings.ACTIVE_ENERGY_OUTPUT_T6);
            bundle.PutDoubleIfNotNull(() => $"ERI6_PROD_{currentOrPrevious}", readings.REACTIVE_ENERGY_OUTPUT_T6);
            bundle.PutDoubleIfNotNull(() => $"W_PRODOTTA_T6_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_OUTPUT_T6);
            bundle.PutddMMyyHHmmssIfNotNull(() => $"DT_W_PRODOTTA_T6_{currentOrPrevious}", readings.ACTIVE_PEAK_POWER_OUTPUT_T6_TIMESTAMP);

            bundle.PutDoubleIfNotNull(() => $"ERC1_{currentOrPrevious}", readings.REACTIVE_CAPACITIVE_ENERGY_T1);
            bundle.PutDoubleIfNotNull(() => $"ERC2_{currentOrPrevious}", readings.REACTIVE_CAPACITIVE_ENERGY_T2);
            bundle.PutDoubleIfNotNull(() => $"ERC3_{currentOrPrevious}", readings.REACTIVE_CAPACITIVE_ENERGY_T3);
            bundle.PutDoubleIfNotNull(() => $"ERC4_{currentOrPrevious}", readings.REACTIVE_CAPACITIVE_ENERGY_T4);
            bundle.PutDoubleIfNotNull(() => $"ERC5_{currentOrPrevious}", readings.REACTIVE_CAPACITIVE_ENERGY_T5);
            bundle.PutDoubleIfNotNull(() => $"ERC6_{currentOrPrevious}", readings.REACTIVE_CAPACITIVE_ENERGY_T6);
            bundle.PutDoubleIfNotNull(() => $"ERC_{currentOrPrevious}", readings.REACTIVE_CAPACITIVE_ENERGY);

            bundle.PutDoubleIfNotNull(() => $"ERC1_PROD_{currentOrPrevious}", readings.REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T1);
            bundle.PutDoubleIfNotNull(() => $"ERC2_PROD_{currentOrPrevious}", readings.REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T2);
            bundle.PutDoubleIfNotNull(() => $"ERC3_PROD_{currentOrPrevious}", readings.REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T3);
            bundle.PutDoubleIfNotNull(() => $"ERC4_PROD_{currentOrPrevious}", readings.REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T4);
            bundle.PutDoubleIfNotNull(() => $"ERC5_PROD_{currentOrPrevious}", readings.REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T5);
            bundle.PutDoubleIfNotNull(() => $"ERC6_PROD_{currentOrPrevious}", readings.REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T6);
            bundle.PutDoubleIfNotNull(() => $"ERC_PROD_{currentOrPrevious}", readings.REACTIVE_CAPACITIVE_ENERGY_OUTPUT);
        }
    }
}