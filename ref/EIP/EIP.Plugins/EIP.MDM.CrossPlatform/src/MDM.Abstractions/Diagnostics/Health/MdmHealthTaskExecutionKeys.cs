using System.Collections.Generic;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics.Health
{
    public static class MdmHealthTaskExecutionKeys
    {
        public static readonly List<string> KnownTaskNames = new List<string>()
        {
            WorkOrdersValidationTaskName,
            ProcessStandaloneCommandsTaskName,
            ReadingPrevalidationTaskName,
            LoadProfilePrevalidationTaskName,
            NotifyStandaloneCommandsOutcomeTaskName,
            NotifyStandardWorkOrderOutcomeTaskName,
            SendQuarterHourLoadProfileToMDMMTaskName,
            SendQuarterHourLoadProfileToMCDMTaskName,
            SendReadingsToMCDMTaskName,
            SendToJMSEnelTBTaskName,
            ReceiveFromJMSEnelTBTaskName,
            SendToJMSAtlanticaTaskName,
            ReceiveFromJMSAtlanticaTaskName,
            SendToZeccaTaskName,
            ReceiveFromZeccaTaskName,
            SendToIBMTaskName,
            ReceiveFromIBMTaskName
        };

        // Telemanagement
        public const string WorkOrdersValidationTaskName = "WorkOrdersValidation";
        public const string ProcessStandaloneCommandsTaskName = "ProcessStandaloneCommands";

        // Measurements
        public const string ReadingPrevalidationTaskName = "ReadingPrevalidation";
        public const string LoadProfilePrevalidationTaskName = "LoadProfilePrevalidation";

        // RetiEnergia
        public const string NotifyStandaloneCommandsOutcomeTaskName = "NotifyStandaloneCommandsOutcome";
        public const string NotifyStandardWorkOrderOutcomeTaskName = "NotifyStandardWorkOrderOutcome";
        public const string SendQuarterHourLoadProfileToMDMMTaskName = "SendQuarterHourLoadProfileToMDMM";

        // MCDM
        public const string SendQuarterHourLoadProfileToMCDMTaskName = "SendQuarterHourLoadProfileToMCDM";
        public const string SendReadingsToMCDMTaskName = "SendReadingsToMCDM";

        // EnelTB
        public const string SendToJMSEnelTBTaskName = "SendToJMSEnelTB";
        public const string ReceiveFromJMSEnelTBTaskName = "ReceiveFromJMSEnelTB";

        // Atlantica
        public const string SendToJMSAtlanticaTaskName = "SendToJMSAtlantica";
        public const string ReceiveFromJMSAtlanticaTaskName = "ReceiveFromJMSAtlantica";

        // Zecca
        public const string SendToZeccaTaskName = "SendToZecca";
        public const string ReceiveFromZeccaTaskName = "ReceiveFromZecca";

        // IBM
        public const string SendToIBMTaskName = "SendToIBM";
        public const string ReceiveFromIBMTaskName = "ReceiveFromIBM";
    }
}
