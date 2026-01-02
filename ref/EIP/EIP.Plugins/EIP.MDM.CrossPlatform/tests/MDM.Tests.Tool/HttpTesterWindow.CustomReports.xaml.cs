using System.Threading.Tasks;
using System.Windows;
using Terranova.EIP.Plugin.MDM.Tests.Tool.Testers;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool
{
    public partial class MdmTesterWindow
    {
        private async void BtnLoadCustomReport_Click(object sender, RoutedEventArgs e)
        {
            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Load custom report...");
                var outcome = await CustomReportsTester.Load(options);
                Log(LogKind.Log, outcome);
            }));
        }

        private async void BtnEnqueueCustomReport_Click(object sender, RoutedEventArgs e)
        {
            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Enqueue custom report...");
                var outcome = await CustomReportsTester.EnqueueReportAsync(options);
                Log(LogKind.Log, outcome);
            }));
        }
    }
}
