using System;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.Comm.Enel.SMPR
{
    public static class SMPRResponseParser
    {
        public const string ExecutionDateFormat = "dd/MM/yyyy HH:mm";
        public const string PreviousReadingsTimestampFormat = "dd/MM/yy HH:mm:ss";

        public static SMPRMeterContent ParseMeterData(ITrnSerializableBundle data)
        {
            var content = new SMPRMeterContent();

            if (data is not null)
            {
                content.METER_SERIAL_NUMBER = data.TryGetString("METER_SERIAL_NUMBER");
                content.METER_CODE = data.TryGetString("METER_CODE");

                content.CUST_ID_INFORCE = data.TryGetString("CUST_ID_INFORCE");
                if (content.CUST_ID_INFORCE.IsNullOrWhiteSpace())
                    content.CUST_ID_INFORCE = data.TryGetString("ENELTEL_INFORCE");

                content.NORMAL_STATUS_WORD = data.TryGetString("NORMAL_STATUS_WORD");
                content.EXTENDED_STATUS_WORD = data.TryGetString("EXTENDED_STATUS_WORD");
                content.EXTENDED_STATUS_WORD_2 = data.TryGetString("EXTENDED_STATUS_WORD_2");
                content.EXTENDED_STATUS_WORD_3 = data.TryGetString("EXTENDED_STATUS_WORD_3");
                content.HARDWARE_VERSION = data.TryGetString("HARDWARE_VERSION");
                content.SOFTWARE_VERSION = data.TryGetString("SOFTWARE_VERSION");
                content.APP2_SOFTWARE_VERSION = data.TryGetString("APP2_SOFTWARE_VERSION");
                content.SWVRFIXED = data.TryGetString("SWVRFIXED");
                content.DISI_INFORCE = data.TryGetBoolean("DISI_INFORCE");
                content.BIDIR = data.TryGetInt("BIDIR");
                content.METER_TYPE = data.TryGetString("METER_TYPE");
                content.TSEN = data.TryGetString("TSEN");
                content.ADCE = data.TryGetString("ADCE");
                content.NETWORK_VOLTAGE = data.TryGetString("NETWORK_VOLTAGE");

                ExtractReadings(data, content.PreviousReadings, isPreviousReadings: true);
                ExtractReadings(data, content.CurrentReadings, isPreviousReadings: false);

                content.DT_EXECUTION_PREVIOUS = data.TryGetString("DT_EXECUTION_PREVIOUS").TryParseAsPreviousReadingsTimestamp();
            }

            return content;
        }

        public static void ExtractReadings(ITrnSerializableBundle data, ISMPRReadingsMeterContent contentToFill, bool isPreviousReadings)
        {
            string currentOrPrevious = isPreviousReadings ? "PREVIOUS" : "CURRENT";

            contentToFill.ACTIVE_ENERGY = data.TryGetDouble($"ET_{currentOrPrevious}");
            contentToFill.REACTIVE_ENERGY = data.TryGetDouble($"RAT_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER = data.TryGetDouble($"W_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_TIMESTAMP = data.TryGetddMMyyHHmmss($"DT_W_{currentOrPrevious}");

            contentToFill.ACTIVE_ENERGY_T1 = data.TryGetDouble($"ET1_{currentOrPrevious}");
            contentToFill.REACTIVE_ENERGY_T1 = data.TryGetDouble($"RAT1_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_T1 = data.TryGetDouble($"W1_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_T1_TIMESTAMP = data.TryGetddMMyyHHmmss($"DT_W1_{currentOrPrevious}");

            contentToFill.ACTIVE_ENERGY_T2 = data.TryGetDouble($"ET2_{currentOrPrevious}");
            contentToFill.REACTIVE_ENERGY_T2 = data.TryGetDouble($"RAT2_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_T2 = data.TryGetDouble($"W2_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_T2_TIMESTAMP = data.TryGetddMMyyHHmmss($"DT_W2_{currentOrPrevious}");

            contentToFill.ACTIVE_ENERGY_T3 = data.TryGetDouble($"ET3_{currentOrPrevious}");
            contentToFill.REACTIVE_ENERGY_T3 = data.TryGetDouble($"RAT3_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_T3 = data.TryGetDouble($"W3_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_T3_TIMESTAMP = data.TryGetddMMyyHHmmss($"DT_W3_{currentOrPrevious}");

            contentToFill.ACTIVE_ENERGY_T4 = data.TryGetDouble($"ET4_{currentOrPrevious}");
            contentToFill.REACTIVE_ENERGY_T4 = data.TryGetDouble($"RAT4_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_T4 = data.TryGetDouble($"W4_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_T4_TIMESTAMP = data.TryGetddMMyyHHmmss($"DT_W4_{currentOrPrevious}");

            contentToFill.ACTIVE_ENERGY_T5 = data.TryGetDouble($"ET5_{currentOrPrevious}");
            contentToFill.REACTIVE_ENERGY_T5 = data.TryGetDouble($"RAT5_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_T5 = data.TryGetDouble($"W5_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_T5_TIMESTAMP = data.TryGetddMMyyHHmmss($"DT_W5_{currentOrPrevious}");

            contentToFill.ACTIVE_ENERGY_T6 = data.TryGetDouble($"ET6_{currentOrPrevious}");
            contentToFill.REACTIVE_ENERGY_T6 = data.TryGetDouble($"RAT6_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_T6 = data.TryGetDouble($"W6_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_T6_TIMESTAMP = data.TryGetddMMyyHHmmss($"DT_W6_{currentOrPrevious}");

            contentToFill.ACTIVE_ENERGY_OUTPUT = data.TryGetDouble($"ET_NEG_{currentOrPrevious}");
            contentToFill.REACTIVE_ENERGY_OUTPUT = data.TryGetDouble($"ERI_PROD_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_OUTPUT = data.TryGetDouble($"W_PRODOTTA_T_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_OUTPUT_TIMESTAMP = data.TryGetddMMyyHHmmss($"DT_W_PRODOTTA_T_{currentOrPrevious}");

            contentToFill.ACTIVE_ENERGY_OUTPUT_T1 = data.TryGetDouble($"ET1_NEG_{currentOrPrevious}");
            contentToFill.REACTIVE_ENERGY_OUTPUT_T1 = data.TryGetDouble($"ERI1_PROD_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_OUTPUT_T1 = data.TryGetDouble($"W_PRODOTTA_T1_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_OUTPUT_T1_TIMESTAMP = data.TryGetddMMyyHHmmss($"DT_W_PRODOTTA_T1_{currentOrPrevious}");

            contentToFill.ACTIVE_ENERGY_OUTPUT_T2 = data.TryGetDouble($"ET2_NEG_{currentOrPrevious}");
            contentToFill.REACTIVE_ENERGY_OUTPUT_T2 = data.TryGetDouble($"ERI2_PROD_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_OUTPUT_T2 = data.TryGetDouble($"W_PRODOTTA_T2_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_OUTPUT_T2_TIMESTAMP = data.TryGetddMMyyHHmmss($"DT_W_PRODOTTA_T2_{currentOrPrevious}");

            contentToFill.ACTIVE_ENERGY_OUTPUT_T3 = data.TryGetDouble($"ET3_NEG_{currentOrPrevious}");
            contentToFill.REACTIVE_ENERGY_OUTPUT_T3 = data.TryGetDouble($"ERI3_PROD_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_OUTPUT_T3 = data.TryGetDouble($"W_PRODOTTA_T3_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_OUTPUT_T3_TIMESTAMP = data.TryGetddMMyyHHmmss($"DT_W_PRODOTTA_T3_{currentOrPrevious}");

            contentToFill.ACTIVE_ENERGY_OUTPUT_T4 = data.TryGetDouble($"ET4_NEG_{currentOrPrevious}");
            contentToFill.REACTIVE_ENERGY_OUTPUT_T4 = data.TryGetDouble($"ERI4_PROD_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_OUTPUT_T4 = data.TryGetDouble($"W_PRODOTTA_T4_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_OUTPUT_T4_TIMESTAMP = data.TryGetddMMyyHHmmss($"DT_W_PRODOTTA_T4_{currentOrPrevious}");

            contentToFill.ACTIVE_ENERGY_OUTPUT_T5 = data.TryGetDouble($"ET5_NEG_{currentOrPrevious}");
            contentToFill.REACTIVE_ENERGY_OUTPUT_T5 = data.TryGetDouble($"ERI5_PROD_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_OUTPUT_T5 = data.TryGetDouble($"W_PRODOTTA_T5_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_OUTPUT_T5_TIMESTAMP = data.TryGetddMMyyHHmmss($"DT_W_PRODOTTA_T5_{currentOrPrevious}");

            contentToFill.ACTIVE_ENERGY_OUTPUT_T6 = data.TryGetDouble($"ET6_NEG_{currentOrPrevious}");
            contentToFill.REACTIVE_ENERGY_OUTPUT_T6 = data.TryGetDouble($"ERI6_PROD_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_OUTPUT_T6 = data.TryGetDouble($"W_PRODOTTA_T6_{currentOrPrevious}");
            contentToFill.ACTIVE_PEAK_POWER_OUTPUT_T6_TIMESTAMP = data.TryGetddMMyyHHmmss($"DT_W_PRODOTTA_T6_{currentOrPrevious}");

            contentToFill.REACTIVE_CAPACITIVE_ENERGY_T1 = data.TryGetDouble($"ERC1_{currentOrPrevious}");
            contentToFill.REACTIVE_CAPACITIVE_ENERGY_T2 = data.TryGetDouble($"ERC2_{currentOrPrevious}");
            contentToFill.REACTIVE_CAPACITIVE_ENERGY_T3 = data.TryGetDouble($"ERC3_{currentOrPrevious}");
            contentToFill.REACTIVE_CAPACITIVE_ENERGY_T4 = data.TryGetDouble($"ERC4_{currentOrPrevious}");
            contentToFill.REACTIVE_CAPACITIVE_ENERGY_T5 = data.TryGetDouble($"ERC5_{currentOrPrevious}");
            contentToFill.REACTIVE_CAPACITIVE_ENERGY_T6 = data.TryGetDouble($"ERC6_{currentOrPrevious}");
            contentToFill.REACTIVE_CAPACITIVE_ENERGY = data.TryGetDouble($"ERC_{currentOrPrevious}");

            contentToFill.REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T1 = data.TryGetDouble($"ERC1_PROD_{currentOrPrevious}");
            contentToFill.REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T2 = data.TryGetDouble($"ERC2_PROD_{currentOrPrevious}");
            contentToFill.REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T3 = data.TryGetDouble($"ERC3_PROD_{currentOrPrevious}");
            contentToFill.REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T4 = data.TryGetDouble($"ERC4_PROD_{currentOrPrevious}");
            contentToFill.REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T5 = data.TryGetDouble($"ERC5_PROD_{currentOrPrevious}");
            contentToFill.REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T6 = data.TryGetDouble($"ERC6_PROD_{currentOrPrevious}");
            contentToFill.REACTIVE_CAPACITIVE_ENERGY_OUTPUT = data.TryGetDouble($"ERC_PROD_{currentOrPrevious}");
        }

        public static DateTime? TryParseAsExecutionDate(this string executionDate)
        {
            return executionDate.TryParseAsDateTime(ExecutionDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None);
        }

        public static string AsExecutionDate(this DateTime executionDate)
        {
            return ((DateTime?)executionDate).AsFormattedDateTimeString(ExecutionDateFormat, CultureInfo.InvariantCulture);
        }

        public static DateTime? TryParseAsPreviousReadingsTimestamp(this string dtPrevious)
        {
            return dtPrevious.TryParseAsDateTime(PreviousReadingsTimestampFormat, CultureInfo.InvariantCulture, DateTimeStyles.None);
        }

        public static string AsPreviousReadingsTimestamp(this DateTime? dtPrevious)
        {
            return dtPrevious.AsFormattedDateTimeString(PreviousReadingsTimestampFormat, CultureInfo.InvariantCulture);
        }
    }
}
