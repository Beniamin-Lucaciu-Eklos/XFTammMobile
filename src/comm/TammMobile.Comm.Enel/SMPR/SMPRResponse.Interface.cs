using System;

namespace TammMobile.Comm.Enel.SMPR
{
    public interface ISMPRResponse
    {
        bool IsSuccess { get; set; }
        bool IsPerformed { get; }
        SMPRResultCode ResultCode { get; set; }
        string ResultError { get; set; }
        DateTime? EXECUTION_DATE { get; set; }
        string MT_PACKAGE_VERSION { get; set; }
        string MT_PACKAGE_NAME { get; set; }
        ISMPRMeterContent METER { get; set; }
        string Esito { get; set; }
        string MT_BUNDLE_DATA_TYPE { get; set; }
        string COMMAND { get; set; }
        string RequestRawContent { get; set; }
        string ResponseRawContent { get; set; }
    }

    public interface ISMPRReadingsMeterContent
    {
        double? ACTIVE_ENERGY { get; set; }

        double? REACTIVE_ENERGY { get; set; }

        double? ACTIVE_ENERGY_T1 { get; set; }

        double? REACTIVE_ENERGY_T1 { get; set; }

        double? ACTIVE_ENERGY_T2 { get; set; }

        double? REACTIVE_ENERGY_T2 { get; set; }

        double? ACTIVE_ENERGY_T3 { get; set; }

        double? REACTIVE_ENERGY_T3 { get; set; }

        double? ACTIVE_ENERGY_T4 { get; set; }

        double? REACTIVE_ENERGY_T4 { get; set; }

        double? ACTIVE_ENERGY_T5 { get; set; }

        double? REACTIVE_ENERGY_T5 { get; set; }

        double? ACTIVE_ENERGY_T6 { get; set; }

        double? REACTIVE_ENERGY_T6 { get; set; }

        double? ACTIVE_PEAK_POWER { get; set; }

        double? ACTIVE_PEAK_POWER_T1 { get; set; }

        double? ACTIVE_PEAK_POWER_T2 { get; set; }

        double? ACTIVE_PEAK_POWER_T3 { get; set; }

        double? ACTIVE_PEAK_POWER_T4 { get; set; }

        double? ACTIVE_PEAK_POWER_T5 { get; set; }

        double? ACTIVE_PEAK_POWER_T6 { get; set; }

        DateTime? ACTIVE_PEAK_POWER_TIMESTAMP { get; set; }

        DateTime? ACTIVE_PEAK_POWER_T1_TIMESTAMP { get; set; }

        DateTime? ACTIVE_PEAK_POWER_T2_TIMESTAMP { get; set; }

        DateTime? ACTIVE_PEAK_POWER_T3_TIMESTAMP { get; set; }

        DateTime? ACTIVE_PEAK_POWER_T4_TIMESTAMP { get; set; }

        DateTime? ACTIVE_PEAK_POWER_T5_TIMESTAMP { get; set; }

        DateTime? ACTIVE_PEAK_POWER_T6_TIMESTAMP { get; set; }

        double? ACTIVE_ENERGY_OUTPUT { get; set; }

        double? ACTIVE_ENERGY_OUTPUT_T1 { get; set; }

        double? ACTIVE_ENERGY_OUTPUT_T2 { get; set; }

        double? ACTIVE_ENERGY_OUTPUT_T3 { get; set; }

        double? ACTIVE_ENERGY_OUTPUT_T4 { get; set; }

        double? ACTIVE_ENERGY_OUTPUT_T5 { get; set; }

        double? ACTIVE_ENERGY_OUTPUT_T6 { get; set; }

        double? REACTIVE_ENERGY_OUTPUT { get; set; }

        double? REACTIVE_ENERGY_OUTPUT_T1 { get; set; }

        double? REACTIVE_ENERGY_OUTPUT_T2 { get; set; }

        double? REACTIVE_ENERGY_OUTPUT_T3 { get; set; }

        double? REACTIVE_ENERGY_OUTPUT_T4 { get; set; }

        double? REACTIVE_ENERGY_OUTPUT_T5 { get; set; }

        double? REACTIVE_ENERGY_OUTPUT_T6 { get; set; }

        double? ACTIVE_PEAK_POWER_OUTPUT { get; set; }

        double? ACTIVE_PEAK_POWER_OUTPUT_T1 { get; set; }

        double? ACTIVE_PEAK_POWER_OUTPUT_T2 { get; set; }

        double? ACTIVE_PEAK_POWER_OUTPUT_T3 { get; set; }

        double? ACTIVE_PEAK_POWER_OUTPUT_T4 { get; set; }

        double? ACTIVE_PEAK_POWER_OUTPUT_T5 { get; set; }

        double? ACTIVE_PEAK_POWER_OUTPUT_T6 { get; set; }

        DateTime? ACTIVE_PEAK_POWER_OUTPUT_TIMESTAMP { get; set; }

        DateTime? ACTIVE_PEAK_POWER_OUTPUT_T1_TIMESTAMP { get; set; }

        DateTime? ACTIVE_PEAK_POWER_OUTPUT_T2_TIMESTAMP { get; set; }

        DateTime? ACTIVE_PEAK_POWER_OUTPUT_T3_TIMESTAMP { get; set; }

        DateTime? ACTIVE_PEAK_POWER_OUTPUT_T4_TIMESTAMP { get; set; }

        DateTime? ACTIVE_PEAK_POWER_OUTPUT_T5_TIMESTAMP { get; set; }

        DateTime? ACTIVE_PEAK_POWER_OUTPUT_T6_TIMESTAMP { get; set; }

        double? REACTIVE_CAPACITIVE_ENERGY_T1 { get; set; }

        double? REACTIVE_CAPACITIVE_ENERGY_T2 { get; set; }

        double? REACTIVE_CAPACITIVE_ENERGY_T3 { get; set; }

        double? REACTIVE_CAPACITIVE_ENERGY_T4 { get; set; }

        double? REACTIVE_CAPACITIVE_ENERGY_T5 { get; set; }

        double? REACTIVE_CAPACITIVE_ENERGY_T6 { get; set; }

        double? REACTIVE_CAPACITIVE_ENERGY { get; set; }

        double? REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T1 { get; set; }

        double? REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T2 { get; set; }

        double? REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T3 { get; set; }

        double? REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T4 { get; set; }

        double? REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T5 { get; set; }

        double? REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T6 { get; set; }

        double? REACTIVE_CAPACITIVE_ENERGY_OUTPUT { get; set; }
    }

    public interface ISMPRMeterContent
    {
        string METER_SERIAL_NUMBER { get; set; }

        /// <summary>
        /// ADMeter*: PLC Meter Identifier
        /// </summary>
        string METER_CODE { get; set; }

        /// <summary>
        /// Normal Status Word: The normal status word related to readings on current Meter
        /// </summary>
        string NORMAL_STATUS_WORD { get; set; }

        /// <summary>
        /// Extended Status Word: The extended status word related to readings on current Meter
        /// </summary>
        string EXTENDED_STATUS_WORD { get; set; }

        string HARDWARE_VERSION { get; set; }

        string SOFTWARE_VERSION { get; set; }

        string APP2_SOFTWARE_VERSION { get; set; }

        /// <summary>
        /// Fixed SW Version*: Version of firmware that cannot be modified by software upload
        /// </summary>
        string SWVRFIXED { get; set; }

        /// <summary>
        /// DisconnectableSupply: it indicates if the supply could be cut (true/false)
        /// </summary>
        bool? DISI_INFORCE { get; set; }

        /// <summary>
        /// Bidirectional Flag: It indicates if the supply is a bidirectional one
        /// </summary>
        int? BIDIR { get; set; }

        /// <summary>
        /// Technology: It indicates the Meter Technology Type
        /// </summary>
        string METER_TYPE { get; set; }

        string GROUP_TYPE { get; set; }

        string DT_W6_CURRENT { get; set; }

        string DT_W_PRODOTTA_T3_CURRENT { get; set; }

        string W_PRODOTTA_T_CURRENT { get; set; }

        string ERI_PROD_CURRENT { get; set; }

        string W2_CURRENT { get; set; }

        string ET_CURRENT { get; set; }

        string ERC4_CURRENT { get; set; }

        string RAT2_CURRENT { get; set; }

        string ERC2_PROD_CURRENT { get; set; }

        string OLU { get; set; }

        string DRAM { get; set; }

        string W_PRODOTTA_T6_CURRENT { get; set; }

        string CAPACITY { get; set; }

        string ET1_CURRENT { get; set; }

        string RAT5_CURRENT { get; set; }

        string ERC1_CURRENT { get; set; }

        string MAG { get; set; }

        string W6_CURRENT { get; set; }

        string ET6_CURRENT { get; set; }

        string DT_W2_CURRENT { get; set; }

        string W_PRODOTTA_T2_CURRENT { get; set; }

        string ERI4_PROD_CURRENT { get; set; }

        string ID_DEVICE { get; set; }

        string DT_W_PRODOTTA_T6_CURRENT { get; set; }

        string ERI3_PROD_CURRENT { get; set; }

        string BASIC_CURRENT { get; set; }

        string W1_CURRENT { get; set; }

        string W_PRODOTTA_T3_CURRENT { get; set; }

        string MANUFACTURING_YEAR { get; set; }

        string E_PLUS { get; set; }

        string ENELTEL_INFORCE { get; set; }

        string DT_W_PRODOTTA_T4_CURRENT { get; set; }

        string ONSI { get; set; }

        string ERC1_PROD_CURRENT { get; set; }

        string DMIS { get; set; }

        string ERC3_CURRENT { get; set; }

        string ERC3_PROD_CURRENT { get; set; }

        string ET4_CURRENT { get; set; }

        string RAT1_CURRENT { get; set; }

        string ET_NEG_CURRENT { get; set; }

        string DFLA { get; set; }

        string DT_W1_CURRENT { get; set; }

        string PIC { get; set; }

        string MANUFACTURER { get; set; }

        string ERC5_PROD_CURRENT { get; set; }

        string WOG { get; set; }

        string INTA { get; set; }

        string PAD { get; set; }

        string DT_W5_CURRENT { get; set; }

        string VRSW_MODEM { get; set; }

        string SGR { get; set; }

        string W5_CURRENT { get; set; }

        string FVP { get; set; }

        string ALL { get; set; }

        string DT_W_PRODOTTA_T5_CURRENT { get; set; }

        string ERI6_PROD_CURRENT { get; set; }

        string EXTENDED_STATUS_WORD_2 { get; set; }

        string ERC6_CURRENT { get; set; }

        string EXTENDED_STATUS_WORD_3 { get; set; }

        string W_PRODOTTA_T4_CURRENT { get; set; }

        string DT_W_PRODOTTA_T_CURRENT { get; set; }

        string ERC2_CURRENT { get; set; }

        string RAT4_CURRENT { get; set; }

        string ET3_CURRENT { get; set; }

        string DT_W_PRODOTTA_T1_CURRENT { get; set; }

        string SERIAL_NUM_CE { get; set; }

        string NAMEPLATE_VOLTAGE { get; set; }

        string DZCR { get; set; }

        string EMR { get; set; }

        string TSP { get; set; }

        string DATE { get; set; }

        string ERI1_PROD_CURRENT { get; set; }

        string W4_CURRENT { get; set; }

        string ERI5_PROD_CURRENT { get; set; }

        string W_CURRENT { get; set; }

        string ERI2_PROD_CURRENT { get; set; }

        string ERC_PROD_CURRENT { get; set; }

        string AFC { get; set; }

        string DT_W4_CURRENT { get; set; }

        string ORD { get; set; }

        string REVISION { get; set; }

        string DDSP { get; set; }

        string W_PRODOTTA_T5_CURRENT { get; set; }

        string ET3_NEG_CURRENT { get; set; }

        string ET5_NEG_CURRENT { get; set; }

        string CPF4 { get; set; }

        string CPF3 { get; set; }

        string CPF2 { get; set; }

        string DT_W_CURRENT { get; set; }

        string CPF1 { get; set; }

        string ET2_NEG_CURRENT { get; set; }

        string ET6_NEG_CURRENT { get; set; }

        string W3_CURRENT { get; set; }

        string ERC_CURRENT { get; set; }

        string ET1_NEG_CURRENT { get; set; }

        string NOTIFICATION_STATUS_WORD_2 { get; set; }

        string CAPE { get; set; }

        string RAT3_CURRENT { get; set; }

        string ERC5_CURRENT { get; set; }

        string DT_W_PRODOTTA_T2_CURRENT { get; set; }

        string ET2_CURRENT { get; set; }

        string ET4_NEG_CURRENT { get; set; }

        string TIPO_CE { get; set; }

        string ERC6_PROD_CURRENT { get; set; }

        string PUP { get; set; }

        string TIME { get; set; }

        string RAT6_CURRENT { get; set; }

        string ERC4_PROD_CURRENT { get; set; }

        string ET5_CURRENT { get; set; }

        string DT_W3_CURRENT { get; set; }

        string DEEP { get; set; }

        string SCE1 { get; set; }

        string SCE2 { get; set; }

        string RAT_CURRENT { get; set; }

        string NOTIFICATION_STATUS_WORD { get; set; }

        string W_PRODOTTA_T1_CURRENT { get; set; }

        /// <summary>
        /// TSEN: Defines the behavior of the Meter in case of tamper that must be programmed
        /// </summary>
        string TSEN { get; set; }

        /// <summary>
        /// ADCE: MAC address of the modem of the meter
        /// </summary>
        string ADCE { get; set; }

        string CUST_ID_INFORCE { get; set; }

        ISMPRReadingsMeterContent PreviousReadings { get; }

        ISMPRReadingsMeterContent CurrentReadings { get; }

        DateTime? DT_EXECUTION_PREVIOUS { get; set; }

        string NETWORK_VOLTAGE { get; set; }
    }
}
