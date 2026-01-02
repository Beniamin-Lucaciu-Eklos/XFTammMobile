using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointContracts;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTV;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointContracts
{
    public static class SupplyPointContractV1MappingHelper
    {
        public static SupplyPointContractV1 MapSupplyPointContractV1(UTCEx utcEx, ITrnContext context)
        {
            SupplyPointContractV1 dto = new SupplyPointContractV1();

            if (!utcEx.IsValid())
                return dto;

            dto.Id = utcEx.GetId(context.Encryptor);
            dto.Status = (utcEx.FSV ?? MdmSupplyContractStatusKind.Active).Wrap(context);
            dto.ActivationDate = utcEx.DCON;
            dto.ClosureDate = null;
            if (utcEx.DCOF != DateTime.MaxValue)
                dto.ClosureDate = utcEx.DCOF;

            dto.SupplyPoint = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(utcEx, context);

            return dto;
        }

        public static SupplyContractMainInfoV1 MapSupplyContractMainInfoV1(UTCEx utcEx, ITrnContext context)
        {
            SupplyContractMainInfoV1 dto = new SupplyContractMainInfoV1();

            if (!utcEx.IsValid())
                return dto;

            dto.Id = utcEx.GetId(context.Encryptor);

            return dto;
        }

        public static SupplyContractMainInfoV1 MapSupplyContractMainInfoV1(UTVEx utvEx, ITrnContext context)
        {
            SupplyContractMainInfoV1 dto = new SupplyContractMainInfoV1();

            if (utvEx.IDN.IsNullOrWhiteSpace() || utvEx.KUC.IsNullOrWhiteSpace())
                return dto;

            dto.Id = utvEx.GetId(context.Encryptor);

            return dto;
        }

        public static SupplyContractMainInfoV1 MapSupplyContractMainInfoV1(UTEEx uteEx, ITrnContext context)
        {
            SupplyContractMainInfoV1 dto = new SupplyContractMainInfoV1();

            if (uteEx.IDN.IsNullOrWhiteSpace() || uteEx.KUC.IsNullOrWhiteSpace())
                return dto;

            dto.Id = uteEx.GetId(context.Encryptor);

            return dto;
        }

        public static UTC MapSupplyPointContractV1(SupplyPointContractV1 dto, string ups, DateTime upd, ITrnContext context)
        {
            UTC utc = new UTC();

            MapWithBaseSupplyPointV1(utc, dto, ups, upd, context);

            return utc;
        }

        public static void MapWithBaseSupplyPointV1(UTC utc, SupplyPointContractV1 dto, string ups, DateTime upd, ITrnContext context)
        {
            UTCKEY keyUtc = UTEKEY.FromId<UTCKEY>(dto.Id, context.Encryptor);
            UTEKEY keyUte = UTEKEY.FromId<UTEKEY>(dto.SupplyPoint.Id, context.Encryptor);

            utc.IDN = keyUtc.IDN;
            utc.KUC = keyUtc.KUC;
            utc.KUT = keyUte.KUT;
            utc.AMIN = !dto.ActivationDate.HasValue ? DateTime.MinValue : dto.ActivationDate.Value;
            utc.DCON = !dto.ActivationDate.HasValue ? DateTime.MinValue : dto.ActivationDate.Value;
            utc.AMEN = !dto.ClosureDate.HasValue ? DateTime.MaxValue : dto.ClosureDate.Value;
            utc.DCOF = !dto.ClosureDate.HasValue ? DateTime.MaxValue : dto.ClosureDate.Value;

            if (dto.Status == MdmSupplyContractStatusKind.Active)
                utc.FSV = null;
            else
                utc.FSV = dto.Status;

            utc.UPC = ups;
            utc.DTC = upd;
        }
    }
}