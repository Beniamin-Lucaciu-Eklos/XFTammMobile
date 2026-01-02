using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace TammMobile.Core.Data;

public interface ITMDataSupportOptionsService : ITrnDataSupportOptionsService
{
}

public class TMDataSupportOptionsService : TrnDataSupportOptionsService, ITMDataSupportOptionsService
{
    public const string SqLiteDbSectionKey = "SqLite";

    public TMDataSupportOptionsService(TrnDataSupportOptions options)
        : base(options)
    {
    }
}
