namespace SharedDataStore
{
    public interface IStrategyResultEx : IIdentifiable
    {
        string Kpdr { get; set; }

        IStrategyResult Result { get; set; }
    }
}