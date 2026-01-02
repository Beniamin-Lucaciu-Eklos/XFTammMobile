using DBEnum;
using SharedDataStore;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices.Models;

/// <summary>
/// Represents the different kinds of device models.
/// </summary>
public enum DeviceModelKind
{
    [DBValue(""), HesProtocolCode("")]
    Undefined,

    [DBValue("ENEL_DIRECT"), TrnCategory(DeviceModelCategory.BT), HesProtocolCode("ENEL_DIRECT")]
    EnelDirect,
    [DBValue("ENEL_SEMIDIRECT"), TrnCategory(DeviceModelCategory.BT), HesProtocolCode("ENEL_SEMIDIRECT")]
    EnelSemiDirect,
    [DBValue("ENEL_1G_GISM"), TrnCategory(DeviceModelCategory.BT), CostruttoreHesProtocolCode(Costruttore.ENEL_1G_GISM)]
    EnelGism,
    [DBValue("ENEL_1G_GISS"), TrnCategory(DeviceModelCategory.BT), CostruttoreHesProtocolCode(Costruttore.ENEL_1G_GISS)]
    EnelGiss,
    [DBValue("ENEL_1G_GIST"), TrnCategory(DeviceModelCategory.BT), CostruttoreHesProtocolCode(Costruttore.ENEL_1G_GIST)]
    EnelGist,
    [DBValue("ENEL_2G_GEMIS"), TrnCategory(DeviceModelCategory.BT), CostruttoreHesProtocolCode(Costruttore.ENEL_2G_GEMIS)]
    EnelGemis,
    [DBValue("ENEL_2G_GETIS"), TrnCategory(DeviceModelCategory.BT), CostruttoreHesProtocolCode(Costruttore.ENEL_2G_GETIS)]
    EnelGetis,
    [DBValue("ENEL_2G_GESIS"), TrnCategory(DeviceModelCategory.BT), HesProtocolCode("ENEL_2G_GESIS")]
    EnelGesis,
    [DBValue("SAMGAS_RSE_GSM"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.FIORENTINI_RSE_GSM)]
    SamgasRseGsm,
    [DBValue("SAMGAS_RSE_NBIOT"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.FIORENTINI_RSE_NBIOT)]
    SamgasRseNBIoT,
    [DBValue("SAMGAS_RSE_169"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.FIORENTINI_RSE_169)]
    SamgasRse169,
    [DBValue("ISKRAMT860"), TrnCategory(DeviceModelCategory.GME), CostruttoreHesProtocolCode(Costruttore.ISKRA_IEC62056)]
    IskraMT860,
    [DBValue("ISKRAMT880"), TrnCategory(DeviceModelCategory.GME), CostruttoreHesProtocolCode(Costruttore.ISKRA_DLMS)]
    IskraMT880,
    [DBValue("ISKRAMT831"), TrnCategory(DeviceModelCategory.GME), CostruttoreHesProtocolCode(Costruttore.ISKRA_IEC62056)]
    IskraMT831,
    [DBValue("ISKRAMT851"), TrnCategory(DeviceModelCategory.GME), CostruttoreHesProtocolCode(Costruttore.ISKRA_IEC62056)]
    IskraMT851,
    [DBValue("SIEMENS_7E"), TrnCategory(DeviceModelCategory.GME), CostruttoreHesProtocolCode(Costruttore.SIEMENS)]
    Siemens7E,
    [DBValue("ACTARIS_SL7000"), TrnCategory(DeviceModelCategory.GME), CostruttoreHesProtocolCode(Costruttore.ACTARIS)]
    ActarisSL7000,
    [DBValue("LANDISGYR_ZMD"), TrnCategory(DeviceModelCategory.GME), CostruttoreHesProtocolCode(Costruttore.LANDISGYR)]
    LandisGyrZmdDlms,
    [DBValue("LANDISGYR_IEC"), TrnCategory(DeviceModelCategory.GME), CostruttoreHesProtocolCode(Costruttore.LANDISGYR_IEC62056)]
    LandisGyrZmdIec,
    [DBValue("EMH_LZQJ"), TrnCategory(DeviceModelCategory.GME), CostruttoreHesProtocolCode(Costruttore.EMH)]
    EmhLZQJ,
    [DBValue("ELSTER_A1700"), TrnCategory(DeviceModelCategory.GME), CostruttoreHesProtocolCode(Costruttore.ELSTER_A1700)]
    ElsterA1700,
    [DBValue("FIORENTINI_SSM_ICON250_LTE"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.FIORENTINI_SSM_ICON250_LTE)]
    FiorentiniSsmIcon250Lte,
    [DBValue("FIORENTINI_SSM_ICON_NBIOT"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.FIORENTINI_SSM_ICON_NBIOT)]
    FiorentiniSsmIconNBIoT,
    [DBValue("FIORENTINI_SSM_NTC_NBIOT"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.FIORENTINI_SSM_NTC_NBIOT)]
    FiorentiniSsmNtcNBIoT,
    [DBValue("FIORENTINI_RSV_NBIOT"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.FIORENTINI_RSV_NBIOT)]
    FiorentiniRsvNBIoT,
    [DBValue("FIORENTINI_HME_GSM"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.FIORENTINI_HME_GPRS)]
    FiorentiniHmeGsm,
    [DBValue("TEXNOPARK_RSE_GSM"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.TEXNOPARK_GPRS)]
    TexnoparkRseGsm,
    [DBValue("METERITALIA_EG4_EF4_GSM"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.METERITALIA_F4_UNITS)]
    MeterItaliaEg4Ef4Gsm,
    [DBValue("METERITALIA_EG4_EF4_169"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.METERITALIA_F4_169)]
    MeterItaliaEg4Ef4169,
    [DBValue("ZENNER_NBIOT"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.ZENNER_NBIOT_UNITS)]
    ZennerNBIoT,
    [DBValue("ZENNER_GSM"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.ZENNER_GPRS_UNITS)]
    ZennerGsm,
    [DBValue("FIORENTINI_SSM_AQUO_EV"), TrnCategory(DeviceModelCategory.Water), HesProtocolCode("FIORENTINI_SSM_AQUO_EV")]
    FiorentiniSsmAquoEv,
    [DBValue("FIORENTINI_AQUO_LORA"), TrnCategory(DeviceModelCategory.Water), CostruttoreHesProtocolCode(Costruttore.FIORENTINI_AQUO_OTAA_LORA)]
    FiorentiniAquoLora,
    [DBValue("FIORENTINI_AQUO_NBIOT"), TrnCategory(DeviceModelCategory.Water), CostruttoreHesProtocolCode(Costruttore.FIORENTINI_AQUO_NBIOT)]
    FiorentiniAquoNBIoT,
    [DBValue("SICONIA_NBIOT"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.SICONIA_NBIOT)]
    SiconiaNBIoT,
    [DBValue("SICONIA_169"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.METERITALIA_F4_169)]
    Siconia169,
    [DBValue("METERSIT_DOMUSNEXT_169_DLMS"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.METERSIT_169)]
    MetersitDomusNext169Dlms,
    [DBValue("METERSIT_DOMUSNEXT_169_IEC"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.METERSIT_169)]
    MetersitDomusNext169Iec,
    [DBValue("METERSIT_DOMUSNEXT_NBIOT_DLMS"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.METERSIT_NBIOT)]
    MetersitDomusNextNBIoTDlms,
    [DBValue("METERSIT_DOMUSNEXT_NBIOT_IEC"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.METERSIT_NBIOT)]
    MetersitDomusNextNBIoTIec,
    [DBValue("METERSIT_DOMUSNEXT_GPRS_IEC"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.METERSIT_GSM_LLS)]
    MetersitDomusNextGprsIec,
    [DBValue("METERSIT_DOMUSNEXT_GPRS_DLMS"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.METERSIT_GSM_HLS)]
    MetersitDomusNextGprsDlms,
    [DBValue("WATERTECH_WT_NBIOT"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.WATERTECH_WTGS_NBIOT)]
    WaterTechWtNBIoT,
    [DBValue("ITRON_CORUS"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.ITRON_CORUS)]
    ItronCorus,
    [DBValue("CHINT"), TrnCategory(DeviceModelCategory.GME), CostruttoreHesProtocolCode(Costruttore.CHINT)]
    Chint,
    [DBValue("LEVERTECH"), TrnCategory(DeviceModelCategory.GME), CostruttoreHesProtocolCode(Costruttore.LEVERTECH)]
    Levertech,
    [DBValue("ISKRA_DLMS_HDLC"), TrnCategory(DeviceModelCategory.GME), CostruttoreHesProtocolCode(Costruttore.ISKRA_DLMS_HDLC)]
    IskraDlmsHdlc,
    [DBValue("ITRON_GALLUS_NET"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.ITRON_GALLUS_169)]
    ItronGallusNet,
    [DBValue("FIORENTINI_SSM_ICON_169"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.FIORENTINI_SSM_169)]
    FiorentiniSsmIcon169,
    [DBValue("FIORENTINI_HM_ICON_NBIOT"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.FIORENTINI_HM_ICON_NBIOT)]
    FiorentiniHMIconNBIoT,
    [DBValue("ITRON_GALLUS_CELL"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.ITRON_GALLUS)]
    ItronGallusCell,
    [DBValue("ITRON_GALLUS_SVG"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.ITRON_GALLUS)]
    ItronGallusSvg,
    [DBValue("ITRON_RF1_SVG"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.ITRON_GALLUS)]
    ItronRf1Svg,
    [DBValue("AEMEUS2169"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.AEM_169)]
    AemEus2169,
    [DBValue("AEMEUS169"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.AEM_169)]
    AemEus169,
    [DBValue("AEMEUSGSM"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.AEM_GSM_UNITS)]
    AemEusGsm,
    [DBValue("HPMETER_GSM"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.HPMITALIA_GSM)]
    HpMeterGsm,
    [DBValue("DIGICOM_GATEWAY"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.DIGICOM_GW)]
    DigicomGateway,

    #region To be integrated
    [DBValue("WATERTECH_NTC_NBIOT"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.WATERTECH_NTC_NBIOT)]
    WaterTechNtcNBIoT,
    [DBValue("SICONIA_NTC_NBIOT"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.SICONIA_NTC_NBIOT)]
    SiconiaNtcNBIoT,
    //[DBValue("DIGICOM_GATEWAY"), CostruttoreHesProtocolCode(Costruttore.DIGICOM_GW)]
    //DigicomGateway,
    //[DBValue("TIESSE_GATEWAY"), CostruttoreHesProtocolCode(Costruttore.TIESSE_GW)]
    //TiesseGateway,
    //[DBValue("LANDISGYR_169"), CostruttoreHesProtocolCode(Costruttore.LANDISGYR_169)]
    //LandisGYR169,
    [DBValue("FIORENTINI_EXPLORER_MINI"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.FIORENTINI_EXPLORER)]
    FiorentiniExplorerMini,
    //[DBValue("FIORENTINI_EXPLORER_MINIDL"), CostruttoreHesProtocolCode(Costruttore.)]
    //FiorentiniExplorerMiniDL,
    //[DBValue("FIORENTINI_EXPLORER_MINIEVCD"), CostruttoreHesProtocolCode(Costruttore.)]
    //FiorentiniExplorerMiniEvcd,
    [DBValue("FIORENTINI_HM"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.FIORENTINI_HM)]
    FiorentiniHM,
    [DBValue("FIORENTINI_EXPLORER_PLUS"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.FIORENTINI_EXPLORER)]
    FiorentiniExplorerPlus,
    [DBValue("TECNOSYSTEM_CUBO"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.FIORENTINI_EXPLORER)]
    TecnosystemCubo,
    [DBValue("METERITALIA_ECOR4"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.CPL_ECOR)]
    MeterItaliaEcor4,
    //[DBValue("METERITALIA_ECOR3"), CostruttoreHesProtocolCode(Costruttore.CPL_ECOR)]
    //MeterItaliaEcor3,
    //[DBValue("METERITALIA_ECOR3_9600"), CostruttoreHesProtocolCode(Costruttore.CPL_ECOR)]
    //METERITALIA_ECOR3_9600,
    //[DBValue("METERITALIA_ECOR3_19200"), CostruttoreHesProtocolCode(Costruttore.CPL_ECOR)]
    //METERITALIA_ECOR3_19200,
    //[DBValue("METERITALIA_ECOR3_38400"), CostruttoreHesProtocolCode(Costruttore.CPL_ECOR)]
    //METERITALIA_ECOR3_38400,
    //[DBValue("MENOWATT_GATEWAY"), CostruttoreHesProtocolCode(Costruttore.MENOWATT_GW)]
    //MenowattGateway,
    //[DBValue("FAST_GENIUS"), CostruttoreHesProtocolCode(Costruttore.FAST)]
    //FastGenius,
    [DBValue("CPL_CONCORDIA_EG"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.CPL_EG)]
    CplConcordiaEG,
    [DBValue("ELGAS_PICOELCOR"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.ELGAS_PICOELCOR)]
    ElgasPicoelcor,
    [DBValue("CPL_CONCORDIA_F4"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.METERITALIA_F4_CTR)]
    CplConcordiaF4,
    //[DBValue("CEWE_PROMETER"), TrnCategory(DeviceModelCategory.GME), CostruttoreHesProtocolCode(Costruttore.CEWE)]
    //CewePrometer,
    [DBValue("TECNOSYSTEM_PITAGORA"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.TECNOSYSTEM_PITAGORA)]
    TecnosystemPitagora,
    //[DBValue("ITRON_GALLUS_CELL"), CostruttoreHesProtocolCode(Costruttore.ITRON_GALLUS)]
    //ItronGallusCell,
    //[DBValue("ITRON_RF1_SVG"), CostruttoreHesProtocolCode(Costruttore.ITRON_GALLUS)]
    //ItronRf1Svg,
    //[DBValue("TERRANOVA_169"), CostruttoreHesProtocolCode(Costruttore.TERRANOVA_169)]
    //Terranova169,
    //[DBValue("TERRANOVA_GATEWAY"), CostruttoreHesProtocolCode(Costruttore.TERRANOVA_GATEWAY)]
    //TerranovaGateway,
    //[DBValue("TECNOSYSTEM_DRONE_KOMPACT"), CostruttoreHesProtocolCode(Costruttore.TECNOSYSTEM_DRONE_KOMPACT)]
    //TecnosystemDroneKompact,
    //[DBValue("TECNOSYSTEM_NEXT"), CostruttoreHesProtocolCode(Costruttore.TECNOSYSTEM_NEXT)]
    //TecnosystemNext,
    [DBValue("FIORENTINI_EXPLORER_ZERO"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.FIORENTINI_EXPLORER)]
    FiorentiniExplorerZero,
    //[DBValue("HPMETER_GSM"), CostruttoreHesProtocolCode(Costruttore.HPMITALIA_GSM)]
    //HPMETER_GSM,
    [DBValue("CPL_CONCORDIA_ECOR3"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.CPL_ECOR)]
    CplConcordiaEcor3,
    //[DBValue("Itron_Galluss_VGR1"), CostruttoreHesProtocolCode(Costruttore.Itron_Galluss_VGR1)]
    //Itron_Galluss_VGR1,
    //[DBValue("Itron_Galluss_VGR2"), CostruttoreHesProtocolCode(Costruttore.Itron_Galluss_VGR2)]
    //Itron_Galluss_VGR2,
    [DBValue("METRIX_MX3000"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.METRIX_MX3000)]
    MetrixMx3000,
    [DBValue("SACOFGAS_PH"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.CPL_EG)]
    SacofgasPh,
    [DBValue("SACOFGAS_EG_NBIOT"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.SACOFGAS_EG_NBIOT)]
    SacofgasEgNBIoT,
    //[DBValue("JANZ_C3801R4LRF_NBIOT"), CostruttoreHesProtocolCode(Costruttore.JANZ_NBIOT)]
    //JanzC3801r4lrfNBIoT,
    //[DBValue("JANZ_B2801R2R4LRF_NBIOT"), CostruttoreHesProtocolCode(Costruttore.JANZ_NBIOT)]
    //JanzB2801r2r4lrfNBIoT,
    [DBValue("DED_IMP_FC"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.DeD_IMPFC)]
    DeDImpFc,
    //[DBValue("DPEE_TH40C"), CostruttoreHesProtocolCode(Costruttore.DeD_IMPFC)]
    //DpeeT40C,
    [DBValue("FAST_MODUS"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.FIORENTINI_MODUS)]
    FiorentiniFastModus,
    [DBValue("METERSIT_CI_NBIOT_DLMSUNITS13"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.METERSIT_CI_UNITS13_NBIOT)]
    MetersitCINBIoTDlms13,
    [DBValue("METERSIT_CI_NBIOT_IEC"), TrnCategory(DeviceModelCategory.Gas), CostruttoreHesProtocolCode(Costruttore.METERSIT_CI_NBIOT)]
    MetersitCINBIoTIec,
    #endregion
}
