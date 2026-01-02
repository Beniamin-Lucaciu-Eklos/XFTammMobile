using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointCustomers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTU;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointCustomers
{
    public static class SupplyPointCustomerV1MappingHelper
    {
        public static SupplyPointCustomerV1 MapSupplyPointCustomerV1(UTUEx utuEx, ITrnContext context)
        {
            SupplyPointCustomerV1 dto = new SupplyPointCustomerV1();

            if (!utuEx.IsValid())
                return dto;

            dto.Id = utuEx.GetId(context.Encryptor);
            dto.From = utuEx.DTIN;
            dto.To = null;
            if (utuEx.DTEN != DateTime.MaxValue)
                dto.To = utuEx.DTEN;
            dto.Customer = MapCustomerV1(utuEx, context);
            dto.SupplyPoint = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(utuEx, context);

            return dto;
        }

        public static SupplyCustomerV1 MapSupplyCustomerV1(UTEEx uteEx, ITrnContext context)
        {
            SupplyCustomerV1 dto = new SupplyCustomerV1();

            if (uteEx.IDN.IsNullOrWhiteSpace() || uteEx.KUU.IsNullOrWhiteSpace())
                return dto;

            dto.Id = new UTUKEY() { IDN = uteEx.IDN, KUU = uteEx.KUU }.GetId(context.Encryptor);
            dto.Customer = MapCustomerV1(uteEx, context);
            dto.From = uteEx.DTIN.Value;
            dto.To = uteEx.DTEN.HasValue && uteEx.DTEN.Value == DateTime.MaxValue ? null : uteEx.DTEN;

            return dto;
        }

        public static CustomerV1 MapCustomerV1(UTUEx utuEx, ITrnContext context)
        {
            CustomerV1 dto = new CustomerV1();

            if (utuEx.IDN.IsNullOrWhiteSpace() || utuEx.KUU.IsNullOrWhiteSpace())
                return dto;

            dto.Id = !utuEx.KUF.IsNullOrWhiteSpace() ? new UFIKEY() { IDN = utuEx.IDN, KUF = utuEx.KUF }.GetId(context.Encryptor) : new UTUKEY() { IDN = utuEx.IDN, KUU = utuEx.KUU }.GetId(context.Encryptor);
            dto.Code = utuEx.CODUU;
            dto.Description = utuEx.DESCR;
            dto.BusinessName = utuEx.DUU;
            dto.FirstName = utuEx.NOM;
            dto.LastName = utuEx.COG;
            dto.TaxOrVatCode = utuEx.UCF;
            dto.Kind = utuEx.FTU.Wrap(context);
            dto.RegisterDate = utuEx.REGISTER_DATE;
            dto.PhoneNumber = utuEx.TEL;
            dto.Email = utuEx.EML;
            dto.Note = utuEx.NTE;
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(utuEx, context);

            return dto;
        }

        public static CustomerV1 MapCustomerV1(UTEEx uteEx, ITrnContext context)
        {
            CustomerV1 dto = new CustomerV1();

            if (uteEx.IDN.IsNullOrWhiteSpace() || uteEx.KUU.IsNullOrWhiteSpace())
                return dto;

            dto.Id = !uteEx.KUF.IsNullOrWhiteSpace() ? new UFIKEY() { IDN = uteEx.IDN, KUF = uteEx.KUF }.GetId(context.Encryptor) : new UTUKEY() { IDN = uteEx.IDN, KUU = uteEx.KUU }.GetId(context.Encryptor);
            dto.Code = uteEx.CODUU;
            dto.Description = uteEx.DESCR;
            dto.BusinessName = uteEx.DUU;
            dto.FirstName = uteEx.NOM;
            dto.LastName = uteEx.COG;
            dto.TaxOrVatCode = uteEx.UCF;
            dto.Kind = uteEx.FTU.Wrap(context);
            dto.RegisterDate = uteEx.DTIN;
            dto.PhoneNumber = uteEx.TEL;
            dto.Email = uteEx.EML;
            dto.Note = uteEx.CUSTOMER_NTE;
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(uteEx, context);

            return dto;
        }

        public static void MapWithBaseSupplyPointCustomerV1(UTU utu, SupplyPointCustomerV1 dto, string ups, DateTime upd, ITrnContext context)
        {
            UTUKEY keyUtu = UTEKEY.FromId<UTUKEY>(dto.Id, context.Encryptor);
            UTEKEY keyUte = UTEKEY.FromId<UTEKEY>(dto.SupplyPoint.Id, context.Encryptor);
            UFIKEY keyUfi = UTEKEY.FromId<UFIKEY>(dto.Customer.Id, context.Encryptor);

            utu.IDN = keyUtu.IDN;
            utu.KUU = keyUtu.KUU;
            utu.KUT = keyUte.KUT;
            utu.KUF = keyUfi.KUF;
            utu.DTIN = !dto.From.HasValue ? DateTime.MinValue : dto.From.Value;
            utu.DTEN = !dto.To.HasValue ? DateTime.MaxValue : dto.To.Value;
            utu.UPS = ups;
            utu.UPD = upd;
        }
    }
}