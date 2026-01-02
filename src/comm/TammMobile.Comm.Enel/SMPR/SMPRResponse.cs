using System;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.Comm.Enel.SMPR
{
    public class SMPRReadingsMeterContent : ISMPRReadingsMeterContent
    {
        public double? ACTIVE_ENERGY { get; set; }

        public double? ACTIVE_ENERGY_T1 { get; set; }

        public double? ACTIVE_ENERGY_T2 { get; set; }

        public double? ACTIVE_ENERGY_T3 { get; set; }

        public double? ACTIVE_ENERGY_T4 { get; set; }

        public double? ACTIVE_ENERGY_T5 { get; set; }

        public double? ACTIVE_ENERGY_T6 { get; set; }

        public double? REACTIVE_ENERGY { get; set; }

        public double? REACTIVE_ENERGY_T1 { get; set; }

        public double? REACTIVE_ENERGY_T2 { get; set; }

        public double? REACTIVE_ENERGY_T3 { get; set; }

        public double? REACTIVE_ENERGY_T4 { get; set; }

        public double? REACTIVE_ENERGY_T5 { get; set; }

        public double? REACTIVE_ENERGY_T6 { get; set; }

        public double? ACTIVE_PEAK_POWER { get; set; }

        public double? ACTIVE_PEAK_POWER_T1 { get; set; }

        public double? ACTIVE_PEAK_POWER_T2 { get; set; }

        public double? ACTIVE_PEAK_POWER_T3 { get; set; }

        public double? ACTIVE_PEAK_POWER_T4 { get; set; }

        public double? ACTIVE_PEAK_POWER_T5 { get; set; }

        public double? ACTIVE_PEAK_POWER_T6 { get; set; }

        public DateTime? ACTIVE_PEAK_POWER_TIMESTAMP { get; set; }

        public DateTime? ACTIVE_PEAK_POWER_T1_TIMESTAMP { get; set; }

        public DateTime? ACTIVE_PEAK_POWER_T2_TIMESTAMP { get; set; }

        public DateTime? ACTIVE_PEAK_POWER_T3_TIMESTAMP { get; set; }

        public DateTime? ACTIVE_PEAK_POWER_T4_TIMESTAMP { get; set; }

        public DateTime? ACTIVE_PEAK_POWER_T5_TIMESTAMP { get; set; }

        public DateTime? ACTIVE_PEAK_POWER_T6_TIMESTAMP { get; set; }

        public double? ACTIVE_ENERGY_OUTPUT { get; set; }

        public double? ACTIVE_ENERGY_OUTPUT_T1 { get; set; }

        public double? ACTIVE_ENERGY_OUTPUT_T2 { get; set; }

        public double? ACTIVE_ENERGY_OUTPUT_T3 { get; set; }

        public double? ACTIVE_ENERGY_OUTPUT_T4 { get; set; }

        public double? ACTIVE_ENERGY_OUTPUT_T5 { get; set; }

        public double? ACTIVE_ENERGY_OUTPUT_T6 { get; set; }

        public double? REACTIVE_ENERGY_OUTPUT { get; set; }

        public double? REACTIVE_ENERGY_OUTPUT_T1 { get; set; }

        public double? REACTIVE_ENERGY_OUTPUT_T2 { get; set; }

        public double? REACTIVE_ENERGY_OUTPUT_T3 { get; set; }

        public double? REACTIVE_ENERGY_OUTPUT_T4 { get; set; }

        public double? REACTIVE_ENERGY_OUTPUT_T5 { get; set; }

        public double? REACTIVE_ENERGY_OUTPUT_T6 { get; set; }

        public double? ACTIVE_PEAK_POWER_OUTPUT { get; set; }

        public double? ACTIVE_PEAK_POWER_OUTPUT_T1 { get; set; }

        public double? ACTIVE_PEAK_POWER_OUTPUT_T2 { get; set; }

        public double? ACTIVE_PEAK_POWER_OUTPUT_T3 { get; set; }

        public double? ACTIVE_PEAK_POWER_OUTPUT_T4 { get; set; }

        public double? ACTIVE_PEAK_POWER_OUTPUT_T5 { get; set; }

        public double? ACTIVE_PEAK_POWER_OUTPUT_T6 { get; set; }

        public DateTime? ACTIVE_PEAK_POWER_OUTPUT_TIMESTAMP { get; set; }

        public DateTime? ACTIVE_PEAK_POWER_OUTPUT_T1_TIMESTAMP { get; set; }

        public DateTime? ACTIVE_PEAK_POWER_OUTPUT_T2_TIMESTAMP { get; set; }

        public DateTime? ACTIVE_PEAK_POWER_OUTPUT_T3_TIMESTAMP { get; set; }

        public DateTime? ACTIVE_PEAK_POWER_OUTPUT_T4_TIMESTAMP { get; set; }

        public DateTime? ACTIVE_PEAK_POWER_OUTPUT_T5_TIMESTAMP { get; set; }

        public DateTime? ACTIVE_PEAK_POWER_OUTPUT_T6_TIMESTAMP { get; set; }

        public double? REACTIVE_CAPACITIVE_ENERGY_T1 { get; set; }

        public double? REACTIVE_CAPACITIVE_ENERGY_T2 { get; set; }

        public double? REACTIVE_CAPACITIVE_ENERGY_T3 { get; set; }

        public double? REACTIVE_CAPACITIVE_ENERGY_T4 { get; set; }

        public double? REACTIVE_CAPACITIVE_ENERGY_T5 { get; set; }

        public double? REACTIVE_CAPACITIVE_ENERGY_T6 { get; set; }

        public double? REACTIVE_CAPACITIVE_ENERGY { get; set; }

        public double? REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T1 { get; set; }

        public double? REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T2 { get; set; }

        public double? REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T3 { get; set; }

        public double? REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T4 { get; set; }

        public double? REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T5 { get; set; }

        public double? REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T6 { get; set; }

        public double? REACTIVE_CAPACITIVE_ENERGY_OUTPUT { get; set; }
    }

    public class SMPRMeterContent : ISMPRMeterContent
    {
        public SMPRMeterContent()
        {
            PreviousReadings = new SMPRReadingsMeterContent();
            CurrentReadings = new SMPRReadingsMeterContent();
        }

        public string METER_SERIAL_NUMBER { get; set; }

        public string METER_CODE { get; set; }

        public string NORMAL_STATUS_WORD { get; set; }

        public string EXTENDED_STATUS_WORD { get; set; }

        public string HARDWARE_VERSION { get; set; }

        public string SOFTWARE_VERSION { get; set; }

        public string APP2_SOFTWARE_VERSION { get; set; }

        public string SWVRFIXED { get; set; }

        public bool? DISI_INFORCE { get; set; }

        public int? BIDIR { get; set; }

        public string METER_TYPE { get; set; }

        public string GROUP_TYPE { get; set; }

        public string DT_W6_CURRENT { get; set; }

        public string DT_W_PRODOTTA_T3_CURRENT { get; set; }

        public string W_PRODOTTA_T_CURRENT { get; set; }

        public string ERI_PROD_CURRENT { get; set; }

        public string W2_CURRENT { get; set; }

        public string ET_CURRENT { get; set; }

        public string ERC4_CURRENT { get; set; }

        public string RAT2_CURRENT { get; set; }

        public string ERC2_PROD_CURRENT { get; set; }

        public string OLU { get; set; }

        public string DRAM { get; set; }

        public string W_PRODOTTA_T6_CURRENT { get; set; }

        public string CAPACITY { get; set; }

        public string ET1_CURRENT { get; set; }

        public string RAT5_CURRENT { get; set; }

        public string ERC1_CURRENT { get; set; }

        public string MAG { get; set; }

        public string W6_CURRENT { get; set; }

        public string ET6_CURRENT { get; set; }

        public string DT_W2_CURRENT { get; set; }

        public string W_PRODOTTA_T2_CURRENT { get; set; }

        public string ERI4_PROD_CURRENT { get; set; }

        public string ID_DEVICE { get; set; }

        public string DT_W_PRODOTTA_T6_CURRENT { get; set; }

        public string ERI3_PROD_CURRENT { get; set; }

        public string BASIC_CURRENT { get; set; }

        public string W1_CURRENT { get; set; }

        public string W_PRODOTTA_T3_CURRENT { get; set; }

        public string MANUFACTURING_YEAR { get; set; }

        public string E_PLUS { get; set; }

        public string ENELTEL_INFORCE { get; set; }

        public string DT_W_PRODOTTA_T4_CURRENT { get; set; }

        public string ONSI { get; set; }

        public string ERC1_PROD_CURRENT { get; set; }

        public string DMIS { get; set; }

        public string ERC3_CURRENT { get; set; }

        public string ERC3_PROD_CURRENT { get; set; }

        public string ET4_CURRENT { get; set; }

        public string RAT1_CURRENT { get; set; }

        public string ET_NEG_CURRENT { get; set; }

        public string DFLA { get; set; }

        public string DT_W1_CURRENT { get; set; }

        public string PIC { get; set; }

        public string MANUFACTURER { get; set; }

        public string ERC5_PROD_CURRENT { get; set; }

        public string WOG { get; set; }

        public string INTA { get; set; }

        public string PAD { get; set; }

        public string DT_W5_CURRENT { get; set; }

        public string VRSW_MODEM { get; set; }

        public string SGR { get; set; }

        public string W5_CURRENT { get; set; }

        public string FVP { get; set; }

        public string ALL { get; set; }

        public string DT_W_PRODOTTA_T5_CURRENT { get; set; }

        public string ERI6_PROD_CURRENT { get; set; }

        public string EXTENDED_STATUS_WORD_2 { get; set; }

        public string ERC6_CURRENT { get; set; }

        public string EXTENDED_STATUS_WORD_3 { get; set; }

        public string W_PRODOTTA_T4_CURRENT { get; set; }

        public string DT_W_PRODOTTA_T_CURRENT { get; set; }

        public string ERC2_CURRENT { get; set; }

        public string RAT4_CURRENT { get; set; }

        public string ET3_CURRENT { get; set; }

        public string DT_W_PRODOTTA_T1_CURRENT { get; set; }

        public string SERIAL_NUM_CE { get; set; }

        public string NAMEPLATE_VOLTAGE { get; set; }

        public string DZCR { get; set; }

        public string EMR { get; set; }

        public string TSP { get; set; }

        public string DATE { get; set; }

        public string ERI1_PROD_CURRENT { get; set; }

        public string W4_CURRENT { get; set; }

        public string ERI5_PROD_CURRENT { get; set; }

        public string W_CURRENT { get; set; }

        public string ERI2_PROD_CURRENT { get; set; }

        public string ERC_PROD_CURRENT { get; set; }

        public string AFC { get; set; }

        public string DT_W4_CURRENT { get; set; }

        public string ORD { get; set; }

        public string REVISION { get; set; }

        public string DDSP { get; set; }

        public string W_PRODOTTA_T5_CURRENT { get; set; }

        public string ET3_NEG_CURRENT { get; set; }

        public string ET5_NEG_CURRENT { get; set; }

        public string CPF4 { get; set; }

        public string CPF3 { get; set; }

        public string CPF2 { get; set; }

        public string DT_W_CURRENT { get; set; }

        public string CPF1 { get; set; }

        public string ET2_NEG_CURRENT { get; set; }

        public string ET6_NEG_CURRENT { get; set; }

        public string W3_CURRENT { get; set; }

        public string ERC_CURRENT { get; set; }

        public string ET1_NEG_CURRENT { get; set; }

        public string NOTIFICATION_STATUS_WORD_2 { get; set; }

        public string CAPE { get; set; }

        public string RAT3_CURRENT { get; set; }

        public string ERC5_CURRENT { get; set; }

        public string DT_W_PRODOTTA_T2_CURRENT { get; set; }

        public string ET2_CURRENT { get; set; }

        public string ET4_NEG_CURRENT { get; set; }

        public string TIPO_CE { get; set; }

        public string ERC6_PROD_CURRENT { get; set; }

        public string PUP { get; set; }

        public string TIME { get; set; }

        public string RAT6_CURRENT { get; set; }

        public string ERC4_PROD_CURRENT { get; set; }

        public string ET5_CURRENT { get; set; }

        public string DT_W3_CURRENT { get; set; }

        public string DEEP { get; set; }

        public string SCE1 { get; set; }

        public string SCE2 { get; set; }

        public string RAT_CURRENT { get; set; }

        public string NOTIFICATION_STATUS_WORD { get; set; }

        public string W_PRODOTTA_T1_CURRENT { get; set; }

        public string TSEN { get; set; }

        public string ADCE { get; set; }

        public string CUST_ID_INFORCE { get; set; }

        public ISMPRReadingsMeterContent PreviousReadings { get; private set; }

        public ISMPRReadingsMeterContent CurrentReadings { get; private set; }

        public DateTime? DT_EXECUTION_PREVIOUS { get; set; }

        public string NETWORK_VOLTAGE { get; set; }
    }

    public class SMPRResponse : ISMPRResponse
    {
        public SMPRResponse()
            : this(null, null)
        {
        }

        public SMPRResponse(ITrnBundle request, ITrnBundle response)
        {
            Initialize(request, response);
        }

        private void Initialize(ITrnBundle request, ITrnBundle response)
        {
            RequestRawContent = request?.SerializeAsJson();
            ResponseRawContent = response?.SerializeAsJson();
            ParseSMPRBundle(response);
        }

        //TMBL SM-PR Response parse
        private void ParseSMPRBundle(ITrnBundle bundle)
        {
            if (bundle is not null)
            {
                try
                {
                    ResultCode = (SMPRResultCode)bundle.TryGetInt("MT_RESULT_CODE");
                    IsSuccess = ResultCode == 0;
                    ResultError = bundle.TryGetString("MT_RESULT_ERROR");

                    MT_PACKAGE_VERSION = bundle.TryGetString("MT_PACKAGE_VERSION");
                    MT_PACKAGE_NAME = bundle.TryGetString("MT_PACKAGE_NAME");

                    var content = bundle.TryGetSerializableItem("METER");
                    if (content is not null)
                    {
                        METER = SMPRResponseParser.ParseMeterData(content);
                    }
                    else
                        METER = new SMPRMeterContent();

                    EXECUTION_DATE = bundle.TryGetString("EXECUTION_DATE").TryParseAsExecutionDate();
                }
                catch (Exception ex)
                {
                    ResultCode = SMPRResultCode.Unknown;
                    ResultError = ex.Message;
                }
            }
            else
            {
                ResultCode = SMPRResultCode.Unknown;
                ResultError = "No data returned";
            }
        }

        public bool IsSuccess { get; set; }
        public bool IsPerformed => ResultCode != SMPRResultCode.OperationInterruptedByTheUser;
        public SMPRResultCode ResultCode { get; set; }
        public string ResultError { get; set; }
        public DateTime? EXECUTION_DATE { get; set; }
        public string MT_PACKAGE_VERSION { get; set; }
        public string MT_PACKAGE_NAME { get; set; }
        public ISMPRMeterContent METER { get; set; }
        public string Esito { get; set; }
        public string MT_BUNDLE_DATA_TYPE { get; set; }
        public string COMMAND { get; set; }
        public string RequestRawContent { get; set; }
        public string ResponseRawContent { get; set; }
    }
}