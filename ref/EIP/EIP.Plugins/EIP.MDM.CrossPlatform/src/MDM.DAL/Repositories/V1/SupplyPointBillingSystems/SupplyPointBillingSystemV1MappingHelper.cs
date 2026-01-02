using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointBillingSystems;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTPAR;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointBillingSystems
{
    public static class SupplyPointBillingSystemV1MappingHelper
    {
        public static SupplyPointBillingSystemV1 MapSupplyPointBillingSystemV1(UTEUTPAR uteUtpar, ITrnContext context)
        {
            SupplyPointBillingSystemV1 dto = new SupplyPointBillingSystemV1();

            UTPARKEY uteUtparKey = new UTPARKEY() { IDN = uteUtpar.IDN, KUT = uteUtpar.KUT, PAR = uteUtpar.PAR, DTIN = uteUtpar.DTIN };

            if (!uteUtparKey.IsValid())
                return dto;

            dto.Id = uteUtparKey.GetId(context.Encryptor);
            dto.BillingSystem = MapMdmBillingSystemKind(uteUtpar.VAS).Wrap(context);
            dto.ActivationDate = uteUtpar.DTIN;
            dto.ClosureDate = null;
            if (uteUtpar.DTEN != DateTime.MaxValue)
                dto.ClosureDate = uteUtpar.DTEN;

            dto.SupplyPoint = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(uteUtpar, context);

            return dto;
        }

        public static SupplyBillingSystemV1 MapSupplyBillingSystemV1(UTEEx uteEx, ITrnContext context)
        {
            SupplyBillingSystemV1 dto = new SupplyBillingSystemV1();

            UTPARKEY uteUtparKey = new UTPARKEY() { IDN = uteEx.IDN, KUT = uteEx.KUT, PAR = uteEx.PAR, DTIN = uteEx.UTPAR_DTIN };

            if (!uteUtparKey.IsValid())
                return dto;

            dto.Id = uteUtparKey.GetId(context.Encryptor);
            dto.BillingSystem = uteEx.VAS.Wrap(context);
            dto.ActivationDate = uteEx.UTPAR_DTIN;
            dto.ClosureDate = null;
            if (uteEx.UTPAR_DTEN != DateTime.MaxValue)
                dto.ClosureDate = uteEx.UTPAR_DTEN;

            return dto;
        }

        public static MdmBillingSystemKind MapMdmBillingSystemKind(string vas)
        {
            if (!vas.IsNullOrEmpty() && vas == MdmBillingSystemKind.PrePaid.GetDbValue())
                return MdmBillingSystemKind.PrePaid;

            return MdmBillingSystemKind.PostPaid;
        }

        public static UTPAR MapSupplyPointBillingSystemV1(SupplyPointBillingSystemV1 dto, string ups, DateTime upd, ITrnContext context)
        {
            UTPAR utpar = new UTPAR();

            MapWithBaseSupplyPointV1(utpar, dto, ups, upd, context);

            return utpar;
        }

        public static void MapWithBaseSupplyPointV1(UTPAR utpar, SupplyPointBillingSystemV1 dto, string ups, DateTime upd, ITrnContext context)
        {
            UTPARKEY keyUtsta = UTEKEY.FromId<UTPARKEY>(dto.Id, context.Encryptor);

            utpar.IDN = keyUtsta.IDN;
            utpar.KUT = keyUtsta.KUT;
            utpar.PAR = UTPARConstants.PrepaymentMode;
            utpar.VAS = dto.BillingSystem.GetDbValue();
            utpar.DTIN = !dto.ActivationDate.HasValue ? DateTime.MinValue : dto.ActivationDate.Value;
            utpar.DTEN = !dto.ClosureDate.HasValue ? DateTime.MaxValue : dto.ClosureDate.Value;
            utpar.UPS = ups;
            utpar.UPD = upd;
        }
    }
}