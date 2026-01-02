using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointStatus;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTSTA;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointStatus
{
    public static class SupplyPointStatusV1MappingHelper
    {
        public static SupplyStatusV1 MapSupplyStatusV1(UTEEx uteEx, ITrnContext context)
        {
            SupplyStatusV1 dto = new SupplyStatusV1();

            if (!uteEx.IsValid())
                return dto;

            uteEx.FSO = uteEx.FSO.HasValue ? uteEx.FSO : MdmSupplyPointStatusKind.Active;
            uteEx.UTSTA_DTIN = uteEx.UTSTA_DTIN ?? (uteEx.PREVIOUS_DTEN.HasValue ? uteEx.PREVIOUS_DTEN.Value.AddDays(1) : (uteEx.DTON ?? DateTime.MinValue));

            dto.Id = new UTSTAKEY() { IDN = uteEx.IDN, KUT = uteEx.KUT, FSO = uteEx.FSO.Value, DTIN = uteEx.UTSTA_DTIN.Value }.GetId(context.Encryptor);
            dto.From = uteEx.UTSTA_DTIN;
            dto.To = uteEx.UTSTA_DTEN.HasValue && uteEx.UTSTA_DTEN.Value == DateTime.MaxValue ? null : uteEx.UTSTA_DTEN;
            dto.Status = uteEx.FSO.Wrap(uteEx.KS.GetDbValue(), context);
            dto.Note = uteEx.UTSTA_NTE;

            return dto;
        }

        public static SupplyPointStatusV1 MapSupplyPointStatusV1(UTSTAEx utstaEx, ITrnContext context)
        {
            SupplyPointStatusV1 dto = new SupplyPointStatusV1();

            if (!utstaEx.IsValid())
                return dto;

            dto.Id = new UTSTAKEY() { IDN = utstaEx.IDN, KUT = utstaEx.KUT, FSO = utstaEx.FSO, DTIN = utstaEx.DTIN }.GetId(context.Encryptor);
            dto.From = utstaEx.DTIN;
            dto.To = null;
            if (utstaEx.DTEN != DateTime.MaxValue)
                dto.To = utstaEx.DTEN;
            dto.Status = utstaEx.FSO.Wrap(utstaEx.KS.GetDbValue(), context);
            dto.Note = utstaEx.NTE;

            dto.SupplyPoint = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(utstaEx, context);

            return dto;
        }

        public static UTSTA MapSupplyPointStatusV1(SupplyPointStatusV1 dto, string ups, DateTime upd, ITrnContext context)
        {
            UTSTA utsta = new UTSTA();

            MapWithBaseSupplyPointV1(utsta, dto, ups, upd, context);

            return utsta;
        }

        public static void MapWithBaseSupplyPointV1(UTSTA utsta, SupplyPointStatusV1 dto, string ups, DateTime upd, ITrnContext context)
        {
            UTSTAKEY keyUtsta = UTEKEY.FromId<UTSTAKEY>(dto.Id, context.Encryptor);

            utsta.IDN = keyUtsta.IDN;
            utsta.KUT = keyUtsta.KUT;
            utsta.FSO = dto.Status.Value.Value;
            utsta.DTIN = !dto.From.HasValue ? DateTime.MinValue : dto.From.Value;
            utsta.DTEN = !dto.To.HasValue ? DateTime.MaxValue : dto.To.Value;
            utsta.NTE = dto.Note;
            utsta.UPS = ups;
            utsta.UPD = upd;
        }

        #region (Giacomo) do not delete !!! 
        /*  public static SupplyPointStatusV1 MapSupplyPointStatusV1(UTEUTSTA uteUtsta, ITrnContext context)
        {
            SupplyPointStatusV1 dto = new SupplyPointStatusV1();

            if (uteEx.IDN.IsNullOrWhiteSpace() || uteEx.KUT.IsNullOrWhiteSpace())
                return dto;

            uteEx.FSO = uteEx.FSO.HasValue ? uteEx.FSO : MdmSupplyPointStatusKind.Active;
            uteEx.DTIN = uteEx.DTIN ?? (uteEx.DTON ?? DateTime.MinValue);

            dto.Id = new UTSTAKEY() { IDN = uteEx.IDN, KUT = uteEx.KUT, FSO = uteEx.FSO.Value, DTIN = uteEx.DTIN.Value }.GetId(context.Encryptor);
            dto.From = uteEx.DTIN;
            dto.To = uteEx.DTEN.HasValue && uteEx.DTEN.Value == DateTime.MaxValue ? null : uteEx.DTEN;
            dto.Status = uteEx.FSO.Wrap(uteEx.KS.GetDbValue(), context);
            dto.Note = uteEx.UTSTA_NTE;

            dto.SupplyPoint = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(uteEx, context);

            return dto;
        } */
        #endregion
    }
}
