using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanyProfiles
{
    public static class CompanyProfileV1MappingHelper
    {
        public static CompanyProfileV1 MapCompanyProfileV1(SINFOCEx sinfocEx, List<SINFO> sinfoes, ITrnContext context)
        {
            CompanyProfileV1 item = new CompanyProfileV1(MapCompanyProfileReducedV1(sinfocEx, context));
            item.LinkedCompanies = MapCompaniesV1(sinfoes, context);
            return item;
        }

        public static CompanyProfileReducedV1 MapCompanyProfileReducedV1(SINFOCEx sinfocEx, ITrnContext context)
        {
            return new CompanyProfileReducedV1()
            {
                Id = sinfocEx.GetId(context.Encryptor),
                Description = sinfocEx.DHIE,
                Kind = sinfocEx.TYCO.Wrap(context),
                LinkedCompaniesSize = sinfocEx.NCOMP,
            };
        }

        public static SINFOC MapCompanyProfileV1(CompanyProfileReducedV1 holding, ITrnContext context)
        {
            SINFOCKEY keySinfoc = TrnModelKey.FromId<SINFOCKEY>(holding.Id, context.Encryptor);

            return new SINFOC()
            {
                IDH = keySinfoc.IDH,
                DHIE = holding.Description,
                TYCO = holding.Kind.IfNull(() => MdmCompanyProfileKind.Company)
            };
        }

        public static IEnumerable<CompanyV1> MapCompaniesV1(List<SINFO> sinfoes, ITrnContext context)
        {
            foreach (SINFO sinfo in sinfoes)
                yield return MapCompanyV1(sinfo, context);
        }

        // TODO(Gabriele): how to add reference to MapCompanyV1 method inside CompanyV1DbRepository? Currently, duplicated code...
        public static CompanyV1 MapCompanyV1(SINFO sinfo, ITrnContext context)
        {
            return new CompanyV1()
            {
                Id = sinfo.GetId(context.Encryptor),
                ExternalId = sinfo.IDNEX,
                Code = sinfo.DISCO,
                Description = sinfo.DNE1,
                EndOfGasDay = new TimeSpan((sinfo.OFG ?? 6), 0, 0),
                EndOfElectricDay = new TimeSpan((sinfo.OFE ?? 0), 0, 0),
                EndOfWaterDay = new TimeSpan((sinfo.OFH ?? 0), 0, 0),
                DaylightSavingTime = (sinfo.LHC ?? TrnDaylightSavingTime.Disabled).Wrap(context),
                TimeZone = (sinfo.TMZ ?? TrnTimeZone.UTC).Wrap(context),
                Language = (sinfo.LNG ?? TrnLanguage.EN).Wrap(context),
            };
        }
    }
}
