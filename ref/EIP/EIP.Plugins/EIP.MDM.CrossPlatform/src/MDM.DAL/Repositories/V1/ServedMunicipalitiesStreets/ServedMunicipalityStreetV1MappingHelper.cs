using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalitiesStreets;
using Terranova.EIP.Plugin.MDM.DAL.ORM.STE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ServedMunicipalities;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ServedMunicipalitiesStreets
{
    public static class ServedMunicipalityStreetV1MappingHelper
    {
        public static ServedMunicipalityStreetV1 MapServedMunicipalityStreetV1(STEEx steEx, ITrnContext context)
        {
            ServedMunicipalityStreetV1 dto = new ServedMunicipalityStreetV1();

            if (!steEx.IsValid())
                return dto;

            dto.Id = steEx.GetId(context.Encryptor);
            dto.Street = steEx.DST;
            dto.Block = steEx.LOC;
            dto.ServedMunicipality = ServedMunicipalityV1MappingHelper.MapServedMunicipalityMainInfoV1(steEx, context);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(steEx, context);

            return dto;
        }

        public static ServedMunicipalityStreetV1 MapServedMunicipalityStreetV1(UTEEx uteEx, ITrnContext context)
        {
            ServedMunicipalityStreetV1 dto = new ServedMunicipalityStreetV1();

            if (uteEx.IDN.IsNullOrWhiteSpace() || uteEx.KST.IsNullOrWhiteSpace())
                return dto;

            dto.Id = new STEKEY() { IDN = uteEx.IDN, KST = uteEx.KST }.GetId(context.Encryptor);
            dto.Street = uteEx.DST;
            dto.Block = uteEx.LOC;
            dto.ServedMunicipality = ServedMunicipalityV1MappingHelper.MapServedMunicipalityMainInfoV1(uteEx, context);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(uteEx, context);

            return dto;
        }
    }
}