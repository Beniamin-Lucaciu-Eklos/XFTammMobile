using System;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Tests
{
    public interface IHealthFactoryStub : ITrnHealthFactory
    {
    }

    public class HealthFactoryStub : IHealthFactoryStub
    {
        private static readonly Lazy<IHealthFactoryStub> _instance = new Lazy<IHealthFactoryStub>(() => new HealthFactoryStub());
        public static IHealthFactoryStub Instance => _instance.Value;

        public ITrnHealth Build()
        {
            return new HealthStub(new TrnHealthSettings());
        }

        public void ForceReload()
        {
            throw new NotImplementedException();
        }
    }
}