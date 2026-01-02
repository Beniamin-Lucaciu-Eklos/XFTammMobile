using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Web;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool
{
    /// <summary>
    /// Interaction logic for MdmTesterWindow.xaml
    /// </summary>
    public partial class MdmTesterWindow : Window
    {
        private enum LogKind
        {
            Log, SignalR
        }

        private HttpTesterSignalRHubs _hubs;

        public MdmTesterWindow()
        {
            InitializeComponent();

            Initialize();
        }

        private void Initialize()
        {
            _hubs = new HttpTesterSignalRHubs(Constants.PerpetualUserToken);
            _hubs.OnReportStateChange(x => AppendToLog(LogKind.SignalR, $"SIGNALR: Report update:\r\n{x.SerializeAsJson(TrnJsonSettings.ForLog)}"));
            _hubs.OnNotification(x => AppendToLog(LogKind.SignalR, $"SIGNALR: Notification:\r\n{x.SerializeAsJson(TrnJsonSettings.ForLog)}"));

            txtBaseAddress.Text = "http://localhost:8080/";
            txtEIPMode.Text = "TWS";
            txtBaseAddress.Text = "http://172.31.60.54:8081/";
            txtEIPMode.Text = "MDM";

            txtSerialNumber.Text = "18B4E5MA800002347";
            //Dispatcher.BeginInvoke(new Action(async () =>
            //{
            //    await _hubs.Connect(10000);
            //}));

        }

        private HttpClientOptions BuildHttpOptions()
        {
            return new HttpClientOptions
            {
                BaseAddress = txtBaseAddress.Text,
                EipMode = txtEIPMode.Text
            };
        }

        private async void BtnExecuteManualTests_Click(object sender, RoutedEventArgs e)
        {
            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Execute Test Methods");

                await MdmTester.ExecuteTestMethodsAsync(CancellationToken.None, message => AppendToLog(LogKind.Log, message))
                    .ConfigureAwait(false);

                AppendToLog(LogKind.Log, "Done");
            }));
        }

        private async Task PerformActionAsync(Func<PerformOptions, Task> action)
        {
            Mouse.OverrideCursor = Cursors.Wait;
            try
            {
                SetExpandersEnabled(false);
                ClearLogs();

                var options = new PerformOptions
                {
                    HttpOptions = BuildHttpOptions(),
                    LogMessage = message => AppendToLog(LogKind.Log, message),
                    CancellationToken = CancellationToken.None
                };

                await action(options);
            }
            catch (Exception ex)
            {
                Log(LogKind.Log, ex);
            }
            finally
            {
                Mouse.OverrideCursor = null;
                SetExpandersEnabled(true);
            }
        }

        private void Log<T>(LogKind kind, TrnHttpClientOutcome<T> outcome)
        {
            string text = $"Request: {outcome.RequestUrl}{Environment.NewLine}{Environment.NewLine}";
            if (outcome.HasResponse)
                text = $"{text}Response:{Environment.NewLine}{outcome.Response?.StatusCode} ({(int)outcome.Response?.StatusCode}){Environment.NewLine}{Environment.NewLine}";

            if (outcome.IsSuccess)
                text += $"Outcome:{Environment.NewLine}{outcome.Outcome.SerializeAsJson(TrnJsonSettings.ForLog)}";
            else
                text += $"Error Outcome:{Environment.NewLine}{outcome.ErrorOutcome.SerializeAsJson(TrnJsonSettings.ForLog)}";

            Log(kind, text);
        }

        private void Log(LogKind kind, Exception ex)
        {
            Log(kind, $"ERROR: {MdmApplicationStub.Current.Container.Resolve<ITrnLogger>().GetExceptionDetailsMessage(ex)}");
        }

        private void Log(LogKind kind, string text)
        {
            try
            {
                var control = kind == LogKind.SignalR ? txtSignalRLog : txtLog;
                Dispatcher.Invoke(() => control.Text = text);
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }

        private void AppendToLog(LogKind kind, string text)
        {
            try
            {
                var control = kind == LogKind.SignalR ? txtSignalRLog : txtLog;

                Dispatcher.Invoke(() => control.Text += Environment.NewLine + text);
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }

        private void ClearLogs()
        {
            Dispatcher.Invoke(() =>
            {
                txtLog.Text = null;
                txtSignalRLog.Text = null;
            });
        }

        private void SetExpandersEnabled(bool isEnabled)
        {
            Dispatcher.Invoke(() =>
            {
                expDeviceSecurityKeys.IsEnabled = isEnabled;
                expCompanies.IsEnabled = isEnabled;
                expCompanyProfiles.IsEnabled = isEnabled;
            });
        }

        private void ShowErrorMessage(string message)
        {
            Dispatcher.Invoke(() => MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error));
        }
    }
}