using SharedDataStore;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class StrategyResultFactoryFake : IStrategyResultFactory
{
    public IStrategyResult Create()
    {
        return new StrategyResultFake();
    }

    public IStrategyResult Create(DeviceConfiguration.tExtension eConf)
    {
        return new StrategyResultFake(eConf);
    }

    public IStrategyResult Create(IStrategyResultLite srl)
    {
        return new StrategyResultFake((StrategyResultLiteFake)srl);
    }
}
