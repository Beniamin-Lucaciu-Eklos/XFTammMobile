using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Plants;
using Terranova.EIP.Plugin.MDM.DAL.ORM.IMP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Plants
{
    public static class PlantV1MappingHelper
    {
        public static PlantV1 MapPlantV1(IMPEx impEx, ITrnContext context)
        {
            PlantV1 dto = new PlantV1();

            if (!impEx.IsValid())
                return dto;

            dto.Id = impEx.GetId(context.Encryptor);
            dto.Description = impEx.DIA;
            dto.ActivationDate = impEx.AMINIA;
            dto.ClosureDate = impEx.AMENIA;
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(impEx, context);

            return dto;
        }

        public static PlantV1 MapPlantV1(UTEEx uteEx, ITrnContext context)
        {
            PlantV1 dto = new PlantV1();

            if (uteEx.IDN.IsNullOrWhiteSpace() || uteEx.KIA.IsNullOrWhiteSpace() || uteEx.KPP.IsNullOrWhiteSpace() || !uteEx.AMIN.HasValue)
                return dto;

            dto.Id = new IMPKEY() { IDN = uteEx.IDN, KIA = uteEx.KIA }.GetId(context.Encryptor);
            dto.Description = uteEx.DIA;
            dto.ActivationDate = uteEx.AMIN;
            dto.ClosureDate = uteEx.AMEN.HasValue && uteEx.AMEN.Value == DateTime.MaxValue ? null : uteEx.AMEN;
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(uteEx, context);

            return dto;
        }
    }
}