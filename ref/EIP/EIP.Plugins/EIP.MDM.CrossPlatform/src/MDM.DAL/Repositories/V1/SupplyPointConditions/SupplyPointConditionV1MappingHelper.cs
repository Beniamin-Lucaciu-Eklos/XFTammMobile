using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTV;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointConditions
{
    public static class SupplyPointConditionV1MappingHelper
    {
        //public static SupplyPointConditionV1 MapSupplyPointConditionV1(UTVEx utvEx, ITrnContext context)
        //{
        //    SupplyPointConditionV1 dto = new SupplyPointConditionV1();

        //    if (!utvEx.IsValid())
        //        return dto;

        //    dto.Id = utvEx.GetId(context.Encryptor);
        //    dto.ActivationDate = utvEx.DVON;
        //    dto.ClosureDate = utvEx.DVOF;
        //    dto.PhysicalQuantityRange = utvEx.TENS_PRES.Wrap(utvEx.KS.GetDbValue(), context);

        //    dto.SupplyPoint = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(utvEx, context);
        //    dto.SupplyContract = SupplyPointContractV1MappingHelper.MapSupplyContractMainInfoV1(utvEx, context);

        //    return dto;
        //}

        //public static SupplyPointConditionV1 MapSupplyPointConditionV1(UTEEx uteEx, ITrnContext context)
        //{
        //    SupplyPointConditionV1 dto = new SupplyPointConditionV1();

        //    if (!uteEx.IsValid())
        //        return dto;

        //    dto.Id = new UTVKEY() { IDN = uteEx.IDN, KUV = uteEx.KUV }.GetId(context.Encryptor);
        //    dto.ActivationDate = uteEx.DCON.HasValue? uteEx.DCON.Value: (uteEx.DTON.HasValue? uteEx.DTON.Value : DateTime.MinValue);
        //    dto.ClosureDate = uteEx.DCOF.HasValue? uteEx.DCOF.Value: (uteEx.DTOF.HasValue ? uteEx.DTOF.Value : DateTime.MaxValue);
        //    dto.PhysicalQuantityRange = uteEx.TENS_PRES.Wrap(uteEx.KS.GetDbValue(), context);

        //    dto.SupplyPoint = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(uteEx, context);
        //    dto.SupplyContract = SupplyPointContractV1MappingHelper.MapSupplyContractMainInfoV1(uteEx, context);

        //    return dto;
        //}

        public static SupplyConditionV1 MapSupplyConditionV1(UTEEx uteEx, ITrnContext context)
        {
            SupplyConditionV1 dto = new SupplyConditionV1();

            if (uteEx.KS == MdmServiceKind.Electric)
            {
                if (uteEx.IDN.IsNullOrWhiteSpace() || uteEx.KUV.IsNullOrWhiteSpace())
                    return dto;

                dto.Id = new UTVKEY() { IDN = uteEx.IDN, KUV = uteEx.KUV }.GetId(context.Encryptor);
                dto.ActivationDate = uteEx.DVON.Value;
                dto.ClosureDate = uteEx.DVOF.HasValue && uteEx.DVOF.Value == DateTime.MaxValue ? null : uteEx.DVOF;
                dto.PhysicalQuantityRange = uteEx.TENS_PRES.Wrap(uteEx.KS.GetDbValue(), context);
            }
            else
            {
                if (!uteEx.IsValid())
                    return dto;

                dto.Id = new UTEKEY() { IDN = uteEx.IDN, KUT = uteEx.KUT }.GetId(context.Encryptor);
                dto.ActivationDate = uteEx.DTON.HasValue && uteEx.DTON.Value == DateTime.MinValue ? null : uteEx.DTON;
                dto.ClosureDate = uteEx.DTOF.HasValue && uteEx.DTOF.Value == DateTime.MaxValue ? null : uteEx.DTOF;
                dto.PhysicalQuantityRange = uteEx.TENS_PRES.Wrap(uteEx.KS.GetDbValue(), context);
            }

            return dto;
        }
    }
}