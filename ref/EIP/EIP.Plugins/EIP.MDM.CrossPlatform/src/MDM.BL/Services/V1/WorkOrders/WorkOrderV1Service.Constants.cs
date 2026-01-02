using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private static readonly string[] AllowedErpCodes = new string[]
        {
            MdmErpCode.Tamm,
            MdmErpCode.TerranovaReadings,
            MdmErpCode.TerranovaWorkForce
        };

        private static readonly MdmReadingMeasureType[] DefaultReadingMeasureTypeForElectricStorageDataReadingSearch = new MdmReadingMeasureType[]
        {
            MdmReadingMeasureType.Tot_EnActive_Wit,
            MdmReadingMeasureType.Tot_IndReactiveEn_Wit,
            MdmReadingMeasureType.PeakPower_Active_Wit,
            MdmReadingMeasureType.Tot_EnActive_Exc,
            MdmReadingMeasureType.Tot_IndReactiveEn_Exc,
            MdmReadingMeasureType.PeakPower_Active_Exc
        };

        private static readonly string[] WfmByExternalHesModuleCodes = new string[]
        {
            MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem,
            MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem,
            MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem,
        };

        private static readonly string[] HesUnplannedWorkOrderModuleCodes = new string[]
        {
            MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem,
            MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem,
            MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem,
        };

        private static readonly string[] WfmByTammMobileModuleCodes = new string[]
        {
            MdmSwSettingConstants.ModuleCodeForEnelTwoBeat1GMeterRemoteManagementSystem,
            MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem,
        };

        private static readonly string[] AtlanticaWorkOrdersManagementModuleCodes = new string[]
        {
            MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem,
            MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem,
            MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem,
        };

        private static readonly string[] EnelTwoBeatWorkOrdersManagementModuleCodes = new string[]
        {
            MdmSwSettingConstants.ModuleCodeForEnelTwoBeat1GMeterRemoteManagementSystem,
            MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem,
        };

        private static readonly string[] ZeccaWorkOrdersManagementModuleCodes = new string[]
        {
            MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem,
            MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem,
            MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem,
        };

        private static readonly string[] IBMWorkOrdersManagementModuleCodes = new string[]
        {
            MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem,
            MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem,
            MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem,
        };

        private static readonly string[] RetryableCommandCodes = new string[]
        {
            MdmCommandCode.EndDeviceConfiguration
        };

        private const string UnableToRetrieveWarehouseMeterValidationErrorCode = "MSE01";
        private const string UnableToRetrieveUniquelyWarehouseMeterValidationErrorCode = "MSE02";
        private const string UnableToRetrieveSupplyPointValidationErrorCode = "UTE01";
        private const string UnableToRetrieveSupplyPointMeterInfoValidationErrorCode = "MMU01";
        private const string UnableToRetrieveSupplyPointFromSupplyPointMeterInfoValidationErrorCode = "MMU02";
        private const string UnableToRetrieveMeterFromSupplyPointMeterInfoValidationErrorCode = "MMU03";
        private const string UnableToRetrieveTheSameMeterSerialNumberAsTheRequestFromSupplyPointMeterInfoValidationErrorCode = "MMU04";

        private const uint DefaultCommandRetryIntervalMinutes = 30;
    }
}
