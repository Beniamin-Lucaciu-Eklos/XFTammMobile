using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public interface ITslDataSupportOptionsService : ITrnDataSupportOptionsService
{
}

public class TslDataSupportOptionsService : TrnDataSupportOptionsService, ITslDataSupportOptionsService
{
    public const string LocalDbSectionKey = "MSSQLLocalDB";
    public const string TMdmDevelopDbSectionKey = "TMdmDevelop";
    public const string TwsURA_LACESDbSectionKey = "TwsURA_LACES";

    public TslDataSupportOptionsService(TrnDataSupportOptions options)
        : base(options)
    {
    }
}
