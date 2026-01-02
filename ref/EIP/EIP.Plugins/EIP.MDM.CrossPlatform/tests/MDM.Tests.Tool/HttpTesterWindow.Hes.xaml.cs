using System.Threading.Tasks;
using System.Windows;
using Terranova.EIP.Plugin.MDM.Tests.Tool.Testers;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool
{
    public partial class MdmTesterWindow
    {
        private async void BtnUpdateTammAmrCommandsV1_Click(object sender, RoutedEventArgs e)
        {
            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "login...");

                var outcome = await HesTester.UpdateTammAmrCommandsV1Async(options);
                Log(LogKind.Log, outcome);
            }));
        }
    }
}
