using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands
{
    public partial class CommandV1Service
    {
        private static readonly string[] AtlanticaStandAloneCommandsManagementModuleCodes = new string[]
        {
            MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem,
            MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem,
            MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem,
            MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem,
        };

        private static readonly string[] EnelTwoBeatStandAloneCommandsManagementModuleCodes = new string[]
        {
            MdmSwSettingConstants.ModuleCodeForEnelTwoBeatLVNRemoteManagementSystem,
            MdmSwSettingConstants.ModuleCodeForEnelTwoBeatTechnicalDataInterfaceRemoteManagementSystem,
            MdmSwSettingConstants.ModuleCodeForEnelTwoBeat1GMeterRemoteManagementSystem,
            MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem,
        };

        private static readonly string[] ZeccaStandAloneCommandsManagementModuleCodes = new string[]
        {
             MdmSwSettingConstants.ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem,
             MdmSwSettingConstants.ModuleCodeForZeccaLVNRemoteManagementSystem,
             MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem,
             MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem,
        };

        private static readonly string[] IBMStandAloneCommandsManagementModuleCodes = new string[]
        {
             MdmSwSettingConstants.ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem,
             MdmSwSettingConstants.ModuleCodeForIBMLVNRemoteManagementSystem,
             MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem,
             MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem,
        };
    }
}
