using DBEnum;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    public enum MdmLoadProfileValidityRawData
    {
        [DBValue("2")]
        Null,

        [DBValue("0")]
        Ok,

        [DBValue("1")]
        OutOfRange,

        [DBValue("3")]
        Invalid,

        [DBValue("4")]
        OutageOfLessThan1Minute,

        [DBValue("5")]
        OutageLongerThan1Minute,
    }

    public enum MdmQuarterHourLoadProfileMeasureType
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

    public enum MdmHourlyLoadProfilePhysicalQuantity
    {
        [DBValue("PSR")]
        Pressure,

        [DBValue("MFL")]
        MeasuredFlow,

        [DBValue("CFL")]
        CompensatedFlow,

        [DBValue("TPT")]
        Temperature,

        [DBValue("MVT")]
        MeasuredVolumeTotalizer,

        [DBValue("CVT")]
        CompensatedVolumeTotalizer
    }
}
