using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwResources;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Resources.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwResources
{
    public class SwResourcesV1RESXRepository : MdmV1Repository<IMdmUnitOfWork>, ISwResourcesV1Repository
    {
        public static class AvailableResourcesInfo
        {
            private static readonly Dictionary<TrnLanguage, CultureInfo> _languages = new Dictionary<TrnLanguage, CultureInfo>
            {
                { TrnLanguage.IT,TrnLanguage.IT.ToCultureInfo() },
                { TrnLanguage.EN,TrnLanguage.EN.ToCultureInfo() },
                { TrnLanguage.ZH,TrnLanguage.ZH.ToCultureInfo() },
                { TrnLanguage.PL,TrnLanguage.PL.ToCultureInfo() },
            };

            private static readonly Dictionary<string, Type> _resourceSources = new Dictionary<string, Type>
            {
                { "Enumerations", typeof(global::TAMM.TranslationTier.Enumerations) },
                { "FilterMessages", typeof(global::TAMM.TranslationTier.FilterMessages) },
                { "GridMessages", typeof(global::TAMM.TranslationTier.GridMessages) },
                { "Menu", typeof(global::TAMM.TranslationTier.Menu) },
                { "Messages", typeof(global::TAMM.TranslationTier.Messages) },
            };


            public static IDictionary<TrnLanguage, CultureInfo> Languages => _languages;

            public static IDictionary<string, Type> Resources => _resourceSources;
        }

        private class RepositoryInfo
        {
            public TrnLanguage Language { get; private set; }
            public List<DictionaryEntry> ResourceSet { get; private set; }

            public RepositoryInfo(TrnLanguage lang, List<DictionaryEntry> resourceSet)
            {
                Language = lang;
                ResourceSet = resourceSet;
            }
        }

        public TrnSwResourceV1 Load(string key)
        {
            try
            {
                string keySwResource = UnitOfWork.Encryptor.Decrypt(key);
                Dictionary<string, List<RepositoryInfo>> entries = GetResources(UnitOfWork.Context.User.LanguageTag.ToTrnLanguageOrDefault().EnvelopInList(), new List<string>());

                List<TrnSwResourceV1> items = LoadSwResourcesByKey(entries, keySwResource, TrnFilterMode.Equal);
                return items == null ? null : items.First();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<TrnSwResourceV1> Search(TrnSwResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<string> resourceSetKeys = filters.ResourceSetKey != null ? filters.ResourceSetKey.Value : null;
                List<TrnLanguage> resourceLanguages = filters.Language != null ? filters.Language.Value : UnitOfWork.Context.User.LanguageTag.ToTrnLanguageOrDefault().EnvelopInList();

                Dictionary<string, List<RepositoryInfo>> entries = GetResources(resourceLanguages, resourceSetKeys);

                List<TrnSwResourceV1> items = new List<TrnSwResourceV1>();

                if (filters.Key != null)
                    items = LoadSwResourcesByKey(entries, filters.Key.Value, filters.Key.Mode);
                else
                    items = LoadSwResourcesByKey(entries, null, null);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private Dictionary<string, List<RepositoryInfo>> GetResources(List<TrnLanguage> languages, List<string> resourceSetKeys)
        {
            try
            {
                Dictionary<string, List<RepositoryInfo>> entries = new Dictionary<string, List<RepositoryInfo>>();

                foreach (KeyValuePair<string, Type> entry in AvailableResourcesInfo.Resources)
                {

                    if (resourceSetKeys?.Count > 0 && !resourceSetKeys.Contains(entry.Key))
                        continue;

                    ResourceManager rm = new ResourceManager(AvailableResourcesInfo.Resources[entry.Key]);

                    foreach (TrnLanguage language in languages)
                    {
                        CultureInfo culture = AvailableResourcesInfo.Languages[language];
                        RepositoryInfo repInfo = new RepositoryInfo(language, rm.GetResourceSet(culture, true, true).OfType<DictionaryEntry>().ToList());

                        if (entries.ContainsKey(entry.Key))
                            entries[entry.Key].Add(repInfo);
                        else
                            entries.Add(entry.Key, new List<RepositoryInfo> { repInfo });
                    }
                }

                return entries;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<TrnSwResourceV1> LoadSwResourcesByKey(Dictionary<string, List<RepositoryInfo>> entries, string key, TrnFilterMode? filterMode)
        {
            List<TrnSwResourceV1> items = new List<TrnSwResourceV1>();

            foreach (KeyValuePair<string, List<RepositoryInfo>> prop in entries)
            {
                foreach (RepositoryInfo repInfo in prop.Value)
                {
                    foreach (DictionaryEntry entry in repInfo.ResourceSet)
                    {
                        string keyResx = entry.Key.ToString();

                        if (!string.IsNullOrEmpty(key) && !MustFilterByKey(keyResx, key, filterMode.Value))
                            continue;

                        TrnSwResourceV1 item = SwResourcesV1MappingHelper.MapSwResourcesV1(keyResx, repInfo.Language, entry.Value.ToString(), prop.Key, UnitOfWork.Context);

                        items.Add(item);
                    }
                }
            }

            return items;
        }

        private bool MustFilterByKey(string keyResx, string keySearch, TrnFilterMode filterMode)
        {
            switch (filterMode)
            {
                case TrnFilterMode.Like:
                    return !keyResx.Contains(keySearch) ? false : true;

                case TrnFilterMode.StartsWith:
                    return !keyResx.StartsWith(keySearch) ? false : true;

                case TrnFilterMode.EndsWith:
                    return !keyResx.EndsWith(keySearch) ? false : true;

                case TrnFilterMode.Equal:
                default:
                    return keyResx != keySearch ? false : true;
            }
        }
    }
}