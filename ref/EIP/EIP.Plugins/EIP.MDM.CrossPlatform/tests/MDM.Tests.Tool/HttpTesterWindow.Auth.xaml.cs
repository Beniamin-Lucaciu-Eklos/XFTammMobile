using System.Threading.Tasks;
using System.Windows;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;
using Terranova.EIP.Plugin.MDM.Tests.Tool.Testers;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool
{
    public partial class MdmTesterWindow
    {
        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "login...");

                TrnHttpClientOutcome<LoggedUserV1> outcome = await AuthTester.LoginAsApplicationAsync(options);
                Log(LogKind.Log, outcome);
            }));
        }
    }
}
