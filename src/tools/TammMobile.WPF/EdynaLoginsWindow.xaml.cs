using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using TammMobile.Core;
using TammMobile.Core.Configuration;
using TammMobile.Core.Ioc;
using TammMobile.Core.Outcome;
using TammMobile.Services.Db;
using TammMobile.Services.Devices.TSMLWrapper;
using TammMobile.Services.Web.MDM;
using TammMobile.UnitsOfWork.Configuration;
using TammMobile.UnitsOfWork.Login;

namespace TammMobile.WPF
{
    /// <summary>
    /// Interaction logic for EdynaLoginsWindow.xaml
    /// </summary>
    public partial class EdynaLoginsWindow : Window
    {
        public EdynaLoginsWindow()
        {
            InitializeComponent();
            lblInfo.Content = "Ready";
        }

        private async void SynchronizeDatabaseWithLogins_Click(object sender, RoutedEventArgs e)
        {
            Cursor = Cursors.Wait;
            try
            {
                TammMobile.App.DatabasePath = TammMobile.App.LogPath = new Core.IO.TrnStoragePath() { Root = @"c:\", Path = "temp" };

                TammMobile.App.InitializeLogger(true);

                var context = new TrnContext(new TammMobile.App());
                //context.ConfigurationData.WebServiceAddress = "http://10.0.124.18:5001";
                //context.ConfigurationData.EipMode = "SELTEST";

                context.ConfigurationData.WebServiceAddress = "http://10.0.124.18:6001";
                context.ConfigurationData.EipMode = "SEL";
                context.ConfigurationData.WfmId = "6006D606646606";

                var svcDB = new DbService();
                var svcMDM = new MdmService(context);
                var svcTsm = new TSMLService();

                var taskSaveSettings = new SaveConfigurationOnDBTask(context.ConfigurationData, svcDB);
                TrnDataOutcome<TrnBoolOutcome> outcomeSaveSettings = await taskSaveSettings.Run();

                if (!outcomeSaveSettings.IsSuccess)
                {
                    MessageBox.Show(outcomeSaveSettings.GetErrorMessage(), "Save Settings error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var taskSync = new SynchronizeWithMdmServiceTask(context, svcDB, svcMDM, svcTsm);
                TrnDataOutcome<TrnBoolOutcome> outcomeSync = await taskSync.Run();

                if (!outcomeSync.IsSuccess)
                {
                    MessageBox.Show(outcomeSync.GetErrorMessage(), "Synchronization error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var credentials = File.ReadAllLines("Edyna_anagrafica_AUTH_Mobile.csv");
                //"e.granata", "Terranova!9"

                bool hasErrors = false;

                foreach (var credential in credentials)
                {
                    var values = credential.Split(',');

                    var taskLogin = new LoginTask(values[0], values[1], "fUkAQRE-MAkqICkkNQ", Core.TrnAuthenticationKind.Form, svcDB, svcMDM);
                    TrnDataOutcome<TrnUser> outcomeLogin = await taskLogin.Run();
                    hasErrors &= outcomeLogin.IsSuccess;

                    string resultDescription = outcomeLogin.IsSuccess ? "Successful" : "Failed";
                    string info = $"{resultDescription} login for {values[0]}";
                    TrnLogger.Instance.WriteInfo(info);
                    lblInfo.Content = info;
                    Application.Current.Dispatcher.Invoke(DispatcherPriority.Background, new ThreadStart(delegate { }));
                }

                var finalResult = hasErrors ? "Done" : "Done with some failed logins";
                MessageBox.Show(finalResult, "Fill Database");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                lblInfo.Content = "Ready";
                Cursor = Cursors.Arrow;
            }
        }
    }
}
