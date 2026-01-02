using DBEnum;
using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmEnvironmentKind
    {
        [DBValue("M")]
        SmartMetering,

        [DBValue("G")]
        SmartGrid,

        [DBValue("T")]
        SmartThings,

        [DBValue("L")]
        SmartLighting,

        [DBValue("N")]
        SmartNetwork,
    }

    /// <summary>
    /// OCF.FAB mapping
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmSwFeatureActivationStatus
    {
        [DBValue("N")]
        NotActivated,

        [DBValue("A")]
        Activated
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmReachabilityKind
    {
        [DBValue("R")]
        Reachable,

        [DBValue("U")]
        Unreachable,

        [DBValue("E")]
        Error,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmExportType
    {
        Search = 0,
        Complete = 1
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmExportFormat
    {
        CSV,
        Excel,
        PDF
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmDayType
    {
        [DBValue("L")]
        Working,

        [DBValue("F")]
        Holiday,

        [DBValue("P")]
        PreHoliday,
    }

    public enum MdmDeviceStatusKind
    {
        [DBValue("A")]
        Available,

        [DBValue("I")]
        Installed,

        [DBValue("V")]
        Verify,

        [DBValue("N")]
        Removed
    }

    public enum MdmEventDatetimeType
    {
        [DBValue("F")]
        EndEvent,

        [DBValue("I")]
        StartEvent,

        [DBValue("N")]
        SingleInstance
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmProgressBarKeyValue
    {
        ImportKey = 0
    }

    public enum MdmUnitOfMeasurement
    {
        SMch,
        SMc,
        Mch,
        Mc,
        Kelvin,
        Celsius,
        Bar,
        BarA,
        Wh,
        Varh,
        W,
        Var,
        Lh,
    }

    public enum MdmDataImportOutcome
    {
        [DBValue("O")]
        Ok,

        [DBValue("D")]
        Duplicated,

        [DBValue("N")]
        MeterNotFound,
    }

    public enum MdmLoadProfileGranularity
    {
        [DBValue("Q")]
        QuarterHourly,
        [DBValue("H")]
        Hourly,
    }

    public enum MdmLoadProfileValidity
    {
        Undefined,
        Valid,
        Invalid,
        Null,
        Outage,
    }

    public enum MdmLoadProfileValidityGrouped
    {
        [DBValue("0")]
        Disabled,
        [DBValue("1")]
        NoSamples,
        [DBValue("2")]
        AllSamplesAllValid,
        [DBValue("3")]
        AllSamplesAtLeastOneInvalid,
        [DBValue("4")]
        NoAllSamplesAllValid,
        [DBValue("5")]
        NoAllSamplesAtLeastOneInvalid,
        [DBValue("6")]
        AllSamplesAtLeastOneInterruption,
        [DBValue("7")]
        NoAllSamplesAtLeastOneInterruption,
    }

    public enum MdmReadingPrevalidationResult
    {
        [DBValue("O")]
        Ok,

        [DBValue("K")]
        Ko,

        [DBValue("P")]
        Partial
    }

    public enum MdmTarriffRates
    {
        [DBValue("F1")]
        Rate1,
        [DBValue("F2")]
        Rate2,
        [DBValue("F3")]
        Rate3,
        [DBValue("F4")]
        Rate4,
        [DBValue("F5")]
        Rate5,
        [DBValue("F6")]
        Rate6,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmExternalDataSource
    {
        [DBValue("H")]
        Hes,

        [DBValue("I")]
        Import,

        [DBValue("M")]
        Mobile,

        Multiple,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmLoadProfileStatus
    {
        [DBValue("N")]
        New,

        [DBValue("V")]
        Validated,

        [DBValue("I")]
        ImportedIntoReportingTable,

        [DBValue("E")]
        ImportedIntoExportTable,

        [DBValue("A")]
        ProcessedForAlarmsGeneration,

        [DBValue("F")]
        FinalStatus,

        [DBValue("D")]
        OnlyExportTableForMdmm,

        [DBValue("C")]
        OnlyExportTableForMcdm
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmReadingStatus
    {
        [DBValue("N")]
        New,
        [DBValue("V")]
        Validated,
        [DBValue("I")]
        Imported,
        [DBValue("E")]
        Exported,
        [DBValue("A")]
        ProcessedForAlarmsGeneration,
        [DBValue("F")]
        FinalStatus
    }
    public enum MdmExternalSoftware
    {
        TammMobile,

        TerranovaHes,

        EnelTwoBeatHes,

        StandardIntegrationHes,
    }

    public enum MdmJwtTokenAlgorithm
    {
        HS256,
        RSA256
    }

    public enum MdmSupplyContractStatusKind
    {
        //Active: map Null value into DB
        [DBValue("Fake")] //use 'Fake' as Db Value into Search query
        Active,
        [DBValue("X")]
        Activating,
        [DBValue("M")]
        MeterCloseForArrears,
        [DBValue("P")]
        PendingDebt
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmBillingSystemKind
    {
        [DBValue("P")]
        PrePaid,

        [DBValue("D")]
        PostPaid,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmSupplyPointStatusKind
    {
        //Active: map Null value into DB
        [DBValue("Fake")] //use 'Fake' as Db Value into Search query
        [DBTags("E")]
        Active,
        [DBValue("M")]
        [DBTags("G,H,E")]
        MeterCloseForArrears,
        [DBValue("R")]
        [DBTags("H,E")]
        Reduction,
        [DBValue("I")]
        [DBTags("G,E")]
        Interruption,
        [DBValue("S")]
        [DBTags("G")]
        PutInSafety,
        [DBValue("A")]
        [DBTags("G")]
        ModifiedPlant,
        [DBValue("P")]
        [DBTags("G")]
        RequestDocumentationA12,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmSupplyPointClosureKind
    {
        //Active: map Null value into DB
        PdMConnected,
        [DBValue("C")]
        ChiusoInColonna,
        [DBValue("T")]
        TaglioInColonna,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmPhysicalQuantityRangeKind
    {
        /* note
         1) i valori del DBTags sono i servizi
         2) il valore G nei DBTags servono solo a capire quali voci sono compatibili e visualizzati del controller delle risorse, con il servizio Gas. 
         3) a DB il campo UTE.XMB assume per il Gas il seguente significato:
            null == Low
               X == Medium */
        [DBValue("B")]
        [DBTags("G", "E")]
        Low,
        [DBValue("M")]
        [DBTags("G", "E")]
        Medium,
        [DBValue("A")]
        [DBTags("E")]
        HighUpTo220kV, // <= 220KV,
        [DBValue("W")]
        [DBTags("E")]
        HighGreaterThan220kVUpTo380kV, // > 220KV <= 380kV
        [DBValue("H")]
        [DBTags("E")]
        HighGreaterThan380kV, // > 380kV
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmSizeClassKind
    {
        /*  Note (DBValue):
            per [Elettrico] DBValue == a voce Enumerato
            per [Gas] DBValue == (a voce Enumerato * 10) per faciliare il filtro che usa MdmSizeClassKind e togliere il carattere decimale */

        [DBValue("16")] // MSE.CLM *10
        [DBTags("G")]
        G1dot6,
        [DBValue("25")] // MSE.CLM *10
        [DBTags("G")]
        G2dot5,
        [DBValue("40")] // MSE.CLM *10
        [DBTags("G")]
        G4,
        [DBValue("50")] // MSE.CLM *10
        [DBTags("G")]
        G5,
        [DBValue("60")] // MSE.CLM *10
        [DBTags("G")]
        G6,
        [DBValue("100")] // MSE.CLM *10
        [DBTags("G")]
        G10,
        [DBValue("160")] // MSE.CLM *10
        [DBTags("G")]
        G16,
        [DBValue("220")] // MSE.CLM *10
        [DBTags("G")]
        G22,
        [DBValue("250")] // MSE.CLM *10
        [DBTags("G")]
        G25,
        [DBValue("400")] // MSE.CLM *10
        [DBTags("G")]
        G40,
        [DBValue("650")] // MSE.CLM *10
        [DBTags("G")]
        G65,
        [DBValue("800")] // MSE.CLM *10
        [DBTags("G")]
        G80,
        [DBValue("1000")] // MSE.CLM *10
        [DBTags("G")]
        G100,
        [DBValue("1500")] // MSE.CLM *10
        [DBTags("G")]
        G150,
        [DBValue("1600")] // MSE.CLM *10
        [DBTags("G")]
        G160,
        [DBValue("2000")] // MSE.CLM *10
        [DBTags("G")]
        G200,
        [DBValue("2500")] // MSE.CLM *10
        [DBTags("G")]
        G250,
        [DBValue("4000")] // MSE.CLM *10
        [DBTags("G")]
        G400,
        [DBValue("6500")] // MSE.CLM *10
        [DBTags("G")]
        G650,
        [DBValue("7000")] // MSE.CLM *10
        [DBTags("G")]
        G700,
        [DBValue("10000")] // MSE.CLM *10
        [DBTags("G")]
        G1000,
        [DBValue("16000")] // MSE.CLM *10
        [DBTags("G")]
        G1600,
        [DBValue("25000")] // MSE.CLM *10
        [DBTags("G")]
        G2500,

        [DBValue("Z")] // MTM.TTM
        [DBTags("E")]
        Gdm,
        [DBValue("C")] // MTM.TTM
        [DBTags("E")]
        Gme,
        [DBValue("GISM")] // KMTE.CODMTE
        [DBTags("E")]
        Gism,
        [DBValue("GIST")] // KMTE.CODMTE
        [DBTags("E")]
        Gist,
        [DBValue("GISS")] // KMTE.CODMTE
        [DBTags("E")]
        Giss,
        [DBValue("GEMIS")] // KMTE.CODMTE
        [DBTags("E")]
        Gemis,
        [DBValue("GETIS")] // KMTE.CODMTE
        [DBTags("E")]
        Getis,
        [DBValue("GESIS")] // KMTE.CODMTE
        [DBTags("E")]
        Gesis,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmMeasurementConversionKind
    {
        // MMS.FSL
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmAccessibilityKind
    {
        [DBValue("A")]
        Accessible,
        [DBValue("B")]
        Inaccessible,
        //map Null value into DB
        ToBeVerified
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmMapDatumKind
    {
        [DBValue("W")]
        Wgs84,
        [DBValue("U")]
        Wgs84Utm,
        [DBValue("G")]
        GaussBoaga,
        [DBValue("E")]
        Etrs89Utm
    }

    [Obsolete]
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmHistoricalSupplyPointCriteriaKind
    {
        DistributionStatus,
        SerialNumber,
        Customer,
        BillingSystem
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmMeterKind
    {
        //Nota: MSE/MMU.TYP = null & MSE / MMU.FTYM = null 
        //[Gas, Acqua]
        [DBTags("E")]
        Meter,
        //Nota: MSE/MMU.TYP = null & MSE / MMU.FTYM = C
        //[Gas, Acqua]  
        [DBTags("E")]
        SmartMeter,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmConnectedEquipmentKind
    {
        [DBValue("C")]
        [DBTags("G")]
        GasVolumeCorrector,
        [DBValue("I")]
        [DBTags("G")]
        GasVolumeCorrectorWithIntegratedModem,
        [DBValue("M")]
        [DBTags("G,E")]
        Modem,
        [DBValue("N")]
        [DBTags("G,E")]
        Sim,
        [DBValue("R")]
        [DBTags("E")]
        ReactiveMeasure,
        [DBValue("P")]
        [DBTags("E")]
        PeakMeasure,
        [DBValue("2")]
        [DBTags("E")]
        ActiveMeasure2,
        [DBValue("3")]
        [DBTags("E")]
        ActiveMeasure3,
        [DBValue("T")]
        [DBTags("E")]
        ElectricalCurrentTransformer,
        [DBValue("V")]
        [DBTags("E")]
        VoltageTransformer,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmDeviceKind
    {
        //Nota: MSE/MMU.TYP = null & MSE / MMU.FTYM = null 
        //[Gas, Acqua]    
        Meter,
        //Nota: MSE/MMU.TYP = null & MSE / MMU.FTYM = C
        //[Gas, Acqua]  
        SmartMeter,
        [DBValue("C")]
        [DBTags("G")]
        GasVolumeCorrector,
        [DBValue("I")]
        [DBTags("G")]
        GasVolumeCorrectorWithIntegratedModem,
        [DBValue("M")]
        [DBTags("G,E")]
        Modem,
        [DBValue("N")]
        [DBTags("G,E")]
        Sim,
        [DBValue("R")]
        [DBTags("E")]
        ReactiveMeasure,
        [DBValue("P")]
        [DBTags("E")]
        PeakMeasure,
        [DBValue("2")]
        [DBTags("E")]
        ActiveMeasure2,
        [DBValue("3")]
        [DBTags("E")]
        ActiveMeasure3,
        [DBValue("T")]
        [DBTags("E")]
        ElectricalCurrentTransformer,
        [DBValue("V")]
        [DBTags("E")]
        VoltageTransformer,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmCustomerKind
    {
        [DBValue("P")]
        PrivateCitizen,
        [DBValue("A")]
        Company
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmCustomerStatus
    {
        [DBValue("A")]
        Active,
        [DBValue("N")]
        NotActive
    }

    /// <see href="https://alfresco.twsfi.local/share/page/site/retihd/wiki-page?title=DOC" />    
    /// <remarks>Please update above page with details of any value added here!</remarks>
    public enum DocReferenceKind
    {
        [DBValue("PRJ")]
        Project,
        [DBValue("PRD")]
        Product,
        [DBValue("PAC")]
        Package,
        [DBValue("ART")]
        Article,
        [DBValue("16V")]
        Report,
        /// <summary>
        /// Document in a flow for postal payments (KRE = CNRPT.KPT)
        /// </summary>
        [DBValue("INC")]
        Postal,
        /// <summary>
        /// Document is an attachment of a recovery plan (KRE = CNARI.KAR)
        /// </summary>
        [DBValue("FRP")]
        RepayPlan,
        /// <summary>
        /// Generic print template
        /// </summary>
        [DBValue("TPL")]
        Template,
        [DBValue("MSC")]
        SEPACore,
        [DBValue("MSB")]
        SEPAB2B,
        [DBValue("MSV")]
        SEPAChange,
        [DBValue("MSR")]
        SEPARepeal,
        /// <summary>
        /// Print template for customers payments' reminders
        /// </summary>
        [DBValue("MSM")]
        Delay,
        /// <summary>
        /// Attachment for customer payments' reminder actions
        /// </summary>
        [DBValue("AAM")]
        DelayAttachedAction,
        /// <summary>
        /// External attachment for customer payments' reminder actions
        /// </summary>
        [DBValue("AME")]
        ExternalAttachedAction,
        /// <summary>
        /// Communications metering 117/15
        /// </summary>
        [DBValue("M17")]
        MeteringCommunication117,
        [DBValue("RCU")]
        SII_RCU,
        [DBValue("TMZ")]
        ComunicazioniTemplate,
        [DBValue("CMZ")]
        Comunicazioni,
        [DBValue("CON")]
        CRMContatti,
        [DBValue("IIP")]
        SII_Pratiche,
        /// <summary>
        /// SEDA flow to Bank
        /// </summary>
        [DBValue("DSV")] // Flussi Seda Verso Banca
        SEDAVB,
        /// <summary>
        /// SEDA flow from Bank
        /// </summary>
        [DBValue("DSD")]
        SEDADB,
        [DBValue("MDD")]
        LTTDilazioneTemplate,
        [DBValue("MRR")]
        LTTRateizzazioneTemplate,
        /// <summary>
        /// Static PDF for Webselling
        /// </summary>
        [DBValue("DWS")]
        DocWebSelling,
        /// <summary>
        /// Attachment Webselling agreement code
        /// </summary>
        [DBValue("CWS")]
        ConventionCodeAttachment,
        /// <summary>
        /// @ACIANI 20161104 DP40-CCC037 allegati su incasso 
        /// </summary>
        [DBValue("ASI")]
        AllegatiSuIncasso,
        /// <summary>
        /// @ACIANI Lettere stampate generate sulla base del template "MDD"
        /// </summary>
        [DBValue("MDX")]
        LTTDilazioneSuScadenza,
        /// <summary>
        /// @ACIANI Lettere stampate generate sulla base del template "MRR"
        /// </summary>
        [DBValue("MRX")]
        LTTRateizzazioneSuScadenza,
        /// <summary>
        /// @ACIANI Bollettino Di dilazione su scadenza "MBD"
        /// </summary>
        [DBValue("MBD")]
        BollettitoDilazioneSuScadenza,
        /// <summary>
        /// @ACIANI Bollettino Di rateizzazione su scadenza "MBR"
        /// </summary>
        [DBValue("MBR")]
        BollettitoRateizzazioneSuScadenza,
        /// <summary>
        /// @GGIUSTINO XML incassi standard RA-CCC-83
        /// </summary>
        [DBValue("IIX")]
        XMLIncassiStandard,
        /// <summary>
        /// @GGIUSTINO allegati in XML incassi  RA-CCC-84
        /// </summary>
        [DBValue("IXA")]
        XMLIncassiStandardAllegati,
        /// <summary>
        /// @ACIANI flusso rendicontazione versamenti lottomatica
        /// </summary>
        [DBValue("INL")]
        LottomaticaRendicontazioneVersamenti,
        /// <summary>
        /// @ACIANI flusso rendicontazione versamenti CBILLUnicredit per differenziarli dai documenti POSTE
        /// </summary>
        [DBValue("ICB")]
        CBILLUnicreditRendicontazioneVersamenti,
        /// <summary>
        /// @ACIANI flusso rendicontazione versamenti SisalPay
        /// </summary>
        [DBValue("ISB")]
        SisalPayRendicontazioneVersamenti,
        /// <summary>
        /// MDM 3.0 Customer
        /// </summary>
        [DBValue("UFI")]
        Customer,
        /// <summary>
        /// MDM 3.0 Device or Meter
        /// </summary>
        [DBValue("MSE")]
        Device,
    }

    public enum DocStatusKind
    {
        [DBValue("A")]
        Active = 0,
        [DBValue("N")]
        Inactive = 1,
        [DBValue("G")]
        ToBeManaged = 2,
        [DBValue("L")]
        ToBeDownloaded = 3,
        //ref: "R: Tabella DOC, campo FST" from N. Zanghì, 07/03/2019 11:55
        //[DBValue("X")]
        //XValue = 4,
        //[DBValue("")]
        //None = 5,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmCustomReportFilter
    {
        FromDate,
        ToDate,
        ReferenceDate,
        CompanyId
    }

    /// <summary>
    /// Command kind
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmCommandKind
    {
        /// <summary>
        /// Programming/configuring a device
        /// </summary>
        [DBValue("S")]
        Settings,
        /// <summary>
        /// Data request (traces, battery, etc.)
        /// </summary>
        [DBValue("D")]
        DataRequest,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmRemoteCommandKind
    {
        [DBTags("R")]
        [DBValue("REA")]
        Reading,
        [DBTags("R")]
        [DBValue("PRO")]
        Programming,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmWfmCommandKind
    {
        [DBTags("W")]
        [DBValue("INS")]
        Installation,
        [DBTags("W")]
        [DBValue("REM")]
        Removal,
        [DBTags("W")]
        [DBValue("PRO")]
        Programming,
    }

    /// <summary>
    /// Command priority
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmCommandPriority
    {
        [DBValue("H")]
        High,
        [DBValue("M")]
        Medium,
        [DBValue("L")]
        Low,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum TammResourceSetKind
    {
        Plant,
        DeviceBrandModel,
        DeviceBrandModelSemicolon,
        DeviceBrand,
        DeviceModel,
        SimBrand,
        State,
        Province,
        City,
        PostalCode,
        Street,
        Block,
        HesProtocolCode,
        MdmSupplyPointStatusKind,
        MdmSupplyPointClosureKind,
        MdmCustomerKind,
        MdmSupplyContractStatusKind,
        MdmBillingSystemKind,
        MdmPhysicalQuantityRangeKind,
        MdmMapDatumKind,
        MdmDeviceKind,
        MdmServiceKind,
        MdmExternalSizeClassKind,
        MdmDeviceStatusKind,
        MdmConnectedEquipmentKind,
        MdmMeterKind,
        MdmMeasurementConversionKind,
        MdmAccessibilityKind,
        TrnProfileKind,
        MdmSwFeatureActivationStatus,
        TrnLanguage,
        TrnDaylightSavingTime,
        TrnTimeZone,
        MdmCompanyProfileKind,
        TrnAuthenticationKind,
        Company,
        Customer,
        MdmWorkOrderCode,
        MdmLoadProfileMeasureType,
        MdmQuarterHourLoadProfileMeasureType,
        MdmReadingMeasureType,
        MdmDeviceDataCode,
        Plugin,
        MdmPhysicalDeliveryPointsCategory,
        MdmWorkForceOrderCode,
        MdmCommandCode,
        MdmMeterCategoryForElectricServiceKind,
        MdmDeviceEvent,
        MdmDailyDeviceCommunicationOutcome,
        MdmDailyDeviceCommunicationOutcomeCriteria,
        MdmCommunicationModeForElectricService,
        MdmAlarmSource,
        MdmAlarmCategory,
        MdmAlarmValue,
        MdmAlarmStatus,
        MdmEndDeviceConfigurationCode,
        MdmEndDeviceConfigurationProfileCode,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmLibraryMode
    {
        [DBValue("M")]
        MassMarket,
        [DBValue("B")]
        BigMarket,
        [DBValue("G")]
        Gateway,
        [DBValue("D")]
        DataCollectorSystem,
        [DBValue("H")]
        HandHeldTerminal,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmMeasureTratment
    {
        [DBValue("Orario")]
        Hourly,
        [DBValue("Giornaliero")]
        Daily,
    }

    public enum MdmDeviceFirmwareStatus
    {
        [DBValue("E")]
        Enabled,
        [DBValue("D")]
        Disabled,
    }

    public enum MdmSupplyPointCommissioningStatus
    {
        [DBValue("INS")]
        Installed,
        [DBValue("RIM")]
        Removed,
        [DBValue("RAG")]
        Reachable,
        [DBValue("IRR")]
        Unreachable,
    }

    public enum MdmErpNotificationStatus
    {
        [DBValue("N")]
        New,
        [DBValue("P")]
        Processed,
        [DBValue("S")]
        Sent,
    }

    public enum MdmErpNotificationCommunicationResult
    {
        Success,
        Failed,
        AskForRetry,
    }

    public enum MdmLoadProfilePrevalidationResult
    {
        [DBValue("O")]
        Ok,
        [DBValue("K")]
        Ko,
        [DBValue("P")]
        Partial,
    }

    public enum MdmLoadProfileValidationResult
    {
        [DBValue("O")]
        Ok,
        [DBValue("K")]
        Ko,
        [DBValue("P")]
        Partial,
    }

    public enum MdmReadingInterval
    {
        [DBValue("ORARIO")] //use 'ORARIO' as Db Value into Search query
        Hourly,
        [DBValue("FASCE")] //use 'FASCE' as Db Value into Search query
        Band,
    }

    public enum MdmLoadProfileVersionKind
    {
        [DBValue("A")]
        Effective,
        [DBValue("B")]
        Elaborated
    }

    public enum MdmVersionTyping
    {
        // TBD
    }

    public enum MdmLoadProfileMeasureType
    {
        /// <summary>
        /// Active Energy Import A- (Wh)
        /// </summary>
        [DBValue("APQ")]
        [DBTags("E")]
        [DBDescription("ActiveEnergyImport")]
        Active_Energy_Import,

        /// <summary>
        /// Active Energy Export A+ (Wh)
        /// </summary>
        [DBValue("ASQ")]
        [DBTags("E")]
        [DBDescription("ActiveEnergyExport")]
        Active_Energy_Export,

        /// <summary>
        /// Reactive Energy Inductive Import I- (varh)
        /// </summary>
        [DBValue("IPQ")]
        [DBTags("E")]
        [DBDescription("ReactiveEnergyInductiveImport")]
        Reactive_Energy_Inductive_Import,

        /// <summary>
        /// Reactive Energy Inductive Export I+ (varh)
        /// </summary>
        [DBValue("ISQ")]
        [DBTags("E")]
        [DBDescription("ReactiveEnergyInductiveExport")]
        Reactive_Energy_Inductive_Export,

        /// <summary>
        /// Reactive Energy Capacitive Import C- (varh)
        /// </summary>
        [DBValue("CPQ")]
        [DBTags("E")]
        [DBDescription("ReactiveEnergyCapacitiveImport")]
        Reactive_Energy_Capacitive_Import,

        /// <summary>
        /// Reactive Energy Capacitive Export C+ (varh)
        /// </summary>
        [DBValue("CSQ")]
        [DBTags("E")]
        [DBDescription("ReactiveEnergyCapacitiveExport")]
        Reactive_Energy_Capacitive_Export,

        // TODO: Se entro Febbraio 2020 non è saltato fuori un bug legato a questa voce allora eliminare
        ///// Temperature (K)
        ///// </summary>
        //[DBValue("TMM")]
        //[DBTags("G")]
        //[DBDescription("Temperature")]
        //Temperature,
    }

    /// <summary>
    ///Result of an erp request notification
    /// </summary>
    public enum MdmErpRequestNotificationResult
    {
        UnableToExecute,
        Success,
        Failed,
        AttemptFailed
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmMeterCategoryForElectricServiceKind
    {
        [DBDescription("Enel2G")]
        [DBTags("E")]
        Enel2G,
        [DBDescription("Enel1G")]
        [DBTags("E")]
        Enel1G,
        [DBDescription("GME")]
        [DBTags("E")]
        GME
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmMassiveOperationImportDataFileStatusKind
    {
        [DBValue("A")]
        Waiting,

        [DBValue("E")]
        Error,

        [DBValue("X")]
        Completed
    }

    public enum MdmEventTriggerStatus
    {
        [DBValue("N")]
        New,
        [DBValue("C")]
        Completed,
        [DBValue("E")]
        Error,
        [DBValue("X")]
        Skipped,
    }

    public enum TammAlarmChartType
    {
        AlarmSource,
        AlarmCategory,
        PhysicalDeliveryPointsCategory,
        HesProtocolCode
    }
    public enum TammDeviceCommunicationChartType
    {
        All,
        HesProtocolCode
    }
    public enum TammCellType
    {
        HeaderMember,
        EmptyMember,
        RowMember,
        Value
    }
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmStatisticType
    {
        [DBValue("N")]
        AlarmsTobeSolved,
        [DBValue("O")]
        AlarmsOnGoingResolution,
        [DBValue("W")]
        MetersTobeSolved,
        [DBValue("Q")]
        MetersOnGoingResolution,
        [DBValue("T")]
        MetersTotal,

    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmOperationalUnitKind
    {
        Internal,
        External,
    }

    [ExcludeFromCodeCoverage]
    public abstract class MdmOrmElectricPhysicalDeliveryPointsCategory
    {
        public const string VirtualOutput = "A";
        public const string Exchange = "C";
        public const string Output = "E";
        public const string ProductionPhotovoltaic = "F";
        public const string InputInterconnection = "I";
        public const string CabinMeasure = "M";
        public const string OutputInterconnection = "N";
        public const string CabinMeasureInput = "O";
        public const string Production = "P";
        public const string ChargingStation = "R";
        public const string SDAAbsorption = "X";
        public const string SDARelease = "Y";
    }

    [ExcludeFromCodeCoverage]
    public abstract class MdmOrmWaterPhysicalDeliveryPointsCategory
    {
        public const string Output = "E";
        public const string Input = "I";
        public const string IndustrialExhaust = "S";
        public const string Condominium = "C";
        public const string Divisional = "D";
        public const string MeteoricWater = "M";
        public const string SewerDrain = "F";
        public const string Process = "P";
    }

    [ExcludeFromCodeCoverage]
    public abstract class MdmOrmGasPhysicalDeliveryPointsCategory
    {
        public const string Input = "I";
        public const string OutputInterconnection = "N";
        public const string Output = "E";
        public const string CabinVirtual = "V";
        public const string TransportationUser = "M";
        public const string CabinMeasure = "S";
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmFileCategory
    {
        [DBValue("")]
        Undefined,
        [DBValue("I")]
        Image,
        [DBValue("A")]
        Audio,
        [DBValue("V")]
        Video,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmDaylightSaving
    {
        Default,        // day with 24 hours 
        SpringForward,  // day with 24 hours, from standard time to standard time
        WinterFallBack, // day with 25 hours, from daylight saving time to aylight saving
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmPowerKind
    {
        Engaged,
        Available
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmPowerComparisonOperator
    {
        LessThan,
        LessOrEqualThan,
        GreaterThan,
        GreaterOrEqualThan
    }
}
