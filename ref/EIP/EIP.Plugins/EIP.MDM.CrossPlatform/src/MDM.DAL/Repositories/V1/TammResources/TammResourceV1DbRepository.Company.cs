using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammResources;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.IMP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.STE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XLUT;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammResources
{
    public partial class TammResourceV1DbRepository
    {
        //TODO [CR]: gestire i servizi per ambiente
        private List<TammResourceV1> SearchForPlant(TrnStringArrayFilter idnItems, MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            List<IMP> imps = IMPDB.Search(idnItems, null, filters.Services, settings.MaxItems, UnitOfWork);
            foreach (IMP imp in imps)
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1Plant(imp, UnitOfWork.Context));

            return items;
        }

        private List<TammResourceV1> SearchForCustomer(TrnStringArrayFilter idnItems, MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            List<SINFOKEY> keyItems = new List<SINFOKEY>();

            idnItems.Value.ForEach(idn => keyItems.Add(new SINFOKEY() { IDN = idn }));

            var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(keyItems, UnitOfWork.Context.Encryptor);

            List<UFIEx> ufiExItems = UFIDB.Search(null, null, null, null, null, null, null, null, null, null, keySinfo, null, null, null, settings.MaxItems, UnitOfWork);

            foreach (UFIEx ufiEx in ufiExItems)
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1Customer(ufiEx, UnitOfWork.Context));

            return items;
        }

        private List<TammResourceV1> SearchForDeviceBrandModel(TrnStringArrayFilter idnItems, MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            List<MMUEx> mmuExItems = MMUDB.DistinctDeviceBrandModel(idnItems, filters.Services, false, settings.MaxItems, UnitOfWork);

            foreach (MMUEx mmuEx in mmuExItems)
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1DeviceBrandModel(mmuEx, UnitOfWork.Context));

            return items;
        }

        private List<TammResourceV1> SearchForDeviceBrandModelSemicolon(TrnStringArrayFilter idnItems, MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            List<MMUEx> mmuExItems = MMUDB.DistinctDeviceBrandModel(idnItems, filters.Services, true, settings.MaxItems, UnitOfWork);

            foreach (MMUEx mmuEx in mmuExItems)
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1DeviceBrandModelSemicolon(mmuEx, UnitOfWork.Context));

            return items;
        }

        private List<TammResourceV1> SearchForDeviceBrand(TrnStringArrayFilter idnItems, MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            List<MMUEx> mmuExItems = MMUDB.DistinctDeviceBrand(idnItems, filters.Services, settings.MaxItems, UnitOfWork);

            foreach (MMUEx mmuEx in mmuExItems)
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1DeviceBrand(mmuEx, UnitOfWork.Context));

            return items;
        }

        private List<TammResourceV1> SearchForDeviceModel(TrnStringArrayFilter idnItems, MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            List<MMUEx> mmuExItems = MMUDB.DistinctDeviceModel(idnItems, filters.Services, settings.MaxItems, UnitOfWork);

            foreach (MMUEx mmuEx in mmuExItems)
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1DeviceModel(mmuEx, UnitOfWork.Context));

            return items;
        }

        private List<TammResourceV1> SearchForSimBrand(TrnStringArrayFilter idnItems, MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            List<MSEEx> mseExItems = MSEDB.DistinctDeviceSimBrand(idnItems, filters.Services, settings.MaxItems, UnitOfWork);

            foreach (MSEEx mseEx in mseExItems)
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1SimBrand(mseEx, UnitOfWork.Context));

            return items;
        }

        private List<TammResourceV1> SearchForState(TrnStringArrayFilter idnItems, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            List<CSE> cseItems = CSEDB.DistinctStateRegion(idnItems, UnitOfWork);

            foreach (CSE cse in cseItems)
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1State(cse, UnitOfWork.Context));

            return items;
        }

        private List<TammResourceV1> SearchForProvince(TrnStringArrayFilter idnItems, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            TrnStringArrayFilter regionDescription = new TrnStringArrayFilter();

            if (filters.ParentKind != null && filters.ParentKind.Value != null && filters.ParentKind.Value == TammResourceSetKind.State && filters.ParentValue != null && filters.ParentValue.Value != null && filters.ParentValue.Value.Count > 0)
            {
                regionDescription.Value = filters.ParentValue.Value;
                regionDescription.Mode = TrnFilterMode.Equal;
            }

            List<CSE> cseItems = CSEDB.DistinctProvince(idnItems, regionDescription, UnitOfWork);

            foreach (CSE cse in cseItems)
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1Province(cse, UnitOfWork.Context));

            return items;
        }

        private List<TammResourceV1> SearchForCity(TrnStringArrayFilter idnItems, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            TrnStringArrayFilter provinceDescription = new TrnStringArrayFilter();

            if (filters.ParentKind != null && filters.ParentKind.Value != null && filters.ParentKind.Value == TammResourceSetKind.Province && filters.ParentValue != null && filters.ParentValue.Value != null && filters.ParentValue.Value.Count > 0)
            {
                provinceDescription.Value = filters.ParentValue.Value;
                provinceDescription.Mode = TrnFilterMode.Equal;
            }

            List<CSE> cseItems = CSEDB.Search(null, idnItems, null, provinceDescription, null, 0, UnitOfWork);

            foreach (CSE cse in cseItems)
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1City(cse, UnitOfWork.Context));

            items = items.OrderBy(x => x.Value).ToList();

            return items;
        }

        private List<TammResourceV1> SearchForPostalCode(TrnStringArrayFilter idnItems, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            TrnStringArrayFilter cityDescription = new TrnStringArrayFilter();

            if (filters.ParentKind != null && filters.ParentKind.Value != null && filters.ParentKind.Value == TammResourceSetKind.City && filters.ParentValue != null && filters.ParentValue.Value != null && filters.ParentValue.Value.Count > 0)
            {
                cityDescription.Value = filters.ParentValue.Value;
                cityDescription.Mode = TrnFilterMode.Equal;
            }

            List<CSE> cseItems = CSEDB.Search(null, idnItems, cityDescription, null, null, 0, UnitOfWork);

            foreach (CSE cse in cseItems)
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1PostalCode(cse, UnitOfWork.Context));

            items = items.Where(x => !x.Value.IsNullOrEmpty()).OrderBy(x => x.Value).ToList();

            return items;
        }

        private List<TammResourceV1> SearchForStreet(TrnStringArrayFilter idnItems, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            TrnStringArrayFilter cityDescription = new TrnStringArrayFilter();

            if (filters.ParentKind != null && filters.ParentKind.Value != null && filters.ParentKind.Value == TammResourceSetKind.City && filters.ParentValue != null && filters.ParentValue.Value != null && filters.ParentValue.Value.Count > 0)
            {
                cityDescription.Value = filters.ParentValue.Value;
                cityDescription.Mode = TrnFilterMode.Equal;
            }

            List<STE> steItems = STEDB.Search(null, idnItems, null, cityDescription, 0, UnitOfWork);

            foreach (STE ste in steItems)
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1Street(ste, UnitOfWork.Context));

            items = items.OrderBy(x => x.Value).ToList();

            return items;
        }

        private List<TammResourceV1> SearchForBlock(TrnStringArrayFilter idnItems, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            TrnStringArrayFilter cityDescription = new TrnStringArrayFilter();

            if (filters.ParentKind != null && filters.ParentKind.Value != null && filters.ParentKind.Value == TammResourceSetKind.City && filters.ParentValue != null && filters.ParentValue.Value != null && filters.ParentValue.Value.Count > 0)
            {
                cityDescription.Value = filters.ParentValue.Value;
                cityDescription.Mode = TrnFilterMode.Equal;
            }

            List<STE> steItems = STEDB.DistinctBlock(idnItems, cityDescription, UnitOfWork);

            foreach (STE ste in steItems)
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1Block(ste, UnitOfWork.Context));

            return items;
        }

        private List<TammResourceV1> SearchForPlugin(TrnStringArrayFilter idnItems, MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            List<SINFOKEY> keyItems = new List<SINFOKEY>();

            idnItems.Value.ForEach(idn => keyItems.Add(new SINFOKEY() { IDN = idn }));

            var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(keyItems, UnitOfWork.Context.Encryptor);

            var type = new TrnEnumArrayFilter<MdmHesPluginKind>(MdmHesPluginKind.Terranova) { Mode = TrnFilterMode.Equal };
            if (environment == MdmEnvironmentKind.SmartMetering && (!filters.Services.IsApplicable() || filters.Services.Value.Contains(MdmServiceKind.Electric)))
                type.Value.Add(MdmHesPluginKind.EnelTwoBeat);

            List<M_PLG> plgItems = M_PLGDB.Search(null, null, keySinfo, type, null, settings.MaxItems, UnitOfWork);
            foreach (M_PLG plg in plgItems)
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1Plugin(plg, UnitOfWork.Context));

            return items;
        }


    }
    
}
