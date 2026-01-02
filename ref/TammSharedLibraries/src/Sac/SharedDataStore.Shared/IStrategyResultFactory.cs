
namespace SharedDataStore
{
    public interface IStrategyResultFactory
    {
        IStrategyResult Create();
        IStrategyResult Create(IStrategyResultLite srl);
        IStrategyResult Create(DeviceConfiguration.tExtension eConf);
    }
}