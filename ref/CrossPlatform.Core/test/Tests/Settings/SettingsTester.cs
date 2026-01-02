using Microsoft.Extensions.Configuration;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Settings
{
    public class SettingsTester : Tester
    {
        [Fact]
        public void JsonConfiguration()
        {
            var configurationBuilder = new ConfigurationBuilder();

            //configurationBuilder.AddJsonFile(

            //var configuration = Application.Services.GetRequiredService<IConfiguration>();

            //var appSettings= new AppSettingsStub();
            //configuration.GetSection("appSettings").Bind(appSettings);
        }
    }
}
