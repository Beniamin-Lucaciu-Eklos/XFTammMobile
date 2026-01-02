using DBEnum;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmSecurityKeyKind
    {
        Management,
        Password,
        Token,
        Installer,
        Network,
        Guarantor,
        Broadcast,
        K1,
        K2,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmServiceKind
    {
        [DBValue("")]
        Undefined = -1,

        [DBValue("E")]
        Electric = 0,

        [DBValue("G")]
        Gas = 1,

        [DBValue("L")]
        Gpl = 2,

        [DBValue("H")]
        Water = 3,

        [DBValue("P")]
        Cathodic = 4,

        [DBValue("T")]
        DistrictHeating = 5,

        [DBValue("F")]
        Drainage = 6,

        [DBValue("R")]
        Noise = 7,

        [DBValue("M")]
        FineParticles = 8,

        [DBValue("U")]
        Radiation = 9,

        [DBValue("V")]
        AirQuality = 10,

        [DBValue("Z")]
        MHz_169 = 11,

        [DBValue("Y")]
        Power_Line = 12,

        [DBValue("X")]
        PointToPoint = 13,

        [DBValue("A")]
        All = 14
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmCompanyProfileKind
    {
        [DBValue("O")]
        Owner,
        [DBValue("H")]
        Holding,
        [DBValue("C")]
        Company,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmSwProfileKind
    {
        [DBValue("A")]
        Administrator,

        [DBValue("O")]
        Operator,

        //[DBValue("U")]
        //FinalUser,
        //[DBValue("V")]
        //Seller,
    }

    public enum MdmCommunicationModeForElectricService
    {
        [DBTags("E")]
        [DBValue("1")]
        GPRS,
        [DBTags("E")]
        [DBValue("2")]
        GSM,
        [DBTags("E")]
        [DBValue("3")]
        GPRSAsPrimaryAndGSMAsBackup,
        [DBTags("E")]
        [DBValue("4")]
        AccessServer,
    }

    public enum MdmOutboundCallCommunicationMode
    {
        GPRS,
        GSM,
        AccessServer
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmNetworkConnectionKind
    {
        [DBTags("E")]
        [DBValue("1")]
        ThreePhase230VWithNeutralNetwork = 1,
        [DBTags("E")]
        [DBValue("2")]
        ThreePhase127VWithoutNeutralNetworkRPhaseBridged = 2,
        [DBTags("E")]
        [DBValue("3")]
        ThreePhase127VWithoutNeutralNetworkSPhaseBridged = 3,
        [DBTags("E")]
        [DBValue("4")]
        ThreePhase127VWithNeutralNetwork = 4,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmNetworkVoltageKind
    {
        [DBTags("E")]
        ThreePhase230VWithNeutralNetwork = 1,
        [DBTags("E")]
        ThreePhase127VWithNeutralNetwork = 2,        
        [DBTags("E")]
        ThreePhase127VWithoutNeutralNetwork = 3,
    }

    public enum MdmPhysicalDeliveryPointsCategory
    {
        [DBTags("E")]
        ElectricVirtualOutput,
        [DBTags("E")]
        ElectricExchange,
        [DBTags("E")]
        ElectricOutput,
        [DBTags("E")]
        ElectricInputInterconnection,
        [DBTags("E")]
        ElectricCabinMeasure,
        [DBTags("E")]
        ElectricOutputInterconnection,
        [DBTags("E")]
        ElectricCabinMeasureInput,
        [DBTags("E")]
        ElectricProduction,
        [DBTags("E")]
        ElectricChargingStation,
        [DBTags("E")]
        ElectricSDAAbsorption,
        [DBTags("E")]
        ElectricSDARelease,

        [DBTags("H")]
        WaterOutput,
        [DBTags("H")]
        WaterInput,
        [DBTags("H")]
        WaterIndustrialExhaust,
        [DBTags("H")]
        WaterCondominium,
        [DBTags("H")]
        WaterDivisional,
        [DBTags("H")]
        WaterMeteoricWater,
        [DBTags("H")]
        WaterSewerDrain,
        [DBTags("H")]
        WaterProcess,

        [DBTags("G")]
        GasInput,
        [DBTags("G")]
        GasOutputInterconnection,
        [DBTags("G")]
        GasOutput,
        [DBTags("G")]
        GasCabinVirtual,
        [DBTags("G")]
        GasTransportationUser,
        [DBTags("G")]
        GasCabinMeasure,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmExternalSizeClassKind
    {

        [DBTags("G")]
        G1dot6,
        [DBTags("G")]
        G2dot5,
        [DBTags("G")]
        G4,
        [DBTags("G")]
        G5,
        [DBTags("G")]
        G6,
        [DBTags("G")]
        G10,
        [DBTags("G")]
        G16,
        [DBTags("G")]
        G22,
        [DBTags("G")]
        G25,
        [DBTags("G")]
        G40,
        [DBTags("G")]
        G65,
        [DBTags("G")]
        G80,
        [DBTags("G")]
        G100,
        [DBTags("G")]
        G150,
        [DBTags("G")]
        G160,
        [DBTags("G")]
        G200,
        [DBTags("G")]
        G250,
        [DBTags("G")]
        G400,
        [DBTags("G")]
        G650,
        [DBTags("G")]
        G700,
        [DBTags("G")]
        G1000,
        [DBTags("G")]
        G1600,
        [DBTags("G")]
        G2500,
        [DBTags("E")]
        Gme,
        [DBTags("E")]
        SinglePhase,
        [DBTags("E")]
        ThreePhase,
        [DBTags("E")]
        ThreePhaseSemiDirect
    }

}