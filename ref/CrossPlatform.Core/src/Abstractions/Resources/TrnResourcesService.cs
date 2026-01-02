using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Resources;
using System.Threading;
using Terranova.CrossPlatform.Core.Diagnostics;
using static System.FormattableString;

namespace Terranova.CrossPlatform.Core.Abstractions.Resources
{
    public interface ITrnResourcesService : ITrnDIDependent<Func<ITrnLogMessageBuilder>>
    {
        string GetResource(string resourceName);
        string GetResource(string resourceName, CultureInfo culture);

        string GetConstantResource<T>(T enumEntry) where T : struct, IConvertible;
        string GetConstantResource<T>(T enumEntry, CultureInfo culture) where T : struct, IConvertible;
        string GetConstantResource<T>(T enumEntry, string constantTag, CultureInfo culture) where T : struct, IConvertible;

        string GetConstantResource(string constantName, string constantValue, CultureInfo culture);
        string GetConstantResource(string constantName, string constantValue, string constantTag, CultureInfo culture);

        Dictionary<string, string> GetResourceSet(string resourceSetName, CultureInfo culture);

        ITrnLogMessageBuilder CreateLogMessageBuilder();
    }

    public abstract class TrnResourcesService : ITrnResourcesService
    {
        private readonly Dictionary<string, ResourceManager> _resourceSets = new Dictionary<string, ResourceManager>();

        private Func<ITrnLogMessageBuilder> _createLogMessageBuilder;

        public Dictionary<string, ResourceManager> ResourceSets => new Dictionary<string, ResourceManager>(_resourceSets);

        public void Use(Lazy<Func<ITrnLogMessageBuilder>> dependency)
        {
            Use(dependency.Value);
        }

        public void Use(Func<ITrnLogMessageBuilder> dependency)
        {
            _createLogMessageBuilder = dependency;
        }

        protected void AddResourceSet(string key, ResourceManager manager)
        {
            if (!_resourceSets.ContainsKey(key))
                _resourceSets.Add(key, manager);
        }

        public virtual string GetResource(string resourceName)
        {
            return GetResource(resourceName, Thread.CurrentThread.CurrentCulture);
        }

        public virtual string GetResource(string resourceName, CultureInfo culture)
        {
            string resource = FindInResources(resourceName, culture);
            return resource;
        }

        public virtual string GetConstantResource<T>(T enumEntry) where T : struct, IConvertible
        {
            return GetConstantResource(enumEntry, null, Thread.CurrentThread.CurrentCulture);
        }

        public virtual string GetConstantResource<T>(T enumEntry, CultureInfo culture) where T : struct, IConvertible
        {
            return GetConstantResource(enumEntry, null, culture);
        }

        public virtual string GetConstantResource<T>(T enumEntry, string constantTag, CultureInfo culture) where T : struct, IConvertible
        {
            string resource = GetConstantResource(typeof(T).Name, enumEntry.ToString(), constantTag, culture);
            return resource;
        }

        public virtual string GetConstantResource(string constantName, string constantValue, CultureInfo culture)
        {
            string resource = GetConstantResource(constantName, constantValue, null, culture);
            return resource;
        }

        public virtual string GetConstantResource(string constantName, string constantValue, string constantTag, CultureInfo culture)
        {
            string resourceName = $"{constantName}_{constantValue}";

            if (!constantTag.IsNullOrEmpty())
                resourceName = $"{resourceName}_{constantTag}";

            string resource = FindInConstantResources(resourceName, culture);
            return resource;
        }

        public Dictionary<string, string> GetResourceSet(string resourceSetName, CultureInfo culture)
        {
            ResourceManager manager = _resourceSets[resourceSetName];

            var items = manager.GetResourceSet(culture, true, true).OfType<DictionaryEntry>();

            var resourceSet = new Dictionary<string, string>();

            foreach (var item in items)
            {
                resourceSet.Add(Invariant($"{item.Key}"), Invariant($"{item.Value}"));
            }

            return resourceSet;
        }

        protected virtual string FindInResources(string resourceName, CultureInfo culture)
        {
            return FindInSet(resourceName, culture);
        }

        protected virtual string FindInConstantResources(string resourceName, CultureInfo culture)
        {
            return FindInSet(resourceName, culture);
        }

        protected virtual string FindInSet(string resourceName, CultureInfo culture)
        {
            foreach (var resourceSet in _resourceSets)
            {
                string resource = resourceSet.Value.GetString(resourceName, culture);
                if (!resource.IsNullOrEmpty())
                    return resource;
            }

            return null;
        }

        public ITrnLogMessageBuilder CreateLogMessageBuilder()
        {
            return _createLogMessageBuilder();
        }
    }
}