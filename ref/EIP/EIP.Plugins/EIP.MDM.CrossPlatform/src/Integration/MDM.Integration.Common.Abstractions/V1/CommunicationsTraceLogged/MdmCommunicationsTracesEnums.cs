using DBEnum;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged
{
    public enum MdmCommunicationsTraceExternalSystem
    {
        [DBValue("U")]
        Unknown,
        [DBValue("A")]
        AtlanticaHes,
        [DBValue("E")]
        EnelTwoBeatHes,
        [DBValue("T")]
        TerranovaHes,
        [DBValue("2")]
        TerranovaRetiAMM,
        [DBValue("Z")]
        ZeccaHes,
        //[DBValue("C")]
        //MCDM,
        //[DBValue("D")]
        //MDMM,
        [DBValue("I")]
        IBMHes,
        //[DBValue("R")]
        //Reti,       
        //[DBValue("W")]
        //MDMW,
    }

    public enum MdmCommunicationsTraceTechnology
    {
        [DBValue("Q")]
        Queue,
        [DBValue("S")] 
        WebService,        
        //[DBValue("A")]
        //WebApi,
    }

    public enum MdmCommunicationsTraceDirection
    {
        [DBValue("I")]
        Incoming,
        [DBValue("O")]
        Outcoming,
    }

    public enum MdmCommunicationsTraceCommunicationStatus
    {        
        [DBValue("K")]
        CommunicationAttemptFailed,
        [DBValue("O")]
        CommunicationOccurred,
    }

    public enum MdmCommunicationsTraceCommunicationTypeForQueueTechnology
    {
        [DBValue("P")]
        Publish,
        [DBValue("R")]
        Request,
        [DBValue("S")]
        Response,
    }

    public enum MdmCommunicationsTraceContentType
    {
        [DBValue("CDR")] 
        CommandRequest,
        [DBValue("CMG")] 
        Commissioning,
        [DBValue("CMO")] 
        CustomerManagementOrder,
        [DBValue("FRM")] 
        FirmwareAlignment,
        [DBValue("KEY")] 
        DeviceKey,
        [DBValue("LPR")] 
        LoadProfile,
        [DBValue("LVN")] 
        LowVoltageNetwork,
        [DBValue("MFD")] 
        MasterfilesDevice,
        [DBValue("MFS")] 
        MasterfilesSupplyPoint,
        [DBValue("MOP")] 
        MasterfilesOperator,
        [DBValue("MOU")] 
        MasterfilesOperationalUnit,
        [DBValue("MSD")] 
        MastefilesSupplyPointDevice,
        [DBValue("OTH")] 
        Other,
        [DBValue("PRT")] 
        HesProtocolsEnabled,
        [DBValue("REA")] 
        Reading,
        [DBValue("RRO")] 
        ReadingOrder,
        [DBValue("UNP")] 
        UnplannedWorkOrder,
        [DBValue("VIR")] 
        VoltageInterruption,
        [DBValue("VVR")] 
        VoltageVariation,
        [DBValue("EVE")]
        DeviceEvents,
        //[DBValue("COU")] 
        //CommandOutcome,
        //[DBValue("WOU")] 
        //WorkForceOrderOutcome,
    }
}
