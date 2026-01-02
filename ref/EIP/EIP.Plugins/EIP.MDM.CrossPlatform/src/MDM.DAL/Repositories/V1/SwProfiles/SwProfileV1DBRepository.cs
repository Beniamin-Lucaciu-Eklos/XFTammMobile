using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNOPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OCF;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMNU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XPERMISSIONS;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwMenuItems;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwProfiles
{
    public class SwProfileV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISwProfileV1Repository
    {
        #region Profiles
        public SwProfileV1 Load(string id, bool includeMenuItems = true)
        {
            try
            {
                var swProfileReduced = LoadForReduced(id);

                SwProfileV1 item = null;

                if (swProfileReduced != null)
                {
                    item = new SwProfileV1(swProfileReduced);

                    item.SwFeatures = SearchForSwProfileFeatures(id, new TrnSearchSettingsV1());

                    if (includeMenuItems)
                        item.SwMenuItems = SearchForSwProfileMenus(id, new SwMenuItemV1Filters(), new TrnSearchSettingsV1());
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwProfileReducedV1 LoadForReduced(string id)
        {
            try
            {
                OPCKEY keyOpc = TrnModelKey.FromId<OPCKEY>(id, UnitOfWork.Encryptor);

                List<OPCEx> opcExItems = OPCDB.Search(new TrnModelKeyArrayFilter<OPCKEY>(keyOpc, UnitOfWork.Encryptor), null, null, null, null, null, null, null, 1, UnitOfWork);

                SwProfileReducedV1 item = null;

                if (opcExItems != null && opcExItems.Count == 1)
                    item = SwProfileV1MappingHelper.MapSwProfileReducedV1(opcExItems.First(), UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwProfileReducedV1> SearchForReduced(SwProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new SwProfileV1Filters();

                List<SwProfileReducedV1> items = new List<SwProfileReducedV1>();

                var keyOpc = new TrnModelKeyArrayFilter<OPCKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                filters.Application = ComputeApplicationFilter(filters.Application);

                List<OPCEx> opcExItems = OPCDB.Search(keyOpc, filters.Description, filters.Application, keySinfo, filters.CompanyDescription, filters.CompanyProfileId, filters.CompanyProfileDescription, null, 0, UnitOfWork);

                foreach (OPCEx opcEx in opcExItems)
                    items.Add(SwProfileV1MappingHelper.MapSwProfileReducedV1(opcEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwProfileV1 Create(SwProfileV1 dto)
        {
            try
            {
                OPCEx opcEx = SwProfileV1MappingHelper.MapSwProfileReducedV1(dto, UnitOfWork.Context);

                UnitOfWork.Transactional(inTransaction =>
                {
                    opcEx = OPCDB.Create(opcEx, UnitOfWork);

                    CreateOCFFeature(opcEx, dto.SwFeatures);

                    CreateOCFMenuItems(opcEx, dto.SwMenuItems);
                });

                SwProfileV1 dtoCreated = Load(opcEx.GetId(UnitOfWork.Encryptor));
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwProfileV1 Update(SwProfileV1 dto)
        {
            try
            {
                SwProfileV1 dtoUpdated = null;

                var opc = SwProfileV1MappingHelper.MapSwProfileReducedV1(dto, UnitOfWork.Context);

                UnitOfWork.Transactional(inTransaction =>
                {
                    DeleteOCFItems(opc, MdmConstants.HiddenPermissionExtendedCodes.ToList());

                    CreateOCFFeature(opc, dto.SwFeatures);

                    CreateOCFMenuItems(opc, dto.SwMenuItems);

                    opc = OPCDB.Update(opc, UnitOfWork);

                    dtoUpdated = Load(opc.GetId(UnitOfWork.Encryptor));
                });

                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Delete(string id)
        {
            try
            {
                int affectedRows = 0;

                OPCKEY keyOpc = TrnModelKey.FromId<OPCKEY>(id, UnitOfWork.Encryptor);

                UnitOfWork.Transactional(inTransaction =>
                {

                    DeleteOCFItems(keyOpc, null);

                    affectedRows = OPCDB.Delete(keyOpc, UnitOfWork);
                });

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

                UnitOfWork.Transactional(inTransaction =>
                {
                    idItems.ForEach(id => affectedRows += Delete(id));
                });

                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool isProfileConnected(string id)
        {
            try
            {
                var keyOpc = new TrnModelKeyArrayFilter<OPCKEY>(id, UnitOfWork.Encryptor);

                var opeExItems = OPEDB.Search(null, null, null, null, null, null, keyOpc, null, null, null, null, null, null, 0, UnitOfWork);

                bool isConnected = (opeExItems != null && opeExItems.Count > 0);
                return isConnected;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<OCF> CreateOCFFeature(OPCKEY key, List<SwFeatureV1> dto)
        {
            var createdOcfItems = new List<OCF>();
            if (dto != null && dto.Count > 0)
            {
                List<OCF> ocfItems = SwProfileV1MappingHelper.MapSwFeatureV1(key, dto, UnitOfWork.Context);
                createdOcfItems = OCFDB.Create(ocfItems, UnitOfWork);
            }

            return createdOcfItems;
        }

        private List<OCF> CreateOCFMenuItems(OPCKEY keyOpc, List<SwMenuItemV1> dto)
        {
            var createdOcfItems = new List<OCF>();

            if (dto != null && dto.Count > 0)
            {
                List<OCF> ocfItems = SwProfileV1MappingHelper.MapSwMenuItemV1(keyOpc, dto, UnitOfWork.Context);
                createdOcfItems = OCFDB.Create(ocfItems, UnitOfWork);
            }

            return createdOcfItems;
        }

        private void DeleteOCFItems(OPCKEY key, List<string> excludeFfuItems)
        {
            var ffuFilters = new TrnStringArrayFilter();

            if (excludeFfuItems != null && excludeFfuItems.Count() > 0)
            {
                ffuFilters.Value = excludeFfuItems;
                ffuFilters.Mode = TrnFilterMode.NotEqual;
            }

            OCFDB.Delete(key, ffuFilters, UnitOfWork);
        }

        #endregion

        #region Sw menu items
        private List<XMNUEx> SearchForProfileEnabledMenus(OPCKEY keyOpc, SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            settings = settings ?? new TrnSearchSettingsV1();
            filters = filters ?? new SwMenuItemV1Filters();

            filters.Application = ComputeApplicationFilter(filters.Application);

            var hasAdminPermission = HasAdminPermission(keyOpc);

            var xmnuExItems = new List<XMNUEx>();

            if (hasAdminPermission)
            {
                xmnuExItems = SearchForAdmin(filters, settings);
            }
            else
            {
                xmnuExItems = SearchForXmnuEx(filters, keyOpc, true, settings);
            }

            return xmnuExItems.Where(x => x.FAB == MdmSwFeatureActivationStatus.Activated).ToList();
        }

        public List<SwMenuItemV1> SearchForSwProfileMenus(string profileId, SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                var items = new List<SwMenuItemV1>();

                settings = settings ?? new TrnSearchSettingsV1();
                filters = filters ?? new SwMenuItemV1Filters();

                OPCKEY keyOpc = TrnModelKey.FromId<OPCKEY>(profileId, UnitOfWork.Encryptor);
                var xmnuExItems = SearchForProfileEnabledMenus(keyOpc, filters, settings);

                var enabledXMnus = RemoveNotAllowedMenuItems(xmnuExItems, (new string[] { keyOpc.IDN }).ToList());

                foreach (XMNUEx xmnuExt in enabledXMnus)
                    items.Add(SwMenuItemV1MappingHelper.MapSwItemV1(xmnuExt, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<XMNUEx> SearchForXmnuEx(SwMenuItemV1Filters filters, OPCKEY keyOpc, bool activatedItemsForProfile, TrnSearchSettingsV1 settings)
        {
            filters.Application = ComputeApplicationFilter(filters.Application);

            var opcFilter = keyOpc != null ? new TrnModelKeyArrayFilter<OPCKEY>(keyOpc, UnitOfWork.Encryptor) : null;
            var fabFilter = activatedItemsForProfile && opcFilter != null && opcFilter.IsApplicable() ? new TrnEnumArrayFilter<MdmSwFeatureActivationStatus>(MdmSwFeatureActivationStatus.Activated) : null;

            var xmnuExItems = XMNUDB.SearchForEx(filters.Description, filters.Application, filters.SmartMeteringApplicableServices, filters.SmartGridApplicableServices, filters.SmartThingsApplicableServices, filters.SmartLightingApplicableServices, filters.SmartNetworkApplicableServices, opcFilter, fabFilter, settings.MaxItems, UnitOfWork);
            return xmnuExItems;
        }

        private List<XMNU> SearchForXmnu(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            settings = settings ?? new TrnSearchSettingsV1();
            filters = filters ?? new SwMenuItemV1Filters();

            filters.Application = ComputeApplicationFilter(filters.Application);

            var xmnuItems = XMNUDB.Search(filters.Description, filters.Application, filters.SmartMeteringApplicableServices, filters.SmartGridApplicableServices, filters.SmartThingsApplicableServices, filters.SmartLightingApplicableServices, filters.SmartNetworkApplicableServices, settings.MaxItems, UnitOfWork);

            return xmnuItems;
        }

        public List<SwMenuItemV1> SearchForCompanyAllowedMenus(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                var items = new List<SwMenuItemV1>();

                settings = settings ?? new TrnSearchSettingsV1();
                filters = filters ?? new SwMenuItemV1Filters();

                var xmnuExItems = new List<XMNUEx>();

                var xmnuItems = SearchForXmnu(filters, settings);

                if (xmnuItems != null && xmnuItems.Count > 0)
                    xmnuItems.Each(x => xmnuExItems.Add(new XMNUEx(x, MdmSwFeatureActivationStatus.Activated, false)));

                var idns = new List<string>();
                if (filters.CompanyId.IsApplicable())
                    idns.Add(TrnModelKey.FromId<SINFOKEY>(filters.CompanyId.Value, UnitOfWork.Encryptor).IDN);

                var enabledXMnusEx = RemoveNotAllowedMenuItems(xmnuExItems, idns);

                foreach (XMNUEx xmnuEx in enabledXMnusEx)
                    items.Add(SwMenuItemV1MappingHelper.MapSwItemV1(xmnuEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<XMNUEx> RemoveNotAllowedMenuItems(List<XMNUEx> xmnuExItems, List<string> idnItems)
        {
            var enabledXMnus = new List<XMNUEx>();

            var xmdlCodes = ExtractDistinctModuleCodes(xmnuExItems);

            var xmdlEnabledCodes = new List<string>();

            if (xmdlCodes?.Count() > 0)
            {
                xmdlEnabledCodes = SearchForEnabledModuleCodes(idnItems, xmdlCodes);

                enabledXMnus.AddRange(xmnuExItems.Where(x => x.LMO.IsNullOrWhiteSpace()).ToList());

                var xmnuExItemsModulesDependent = xmnuExItems.Where(x => !x.LMO.IsNullOrWhiteSpace()).ToList();
                if (xmnuExItemsModulesDependent?.Count() > 0)
                {
                    xmnuExItemsModulesDependent.Each(x =>
                    {
                        var codes = ExtractDistinctModuleCodes(x);
                        if (codes.Any(y => xmdlEnabledCodes.Contains(y)))
                            enabledXMnus.Add(x);
                    });
                }
            }
            else
            {
                enabledXMnus.AddRange(xmnuExItems);
            }

            return enabledXMnus;
        }

        public List<SwMenuItemV1> SearchForUserEnabledSwMenus(string userId, SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                var items = new List<SwMenuItemV1>();

                settings = settings ?? new TrnSearchSettingsV1();
                filters = filters ?? new SwMenuItemV1Filters();

                filters.Application = ComputeApplicationFilter(filters.Application);

                LGNKEY keyLgn = TrnModelKey.FromId<LGNKEY>(userId, UnitOfWork.Encryptor);

                if (!keyLgn.IsValid())
                    throw new TrnDataInvalidKeyException(UnitOfWork.Resources, keyLgn);

                var lgn = LGNDB.Load(keyLgn, UnitOfWork);

                bool hasAdminPermission = SwProfileV1MappingHelper.HasAdminPermission(lgn) || OCFDB.HasOperatorWithAdminPermission(keyLgn, filters.SmartMeteringApplicableServices, UnitOfWork);

                var xmnuExItems = new List<XMNUEx>();

                if (hasAdminPermission)
                {
                    xmnuExItems = SearchForAdmin(filters, settings);
                }
                else
                {
                    xmnuExItems = XMNUDB.SearchForUser(keyLgn, null, false, filters.Description, filters.Application, filters.SmartMeteringApplicableServices, filters.SmartGridApplicableServices, filters.SmartThingsApplicableServices, filters.SmartLightingApplicableServices, filters.SmartNetworkApplicableServices, null, new TrnEnumArrayFilter<MdmSwFeatureActivationStatus>(MdmSwFeatureActivationStatus.Activated), settings.MaxItems, UnitOfWork);
                }

                var lgnopeItems = LGNOPEDB.Search(new TrnStringFilter(keyLgn.IDH), new TrnStringFilter(keyLgn.KLGN), null, null, 0, UnitOfWork);

                List<string> idnItems = lgnopeItems.Select(x => x.IDN).Distinct().ToList();

                var enabledXMnus = RemoveNotAllowedMenuItems(xmnuExItems, idnItems);

                foreach (XMNUEx xmnuExt in enabledXMnus)
                    items.Add(SwMenuItemV1MappingHelper.MapSwItemV1(xmnuExt, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<XMNUEx> SearchForAdmin(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            var xmnuExItems = new List<XMNUEx>();

            var xmnuItems = SearchForXmnu(filters, settings);

            if (xmnuItems != null && xmnuItems.Count > 0)
                xmnuItems.Each(x => xmnuExItems.Add(new XMNUEx(x, MdmSwFeatureActivationStatus.Activated, false)));

            return xmnuExItems;
        }

        private List<string> ExtractDistinctModuleCodes(List<XMNUEx> xmnuList)
        {
            var codes = new List<string>();

            if (xmnuList != null)
                xmnuList.Each(x => codes.AddRange(ExtractDistinctModuleCodes(x)));

            return codes.Distinct().ToList();
        }

        private List<string> ExtractDistinctModuleCodes(XMNU xmnu)
        {
            var codes = xmnu.LMO.ExtractDistinctModuleCodesFromLMOField();

            return codes;
        }

        #endregion

        #region Sw features
        public List<XPERMISSIONSEx> SearchForProfileEnabledPermissions(OPCKEY keyOpc)
        {
            var hiddenPermissions = OCFDB.SearchHiddenPermissions(keyOpc, UnitOfWork);

            List<XPERMISSIONSEx> xpermissionsExItems = new List<XPERMISSIONSEx>();

            if (hiddenPermissions.Contains(MdmConstants.AdminPermissionExtendedCode))
            {
                var appFilter = ComputeApplicationFilter(null);
                List<XPERMISSIONS> permissions = XPERMISSIONSDB.Search(appFilter, null, null, 0, UnitOfWork);
                foreach (XPERMISSIONS xp in permissions)
                    xpermissionsExItems.Add(SwFeatureV1MappingHelper.MapXPERMISSION(xp, MdmSwFeatureActivationStatus.Activated));
            }
            else
            {
                xpermissionsExItems = OCFDB.SearchProfilePermissions(keyOpc, null, 0, UnitOfWork);
            }

            if (hiddenPermissions.Contains(MdmConstants.AdminPermissionExtendedCode) || hiddenPermissions.Contains(MdmConstants.TrnPermissionCode))
                xpermissionsExItems.Add(SwFeatureV1MappingHelper.MapXPERMISSION(XPERMISSIONS.CreateWebTrnPermission(UnitOfWork.Context.User.LanguageTag.ToTrnLanguageOrDefault()), MdmSwFeatureActivationStatus.Activated));

            return xpermissionsExItems.Where(x => x.FAB == MdmSwFeatureActivationStatus.Activated).ToList();
        }

        public List<SwFeatureV1> SearchForSwProfileFeatures(string swProfileId, TrnSearchSettingsV1 settings)
        {
            var items = new List<SwFeatureV1>();

            OPCKEY keyOpc = TrnModelKey.FromId<OPCKEY>(swProfileId, UnitOfWork.Encryptor);
            var xpermissionsExItems = SearchForProfileEnabledPermissions(keyOpc);

            var enabledXPermissions = RemoveNotAllowedFeatures(xpermissionsExItems, keyOpc.IDN);

            foreach (XPERMISSIONSEx xpermissionsEx in enabledXPermissions)
                items.Add(SwFeatureV1MappingHelper.MapSwFeatureV1(xpermissionsEx, UnitOfWork.Context));

            return items;
        }

        private List<XPERMISSIONSEx> RemoveNotAllowedFeatures(List<XPERMISSIONSEx> xpermissionsExItems, string idn)
        {
            var enabledXPermissions = new List<XPERMISSIONSEx>();

            var xmdlCodes = ExtractDistinctModuleCodes(xpermissionsExItems);

            var xmdlEnabledCodes = new List<string>();

            if (xmdlCodes?.Count() > 0)
            {
                if (!idn.IsNullOrWhiteSpace())
                {
                    var cfgnegs = CFGNEGDB.Search(idn, new TrnStringArrayFilter(xmdlCodes.ToArray()), 0, UnitOfWork);
                    xmdlEnabledCodes = cfgnegs.Where(x => x.VALPARAM == ORMConstants.EnabledParameterFlag).Select(x => x.PARAM).ToList();
                }

                enabledXPermissions.AddRange(xpermissionsExItems.Where(x => x.LMO.IsNullOrWhiteSpace()).ToList());

                var xpermissionExItemsModulesDependent = xpermissionsExItems.Where(x => !x.LMO.IsNullOrWhiteSpace()).ToList();
                if (xpermissionExItemsModulesDependent?.Count() > 0)
                {
                    xpermissionExItemsModulesDependent.Each(x =>
                    {
                        var codes = ExtractDistinctModuleCodes(x);
                        if (codes.Any(y => xmdlEnabledCodes.Contains(y)))
                            enabledXPermissions.Add(x);
                    });
                }
            }
            else
            {
                enabledXPermissions.AddRange(xpermissionsExItems);
            }

            return enabledXPermissions;
        }

        public List<SwFeatureV1> SearchForCompanyAllowedFeatures(SwFeatureV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                var items = new List<SwFeatureV1>();

                settings = settings ?? new TrnSearchSettingsV1();
                filters = filters ?? new SwFeatureV1Filters();

                var xperExItems = new List<XPERMISSIONSEx>();

                var appFilter = ComputeApplicationFilter(filters.Application);

                var xperItems = XPERMISSIONSDB.Search(appFilter, filters.Kind, filters.Description, 0, UnitOfWork);
                foreach (XPERMISSIONS xp in xperItems)
                    xperExItems.Add(SwFeatureV1MappingHelper.MapXPERMISSION(xp, MdmSwFeatureActivationStatus.Activated));

                var sinfoKey = filters.CompanyId.IsApplicable() ? TrnModelKey.FromId<SINFOKEY>(filters.CompanyId.Value, UnitOfWork.Encryptor) : new SINFOKEY();

                var enabledXpermissionsEx = RemoveNotAllowedFeatures(xperExItems, sinfoKey?.IDN);

                foreach (XPERMISSIONSEx xpermissionEx in enabledXpermissionsEx)
                    items.Add(SwFeatureV1MappingHelper.MapSwFeatureV1(xpermissionEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<string> ExtractDistinctModuleCodes(List<XPERMISSIONSEx> xperList)
        {
            var codes = new List<string>();

            if (xperList != null)
                xperList.Each(x => codes.AddRange(ExtractDistinctModuleCodes(x)));

            return codes.Distinct().ToList();
        }

        private List<string> ExtractDistinctModuleCodes(XPERMISSIONS xper)
        {
            var codes = xper.LMO.ExtractDistinctModuleCodesFromLMOField();

            return codes;
        }

        #endregion

        #region General purpose
        private bool HasAdminPermission(OPCKEY keyOpc)
        {
            var hiddenPermissions = OCFDB.SearchHiddenPermissions(keyOpc, UnitOfWork);

            return hiddenPermissions.Contains(MdmConstants.AdminPermissionExtendedCode);
        }

        public bool HasAdminPermission(string id)
        {
            OPCKEY keyOpc = TrnModelKey.FromId<OPCKEY>(id, UnitOfWork.Encryptor);

            return HasAdminPermission(keyOpc);
        }

        private List<string> SearchForEnabledModuleCodes(List<string> idn, List<string> moduleCodes)
        {
            if (idn == null || idn.Count() == 0 || moduleCodes == null || moduleCodes.Count() == 0)
                return new List<string>();

            var cfgnegKeys = new List<M_SCFGKEY>();

            idn.Each(x =>
            {
                moduleCodes.Each(y => cfgnegKeys.Add(new M_SCFGKEY { IDN = x, PARAM = y }));
            });

            var keyFilter = new TrnModelKeyArrayFilter<M_SCFGKEY>(cfgnegKeys, UnitOfWork.Encryptor);

            var cfgnegs = CFGNEGDB.Search(keyFilter, UnitOfWork);
            var xmdlEnabledCodes = cfgnegs?.Where(x => x.VALPARAM == ORMConstants.EnabledParameterFlag).Select(x => x.PARAM).ToList();

            return xmdlEnabledCodes ?? new List<string>();
        }

        private TrnEnumArrayFilter<TrnApplicationKind> ComputeApplicationFilter(TrnEnumArrayFilter<TrnApplicationKind> applicationFilter)
        {
            var filter = applicationFilter.IsApplicable() ? applicationFilter : new TrnEnumArrayFilter<TrnApplicationKind>(TrnApplicationKind.Web, TrnApplicationKind.Mobile);
            return filter;
        }
        #endregion
    }
}