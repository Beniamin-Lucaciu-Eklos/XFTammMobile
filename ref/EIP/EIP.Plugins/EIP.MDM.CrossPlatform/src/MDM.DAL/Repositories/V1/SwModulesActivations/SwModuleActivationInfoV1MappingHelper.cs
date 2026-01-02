using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMDL;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModules;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations
{
    public static class SwModuleActivationInfoV1MappingHelper
    {
        private const string Activated = "X";

        public static SwModuleActivationInfoV1 MapSwModuleActivationInfo(XMDLEX xmdlEx, ITrnContext context)
        {
            return new SwModuleActivationInfoV1()
            {
                Id = xmdlEx.GetId(context.Encryptor),
                SwModule = SwModuleV1MappingHelper.MapSwModuleV1(xmdlEx, context),
                Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(xmdlEx, context),
                IsActive = xmdlEx.VALPARAM
            };
        }

        public static CFGNEG MapSwModuleActivationInfo(SwModuleActivationInfoV1 dto, ITrnContext context)
        {
            XMDL xmdl = SwModuleV1MappingHelper.MapSwModuleV1(dto.SwModule, context);

            SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(dto.Company.Id, context.Encryptor);

            return new CFGNEG()
            {
                IDN = keySinfo.IDN,
                PARAM = xmdl.CMDL,
                VALPARAM = dto.IsActive.HasValue && dto.IsActive.Value ? Activated : string.Empty,
            };
        }
    }
}