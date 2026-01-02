using System.Collections;
using System.Collections.Generic;

namespace TammMobile.Core.Security
{
    public class TMSwFeatureCodes : IEnumerable<string>
    {
        //Template per Codici profilazione il cui valore inizia con S: public const string X_Y_Z = "V"
        //X = Main
        //Y = Tipo di profilazione
        //Z = Codice profilazione, coincide con V
        //V = Codice profilazione come definito da BE
        public const string Main_ElectricBTBackOfficeActivity_STWF = "STWF";
        public const string Main_StandAloneElectricBTMeter_STBS = "STBS";
        public const string Main_StandAloneElectricGMEMeter_STES = "STES";
        public const string Main_StandAloneGasMeter_STGS = "STGS";
        public const string Main_StandAloneWalkByDriveBy_STHW = "STHW";
        public const string Main_App2AppWorkOrder_STWO = "STWO";
        public const string Main_ConfiguratorWaterMeter_STHS = "STHS";
        public const string Main_MassiveWorkForceDataReadingOrderWalkByDriveBy_STMW = "STMW";

        //Template per codici profilazione dei modelli il cui valore inizia con X: public const string X_Y = "V"
        //X = Model
        //Y = Valore del DeviceModelKind del modello
        //V = Codice profilazione come definito da BE
       public const string Model_AemEusGsm_X001 = "X001";
        public const string Model_AemEus169_X002 = "X002";
        public const string Model_AemEus2169_X003 = "X003";
        public const string Model_CplConcordiaEcor3_X004 = "X004";
        public const string Model_CplConcordiaEg_X005 = "X005";
        public const string Model_CplConcordiaF4_X006 = "X006";
        public const string Model_DeDImpFc_X007 = "X007";
        public const string Model_DresserGprs_X008 = "X008";
        public const string Model_ElgasPicoelcor_X009 = "X009";
        public const string Model_ElsterThemisPlus_X010 = "X010";
        public const string Model_FastModus_X011 = "X011";
        public const string Model_FiorentiniExplorerPlus_X012 = "X012";
        public const string Model_FiorentiniExplorerMini_X013 = "X013";
        public const string Model_FiorentiniExplorerZero_X014 = "X014";
        public const string Model_FiorentiniHm_X015 = "X015";
        public const string Model_FiorentiniHmeGsm_X016 = "X016";
        public const string Model_SamgasRseGsm_X017 = "X017";
        public const string Model_SamgasRse169_X018 = "X018";
        public const string Model_SamgasRseNBIoT_X019 = "X019";
        public const string Model_FiorentiniRsvNBIoT_X020 = "X020";
        public const string Model_FiorentiniSsmNtcNBIoT_X021 = "X021";
        public const string Model_FiorentiniHMIconNBIoT_X022 = "X022";
        public const string Model_FiorentiniSsmIconNBIoT_X023 = "X023";
        public const string Model_FiorentiniSsmIcon250Lte_X024 = "X024";
        public const string Model_FiorentiniSsmIcon169_X025 = "X025";
        public const string Model_HpMeterItaliaGsm_X026 = "X026";
        public const string Model_ItronCorus_X027 = "X027";
        public const string Model_ItronGallusCell_X028 = "X028";
        public const string Model_ItronGallusNet_X029 = "X029";
        public const string Model_ItronGallusSvg_X030 = "X030";
        public const string Model_ItronRf1Svg_X031 = "X031";
        public const string Model_LandisGyr169_X032 = "X032";
        public const string Model_MeterItaliaEcor4_X033 = "X033";
        public const string Model_MeterItaliaEg4Ef4Gsm_X034 = "X034";
        public const string Model_MeterItaliaEg4Ef4169_X035 = "X035";
        public const string Model_MetersitDomusNextGprsIec_X036 = "X036";
        public const string Model_MetersitDomusNext169Iec_X037 = "X037";
        public const string Model_MetersitDomusNext169Dlms_X038 = "X038";
        public const string Model_MetersitDomusNextGprsDlms_X039 = "X039";
        public const string Model_MetersitDomusNext2169Iec_X040 = "X040";
        public const string Model_MetersitDomusNext2GprsIec_X041 = "X041";
        public const string Model_MetersitDomusNext2169Dlms_X042 = "X042";
        public const string Model_MetersitDomusNext2GprsDlms_X043 = "X043";
        public const string Model_MetersitDomusNextNBIoTDlms_X044 = "X044";
        public const string Model_MetersitDomusNextNBIoTIec_X045 = "X045";
        public const string Model_MetrixMx3000_X046 = "X046";
        public const string Model_SacofgasPh_X047 = "X047";
        public const string Model_SiconiaNBIoT_X048 = "X048";
        public const string Model_TecnosystemCubo_X049 = "X049";
        public const string Model_TecnosystemPitagora_X050 = "X050";
        public const string Model_TexnoparkRseGsm_X051 = "X051";
        public const string Model_WaterTechWtNBIoT_X052 = "X052";
        public const string Model_ZennerNBIoT_X053 = "X053";
        public const string Model_ZennerGsm_X054 = "X054";
        public const string Model_DigicomGateway_X055 = "X055";
        public const string Model_MenowattGateway_X056 = "X056";
        public const string Model_TiesseGateway_X057 = "X057";
        public const string Model_Siconia169_X058 = "X058";
        public const string Model_WaterTechNtcNBIoT_X059 = "X059";
        public const string Model_SiconiaNtcNBIoT_X060 = "X060";
        public const string Model_FiorentiniHMIconGprs_X061 = "X061";
        public const string Model_SacofgasEgNBIoT_X062 = "X062";
        public const string Model_MetersitCINBIoTDlms13_X063 = "X063";
        public const string Model_MetersitCINBIoTIec_X064 = "X064";


        public const string Model_FiorentiniAquoLora_X600 = "X600";
        public const string Model_FiorentiniAquoNBIoT_X601 = "X601";

        public const string Model_ActarisSL7000_X800 = "X800";
        public const string Model_CewePrometer_X003 = "X801";
        public const string Model_DpeeT40C_X802 = "X802";
        public const string Model_ElsterA1700_X803 = "X803";
        public const string Model_EmhLZQJ_X804 = "X804";
        public const string Model_IskraMT831_X805 = "X805";
        public const string Model_IskraMT851_X806 = "X806";
        public const string Model_IskraMT860_X807 = "X807";
        public const string Model_IskraMT880_X808 = "X808";
        public const string Model_LandisGyrZmdDlms_X809 = "X809";
        public const string Model_LandisGyrZmdIec_X810 = "X810";
        public const string Model_Siemens7E_X811 = "X811";

        public const string Model_EnelGism_X950 = "X950";
        public const string Model_EnelGist_X951 = "X951";
        public const string Model_EnelGiss_X952 = "X952";
        public const string Model_EnelGemis_X953 = "X953";
        public const string Model_EnelGetis_X954 = "X954";
        public const string Model_EnelGesis_X955 = "X955";

        //Template per codici profilazione UI dipendenti dal servizio/contesto il cui valore inizia con X: public const string C_X_P_Y_Z = "V"
        //C = StandAloneGasMeter/ConfiguratorWaterMeter/StandAloneGMEMeter/StandAloneEnelMeter/BTBackOfficeActivity
        //X = Menu/Card/Button
        //P = Tipo del Parent, coincide con il valore Y del Parent. Vuoto se non è un elemento con un parent (esempio nei Menu è vuoto)
        //Y = Tipo di DeviceActivityCode se X è Menu, Tipo di Card se X è Card, Tipo di Bottone se X è Button
        //Z = Codice profilazione, coincide con V
        //V = Codice profilazione come definito da BE
        public const string StandAloneGasMeter_Button_ImportDeviceSecurityKeysFromFile_XAH0 = "XAH0";
        public const string StandAloneGasMeter_Menu_Installation_XMGI = "XMGI";
        public const string StandAloneGasMeter_Card_Installation_GeneralInformations_XCA0 = "XCA0";
        public const string StandAloneGasMeter_Card_Installation_WakeUpSettings_XCA1 = "XCA1";
        public const string StandAloneGasMeter_Card_Installation_PushScheduler2_XCA2 = "XCA2";
        public const string StandAloneGasMeter_Card_Installation_PushScheduler3_XCA3 = "XCA3";
        public const string StandAloneGasMeter_Card_Installation_PushScheduler1_XCA4 = "XCA4";
        public const string StandAloneGasMeter_Card_Installation_PushScheduler4_XCA5 = "XCA5";
        public const string StandAloneGasMeter_Card_Installation_SimSettings_XCA6 = "XCA6";
        public const string StandAloneGasMeter_Card_Installation_GPRSSettings_XCA7 = "XCA7";
        public const string StandAloneGasMeter_Card_Installation_CommunicationSettings_XCA8 = "XCA8";
        public const string StandAloneGasMeter_Button_Installation_GatewayAffiliation_XAA0 = "XAA0";
        public const string StandAloneGasMeter_Button_Installation_CommunicationTest_XAA1 = "XAA1";
        public const string StandAloneGasMeter_Menu_CommunicationManagement_XMGC = "XMGC";
        public const string StandAloneGasMeter_Card_CommunicationManagement_GeneralInformations_XCB0 = "XCB0";
        public const string StandAloneGasMeter_Card_CommunicationManagement_WakeUpSettings_XCB1 = "XCB1";
        public const string StandAloneGasMeter_Card_CommunicationManagement_PushScheduler2_XCB2 = "XCB2";
        public const string StandAloneGasMeter_Card_CommunicationManagement_PushScheduler3_XCB3 = "XCB3";
        public const string StandAloneGasMeter_Card_CommunicationManagement_PushScheduler1_XCB4 = "XCB4";
        public const string StandAloneGasMeter_Card_CommunicationManagement_PushScheduler4_XCB5 = "XCB5";
        public const string StandAloneGasMeter_Card_CommunicationManagement_SimSettings_XCB6 = "XCB6";
        public const string StandAloneGasMeter_Card_CommunicationManagement_GPRSSettings_XCB7 = "XCB7";
        public const string StandAloneGasMeter_Card_CommunicationManagement_CommunicationSettings_XCB8 = "XCB8";
        public const string StandAloneGasMeter_Card_CommunicationManagement_CommunicationWithGateway_XCBA = "XCBA";
        public const string StandAloneGasMeter_Card_CommunicationManagement_BandsSetup_XCBC = "XCBC";
        public const string StandAloneGasMeter_Button_CommunicationManagement_GatewayAffiliation_XAB0 = "XAB0";
        public const string StandAloneGasMeter_Button_CommunicationManagement_CommunicationTest_XAB1 = "XAB1";
        public const string StandAloneGasMeter_Menu_ValveManagement_XMGV = "XMGV";
        public const string StandAloneGasMeter_Card_ValveManagement_ValveSettings_XCC0 = "XCC0";
        public const string StandAloneGasMeter_Button_ValveManagement_ValveOpening_XAC0 = "XAC0";
        public const string StandAloneGasMeter_Button_ValveManagement_ValveClosing_XAC1 = "XAC1";
        public const string StandAloneGasMeter_Menu_LeakageTest_XMGT = "XMGT";
        public const string StandAloneGasMeter_Card_LeakageTest_LeakageTestSettings_XCD0 = "XCD0";
        public const string StandAloneGasMeter_Menu_DiagnosticsReset_XMGR = "XMGR";
        public const string StandAloneGasMeter_Card_DiagnosticsReset_ResetOptions_XCE0 = "XCE0";
        public const string StandAloneGasMeter_Menu_DataReadings_XMGL = "XMGL";
        public const string StandAloneGasMeter_Card_DataReading_SearchOptions_XCF0 = "XCF0";
        public const string StandAloneGasMeter_Menu_FirmwareUpdate_XMGW = "XMGW";
        public const string StandAloneGasMeter_Card_FirmwareUpdate_OperationDetails_XCG0 = "XCG0";
        public const string StandAloneGasMeter_Menu_AlarmManagement_XMGA = "XMGA";
        public const string StandAloneGasMeter_Card_AlarmManagement_AlarmSettings_XCH0 = "XCH0";
        public const string StandAloneGasMeter_Menu_BatteryChange_XMGB = "XMGB";
        public const string StandAloneGasMeter_Card_BatteryChange_BatteryChangeOptions_XCI0 = "XCI0";
        public const string StandAloneGasMeter_Menu_AdvancedSettings_XMGZ = "XMGZ";
        public const string StandAloneGasMeter_Card_AdvancedSettings_StatusSettings_XCJ0 = "XCJ0";
        public const string StandAloneGasMeter_Card_AdvancedSettings_ProverPulse_XCJ1 = "XCJ1";
        public const string StandAloneGasMeter_Card_AdvancedSettings_DeviceSecurityKeysAssociation_XCJ2 = "XCJ2";
        public const string StandAloneGasMeter_Menu_TotalizersReading_XMG9 = "XMG9";
        public const string StandAloneGasMeter_Card_TotalizersReading_SearchOptions_XCK0 = "XCK0";
        public const string StandAloneGasMeter_Menu_VolumesAlignment_XMGU = "XMGU";
        public const string StandAloneGasMeter_Card_VolumesAlignment_AlignmentSettings_XCL0 = "XCL0";
        public const string ConfiguratorWaterMeter_Button_ImportDeviceSecurityKeysFromFile_XAI0 = "XAI0";
        public const string ConfiguratorWaterMeter_Menu_Installation_XMWI = "XMWI";
        public const string ConfiguratorWaterMeter_Card_Installation_GeneralInformations_XCM0 = "XCM0";
        public const string ConfiguratorWaterMeter_Card_Installation_SimSettings_XCM1 = "XCM1";
        public const string ConfiguratorWaterMeter_Card_Installation_GPRSSettings_XCM2 = "XCM2";
        public const string ConfiguratorWaterMeter_Card_Installation_CommunicationSettings_XCM3 = "XCM3";
        public const string ConfiguratorWaterMeter_Card_Installation_NightConsumptionSetup_XCM4 = "XCM4";
        public const string ConfiguratorWaterMeter_Card_Installation_ConsumptionSetup_XCM5 = "XCM5";
        public const string ConfiguratorWaterMeter_Button_Installation_CommunicationTest_XAD0 = "XAD0";
        public const string ConfiguratorWaterMeter_Button_Installation_LoRaJoin_XAD1 = "XAD1";
        public const string ConfiguratorWaterMeter_Button_Installation_RadioOn_XAD2 = "XAD2";
        public const string ConfiguratorWaterMeter_Menu_CommunicationManagement_XMWC = "XMWC";
        public const string ConfiguratorWaterMeter_Card_CommunicationManagement_SimSettings_XCN0 = "XCN0";
        public const string ConfiguratorWaterMeter_Card_CommunicationManagement_GPRSSettings_XCN1 = "XCN1";
        public const string ConfiguratorWaterMeter_Card_CommunicationManagement_CommunicationSettings_XCN2 = "XCN2";
        public const string ConfiguratorWaterMeter_Card_CommunicationManagement_NBIoTSettings_XCN3 = "XCN3";
        public const string ConfiguratorWaterMeter_Card_CommunicationManagement_LoRaSettings_XCN4 = "XCN4";
        public const string ConfiguratorWaterMeter_Card_CommunicationManagement_MBusSettings_XCN5 = "XCN5";
        public const string ConfiguratorWaterMeter_Button_CommunicationManagement_CommunicationTest_XAE0 = "XAE0";
        public const string ConfiguratorWaterMeter_Button_CommunicationManagement_LoRaJoin_XAE1 = "XAE1";
        public const string ConfiguratorWaterMeter_Button_CommunicationManagement_RadioOn_XAE2 = "XAE2";
        public const string ConfiguratorWaterMeter_Menu_DiagnosticsReset_XMWR = "XMWR";
        public const string ConfiguratorWaterMeter_Card_DiagnosticsReset_ResetOptions_XCO0 = "XCO0";
        public const string StandAloneGMEMeter_Button_ImportDeviceSecurityKeysFromFile_XAJ0 = "XAJ0";
        public const string StandAloneGMEMeter_Menu_Installation_XMEI = "XMEI";
        public const string StandAloneGMEMeter_Card_Installation_GeneralInformations_XCP0 = "XCP0";
        public const string StandAloneGMEMeter_Button_Installation_CommunicationTest_XAF0 = "XAF0";
        public const string StandAloneGMEMeter_Menu_CommunicationManagement_XMEC = "XMEC";
        public const string StandAloneGMEMeter_Button_CommunicationManagement_CommunicationTest_XAG0 = "XAG0";
        public const string StandAloneGMEMeter_Menu_DataReadings_XMEL = "XMEL";
        public const string StandAloneGMEMeter_Card_DataReading_SearchOptions_XCQ0 = "XCQ0";
        public const string StandAloneEnelMeter_Menu_AccountTransfer_XMB0 = "XMB0";
        public const string StandAloneEnelMeter_Menu_DataReadings_XMB1 = "XMB1";
        public const string StandAloneEnelMeter_Menu_LoadProfilesReading_XMB2 = "XMB2";
        public const string StandAloneEnelMeter_Menu_Installation_XMB3 = "XMB3";
        public const string StandAloneEnelMeter_Menu_Removal_XMB4 = "XMB4";
        public const string StandAloneEnelMeter_Menu_DiagnosticsReset_XMB5 = "XMB5";
        public const string StandAloneEnelMeter_Menu_SupplyActivationPostArrearage_XMB6 = "XMB6";
        public const string StandAloneEnelMeter_Menu_SupplyDisconnection_XMB7 = "XMB7";
        public const string StandAloneEnelMeter_Menu_SupplyReductionForArrearage_XMB8 = "XMB8";
        public const string StandAloneEnelMeter_Menu_SupplyDisconnectionForArrearage_XMB9 = "XMB9";
        public const string StandAloneEnelMeter_Menu_Reprogramming_XMBA = "XMBA";
        public const string StandAloneEnelMeter_Menu_SupplyActivation_XMBB = "XMBB";
        public const string StandAloneEnelMeter_Menu_ContractDataVariations_XMBC = "XMBC";
        public const string StandAloneEnelMeter_Menu_DisplayReprogramming_XMBD = "XMBD";
        public const string StandAloneEnelMeter_Menu_TariffReprogramming_XMBE = "XMBE";
        public const string StandAloneEnelMeter_Menu_LanguageReprogramming_XMBF = "XMBF";
        public const string BTBackOfficeActivity_Menu_EmergencyInstallation_XMOI = "XMOI";
        public const string BTBackOfficeActivity_Menu_DiagnosticsReset_XMOR = "XMOR";

        private readonly List<string> _codes = new List<string>();

        public static readonly IEnumerable<string> AllSwFeatureCodes = new List<string>
        {
             Main_ElectricBTBackOfficeActivity_STWF,
             Main_StandAloneElectricBTMeter_STBS,
             Main_StandAloneElectricGMEMeter_STES,
             Main_StandAloneGasMeter_STGS,
             Main_StandAloneWalkByDriveBy_STHW,
             Main_App2AppWorkOrder_STWO,
             Main_ConfiguratorWaterMeter_STHS,
             Main_MassiveWorkForceDataReadingOrderWalkByDriveBy_STMW,

             Model_ActarisSL7000_X800,
             Model_AemEusGsm_X001,
             Model_AemEus169_X002,
             Model_AemEus2169_X003 ,
             Model_CewePrometer_X003 ,
             Model_CplConcordiaEcor3_X004 ,
             Model_CplConcordiaEg_X005 ,
             Model_CplConcordiaF4_X006 ,
             Model_DeDImpFc_X007 ,
             Model_DigicomGateway_X055 ,
             Model_DpeeT40C_X802,
             Model_DresserGprs_X008 ,
             Model_ElgasPicoelcor_X009,
             Model_ElsterA1700_X803,
             Model_ElsterThemisPlus_X010 ,
             Model_EmhLZQJ_X804 ,
             Model_EnelGism_X950 ,
             Model_EnelGist_X951 ,
             Model_EnelGiss_X952 ,
             Model_EnelGemis_X953,
             Model_EnelGetis_X954 ,
             Model_EnelGesis_X955 ,
             Model_FastModus_X011 ,
             Model_FiorentiniExplorerPlus_X012 ,
             Model_FiorentiniExplorerMini_X013 ,
             Model_FiorentiniExplorerZero_X014 ,
             Model_FiorentiniHm_X015,
             Model_FiorentiniHmeGsm_X016 ,
             Model_SamgasRseGsm_X017 ,
             Model_SamgasRse169_X018 ,
             Model_SamgasRseNBIoT_X019 ,
             Model_FiorentiniRsvNBIoT_X020 ,
             Model_FiorentiniSsmNtcNBIoT_X021,
             Model_FiorentiniHMIconNBIoT_X022 ,
             Model_FiorentiniSsmIconNBIoT_X023 ,
             Model_FiorentiniSsmIcon250Lte_X024 ,
             Model_FiorentiniSsmIcon169_X025 ,
             Model_FiorentiniAquoLora_X600 ,
             Model_FiorentiniAquoNBIoT_X601 ,
             Model_HpMeterItaliaGsm_X026 ,
             Model_IskraMT831_X805 ,
             Model_IskraMT851_X806 ,
             Model_IskraMT860_X807 ,
             Model_IskraMT880_X808 ,
             Model_ItronCorus_X027 ,
             Model_ItronGallusCell_X028 ,
             Model_ItronGallusNet_X029 ,
             Model_ItronGallusSvg_X030 ,
             Model_ItronRf1Svg_X031 ,
             Model_LandisGyr169_X032 ,
             Model_LandisGyrZmdDlms_X809 ,
             Model_LandisGyrZmdIec_X810 ,
             Model_MenowattGateway_X056 ,
             Model_MeterItaliaEcor4_X033 ,
             Model_MeterItaliaEg4Ef4Gsm_X034,
             Model_MeterItaliaEg4Ef4169_X035 ,
             Model_MetersitDomusNextGprsIec_X036 ,
             Model_MetersitDomusNext169Iec_X037 ,
             Model_MetersitDomusNext169Dlms_X038 ,
             Model_MetersitDomusNextGprsDlms_X039 ,
             Model_MetersitDomusNext2169Iec_X040 ,
             Model_MetersitDomusNext2GprsIec_X041 ,
             Model_MetersitDomusNext2169Dlms_X042 ,
             Model_MetersitDomusNext2GprsDlms_X043 ,
             Model_MetersitDomusNextNBIoTDlms_X044 ,
             Model_MetersitDomusNextNBIoTIec_X045 ,
             Model_MetrixMx3000_X046 ,
             Model_SacofgasPh_X047 ,
             Model_SiconiaNBIoT_X048 ,
             Model_Siconia169_X058 ,
             Model_Siemens7E_X811 ,
             Model_TecnosystemCubo_X049 ,
             Model_TecnosystemPitagora_X050 ,
             Model_TexnoparkRseGsm_X051 ,
             Model_TiesseGateway_X057 ,
             Model_WaterTechWtNBIoT_X052,
             Model_ZennerNBIoT_X053 ,
             Model_ZennerGsm_X054 ,
             Model_SacofgasEgNBIoT_X062,
             Model_MetersitCINBIoTDlms13_X063,
             Model_MetersitCINBIoTIec_X064,

              StandAloneGasMeter_Button_ImportDeviceSecurityKeysFromFile_XAH0,
              StandAloneGasMeter_Menu_Installation_XMGI,
              StandAloneGasMeter_Card_Installation_GeneralInformations_XCA0,
              StandAloneGasMeter_Card_Installation_WakeUpSettings_XCA1,
              StandAloneGasMeter_Card_Installation_PushScheduler2_XCA2,
              StandAloneGasMeter_Card_Installation_PushScheduler3_XCA3,
              StandAloneGasMeter_Card_Installation_PushScheduler1_XCA4,
              StandAloneGasMeter_Card_Installation_PushScheduler4_XCA5,
              StandAloneGasMeter_Card_Installation_SimSettings_XCA6,
              StandAloneGasMeter_Card_Installation_GPRSSettings_XCA7,
              StandAloneGasMeter_Card_Installation_CommunicationSettings_XCA8,
              StandAloneGasMeter_Button_Installation_GatewayAffiliation_XAA0,
              StandAloneGasMeter_Button_Installation_CommunicationTest_XAA1,
              StandAloneGasMeter_Menu_CommunicationManagement_XMGC,
              StandAloneGasMeter_Card_CommunicationManagement_GeneralInformations_XCB0,
              StandAloneGasMeter_Card_CommunicationManagement_WakeUpSettings_XCB1,
              StandAloneGasMeter_Card_CommunicationManagement_PushScheduler2_XCB2,
              StandAloneGasMeter_Card_CommunicationManagement_PushScheduler3_XCB3,
              StandAloneGasMeter_Card_CommunicationManagement_PushScheduler1_XCB4,
              StandAloneGasMeter_Card_CommunicationManagement_PushScheduler4_XCB5,
              StandAloneGasMeter_Card_CommunicationManagement_SimSettings_XCB6,
              StandAloneGasMeter_Card_CommunicationManagement_GPRSSettings_XCB7,
              StandAloneGasMeter_Card_CommunicationManagement_CommunicationSettings_XCB8,
              StandAloneGasMeter_Card_CommunicationManagement_CommunicationWithGateway_XCBA,
              StandAloneGasMeter_Card_CommunicationManagement_BandsSetup_XCBC,
              StandAloneGasMeter_Button_CommunicationManagement_GatewayAffiliation_XAB0,
              StandAloneGasMeter_Button_CommunicationManagement_CommunicationTest_XAB1,
              StandAloneGasMeter_Menu_ValveManagement_XMGV,
              StandAloneGasMeter_Card_ValveManagement_ValveSettings_XCC0 ,
              StandAloneGasMeter_Button_ValveManagement_ValveOpening_XAC0,
              StandAloneGasMeter_Button_ValveManagement_ValveClosing_XAC1,
              StandAloneGasMeter_Menu_LeakageTest_XMGT,
              StandAloneGasMeter_Card_LeakageTest_LeakageTestSettings_XCD0,
              StandAloneGasMeter_Menu_DiagnosticsReset_XMGR,
              StandAloneGasMeter_Card_DiagnosticsReset_ResetOptions_XCE0 ,
              StandAloneGasMeter_Menu_DataReadings_XMGL,
              StandAloneGasMeter_Card_DataReading_SearchOptions_XCF0,
              StandAloneGasMeter_Menu_FirmwareUpdate_XMGW,
              StandAloneGasMeter_Card_FirmwareUpdate_OperationDetails_XCG0 ,
              StandAloneGasMeter_Menu_AlarmManagement_XMGA,
              StandAloneGasMeter_Card_AlarmManagement_AlarmSettings_XCH0,
              StandAloneGasMeter_Menu_BatteryChange_XMGB,
              StandAloneGasMeter_Card_BatteryChange_BatteryChangeOptions_XCI0,
              StandAloneGasMeter_Menu_AdvancedSettings_XMGZ,
              StandAloneGasMeter_Card_AdvancedSettings_StatusSettings_XCJ0 ,
              StandAloneGasMeter_Card_AdvancedSettings_ProverPulse_XCJ1,
              StandAloneGasMeter_Card_AdvancedSettings_DeviceSecurityKeysAssociation_XCJ2,
              StandAloneGasMeter_Menu_TotalizersReading_XMG9,
              StandAloneGasMeter_Card_TotalizersReading_SearchOptions_XCK0,
              StandAloneGasMeter_Menu_VolumesAlignment_XMGU ,
              StandAloneGasMeter_Card_VolumesAlignment_AlignmentSettings_XCL0 ,
              ConfiguratorWaterMeter_Button_ImportDeviceSecurityKeysFromFile_XAI0 ,
              ConfiguratorWaterMeter_Menu_Installation_XMWI ,
              ConfiguratorWaterMeter_Card_Installation_GeneralInformations_XCM0,
              ConfiguratorWaterMeter_Card_Installation_SimSettings_XCM1,
              ConfiguratorWaterMeter_Card_Installation_GPRSSettings_XCM2,
              ConfiguratorWaterMeter_Card_Installation_CommunicationSettings_XCM3 ,
              ConfiguratorWaterMeter_Card_Installation_NightConsumptionSetup_XCM4 ,
              ConfiguratorWaterMeter_Card_Installation_ConsumptionSetup_XCM5,
              ConfiguratorWaterMeter_Button_Installation_CommunicationTest_XAD0 ,
              ConfiguratorWaterMeter_Button_Installation_LoRaJoin_XAD1,
              ConfiguratorWaterMeter_Button_Installation_RadioOn_XAD2 ,
              ConfiguratorWaterMeter_Menu_CommunicationManagement_XMWC ,
              ConfiguratorWaterMeter_Card_CommunicationManagement_SimSettings_XCN0 ,
              ConfiguratorWaterMeter_Card_CommunicationManagement_GPRSSettings_XCN1 ,
              ConfiguratorWaterMeter_Card_CommunicationManagement_CommunicationSettings_XCN2,
              ConfiguratorWaterMeter_Card_CommunicationManagement_NBIoTSettings_XCN3 ,
              ConfiguratorWaterMeter_Card_CommunicationManagement_LoRaSettings_XCN4 ,
              ConfiguratorWaterMeter_Card_CommunicationManagement_MBusSettings_XCN5,
              ConfiguratorWaterMeter_Button_CommunicationManagement_CommunicationTest_XAE0 ,
              ConfiguratorWaterMeter_Button_CommunicationManagement_LoRaJoin_XAE1 ,
              ConfiguratorWaterMeter_Button_CommunicationManagement_RadioOn_XAE2 ,
              ConfiguratorWaterMeter_Menu_DiagnosticsReset_XMWR ,
              ConfiguratorWaterMeter_Card_DiagnosticsReset_ResetOptions_XCO0 ,
              StandAloneGMEMeter_Button_ImportDeviceSecurityKeysFromFile_XAJ0,
              StandAloneGMEMeter_Menu_Installation_XMEI ,
              StandAloneGMEMeter_Card_Installation_GeneralInformations_XCP0 ,
              StandAloneGMEMeter_Button_Installation_CommunicationTest_XAF0 ,
              StandAloneGMEMeter_Menu_CommunicationManagement_XMEC ,
              StandAloneGMEMeter_Button_CommunicationManagement_CommunicationTest_XAG0 ,
              StandAloneGMEMeter_Menu_DataReadings_XMEL ,
              StandAloneGMEMeter_Card_DataReading_SearchOptions_XCQ0 ,
              StandAloneEnelMeter_Menu_AccountTransfer_XMB0 ,
              StandAloneEnelMeter_Menu_DataReadings_XMB1 ,
              StandAloneEnelMeter_Menu_LoadProfilesReading_XMB2 ,
              StandAloneEnelMeter_Menu_Installation_XMB3 ,
              StandAloneEnelMeter_Menu_Removal_XMB4 ,
              StandAloneEnelMeter_Menu_DiagnosticsReset_XMB5 ,
              StandAloneEnelMeter_Menu_SupplyActivationPostArrearage_XMB6 ,
              StandAloneEnelMeter_Menu_SupplyDisconnection_XMB7 ,
              StandAloneEnelMeter_Menu_SupplyReductionForArrearage_XMB8 ,
              StandAloneEnelMeter_Menu_SupplyDisconnectionForArrearage_XMB9,
              StandAloneEnelMeter_Menu_Reprogramming_XMBA ,
              StandAloneEnelMeter_Menu_SupplyActivation_XMBB ,
              StandAloneEnelMeter_Menu_ContractDataVariations_XMBC ,
              StandAloneEnelMeter_Menu_DisplayReprogramming_XMBD ,
              StandAloneEnelMeter_Menu_TariffReprogramming_XMBE ,
              StandAloneEnelMeter_Menu_LanguageReprogramming_XMBF,
              BTBackOfficeActivity_Menu_EmergencyInstallation_XMOI ,
              BTBackOfficeActivity_Menu_DiagnosticsReset_XMOR ,
        };

        public IEnumerator<string> GetEnumerator() => _codes.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => _codes.GetEnumerator();
    }
}
