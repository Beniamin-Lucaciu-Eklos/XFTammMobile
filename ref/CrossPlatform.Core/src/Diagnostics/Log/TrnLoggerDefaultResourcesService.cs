using System;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Diagnostics.Log
{
    public class TrnLoggerDefaultResourcesService : TrnResourcesService
    {
        private static readonly Lazy<TrnLoggerDefaultResourcesService> _instance = new Lazy<TrnLoggerDefaultResourcesService>(() => new TrnLoggerDefaultResourcesService());
        public static TrnLoggerDefaultResourcesService Instance => _instance.Value;

        private TrnLoggerDefaultResourcesService()
        {
            Use(() =>
            {
                var builder = new TrnLogMessageBuilder();
                builder.Use(this);
                return builder;
            });

            AddResourceSet("DefaultLoggerResources", TrnLoggerDefaultResources.ResourceManager);
        }
    }
}
