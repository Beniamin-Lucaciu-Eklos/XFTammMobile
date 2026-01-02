using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public static class TammMobileLogTags
    {
        private const string TammMobilePrefix = "TM";

        public static readonly string SecurityKeys = $"{TammMobilePrefix}K";

        public static readonly string License = $"{TammMobilePrefix}LIC";
    }

    [ExcludeFromCodeCoverage]
    public static class EnelLogTags
    {
        private const string EnelPrefix = "ENEL";

        public static readonly string TwoBeatDbConnection = $"{EnelPrefix}TBDB";

        public static readonly string WebService = $"{EnelPrefix}WS";

        public static readonly string TwoBeatQueueConnection = $"{EnelPrefix}TBQ";

        public static readonly string EnqueueCommand = $"{EnelPrefix}CMD";

        public static readonly string EndDeviceConfiguration = $"{EnelPrefix}EDC";
    }

    [ExcludeFromCodeCoverage]
    public static class AtlanticaLogTags
    {
        private const string AtlanticaPrefix = "ATLANTICA";

        public static readonly string AtlanticaDbConnection = $"{AtlanticaPrefix}DB";

        public static readonly string WebService = $"{AtlanticaPrefix}WS";

        public static readonly string AtlanticaQueueConnection = $"{AtlanticaPrefix}JMSQ";

        public static readonly string EnqueueCommand = $"{AtlanticaPrefix}CMD";

        public static readonly string XmlMessageEvent = $"{AtlanticaPrefix}XML";
    }

    [ExcludeFromCodeCoverage]
    public static class QueueLogTags
    {
        private const string QueuePrefix = "QUEUE";

        public static readonly string XmlMessageEvent = $"{QueuePrefix}XML";

        public static readonly string EnqueueCommand = $"{QueuePrefix}CMD";
    }

    [ExcludeFromCodeCoverage]
    public static class EipLogTags
    {
        private const string EipPrefix = "EIP";

        public static readonly string AuthModule = $"{EipPrefix}AUTH";
    }

    [ExcludeFromCodeCoverage]
    public static class TerranovaHesLogTags
    {
        private const string TerranovaHesPrefix = "THES";

        public static readonly string EnqueueCommand = $"{TerranovaHesPrefix}CMD";

        public static readonly string WebService = $"{TerranovaHesPrefix}WS";

        public static readonly string Masterfiles = $"{TerranovaHesPrefix}ANAG";
    }

    [ExcludeFromCodeCoverage]
    public static class Enel2BeatHesLogTags
    {
        private const string Enel2BeatHesPrefix = "E2BHES";

        public static readonly string WriteMeterRegisters = $"{Enel2BeatHesPrefix}WMR";
    }

    public static class TariffConfigurationLogTags
    {
        private const string TariffConfigurationPrefix = "TARIFF";

        public static readonly string Update = $"{TariffConfigurationPrefix}UPD";

        public static readonly string UpdateDeviceData = $"{Update}DEV";

        public static readonly string UpdateSupplyPointData = $"{Update}SUP";
    }

    public static class WorkOrderLogTags
    {
        private const string WorkOrderPrefix = "WO";

        public static readonly string Cancellation = $"{WorkOrderPrefix}CANC";
    }

    [ExcludeFromCodeCoverage]
    public static class VirtualServiceLogTags
    {
        private const string VirtualServicePrefix = "VS";

        public static readonly string DeviceDiagnostic = $"{VirtualServicePrefix}DEVICEDIAGNOSTIC";
        public static readonly string CdmIntegration = $"{VirtualServicePrefix}CDMINTEGRATION";
        public static readonly string SwMassiveOperation = $"{VirtualServicePrefix}SWMASSIVEOPERATION";
        public static readonly string MasterfilesManagement = $"{VirtualServicePrefix}MASTERFILES";
        public static readonly string TerranovaHesIntegration = $"{VirtualServicePrefix}​​TRNHESINTEGRATION";
        public static readonly string TerranovaRetiAMM = $"{VirtualServicePrefix}​​TRNRETIAMMINTEGRATION";
        public static readonly string CoreOperations = $"{VirtualServicePrefix}COREOPERATIONS";
        public static readonly string Measurements = $"{VirtualServicePrefix}MEASUREMENTS";
        public static readonly string HealthCollector = $"{VirtualServicePrefix}HEALTH";
        public static readonly string EnelTwoBeatRequestSender = $"{VirtualServicePrefix}ENELTBSENDER";
        public static readonly string EnelTwoBeatWSRequestSender = $"{VirtualServicePrefix}ENELTBWSSENDER";
        public static readonly string TammMobile = $"{VirtualServicePrefix}TAMMMOBILE";
        public static readonly string RetiEnergia = $"{VirtualServicePrefix}RETIENERGIA";
        public static readonly string Telemanagement = $"{VirtualServicePrefix}TELEMANAGEMENT";
        public static readonly string AtlanticaRequestSender = $"{VirtualServicePrefix}ATLANTICASENDER";
        public static readonly string Alarms = $"{VirtualServicePrefix}ALARMS";
    }

    [ExcludeFromCodeCoverage]
    public static class MetricsLogTags
    {
        public const string Prefix = "METRICS";

        public static readonly string LoadSettings = $"{Prefix}CFGLOAD";
        public static readonly string ReloadSettings = $"{Prefix}CFGRELOAD";
        public static readonly string SaveSettings = $"{Prefix}CFGSAVE";
        public static readonly string Increment = $"{Prefix}INC";
    }

    [ExcludeFromCodeCoverage]
    public static class TracesLogTags
    {
        public const string Prefix = "TRACES";

        public static readonly string LoadSettings = $"{Prefix}CFGLOAD";
        public static readonly string ReloadSettings = $"{Prefix}CFGRELOAD";
        public static readonly string SaveSettings = $"{Prefix}CFGSAVE";
    }

    [ExcludeFromCodeCoverage]
    public static class HealthLogTags
    {
        public const string Prefix = "HEALTH";

        public static readonly string LoadSettings = $"{Prefix}CFGLOAD";
        public static readonly string ReloadSettings = $"{Prefix}CFGRELOAD";
        public static readonly string Retrieve = $"{Prefix}RETRIEVE";
    }
}