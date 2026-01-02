using DBEnum;
using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    public enum MdmReadingSamplingKind
    {
        Instantaneous = 0,
        BillingPeriod = 1,
        Daily = 4
    }

    public enum MdmElectricReadingType
    {
        ImportedActive,
        ImportedReactive,
        ImportedReactiveCapacitive,
        ImportedReactiveInductive,
        ImportedMaxPower,
        ExportedActive,
        ExportedReactive,
        ExportedReactiveCapacitive,
        ExportedReactiveInductive,
        ExportedMaxPower
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmDataReadingFilterMode
    {
        First,
        Last,
        Equal,
        Billing,
        Current
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmDataReadingBillingPeriod
    {
        Last,
        Previous
    }

    /// <summary>
    /// Sign of an Electric reading
    /// </summary>
    public enum MdmElectricReadingSign
    {
        /// <summary>
        /// Withdraw
        /// </summary>
        Input,
        /// <summary>
        /// Exchanged
        /// </summary>
        Output
    }

    public enum MdmAutomaticMassiveWorkOrderCreationStrategy
    {       
        CreateUntilExpiration
    }
        
    public enum MdmReadingDestinationType
    {
        [DBValue("D")]
        MDMM,

        [DBValue("C")]
        MCDM,
    }

    public enum MdmReadingValidity
    {
        //null deve essere primo elemento perchè gli enum vengono inizializzati con il primo valore della lista, in questo caso abbiamo bisogno della 25a ora a null
        [DBValue("2")]
        Null = 0,

        [DBValue("0")]
        Ok = 1,

        [DBValue("3")]
        Invalid = 3,
    }

    public enum MdmReadingMeasureType
    {       

        /// <summary>
        /// Pressione istantanea (barA)
        /// </summary>
        [DBValue("PIS")]
        [DBTags("G")]
        InstantaneousPressure = 11,

        /// <summary>
        /// Temperatura istantanea Gas o Acqua (°K)
        /// </summary>
        [DBValue("TIS")]
        [DBTags("G")]
        InstantaneousTemperature = 12,        

        /// <summary>
        /// Totalizzatore Energia Attiva Prelievo (Wh)
        /// </summary>
        [DBValue("APT")]
        [DBTags("E")]
        Tot_EnActive_Wit = 13,

        /// <summary>
        /// Totalizzatore Energia Attiva Scambio (Wh)
        /// </summary>
        [DBValue("AST")]
        [DBTags("E")]
        Tot_EnActive_Exc = 14,

        /// <summary>
        /// Totalizzatore Energia Reattiva Induttiva Prelievo (varh)
        /// </summary>
        [DBValue("IPT")]
        [DBTags("E")]
        Tot_IndReactiveEn_Wit = 15,

        /// <summary>
        /// Totalizzatore Energia Reattiva Capacitiva Prelievo (varh)
        /// </summary>
        [DBValue("CPT")]
        [DBTags("E")]
        Tot_CapReactiveEn_Wit = 16,

        /// <summary>
        /// Totalizzatore Energia Reattiva Induttiva Scambio (varh)
        /// </summary>
        [DBValue("IST")]
        [DBTags("E")]
        Tot_IndReactiveEn_Exc = 17,

        /// <summary>
        /// Totalizzatore Energia Reattiva Capacitiva Scambio (varh)
        /// </summary>
        [DBValue("CST")]
        [DBTags("E")]
        Tot_CapReactiveEn_Exc = 18,

        /// <summary>
        /// Picco Potenza Attiva Prelievo (W)
        /// </summary>
        [DBValue("PPA")]
        [DBTags("E")]
        PeakPower_Active_Wit = 19,

        /// <summary>
        /// Picco Medio Potenza Attiva Prelievo (W)
        /// </summary>
        [DBValue("PQA")]
        [DBTags("E")]
        PeakPower_Average_Active_Wit = 20,

        /// <summary>
        /// Picco Potenza Attiva Immesso (W)
        /// </summary>
        [DBValue("PPQ")]
        [DBTags("E")]
        PeakPower_Active_Exc = 21,

        /// <summary>
        /// Picco Medio Potenza Attiva Immesso (W)
        /// </summary>
        [DBValue("PQQ")]
        [DBTags("E")]
        PeakPower_Average_Active_Exc = 22,

        /// <summary>
        /// Picco Potenza Reattiva Induttiva Prelievo (var)
        /// </summary>
        [DBValue("PIA")]
        [DBTags("E")]
        PeakPower_IndReactive_Wit = 23,

        /// <summary>
        /// Picco Potenza Reattiva Induttiva Immesso (var)
        /// </summary>
        [DBValue("PIQ")]
        [DBTags("E")]
        PeakPower_IndReactive_Exc = 24,

        /// <summary>
        /// Picco Potenza Reattiva Capacitiva Prelievo (var)
        /// </summary>
        [DBValue("PCA")]
        [DBTags("E")]
        PeakPower_CapReactive_Wit = 25,

        /// <summary>
        /// Picco Potenza Reattiva Capacitiva Immesso (var)
        /// </summary>
        [DBValue("PCQ")]
        [DBTags("E")]
        PeakPower_CapReactive_Exc = 26,

        /// <summary>
        /// Energia Attiva Prelievo (Wh) 
        /// NOTA: analizzando il sac questo valore veniva utilizzato solo nei JANZ, il cui significato sembrerebbe essere in realtà una potenza istantanea e non una energia. Per evitare errori orm per ora il valore lo manteniamo, eliminandolo tra i filtri di ricerca
        /// </summary>
        /// 
        [Obsolete("Use Tot_EnActive_Wit")]
        [DBValue("APE")]
        [DBTags("E")]
        ActiveEn_Wit = 27,

        /// <summary>
        /// Teleriscaldamento. Energia Prelievo (W)
        /// </summary>
        [DBValue("EPP")]
        [DBTags("T")]
        Energy_Wit = 28,

        /// <summary>
        /// Portata massima misurata (Mc/h)
        /// </summary>
        [DBValue("PMM")]
        [DBTags("G,H")]
        MaxFlow_Measured = 2,

        /// <summary>
        /// Portata minima misurata (Mc/h)
        /// </summary>
        [DBValue("PNM")]
        [DBTags("G,H")]
        MinFlow_Measured = 29,

        /// <summary>
        /// Portata massima convertita (SMc/h)
        /// </summary>
        [DBValue("PMC")]
        [DBTags("G")]
        MaxFlow_Corrected = 0,

        /// <summary>
        /// Portata minima convertita (SMc/h)
        /// </summary>
        [DBValue("PNC")]
        [DBTags("G")]
        MinFlow_Corrected = 1,

        /// <summary>
        /// Totalizzatore volumi misurati (Mc)
        /// </summary>
        [DBValue("VTM")]
        [DBTags("G,H")]
        Tot_Volume_Measured = 9,

        /// <summary>
        /// Totalizzatore volumi misurati in errore (Mc)
        /// </summary>
        [DBValue("VEM")]
        [DBTags("G,H")]
        Tot_VolumeInError_Measured = 10,

        /// <summary>
        /// Totalizzatore volumi misurati di backflow (Mc)
        /// </summary>
        [DBValue("VBM")]
        [DBTags("H")]
        Tot_VolumeBackflow_Measured = 30,

        /// <summary>
        /// Totalizzatore volumi convertiti (Smc)
        /// </summary>
        [DBValue("VTC")]
        [DBTags("G")]
        Tot_Volume_Corrected = 3,

        /// <summary>
        /// Totalizzatore volumi convertiti in errore (Smc)
        /// </summary>
        [DBValue("VEC")]
        [DBTags("G")]
        Tot_VolumeInError_Corrected = 31,


        /// <summary>
        /// Temperatura istantanea ambiente
        /// </summary>
        [DBValue("TIA")]
        [DBTags("H")]
        Environment_Temperature = 32,

        /// <summary>
        /// Portata misurata
        /// </summary>
        [DBValue("MFL")]
        [DBTags("H")]
        Flow_Measured = 33,

    }

    public enum MdmReadingType
    {
        [DBValue("C")]
        BillingPeriod = 0,

        [DBValue("I")]
        Instantaneous = 3,

        [DBValue("G")]
        Daily = 4
    }

    public enum MdmReadingOrigin
    {
        [DBValue("OUS")]
        Spontaneous = 0,

        [DBValue("SPA")]
        SupplyActivation = 1,

        [DBValue("SPD")]
        SupplyDisconnection = 2,

        [DBValue("SRA")]
        SupplyReduction = 3,

        [DBValue("ACT")]
        AccountTransfer = 4,

        [DBValue("PRO")]
        DeviceReprogramming = 5,

        [DBValue("INS")]
        Installation = 6,

        [DBValue("REM")]
        Removal = 7,

        [DBValue("DRE")]
        DataReading = 8,

        [DBValue("SAA")]
        SupplyActivationPostArrearage = 9,

        [DBValue("CDV")]
        ContractDataVariations = 10,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmDeviceDataReadingTotalizersKind
    {
        /// <summary>
        /// Instantaneous value (current period) 
        /// </summary>
        Instantaneous = 0,

        /// <summary>
        /// Last billing period 
        /// </summary>
        LastBillingPeriod = 1,

        /// <summary>
        /// Previous billing period 
        /// </summary>
        PreviousBillingPeriod = 2,
    }
}
