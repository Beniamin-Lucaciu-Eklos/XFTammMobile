using SharedDataStore;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacStrategyResultFactory : IStrategyResultFactory
{
    public IStrategyResult Create()
    {
        return new TMSacStrategyResult();
    }

    public IStrategyResult Create(DeviceConfiguration.tExtension eConf)
    {
        return new TMSacStrategyResult(eConf);
    }

    public IStrategyResult Create(IStrategyResultLite srl)
    {
        return new TMSacStrategyResult((TMSacStrategyResultLite)srl);
    }
}
