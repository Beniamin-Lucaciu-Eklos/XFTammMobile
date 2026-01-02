using DBEnum;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public enum MdmSupplyPointDataStorageKind
    {
        [DBValue("H")]
        History,
        [DBValue("C")]
        Changes
    }

    public enum MdmSupplyPointDataCategory
    {
        [DBValue("M")]
        MeasureConfiguration,
        [DBValue("T")]
        CommunicationInfo,
        [DBValue("X")]
        OtherInfo,
    }

    public enum MdmSupplyPointRawDataKind
    {
        Custom,
        TariffConfiguration,
        OutboundCallingSlotsConfiguration,
    }

    public enum SupplyPointTariffConfigurationPeriod
    {
        Current,
        Previous,
    }
}