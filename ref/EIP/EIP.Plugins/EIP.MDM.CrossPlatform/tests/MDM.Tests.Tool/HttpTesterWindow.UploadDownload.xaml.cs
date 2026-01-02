using Microsoft.Win32;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Tests.Tool.Testers;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool
{
    public partial class MdmTesterWindow
    {
        private async void BtnDownloadFile_Click(object sender, RoutedEventArgs e)
        {
            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Download file...");
                TrnHttpClientOutcome<byte[]> outcome = await UploadDownloadTester.DownloadFile(options);

                if (outcome.IsSuccess)
                {
                    SaveFileDialog dlgSave = new SaveFileDialog();
                    dlgSave.FileName = outcome.Response.Content.Headers.ContentDisposition.FileName;
                    dlgSave.OverwritePrompt = true;
                    if (dlgSave.ShowDialog() == true)
                    {
                        File.Delete(dlgSave.FileName);
                        File.WriteAllBytes(dlgSave.FileName, outcome.Outcome.Data);
                    }
                }

                Log(LogKind.Log, outcome);
            }));
        }
    }
}
