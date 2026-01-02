using System.Threading.Tasks;

namespace Terranova.Tamm.SharedLibraries.Test;

public class Program
{
    public static async Task Main(string[] args)
    {
        new Hes.DeviceEventsResourcesTests().ReorderResx();
        new Hes.DeviceEventsResourcesTests().ResxMismatch();
        new Hes.DeviceEventsResourcesTests().ResxDuplicates();

        new Hes.DeviceEventsResourcesTests().ExistingLocalizedResource();
        //new Hes.DeviceEventsTester().GetLocalizedResourceOrDefault();
        //new Terranova.Tamm.SharedLibraries.Test.Sac.SacAppOptionsTester().SacAppOptionsFromAppConfig();
        //new Terranova.Tamm.SharedLibraries.Test.Sac.SacAppOptionsTester().SacAppOptionsFromFakeValues();

        //new Terranova.Tamm.SharedLibraries.Test.Sac.SacAppOptionsTester().SacFileStorageOptionsFromAppConfig();
        //new Terranova.Tamm.SharedLibraries.Test.Sac.SacAppOptionsTester().SacFileStorageOptionsFromFakeValues();

        //new Terranova.Tamm.SharedLibraries.Test.Sac.SacAppOptionsTester().AccessServerOptionsFromAppConfig();
        //new Terranova.Tamm.SharedLibraries.Test.Sac.SacAppOptionsTester().AccessServerOptionsFromFakeValues();

        //new Terranova.Tamm.SharedLibraries.Test.Sac.SacAppOptionsTester().WebApiSenderOptionsFromAppConfig();
        //new Terranova.Tamm.SharedLibraries.Test.Sac.SacAppOptionsTester().WebApiSenderOptionsFromFakeValues();

        //new Terranova.Tamm.SharedLibraries.Test.Sac.SacAppOptionsTester().WebApiLoginClientOptionsFromAppConfig();
        //new Terranova.Tamm.SharedLibraries.Test.Sac.SacAppOptionsTester().WebApiLoginClientOptionsFromFakeValues();

        //new Terranova.Tamm.SharedLibraries.Test.Sac.SacAppOptionsTester().WebApiClientOptionsFromAppConfig();
        //new Terranova.Tamm.SharedLibraries.Test.Sac.SacAppOptionsTester().WebApiClientOptionsFromFakeValues();

        new Terranova.Tamm.SharedLibraries.Test.Sac.SacAppOptionsTester().TimeLimitsOptionsFromAppConfig();
        new Terranova.Tamm.SharedLibraries.Test.Sac.SacAppOptionsTester().TimeLimitsOptionsFromFakeValues();

        //new Terranova.Tamm.SharedLibraries.Test.Erp.McdmTester().TestSendSupplyPointTariffData_New();

        await Task.Delay(0);
    }
}
