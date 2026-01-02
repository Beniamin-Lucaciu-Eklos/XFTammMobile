using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace SACObjects.Communications.Protocols
{
    public enum CtrObj : ushort
    {
        // Portata alle condizioni di misura
        Qm = 0x0100,
        Qm_15 = 0x0101,
        Qm_1h = 0x0102,
        Qmc = 0x0103,

        // Volume alle condizioni di misura
        Vm_g = 0x0113,
        Vm_m = 0x0114,
        Vm_1y = 0x0115,

        // Portata alle condizioni termodinamiche di riferimento
        Qb = 0x0120,
        Qb_15 = 0x0121,
        Qb_h = 0x0122,
        Qbc = 0x0123,

        // Volume alle condizioni termodinamiche di riferimento
        Vb_g = 0x0133,
        Vb_m = 0x0134,
        Vb_y = 0x0135,

        // Portata convenzionale alle condizioni di misura minima
        Qcm_min_15 = 0x0161,
        Qcm_min_h = 0x0162,
        Qcm_min_g = 0x0163,
        Qcm_min_m = 0x0164,

        // Portata convenzionale alle condizioni termodinamiche di riferimento minima
        Qbc_min_15 = 0x0171,
        Qbc_min_h = 0x0172,
        Qbc_min_g = 0x0173,
        Qbc_min_m = 0x0174,

        // Portata convenzionale alle condizioni di misura massima
        Qcm_max_15 = 0x0191,
        Qcm_max_h = 0x0192,
        Qcm_max_g = 0x0193,
        Qcm_max_m = 0x0194,

        // Portata convenzionale alle condizioni termodinamiche di riferimento massima
        Qbc_max_15 = 0x01A1,
        Qbc_max_h = 0x01A2,
        Qbc_max_g = 0x01A3,
        Qbc_max_m = 0x01A4,
        Qbc_max_pf = 0x01A5,
        Qbc_max_pfpre = 0x01A6,

        // Portata oraria contrattuale
        Qcontr = 0x01C2,

        // Portata oraria nominale impianto
        Qnom_min = 0x01C3,
        Qnom_max = 0x01C4,

        // Volume contrattuale
        Vcontr_g = 0x01D3,
        Vcontr_m = 0x01D4,
        Vcontr_y = 0x01D5,

        // Volume prelevabile
        Vpre_g = 0x01E3,
        Vpre_m = 0x01E4,
        Vpre_y = 0x01E5,

        // Volume alle condizioni di misura in errore
        Ve_15 = 0x01F1,
        Ve_g = 0x01F2,
        Ve_m = 0x01F3,
        Ve_y = 0x01F4,
        Ve_pre = 0x01F5,

        // Totalizzatore volumi alle condizioni di misura
        Tot_Vm = 0x0200,
        Tot_Vm_15 = 0x0201,
        Tot_Vm_h = 0x0202,
        Tot_Vm_g = 0x0203,
        Tot_Vm_m = 0x0204,
        Tot_Vm_y = 0x0205,
        Tot_Vm_pf = 0x0206,

        // Totalizzatore Volumi alle condizioni termodinamiche di riferimento
        Tot_Vb = 0x0210,
        Tot_Vb_15 = 0x0211,
        Tot_Vb_h = 0x0212,
        Tot_Vb_g = 0x0213,
        Tot_Vb_m = 0x0214,
        Tot_Vb_y = 0x0215,
        Tot_Vb_pf = 0x0216,

        // Totalizzatore volumi alle condizioni di misura in condizione di allarme
        Tot_Vme = 0x0230,
        Tot_Vme_15 = 0x0231,
        Tot_Vme_h = 0x0232,
        Tot_Vme_g = 0x0233,
        Tot_Vme_m = 0x0234,
        Tot_Vme_y = 0x0235,
        Tot_Vme_pf = 0x0236,
        Tot_Vme_f1 = 0x0237,
        Tot_Vme_f2 = 0x0238,
        Tot_Vme_f3 = 0x0239,
        Tot_Vme_pf_f1 = 0x023A,
        Tot_Vme_pf_f2 = 0x023B,
        Tot_Vme_pf_f3 = 0x023C,

        // Totalizzatore volumi alle condizioni termodinamiche di riferimento in condizione di allarme
        Tot_Vbe = 0x0240,
        Tot_Vbe_15 = 0x0241,
        Tot_Vbe_h = 0x0242,
        Tot_Vbe_g = 0x0243,
        Tot_Vbe_m = 0x0244,
        Tot_Vbe_y = 0x0245,
        Tot_Vbe_pf = 0x0246,

        // Totalizzatore volumi alle condizioni termodinamiche di riferimento di fascia
        Tot_Vcor_f1 = 0x0250,
        Tot_Vcor_f2 = 0x0251,
        Tot_Vcor_f3 = 0x0252,
        Tot_Vpre_f1 = 0x0253,
        Tot_Vpre_f2 = 0x0254,
        Tot_Vpre_f3 = 0x0255,
        Tot_Ve_f1 = 0x0256,
        Tot_Ve_f2 = 0x0257,
        Tot_Ve_f3 = 0x0258,
        Tot_Vep_f1 = 0x0259,
        Tot_Vep_f2 = 0x025A,
        Tot_Vep_f3 = 0x025B,

        // Registri Energia
        E = 0x0300,
        E_15 = 0x0301,
        E_h = 0x0302,
        E_g = 0x0303,
        E_m = 0x0304,
        E_y = 0x0305,

        // Totalizzatore energia
        Tot_E = 0x0310,
        Tot_E_15 = 0x0311,
        Tot_E_h = 0x0312,
        Tot_E_g = 0x0313,
        Tot_E_m = 0x0314,
        Tot_E_y = 0x0315,
        Tot_E_pf = 0x0316,

        //Pressioni
        P = 0X400,
        P_15 = 0x0401,
        P_h = 0x0402,
        Pref_all = 0x0490,
        Pb = 0x0491,
        Ppcs = 0x492,
        Pro = 0x493,
        Pris = 0x0494,
        Ppre = 0x495,

        //Temperature
        T = 0x0700,
        T_15 = 0x0701,
        T_h = 0x0702,
        Tref_all = 0x7B0,
        Tb = 0x07B1,
        Tpcs = 0x07B2,
        Tcb = 0x07B3,
        Tro = 0x7B4,
        Tris = 0x07B5,
        Tpre = 0x07B6,

        ClockLongFormat = 0x0800,
        ShiftClock = 0x0812,
        OFG = 0x0813,
        DayLightSaving = 0x820,

        ALL_PA = 0x0900,
        VF = 0x0904,
        EmSize = 0x0911,
        NSA = 0x0920,
        IdentifSW = 0x0925,
        VFM = 0x0930,
        VFA = 0x0931,
        Indirizzo = 0x0940,
        PADL = 0x0950,

        //Conversione dei volumi
        Z_i = 0x0A16,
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
        Zb_i = 0x0AC7, //Non esiste per le versioni di CTR precedeti alla V8
        PCS_i_V8 = 0x0AC8,
        PCS_i_V2 = 0x0B16,

        Pdr = 0x0C00,

        An_CONT = 0x0C20,
        An_CORR = 0x0C21,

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

        Pin_DCE1 = 0x0D71,
        Pin_DCE2 = 0x0D72,
        Pin_DCE3 = 0x0D73,
        Pin_DCE4 = 0x0D74,

        KeyC_0 = 0x0D81,
        KeyC_1 = 0x0D82,
        KeyC_2 = 0x0D83,
        KeyC_3 = 0x0D84,
        KeyC_4 = 0x0D85,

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

        TOSes_0 = 0xE91,

        GSM1 = 0x0EC0,
        GSM2 = 0x0EC4,

        CfgSpontanee0 = 0x0ED0,
        CfgSpontanee1 = 0x0ED1,
        CfgSpontanee2 = 0x0ED2,

        GRPS_DCE1 = 0x0EE1,
        GRPS_DCE2 = 0x0EE2,

        StatoComunicazione = 0xEF0,

        BatterieAutonomiaResidua = 0xF50,
        BatterieOreUtilizzo = 0xF51,
        SostituzioneBatterie = 0x110A,      //da ver. 8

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
        ResetDiag = 0x1109,
        SostBat = 0x110A,
        ProgTarif = 0x110B,
        ModKeyC = 0x110D,

        VisualizzaStampaMessaggio = 0x1112,

        ForceCall = 0x1117,

        Custom111AObject = 0x111A, //Funzione F_SOSBAT per Fiorentini V2


        //Descritto in appendice B al CTRV20 def 5-2013
        ValveCommand = 0x1120,
        //Descritto in appendice B al CTRV20 def 5-2013
        F_PDL = 0x1130,

        StatoDispositivo = 0x1200,
        StatoValvola = 0x1202,
        DiagCorrente = 0x1220,
        DiagRidStoricaDay = 0x1263,

        //Output digitali
        Conf_DO_1 = 0x1341,
        Conf_DO_2 = 0x1342,
        Conf_DO_3 = 0x1343,
        Conf_DO_4 = 0x1344,
        Conf_DO_5 = 0x1345,
        Conf_DO_6 = 0x1346,
        Conf_DO_7 = 0x1347,
        Conf_DO_8 = 0x1348,

        //Peso impulsi
        Imp_Vm = 0x1371,
        Imp_Vbs = 0x1372,

        PeriodoFatturaz = 0x1702,
        Custom8003Object = 0x8003,  //Uscita digitale per MODUS
        Custom8004Object = 0x8004,  //Uscita digitale per MODUS
        Custom81A0Object = 0x81A0,
        Custom81B0Object = 0x81B0,
        Custom9133Object = 0x9133,  //Funzione per attivazione della procedura di sostituzione sensori. Documento FIOTEC_PP4_V2_15.pdf
        PGV = 0x953,                //Parametri Gestione Valvola. Introdotto nella appendice B 
        Custom91A0Object = 0x91A0,
        Custom9700Object = 0x9700,  //Disco per apparati Fiorentini 
        CustomA001Object = 0xA001,  //DiagP per apparati Fiorentini
        CustomA004Object = 0xA004,  //Modem Status per apparati Fiorentini
        CustomA006Object = 0xA006,  //CCID del DCE1 per apparati Fiorentini
        CustomA007Object = 0xA007,  //CCID del DCE2 per apparati Fiorentini

        Stat_DI = 0x1300,
        SA_DI = 0x1301,

        Trace_A_h = 0x1512,
        Trace_A_g = 0x1513,
    };

    public enum CtrObjType
    {
        SingleVal,                  // solo valore
        SingleVal_HM,               // valore + ora (tipo massimo o minimo giornaliero)
        SingleVal_DHM,              // valore + giorno e ora (tipo massimo o minimo mensile)
        SingleVal_mDHM,             // valore + mese, giorno e ora (tipo massimo o minimo annuale)
        SingleVal_MDMD,             // valore + mese e giorno (di start) + mese e giorno (di end)
        Time_MdsWithoutQlf,         // mese, giorno e secondi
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
        IdSigillo_ore,
        SingleHexVal,
        KEY_MANAGEMENT,
        Bin2x,
        Bin1Bin1Bin1Bin1x,
        Bin3Bin3,
        ValuesArray,

        //Descritto in appendice B al CTRV20 def 5-2013
        ValveCommand,   //1+1+5+5++1+3
        Pgv,

        GprsDce,
        ModemStatus,
        PinDce
    };

    // ----- Structure Codes -----
    public enum CtrStructs : ushort
    {
        S_IGNORE = '\0',
        IDENTIF = 0x30,
        AUTHENT = 0x31,
        TABLE_DE0 = 0x32,
        TABLE_DEC = 0x33,
        TABLE_DECF = 0x34,
        TABLE_DECF1 = 0x35,
        TABLE_DECF2 = 0x36,
        REGISTER = 0x50,
        ARRAY = 0x51,
        TRACE = 0x52,
        TRACE_C = 0x53,
        OPTIONAL = 0x54,
        TRAMA = 0x55,
        ARRAY_EV = 0x56,
        NONE = 0
    }

    // ----- Function Codes -----
    public enum CtrFunctions
    {
        F_IGNORE = '\0',
        APP_ACK = 'K',
        APP_NACK = 'N',
        IDENTIF = 'I',
        IDENT_ANSW = 'J',
        AUTENTH = 'H',
        AUTENTH_ANSW = 'Y',
        QUERY = 'Q',
        ANSWER = 'A',
        VOLUNTARY = 'V',
        VOLUNT_CNF = 'G',
        EXECUTE = 'F',
        WRITE = 'W',
        END_SESS = 'E',

        //V8
        APP_ACK_V8 = 0x2B,
        APP_NACK_V8 = 0x2D,
        IDENTIF_V8 = 0x28,
        IDENT_ANSW_V8 = 0x29,
        VOLUNTARY_V8 = 0x3B,
        EXECUTE_V8 = 0x26,
        WRITE_V8 = 0x2F,
        END_SESS_V8 = 0x25,
        QUERY_V8 = 0x3f,
        ANSWER_V8 = 0x21,
        DOWNLOAD_V8 = '$',
    }

    public enum CtrTypeAttr
    {
        INVALID = 0,        // Non valido
        QLF = 0x01,         // Qualificatore
        VAL = 0x02,         // Valore
        ACC = 0x04,         // Descrittore accessi
        DEF = 0x08          // Valore di default
    }

    public class CtrV8Command
    {
        //Object commandData;
        public CtrFunctions dataType;
        public GeneralPacket packetData;
    }


    /// <summary>
    /// Classe di supporto con le proprieta' di un singolo oggetto del protocollo CTR
    /// necessarie per l'estrazione e la memorizzazione del relativo valore
    /// </summary>
    public class CtrObjProps
    {
        //public SRDestination type { get; private set; } // tipo destinazione in StrategyResult
        public CtrObjType valType { get; private set; }  // tipo di dati dell'oggetto
        public int valLength { get; private set; }      // lungh. attributi val/def (byte)
        public OutType destNameCode { get; private set; }   // codifica nome in StartegyResult
                                                            // ...........

        public CtrObjProps(CtrObjType ValObjT, int valL, OutType destNCod)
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
    public static class CtrObjsInfo
    {
        static readonly Dictionary<ushort, CtrObjProps> objsInfo;

        /// <summary>
        /// Costruttore statico della classe (eseguito una sola volta alla prima
        /// invocazione di un metodo della classe stessa)
        /// </summary>
        static CtrObjsInfo()
        {
            objsInfo = new Dictionary<ushort, CtrObjProps>
            {
                // inizializza il dizionario con i dati di tutti gli oggetti di interesse
                // portata alle condizioni di misura
                [(ushort)CtrObj.Qm] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.Qm),        //v2 OK,
                [(ushort)CtrObj.Qm] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.Qm),        //v2 OK,
                [(ushort)CtrObj.Qm_15] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.Qm_15),  //v2 OK,
                [(ushort)CtrObj.Qm_1h] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.Qm_1h),  //v2 OK,
                [(ushort)CtrObj.Qmc] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.Qmc),      //v2 OK,

                // volume alle condizioni di misura
                [(ushort)CtrObj.Vm_g] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.Vm_g),    //v2 OK,
                [(ushort)CtrObj.Vm_m] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.Vm_m),    //v2 OK,
                [(ushort)CtrObj.Vm_1y] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.Vm_1y),  //v2 OK,

                // Portata alle condizioni termodinamiche di riferimento
                [(ushort)CtrObj.Qb] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.Qb),        //v2 OK,
                [(ushort)CtrObj.Qb_15] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.Qb_15),  //v2 OK,
                [(ushort)CtrObj.Qb_h] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.Qb_h),    //v2 OK,
                [(ushort)CtrObj.Qbc] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.Qbc),      //v2 OK,

                // Volume alle condizioni termodinamiche di riferimento
                [(ushort)CtrObj.Vb_g] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.Vb_g),    //v2 OK,
                [(ushort)CtrObj.Vb_m] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.Vb_m),    //v2 OK,
                [(ushort)CtrObj.Vb_y] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.Vb_y),    //v2 OK,


                // Portata convenzionale alle condizioni termodinamiche di riferimento massima
                [(ushort)CtrObj.Qbc_max_15] = new CtrObjProps(CtrObjType.SingleVal_HM, 3, OutType.Qbc_max_15),         //v2 3+1+1=5
                [(ushort)CtrObj.Qbc_max_h] = new CtrObjProps(CtrObjType.SingleVal_HM, 3, OutType.Qbc_max_h),           //v2 3+1+1=5
                [(ushort)CtrObj.Qbc_max_g] = new CtrObjProps(CtrObjType.SingleVal_HM, 3, OutType.Qbc_max_g),           //v2 3+1+1=5
                [(ushort)CtrObj.Qbc_max_m] = new CtrObjProps(CtrObjType.SingleVal_DHM, 3, OutType.Qbc_max_m),          //v2 3+1+1+1=6
                [(ushort)CtrObj.Qbc_max_pf] = new CtrObjProps(CtrObjType.SingleVal_mDHM, 3, OutType.Qbc_max_pf),       //v2 3+1+1+1+1=7
                [(ushort)CtrObj.Qbc_max_pfpre] = new CtrObjProps(CtrObjType.SingleVal_mDHM, 3, OutType.Qbc_max_pfpre), //v2 3+1+1+1+1=7



                //......................

                // Totalizzatore volumi alle condizioni di misura
                [(ushort)CtrObj.Tot_Vm] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vm),        //v2 OK
                [(ushort)CtrObj.Tot_Vm_15] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vm_15),  //v2 OK
                [(ushort)CtrObj.Tot_Vm_h] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vm_h),    //v2 OK
                [(ushort)CtrObj.Tot_Vm_g] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vm_g),    //v2 OK
                [(ushort)CtrObj.Tot_Vm_m] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vm_m),    //v2 OK
                [(ushort)CtrObj.Tot_Vm_y] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vm_y),    //v2 OK
                [(ushort)CtrObj.Tot_Vm_pf] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vm_pf),  //v2 OK

                [(ushort)CtrObj.Tot_Vme] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vme),  //v2 OK
                [(ushort)CtrObj.Tot_Vme_g] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vme_g),  //v2 OK
                [(ushort)CtrObj.Tot_Vme_pf] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vme_pf),  //v2 OK

                // Totalizzatore Volumi alle condizioni termodinamiche di riferimento
                [(ushort)CtrObj.Tot_Vb] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vb),        //v2 OK
                [(ushort)CtrObj.Tot_Vb_15] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vb_15),  //v2 OK
                [(ushort)CtrObj.Tot_Vb_h] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vb_h),    //v2 OK
                [(ushort)CtrObj.Tot_Vb_g] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vb_g),    //v2 OK
                [(ushort)CtrObj.Tot_Vb_m] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vb_m),    //v2 OK
                [(ushort)CtrObj.Tot_Vb_y] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vb_y),    //v2 OK
                [(ushort)CtrObj.Tot_Vb_pf] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vb_pf),  //v2 OK

                //Come outType uso Toto_Vme_g Se un giorno introdurrremo il Tot_Vbe_g devo sostituirlo
                [(ushort)CtrObj.Tot_Vbe_g] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vme_g),  //v2 OK  


                // Totalizzatore volumi alle condizioni termodinamiche di riferimento di fascia
                [(ushort)CtrObj.Tot_Vcor_f1] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vcor_f1),  //v2 OK
                [(ushort)CtrObj.Tot_Vcor_f2] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vcor_f2),  //v2 OK
                [(ushort)CtrObj.Tot_Vcor_f3] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vcor_f3),  //v2 OK
                [(ushort)CtrObj.Tot_Vpre_f1] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vpre_f1),  //v2 OK
                [(ushort)CtrObj.Tot_Vpre_f2] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vpre_f2),  //v2 OK
                [(ushort)CtrObj.Tot_Vpre_f3] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vpre_f3),  //v2 OK
                [(ushort)CtrObj.Tot_Ve_f1] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Ve_f1),      //v2 OK
                [(ushort)CtrObj.Tot_Ve_f2] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Ve_f2),      //v2 OK
                [(ushort)CtrObj.Tot_Ve_f3] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Ve_f3),      //v2 OK
                [(ushort)CtrObj.Tot_Vep_f1] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vep_f1),    //v2 OK
                [(ushort)CtrObj.Tot_Vep_f2] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vep_f2),    //v2 OK
                [(ushort)CtrObj.Tot_Vep_f3] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Tot_Vep_f3),    //v2 OK

                //// volumi
                //objsInfo.Add(0x202, new CtrObjProps(SRDestination.Trace, 4, (int)TraceType.VolOraMis));

                //// pressioni
                [(ushort)CtrObj.P] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.PressMisIstant),           //v2 OK
                [(ushort)CtrObj.P_15] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.P_15),                  //v2 OK
                [(ushort)CtrObj.P_h] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.P_h),                    //v2 OK
                [(ushort)CtrObj.Pref_all] = new CtrObjProps(CtrObjType.ValuesArray, 15, OutType.PressRifAll),    //v2 OK
                [(ushort)CtrObj.Pb] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.PressRifVol),             //v2 OK
                [(ushort)CtrObj.Ppcs] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.PressRifPCS),           //v2 OK
                [(ushort)CtrObj.Pro] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.PressRifMassVol),        //v2 OK
                [(ushort)CtrObj.Pris] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.PressRifRiserva),       //v2 OK
                [(ushort)CtrObj.Ppre] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.PressRifPreset),        //v2 OK

                //// temperature
                [(ushort)CtrObj.T] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.T),                        //v2 OK
                [(ushort)CtrObj.T_15] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.T_15),                  //v2 OK
                [(ushort)CtrObj.T_h] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.T_h),                    //v2 OK
                [(ushort)CtrObj.Tref_all] = new CtrObjProps(CtrObjType.ValuesArray, 18, OutType.TempRifAll),     //v2 OK
                [(ushort)CtrObj.Tb] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.TempRifVol),              //v2 OK
                [(ushort)CtrObj.Tpcs] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.TempRifPCS),            //v2 OK
                [(ushort)CtrObj.Tcb] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.TempRifCombPCS),         //v2 OK
                [(ushort)CtrObj.Tro] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.TempRifMassVol),         //v2 OK
                [(ushort)CtrObj.Tris] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.TempRifRiserva),        //v2 OK
                [(ushort)CtrObj.Tpre] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.TempRifPreset),         //v2 OK

                [(ushort)CtrObj.EmSize] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.Parametri),

                [(ushort)CtrObj.Z_i] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.Z_i),                    //v2 OK
                [(ushort)CtrObj.RELDENSITY] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.RELDENSITY),      //v2 OK
                [(ushort)CtrObj.AIRDENSITY] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.AIRDENSITY),      //v2 OK
                [(ushort)CtrObj.GASDENSITY] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.GASDENSITY),      //v2 OK
                                                                                                                 ////
                [(ushort)CtrObj.H2C] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.H2C),                  //v2 OK
                [(ushort)CtrObj.COC] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.COC),                  //v2 OK
                [(ushort)CtrObj.CH4C] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.CH4C),                //v2 OK
                [(ushort)CtrObj.N2C] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.N2C),                  //v2 OK
                [(ushort)CtrObj.CO2C] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.CO2C),                //v2 OK
                [(ushort)CtrObj.Zb_i] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.Zb_i),                  //v2 OK
                                                                                                                 //objsInfo.Add((ushort)CtrObj.PCS_i] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.PCS_i));                //v2 OK
                [(ushort)CtrObj.PCS_i_V2] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.PCS),                //v2 OK
                [(ushort)CtrObj.PCS_i_V8] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.PCS),                //v2 OK

                [(ushort)CtrObj.ALL_PA] = new CtrObjProps(CtrObjType.MeterInfoType, 35, OutType.ALL_PA),         //v8 OK 12+5+4+6+3+4+1
                [(ushort)CtrObj.NSA] = new CtrObjProps(CtrObjType.SingleVal, 16, OutType.Parametri),             // da verificare
                [(ushort)CtrObj.IdentifSW] = new CtrObjProps(CtrObjType.MeterInfoType, 11, OutType.Parametri),   //v8 OK 4+4+3
                [(ushort)CtrObj.VFM] = new CtrObjProps(CtrObjType.SingleVal, 10, OutType.Parametri),
                [(ushort)CtrObj.VFA] = new CtrObjProps(CtrObjType.SingleVal, 10, OutType.Parametri),
                [(ushort)CtrObj.ClockLongFormat] = new CtrObjProps(CtrObjType.MeterInfoType, 9, OutType.Clock),  //v8 OK 1+1+1+1+1+1+1+1+1
                [(ushort)CtrObj.ShiftClock] = new CtrObjProps(CtrObjType.SingleVal, 2, OutType.ShiftClock),      //v8 OK
                [(ushort)CtrObj.OFG] = new CtrObjProps(CtrObjType.SingleVal, 1, OutType.Parametri),                 //verifica v2
                [(ushort)CtrObj.DayLightSaving] = new CtrObjProps(CtrObjType.SingleVal_MDMD, 1, OutType.DayLightSaving), //V2 1+1+1+1+1=5

                [(ushort)CtrObj.Eventi] = new CtrObjProps(CtrObjType.EventInfoType, 17, OutType.Eventi),         //v8 OK 1+1+1+1+1+2+1+1+5+4=18
                [(ushort)CtrObj.EventiA] = new CtrObjProps(CtrObjType.AlarmEventType, 17, OutType.EventiA),      //v8 OK 1+1+1+1+1+2+1+1+5+4=18
                [(ushort)CtrObj.EventiT] = new CtrObjProps(CtrObjType.TriggerEventType, 40, OutType.EventiT),    //v8 OK, 1+1+....
                [(ushort)CtrObj.NEM] = new CtrObjProps(CtrObjType.SingleVal, 2, OutType.Parametri),
                [(ushort)CtrObj.ResetCodaEventi] = new CtrObjProps(CtrObjType.Bin2x, 0, OutType.None),           //v8 2

                [(ushort)CtrObj.Indirizzo] = new CtrObjProps(CtrObjType.SingleVal, 2, OutType.Indirizzo),        //Lunghezze diverse: 4 in V2 e 2 in V8
                [(ushort)CtrObj.InboundDataCommunicationParameters] = new CtrObjProps(CtrObjType.Time_MdsWithoutQlf, 5, OutType.Parametri),  //v8 OK 1+2+1+1
                [(ushort)CtrObj.InboundSMSCommunicationParameters] = new CtrObjProps(CtrObjType.Time_MdsWithoutQlf, 5, OutType.Parametri),   //v8 NO
                [(ushort)CtrObj.CallDataCenterForDataStrategy] = new CtrObjProps(CtrObjType.ByteCoupleWithQlf, 2, OutType.Parametri),        //v8 NO
                [(ushort)CtrObj.SendSmsToDataCenterStrategy] = new CtrObjProps(CtrObjType.ByteCoupleWithQlf, 2, OutType.Parametri),          //v8 NO

                [(ushort)CtrObj.RifTelServer1] = new CtrObjProps(CtrObjType.RifTelServerValue, 0, OutType.Parametri),    //v8 1+21=22
                [(ushort)CtrObj.RifTelServer2] = new CtrObjProps(CtrObjType.RifTelServerValue, 0, OutType.Parametri),    //v8 1+21=22
                [(ushort)CtrObj.RifTelServer3] = new CtrObjProps(CtrObjType.RifTelServerValue, 0, OutType.Parametri),    //v8 1+21=22
                [(ushort)CtrObj.RifTelServer4] = new CtrObjProps(CtrObjType.RifTelServerValue, 0, OutType.Parametri),    //v8 1+21=22

                [(ushort)CtrObj.RifTelSAC1] = new CtrObjProps(CtrObjType.RifTelSACValue, 0, OutType.Parametri),          //v8 1+14=15
                [(ushort)CtrObj.RifTelSAC2] = new CtrObjProps(CtrObjType.RifTelSACValue, 0, OutType.Parametri),          //v8 1+14=15
                [(ushort)CtrObj.RifTelSAC3] = new CtrObjProps(CtrObjType.RifTelSACValue, 0, OutType.Parametri),          //v8 1+14=15
                [(ushort)CtrObj.RifTelSAC4] = new CtrObjProps(CtrObjType.RifTelSACValue, 0, OutType.Parametri),          //v8 1+14=15
                [(ushort)CtrObj.RifTelSAC5] = new CtrObjProps(CtrObjType.RifTelSACValue, 0, OutType.Parametri),          //v8 1+14=15
                [(ushort)CtrObj.RifTelSAC6] = new CtrObjProps(CtrObjType.RifTelSACValue, 0, OutType.Parametri),          //v8 1+14=15
                [(ushort)CtrObj.RifTelSAC7] = new CtrObjProps(CtrObjType.RifTelSACValue, 0, OutType.Parametri),          //v8 1+14=15
                [(ushort)CtrObj.RifTelSAC8] = new CtrObjProps(CtrObjType.RifTelSACValue, 0, OutType.Parametri),          //v8 1+14=15

                [(ushort)CtrObj.FormuleCalcVol] = new CtrObjProps(CtrObjType.SingleByte, 0, OutType.Parametri),          //v8 1
                [(ushort)CtrObj.CfgSpontanee0] = new CtrObjProps(CtrObjType.Voluntary, 0, OutType.Parametri),            //v8 4+4+4+4+4+4=24
                [(ushort)CtrObj.CfgSpontanee1] = new CtrObjProps(CtrObjType.Voluntary, 0, OutType.Parametri),            //v8 4+4+4+4+4+4=24
                [(ushort)CtrObj.CfgSpontanee2] = new CtrObjProps(CtrObjType.Voluntary, 0, OutType.Parametri),            //v8 4+4+4+4+4+4=24

                [(ushort)CtrObj.BatterieAutonomiaResidua] = new CtrObjProps(CtrObjType.Bin3Bin3, 3, OutType.Parametri),            //v8 4+4+4+4+4+4=24
                [(ushort)CtrObj.BatterieOreUtilizzo] = new CtrObjProps(CtrObjType.MeterInfoType, 3, OutType.Parametri),            //v8 4+4+4+4+4+4=24
                [(ushort)CtrObj.SostituzioneBatterie] = new CtrObjProps(CtrObjType.Bin1Bin1Bin1Bin1x, 4, OutType.Parametri),       //v8 1+1+1+1=4


                [(ushort)CtrObj.WakeUp] = new CtrObjProps(CtrObjType.WakeUpValue, 40, OutType.WakeUp),
                [(ushort)CtrObj.TOSes_0] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.TOSes_0),
                [(ushort)CtrObj.GSM1] = new CtrObjProps(CtrObjType.SingleVal, 1, OutType.GSM1),
                [(ushort)CtrObj.GSM2] = new CtrObjProps(CtrObjType.SingleVal, 1, OutType.GSM1),
                [(ushort)CtrObj.GRPS_DCE1] = new CtrObjProps(CtrObjType.GprsDce, 112, OutType.Parametri),      //Lunghezze diverse: 117 in V2 e 112 in V8
                [(ushort)CtrObj.GRPS_DCE2] = new CtrObjProps(CtrObjType.GprsDce, 112, OutType.Parametri),      //Lunghezze diverse: 117 in V2 e 112 in V8

                [(ushort)CtrObj.PeriodoFatturaz] = new CtrObjProps(CtrObjType.PeriodoFatturazValue, 4, OutType.PeriodoFatturaz),
                //[(ushort)CtrObj.ProgTarif] = new CtrObjProps(CtrObjType.ParameterValue, 0, OutType.Parametri));
                [(ushort)CtrObj.Pdr] = new CtrObjProps(CtrObjType.Octet, 7, OutType.Parametri),
                [(ushort)CtrObj.An_CORR] = new CtrObjProps(CtrObjType.SingleVal, 16, OutType.Parametri),
                [(ushort)CtrObj.Password00] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password01] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password02] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password03] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password04] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password05] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password06] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password07] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password08] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password09] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password10] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password11] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password12] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password13] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password14] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password15] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password16] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password17] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password18] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password19] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password20] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password21] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password22] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password23] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password24] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password25] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password26] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password27] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password28] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password29] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password30] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password31] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password32] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password33] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password34] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password35] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password36] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password37] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password38] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password39] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password40] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password41] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password42] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password43] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password44] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password45] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password46] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password47] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password48] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Password49] = new CtrObjProps(CtrObjType.PasswordValue, 6, OutType.Parametri),
                [(ushort)CtrObj.Pin_DCE1] = new CtrObjProps(CtrObjType.PinDce, 4, OutType.Parametri),
                [(ushort)CtrObj.Pin_DCE2] = new CtrObjProps(CtrObjType.PinDce, 4, OutType.Parametri),
                [(ushort)CtrObj.Pin_DCE3] = new CtrObjProps(CtrObjType.PinDce, 4, OutType.Parametri),
                [(ushort)CtrObj.Pin_DCE4] = new CtrObjProps(CtrObjType.PinDce, 4, OutType.Parametri),
                [(ushort)CtrObj.KeyC_0] = new CtrObjProps(CtrObjType.KEY_MANAGEMENT, 32, OutType.Parametri),
                [(ushort)CtrObj.KeyC_1] = new CtrObjProps(CtrObjType.KEY_MANAGEMENT, 32, OutType.Parametri),
                [(ushort)CtrObj.KeyC_2] = new CtrObjProps(CtrObjType.KEY_MANAGEMENT, 32, OutType.Parametri),
                [(ushort)CtrObj.KeyC_3] = new CtrObjProps(CtrObjType.KEY_MANAGEMENT, 32, OutType.Parametri),
                [(ushort)CtrObj.KeyC_4] = new CtrObjProps(CtrObjType.KEY_MANAGEMENT, 32, OutType.Parametri),
                [(ushort)CtrObj.StatoSigilli] = new CtrObjProps(CtrObjType.SingleVal, 2, OutType.StatoSigilli),
                [(ushort)CtrObj.VisualizzaStampaMessaggio] = new CtrObjProps(CtrObjType.VisualizzaStampaMessaggioValue, 108, OutType.Parametri),
                [(ushort)CtrObj.StatoDispositivo] = new CtrObjProps(CtrObjType.SingleByte, 1, OutType.StatoDispositivo),
                [(ushort)CtrObj.StatoValvola] = new CtrObjProps(CtrObjType.SingleByte, 1, OutType.Parametri),
                [(ushort)CtrObj.DiagCorrente] = new CtrObjProps(CtrObjType.SingleByte, 2, OutType.Diagnostica),
                [(ushort)CtrObj.DiagRidStoricaDay] = new CtrObjProps(CtrObjType.SingleByte, 2, OutType.Diagnostica),

                //objsInfo.Add((ushort)CtrObj.DisattivaSigilli] = new CtrObjProps(CtrObjType.SingleVal_NH, 2, OutType.Parametri)); // TODO da verificare
                [(ushort)CtrObj.DisattivaSigilli] = new CtrObjProps(CtrObjType.IdSigillo_ore, 2, OutType.Parametri),
                [(ushort)CtrObj.AttivaSigilli] = new CtrObjProps(CtrObjType.SingleHexVal, 1, OutType.Parametri),
                [(ushort)CtrObj.ModKeyC] = new CtrObjProps(CtrObjType.KEY_MANAGEMENT, 32, OutType.Parametri),

                // ...........

                //Oggetti per output digitali
                [(ushort)CtrObj.Conf_DO_1] = new CtrObjProps(CtrObjType.DOValue, 19, OutType.Parametri),
                [(ushort)CtrObj.Conf_DO_2] = new CtrObjProps(CtrObjType.DOValue, 19, OutType.Parametri),
                [(ushort)CtrObj.Conf_DO_3] = new CtrObjProps(CtrObjType.DOValue, 19, OutType.Parametri),
                [(ushort)CtrObj.Conf_DO_4] = new CtrObjProps(CtrObjType.DOValue, 19, OutType.Parametri),
                [(ushort)CtrObj.Conf_DO_5] = new CtrObjProps(CtrObjType.DOValue, 19, OutType.Parametri),
                [(ushort)CtrObj.Conf_DO_6] = new CtrObjProps(CtrObjType.DOValue, 19, OutType.Parametri),
                [(ushort)CtrObj.Conf_DO_7] = new CtrObjProps(CtrObjType.DOValue, 19, OutType.Parametri),
                [(ushort)CtrObj.Conf_DO_8] = new CtrObjProps(CtrObjType.DOValue, 19, OutType.Parametri),

                //Oggetti per peso impulsi
                [(ushort)CtrObj.Imp_Vm] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.PesoImpulsi_Vm),
                [(ushort)CtrObj.Imp_Vbs] = new CtrObjProps(CtrObjType.SingleVal, 3, OutType.PesoImpulsi_Vbs),

                [(ushort)CtrObj.ValveCommand] = new CtrObjProps(CtrObjType.ValveCommand, 0, OutType.Parametri),          //1+16
                [(ushort)CtrObj.PGV] = new CtrObjProps(CtrObjType.Pgv, 0, OutType.Parametri),

                [(ushort)CtrObj.Custom8003Object] = new CtrObjProps(CtrObjType.SingleByte, 1, OutType.Parametri),
                [(ushort)CtrObj.Custom8004Object] = new CtrObjProps(CtrObjType.SingleByte, 1, OutType.Parametri),
                [(ushort)CtrObj.Custom81A0Object] = new CtrObjProps(CtrObjType.SingleByte, 1, OutType.Parametri),
                [(ushort)CtrObj.Custom9700Object] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Parametri),
                [(ushort)CtrObj.CustomA001Object] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Parametri),
                [(ushort)CtrObj.CustomA004Object] = new CtrObjProps(CtrObjType.ModemStatus, 4, OutType.Parametri),
                [(ushort)CtrObj.CustomA006Object] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Parametri),
                [(ushort)CtrObj.CustomA007Object] = new CtrObjProps(CtrObjType.SingleVal, 4, OutType.Parametri),
                [(ushort)CtrObj.Stat_DI] = new CtrObjProps(CtrObjType.SingleVal, 1, OutType.Parametri),
                [(ushort)CtrObj.SA_DI] = new CtrObjProps(CtrObjType.SingleVal, 1, OutType.Parametri),
                [(ushort)CtrObj.Trace_A_h] = new CtrObjProps(CtrObjType.SingleVal, 32, OutType.Parametri),
                [(ushort)CtrObj.Trace_A_g] = new CtrObjProps(CtrObjType.SingleVal, 32, OutType.Parametri),
                [(ushort)CtrObj.An_CONT] = new CtrObjProps(CtrObjType.SingleVal, 16, OutType.Parametri),
                [(ushort)CtrObj.StatoComunicazione] = new CtrObjProps(CtrObjType.SingleVal, 14, OutType.Parametri)
            };
        }

        /// <summary>
        /// Ritorna le proprieta' dell'oggetto con il codice specificato, o null se
        /// l'oggetto non è presente nel dizionario
        /// </summary>
        /// <param name="wObjId">codice identificativo dell'oggetto</param>
        /// <returns>proprieta' dell'oggetto o null</returns>
        public static CtrObjProps GetObjProps(ushort wObjId)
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
        public static CtrObjProps GetObjProps(CtrObj wObjId)
        {
            return GetObjProps((ushort)wObjId);
        }

        public static bool GetTotForTraceOf(CtrObj ctrObj, out CtrObj totCtrObj)
        {
            bool retVal = true;
            switch (ctrObj)
            {
                case CtrObj.Qm_1h:
                    totCtrObj = CtrObj.Tot_Vm_g;
                    break;

                case CtrObj.Qb_h:
                    totCtrObj = CtrObj.Tot_Vb_g;
                    break;

                case CtrObj.P_h:
                    totCtrObj = CtrObj.Tot_Vme_g;
                    break;

                case CtrObj.T_h:
                    totCtrObj = CtrObj.Qbc_max_g;
                    break;

                case CtrObj.Vm_g:
                case CtrObj.Tot_Vm_g:
                case CtrObj.Vm_m:
                    totCtrObj = CtrObj.Tot_Vm;
                    break;

                case CtrObj.Tot_Vme_g:
                    totCtrObj = CtrObj.Tot_Vme_pf;  //Incorretto: dovrebbe essere Tot_Vme
                    break;

                case CtrObj.Tot_Vb_g:
                case CtrObj.Vb_g:
                case CtrObj.Qbc_max_g:
                case CtrObj.DiagRidStoricaDay:
                    totCtrObj = CtrObj.Tot_Vb;
                    break;

                default:
                    totCtrObj = CtrObj.Tot_Vb_g;
                    retVal = false;
                    break;
            }
            return retVal;
        }
    }

    public class CtrObjVal
    {
        public CtrObj ObjId { get; private set; }
        public ushort ObjVal { get; private set; }

        public CtrObjVal(CtrObj objId, ushort objVal)
        {
            ObjId = objId;
            ObjVal = objVal;
        }

        public static CtrObj ParseObjectId(string classicIdFormat)
        {
            string id = classicIdFormat.Replace(".", string.Empty);
            return (CtrObj)ushort.Parse(id, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }

        public static bool TryParseObjectId(string classicIdFormat, out CtrObj ctrObject)
        {
            ctrObject = (CtrObj)0;
            string id = classicIdFormat.Replace(".", string.Empty);
            bool found = false;
            bool parsed = UInt16.TryParse(id, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort uObj);

            if (parsed && (!string.IsNullOrEmpty(Enum.GetName(typeof(CtrObj), uObj))))
            {
                ctrObject = (CtrObj)uObj;
                found = true;
            }

            return parsed && found;
        }

        public static byte[] ConvertObjectIdToBytes(CtrObj id)
        {
            ulong borrow = (ulong)id;
            byte[] bytes = new byte[2];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[bytes.Length - i - 1] = (byte)(borrow & 0xFF);
                borrow >>= 8;
            }
            return bytes;
        }

        /// <summary>
        /// Ritorna una stringa in formato AA.B.C dell'oggetto passato come parametro. 
        /// Modificata per essere invertibile con CtrObjVal.ParseObjectId
        /// </summary>
        /// <param name="id">Oggetto CTR</param>
        /// <returns>Stringa di valori esadecimali separati da punti</returns>
        public static string ConvertObjectIdToString(CtrObj id)
        {
            ushort idValue = (ushort)id;
            //Modificata per produrre risultati del tipo AA.B.C anziché AA.0B.0C
            return string.Format(CultureInfo.InvariantCulture, "{0:x}.{1:x1}.{2:x1}",
                (idValue >> 8) & 0xFF,
                (idValue >> 4) & 0xF,
                idValue & 0xF).ToUpper();
        }

        public static byte[] FormatSingleValue(int numberOfBytes, double d)
        {
            byte kMolt = 0;

            if (d < 0)
                throw new ArgumentException("Parameter value must be non-negative.", "d");

            //int numberOfBytes = props.valLength;
            ulong maxValue = ((ulong)1) << (8 * numberOfBytes);
            decimal decimals = (decimal)(d - WMHelper.Truncate(d));

            //Kmolt è su tre bit, quindi il suo valore non può superare 7.
            //Perciò qualunque decimale minore di 10 ^-7 (0.0000001) può essere trascurato, perchè, spostando
            //la virgola di 7 posti, non riuscirei comunque ad ottenere un intero, e quindi non lo potrei rappresentare.
            //Pertanto sostituisco il vecchio test
            //while (decimals != 0 && kMolt < 7 && d < maxValue)
            //con quello attuale, che, trascurando i decimali troppo piccoli, ferma il calcolo del Kmolt a valori
            //più bassi e corretti. Con il vecchio formato il valore 1.11 veniva reso come 11100000 con Kmolt = 7,
            //mentre, con il nuovo formato, viene reso cpme 111 con Kmolt = 2.
            while ((decimals >= (decimal)0.0000001) && kMolt < 7 && d < maxValue)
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
                final >>= 8;
            }

            return bytes;
        }
    }

    public static class CtrQlf
    {
        public static byte GetFascia(byte qlf)
        {
            if (qlf == 0xFF)
                return 0;
            return (byte)((qlf & 0xC0) >> 6);
        }

        public static byte QLFGetValidatore(byte qlf)
        {
            return (byte)((qlf & 0x18) >> 3);
        }

        /// <summary>
        /// Restituisce la validità del dato estratta dal qualificatore. 
        /// Può restituire solo Valido o Invalido
        /// </summary>
        /// <param name="qlf"></param>
        /// <returns>ValidityCheck/returns>
        private static ValidityCheck GetValidityFromQlf(byte qlf)
        {
            byte validity = (byte)((qlf & 0x18) >> 3);

            if (validity == 0)
                return ValidityCheck.Ok;

            return ValidityCheck.Invalid;

            //switch (validity)
            //{
            //    case 0:  //Valido
            //        return ValidityCheck.Ok;

            //    case 1:  //In manutenzione
            //    case 2:
            //    case 3: //Riservato
            //        return ValidityCheck.Invalid;
            //}
            //return ValidityCheck.Null;
        }

        public static double? QLFConvertVal(byte qlf, uint baseVal, uint valL)
        {
            if (qlf == 0xFF)
                return null;

            uint shifter = baseVal;
            bool allFF = true;
            for (int i = 0; i < valL; ++i)
            {
                if ((shifter & 0xFF) != 0xFF)
                {
                    allFF = false;
                    break;
                }
                shifter >>= 8;
            }
            if (allFF)
                return null;

            return baseVal / Math.Pow(10, qlf & 0x07);
        }

        private static bool IsAllFF(uint baseVal, uint valLengt)
        {
            uint shifter = baseVal;
            for (int i = 0; i < valLengt; ++i)
            {
                if ((shifter & 0xFF) != 0xFF)
                {
                    return false;
                }
                shifter >>= 8;
            }
            return true;
        }

        public static (double Value, ValidityCheck Check) GetValueAndCheck(byte qlf, uint baseVal, uint valL)
        {
            if (qlf == 0xFF)
                return (0, ValidityCheck.Null);

            ValidityCheck check = GetValidityFromQlf(qlf);
            bool isAllVF = IsAllFF(baseVal, valL);

            //Se il valore è 0xFFFF ed il check è invalido o null sostituisco
            //il valore con 0xFFFF con il valore 0.
            //In realtà ho modificato il metodo GetValidityFromQlf in modo che possa restituire solo
            //Valido o Invalido, pertanto posso rimuovere il caso di check == ValidityCheck.Null
            if (isAllVF &&
                ((check == ValidityCheck.Invalid) /*|| (check == ValidityCheck.Null)*/))
                return (0, check);

            //Se il valore è 0xFFFF lo tratto come un numero qualsiasi e lo divido per il Kmolt
            double value = baseVal / Math.Pow(10, (qlf & 0x07));

            return (value, check);
        }

    }

    public class DwldGroupAckResult
    {
        public byte byGruppoR; //numero di segmenti correttamente ricevuti
        public ushort wLastSegmReceived;
        public ushort[] wSegments;

        public DwldGroupAckResult()
        {
            byGruppoR = 0;
            wLastSegmReceived = 0;
            wSegments = new ushort[8];
        }

        public bool IsSegmCorrectlyReceived(ushort segmOrderNumber)
        {
            return wSegments.Contains(segmOrderNumber);
        }
    }




    /// <summary>
    /// Informazioni da utilizzare per la codifica/decodifica di un pacchetto
    /// </summary>
    public class CtrPacket
    {
        public uint Address;        // indirizzo
        public byte ByProfi;        // Ldt + Profilo del Client
        public byte ByFunct;        // codice della funzione
        public byte ByStruct;       // codice della struttura dati
        public byte ByChan;         // canale di misura
        public byte[] PacketData;   // dati del pacchetto
        public byte[] Cpa;          // codice protez. aggiuntivo (4 byte)

        public CtrPacket() { }

        public CtrPacket(uint address, byte byProfi, byte byChan, byte[] query_data)
        {
            this.Address = address;
            this.ByProfi = byProfi;
            this.ByChan = byChan;
            this.PacketData = query_data;
        }
    }

    #region classi derivate da CTR Packet

    // Classe con le informazioni di istanziazione di un pacchetto Ack
    public class CtrAckPacket : CtrPacket
    {
        public CtrAckPacket(uint address, byte byProfi, byte byChan, byte[] ackData)
        {
            this.Address = address;
            this.ByProfi = byProfi;
            this.ByChan = byChan;
            this.ByFunct = (byte)CtrFunctions.APP_ACK;
            this.ByStruct = (byte)CtrStructs.NONE;
            this.PacketData = ackData;
        }
    }

    // Classe con le informazioni di istanziazione di un pacchetto Nack
    public class CtrNackPacket : CtrPacket
    {
        public CtrNackPacket(uint address, byte byProfi, byte byChan, byte[] nackData)
        {
            this.Address = address;
            this.ByProfi = byProfi;
            this.ByChan = byChan;
            this.ByFunct = (byte)CtrFunctions.APP_NACK;
            this.ByStruct = (byte)CtrStructs.NONE;
            this.PacketData = nackData;
        }
    }

    // Classe con le informazioni di istanziazione di un pacchetto Identification
    public class CtrIdentifPacket : CtrPacket
    {
        public CtrIdentifPacket(uint address, byte byProfi, byte[] idData)
        {
            this.Address = address;
            this.ByProfi = byProfi;
            this.ByChan = 0;
            this.ByFunct = (byte)CtrFunctions.IDENTIF;
            this.ByStruct = (byte)CtrStructs.IDENTIF;
            this.PacketData = idData;
        }
    }

    // Classe con le informazioni di istanziazione di un pacchetto Authentication
    public class CtrAuthentPacket : CtrPacket
    {
        public CtrAuthentPacket(uint address, byte[] idData)
        {
            this.Address = address;
            this.ByChan = 0;
            this.ByFunct = (byte)CtrFunctions.AUTENTH;
            this.ByStruct = (byte)CtrStructs.AUTHENT;
            this.PacketData = idData;
        }
    }

    // ----- End of Session -----

    // Classe con le informazioni di istanziazione di un pacchetto End Of Session
    public class CtrEosPacket : CtrPacket
    {
        public CtrEosPacket(uint address, byte byProfi)
        {
            this.Address = address;
            this.ByProfi = byProfi;
            this.ByChan = 0;
            this.ByFunct = (byte)CtrFunctions.END_SESS;
            this.ByStruct = (byte)CtrStructs.NONE;
            this.PacketData = new byte[128];
        }
    }

    public class CtrV2EosPacket : CtrPacket
    {
        public CtrV2EosPacket(uint address, byte byProfi)
        {
            this.Address = address;
            this.ByProfi = byProfi;
            this.ByChan = 0;
            this.ByFunct = (byte)CtrFunctions.END_SESS;
            this.ByStruct = (byte)CtrStructs.NONE;
            this.PacketData = new byte[130];
        }
    }

    // Classe con le informazioni di istanziazione di un pacchetto Query Register
    public class CtrRegisterPacket : CtrPacket
    {
        public CtrRegisterPacket(uint address, byte byProfi, byte byChan, byte[] query_data)
        {
            this.Address = address;
            this.ByProfi = byProfi;
            this.ByChan = byChan;
            this.ByFunct = (byte)CtrFunctions.QUERY;
            this.ByStruct = (byte)CtrStructs.REGISTER;
            this.PacketData = query_data;
        }
    }

    public class CtrArrayPacket : CtrPacket
    {
        public CtrArrayPacket(uint address, byte byProfi, byte byChan, byte[] query_data)
        {
            this.Address = address;
            this.ByProfi = byProfi;
            this.ByChan = byChan;
            this.ByFunct = (byte)CtrFunctions.QUERY;
            this.ByStruct = (byte)CtrStructs.ARRAY;
            this.PacketData = query_data;
        }
    }

    public class CtrArrayEventiPacket : CtrPacket
    {
        public CtrArrayEventiPacket(uint address, byte byProfi, byte byChan, byte[] query_data)
        {
            this.Address = address;
            this.ByProfi = byProfi;
            this.ByChan = byChan;
            this.ByFunct = (byte)CtrFunctions.QUERY;
            this.ByStruct = (byte)CtrStructs.ARRAY_EV;
            this.PacketData = query_data;
        }
    }

    public class CtrTracePacket : CtrPacket
    {
        public CtrTracePacket(uint address, byte byProfi, byte byChan, byte[] query_data)
        {
            this.Address = address;
            this.ByProfi = byProfi;
            this.ByChan = byChan;
            this.ByFunct = (byte)CtrFunctions.QUERY;
            this.ByStruct = (byte)CtrStructs.TRACE;
            this.PacketData = query_data;
        }
    }

    // Classe con le informazioni di istanziazione di un pacchetto Query Trace_C
    public class CtrTraceCPacket : CtrPacket
    {
        public CtrTraceCPacket(uint address, byte byProfi, byte byChan, byte[] query_data)
        {
            this.Address = address;
            this.ByProfi = byProfi;
            this.ByChan = byChan;
            this.ByFunct = (byte)CtrFunctions.QUERY;
            this.ByStruct = (byte)CtrStructs.TRACE_C;
            this.PacketData = query_data;
        }
    }

    // Classe con le informazioni di istanziazione di un pacchetto Query Table
    public class CtrTablePacket : CtrPacket
    {
        public CtrTablePacket(uint address, byte byProfi, byte byChan, byte tableId, byte[] query_data)
        {
            this.Address = address;
            this.ByProfi = byProfi;
            this.ByChan = byChan;
            this.ByFunct = (byte)CtrFunctions.QUERY;
            this.ByStruct = tableId;
            this.PacketData = query_data;
        }
    }

    public class CtrWriteRegisterPacket : CtrPacket
    {
        public CtrWriteRegisterPacket(uint address, byte byProfi, byte byChan, byte[] query_data)
        {
            this.Address = address;
            this.ByProfi = byProfi;
            this.ByChan = byChan;
            this.ByFunct = (byte)CtrFunctions.WRITE;
            this.ByStruct = (byte)CtrStructs.REGISTER;
            this.PacketData = query_data;
        }
    }

    public class CtrExecutePacket : CtrPacket
    {
        public CtrExecutePacket(uint address, byte byProfi, byte byChan, byte[] query_data)
        {
            this.Address = address;
            this.ByProfi = byProfi;
            this.ByChan = byChan;
            this.ByFunct = (byte)CtrFunctions.EXECUTE;
            this.ByStruct = (byte)CtrStructs.NONE;
            this.PacketData = query_data;
        }
    }

    #endregion

    //Modifica per serializzazione con COMPACT FRAMEWORK
    public class GeneralPacket
    {
        //Il buffer di dati
        private byte[] Data;

        //Costruttori
        public GeneralPacket(int arrayLength)
        {
            Data = new byte[arrayLength];
        }

        public GeneralPacket(byte[] byteArray) : this(byteArray.Length, byteArray)
        {
        }

        public GeneralPacket(int arrayLength, byte[] byteArray)
        {
            if (arrayLength == byteArray.Length)
            {
                Data = new byte[arrayLength];
                Array.Copy(byteArray, Data, byteArray.Length);
            }
            else
            {
                throw (new Exception("Impossibile creare la struct: array di dimensioni diverse: " + byteArray.Length + " e non " + arrayLength));
                //Forse e' il caso di lanciare questa?
                //throw new IndexOutOfRangeException();
            }
        }


        //Funzioni di get e di set di un singolo byte
        protected byte GetByte(int indexInDataArray)
        {
            return Data[indexInDataArray];
        }

        public void SetByte(byte value, int indexInDataArray)
        {
            Data[indexInDataArray] = value;
        }

        //Funzioni di get e set di un ushort
        protected ushort GetUshort(int indexInDataArray)
        {
            return BitConverter.ToUInt16(Data, indexInDataArray);
        }

        protected void SetUshort(ushort value, int indexInDataArray)
        {
            byte[] ushortByteArray = BitConverter.GetBytes(value);
            Array.Copy(ushortByteArray, 0, Data, indexInDataArray, 2);
        }

        //Funzioni di get e set di un uint
        protected uint GetUint(int indexInDataArray)
        {
            return BitConverter.ToUInt32(Data, indexInDataArray);
        }

        protected void GetUint(uint value, int indexInDataArray)
        {
            byte[] uintByteArray = BitConverter.GetBytes(value);
            Array.Copy(uintByteArray, 0, Data, indexInDataArray, 4);
        }

        //Funzioni di get e set di array di bytes
        public byte[] GetByteArray(int indexInDataArray, int length)
        {
            byte[] byteArray = new byte[length];
            Array.Copy(Data, indexInDataArray, byteArray, 0, length);
            return byteArray;
        }

        public void SetByteArray(byte[] value, int indexInDataArray, int length)
        {
            Array.Copy(value, 0, Data, indexInDataArray, length);
        }

        protected ushort[] GetUshortArray(int indexInDataArray, int ushortArrayLength)
        {
            ushort[] ushortArray = new ushort[ushortArrayLength];
            for (int i = 0; i < ushortArrayLength; i++)
            {
                ushortArray[i] = BitConverter.ToUInt16(Data, indexInDataArray + i * 2);
            }
            return ushortArray;
        }

        protected void SetUshortArray(ushort[] value, int indexInDataArray, int ushortArrayLength)
        {
            byte[] ushortByteArray;
            for (int i = 0; i < ushortArrayLength; i++)
            {
                ushortByteArray = BitConverter.GetBytes(value[i]);
                Array.Copy(ushortByteArray, 0, Data, indexInDataArray + i * 2, 2);
            }
        }

        //protected ushort GetUshortInArray(int indexInDataArray, int indexInUshortarray)
        //{
        //    return BitConverter.ToUInt16(data, indexInDataArray + indexInUshortarray*2);
        //}

        protected void SetUshortInArray(ushort value, int indexInDataArray, int indexInUshortarray)
        {
            byte[] ushortByteArray = BitConverter.GetBytes(value);
            Array.Copy(ushortByteArray, 0, Data, indexInDataArray + indexInUshortarray * 2, 2);
        }


        //Funzioni di utilita'
        public int SizeOf()
        {
            return Data.Length;
        }

        public void ByteArrayToStruct(byte[] byteArray)
        {
            if (byteArray.Length == Data.Length)
            {
                Array.Copy(byteArray, Data, byteArray.Length);
            }
            else
            {
                throw (new Exception("Impossibile creare la struct: array di dimensioni diverse"));
                //Forse e' il caso di lanciare questa?
                //throw new IndexOutOfRangeException();
            }
        }

        public byte[] StructToByteArray()
        {
            byte[] byteArray = new byte[Data.Length];
            Array.Copy(Data, byteArray, Data.Length);
            return byteArray;
        }
    }

    #region Classi derivate da General Packet

    public class CtrAckNackData : GeneralPacket
    {
        public CtrAckNackData() : base(128) { }

        public byte byAckNackCode { get { return GetByte(0); } set { SetByte(value, 0); } }
        public byte byFncCode { get { return GetByte(1); } set { SetByte(value, 1); } }
    }

    public class CtrV2AckNackData : GeneralPacket
    {
        public CtrV2AckNackData() : base(130) { }

        public byte byAckCode { get { return GetByte(0); } set { SetByte(value, 0); } }
        public byte byFncCode { get { return GetByte(1); } set { SetByte(value, 1); } }
    }

    public class CtrIdentifData : GeneralPacket
    {
        public CtrIdentifData() : base(128) { }

        public byte[] byPUK_S { /* get { return getByteArray(0, 16); } */ set { SetByteArray(value, 0, 16); } }

        public byte bySACTerm { get { return GetByte(16); } set { SetByte(value, 16); } }

        public ushort wSTId { get { return GetUshort(17); } set { SetUshort(value, 17); } }

        //Non ho messo la proprietà relativa all'array di 109 bytes
        //public byte[] byReserved
    }

    public class CtrV2IdentifData : GeneralPacket// campo dati funzione Identification (Vers. 8)
    {
        public CtrV2IdentifData() : base(130) { }

        public byte[] byPUK_S { get { return GetByteArray(0, 16); } set { SetByteArray(value, 0, 16); } }
        // 8 byte pseudocasuali

        public byte byProfilo { get { return GetByte(16); } set { SetByte(value, 16); } }  // Profilo (bit 0-3: profilo, 4-7: operator id)

        //Non metto la property reserved perchè non serve
    }

    public class CtrV8IdentifData : GeneralPacket// campo dati funzione Identification (Vers. 8)
    {
        public CtrV8IdentifData() : base(128) { }

        //Aggiunto per il Sac simulator
        public CtrV8IdentifData(byte[] byteArray) : base(128, byteArray) { }

        //Aggiunta la get per il Sac simulator
        public byte[] byPUK_S { get { return GetByteArray(0, 8); } set { SetByteArray(value, 0, 8); } } // 8 byte pseudocasuali

        public byte bySACTerm { get { return GetByte(8); } set { SetByte(value, 8); } }           // 0 = non definito; 1= Client remoto; 2 = Terminale

        public ushort wSTId { get { return GetUshort(9); } set { SetUshort(value, 9); } }        //Identificativo del Client remoto o del Terminale (=0 non esplicitato)

        //public byte[] byReserved { /* get { return getByteArray(11, 117); } */ set { setByteArray(value, 11, 117); } }  // 31 byte riservati + 86 liberi
    }

    //public class CtrIdentifAnsw : GeneralPacket// campo dati funzione Identification (Vers. 8)
    //{
    //    public CtrIdentifAnsw() : base(128) { }

    //    public CtrIdentifAnsw(byte[] byteArray) : base(128, byteArray) { }

    //    public byte[] byPDR { /* get { return getByteArray(0, 7); } */ set { SetByteArray(value, 0, 7); } }
    //    public byte[] byParams { /* get { return getByteArray(7, 35); } */ set { SetByteArray(value, 7, 35); } }

    //    public byte byNCG { get { return GetByte(42); } set { SetByte(value, 42); } }
    //    public byte byEmSize2 { get { return GetByte(43); } set { SetByte(value, 43); } }
    //    public byte byEmSize1 { get { return GetByte(44); } set { SetByte(value, 44); } }
    //    public byte byEmSize0 { get { return GetByte(45); } set { SetByte(value, 45); } }

    //    public byte[] byVIS { /* get { return getByteArray(46, 4); } */ set { SetByteArray(value, 46, 4); } }
    //    public byte[] byDatiCont { /* get { return getByteArray(50, 20); } */ set { SetByteArray(value, 50, 20); } }

    //    public ushort wNEM { get { return GetUshort(60); } set { SetUshort(value, 60); } }
    //    public ushort wNEA { get { return GetUshort(62); } set { SetUshort(value, 62); } }

    //    public byte byNET { get { return GetByte(63); } set { SetByte(value, 63); } }
    //    public byte bySD { get { return GetByte(64); } set { SetByte(value, 64); } }

    //    //Non metto la propieta' public byte[] bySpare;      // 10 byte riservati + 42 liberi

    //    public byte[] GetByPDRCopy()
    //    {
    //        return GetByteArray(0, 7);
    //    }

    //    public byte[] GetParamsCopy()
    //    {
    //        return GetByteArray(7, 35);
    //    }

    //    public byte GetByVISAtIndex(int index)
    //    {
    //        return GetByte(46 + index);
    //    }
    //}

    public class CtrV2IdentifAnsw : GeneralPacket// campo dati funzione Identification (Vers. 2)
    {
        public CtrV2IdentifAnsw() : base(130) { }

        public CtrV2IdentifAnsw(byte[] byteArray) : base(130, byteArray) { }

        public byte[] byPDR { get { return GetByteArray(0, 7); } set { SetByteArray(value, 0, 7); } }
        public byte[] byParams { get { return GetByteArray(7, 35); } set { SetByteArray(value, 7, 35); } }

        public byte byNCG { get { return GetByte(42); } set { SetByte(value, 42); } }
        public byte byEmSize2 { get { return GetByte(43); } set { SetByte(value, 43); } }
        public byte byEmSize1 { get { return GetByte(44); } set { SetByte(value, 44); } }
        public byte byEmSize0 { get { return GetByte(45); } set { SetByte(value, 45); } }

        public byte[] byPUK_S { get { return GetByteArray(46, 16); } set { SetByteArray(value, 46, 16); } }
        public byte[] byMAC { get { return GetByteArray(62, 4); } set { SetByteArray(value, 62, 4); } }
        public byte[] byDatiCont { get { return GetByteArray(66, 23); } set { SetByteArray(value, 66, 23); } }

        //Non metto la propieta' public byte[] bySpare;

        public byte[] GetByPDRCopy()
        {
            return GetByteArray(0, 7);
        }

        public byte[] GetParamsCopy()
        {
            return GetByteArray(7, 35);
        }

        public byte[] GetByPUKSCopy()
        {
            return GetByteArray(46, 16);
        }

        public byte[] GetMatricolaCopy()
        {
            return GetByteArray(73, 16);
        }

        public byte GetByMACAtIndex(int index)
        {
            return GetByte(62 + index);
        }
    }

    public class CtrV8IdentifAnsw : GeneralPacket// campo dati funzione Identification (Vers. 8)
    {
        public CtrV8IdentifAnsw() : base(128) { }

        public CtrV8IdentifAnsw(byte[] byteArray) : base(128, byteArray) { }

        //Aggiunto tutti per il Sac simulator
        public byte[] byPDR { /*get { return getByteArray(0, 7); }*/ set { SetByteArray(value, 0, 7); } }
        public byte[] byParams { /*get { return getByteArray(7, 35); }*/ set { SetByteArray(value, 7, 35); } }

        public byte byNCG { get { return GetByte(42); } set { SetByte(value, 42); } }
        //public byte byEmSize2 { get { return getByte(43); } set { setByte(value, 43); } }
        //public byte byEmSize1 { get { return getByte(44); } set { setByte(value, 44); } }
        //public byte byEmSize0 { get { return getByte(45); } set { setByte(value, 45); } }

        public byte[] byDatiCont { /*get { return getByteArray(46, 20); }*/ set { SetByteArray(value, 46, 20); } }

        //public ushort wNEM { get { return getUshort(66); } set { setUshort(value, 66); } }
        //public ushort wNEA { get { return getUshort(68); } set { setUshort(value, 68); } }

        //public byte byNET { get { return getByte(70); } set { setByte(value, 70); } }
        //public byte bySD { get { return getByte(71); } set { setByte(value, 71); } }

        public byte[] puk { /* get { return getByteArray(72, 8); } */ set { SetByteArray(value, 72, 8); } }
        //public byte[] idPT { /* get { return getByteArray(80, 9); } */ set { setByteArray(value, 80, 9); } }
        //public byte[] idSFTW { /* get { return getByteArray(89, 11); } */ set { setByteArray(value, 89, 11); } }

        //non metto la propertie Riservati
        //non metto la propertie Liberi

        public byte[] GetByPDRCopy()
        {
            return GetByteArray(0, 7);
        }

        public byte[] GetParamsCopy()
        {
            return GetByteArray(7, 35);
        }

        public byte[] GetMatricolaCopy()
        {
            return GetByteArray(53, 13);
        }

        public byte[] GetPukCopy()
        {
            return GetByteArray(72, 8);
        }
    }

    public class CtrV2AuthentData : GeneralPacket
    {
        public CtrV2AuthentData() : base(130) { }

        public byte[] byMAC { /* get { return getByteArray(0, 4); }*/ set { SetByteArray(value, 0, 4); } }

        public byte byProfilo { get { return GetByte(4); } set { SetByte(value, 4); } }  // Profilo (bit 0-3: profilo, 4-7: operator id)

        //Non ho messo la proprieta' relativa all'array di 109 bytes
        //public byte[] byReserved
    }

    public class CtrV2AuthentAnsw : GeneralPacket
    {
        public CtrV2AuthentAnsw() : base(130) { }

        public CtrV2AuthentAnsw(byte[] byteArray) : base(130, byteArray) { }

        public byte[] byPDR { get { return GetByteArray(0, 6); } set { SetByteArray(value, 0, 6); } }
        public byte[] byDataOraS { get { return GetByteArray(7, 9); } set { SetByteArray(value, 7, 9); } }

        public byte byOLAbil { get { return GetByte(16); } set { SetByte(value, 16); } }
        public byte byOLMeseStart { get { return GetByte(17); } set { SetByte(value, 17); } }
        public byte byOLGiorStart { get { return GetByte(18); } set { SetByte(value, 18); } }
        public byte byOLMeseEnd { get { return GetByte(19); } set { SetByte(value, 19); } }
        public byte byOLGiorEnd { get { return GetByte(20); } set { SetByte(value, 20); } }

        public ushort wShift { get { return GetUshort(21); } set { SetUshort(value, 21); } }

        public uint dwDiagn { get { return GetUint(23); } set { GetUint(value, 23); } }

        public byte byOFG { get { return GetByte(27); } set { SetByte(value, 27); } }

        public ushort wNEM { get { return GetUshort(28); } set { SetUshort(value, 28); } }

        public byte byStD { get { return GetByte(30); } set { SetByte(value, 30); } }
        public byte byNCG { get { return GetByte(31); } set { SetByte(value, 31); } }
        public byte byEmSize2 { get { return GetByte(32); } set { SetByte(value, 32); } }
        public byte byEmSize1 { get { return GetByte(33); } set { SetByte(value, 33); } }
        public byte byEmSize0 { get { return GetByte(34); } set { SetByte(value, 34); } }

        public byte[] byID_PT { /*get { return getByteArray(35, 9); }*/  set { SetByteArray(value, 35, 9); } }
        public byte[] byID_SFTW { /*get { return getByteArray(44, 11); }*/  set { SetByteArray(value, 44, 11); } }
        public byte[] bySpare { /*get { return getByteArray(55, 11); }*/  set { SetByteArray(value, 55, 75); } }
    }

    // ----- Query / Answer -----

    public class CtrRegisterData : GeneralPacket
    {
        public CtrRegisterData() : base(128)
        {
        }

        //Aggiunto per il Sac simulator
        public CtrRegisterData(byte[] byteArray) : base(128, byteArray)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { SetByteArray(value, 0, 6); } }
        // 6 byte password utente/profilo correnti

        public byte byNObjs { get { return GetByte(6); } set { SetByte(value, 6); } } // numero oggetti da leggere
        public byte byTypeAttr { get { return GetByte(7); } set { SetByte(value, 7); } }  // attributi da leggere (costanti CTRTypeAttr Or-ed)

        //public ushort[] wIdObj { /* get{ return getUshortArray(8, 60); } */ set { setUshortArray(value, 8, 60); } }

        public ushort[] GetWIdObjCopy()
        {
            return GetUshortArray(8, 60);
        }

        public void SetWIdObjElementAtIndex(ushort value, int indexInWIdObjArray)
        {
            SetUshortInArray(value, 8, indexInWIdObjArray);
        }
        // 60 word con gli id degli obj da leggere
    }

    public class CtrV2RegisterData : GeneralPacket
    {
        public CtrV2RegisterData() : base(130)
        {
        }

        //Aggiunto per il Sac simulator
        public CtrV2RegisterData(byte[] byteArray) : base(130, byteArray)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { SetByteArray(value, 0, 6); } }

        public byte byNObjs { get { return GetByte(6); } set { SetByte(value, 6); } } // numero oggetti da leggere
        public byte byTypeAttr { get { return GetByte(7); } set { SetByte(value, 7); } }  // attributi da leggere (costanti CTRTypeAttr Or-ed)

        //public ushort[] wIdObj { /* get{ return getUshortArray(8, 60); } */ set { setUshortArray(value, 8, 60); } }

        //Scommentato per il simulatore
        public ushort[] GetWIdObjArray()
        {
            return GetUshortArray(8, 60);
        }

        public void SetWIdObjElementAtIndex(ushort value, int indexInWIdObjArray)
        {
            SetUshortInArray(value, 8, indexInWIdObjArray);
        }
    }

    public class CtrRegAnsw : GeneralPacket
    {
        public CtrRegAnsw() : base(128)
        {
        }

        public CtrRegAnsw(byte[] byteArray) : base(128, byteArray)
        {
        }

        public byte byNObjs { get { return GetByte(0); } set { SetByte(value, 0); } } // numero oggetti da leggere
        public byte byTypeAttr { get { return GetByte(1); } set { SetByte(value, 1); } }  // attributi da leggere (costanti CTRTypeAttr Or-ed)
        public byte[] byObjsInfo { /* get { return getByteArray(2, 126); } */ set { SetByteArray(value, 2, 126); } }

        public byte[] GetByObjsInfoCopy()
        {
            return GetByteArray(2, 126);
        }
    }

    public class CtrV2RegAnsw : GeneralPacket
    {
        public CtrV2RegAnsw() : base(130)
        {
        }

        public CtrV2RegAnsw(byte[] byteArray) : base(130, byteArray)
        {
        }

        public byte byNObjs { get { return GetByte(0); } set { SetByte(value, 0); } } // numero oggetti da leggere
        public byte byTypeAttr { get { return GetByte(1); } set { SetByte(value, 1); } }  // attributi da leggere (costanti CTRTypeAttr Or-ed)
        public byte[] byObjsInfo { get { return GetByteArray(2, 128); } set { SetByteArray(value, 2, 128); } }
    }

    public class CtrV2ArrayData : GeneralPacket
    {
        public CtrV2ArrayData() : base(130)
        {
        }

        public CtrV2ArrayData(byte[] byteArray) : base(130, byteArray)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { SetByteArray(value, 0, 6); } }

        public ushort wIdObj { get { return GetUshort(6); } set { SetUshort(value, 6); } }
        public ushort wIndexQ { get { return GetUshort(8); } set { SetUshort(value, 8); } }

        public byte byCountQ { get { return GetByte(10); } set { SetByte(value, 10); } }

        //public byte[] reserved { /* get { return getByteArray(11, 119); } */ set { setByteArray(value, 11, 119); } }
    }

    public class CtrV2ArrayAnsw : GeneralPacket
    {
        public CtrV2ArrayAnsw() : base(130)
        {
        }

        public CtrV2ArrayAnsw(byte[] byteArray) : base(130, byteArray)
        {
        }

        public ushort wIdObj { get { return GetUshort(0); } set { SetUshort(value, 0); } }
        public ushort wIndexA { get { return GetUshort(2); } set { SetUshort(value, 2); } }

        public byte byCountA { get { return GetByte(4); } set { SetByte(value, 4); } }

        public ushort wCoda { get { return GetUshort(5); } set { SetUshort(value, 5); } }

        //public byte[] byObjsInfo { /* get { return getByteArray(7, 123); } */ set { setByteArray(value, 7, 123); } }

        public byte[] GetByObjsInfoCopy()
        {
            return GetByteArray(7, 123);
        }
    }

    //Dubbio: non esiste la 'CtrArrayData'?
    public class CtrArrayAnsw : GeneralPacket
    {
        public CtrArrayAnsw() : base(128)
        {
        }

        public CtrArrayAnsw(byte[] byteArray) : base(128, byteArray)
        {
        }

        public ushort wIdObj { get { return GetUshort(0); } set { SetUshort(value, 0); } }
        public ushort wIndexA { get { return GetUshort(2); } set { SetUshort(value, 2); } }

        public byte byCountA { get { return GetByte(4); } set { SetByte(value, 4); } }

        public ushort wCoda { get { return GetUshort(5); } set { SetUshort(value, 5); } }

        //public byte[] byObjsInfo { /* get { return getByteArray(7, 121); } */ set { setByteArray(value, 7, 121); } }

        public byte[] GetByObjsInfoCopy()
        {
            return GetByteArray(7, 121);
        }
    }





    //Modifica per serializzazione con COMPACT FRAMEWORK
    public class CtrTraceData : GeneralPacket
    {
        public CtrTraceData() : base(128)
        {
        }

        //Aggiunto per il Sac simulator
        public CtrTraceData(byte[] byteArray) : base(128, byteArray)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { SetByteArray(value, 0, 6); } }

        public ushort wIdObj { get { return GetUshort(6); } set { SetUshort(value, 6); } }

        public byte byPeriod { get { return GetByte(8); } set { SetByte(value, 8); } }       // periodicita' del Trace (CTRTrPeriod)
        public byte byDataStartA { get { return GetByte(9); } set { SetByte(value, 9); } }   // data inizio (anno)
        public byte byDataStartM { get { return GetByte(10); } set { SetByte(value, 10); } }   // data inizio (mese)
        public byte byDataStartG { get { return GetByte(11); } set { SetByte(value, 11); } }   // data inizio (giorno)
        public byte byDataStartHQ { get { return GetByte(12); } set { SetByte(value, 12); } } // data inizio (ora o quarto)
        public byte byCountQ { get { return GetByte(13); } set { SetByte(value, 13); } }       // numero di elementi richiesti

        //public byte[] reserved { /* get { return getByteArray(14, 114); } */ set { setByteArray(value, 14, 114); } } // 114 byte riservati (a 0)
    }

    //L'unica differenza tra questo e CTRV_TraceData e' che qui ci sono 2 bytes in piu' nel campo reserved
    public class CtrV2TraceData : GeneralPacket
    {
        public CtrV2TraceData() : base(130)
        {
        }

        //Aggiunto per il Sac simulator
        public CtrV2TraceData(byte[] byteArray) : base(130, byteArray)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { SetByteArray(value, 0, 6); } }

        public ushort wIdObj { get { return GetUshort(6); } set { SetUshort(value, 6); } }

        public byte byPeriod { get { return GetByte(8); } set { SetByte(value, 8); } }       // periodicita' del Trace (CTRTrPeriod)
        public byte byDataStartA { get { return GetByte(9); } set { SetByte(value, 9); } }   // data inizio (anno)
        public byte byDataStartM { get { return GetByte(10); } set { SetByte(value, 10); } }   // data inizio (mese)
        public byte byDataStartG { get { return GetByte(11); } set { SetByte(value, 11); } }   // data inizio (giorno)
        public byte byDataStartHQ { get { return GetByte(12); } set { SetByte(value, 12); } } // data inizio (ora o quarto)
        public byte byCountQ { get { return GetByte(13); } set { SetByte(value, 13); } }       // numero di elementi richiesti

        //public byte[] reserved { /* get { return getByteArray(14, 114); } */ set { setByteArray(value, 14, 114); } } // 114 byte riservati (a 0)
    }

    public class CtrTraceAnsw : GeneralPacket
    {
        public CtrTraceAnsw() : base(128)
        {
        }

        public CtrTraceAnsw(byte[] byteArray) : base(128, byteArray)
        {
        }

        public ushort wIdObj { get { return GetUshort(0); } set { SetUshort(value, 0); } }

        public byte byPeriod { get { return GetByte(2); } set { SetByte(value, 2); } }
        public byte byDataStartA { get { return GetByte(3); } set { SetByte(value, 3); } }
        public byte byDataStartM { get { return GetByte(4); } set { SetByte(value, 4); } }
        public byte byDataStartG { get { return GetByte(5); } set { SetByte(value, 5); } }
        public byte byDataStartHQ { get { return GetByte(6); } set { SetByte(value, 6); } }
        public byte byNRecords { get { return GetByte(7); } set { SetByte(value, 7); } }

        //Scommentata per SAC Simulator
        public byte[] byObjsInfo { get { return GetByteArray(8, 120); } set { SetByteArray(value, 08, 120); } }
    }

    //Differisce da CtrTraceAnsw solo per il fatto che l'ultimo campo ha 2 bytes in piu'
    public class CtrV2TraceAnsw : GeneralPacket
    {
        public CtrV2TraceAnsw() : base(130)
        {
        }

        public CtrV2TraceAnsw(byte[] byteArray) : base(130, byteArray)
        {
        }

        public ushort wIdObj { get { return GetUshort(0); } set { SetUshort(value, 0); } }

        public byte byPeriod { get { return GetByte(2); } set { SetByte(value, 2); } }
        public byte byDataStartA { get { return GetByte(3); } set { SetByte(value, 3); } }
        public byte byDataStartM { get { return GetByte(4); } set { SetByte(value, 4); } }
        public byte byDataStartG { get { return GetByte(5); } set { SetByte(value, 5); } }
        public byte byDataStartHQ { get { return GetByte(6); } set { SetByte(value, 6); } }
        public byte byNRecords { get { return GetByte(7); } set { SetByte(value, 7); } }

        //Scommentata per SAC Simulator
        public byte[] byObjsInfo { get { return GetByteArray(08, 122); } set { SetByteArray(value, 08, 122); } }
    }

    public class CtrTraceCData : GeneralPacket
    {
        public CtrTraceCData() : base(128)
        {
        }

        //Aggiunto per il Sac simulator
        public CtrTraceCData(byte[] byteArray) : base(128, byteArray)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { SetByteArray(value, 0, 6); } }

        public ushort wIdObj { get { return GetUshort(6); } set { SetUshort(value, 6); } }

        public byte byPeriod { get { return GetByte(8); } set { SetByte(value, 8); } }       // periodicita' del Trace (CTRTrPeriod)
        public byte byDataRifA { get { return GetByte(9); } set { SetByte(value, 9); } }   // data inizio (anno)
        public byte byDataRifM { get { return GetByte(10); } set { SetByte(value, 10); } }   // data inizio (mese)
        public byte byDataRifG { get { return GetByte(11); } set { SetByte(value, 11); } }   // data inizio (giorno)

        //public byte[] reserved { /* get { return getByteArray(12, 116); } */ set { setByteArray(value, 12, 116); } } // 116 byte riservati (a 0)
    }

    public class CtrV2TraceCData : GeneralPacket
    {
        public CtrV2TraceCData() : base(130)
        {
        }

        //Aggiunto per il Sac simulator
        public CtrV2TraceCData(byte[] byteArray) : base(130, byteArray)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { SetByteArray(value, 0, 6); } }

        public ushort wIdObj { get { return GetUshort(6); } set { SetUshort(value, 6); } }

        public byte byDataRifA { get { return GetByte(8); } set { SetByte(value, 8); } }   // data inizio (anno)
        public byte byDataRifM { get { return GetByte(9); } set { SetByte(value, 9); } }   // data inizio (mese)
        public byte byDataRifG { get { return GetByte(10); } set { SetByte(value, 10); } }   // data inizio (giorno)

        //public byte[] reserved { /* get { return getByteArray(11, 119); } */ set { setByteArray(value, 11, 119); } } // 119 byte riservati (a 0)
    }

    //Modifica per serializzazione con COMPACT FRAMEWORK
    public class CtrTraceCAnsw : GeneralPacket  // campo dati funzione Query Trace_C Answer
    {

        public CtrTraceCAnsw() : base(128)
        {
        }

        public CtrTraceCAnsw(byte[] byteArray) : base(128, byteArray)
        {
        }

        public byte[] byPDR { /* get { return getByteArray(0, 7); } */ set { SetByteArray(value, 0, 7); } } // 7 byte PDR (identificativo Server)

        public byte byDataServA { get { return GetByte(7); } set { SetByte(value, 7); } }   // data server (anno)
        public byte byDataServM { get { return GetByte(8); } set { SetByte(value, 8); } }    // data server (mese)
        public byte byDataServG { get { return GetByte(9); } set { SetByte(value, 9); } }    // data server (giorno)
        public byte byDataServH { get { return GetByte(10); } set { SetByte(value, 10); } }   // data server (ora)
        public byte byDataServm { get { return GetByte(11); } set { SetByte(value, 11); } }   // data server (minuti)
        public byte byOFG { get { return GetByte(12); } set { SetByte(value, 12); } }          // Ora fine giorno gas

        public ushort wDiagRG { get { return GetUshort(13); } set { SetUshort(value, 13); } } // Val. Diagnostica Ridotta nella data di riferim.
        public ushort wNEM { get { return GetUshort(15); } set { SetUshort(value, 15); } } // Numero eventi Metrologici in coda

        public byte byPeriod { get { return GetByte(17); } set { SetByte(value, 17); } }       // periodicita' del Trace (CTRTrPeriod)

        public ushort wIdObj { get { return GetUshort(18); } set { SetUshort(value, 18); } }  // id oggetti contenuti nel Trace ritornato

        public byte byDataRifA { get { return GetByte(20); } set { SetByte(value, 20); } }     // data riferimento (anno)
        public byte byDataRifM { get { return GetByte(21); } set { SetByte(value, 21); } }    // data riferimento (mese)
        public byte byDataRifG { get { return GetByte(22); } set { SetByte(value, 22); } }     // data riferimento (giorno)
        public byte byQlfTot { get { return GetByte(23); } set { SetByte(value, 23); } }      // qualificatore del Totalizzatore

        public uint dwTotalizz { get { return GetUint(24); } set { GetUint(value, 24); } }  // valore del Totalizzatore

        //Aggiunto per il Sac simulator
        public byte[] byObjsInfo { /* get { return getByteArray(28, 100); } */ set { SetByteArray(value, 28, 100); } }   // 100 byte con i dati ritornati

        public byte[] GetByObjsInfoCopy()
        {
            return GetByteArray(28, 100);
        }
    }

    public class CtrV2TraceCAnsw : GeneralPacket  // campo dati funzione Query Trace_C Answer
    {

        public CtrV2TraceCAnsw() : base(130)
        {
        }

        public CtrV2TraceCAnsw(byte[] byteArray) : base(130, byteArray)
        {
        }

        public byte[] byPDR { /* get { return getByteArray(0, 7); } */ set { SetByteArray(value, 0, 7); } } // 7 byte PDR (identificativo Server)

        public byte byDataServA { get { return GetByte(7); } set { SetByte(value, 7); } }   // data server (anno)
        public byte byDataServM { get { return GetByte(8); } set { SetByte(value, 8); } }    // data server (mese)
        public byte byDataServG { get { return GetByte(9); } set { SetByte(value, 9); } }    // data server (giorno)
        public byte byDataServH { get { return GetByte(10); } set { SetByte(value, 10); } }   // data server (ora)
        public byte byDataServm { get { return GetByte(11); } set { SetByte(value, 11); } }   // data server (minuti)
        public byte byOFG { get { return GetByte(12); } set { SetByte(value, 12); } }          // Ora fine giorno gas

        public ushort wDiagR { get { return GetUshort(13); } set { SetUshort(value, 13); } } // Val. Diagnostica Ridotta nella data di riferim.
        public ushort wNEM { get { return GetUshort(15); } set { SetUshort(value, 15); } } // Numero eventi Metrologici in coda
        public ushort wIdObj { get { return GetUshort(17); } set { SetUshort(value, 17); } }  // id oggetti contenuti nel Trace ritornato

        public byte byDataRifA { get { return GetByte(19); } set { SetByte(value, 19); } }     // data riferimento (anno)
        public byte byDataRifM { get { return GetByte(20); } set { SetByte(value, 20); } }    // data riferimento (mese)
        public byte byDataRifG { get { return GetByte(21); } set { SetByte(value, 21); } }     // data riferimento (giorno)
        public byte byQlfTot { get { return GetByte(22); } set { SetByte(value, 22); } }      // qualificatore del Totalizzatore

        public uint dwTotalizz { get { return GetUint(23); } set { GetUint(value, 23); } }  // valore del Totalizzatore

        public byte[] byObjsInfo { get { return GetByteArray(27, 103); } set { SetByteArray(value, 27, 103); } }   // 103 byte con i dati ritornati
    }

    public class CtrTableData : GeneralPacket  // campo dati funzione Query Trace_C Answer
    {

        public CtrTableData() : base(128)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { SetByteArray(value, 0, 6); } }

        //public byte[] reserved { /* get { return getByteArray(6, 122); } */ set { setByteArray(value, 6, 122); } }
    }

    public class CtrV2TableData : GeneralPacket  // campo dati funzione Query Trace_C Answer
    {

        public CtrV2TableData() : base(130)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { SetByteArray(value, 0, 6); } }

        //public byte[] reserved { /* get { return getByteArray(6, 124); } */ set { setByteArray(value, 6, 124); } } 
    }

    public class CtrTableAnsw : GeneralPacket  // campo dati funzione Query Trace_C Answer
    {

        public CtrTableAnsw() : base(128)
        {
        }

        public CtrTableAnsw(byte[] byteArray) : base(128, byteArray)
        {
        }

        //public byte[] byTableInfo { /* get { return getByteArray(0, 128); } */ set { setByteArray(value, 0, 128); } } 
        public byte[] GetByTableInfoCopy()
        {
            return GetByteArray(0, 128);
        }
    }

    public class CtrV2TableAnsw : GeneralPacket  // campo dati funzione Query Trace_C Answer
    {

        public CtrV2TableAnsw() : base(130)
        {
        }

        public CtrV2TableAnsw(byte[] byteArray) : base(130, byteArray)
        {
        }

        //public byte[] byTableInfo { /* get { return getByteArray(0, 130); } */ set { setByteArray(value, 0, 130); } } 
        public byte[] GetByTableInfoCopy()
        {
            return GetByteArray(0, 130);
        }
    }

    public class CtrArrayEventData : GeneralPacket
    {

        public CtrArrayEventData() : base(128)
        {
        }

        public CtrArrayEventData(byte[] byteArray) : base(128, byteArray)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { SetByteArray(value, 0, 6); } }
        public ushort wIndexQ { get { return GetUshort(6); } set { SetUshort(value, 6); } }
        //public byte[] reserved { /* get { return getByteArray(8, 120); } */ set { setByteArray(value, 8, 120); } } 

    }

    public class CtrArrayEventAnsw : GeneralPacket
    {
        public CtrArrayEventAnsw() : base(128) { }

        public CtrArrayEventAnsw(byte[] byteArray) : base(128, byteArray) { }

        public byte[] byPDR { get { return GetByteArray(0, 7); } set { SetByteArray(value, 0, 7); } }
        //public byte byQlfTotAF { get { return getByte(7); } set { setByte(value, 7); } }

        //public uint dwTotAntif { get { return getUint(8); } set { setUint(value, 8); } }

        public ushort wIndexA { get { return GetUshort(12); } set { SetUshort(value, 12); } }
        public ushort wNEM { get { return GetUshort(14); } set { SetUshort(value, 14); } }

        ////public byte[] byEvtsInfo { /* get { return getByteArray(16, 112); } */ set { setByteArray(value, 16, 112); } } 

        //public byte[] getByPDRCopy()
        //{
        //    return getByteArray(0, 7);
        //}

        public byte[] GetByEvtsInfoCopy()
        {
            return GetByteArray(16, 112);
        }
    }

    public class CtrArrayEventAnswElementForSimulator : GeneralPacket
    {

        public CtrArrayEventAnswElementForSimulator() : base(17)
        {
        }

        public byte byDataEvA { get { return GetByte(0); } set { SetByte(value, 0); } }       // data evento (anno)
        public byte byDataEvM { get { return GetByte(1); } set { SetByte(value, 1); } }       // data evento (mese)
        public byte byDataEvG { get { return GetByte(2); } set { SetByte(value, 2); } }       // data evento (giorno)
        public byte byDataEvH { get { return GetByte(3); } set { SetByte(value, 3); } }       // data evento (ora)
        public byte byDataEvm { get { return GetByte(4); } set { SetByte(value, 4); } }       // data evento (minuti)

        public ushort wProgressivo { get { return GetUshort(5); } set { SetUshort(value, 5); } }        // numero progressivo evento

        public byte byType { get { return GetByte(7); } set { SetByte(value, 7); } }          // tipo evento
        public byte byCodice { get { return GetByte(8); } set { SetByte(value, 8); } }       // codice evento

        public uint dwField1 { get { return GetUint(9); } set { GetUint(value, 9); } }        // valore del campo Add_Field1
        public uint dwField3 { get { return GetUint(13); } set { GetUint(value, 13); } }        // valore del campo Add_Field3
    }

    public class CtrV8ArrayEventAnswElement : GeneralPacket // campo dati di un elemnto Event funzione Query Array_Eventi Answer
    {

        public CtrV8ArrayEventAnswElement() : base(18)
        {
        }

        public byte byDataEvA { get { return GetByte(0); } set { SetByte(value, 0); } }       // data evento (anno)
        public byte byDataEvM { get { return GetByte(1); } set { SetByte(value, 1); } }       // data evento (mese)
        public byte byDataEvG { get { return GetByte(2); } set { SetByte(value, 2); } }       // data evento (giorno)
        public byte byDataEvH { get { return GetByte(3); } set { SetByte(value, 3); } }       // data evento (ora)
        public byte byDataEvm { get { return GetByte(4); } set { SetByte(value, 4); } }       // data evento (minuti)

        public ushort wProgressivo { get { return GetUshort(5); } set { SetUshort(value, 5); } }        // numero progressivo evento

        public byte byType { get { return GetByte(7); } set { SetByte(value, 7); } }          // tipo evento
        public byte byCodice { get { return GetByte(8); } set { SetByte(value, 8); } }       // codice evento
        public byte byTotalizerQualifier { get { return GetByte(9); } set { SetByte(value, 9); } }

        public uint dwField1 { get { return GetUint(10); } set { GetUint(value, 10); } }        // valore del campo Add_Field1
        public uint dwField3 { get { return GetUint(14); } set { GetUint(value, 14); } }        // valore del campo Add_Field3
    }

    public class CtrArrayEventAnswElement : GeneralPacket // campo dati di un elemento Event funzione Query Array_Eventi Answer
    {
        private int eventLen;
        private int byTotalizerQualifierIndex = 9;
        private int dwField1Index = 10;
        private int dwField3Index = 14;

        public CtrArrayEventAnswElement(byte[] eventData) : base(eventData)
        {
            eventLen = eventData.Length;
            if (eventLen == 17)
            {
                byTotalizerQualifierIndex = 255;
                dwField1Index = 9;
                dwField3Index = 13;
            }
        }


        public byte byDataEvA { get { return GetByte(0); } /*set { setByte(value, 0); }*/ }       // data evento (anno)
        public byte byDataEvM { get { return GetByte(1); } set { SetByte(value, 1); } }       // data evento (mese)
        public byte byDataEvG { get { return GetByte(2); } set { SetByte(value, 2); } }       // data evento (giorno)
        public byte byDataEvH { get { return GetByte(3); } set { SetByte(value, 3); } }       // data evento (ora)
        public byte byDataEvm { get { return GetByte(4); } set { SetByte(value, 4); } }       // data evento (minuti)

        public ushort wProgressivo { get { return GetUshort(5); } /*set { setUshort(value, 5); }*/ }        // numero progressivo evento

        public byte byType { get { return GetByte(7); } /*set { setByte(value, 7); }*/ }          // tipo evento
        public byte byCodice { get { return GetByte(8); } /*set { setByte(value, 8); }*/ }       // codice evento

        public byte GetTotalizerQualifier()
        {
            if (byTotalizerQualifierIndex == 255)
            {
                throw new FormatException("Totalizer qualifier is not present in this kind of event");
            }
            return GetByte(byTotalizerQualifierIndex);
        }

        public uint dwField1 { get { return GetUint(dwField1Index); } /*set { setUint(value, 10); }*/ }        // valore del campo Add_Field1
        public uint dwField3 { get { return GetUint(dwField3Index); } /*set { setUint(value, 14); }*/ }        // valore del campo Add_Field3
    }

    public class CtrVolTrace : GeneralPacket
    {

        public CtrVolTrace() : base(128)
        {
        }

        public CtrVolTrace(byte[] byteArray) : base(128, byteArray)
        {
        }

        //public byte[] byPDR { /* get { return getByteArray(0, 7); } */ set { setByteArray(value, 0, 7); } } // 7 byte PDR (identificativo Server)

        public byte byDataServA { get { return GetByte(7); } set { SetByte(value, 7); } }   // data server (anno)
        public byte byDataServM { get { return GetByte(8); } set { SetByte(value, 8); } }    // data server (mese)
        public byte byDataServG { get { return GetByte(9); } set { SetByte(value, 9); } }    // data server (giorno)
        public byte byDataServH { get { return GetByte(10); } set { SetByte(value, 10); } }   // data server (ora)
        public byte byDataServm { get { return GetByte(11); } set { SetByte(value, 11); } }   // data server (minuti)
        public byte byOFG { get { return GetByte(12); } set { SetByte(value, 12); } }          // Ora fine giorno gas

        public ushort wDiagR { get { return GetUshort(13); } set { SetUshort(value, 13); } } // Val. Diagnostica Ridotta nella data di riferim.
        public ushort wNEM { get { return GetUshort(15); } set { SetUshort(value, 15); } } // Numero eventi Metrologici in coda
        public ushort wIdObj { get { return GetUshort(17); } set { SetUshort(value, 17); } }  // id oggetti contenuti nel Trace ritornato

        public byte byPeriod { get { return GetByte(19); } set { SetByte(value, 19); } }       // periodicita' del Trace (CTRTrPeriod)        
        public byte byDataRifA { get { return GetByte(20); } set { SetByte(value, 20); } }     // data riferimento (anno)
        public byte byDataRifM { get { return GetByte(21); } set { SetByte(value, 21); } }    // data riferimento (mese)
        public byte byDataRifG { get { return GetByte(22); } set { SetByte(value, 22); } }     // data riferimento (giorno)
                                                                                               //public byte byQlfTot { get { return getByte(23); } set { setByte(value, 23); } }      // qualificatore del Totalizzatore

        ////public byte[] byObjsInfo { /* get { return getByteArray(24, 104); } */ set { setByteArray(value, 24, 104); } }   // 100 byte con i dati ritornati

        public byte[] GetByObjsInfoCopy()
        {
            return GetByteArray(24, 104);
        }
    }

    public class CtrV2VolTrace : GeneralPacket
    {

        public CtrV2VolTrace() : base(130)
        {
        }

        public CtrV2VolTrace(byte[] byteArray) : base(130, byteArray)
        {
        }

        //public byte[] byPDR { /* get { return getByteArray(0, 7); } */ set { setByteArray(value, 0, 7); } } // 7 byte PDR (identificativo Server)

        public byte byDataServA { get { return GetByte(7); } set { SetByte(value, 7); } }   // data server (anno)
        public byte byDataServM { get { return GetByte(8); } set { SetByte(value, 8); } }    // data server (mese)
        public byte byDataServG { get { return GetByte(9); } set { SetByte(value, 9); } }    // data server (giorno)
        public byte byDataServH { get { return GetByte(10); } set { SetByte(value, 10); } }   // data server (ora)
        public byte byDataServm { get { return GetByte(11); } set { SetByte(value, 11); } }   // data server (minuti)
        public byte byOFG { get { return GetByte(12); } set { SetByte(value, 12); } }          // Ora fine giorno gas

        public ushort wDiagR { get { return GetUshort(13); } set { SetUshort(value, 13); } } // Val. Diagnostica Ridotta nella data di riferim.
        public ushort wNEM { get { return GetUshort(15); } set { SetUshort(value, 15); } } // Numero eventi Metrologici in coda
        public ushort wIdObj { get { return GetUshort(17); } set { SetUshort(value, 17); } }  // id oggetti contenuti nel Trace ritornato

        public byte byPeriod { get { return GetByte(19); } set { SetByte(value, 19); } }       // periodicita' del Trace (CTRTrPeriod)        
        public byte byDataRifA { get { return GetByte(20); } set { SetByte(value, 20); } }     // data riferimento (anno)
        public byte byDataRifM { get { return GetByte(21); } set { SetByte(value, 21); } }    // data riferimento (mese)
        public byte byDataRifG { get { return GetByte(22); } set { SetByte(value, 22); } }     // data riferimento (giorno)

        //public byte[] byObjsInfo { /* get { return getByteArray(23, 107); } */ set { setByteArray(value, 23, 107); } }   // 100 byte con i dati ritornati

        public byte[] GetByObjsInfoCopy()
        {
            return GetByteArray(23, 107);
        }
    }

    public class CtrDownloadDataTC : GeneralPacket
    {
        public CtrDownloadDataTC() : base(128)
        {
        }

        public byte[] byDV { /* get { return getByteArray(0, 3); } */ set { SetByteArray(value, 0, 3); } }

        public byte byWDB { get { return GetByte(3); } set { SetByte(value, 3); } }

        public byte[] byIdentify { /* get { return getByteArray(4, 4); } */ set { SetByteArray(value, 4, 4); } }

        public byte byGruppoS { get { return GetByte(8); } set { SetByte(value, 8); } }

        public byte byGruppoC { get { return GetByte(9); } set { SetByte(value, 9); } }

        public ushort wSegmento { get { return GetUshort(10); } set { SetUshort(value, 10); } }

        public byte[] byCodice { /* get { return getByteArray(12, 116); } */ set { SetByteArray(value, 12, 116); } }

        public void SetByDVElementAtIndex(byte value, int indexInByDVArray)
        {
            SetByte(value, 0 + indexInByDVArray);
        }

        public byte GetByDVElementAtIndex(int indexInByDVArray)
        {
            return GetByte(0 + indexInByDVArray);
        }


        public void SetByIdentifyElementAtIndex(byte value, int indexInByIdentifyArray)
        {
            SetByte(value, 4 + indexInByIdentifyArray);
        }

        public byte GetByIdentifyElementAtIndex(int indexInByIdentifyArray)
        {
            return GetByte(4 + indexInByIdentifyArray);
        }


        public void SetByCodiceElementAtIndex(byte value, int indexInByCodiceArray)
        {
            SetByte(value, 12 + indexInByCodiceArray);
        }

        public void SetByCodiceArray(byte[] segmentArray)
        {
            //setByteArray(segmentArray, 12, 116);
            if (segmentArray.Length <= 116)
            {
                SetByteArray(segmentArray, 12, segmentArray.Length);
            }
            else
            {
                throw (new Exception("Impossibile copiare il segmento: dimensioni del segmento troppo grandi: " + segmentArray.Length + " e non 116"));
            }
        }
    }

    public class CtrDownloadDataTL : GeneralPacket
    {
        public CtrDownloadDataTL() : base(1012)
        {
        }

        public byte[] byDV { /* get { return getByteArray(0, 3); } */ set { SetByteArray(value, 0, 3); } }

        public byte byWDB { get { return GetByte(3); } set { SetByte(value, 3); } }

        public byte[] byIdentify { /* get { return getByteArray(4, 4); } */ set { SetByteArray(value, 4, 4); } }

        public byte byGruppoS { get { return GetByte(8); } set { SetByte(value, 8); } }

        public byte byGruppoC { get { return GetByte(9); } set { SetByte(value, 9); } }

        public ushort wSegmento { get { return GetUshort(10); } set { SetUshort(value, 10); } }

        public byte[] byCodice { /* get { return getByteArray(12, 1000); } */ set { SetByteArray(value, 12, 1000); } }

        public void SetByDVElementAtIndex(byte value, int indexInByDVArray)
        {
            SetByte(value, 0 + indexInByDVArray);
        }

        public void SetByIdentifyElementAtIndex(byte value, int indexInByIdentifyArray)
        {
            SetByte(value, 4 + indexInByIdentifyArray);
        }

        public void SetByCodiceElementAtIndex(byte value, int indexInByCodiceArray)
        {
            SetByte(value, 12 + indexInByCodiceArray);
        }

        public void SetByCodiceArray(byte[] segmentArray)
        {
            //setByteArray(segmentArray, 12, 1000);
            if (segmentArray.Length <= 1000)
            {
                SetByteArray(segmentArray, 12, segmentArray.Length);
            }
            else
            {
                throw (new Exception("Impossibile copiare il segmento: dimensioni del segmento troppo grandi: " + segmentArray.Length + " e non 1000"));
            }
        }
    }

    public class CtrAckDwldPkt : GeneralPacket
    {

        public CtrAckDwldPkt() : base(128)
        {
        }

        public CtrAckDwldPkt(byte[] byteArray) : base(128, byteArray)
        {
        }

        public byte ackCode { get { return GetByte(0); } set { SetByte(value, 0); } }
        public byte functCode { get { return GetByte(1); } set { SetByte(value, 1); } }

        public byte[] byIdentify { /* get { return getByteArray(2, 4); } */ set { SetByteArray(value, 2, 4); } }

        public byte byGruppoS { get { return GetByte(6); } set { SetByte(value, 6); } }
        public byte byGruppoR { get { return GetByte(7); } set { SetByte(value, 7); } }

        //public ushort wSegmento { get { return getUshort(8); } set { setUshort(value, 8); } }

        //public ushort wSegmento { get { return getUshort(8); } set { setUshort(value, 8); } }
        //public ushort[] wSegmenti { /* get{ return getUshortArray(8, 16); } */ set { setUshortArray(value, 8, 16); } }

        public byte[] data { /* get { return getByteArray(24, 104); } */ set { SetByteArray(value, 24, 104); } }

        public byte GetByIdentifyElementAtIndex(int indexInByIdentifyArray)
        {
            return GetByte(2 + indexInByIdentifyArray);
        }

        public ushort GetWSegmentiElementAtIndex(int indexInWSegmentiElement)
        {
            if (indexInWSegmentiElement >= 0 && indexInWSegmentiElement < 8)
            {
                return GetUshort(8 + 2 * indexInWSegmentiElement);
            }
            else
            {
                throw new IndexOutOfRangeException();
            }
        }
    }

    #endregion
}
