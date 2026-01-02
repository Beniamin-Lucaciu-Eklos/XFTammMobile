using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using TammMobile.Core.Devices.Tsm;
using TammMobile.Core.Repositories.Db;
using TammMobile.Core.Repositories.MdmWebApi;
using TammMobile.Core.Security;
using TammMobile.Core.Services.Configuration;
using TammMobile.Core.Services.Db;
using TammMobile.Core.Services.Web;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.IO;

namespace TammMobile.Tools.WPF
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
                TammMobile.App.DatabasePath = TammMobile.App.LogPath = new TrnStoragePath() { Root = @"c:\", Path = "temp" };

                TammMobile.App.InitializeLogger(true);

                var context = TammMobile.App.BuildContext(null);
                //Context.Application.ConfigurationData.WebServiceAddress = "http://10.0.124.18:5001";
                //Context.Application.ConfigurationData.EipMode = "SELTEST";

                context.Application.Configuration.WebServerAddress = "http://10.0.124.18:6001";
                context.Application.Configuration.EipMode = "SEL";
                context.Application.Configuration.WfmId = "6006D606646606";

                var repoDb = new DbRepository();
                var svcDb = new Lazy<IDbService>(() => new DbService(repoDb));
                var repoMdmWebApi = new Lazy<IMdmWebApiRepository>(() => new MdmWebApiRepository(context.Application.Configuration.WebServerAddress));
                var svcTsm = new Lazy<ITSMService>(() => new TSMService());

                using (var uow = new ConfigurationUnitOfWork(context, svcDb, repoMdmWebApi, svcTsm))
                {
                    var taskSaveSettings = new SaveConfigurationOnDbTask(context.Application.Configuration, uow);
                    TrnTaskOutcome<bool> outcomeSaveSettings = await taskSaveSettings.Run();

                    if (!outcomeSaveSettings.IsSuccess)
                    {
                        MessageBox.Show(outcomeSaveSettings.Exception.Message, "Save Settings error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    var taskSync = new SynchronizeWithMdmServiceTask(uow);
                    TrnTaskOutcome<bool> outcomeSync = await taskSync.Run();

                    if (!outcomeSync.IsSuccess)
                    {
                        MessageBox.Show(outcomeSync.Exception.Message, "Synchronization error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    var credentials = File.ReadAllLines("Edyna_anagrafica_AUTH_Mobile.csv");
                    //"e.granata", "Terranova!9"

                    bool hasErrors = false;

                    foreach (var credential in credentials)
                    {
                        var values = credential.Split(',');

                        var taskLogin = new LoginTask(values[0], values[1], "fUkAQRE-MAkqICkkNQ", TrnAuthenticationKind.Form, uow);
                        var outcomeLogin = await taskLogin.Run();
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
