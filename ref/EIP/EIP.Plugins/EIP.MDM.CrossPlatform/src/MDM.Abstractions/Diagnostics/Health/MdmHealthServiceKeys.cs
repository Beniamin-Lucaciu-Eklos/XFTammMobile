using System.Collections.Generic;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics.Health
{
    public static class MdmHealthServiceKeys
    {
        public static readonly List<string> KnownServiceNames = new List<string>()
        {
            TelemanagementServiceName,
            MeasurementsServiceName,
            RetiEnergiaConnectorServiceName,
            MCDMConnectorServiceName,
            EnelTBConnectorServiceName,
            AtlanticaConnectorServiceName,
            ZeccaConnectorServiceName,
            IBMConnectorServiceName
        };

        public static readonly Dictionary<string, List<string>> ServiceTasks = new Dictionary<string, List<string>>()
        {
            { TelemanagementServiceName, new List<string>() {
                MdmHealthTaskExecutionKeys.WorkOrdersValidationTaskName,
                MdmHealthTaskExecutionKeys.ProcessStandaloneCommandsTaskName } },
            { MeasurementsServiceName, new List<string>() {
                MdmHealthTaskExecutionKeys.ReadingPrevalidationTaskName,
                MdmHealthTaskExecutionKeys.LoadProfilePrevalidationTaskName } },
            { RetiEnergiaConnectorServiceName, new List<string>() {
                MdmHealthTaskExecutionKeys.NotifyStandaloneCommandsOutcomeTaskName,
                MdmHealthTaskExecutionKeys.NotifyStandardWorkOrderOutcomeTaskName,
                MdmHealthTaskExecutionKeys.SendQuarterHourLoadProfileToMDMMTaskName } },
            { MCDMConnectorServiceName, new List<string>() {
                MdmHealthTaskExecutionKeys.SendQuarterHourLoadProfileToMCDMTaskName,
                MdmHealthTaskExecutionKeys.SendReadingsToMCDMTaskName } },
            { EnelTBConnectorServiceName, new List<string>() {
                MdmHealthTaskExecutionKeys.SendToJMSEnelTBTaskName,
                MdmHealthTaskExecutionKeys.ReceiveFromJMSEnelTBTaskName } },
            { AtlanticaConnectorServiceName, new List<string>() {
                MdmHealthTaskExecutionKeys.SendToJMSAtlanticaTaskName,
                MdmHealthTaskExecutionKeys.ReceiveFromJMSAtlanticaTaskName } },
            { ZeccaConnectorServiceName, new List<string>() {
                MdmHealthTaskExecutionKeys.SendToZeccaTaskName,
                MdmHealthTaskExecutionKeys.ReceiveFromZeccaTaskName } },
            { IBMConnectorServiceName, new List<string>() {
                MdmHealthTaskExecutionKeys.SendToIBMTaskName,
                MdmHealthTaskExecutionKeys.ReceiveFromIBMTaskName } }
        };

        public const string TelemanagementServiceName = "Telemanagement";
        public const string MeasurementsServiceName = "Measurements";
        public const string RetiEnergiaConnectorServiceName = "RetiEnergiaConnector";
        public const string MCDMConnectorServiceName = "MCDMConnector";
        public const string EnelTBConnectorServiceName = "EnelTBConnector";
        public const string AtlanticaConnectorServiceName = "AtlanticaConnector";
        public const string ZeccaConnectorServiceName = "ZeccaConnector";
        public const string IBMConnectorServiceName = "IBMConnector";
    }
}
