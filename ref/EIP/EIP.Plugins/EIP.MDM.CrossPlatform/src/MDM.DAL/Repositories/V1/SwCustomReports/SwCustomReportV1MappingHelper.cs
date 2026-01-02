using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwCustomReports;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_RPTC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwCustomReports
{
    public static class SwCustomReportV1MappingHelper
    {
        public static SwCustomReportV1 MapSwCustomReportV1(M_RPTCEx rptcEx, ITrnContext context)
        {
            CompanyMainInfoV1 company = new CompanyMainInfoV1()
            {
                Id = new SINFOKEY { IDN = rptcEx.IDN }.GetId(context.Encryptor),
                Description = rptcEx.DNE1,
            };

            return new SwCustomReportV1()
            {
                Id = rptcEx.GetId(context.Encryptor),
                Description = rptcEx.DRPTC,
                Company = company,
                SupportedFilters = new TrnEnumCollection<MdmCustomReportFilter>(context, rptcEx.SupportedFilters.ToArray())
            };
        }
    }
}