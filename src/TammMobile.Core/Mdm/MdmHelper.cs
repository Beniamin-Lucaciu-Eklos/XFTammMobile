using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.Mdm;

public static class MdmHelper
{
    public static readonly List<string> TammMobileModuleCodes = new List<string>
    {
        MdmSwSettingConstants.TammMobileModuleCodeForTerranovaDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForCtrFromG6ToG40Device,
        MdmSwSettingConstants.TammMobileModuleCodeForCtrFromG40Device,
        MdmSwSettingConstants.TammMobileModuleCodeForDlmsFromG6ToG40Device,
        MdmSwSettingConstants.TammMobileModuleCodeForDlmsFromG40Device,
        MdmSwSettingConstants.TammMobileModuleCodeForDigicomGatewayDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForGatewayDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForTiesseGatewayDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForMenowattGatewayDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForPM1Device,
        MdmSwSettingConstants.TammMobileModuleCodeForPP4Device,
        MdmSwSettingConstants.TammMobileModuleCodeForUploadingGasDeviceData,
        MdmSwSettingConstants.TammMobileModuleCodeForDlmsEEBTMonoPhaseNBIoTDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForDlmsEEBTThreePhaseNBIoTDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForDomEEDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForIndEEDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForFromG6ToG40FiorentiniDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForFromG40FiorentiniDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForDroneKompactFiorentiniDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForMiniDLFiorentiniDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForFiorentiniNBIoTDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForNBIoTDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForFiorentiniSsmIcon250LteDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForToG6FiorentiniPM1Device ,
        MdmSwSettingConstants.TammMobileModuleCodeForToG6FiorentiniPP4Device,
        MdmSwSettingConstants.TammMobileModuleCodeForHpMeterDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForEnglishLanguage,
        MdmSwSettingConstants.TammMobileModuleCodeForWindowsPlatform,
        MdmSwSettingConstants.TammMobileModuleCodeForAndroidPlatform,
        MdmSwSettingConstants.TammMobileModuleCodeForUniversalWindowsPlatform,
        MdmSwSettingConstants.TammMobileModuleCodeForAllFeatures,
        MdmSwSettingConstants.TammMobileModuleCodeForTecnosystemPitagoraDevice ,
        MdmSwSettingConstants.TammMobileModuleCodeForAppToAppIntegration ,
        MdmSwSettingConstants.TammMobileModuleCodeForSmprIntegration,
        MdmSwSettingConstants.TammMobileModuleCodeForIecEEMediumAndHighVoltageGmeDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForIecModeEAndDlmsEEMediumAndHighVoltageGmeDevice,
        MdmSwSettingConstants.TammMobileModuleCodeForUploadingH2ODeviceData,
        MdmSwSettingConstants.TammMobileModuleCodeForUploadingGmeDeviceData,
        MdmSwSettingConstants.TammMobileModuleCodeForUploadingEnelDeviceData,
        MdmSwSettingConstants.TammMobileModuleCodeForOperatorProfilesAdvancedManagement,
        MdmSwSettingConstants.TammMobileModuleCodeForNFCCommunicationManagement,
        MdmSwSettingConstants.TammMobileModuleCodeForOEMNFCCommunicationManagement,
        MdmSwSettingConstants.TammMobileModuleCodeForWaterSmartMetersConfiguratorOEM,
        MdmSwSettingConstants.TammMobileModuleCodeForWaterSmartMetersConfigurator,
        MdmSwSettingConstants.TammMobileModuleCodeForRemoteReadingManagementForWalkByDriveByWMBusOMSWaterMeter,
        MdmSwSettingConstants.TammMobileModuleCodeForRemoteReadingOfWMBusOMSWaterMeterInWalkByDriveByOEM,
        MdmSwSettingConstants.TammMobileModuleCodeForAcquiringReadings269_2022,
    };
}
