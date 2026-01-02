using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammResources;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammResources
{
    public partial class TammResourceV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ITammUserResourceV1Repository
    {
        private static bool PerformSearch(TammResourceSetKind resourceSet, TrnEnumArrayFilter<TammResourceSetKind> resourceSetFilter)
        {
            return resourceSetFilter == null || resourceSetFilter.Value == null || resourceSetFilter.Value.Contains(resourceSet);
        }

        public List<TammResourceV1> SearchForCompanyProfileResources(MdmEnvironmentKind environment, string companyProfileId, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                SINFOCKEY keySinfoc = TrnModelKey.FromId<SINFOCKEY>(companyProfileId, UnitOfWork.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdh(keySinfoc.IDH);

                TrnStringFilter idhFilter = new TrnStringFilter(keySinfoc.IDH);

                List<TammResourceV1> items = new List<TammResourceV1>();

                //TODO: add here all the searches

                if (PerformSearch(TammResourceSetKind.Company, filters.Kind))
                {
                    List<TammResourceV1> companies = SearchForCompany(idhFilter, environment, filters, settings);

                    items.AddRange(companies);
                }

                if (UserCapabilities.IdnItems.Count() > 0)
                {
                    TrnStringArrayFilter idnItems = UserCapabilities.GetIdnItemsFilter();

                    items.AddRange(SearchForIdnItemsResources(idnItems, environment, filters, settings));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<TammResourceV1> SearchForCompanyResources(MdmEnvironmentKind environment, string companyId, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keySinfo.IDN);

                TrnStringArrayFilter idnItems = new TrnStringArrayFilter(keySinfo.IDN);

                List<TammResourceV1> items = SearchForIdnItemsResources(idnItems, environment, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<TammResourceV1> SearchForIdnItemsResources(TrnStringArrayFilter idnItems, MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            if (PerformSearch(TammResourceSetKind.Plant, filters.Kind))
            {
                List<TammResourceV1> plantItems = SearchForPlant(idnItems, environment, filters, settings);

                items.AddRange(plantItems);
            }

            if (PerformSearch(TammResourceSetKind.Customer, filters.Kind))
            {
                List<TammResourceV1> customerItems = SearchForCustomer(idnItems, environment, filters, settings);

                items.AddRange(customerItems);
            }

            if (PerformSearch(TammResourceSetKind.DeviceBrandModel, filters.Kind))
            {
                List<TammResourceV1> deviceBrandModelItems = SearchForDeviceBrandModel(idnItems, environment, filters, settings);

                items.AddRange(deviceBrandModelItems);
            }

            if (PerformSearch(TammResourceSetKind.DeviceBrandModelSemicolon, filters.Kind))
            {
                List<TammResourceV1> deviceBrandModelItems = SearchForDeviceBrandModelSemicolon(idnItems, environment, filters, settings);

                items.AddRange(deviceBrandModelItems);
            }

            if (PerformSearch(TammResourceSetKind.DeviceBrand, filters.Kind))
            {
                List<TammResourceV1> deviceBrandItems = SearchForDeviceBrand(idnItems, environment, filters, settings);

                items.AddRange(deviceBrandItems);
            }

            if (PerformSearch(TammResourceSetKind.DeviceModel, filters.Kind))
            {
                List<TammResourceV1> deviceModelItems = SearchForDeviceModel(idnItems, environment, filters, settings);

                items.AddRange(deviceModelItems);
            }

            if (PerformSearch(TammResourceSetKind.SimBrand, filters.Kind))
            {
                List<TammResourceV1> simBrandItems = SearchForSimBrand(idnItems, environment, filters, settings);

                items.AddRange(simBrandItems);
            }

            if (PerformSearch(TammResourceSetKind.State, filters.Kind))
            {
                List<TammResourceV1> stateItems = SearchForState(idnItems, filters, settings);

                items.AddRange(stateItems);
            }

            if (PerformSearch(TammResourceSetKind.Province, filters.Kind))
            {
                List<TammResourceV1> provinceItems = SearchForProvince(idnItems, filters, settings);

                items.AddRange(provinceItems);
            }

            if (PerformSearch(TammResourceSetKind.City, filters.Kind))
            {
                List<TammResourceV1> cityItems = SearchForCity(idnItems, filters, settings);

                items.AddRange(cityItems);
            }

            if (PerformSearch(TammResourceSetKind.PostalCode, filters.Kind))
            {
                List<TammResourceV1> postalCodeItems = SearchForPostalCode(idnItems, filters, settings);

                items.AddRange(postalCodeItems);
            }

            if (PerformSearch(TammResourceSetKind.Street, filters.Kind))
            {
                List<TammResourceV1> streetCodeItems = SearchForStreet(idnItems, filters, settings);

                items.AddRange(streetCodeItems);
            }

            if (PerformSearch(TammResourceSetKind.Block, filters.Kind))
            {
                List<TammResourceV1> blockCodeItems = SearchForBlock(idnItems, filters, settings);

                items.AddRange(blockCodeItems);
            }

            if (PerformSearch(TammResourceSetKind.Plugin, filters.Kind))
            {
                List<TammResourceV1> pluginItems = SearchForPlugin(idnItems, environment, filters, settings);

                items.AddRange(pluginItems);
            }

            return items;
        }
    }
}
