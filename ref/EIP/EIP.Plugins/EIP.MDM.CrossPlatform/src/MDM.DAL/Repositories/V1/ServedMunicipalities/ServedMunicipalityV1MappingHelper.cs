using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.STE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ServedMunicipalities
{
    public static class ServedMunicipalityV1MappingHelper
    {
        public static ServedMunicipalityV1 MapServedMunicipalityV1(CSEEx cseEx, ITrnContext context)
        {
            ServedMunicipalityV1 dto = new ServedMunicipalityV1();

            if (!cseEx.IsValid())
                return dto;

            dto.Id = cseEx.GetId(context.Encryptor);
            dto.State = cseEx.DREG;
            dto.Province = cseEx.DPRO;
            dto.City = cseEx.DCOM;
            dto.PostalCode = cseEx.ZIP;

            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(cseEx, context);

            return dto;
        }

        public static ServedMunicipalityV1 MapServedMunicipalityV1(UTEEx uteEx, ITrnContext context)
        {
            ServedMunicipalityV1 dto = new ServedMunicipalityV1();

            if (uteEx.IDN.IsNullOrWhiteSpace() || uteEx.KCOM.IsNullOrWhiteSpace())
                return dto;

            dto.Id = new CSEKEY() { IDN = uteEx.IDN, KCOM = uteEx.KCOM }.GetId(context.Encryptor);
            dto.State = uteEx.DREG;
            dto.Province = uteEx.DPRO;
            dto.City = uteEx.DCOM;
            dto.PostalCode = uteEx.ZIP;

            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(uteEx, context);

            return dto;
        }

        public static ServedMunicipalityMainInfoV1 MapServedMunicipalityMainInfoV1(STEEx steEx, ITrnContext context)
        {
            return new ServedMunicipalityMainInfoV1()
            {
                Id = new CSEKEY { IDN = steEx.IDN, KCOM = steEx.KCOM }.GetId(context.Encryptor),
            };
        }

        public static ServedMunicipalityMainInfoV1 MapServedMunicipalityMainInfoV1(UTEEx uteEx, ITrnContext context)
        {
            ServedMunicipalityMainInfoV1 dto = new ServedMunicipalityMainInfoV1();

            if (uteEx.IDN.IsNullOrWhiteSpace() || uteEx.KCOM.IsNullOrWhiteSpace())
                return dto;

            dto.Id = new CSEKEY() { IDN = uteEx.IDN, KCOM = uteEx.KCOM }.GetId(context.Encryptor);

            return dto;
        }
    }
}