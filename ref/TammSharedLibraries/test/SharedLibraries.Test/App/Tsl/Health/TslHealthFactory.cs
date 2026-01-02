using System;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.Tamm.SharedLibraries.Test
{
    public interface ITslHealthFactory : ITrnHealthFactory
    {
    }

    public class TslHealthFactory : ITslHealthFactory
    {
        private static readonly Lazy<ITslHealthFactory> _instance = new Lazy<ITslHealthFactory>(() => new TslHealthFactory());
        public static ITslHealthFactory Instance => _instance.Value;

        public ITrnHealth Build()
        {
            return new TslHealth(new TrnHealthSettings());
        }

        public void ForceReload()
        {
            throw new NotImplementedException();
        }
    }
}