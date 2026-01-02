using System.IO;
using System.Threading.Tasks;
using System.Windows;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Tests.Tool.Testers;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool
{
    public partial class MdmTesterWindow
    {
        private async void BtnGetWorkOrders_Click(object sender, RoutedEventArgs e)
        {
            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Get WorkOrder...");
                var outcome = await WorkOrdersTester.GetWorkOrders(options);
                Log(LogKind.Log, outcome);
            }));
        }

        private async void BtnPatchWorkOrder_Click(object sender, RoutedEventArgs e)
        {
            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Patch WorkOrder...");
                WorkOrderActionRequestV1 workOrderRequest = new WorkOrderActionRequestV1()
                {
                    Id = "ID",
                    ErpCode = "ERPCODE"
                };

                string finalize = File.ReadAllText(@"C:\Dev\!EdynaTaskForce\WorkOrderComandoAggiornamento.txt");
                workOrderRequest = finalize.TryDeserializeJson<WorkOrderActionRequestV1>(TrnJsonSettings.Default, null);

                var outcome = await WorkOrdersTester.PatchWorkOrderAsync(workOrderRequest, options);
                Log(LogKind.Log, outcome);
            }));
        }
    }
}
