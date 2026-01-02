using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public static class MdmConstants
    {
        public const string TAMMApplicationDBValue = "W";
        public const string Tol = "R";

        public const uint NumberOfTokenValidityDaysForMainWorkOrder = 40;
        public const uint NumberOfTokenValidityDaysForEmergencySubstitution = 2;
        public const uint NumberOfTokenValidityDaysForTammMobileWorkForceOrder = 365;

        public const string DefaulTrueDbValue = "X";
        public const string DefaulFalseDbValue = null;

        public const string DefaultOperatorDescriptionForScheduler = "MDM";
        public const string MdmOperatorDescription = "MDM";

        public const int DefaultMaxItemsForSearchSettingsScheduler = 1000;
        public const int DefaultMaxItemsPerIteration = 1000;
        public const int DefaultMaxBulkInsertItems = 1000;
        public const int DefaultMaxBulkUpdateItems = 1000;
        public const int DefaultMaxIterations = 1000;
        public const int DefaultVirtualServiceDelay = 60;
        public const bool DefaultVirtualServiceEnabling = true;

        public const int DefaultProcessingMarkerMinValue = 0;
        public const int DefaultProcessingMarkerMaxValue = 999;
        public const int DefaultProcessingMarkerCleanupHours = 2;

        public const int DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification = 1;

        public const string DefaultFlagForSentItem = "X";

        public const int TotalDaysForWorkForceOrderDueDateRecalculation = 7;

        public const int DefaultLoadProfileCutOffMinutesThresholdForExport = 2460; // 41 hours

        public const string DefaultRemoteReadingId = "###";

        public const uint DefaultNumberOfTammMobileTokenLicenseValidityDays = 31;

        public const uint DefaultNumberOfExpiredLicenseTolleranceDays = 0;

        public const int DefaultHoursThresholdForExpiredDataReadingRemoteWorkOrder = 6;

        public const int DefaultHoursThresholdForExpiredDataReadingWorkForceWorkOrder = 48;

        public const string DefaultProfileNameForNewCompany = "Tamm Default Profile";

        public const string DefaultDescriptionForNewOperator = "Tamm Default Operator";

        public const string AllHostsId = "ALL";
        public const string AllTasksName = "ALL";

        public const string EnelHesProtocolCodePrefix = "ENEL_";
        public const string EnelHesProtocolCode1GPrefix = "ENEL_1G";
        public const string EnelHesProtocolCode2GPrefix = "ENEL_2G";

        public static readonly DateTime DefaultActivationDateForWarehouseDevices = new DateTime(2099, 12, 31);

        public const int DefaultDaysThresholdForPendingDeviceCommunicationTest = 2;

        // Name configured in Redis configuration to be used by default
        public const string DefaultRedisDBName = "DefaultCacheDB";

        public const string MasterDataPermissionExtendedCode = "EANF";
        public const string AdminPermissionExtendedCode = "HADM";
        public const string TrnPermissionExtendedCode = "HTRN";
        public const string AccountPermissionExtendedCode = "EACT";
        public const string TrnPermissionCode = "TRN";

        public static string[] HiddenPermissionExtendedCodes = new string[] {
            AdminPermissionExtendedCode,
            TrnPermissionExtendedCode
        };

        public const TrnWebApiFileKind DefaultFileKindForImportTemplate = TrnWebApiFileKind.Excel;

        public const string SecurityKeysTemplateCode = "securitykeys";
        public const string AlarmsTemplateCode = "alarms";
        public const string AlarmsConfigurationTemplateCode = "alarmsconfiguration";
        public const string MassiveWorkForceDataReadingCode = "massiveworkforcedatareading";
        public const string MassiveWorkForceOrder = "massiveWorkForceOrder";


        public const string TemplateCode = "Template";
        public const string GuideCode = "Guide";

        public const int DefaultEnqueueForEnelTwoBeatGroupedRequestChunkSize = 500;
        public const int DefaultEnqueueForAtlanticaGroupedRequestChunkSize = 500;
        public const int DefaultEnqueueForZeccaGroupedRequestChunkSize = 500;
        public const int DefaultEnqueueForIBMGroupedRequestChunkSize = 500;

        public const string AppDictionaryMenu = "Menu";
        public const string AppDictionaryMunicipalities = "Municipalities";
        public const string AppDictionaryHesProtocols = "HesProtocols";

        public const int AtlanticaMasterfileCommandExpiringDays = 2;
        public const int ZeccaMasterfileCommandExpiringDays = 2;
        public const int IBMMasterfileCommandExpiringDays = 2;

        public const string DefaultDescriptionForUnknownUnplannedWorkOrderOperator = "Unknown";

        public const string DefaultErrorMessageForRejectedRequest = "General system error";

        public const string MetaMetricsMdmServiceName = "EIP_MDM_METAMETRICS";

        public const string MetricsMdmServiceName = "EIP_MDM_METRICS";
        public const string MetricsMdmServiceVersion1 = "1.0";
        public const string MetricsProtocolBuffer = "ProtocolBuffer";
        public const string MetricsProtocolGRPC = "gRPC";

        public const string TracesMdmServiceName = "EIP_MDM_TRACES";
        public const string TracesMdmServiceVersion1 = "1.0";

        public const string HealthMdmServiceName = "EIP_MDM_HEALTH";
        public const string HealthMdmServiceVersion1 = "1.0";
    }
}