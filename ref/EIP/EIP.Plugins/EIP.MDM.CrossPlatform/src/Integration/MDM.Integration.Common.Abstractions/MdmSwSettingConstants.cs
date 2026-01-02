using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public static class MdmSwSettingConstants
    {
        public const string ParamCodeForMasterfileManagementOperationalUnit = "ANAGWOU";
        public const string ParamCodeForMasterfileManagementWorkforceOperator = "ANAGWOP";
        public const string ParamCodeForMasterfileManagementDevice = "ANAGDEV";
        public const string ParamCodeForMasterfileManagementSupplyPoint = "ANAGSUP";

        public const string ParamCodeForMetricsEipMode = "MTRM";

        public const string ParamCodeForTerranovaWorkWorceApiUrl = "MWAU";
        public const string ParamCodeForTerranovaReadingsApiUrl = "MMAU";
        public const string ParamCodeForTerranovaRetiSupportApiUrl = "SRAU";
        public const string ParamCodeForTerranovaReadingsEipMode = "MMMD";
        public const string ParamCodeForTerranovaWorkWorceEipMode = "MWMD";
        public const string ParamCodeForTerranovaRetiSupportEipMode = "SRMD";

        public const string ParamCodeForWorkOrderCustomTariffCode1 = "WO01";
        public const string ParamCodeForWorkOrderCustomTariffCode2 = "WO02";
        public const string ParamCodeForWorkOrderCustomTariffCode3 = "WO03";
        public const string ParamCodeForWorkOrderCustomTariffCode4 = "WO04";
        public const string ParamCodeForWorkOrderLoadProfileSamplingFrequency = "WO05";
        public const string ParamCodeForWorkOrderCalendarCode = "WO06";
        public const string ParamCodeForWorkOrderPegiCode = "WO07";
        public const string ParamCodeForWorkOrderDeviceDisplayCustomMessage1 = "WO08";
        public const string ParamCodeForWorkOrderDeviceDisplayCustomMessage2 = "WO09";
        public const string ParamCodeForWorkOrderDeviceDisplayCustomMessage3 = "WO10";
        public const string ParamCodeForWorkOrderDeviceDisplayCustomMessage4 = "WO11";
        public const string ParamCodeForWorkOrderDeviceDisplayCustomMessage5 = "WO12";
        public const string ParamCodeForWorkOrderDeviceDisplayTraderDescription = "WO13";
        public const string ParamCodeForWorkOrderDeviceDisplayTraderPhoneNumber = "WO14";
        public const string ParamCodeForWorkOrderDeviceDisplayCustomCode1 = "WO15";
        public const string ParamCodeForWorkOrderDeviceDisplayCustomCode2 = "WO16";
        public const string ParamCodeForWorkOrderDeviceDisplayCustomCode3 = "WO17";
        public const string ParamCodeForWorkOrderDeviceDisplayCustomCode4 = "WO18";
        public const string ParamCodeForWorkOrderDeviceDisplaySupplyContractStartDate = "WO19";
        public const string ParamCodeForWorkOrderDeviceDisplayMessageMode = "WO20";
        public const string ParamCodeForWorkOrderCompanyCode = "WO21";
        public const string ParamCodeForWorkOrderBillingStartDate = "WO22";
        public const string ParamCodeForWorkOrderTsen = "WO23";
        public const string ParamCodeForWorkOrderSupplyStartDate = "WO24";
        public const string ParamCodeForWorkOrderSupplyEndDate = "WO25";
        public const string ParamCodeForWorkOrderCustomNumberOfTokenValidityDays1 = "WO26";
        public const string ParamCodeForWorkOrderCustomNumberOfTokenValidityDays2 = "WO27";
        public const string ParamCodeForWorkOrderGeographicalAreaCode = "WO28";
        public const string ParamCodeForWorkOrderUnidirectionalSupplyTariffCode = "WO29";
        public const string ParamCodeForWorkOrderBidirectionalSupplyTariffCode = "WO30";
        public const string ParamCodeForWorkOrderBidirectionalSupply = "WO31";
        public const string ParamCodeForWorkOrderMonoPhaseDeviceEngagedPower = "WO32";
        public const string ParamCodeForWorkOrderMonoPhaseDeviceAvailablePower = "WO33";
        public const string ParamCodeForWorkOrderThreePhaseDeviceEngagedPower = "WO34";
        public const string ParamCodeForWorkOrderThreePhaseDeviceAvailablePower = "WO35";
        public const string ParamCodeForWorkOrderSemiDirectDeviceEngagedPower = "WO36";
        public const string ParamCodeForWorkOrderSemiDirectDeviceAvailablePower = "WO37";
        public const string ParamCodeForWorkOrderBillingPeriodicity = "WO38";
        public const string ParamCodeForWorkOrderDeviceDisplayCustomerCode = "WO39";
        public const string ParamCodeForWorkOrderReadingDay = "WO40";
        public const string ParamCodeForWorkOrderReadingMonth = "WO41";
        public const string ParamCodeForWorkOrderReadingRecurrence = "WO42";
        public const string ParamCodeForWorkOrderDeviceDisplayCode = "WO43";
        public const string ParamCodeForWorkOrderReductionFactor = "WO44";
        public const string ParamCodeForWorkOrderPrimaryElementRatioTransformer = "WO45";
        public const string ParamCodeForWorkOrderSecondaryElementRatioTransformer = "WO46";
        public const string ParamCodeForWorkOrderDisconnectableSupply = "WO47";
        public const string ParamCodeForWorkOrderEnabledCategoriesForCompanyCode = "WO48";
        public const string ParamCodeForWorkOrderNetworkConnectionKind = "WO49";
        public const string ParamCodeForWorkOrderAlternativeSupplyPointCode = "WO50";
        public const string ParamCodeForWorkOrderMondayTariffConfigurations = "WOT1";
        public const string ParamCodeForWorkOrderTuesdayTariffConfigurations = "WOT2";
        public const string ParamCodeForWorkOrderWednesdayTariffConfigurations = "WOT3";
        public const string ParamCodeForWorkOrderThursdayTariffConfigurations = "WOT4";
        public const string ParamCodeForWorkOrderFridayTariffConfigurations = "WOT5";
        public const string ParamCodeForWorkOrderSaturdayTariffConfigurations = "WOT6";
        public const string ParamCodeForWorkOrderSundayTariffConfigurations = "WOT7";
        public const string ParamCodeForWorkOrderBeforeHolidayTariffConfigurations = "WOTP";
        public const string ParamCodeForWorkOrderHolidayTariffConfigurations = "WOTF";
        public const string ParamCodeForMCDM = "MCDM";
        public const string ParamCodeForWorkOrderTechnologyCode = "WO51";
        public const string ParamCodeForWorkOrderRetryIntervalMinutes = "WO52";
        public const string ParamCodeForWorkOrderLoadProfilesDepthDays = "WO53";

        public const string TammMobileParamCodeForAssignedLicensesTotalNumber = "TMBL";
        public const string TammMobileParamCodeForLicenseManualAssignment = "TMAM";
        public const string TammMobileParamCodeForMobileWebServerUrl = "TMUR";
        public const string TammMobileParamCodeForNumberOfTokenLicenseValidityDays = "TMKD";
        public const string TammMobileParamCodeForNumberOfExpiredLicenseTolleranceDays = "TMTL";
        public const string TammMobileParamCodeForDeviceSecurityKeyToken = "TTKN";
        public const string TammMobileParamCodeForMeterProgrammerId = "TMMETERPROGID";
        public const string TammMobileParamCodeForLogRollover = "TMLOGROLLOVER";

        public const string TammMobileModuleCodeForTerranovaDevice = "TTNV"; // RETIAMM MOBILE - RMB - Gestione dispositivi Terranova
        public const string TammMobileModuleCodeForCtrFromG6ToG40Device = "TC10"; //R-GMD11 - RETIAMM MOBILE - RMB - Gestione GDM protocollo CTR >g6 e <=g40
        public const string TammMobileModuleCodeForCtrFromG40Device = "TC40"; // R-GMD9 - RETIAMM MOBILE - RMB - Gestione GDM protocollo CTR >g40
        public const string TammMobileModuleCodeForDlmsFromG6ToG40Device = "TD10"; //R-GMB13 - RETIAMM MOBILE - RMB - Gestione GDM protocollo DLMS >g6 e <=g40
        public const string TammMobileModuleCodeForDlmsFromG40Device = "TD40"; // R-GMB12 - RETIAMM MOBILE - RMB - Gestione GDM protocollo DLMS >g40
        public const string TammMobileModuleCodeForDigicomGatewayDevice = "TDGC"; // RETIAMM MOBILE - RMB - Gestione Concentratori UNITS 11291 OEM - Digicom
        public const string TammMobileModuleCodeForGatewayDevice = "TDGM"; // RETIAMM MOBILE - RMB - Gestione Concentratori UNITS 11291
        public const string TammMobileModuleCodeForTiesseGatewayDevice = "TDGT"; // RETIAMM MOBILE - RMB - Gestione Concentratori UNITS 11291 OEM - Tiesse
        public const string TammMobileModuleCodeForMenowattGatewayDevice = "TDGW"; // RETIAMM MOBILE - RMB - Gestione Concentratori UNITS 11291 OEM - Menowatt
        public const string TammMobileModuleCodeForPM1Device = "TDIM"; // R-GMB3 - RETIAMM MOBILE - RMB - Gestione GDM <=g6 Multi-punto UNITS 11291
        public const string TammMobileModuleCodeForPP4Device = "TDIP"; // R-GMB2 - RETIAMM MOBILE - RMB - Gestione GDM <=g6 Punto-punto
        public const string TammMobileModuleCodeForUploadingGasDeviceData = "TDIS"; //R-GMB14 RETIAMM BOBILE – RMB - Acquisizione, salvataggio e upload dati del misuratore
        public const string TammMobileModuleCodeForDlmsEEBTMonoPhaseNBIoTDevice = "TEBM"; // RETIAMM MOBILE - RMB - Gestione Misuratori EE BT monofase con protocollo DLMS NB-IoT
        public const string TammMobileModuleCodeForDlmsEEBTThreePhaseNBIoTDevice = "TEBT"; // RETIAMM MOBILE - RMB - Gestione Misuratori EE BT trifase con protocollo DLMS NB-IoT
        public const string TammMobileModuleCodeForDomEEDevice = "TEED"; // RETIAMM MOBILE - RMB - Gestione Elettrici domestici
        public const string TammMobileModuleCodeForIndEEDevice = "TEEI"; // RETIAMM MOBILE - RMB - Gestione Elettrici Industriali
        public const string TammMobileModuleCodeForFromG6ToG40FiorentiniDevice = "TF10"; // R-GMBSC - RETIAMM MOBILE - RMB - Gestione GDM >g6 e <=g40  PIETRO FIORENTINI
        public const string TammMobileModuleCodeForFromG40FiorentiniDevice = "TF40"; // R-GMBSI - RETIAMM MOBILE - RMB - Gestione GDM >g40 PIETRO FIORENTINI
        public const string TammMobileModuleCodeForDroneKompactFiorentiniDevice = "TFDK"; // RETIAMM MOBILE - RMB - Gestione FIORENTINI Drone Kompact
        public const string TammMobileModuleCodeForMiniDLFiorentiniDevice = "TFDL"; // R-XMBD - RETIAMM MOBILE - RMB - Gestione MiniDL Pietro Fiorentini 
        public const string TammMobileModuleCodeForFiorentiniNBIoTDevice = "TFIB"; // R-GMBSN - RETIAMM MOBILE - RMB - Gestione GDM <=g6 NB-IoT OEM
        public const string TammMobileModuleCodeForNBIoTDevice = "TDIB"; // R-GMB4 - RETIAMM MOBILE - RMB - Gestione GDM <=g6 NB-IoT
        public const string TammMobileModuleCodeForToG6FiorentiniPM1Device = "TFIM"; // R-GMBSM - RETIAMM MOBILE - RMB - Gestione GDM <=g6 Multi-punto PIETRO FIORENTINI/SAMGAS
        public const string TammMobileModuleCodeForToG6FiorentiniPP4Device = "TFIP"; // R-GMBSP - RETIAMM MOBILE - RMB - Gestione GDM <=g6 Punto-punto PIETRO FIORENTINI/SAMGAS
        public const string TammMobileModuleCodeForFiorentiniSsmIcon250LteDevice = "TFUS"; // R-GMBSU - RETIAMM MOBILE - RMB - Gestione meter SSM ICON 250 OEM PF
        public const string TammMobileModuleCodeForHpMeterDevice = "THPP"; // RETIAMM MOBILE - RMB - Gestione GDM HP Meter
        public const string TammMobileModuleCodeForEnglishLanguage = "TLEN"; // R-GMBLE	RETIAMM MOBILE – RMB – Gestione lingue: interfaccia per la lingua inglese
        public const string TammMobileModuleCodeForPolishLanguage = "TLPL"; // R-GMBLP RETIAMM MOBILE - RMB - Gestione lingue: interfaccia per la lingua polacca
        public const string TammMobileModuleCodeForWindowsPlatform = "TMWP";
        public const string TammMobileModuleCodeForAndroidPlatform = "TMAP";
        public const string TammMobileModuleCodeForUniversalWindowsPlatform = "TMUP";
        public const string TammMobileModuleCodeForAllFeatures = "TRMB";
        public const string TammMobileModuleCodeForTecnosystemPitagoraDevice = "TTPT"; // R-GMBTP    RETIAMM MOBILE - RMB - Gestione Tecnosystem Pitagora
        public const string TammMobileModuleCodeForAppToAppIntegration = "TWFM"; // R-GMBW - RETIAMM MOBILE - RMB - Integrazione con applicazione WFM
        public const string TammMobileModuleCodeForSmprIntegration = "TSMP"; //R-EMB4 - RETIAMM MOBILE - RMB - Gestione GDM interfaccia Enel SM-PR per GDM domestici 1G e 2G
        public const string TammMobileModuleCodeForIecEEMediumAndHighVoltageGmeDevice = "TEB1"; // R-EMB1 - RETIAMM MOBILE - RMB - Gestione GME protocollo IEC62056-21 Media e Alta Tensione
        public const string TammMobileModuleCodeForIecModeEAndDlmsEEMediumAndHighVoltageGmeDevice = "TEB3"; // R-EMB3 - RETIAMM MOBILE - RMB - Gestione GME protocollo DLMS e IEC62056-21 Mode E - Media e Alta Tensione
        public const string TammMobileModuleCodeForUploadingH2ODeviceData = "TDIH"; //R-HMB14 RETIAMM BOBILE – RMB - Acquisizione, salvataggio e upload dati del misuratore H2O
        public const string TammMobileModuleCodeForUploadingGmeDeviceData = "TDIG"; //R-EMB14 RETIAMM BOBILE – RMB - Acquisizione, salvataggio e upload dati del misuratore GME
        public const string TammMobileModuleCodeForUploadingEnelDeviceData = "TDIE"; //R-EMB14E RETIAMM BOBILE – RMB - Acquisizione, salvataggio e upload dati del misuratore BT 1G e 2G
        public const string TammMobileModuleCodeForOperatorProfilesAdvancedManagement = "TMPO"; //R-XMB3 RETIAMM MOBILE - RMB - Gestione avanzata profili operatori
        public const string TammMobileModuleCodeForNFCCommunicationManagement = "TNFC"; //R-XMBN - RETIAMM MOBILE - RMB - Modulo Gestione comunicazione NFC
        public const string TammMobileModuleCodeForOEMNFCCommunicationManagement = "TNFO"; //R-XMBNO - RETIAMM MOBILE - RMB - Modulo Gestione comunicazione NFC OEM
        public const string TammMobileModuleCodeForWaterSmartMetersConfiguratorOEM = "T15H"; //R-HMB15O - RETIAMM MOBILE - RMB - Configuratore Smart Meters idrici OEM
        public const string TammMobileModuleCodeForWaterSmartMetersConfigurator = "TH15"; //R-HMB15 - RETIAMM MOBILE - RMB - Configuratore Smart Meters idrici
        public const string TammMobileModuleCodeForRemoteReadingManagementForWalkByDriveByWMBusOMSWaterMeter = "THWB"; //R-HMBW - RETIAMM MOBILE - RMB - Telelettura meter idrici W-MBus OMS in Walk-By Drive-By
        public const string TammMobileModuleCodeForRemoteReadingOfWMBusOMSWaterMeterInWalkByDriveByOEM = "TWBH"; //R-HMBWO RETIAMM MOBILE - RMB - Telelettura meter idrici W-MBus OMS in Walk-By Drive-By OEM
        public const string TammMobileModuleCodeForAcquiringReadings269_2022 = "T269"; // R-GMB16 RETIAMM MOBILE - RMB - Acquisizione letture 269-2022
        public const string TammMobileModuleCodeForAcquisitionOfTracesOfTheGDMBTEE = "TTBT"; // R-EMB6 – RETIAMM MOBILE – RMB – Acquisizione curve di carico dei GDM BT EE
        public const string TammMobileModuleCodeForValveManagementThroughWorkOrderIntegratedWithWFA = "TWVM"; //R-GMBWV - RETIAMM MOBILE - RMB - Gestione valvola da ODL integrato con WFA
        public const string TammMobileModuleCodeForAdvancedManagementOfDataAlignmentVerificationWithTMMP = "TADS"; //R-XMB14M - RETIAMM MOBILE - RMB - Gestione avanzata verifica allineamento dati con TMMP

        public const string ModuleCodeForTerranovaHes = "MMS1"; //R-XMS1 RETIAMM - SAC Modulo Base - Gestione DB Anagrafiche, Strategie, Connessioni Modem, Ecc.
        public const string ModuleCodeForRetiEnergiaMasterfilesAndMeasurementInterface = "CON1"; //T-ECON001 TAMM - CONN - Interfaccia vs RETIENERGIA(anagrafiche, misure)
        public const string ModuleCodeForRetiEnergiaCommandsAndOtherDataInterface = "CON2"; //T-ECON002 TAMM - CONN - Interfaccia vs RETIENERGIA(comandi, dati aggiuntivi)
        public const string ModuleCodeForStardardErpInterface = "CON4"; //T-ECON004 TAMM - CONN - Interfaccia standard vs gestionale di terze parti: anagrafiche
        public const string ModuleCodeForEnelTwoBeat1GMeterRemoteManagementSystem = "CON8"; //T-ECON008 TAMM - CONN - Interfaccia standard vs sistema di telegestione Enel Two Beat per meter 1G
        public const string ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem = "CON9"; //T-ECON009 TAMM - CONN - Interfaccia standard vs sistema di telegestione Enel Two Beat per meter 2G
        public const string ModuleCodeForCommandCommunicationMonitor = "M010"; //OBSOLETO: sostitutire con XMDM010 e EMDM101
        public const string ModuleCodeForTammBasicModule = "M001"; //T-XMDM001 TAMM - MDM - Modulo Base
        public const string ModuleCodeForTammMobileBasicModule = "TXP1";
        public const string ModuleCodeForTrackingOfSecurityKeyRequests = "TXP2"; //T-XMMP002 TAMM MOBILE - MMP - Tracciamento richieste chiavi di sicurezza
        public const string ModuleCodeForBackofficeCommandsManagementUsingSmprIntegration = "TEP1"; //T-EMMP001 TAMM MOBILE - MMP - Gestione di backoffice di comandi per esecuzione locale con sw Enel SM-PR
        public const string ModuleCodeForEnelTwoBeatLVNRemoteManagementSystem = "CN11"; //T-ECON011 TAMM - CONN - Interfaccia dati LVN vs sistema di telegestione Enel Two Beat
        public const string ModuleCodeForEnelTwoBeatTechnicalDataInterfaceRemoteManagementSystem = "CN10"; //T-ECON010 TAMM - CONN - Interfaccia dati tecnici (interruzioni, qualità tensione) vs sistema di telegestione Enel Two Beat
        public const string ModuleCodeForMassiveExtractionOfActivitiesFromBOAndMeasurements = "TEP3"; //T-EMMP003 -	TAMM MOBILE - MMP - Estrazione Massiva attività da BO e misure
        public const string ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem = "CN64"; // T-ECON064 TAMM - CONN - Interfaccia anagrafiche base vs sistema di telegestione Atlantica
        public const string ModuleCodeForAtlanticaFieldOrderManagementSystem = "CN62"; // T-ECON062 TAMM - CONN - Gestione ordini in campo con sistema di telegestione Atlantica
        public const string ModuleCodeForZeccaFieldOrderManagementSystem = "CN22"; // T-ECON022 TAMM - CONN - Gestione ordini in campo con sistema di telegestione Zecca (Merope)
        public const string ModuleCodeForAtlantica1GMeterRemoteManagementSystem = "CN60"; //TAMM - CONN - Interfaccia standard vs sistema di telegestione Atlantica per meter 1G
        public const string ModuleCodeForAtlantica2GMeterRemoteManagementSystem = "CN61"; // TAMM - CONN - Interfaccia standard vs sistema di telegestione Atlantica per meter 2G
        public const string ModuleCodeForAtlanticaLVNRemoteManagementSystem = "CN63"; // TAMM - CONN - Interfaccia dati LVN vs sistema di telegestione Atlantica
        public const string ModuleCodeForAtlanticaDisplayRemoteManagementParameters = "M106"; // T-EMDM106 TAMM - MDM - Visualizzazione parametri telegestione vs sistemi Atlantica
        public const string ModuleCodeForMassiveWorkForceOrderDataReading = "THP1"; // T-HMMP001 TAMM MOBILE - MMP - Gestione giri lettura Walk By
        public const string ModuleCodeForMassiveWorkForceOrderDataReadingByOEM = "TP1H"; // T-HMMP001O TAMM MOBILE - MMP - Gestione giri lettura Walk By OEM
        public const string ModuleCodeForZecca1GMeterRemoteManagementSystem = "CN20"; //T-ECON020 TAMM - CONN - Interfaccia standard vs sistema di telegestione Zecca per meter 1G
        public const string ModuleCodeForZecca2GMeterRemoteManagementSystem = "CN21"; //T-ECON021 TAMM - CONN - Interfaccia standard vs sistema di telegestione Zecca per meter 2G
        public const string ModuleCodeForZeccaDisplayRemoteManagementParameters = "M105"; // T-EMDM105 TAMM - MDM - Visualizzazione parametri telegestione vs sistema Zecca
        public const string ModuleCodeForZeccaLVNRemoteManagementSystem = "CN23"; //T-ECON023 TAMM - CONN - Interfaccia dati LVN vs sistema di telegestione Zecca
        public const string ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem = "CN24"; // T-ECON024 TAMM - CONN - Interfaccia anagrafiche base vs sistema di telegestione Zecca
        public const string ModuleCodeForIBMDisplayRemoteManagementParameters = "M104"; // T-EMDM104	TAMM - MDM - Visualizzazione parametri telegestione vs sistemi IBM
        public const string ModuleCodeForIBM1GMeterRemoteManagementSystem = "CN50"; // T-ECON050 TAMM - CONN - Interfaccia standard vs sistema di telegestione IBM per meter 1G
        public const string ModuleCodeForIBM2GMeterRemoteManagementSystem = "CN51"; //T-ECON051 TAMM - CONN - Interfaccia standard vs sistema di telegestione IBM per meter 2G
        public const string ModuleCodeForIBMTechnicalDataVsRemoteManagementSystem = "CN52"; // T-ECON052 TAMM - CONN - Interfaccia dati tecnici (interruzioni, qualità tensione) vs sistema di telegestione IBM
        public const string ModuleCodeForIBMLVNRemoteManagementSystem = "CN53"; // T-ECON053 TAMM - CONN - Interfaccia dati LVN vs sistema di telegestione IBM
        public const string ModuleCodeForIBMFieldOrderManagementSystem = "CN54"; // T-ECON054 TAMM - CONN - Gestione ordini in campo con sistema di telegestione IBM
        public const string ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem = "CN55"; // T-ECON055 TAMM - CONN - Interfaccia anagrafiche base vs sistema di telegestione IBM
        public const string ModuleCodeForAutomaticSchedulerForNonMassiveProcesses = "M107"; // T-EMDM107 - TAMM - MDM - Schedulatore automatico per processi non massivi

        public const string MdmConfigurationParam1 = "Param1"; //example parameter
        public const string ParamCodeForErpMode = "ERPM";
        public const string ParamCodeForDeviceAlarmElectricConfiguration = "EDEVALCFG";
        public const string ParamCodeForDeviceEventAlarmElectricConfiguration = "EEVEALCFG";
        public const string ParamCodeForDeviceMeasurementAlarmElectricConfiguration = "EMEASALCFG";

        public const string ParamCodeForMeasurementValidityConfiguration = "MVALCFG";

        public const string ParamCodeForDeviceMasterfilesManagement = "ANAGDEV";
        public const string ParamCodeForSupplyPointMasterfilesManagement = "ANAGSUP";
        public const string ParamCodeForOperationalUnitMasterfilesManagement = "ANAGWOU";
        public const string ParamCodeForWorkForceOperatorMasterfilesManagement = "ANAGWOP";
        public const string ParamCodeForTriggerManagementSettings = "TRIGCFG";
        public const string TammMobileParamCodeForThresholdMassiveWorkForceDataReading = "HWDRPERC";

        public const string ModuleCodeForEnhancedManagementOfMeasurementDataExport = "CON3"; //T-ECON003 - TAMM - CONN - Enhanced management of measurement data export
        public const string ParamCodeForAutomaticMassiveWorkOrderConfiguration = "AUTOCAMCFG";
        public const string ParamCodeForAutomaticMassiveWorkOrderLastProcessing = "AUTOCAMLASTPROC";

        public const string ParamCodeForMeasurementProgrammingConfiguration = "MEASPROGCFG";

        public const string ParamCodeFormTammProxySettings = "RETIAMMPROXY";

        public const string ParamCodeForEipAuthentication = "EIPAUTH";

        public const string ParamCodeForMetricsSettings = "METRICS";

        public const string ParamCodeForTracesSettings = "TRACES";

        private static Lazy<List<string>> _knownCodes = new Lazy<List<string>>(BuildKnownCodes);

        private static Lazy<List<string>> _generalPurposeCodes = new Lazy<List<string>>(BuildGeneralPurposeCodes);

        public static List<string> KnownCodes => _knownCodes.Value;

        public static List<string> GeneralPurposeCodes => _generalPurposeCodes.Value;

        private static List<string> BuildKnownCodes()
        {
            List<string> codes = new List<string>();

            codes.AddRange(WorkOrderCodes);
            codes.AddRange(_generalPurposeCodes.Value);

            return codes;
        }

        private static List<string> BuildGeneralPurposeCodes()
        {
            List<string> codes = new List<string>();

            codes.AddRange(PluginCodes);
            codes.AddRange(TammMobileCodes);
            codes.AddRange(ModuleCodes);
            codes.AddRange(MdmConfigurationCodes);
            return codes;
        }

        public static readonly List<string> WorkOrderCodes = new List<string>
        {
            ParamCodeForWorkOrderCustomTariffCode1,
            ParamCodeForWorkOrderCustomTariffCode2,
            ParamCodeForWorkOrderCustomTariffCode3,
            ParamCodeForWorkOrderCustomTariffCode4,
            ParamCodeForWorkOrderLoadProfileSamplingFrequency,
            ParamCodeForWorkOrderCalendarCode,
            ParamCodeForWorkOrderPegiCode,
            ParamCodeForWorkOrderDeviceDisplayCustomMessage1,
            ParamCodeForWorkOrderDeviceDisplayCustomMessage2,
            ParamCodeForWorkOrderDeviceDisplayCustomMessage3,
            ParamCodeForWorkOrderDeviceDisplayCustomMessage4,
            ParamCodeForWorkOrderDeviceDisplayCustomMessage5,
            ParamCodeForWorkOrderDeviceDisplayTraderDescription,
            ParamCodeForWorkOrderDeviceDisplayTraderPhoneNumber,
            ParamCodeForWorkOrderDeviceDisplayCustomCode1,
            ParamCodeForWorkOrderDeviceDisplayCustomCode2,
            ParamCodeForWorkOrderDeviceDisplayCustomCode3,
            ParamCodeForWorkOrderDeviceDisplayCustomCode4,
            ParamCodeForWorkOrderDeviceDisplaySupplyContractStartDate,
            ParamCodeForWorkOrderDeviceDisplayMessageMode,
            ParamCodeForWorkOrderCompanyCode,
            ParamCodeForWorkOrderBillingStartDate,
            ParamCodeForWorkOrderTsen,
            ParamCodeForWorkOrderSupplyStartDate,
            ParamCodeForWorkOrderSupplyEndDate,
            ParamCodeForWorkOrderCustomNumberOfTokenValidityDays1,
            ParamCodeForWorkOrderCustomNumberOfTokenValidityDays2,
            ParamCodeForWorkOrderGeographicalAreaCode,
            ParamCodeForWorkOrderUnidirectionalSupplyTariffCode,
            ParamCodeForWorkOrderBidirectionalSupplyTariffCode,
            ParamCodeForWorkOrderBidirectionalSupply,
            ParamCodeForWorkOrderMonoPhaseDeviceEngagedPower,
            ParamCodeForWorkOrderMonoPhaseDeviceAvailablePower,
            ParamCodeForWorkOrderThreePhaseDeviceEngagedPower,
            ParamCodeForWorkOrderThreePhaseDeviceAvailablePower,
            ParamCodeForWorkOrderSemiDirectDeviceEngagedPower,
            ParamCodeForWorkOrderSemiDirectDeviceAvailablePower,
            ParamCodeForWorkOrderBillingPeriodicity,
            ParamCodeForWorkOrderDeviceDisplayCustomerCode,
            ParamCodeForWorkOrderReadingDay,
            ParamCodeForWorkOrderReadingMonth,
            ParamCodeForWorkOrderReadingRecurrence,
            ParamCodeForWorkOrderDeviceDisplayCode,
            ParamCodeForWorkOrderReductionFactor,
            ParamCodeForWorkOrderPrimaryElementRatioTransformer,
            ParamCodeForWorkOrderSecondaryElementRatioTransformer,
            ParamCodeForWorkOrderDisconnectableSupply,
            ParamCodeForWorkOrderEnabledCategoriesForCompanyCode,
            ParamCodeForWorkOrderMondayTariffConfigurations,
            ParamCodeForWorkOrderTuesdayTariffConfigurations,
            ParamCodeForWorkOrderWednesdayTariffConfigurations,
            ParamCodeForWorkOrderThursdayTariffConfigurations,
            ParamCodeForWorkOrderFridayTariffConfigurations,
            ParamCodeForWorkOrderSaturdayTariffConfigurations,
            ParamCodeForWorkOrderSundayTariffConfigurations,
            ParamCodeForWorkOrderBeforeHolidayTariffConfigurations,
            ParamCodeForWorkOrderHolidayTariffConfigurations,
            ParamCodeForWorkOrderNetworkConnectionKind,
            ParamCodeForWorkOrderAlternativeSupplyPointCode,
            ParamCodeForWorkOrderTechnologyCode,
            ParamCodeForWorkOrderRetryIntervalMinutes,
            ParamCodeForWorkOrderLoadProfilesDepthDays
        };

        public static readonly List<string> PluginCodes = new List<string>
        {
            ParamCodeForTerranovaWorkWorceApiUrl,
            ParamCodeForTerranovaReadingsApiUrl,
            ParamCodeForTerranovaRetiSupportApiUrl,
            ParamCodeForTerranovaReadingsEipMode,
            ParamCodeForTerranovaWorkWorceEipMode,
            ParamCodeForTerranovaRetiSupportEipMode,
        };

        public static readonly List<string> TammMobileCodes = new List<string>
        {
            TammMobileParamCodeForAssignedLicensesTotalNumber,
            TammMobileParamCodeForLicenseManualAssignment,
            TammMobileParamCodeForMobileWebServerUrl,
            TammMobileParamCodeForNumberOfTokenLicenseValidityDays,
            TammMobileParamCodeForNumberOfExpiredLicenseTolleranceDays,
            TammMobileModuleCodeForTerranovaDevice,
            TammMobileModuleCodeForCtrFromG6ToG40Device,
            TammMobileModuleCodeForCtrFromG40Device,
            TammMobileModuleCodeForDlmsFromG6ToG40Device,
            TammMobileModuleCodeForDlmsFromG40Device,
            TammMobileModuleCodeForDigicomGatewayDevice,
            TammMobileModuleCodeForGatewayDevice,
            TammMobileModuleCodeForTiesseGatewayDevice,
            TammMobileModuleCodeForMenowattGatewayDevice,
            TammMobileModuleCodeForPM1Device,
            TammMobileModuleCodeForPP4Device,
            TammMobileModuleCodeForUploadingGasDeviceData,
            TammMobileModuleCodeForDlmsEEBTMonoPhaseNBIoTDevice,
            TammMobileModuleCodeForDlmsEEBTThreePhaseNBIoTDevice,
            TammMobileModuleCodeForDomEEDevice,
            TammMobileModuleCodeForIndEEDevice,
            TammMobileModuleCodeForFromG6ToG40FiorentiniDevice,
            TammMobileModuleCodeForFromG40FiorentiniDevice,
            TammMobileModuleCodeForDroneKompactFiorentiniDevice,
            TammMobileModuleCodeForMiniDLFiorentiniDevice,
            TammMobileModuleCodeForFiorentiniNBIoTDevice,
            TammMobileModuleCodeForNBIoTDevice,
            TammMobileModuleCodeForFiorentiniSsmIcon250LteDevice,
            TammMobileModuleCodeForToG6FiorentiniPM1Device ,
            TammMobileModuleCodeForToG6FiorentiniPP4Device,
            TammMobileModuleCodeForHpMeterDevice,
            TammMobileModuleCodeForEnglishLanguage,
            TammMobileModuleCodeForWindowsPlatform,
            TammMobileModuleCodeForAndroidPlatform,
            TammMobileModuleCodeForUniversalWindowsPlatform,
            TammMobileModuleCodeForAllFeatures,
            TammMobileModuleCodeForTecnosystemPitagoraDevice ,
            TammMobileModuleCodeForAppToAppIntegration ,
            TammMobileModuleCodeForSmprIntegration,
            TammMobileParamCodeForDeviceSecurityKeyToken,
            TammMobileModuleCodeForIecEEMediumAndHighVoltageGmeDevice,
            TammMobileModuleCodeForIecModeEAndDlmsEEMediumAndHighVoltageGmeDevice,
            TammMobileModuleCodeForUploadingH2ODeviceData,
            TammMobileModuleCodeForUploadingGmeDeviceData,
            TammMobileModuleCodeForUploadingEnelDeviceData,
            TammMobileParamCodeForMeterProgrammerId,
            TammMobileParamCodeForLogRollover,
            TammMobileModuleCodeForOperatorProfilesAdvancedManagement,
            TammMobileModuleCodeForNFCCommunicationManagement,
            TammMobileModuleCodeForOEMNFCCommunicationManagement,
            TammMobileModuleCodeForWaterSmartMetersConfiguratorOEM,
            TammMobileModuleCodeForWaterSmartMetersConfigurator,
            TammMobileModuleCodeForRemoteReadingManagementForWalkByDriveByWMBusOMSWaterMeter,
            TammMobileModuleCodeForRemoteReadingOfWMBusOMSWaterMeterInWalkByDriveByOEM,
            TammMobileModuleCodeForAcquiringReadings269_2022,
            TammMobileModuleCodeForPolishLanguage,
            TammMobileModuleCodeForAcquisitionOfTracesOfTheGDMBTEE,
            TammMobileModuleCodeForValveManagementThroughWorkOrderIntegratedWithWFA,
            TammMobileModuleCodeForAdvancedManagementOfDataAlignmentVerificationWithTMMP,
        };

        public static readonly List<string> ModuleCodes = new List<string>
        {
            ModuleCodeForTerranovaHes,
            ModuleCodeForRetiEnergiaMasterfilesAndMeasurementInterface,
            ModuleCodeForRetiEnergiaCommandsAndOtherDataInterface,
            ModuleCodeForStardardErpInterface,
            ModuleCodeForEnhancedManagementOfMeasurementDataExport,
            ModuleCodeForEnelTwoBeat1GMeterRemoteManagementSystem,
            ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem,
            ModuleCodeForCommandCommunicationMonitor,
            ModuleCodeForTammBasicModule,
            ModuleCodeForEnelTwoBeatLVNRemoteManagementSystem,
            ModuleCodeForTammMobileBasicModule,
            ModuleCodeForTrackingOfSecurityKeyRequests,
            ModuleCodeForBackofficeCommandsManagementUsingSmprIntegration,
            ModuleCodeForEnelTwoBeatTechnicalDataInterfaceRemoteManagementSystem,
            ModuleCodeForMassiveExtractionOfActivitiesFromBOAndMeasurements,
            ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem,
            ModuleCodeForAtlanticaFieldOrderManagementSystem,
            ModuleCodeForZeccaFieldOrderManagementSystem,
            ModuleCodeForAtlantica1GMeterRemoteManagementSystem,
            ModuleCodeForAtlantica2GMeterRemoteManagementSystem,
            ModuleCodeForAtlanticaLVNRemoteManagementSystem,
            ModuleCodeForAtlanticaDisplayRemoteManagementParameters,
            ModuleCodeForZecca1GMeterRemoteManagementSystem,
            ModuleCodeForZecca2GMeterRemoteManagementSystem,
            ModuleCodeForZeccaDisplayRemoteManagementParameters,
            ModuleCodeForZeccaLVNRemoteManagementSystem,
            ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem,
            ModuleCodeForIBMFieldOrderManagementSystem,
            ModuleCodeForIBM1GMeterRemoteManagementSystem,
            ModuleCodeForIBM2GMeterRemoteManagementSystem,
            ModuleCodeForIBMDisplayRemoteManagementParameters,
            ModuleCodeForIBMLVNRemoteManagementSystem,
            ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem,
            TammMobileModuleCodeForOperatorProfilesAdvancedManagement,
            ModuleCodeForAutomaticSchedulerForNonMassiveProcesses,
        };

        // Codes used in M_SCFG
        public static readonly List<string> MdmConfigurationCodes = new List<string>
        {
            MdmConfigurationParam1,
            ParamCodeForErpMode,
            ParamCodeForDeviceAlarmElectricConfiguration,
            ParamCodeForDeviceEventAlarmElectricConfiguration,
            ParamCodeForDeviceMeasurementAlarmElectricConfiguration,
            ParamCodeForMCDM,
            ParamCodeForMasterfileManagementOperationalUnit,
            ParamCodeForMasterfileManagementWorkforceOperator,
            ParamCodeForMasterfileManagementDevice,
            ParamCodeForMasterfileManagementSupplyPoint,
            ParamCodeForDeviceMasterfilesManagement,
            ParamCodeForSupplyPointMasterfilesManagement,
            ParamCodeForOperationalUnitMasterfilesManagement,
            ParamCodeForWorkForceOperatorMasterfilesManagement,
            ParamCodeForTriggerManagementSettings,
            TammMobileParamCodeForMeterProgrammerId,
            TammMobileParamCodeForLogRollover,
            TammMobileParamCodeForThresholdMassiveWorkForceDataReading,
            ParamCodeForAutomaticMassiveWorkOrderConfiguration,
            ParamCodeForAutomaticMassiveWorkOrderLastProcessing,
            ParamCodeForMeasurementProgrammingConfiguration,
            ParamCodeFormTammProxySettings,
            ParamCodeForMeasurementValidityConfiguration,
            ParamCodeForMetricsEipMode
        };

        public static readonly List<string> CommandRawContentModuleCodes = new List<string>
        {
            MdmSwSettingConstants.ModuleCodeForCommandCommunicationMonitor,
            MdmSwSettingConstants.ModuleCodeForZeccaDisplayRemoteManagementParameters,
            MdmSwSettingConstants.ModuleCodeForAtlanticaDisplayRemoteManagementParameters,
            MdmSwSettingConstants.ModuleCodeForIBMDisplayRemoteManagementParameters,
        };
    }
}