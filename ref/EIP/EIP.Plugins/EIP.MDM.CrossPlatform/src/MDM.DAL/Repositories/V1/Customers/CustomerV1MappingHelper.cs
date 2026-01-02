using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Customers
{
    public static class CustomerV1MappingHelper
    {
        public static CustomerV1 MapCustomerV1(UFIEx ufiEx, ITrnContext context)
        {
            return new CustomerV1()
            {
                Id = ufiEx.GetId(context.Encryptor),
                Code = ufiEx.CODUFI,
                Description = ufiEx.DESCR, //GetCustomerV1Description(ufiEx.FTU, ufiEx.RAG, ufiEx.NOM, ufiEx.COG),
                BusinessName = ufiEx.RAG,
                FirstName = ufiEx.NOM,
                LastName = ufiEx.COG,
                TaxOrVatCode = ufiEx.CF,
                Kind = ufiEx.FTU.Wrap(context),
                RegisterDate = ufiEx.DTIN,
                PhoneNumber = ufiEx.TEL,
                Email = ufiEx.EML,
                Note = ufiEx.NTE,
                Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(ufiEx, context),
            };
        }

        public static UFI MapCustomerV1(CustomerV1 customer, ITrnContext context)
        {
            UFIKEY keyUfi = TrnModelKey.FromId<UFIKEY>(customer.Id, context.Encryptor);

            UFI ufi = new UFI()
            {
                IDN = keyUfi.IDN,
                KUF = keyUfi.KUF,
                CODUFI = customer.Code,
                RAG = customer.BusinessName,
                NOM = customer.FirstName,
                COG = customer.LastName,
                CF = customer.TaxOrVatCode,
                FST = MdmCustomerStatus.Active,
                FTU = customer.Kind.Value ?? MdmCustomerKind.Company,
                DTIN = customer.RegisterDate,
                TEL = customer.PhoneNumber,
                EML = customer.Email,
                NTE = customer.Note
            };

            return ufi;
        }
    }
}