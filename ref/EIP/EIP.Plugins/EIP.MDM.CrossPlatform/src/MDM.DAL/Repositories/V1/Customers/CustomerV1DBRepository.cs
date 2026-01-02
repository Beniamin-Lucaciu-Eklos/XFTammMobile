using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTU;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Customers
{
    public class CustomerV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ICustomerV1Repository
    {
        public CustomerV1 Load(string id)
        {
            try
            {
                CustomerV1 item = null;

                UFIEx ufiEx = null;

                string code = TrnModelKey.ExtractCode(id, UnitOfWork.Encryptor);
                if (code == UFIKEY.Code)
                {
                    UFIKEY keyUfi = TrnModelKey.FromId<UFIKEY>(id, UnitOfWork.Encryptor);
                    ufiEx = UFIDB.Load(keyUfi, UnitOfWork);
                }
                else if (code == UTUKEY.Code)
                {
                    UTUKEY keyUtu = TrnModelKey.FromId<UTUKEY>(id, UnitOfWork.Encryptor);
                    ufiEx = UFIDB.LoadJoinUTU(keyUtu, UnitOfWork);
                }
                else
                {
                    throw new TrnNotSupportedException($"Code {code}");
                }

                if (ufiEx != null)
                    item = CustomerV1MappingHelper.MapCustomerV1(ufiEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<CustomerV1> Search(CustomerV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<CustomerV1> items = new List<CustomerV1>();

                var keyUfi = new TrnModelKeyArrayFilter<UFIKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                List<UFIEx> ufiExList = UFIDB.Search(keyUfi, filters.Code, filters.Description, filters.TaxOrVatCode, filters.RegistrationDate, filters.FirstName, filters.LastName, filters.Kind, filters.PhoneNumber, filters.Email, keySinfo, filters.CompanyDescription, filters.SupplyPointCode, filters.SupplyPointAddress, settings.MaxItems, UnitOfWork);

                foreach (UFIEx ufiEx in ufiExList)
                    items.Add(CustomerV1MappingHelper.MapCustomerV1(ufiEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public CustomerV1 Create(CustomerV1 dto)
        {
            try
            {
                OPEKEY keyOpe = TrnModelKey.FromId<OPEKEY>(UnitOfWork.Context.User.OperatorId, UnitOfWork.Encryptor);

                UFI ufi = CustomerV1MappingHelper.MapCustomerV1(dto, UnitOfWork.Context);

                /****** !!!!NOTE!!!!
                 * ClientEnvironmentParams.OperatorId currently NOT available! (13/03/2019)
                ******/
                SINFOKEY keySINFO = TrnModelKey.FromId<SINFOKEY>(dto.Company.Id, UnitOfWork.Encryptor);

                ufi.IDN = keySINFO.IDN; // keyOpe.IDN;

                // ref: "WebApi_v1_rev46.xlsx": *** = in fase di creazione record in UFI mettere FST=A
                ufi.FST = MdmCustomerStatus.Active;

                ufi = UFIDB.Create(ufi, UnitOfWork);

                CustomerV1 dtoCreated = Load(ufi.GetId(UnitOfWork.Encryptor));
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool AllowedToUpdate(CustomerV1 dto)
        {
            try
            {
                if (!ChangedCustomerIDN(dto))
                    return true;

                if (ExistsUTUAssociated(dto.Id))
                    return false;

                return true;
            }
            catch
            {
                return false;
            }
        }

        public CustomerV1 Update(CustomerV1 dto)
        {
            try
            {
                UFI ufi = CustomerV1MappingHelper.MapCustomerV1(dto, UnitOfWork.Context);
                SINFO sinfo = CompanyV1MappingHelper.MapCompanyMainInfoV1(dto.Company, UnitOfWork.Context);

                CustomerV1 dtoUpdated = null;
                if (ChangedCustomerIDN(ufi, sinfo))
                {
                    Delete(dto.Id);
                    ufi.IDN = sinfo.IDN;
                    ufi.KUF = null;
                    ufi = UFIDB.Create(ufi, UnitOfWork);
                    dtoUpdated = Load(ufi.GetId(UnitOfWork.Encryptor));
                }
                else
                {
                    ufi = UFIDB.Update(ufi, UnitOfWork);

                    if (ufi != null)
                        dtoUpdated = Load(ufi.GetId(UnitOfWork.Encryptor));
                }

                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool AllowedToDelete(string id)
        {
            try
            {
                if (ExistsUTUAssociated(id))
                    return false;

                return true;
            }
            catch
            {
                return false;
            }
        }

        public int Delete(string id)
        {
            try
            {
                UFIKEY keyUfi = TrnModelKey.FromId<UFIKEY>(id, UnitOfWork.Encryptor);

                int affectedRows = UFIDB.Delete(keyUfi, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int DeleteForDataSet(List<string> idItems)
        {
            try
            {
                int affectedRows = 0;

                idItems.ForEach(id => affectedRows += Delete(id));

                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private bool ChangedCustomerIDN(CustomerV1 dto)
        {
            UFI ufi = CustomerV1MappingHelper.MapCustomerV1(dto, UnitOfWork.Context);
            SINFO sinfo = CompanyV1MappingHelper.MapCompanyMainInfoV1(dto.Company, UnitOfWork.Context);

            return ChangedCustomerIDN(ufi, sinfo);
        }

        private bool ChangedCustomerIDN(UFI ufi, SINFO sinfo)
        {
            return ufi.IDN != sinfo.IDN;
        }

        private bool ExistsUTUAssociated(string id)
        {
            try
            {
                UFIKEY keyUfi = TrnModelKey.FromId<UFIKEY>(id, UnitOfWork.Encryptor);
                UFI ufi = UFIDB.LoadJoinUTU(keyUfi, UnitOfWork);

                if (ufi == null)
                    return false;

                return true;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
