using System;
using System.Collections.Generic;
using System.Globalization;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.HAL.Protocols
{
    public enum SRDestination
    {
        Reading = 'R',
        Trace = 'T',
        Event = 'E'
    };

    public enum CTRObj : ushort
    {
        Undefined = 0x0,

        // Serial number
        CCCode = 0x0901,

        // Portata alle condizioni di misura
        Qm = 0x0100,
        Qm15 = 0x0101,
        Qm1h = 0x0102,
        Qmc = 0x0103,

        // Volume alle condizioni di misura
        VmG = 0x0113,
        VmM = 0x0114,
        Vm1y = 0x0115,

        // Portata alle condizioni termodinamiche di riferimento
        Qb = 0x0120,
        Qb15 = 0x0121,
        QbH = 0x0122,
        QbC = 0x0123,

        // Volume alle condizioni termodinamiche di riferimento
        VbG = 0x0133,
        VbM = 0x0134,
        VbY = 0x0135,

        // Portata convenzionale alle condizioni di misura minima
        QcmMin15 = 0x0161,
        QcmMinH = 0x0162,
        QcmMinG = 0x0163,
        QcmMinM = 0x0164,

        // Portata convenzionale alle condizioni termodinamiche di riferimento minima
        QbcMin15 = 0x0171,
        QbcMinH = 0x0172,
        QbcMinG = 0x0173,
        QbcMinM = 0x0174,

        // Portata convenzionale alle condizioni di misura massima
        QcmMax15 = 0x0191,
        QcmMaxH = 0x0192,
        QcmMaxG = 0x0193,
        QcmMaxM = 0x0194,

        // Portata convenzionale alle condizioni termodinamiche di riferimento massima
        QbcMax15 = 0x01A1,
        QbcMaxH = 0x01A2,
        QbcMaxG = 0x01A3,
        QbcMaxM = 0x01A4,
        QbcMaxPf = 0x01A5,
        QbcMaxPfpre = 0x01A6,

        // Portata oraria contrattuale
        Qcontr = 0x01C2,

        // Portata oraria nominale impianto
        QnomMin = 0x01C3,
        QnomMax = 0x01C4,

        // Volume contrattuale
        VcontrG = 0x01D3,
        VcontrM = 0x01D4,
        VcontrY = 0x01D5,

        // Volume prelevabile
        VpreG = 0x01E3,
        VpreM = 0x01E4,
        VpreY = 0x01E5,

        // Volume alle condizioni di misura in errore
        Ve15 = 0x01F1,
        VeG = 0x01F2,
        VeM = 0x01F3,
        VeY = 0x01F4,
        VePre = 0x01F5,

        // Volume alle condizioni termodinamiche di riferimento in errore
        //Vbe_g = 0x1F7,  //Per Alfa Centauri

        // Totalizzatore volumi alle condizioni di misura
        TotVm = 0x0200,
        TotVm15 = 0x0201,
        TotVmH = 0x0202,
        TotVmG = 0x0203,
        TotVmM = 0x0204,
        TotVmY = 0x0205,
        TotVmPf = 0x0206,

        // Totalizzatore Volumi alle condizioni termodinamiche di riferimento
        TotVb = 0x0210,
        TotVb15 = 0x0211,
        TotVbH = 0x0212,
        TotVbG = 0x0213,
        TotVbM = 0x0214,
        TotVbY = 0x0215,
        TotVbPf = 0x0216,

        // Totalizzatore volumi alle condizioni di misura in condizione di allarme
        TotVme = 0x0230,
        TotVme15 = 0x0231,
        TotVmeH = 0x0232,
        TotVmeG = 0x0233,
        TotVmeM = 0x0234,
        TotVmeY = 0x0235,
        TotVmePf = 0x0236,
        TotVmeF1 = 0x0237,
        TotVmeF2 = 0x0238,
        TotVmeF3 = 0x0239,
        TotVmePfF1 = 0x023A,
        TotVmePfF2 = 0x023B,
        TotVmePfF3 = 0x023C,

        // Totalizzatore volumi alle condizioni termodinamiche di riferimento in condizione di allarme
        TotVbe = 0x0240,
        TotVbe15 = 0x0241,
        TotVbeH = 0x0242,
        TotVbeG = 0x0243,
        TotVbeM = 0x0244,
        TotVbeY = 0x0245,
        TotVbePf = 0x0246,

        // Totalizzatore volumi alle condizioni termodinamiche di riferimento di fascia
        TotVcorF1 = 0x0250,
        TotVcorF2 = 0x0251,
        TotVcorF3 = 0x0252,
        TotVpreF1 = 0x0253,
        TotVpreF2 = 0x0254,
        TotVpreF3 = 0x0255,
        TotVeF1 = 0x0256,
        TotVeF2 = 0x0257,
        TotVeF3 = 0x0258,
        TotVepF1 = 0x0259,
        TotVepF2 = 0x025A,
        TotVepF3 = 0x025B,

        // Registri Energia
        E = 0x0300,
        E15 = 0x0301,
        EH = 0x0302,
        EG = 0x0303,
        EM = 0x0304,
        EY = 0x0305,

        // Totalizzatore energia
        TotE = 0x0310,
        TotE15 = 0x0311,
        TotEH = 0x0312,
        TotEG = 0x0313,
        TotEM = 0x0314,
        TotEY = 0x0315,
        TotEPf = 0x0316,

        //Pressioni
        P = 0x0400,
        P15 = 0x0401,
        PH = 0x0402,
        PrefAll = 0x0490,
        Pb = 0x0491,
        Ppcs = 0x492,
        Pro = 0x493,
        Pris = 0x0494,
        Ppre = 0x495,

        //Temperature
        T = 0x0700,
        T15 = 0x0701,
        TH = 0x0702,
        TrefAll = 0x7B0,
        Tb = 0x07B1,
        Tpcs = 0x07B2,
        Tcb = 0x07B3,
        Tro = 0x7B4,
        Tris = 0x07B5,
        Tpre = 0x07B6,

        ClockLongFormat = 0x0800,
        ShiftClock = 0x0812,
        OFG = 0x0813,
        DayLightSaving = 0x0820,

        AllPa = 0x0900,
        // CCODE = 0x0901,
        VF = 0x0904,
        CAP = 0x0905,
        EMSize = 0x0911,
        NSA = 0x0920,

        IdentifSW = 0x0925,

        VFM = 0x0930,
        VFA = 0x0931,

        Indirizzo = 0x0940,

        PADL = 0x0950,

        //Conversione dei volumi
        ZI = 0x0A16,
        RELDENSITY = 0x0A36,
        AIRDENSITY = 0x0A46,
        GASDENSITY = 0x0A56,

        FormuleCalcVol = 0x0AB4,

        //Analisi gas
        H2C = 0x0AC0,
        COC = 0x0AC1,
        CH4C = 0x0AC2,
        N2C = 0x0AC3,
        CO2C = 0x0AC4,
        ZbI = 0x0AC7, //Non esiste per le versioni di CTR precedeti alla V8
        PCSIV2 = 0x0B16,
        PCSIV8 = 0x0AC8,

        Pdr = 0x0C00,

        AnCont = 0x0C20,
        AnCorr = 0x0C21,

        Password00 = 0x0D01,
        Password01 = 0x0D02,
        Password02 = 0x0D03,
        Password03 = 0x0D04,
        Password04 = 0x0D05,
        Password05 = 0x0D06,
        Password06 = 0x0D07,
        Password07 = 0x0D08,
        Password08 = 0x0D09,
        Password09 = 0x0D0A,
        Password10 = 0x0D11,
        Password11 = 0x0D12,
        Password12 = 0x0D13,
        Password13 = 0x0D14,
        Password14 = 0x0D15,
        Password15 = 0x0D16,
        Password16 = 0x0D17,
        Password17 = 0x0D18,
        Password18 = 0x0D19,
        Password19 = 0x0D1A,
        Password20 = 0x0D21,
        Password21 = 0x0D22,
        Password22 = 0x0D23,
        Password23 = 0x0D24,
        Password24 = 0x0D25,
        Password25 = 0x0D26,
        Password26 = 0x0D27,
        Password27 = 0x0D28,
        Password28 = 0x0D29,
        Password29 = 0x0D2A,
        Password30 = 0x0D31,
        Password31 = 0x0D32,
        Password32 = 0x0D33,
        Password33 = 0x0D34,
        Password34 = 0x0D35,
        Password35 = 0x0D36,
        Password36 = 0x0D37,
        Password37 = 0x0D38,
        Password38 = 0x0D39,
        Password39 = 0x0D3A,
        Password40 = 0x0D41,
        Password41 = 0x0D42,
        Password42 = 0x0D43,
        Password43 = 0x0D44,
        Password44 = 0x0D45,
        Password45 = 0x0D46,
        Password46 = 0x0D47,
        Password47 = 0x0D48,
        Password48 = 0x0D49,
        Password49 = 0x0D4A,

        PinDCE1 = 0x0D71,
        PinDCE2 = 0x0D72,
        PinDCE3 = 0x0D73,
        PinDCE4 = 0x0D74,

        KeyC0 = 0x0D81,
        KeyC1 = 0x0D82,
        KeyC2 = 0x0D83,
        KeyC3 = 0x0D84,
        KeyC4 = 0x0D85,

        StatoSigilli = 0x0D90,

        //Categoria comunicazione
        InboundDataCommunicationParameters = 0xE01,
        InboundSMSCommunicationParameters = 0xE02,
        CallDataCenterForDataStrategy = 0xE11,
        SendSmsToDataCenterStrategy = 0xE12,

        RifTelServer1 = 0x0E21,
        RifTelServer2 = 0x0E22,
        RifTelServer3 = 0x0E23,
        RifTelServer4 = 0x0E24,

        RifTelSAC1 = 0x0E31,
        RifTelSAC2 = 0x0E32,
        RifTelSAC3 = 0x0E33,
        RifTelSAC4 = 0x0E34,
        RifTelSAC5 = 0x0E35,
        RifTelSAC6 = 0x0E36,
        RifTelSAC7 = 0x0E37,
        RifTelSAC8 = 0x0E38,

        //CfgFinestre
        WakeUp = 0x0E70,

        TOSes0 = 0xE91,
        StatoComunicazione = 0xEF0,
        ModemStatus = 0xA004,
        GSM1 = 0x0EC0,

        CfgSpontanee0 = 0x0ED0,
        CfgSpontanee1 = 0x0ED1,
        CfgSpontanee2 = 0x0ED2,

        GRPSDCE1 = 0x0EE1,
        GRPSDCE2 = 0x0EE2,

        BatterieAutonomiaResidua = 0xF50,
        BatterieOreUtilizzo = 0xF51,
        SostituzioneBatterie = 0x110A,      //da ver. 8
        SostituzioneBatterieXpPf = 0x111A,

        //Event
        Eventi = 0x1001,
        EventiA = 0x1002,
        EventiT = 0x1003,
        NEM = 0x1010,

        ResetCodaEventi = 0x1100,
        SetClock = 0x1101,
        SetConfigurationStatus = 0x1102,
        SetPassword = 0x1105,
        DisattivaSigilli = 0x1106,
        AttivaSigilli = 0x1107,
        ResetDiagnosticaV2 = 0x1109,
        ProgTarif = 0x110B,
        ModKeyC = 0x110D,

        ForceCall = 0x1117,


        VisualizzaStampaMessaggio = 0x1112,

        //Descritto in appendice B al CTRV20 def 5-2013
        ValveCommand = 0x1120,
        //Descritto in appendice B al CTRV20 def 5-2013
        FPDL = 0x1130,

        StatoDispositivo = 0x1200,
        StatoValvola = 0x1202,
        DiagCorrente = 0x1220,
        Diagnostica = 0x1263,

        //Output digitali
        ConfDo1 = 0x1341,
        ConfDo2 = 0x1342,
        ConfDo3 = 0x1343,
        ConfDo4 = 0x1344,
        ConfDo5 = 0x1345,
        ConfDo6 = 0x1346,
        ConfDo7 = 0x1347,
        ConfDo8 = 0x1348,

        //Peso impulsi
        ImpVm = 0x1371,
        ImpVbs = 0x1372,

        PeriodoFatturaz = 0x1702,
        Custom81A0Object = 0x81A0,
        Custom81B0Object = 0x81B0,
        Custom91A0Object = 0x91A0,
        Custom9700Object = 0x9700, //Disco per apparati Fiorentini 
        CustomA001Object = 0xA001, //DiagP per apparati Fiorentini
        CustomA006Object = 0xA006, // CCID per apparati Fiorentini
        CustomA007Object = 0xA007, // CCID per apparati Fiorentini
        FiotecFSostSens = 0x9133,
        PGV = 0x953,
        FiotecMatricolaDCE = 0xA008,
    };

    // tipologia di valori associata all'oggetto
    public enum CTRObjType
    {
        SingleVal,                  // solo valore
        SingleValHM,               // valore + ora (tipo massimo o minimo giornaliero)
        SingleValDHM,              // valore + giorno e ora (tipo massimo o minimo mensile)
        SingleValMDHM,             // valore + mese, giorno e ora (tipo massimo o minimo annuale)
        SingleValMDMD,             // valore + mese e giorno (di start) + mese e giorno (di end)
        TimeMdsWithoutQlf,         // mese, giorno e secondi
        ByteCoupleWithQlf,
        ObjectIDName,               // formato classico di un object ID
        MeterInfoType,
        EventInfoType,
        AlarmEventType,
        TriggerEventType,
        Voluntary,
        RifTelServerValue,
        RifTelSACValue,
        SingleByte,
        WakeUpValue,
        PeriodoFatturazValue,
        PasswordValue,
        Octet,
        VisualizzaStampaMessaggioValue,
        //SingleVal_NH,       // valore + numero ore 
        DOValue,
        IdSigilloOre,
        SingleHexVal,
        Key_Mabagement,
        Bin2x,
        Bin1Bin1Bin1Bin1x,
        Bin3Bin3,
        ValuesArray,

        //Descritto in appendice B al CTRV20 def 5-2013
        ValveCommand,   //1+1+5+5++1+3

        GrpsDCE
    };

    public enum Sigilli : byte
    {
        // V8
        ActivateAll = 0,
        EventRegisterReset = 1,
        FactoryConfigReset = 2,
        DefaultConfigReset = 3,
        StateChange = 4,
        VolumeConversionParamsChange = 9,
        AnalysisParamsChange = 10,
        SoftwareDownload = 11,
        ResetPasswordToDefault = 12,
        FioTecTaraturaESostituzioneModuli = 13,
        Ecor4TotVm = 14,
        SetAllToDefault = 15,

        //V2
        DatabaseResetV2 = 2,
        EventRegisterResetV2 = 1,
        ResetPasswordToDefaultV2 = 3,
        StateChangeV2 = 4,
        DateTimeTeleConfigurationV2 = 8,
        CorrectionTeleConfigurationV2 = 9,
        AnalysisParamsChangeV2 = 10,
        ValveConfig = 5
    }

    /// <summary>
    /// Classe di supporto con le proprieta' di un singolo oggetto del protocollo CTR
    /// necessarie per l'estrazione e la memorizzazione del relativo valore
    /// </summary>
    public class CTRObjProps
    {
        //public SRDestination type { get; private set; } // tipo destinazione in StrategyResult
        public CTRObjType valType { get; private set; }  // tipo di dati dell'oggetto
        public int valLength { get; private set; }      // lungh. attributi val/def (byte)
        public OutType destNameCode { get; private set; }   // codifica nome in StartegyResult
        // ...........

        public CTRObjProps(CTRObjType ValObjT, int valL, OutType destNCod)
        {
            valType = ValObjT;
            valLength = valL;
            destNameCode = destNCod;
        }
    }

    /// <summary>
    /// Classe statica che espone un dizionario che permette di ricavare, dall'ID
    /// di un oggetto del protocollo CTR, le relative proprietà dell'oggetto
    /// stesso, da utilizzare per la decodifica dei valori e la memorizzazione
    /// nella struttura StrategyResult
    /// </summary>
    public static class CTRObjsInfo
    {
        static Dictionary<ushort, CTRObjProps> objsInfo;

        /// <summary>
        /// Costruttore statico della classe (eseguito una sola volta alla prima
        /// invocazione di un metodo della classe stessa)
        /// </summary>
        static CTRObjsInfo()
        {
            objsInfo = new Dictionary<ushort, CTRObjProps>();

            // inizializza il dizionario con i dati di tutti gli oggetti di interesse

            // portata alle condizioni di misura
            objsInfo.Add((ushort)(CTRObj.Qm), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Qm));        //v2 OK,
            objsInfo.Add((ushort)(CTRObj.Qm15), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Qm15));  //v2 OK,
            objsInfo.Add((ushort)(CTRObj.Qm1h), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Qm1h));  //v2 OK,
            objsInfo.Add((ushort)(CTRObj.Qmc), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Qmc));      //v2 OK,

            // volume alle condizioni di misura
            objsInfo.Add((ushort)(CTRObj.VmG), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.VmG));    //v2 OK,
            objsInfo.Add((ushort)(CTRObj.VmM), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.VmM));    //v2 OK,
            objsInfo.Add((ushort)(CTRObj.Vm1y), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Vm1y));  //v2 OK,

            // Portata alle condizioni termodinamiche di riferimento
            objsInfo.Add((ushort)(CTRObj.Qb), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Qb));        //v2 OK,
            objsInfo.Add((ushort)(CTRObj.Qb15), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Qb15));  //v2 OK,
            objsInfo.Add((ushort)(CTRObj.QbH), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.QbH));    //v2 OK,
            objsInfo.Add((ushort)(CTRObj.QbC), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Qbc));      //v2 OK,

            // Volume alle condizioni termodinamiche di riferimento
            objsInfo.Add((ushort)(CTRObj.VbG), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.VbG));    //v2 OK,
            objsInfo.Add((ushort)(CTRObj.VbM), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.VbM));    //v2 OK,
            objsInfo.Add((ushort)(CTRObj.VbY), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.VbY));    //v2 OK,

            // Volume alle condizioni termodinamiche di riferimento in errore
            //objsInfo.Add((ushort)(CTRObj.Vbe_g), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.VbG));  //Per Alfa Centauri


            // Portata convenzionale alle condizioni termodinamiche di riferimento massima
            objsInfo.Add((ushort)(CTRObj.QbcMax15), new CTRObjProps(CTRObjType.SingleValHM, 3, OutType.QbcMax15));         //v2 3+1+1=5
            objsInfo.Add((ushort)(CTRObj.QbcMaxH), new CTRObjProps(CTRObjType.SingleValHM, 3, OutType.QbcMaxH));           //v2 3+1+1=5
            objsInfo.Add((ushort)(CTRObj.QbcMaxG), new CTRObjProps(CTRObjType.SingleValHM, 3, OutType.QbcMaxG));           //v2 3+1+1=5
            objsInfo.Add((ushort)(CTRObj.QbcMaxM), new CTRObjProps(CTRObjType.SingleValDHM, 3, OutType.QbcMaxM));          //v2 3+1+1+1=6
            objsInfo.Add((ushort)(CTRObj.QbcMaxPf), new CTRObjProps(CTRObjType.SingleValMDHM, 3, OutType.QbcMaxPf));       //v2 3+1+1+1+1=7
            objsInfo.Add((ushort)(CTRObj.QbcMaxPfpre), new CTRObjProps(CTRObjType.SingleValMDHM, 3, OutType.QbcMaxPfpre)); //v2 3+1+1+1+1=7



            //......................

            // Totalizzatore volumi alle condizioni di misura
            objsInfo.Add((ushort)(CTRObj.TotVm), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVm));        //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVm15), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVm15));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVmH), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVmH));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVmG), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVmG));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVmM), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVmM));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVmY), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVmY));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVmPf), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVmPf));  //v2 OK

            objsInfo.Add((ushort)(CTRObj.TotVme), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVme));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVmeG), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVmeG));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVmePf), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVmePf));  //v2 OK

            // Totalizzatore Volumi alle condizioni termodinamiche di riferimento
            objsInfo.Add((ushort)(CTRObj.TotVb), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVb));        //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVb15), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVb15));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVbH), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVbH));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVbG), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVbG));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVbM), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVbM));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVbY), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVbY));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVbPf), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVbPf));  //v2 OK

            objsInfo.Add((ushort)(CTRObj.TotVbe), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVbe));

            //Come outType uso Toto_Vme_g Se un giorno introdurrremo il TotVbe_g devo sostituirlo
            objsInfo.Add((ushort)(CTRObj.TotVbeG), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVmeG));  //v2 OK  


            // Totalizzatore volumi alle condizioni termodinamiche di riferimento di fascia
            objsInfo.Add((ushort)(CTRObj.TotVcorF1), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVcorF1));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVcorF2), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVcorF2));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVcorF3), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVcorF3));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVpreF1), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVpreF1));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVpreF2), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVpreF2));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVpreF3), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVpreF3));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVeF1), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVeF1));      //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVeF2), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVeF2));      //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVeF3), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVeF3));      //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVepF1), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVepF1));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVepF2), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVepF2));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.TotVepF3), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.TotVepF3));    //v2 OK

            //// volumi
            //objsInfo.Add(0x202, new CTRObjProps(SRDestination.Trace, 4, (int)TraceType.VolOraMis));

            //// 
            objsInfo.Add(0x400, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PressMisIstant));                      //v2 OK

            //// pressioni
            objsInfo.Add((ushort)CTRObj.P15, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.P15));                  //v2 OK
            objsInfo.Add((ushort)CTRObj.PH, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PH));                    //v2 OK
            objsInfo.Add((ushort)CTRObj.PrefAll, new CTRObjProps(CTRObjType.ValuesArray, 15, OutType.PressRifAll));           //v2 OK
            objsInfo.Add((ushort)CTRObj.Pb, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PressRifVol));                    //v2 OK
            objsInfo.Add((ushort)CTRObj.Ppcs, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PressRifPCS));                  //v2 OK
            objsInfo.Add((ushort)CTRObj.Pro, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PressRifMassVol));               //v2 OK
            objsInfo.Add((ushort)CTRObj.Pris, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PressRifRiserva));              //v2 OK
            objsInfo.Add((ushort)CTRObj.Ppre, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PressRifPreset));               //v2 OK

            //// temperature
            objsInfo.Add((ushort)CTRObj.T, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.T));                        //v2 OK
            objsInfo.Add((ushort)CTRObj.T15, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.T15));                  //v2 OK
            objsInfo.Add((ushort)CTRObj.TH, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.TH));                    //v2 OK
            objsInfo.Add((ushort)CTRObj.TrefAll, new CTRObjProps(CTRObjType.ValuesArray, 18, OutType.TempRifAll));           //v2 OK
            objsInfo.Add((ushort)CTRObj.Tb, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.TempRifVol));                    //v2 OK
            objsInfo.Add((ushort)CTRObj.Tpcs, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.TempRifPCS));                  //v2 OK
            objsInfo.Add((ushort)CTRObj.Tcb, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.TempRifCombPCS));               //v2 OK
            objsInfo.Add((ushort)CTRObj.Tro, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.TempRifMassVol));               //v2 OK
            objsInfo.Add((ushort)CTRObj.Tris, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.TempRifRiserva));              //v2 OK
            objsInfo.Add((ushort)CTRObj.Tpre, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.TempRifPreset));               //v2 OK


            objsInfo.Add((ushort)CTRObj.ZI, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.ZI));                    //v2 OK
            objsInfo.Add((ushort)CTRObj.RELDENSITY, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.RELDENSITY));          //v2 OK
            objsInfo.Add((ushort)CTRObj.AIRDENSITY, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.AIRDENSITY));          //v2 OK
            objsInfo.Add((ushort)CTRObj.GASDENSITY, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.GASDENSITY));              //v2 OK
            ////
            objsInfo.Add((ushort)CTRObj.H2C, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.H2C));                  //v2 OK
            objsInfo.Add((ushort)CTRObj.COC, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.COC));                  //v2 OK
            objsInfo.Add((ushort)CTRObj.CH4C, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.CH4C));                //v2 OK
            objsInfo.Add((ushort)CTRObj.N2C, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.N2C));                  //v2 OK
            objsInfo.Add((ushort)CTRObj.CO2C, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.CO2C));                //v2 OK
            objsInfo.Add((ushort)CTRObj.ZbI, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.ZbI));                  //v2 OK
            //objsInfo.Add((ushort)CTRObj.PCS_i, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PCS_i));                //v2 OK
            objsInfo.Add((ushort)CTRObj.PCSIV2, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PCS));                //v2 OK
            objsInfo.Add((ushort)CTRObj.PCSIV8, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PCS));                //v2 OK

            objsInfo.Add((ushort)CTRObj.AllPa, new CTRObjProps(CTRObjType.MeterInfoType, 35, OutType.AllPa));         //v8 OK 12+5+4+6+3+4+1
            objsInfo.Add((ushort)CTRObj.NSA, new CTRObjProps(CTRObjType.SingleVal, 16, OutType.Parametri));             // da verificare
            objsInfo.Add((ushort)CTRObj.IdentifSW, new CTRObjProps(CTRObjType.MeterInfoType, 11, OutType.Parametri));   //v8 OK 4+4+3
            objsInfo.Add((ushort)CTRObj.VFM, new CTRObjProps(CTRObjType.SingleVal, 10, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.VFA, new CTRObjProps(CTRObjType.SingleVal, 10, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.ClockLongFormat, new CTRObjProps(CTRObjType.MeterInfoType, 9, OutType.Clock));  //v8 OK 1+1+1+1+1+1+1+1+1
            objsInfo.Add((ushort)CTRObj.ShiftClock, new CTRObjProps(CTRObjType.SingleVal, 2, OutType.ShiftClock));      //v8 OK
            objsInfo.Add((ushort)CTRObj.OFG, new CTRObjProps(CTRObjType.SingleVal, 1, OutType.Parametri));                 //verifica v2
            objsInfo.Add((ushort)CTRObj.DayLightSaving, new CTRObjProps(CTRObjType.SingleValMDMD, 1, OutType.DayLightSaving)); //V2 1+1+1+1+1=5

            objsInfo.Add((ushort)CTRObj.Eventi, new CTRObjProps(CTRObjType.EventInfoType, 17, OutType.Eventi));         //v8 OK 1+1+1+1+1+2+1+1+5+4=18
            objsInfo.Add((ushort)CTRObj.EventiA, new CTRObjProps(CTRObjType.AlarmEventType, 17, OutType.EventiA));      //v8 OK 1+1+1+1+1+2+1+1+5+4=18
            objsInfo.Add((ushort)CTRObj.EventiT, new CTRObjProps(CTRObjType.TriggerEventType, 40, OutType.EventiT));    //v8 OK, 1+1+....
            objsInfo.Add((ushort)CTRObj.NEM, new CTRObjProps(CTRObjType.SingleVal, 2, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.ResetCodaEventi, new CTRObjProps(CTRObjType.Bin2x, 0, OutType.None));           //v8 2

            objsInfo.Add((ushort)CTRObj.Indirizzo, new CTRObjProps(CTRObjType.SingleVal, 2, OutType.Indirizzo));        //v8 OK
            objsInfo.Add((ushort)CTRObj.InboundDataCommunicationParameters, new CTRObjProps(CTRObjType.TimeMdsWithoutQlf, 5, OutType.Parametri));  //v8 OK 1+2+1+1
            objsInfo.Add((ushort)CTRObj.InboundSMSCommunicationParameters, new CTRObjProps(CTRObjType.TimeMdsWithoutQlf, 5, OutType.Parametri));   //v8 NO
            objsInfo.Add((ushort)CTRObj.CallDataCenterForDataStrategy, new CTRObjProps(CTRObjType.ByteCoupleWithQlf, 2, OutType.Parametri));        //v8 NO
            objsInfo.Add((ushort)CTRObj.SendSmsToDataCenterStrategy, new CTRObjProps(CTRObjType.ByteCoupleWithQlf, 2, OutType.Parametri));          //v8 NO

            objsInfo.Add((ushort)CTRObj.RifTelServer1, new CTRObjProps(CTRObjType.RifTelServerValue, 0, OutType.Parametri));    //v8 1+21=22
            objsInfo.Add((ushort)CTRObj.RifTelServer2, new CTRObjProps(CTRObjType.RifTelServerValue, 0, OutType.Parametri));    //v8 1+21=22
            objsInfo.Add((ushort)CTRObj.RifTelServer3, new CTRObjProps(CTRObjType.RifTelServerValue, 0, OutType.Parametri));    //v8 1+21=22
            objsInfo.Add((ushort)CTRObj.RifTelServer4, new CTRObjProps(CTRObjType.RifTelServerValue, 0, OutType.Parametri));    //v8 1+21=22

            objsInfo.Add((ushort)CTRObj.RifTelSAC1, new CTRObjProps(CTRObjType.RifTelSACValue, 0, OutType.Parametri));          //v8 1+14=15
            objsInfo.Add((ushort)CTRObj.RifTelSAC2, new CTRObjProps(CTRObjType.RifTelSACValue, 0, OutType.Parametri));          //v8 1+14=15
            objsInfo.Add((ushort)CTRObj.RifTelSAC3, new CTRObjProps(CTRObjType.RifTelSACValue, 0, OutType.Parametri));          //v8 1+14=15
            objsInfo.Add((ushort)CTRObj.RifTelSAC4, new CTRObjProps(CTRObjType.RifTelSACValue, 0, OutType.Parametri));          //v8 1+14=15
            objsInfo.Add((ushort)CTRObj.RifTelSAC5, new CTRObjProps(CTRObjType.RifTelSACValue, 0, OutType.Parametri));          //v8 1+14=15
            objsInfo.Add((ushort)CTRObj.RifTelSAC6, new CTRObjProps(CTRObjType.RifTelSACValue, 0, OutType.Parametri));          //v8 1+14=15
            objsInfo.Add((ushort)CTRObj.RifTelSAC7, new CTRObjProps(CTRObjType.RifTelSACValue, 0, OutType.Parametri));          //v8 1+14=15
            objsInfo.Add((ushort)CTRObj.RifTelSAC8, new CTRObjProps(CTRObjType.RifTelSACValue, 0, OutType.Parametri));          //v8 1+14=15

            objsInfo.Add((ushort)CTRObj.FormuleCalcVol, new CTRObjProps(CTRObjType.SingleByte, 0, OutType.Parametri));          //v8 1
            objsInfo.Add((ushort)CTRObj.CfgSpontanee0, new CTRObjProps(CTRObjType.Voluntary, 0, OutType.Parametri));            //v8 4+4+4+4+4+4=24
            objsInfo.Add((ushort)CTRObj.CfgSpontanee1, new CTRObjProps(CTRObjType.Voluntary, 0, OutType.Parametri));            //v8 4+4+4+4+4+4=24
            objsInfo.Add((ushort)CTRObj.CfgSpontanee2, new CTRObjProps(CTRObjType.Voluntary, 0, OutType.Parametri));            //v8 4+4+4+4+4+4=24

            objsInfo.Add((ushort)CTRObj.BatterieAutonomiaResidua, new CTRObjProps(CTRObjType.Bin3Bin3, 3, OutType.Parametri));            //v8 4+4+4+4+4+4=24
            objsInfo.Add((ushort)CTRObj.BatterieOreUtilizzo, new CTRObjProps(CTRObjType.MeterInfoType, 3, OutType.Parametri));            //v8 4+4+4+4+4+4=24
            objsInfo.Add((ushort)CTRObj.SostituzioneBatterie, new CTRObjProps(CTRObjType.Bin1Bin1Bin1Bin1x, 4, OutType.Parametri));       //v8 1+1+1+1=4


            objsInfo.Add((ushort)CTRObj.WakeUp, new CTRObjProps(CTRObjType.WakeUpValue, 40, OutType.WakeUp));
            objsInfo.Add((ushort)CTRObj.TOSes0, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Toses0));

            objsInfo.Add((ushort)CTRObj.GSM1, new CTRObjProps(CTRObjType.SingleVal, 1, OutType.GSM1));

            objsInfo.Add((ushort)CTRObj.GRPSDCE1, new CTRObjProps(CTRObjType.GrpsDCE, 111, OutType.Parametri));      //da controllare il mapping e la versione v
            objsInfo.Add((ushort)CTRObj.GRPSDCE2, new CTRObjProps(CTRObjType.GrpsDCE, 111, OutType.Parametri));      //da controllare il mapping e la versione v

            objsInfo.Add((ushort)CTRObj.PeriodoFatturaz, new CTRObjProps(CTRObjType.PeriodoFatturazValue, 4, OutType.PeriodoFatturaz));
            //objsInfo.Add((ushort)CTRObj.ProgTarif, new CTRObjProps(CTRObjType.ParameterValue, 0, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Pdr, new CTRObjProps(CTRObjType.Octet, 7, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password00, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password01, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password02, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password03, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password04, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password05, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password06, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password07, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password08, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password09, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password10, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password11, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password12, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password13, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password14, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password15, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password16, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password17, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password18, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password19, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password20, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password21, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password22, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password23, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password24, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password25, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password26, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password27, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password28, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password29, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password30, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password31, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password32, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password33, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password34, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password35, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password36, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password37, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password38, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password39, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password40, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password41, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password42, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password43, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password44, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password45, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password46, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password47, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password48, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password49, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.PinDCE1, new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.PinDCE2, new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.PinDCE3, new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.PinDCE4, new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.KeyC0, new CTRObjProps(CTRObjType.Key_Mabagement, 32, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.KeyC1, new CTRObjProps(CTRObjType.Key_Mabagement, 32, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.KeyC2, new CTRObjProps(CTRObjType.Key_Mabagement, 32, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.KeyC3, new CTRObjProps(CTRObjType.Key_Mabagement, 32, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.KeyC4, new CTRObjProps(CTRObjType.Key_Mabagement, 32, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.StatoSigilli, new CTRObjProps(CTRObjType.SingleVal, 2, OutType.StatoSigilli));

            objsInfo.Add((ushort)CTRObj.VisualizzaStampaMessaggio, new CTRObjProps(CTRObjType.VisualizzaStampaMessaggioValue, 108, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.StatoDispositivo, new CTRObjProps(CTRObjType.SingleByte, 1, OutType.StatoDispositivo));
            objsInfo.Add((ushort)CTRObj.StatoValvola, new CTRObjProps(CTRObjType.SingleByte, 1, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.DiagCorrente, new CTRObjProps(CTRObjType.SingleByte, 2, OutType.Diagnostica));
            objsInfo.Add((ushort)CTRObj.Diagnostica, new CTRObjProps(CTRObjType.SingleByte, 2, OutType.Diagnostica));

            //objsInfo.Add((ushort)CTRObj.DisattivaSigilli, new CTRObjProps(CTRObjType.SingleVal_NH, 2, OutType.Parametri)); // TODO da verificare
            objsInfo.Add((ushort)CTRObj.DisattivaSigilli, new CTRObjProps(CTRObjType.IdSigilloOre, 2, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.AttivaSigilli, new CTRObjProps(CTRObjType.SingleHexVal, 1, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.ModKeyC, new CTRObjProps(CTRObjType.Key_Mabagement, 32, OutType.Parametri));

            //objsInfo.Add(0x703, new CTRObjProps(SRDestination.Reading, 3, (int)ReadingType.TempMisMedia));
            // ...........


            //Oggetti per output digitali
            objsInfo.Add((ushort)CTRObj.ConfDo1, new CTRObjProps(CTRObjType.DOValue, 19, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.ConfDo2, new CTRObjProps(CTRObjType.DOValue, 19, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.ConfDo3, new CTRObjProps(CTRObjType.DOValue, 19, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.ConfDo4, new CTRObjProps(CTRObjType.DOValue, 19, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.ConfDo5, new CTRObjProps(CTRObjType.DOValue, 19, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.ConfDo6, new CTRObjProps(CTRObjType.DOValue, 19, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.ConfDo7, new CTRObjProps(CTRObjType.DOValue, 19, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.ConfDo8, new CTRObjProps(CTRObjType.DOValue, 19, OutType.Parametri));

            //Oggetti per peso impulsi
            objsInfo.Add((ushort)CTRObj.ImpVm, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PesoImpulsiVm));
            objsInfo.Add((ushort)CTRObj.ImpVbs, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PesoImpulsiVbs));

            objsInfo.Add((ushort)CTRObj.ValveCommand, new CTRObjProps(CTRObjType.ValveCommand, 0, OutType.Parametri));          //1+16
            objsInfo.Add((ushort)CTRObj.Custom81A0Object, new CTRObjProps(CTRObjType.SingleByte, 1, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Custom9700Object, new CTRObjProps(CTRObjType.SingleVal, 2, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.CustomA001Object, new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.CustomA006Object, new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.CustomA007Object, new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.CAP, new CTRObjProps(CTRObjType.SingleVal, 1, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.EMSize, new CTRObjProps(CTRObjType.SingleVal, 1, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.CCCode, new CTRObjProps(CTRObjType.SingleVal, 16, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.ModemStatus, new CTRObjProps(CTRObjType.SingleVal, 16, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.StatoComunicazione, new CTRObjProps(CTRObjType.SingleVal, 16, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.AnCont, new CTRObjProps(CTRObjType.SingleVal, 16, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.AnCorr, new CTRObjProps(CTRObjType.SingleVal, 16, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.PGV, new CTRObjProps(CTRObjType.SingleVal, 16, OutType.Parametri));
        }

        /// <summary>
        /// Ritorna le proprieta' dell'oggetto con il codice specificato, o null se
        /// l'oggetto non è presente nel dizionario
        /// </summary>
        /// <param name="wObjId">codice identificativo dell'oggetto</param>
        /// <returns>proprieta' dell'oggetto o null</returns>
        public static CTRObjProps GetObjProps(ushort wObjId)
        {
            if (objsInfo.ContainsKey(wObjId))
            {
                return objsInfo[wObjId];
            }
            return null;
        }
        /// <summary>
        /// Ritorna le proprieta' dell'oggetto con il codice specificato, o null se
        /// l'oggetto non è presente nel dizionario
        /// </summary>
        /// <param name="wObjId">codice identificativo dell'oggetto</param>
        /// <returns>proprieta' dell'oggetto o null</returns>
        public static CTRObjProps GetObjProps(CTRObj wObjId)
        {
            return GetObjProps((ushort)wObjId);
        }
    }

    public class CTRObjVal
    {
        public CTRObj ObjId { get; private set; }
        public ushort ObjVal { get; private set; }

        public CTRObjVal(CTRObj objId, ushort objVal)
        {
            ObjId = objId;
            ObjVal = objVal;
        }

        public static CTRObj ParseObjectId(string classicIdFormat)
        {
            string id = classicIdFormat.Replace(".", string.Empty);
            return (CTRObj)ushort.Parse(id, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }

        public static bool TryParseObjectId(string classicIdFormat, out CTRObj ctrObject)
        {
            ctrObject = (CTRObj)0;
            string id = classicIdFormat.Replace(".", string.Empty);
            ushort uObj;
            bool found = false;
            bool parsed = UInt16.TryParse(id, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uObj);
            //if (parsed)
            //{
            //    foreach (ushort value in Enum.GetValues(typeof(CTRObj)))
            //    {
            //        if (value == uObj)
            //        {
            //            ctrObject = (CTRObj)uObj;
            //            found = true;
            //            break;
            //        }
            //    }
            //}

            if (parsed)
            {
                if (!string.IsNullOrEmpty(Enum.GetName(typeof(CTRObj), uObj)))
                {
                    ctrObject = (CTRObj)uObj;
                    found = true;
                }
            }

            return parsed & found;
        }

        public static byte[] ConvertObjectIdToBytes(CTRObj id)
        {
            ulong borrow = (ulong)id;
            byte[] bytes = new byte[2];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[bytes.Length - i - 1] = (byte)(borrow & 0xFF);
                borrow = borrow >> 8;
            }
            return bytes;
        }

        /// <summary>
        /// Ritorna una stringa in formato AA.B.C dell'oggetto passato come parametro. Modificata per essere invertibile con CTRObjVal.ParseObjectId
        /// </summary>
        /// <param name="id">Oggetto CTR</param>
        /// <returns>Stringa di valori esadecimali separati da punti</returns>
        public static string ConvertObjectIdToString(CTRObj id)
        {
            ushort idValue = (ushort)id;
            //Modificata per produrre risultati del tipo AA.B.C anziché AA.0B.0C
            //return string.Format(CultureInfo.InvariantCulture, "{0:x2}.{1:x2}.{2:x2}", 
            return string.Format(CultureInfo.InvariantCulture, "{0:x}.{1:x1}.{2:x1}",
                ((idValue >> 8) & 0xFF),
                ((idValue >> 4) & 0xF),
                (idValue & 0xF)).ToUpper();
        }

        public static byte[] FormatSingleValue(int numberOfBytes, double d)
        {
            byte kMolt = 0;

            if (d < 0)
                throw new ArgumentException("Parameter value must be non-negative.", "d");

            //int numberOfBytes = props.valLength;
            ulong maxValue = (ulong)(1 << (8 * numberOfBytes));
            decimal decimals = (decimal)(d - WMHelper.Truncate(d));

            while (decimals != 0 && kMolt < 7 && d < maxValue)
            {
                d *= 10;
                kMolt++;
                decimals = (decimal)(d - WMHelper.Truncate(d));
            }

            if (d >= maxValue)
            {
                if (kMolt == 0)
                    throw new ArgumentException("Parameter value is too large.", "d");

                d /= 10;
                kMolt--;
            }

            ulong final = (ulong)WMHelper.Truncate(d);
            byte[] bytes = new byte[1 + numberOfBytes];
            bytes[0] = kMolt;
            for (int i = 1; i <= numberOfBytes; i++)
            {
                bytes[bytes.Length - i] = (byte)(final & 0xFF);
                final = final >> 8;
            }

            return bytes;
        }
    }
}
