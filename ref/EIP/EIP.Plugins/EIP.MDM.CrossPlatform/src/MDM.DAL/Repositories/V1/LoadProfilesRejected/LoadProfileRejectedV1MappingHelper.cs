using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles.Rejected
{
    public static class LoadProfileRejectedV1MappingHelper
    {
        public static LoadProfileRejectedV1 MapLoadProfileRejectedV1(UTELoadProfileRejected uteLPRejected, ITrnContext context)
        {
            LoadProfileRejectedV1 dto = new LoadProfileRejectedV1();

            var uteLPKey = new UTELoadProfileKey()
            {
                IDN = uteLPRejected.IDN,
                KUT = uteLPRejected.KUT,
                DTQ = uteLPRejected.CAL_DTG,
                TYPQ = uteLPRejected.M_ILPQR_TYPQ.ToString(),
            };

            dto.Id = uteLPKey.GetId(context.Encryptor);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(uteLPRejected, context);
            dto.Service = uteLPRejected.KS.Wrap(context);
            dto.SupplyPointCode = uteLPRejected.CODUTE;
            dto.Granularity = MdmLoadProfileGranularity.QuarterHourly.Wrap(context);
            dto.PhysicalQuantityCode = QuarterHourLoadProfileV1MappingHelper.MapLoadProfileMeasureTypeCode(uteLPRejected.M_ILPQR_TYPQ);
            dto.PhysicalQuantityDescription = QuarterHourLoadProfileV1MappingHelper.MapLoadProfileMeasureTypeDescription(uteLPRejected.M_ILPQR_TYPQ, context);
            dto.Timestamp = uteLPRejected.CAL_DTG;
            dto.SizeClass = SupplyPointMeterV1MappingHelper.MapMdmExternalSizeClassKind(uteLPRejected.SIZE_CLASS).Wrap();
            dto.SupplyPointCustomer = uteLPRejected.DUT;
            dto.DeviceSerialNumber = uteLPRejected.MSE_CODMSE;
            dto.UnitOfMeasurement = QuarterHourLoadProfileV1MappingHelper.MapMdmUnitOfMeasurement(uteLPRejected.M_ILPQR_TYPQ).Wrap(context);
            dto.Source = uteLPRejected.M_ILPQR_RSRC.Wrap(context);
            dto.LatestTimestamp = uteLPRejected.M_ILPQR_DTE;
            dto.Status = uteLPRejected.MSE_FMS.Wrap(context);
            dto.Total = uteLPRejected.M_ILPQR_AVOL;
            
            return dto;
        }
    }
}
