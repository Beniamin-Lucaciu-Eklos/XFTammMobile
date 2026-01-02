using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TammMobile.Core.Devices;
using TammMobile.Core.ResourceDictionaries;
using TammMobile.Resources;
using TammMobile.Views.Cards;
using TammMobile.Views.Cards.Electric.GME;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TammMobile.Views.Devices.Electric.GME
{
    public partial class GMEDataReadingsPage : DeviceContentPage
    {
        protected override void OnInitializeComponent()
        {
            InitializeComponent();
        }

        protected override void OnClearControls()
        {
            base.OnClearControls();

            content.Items.Clear();
            innerCommands.Children.Clear();
        }

        protected override void OnCreateControls()
        {
            try
            {
                base.OnCreateControls();

                IsProceedVisible = false;

                IDeviceModel model = Device.Model;

                AddDownloadDataCard();

                if (UIDeviceRules.IsWarningConnectionTimeoutActarisSL7000Supported(model))
                {
                    GMEUIMessageReadCard uIWarningConnectionTimeoutMessage = new GMEUIMessageReadCard();
                    uIWarningConnectionTimeoutMessage.SetDynamicResource(GMEUIMessageReadCard.ContentBackgroundColorProperty, "PinkColor");
                    uIWarningConnectionTimeoutMessage.Message = "ActarisSl7000WarningWaitingConnectionTimeout".GetClientResource();
                    content.Items.Add(uIWarningConnectionTimeoutMessage);
                }

                if (GMEDataReadingCard.Supports(model))
                {
                    content.Items.Add(new GMEDataReadingCard(Context));
                    IsProceedVisible = true;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void AddDownloadDataCard()
        {
            var showDownloadDataCard = new GMEShowDownloadDataCard();
            showDownloadDataCard.SetDynamicResource(GMEShowDownloadDataCard.ContentBackgroundColorProperty, "CardHeaderButtonBackgroundColor");
            showDownloadDataCard.Title = "AcquiredData".GetClientResource();
            showDownloadDataCard.Message = "DownloadDataResultText".GetClientResource();
            showDownloadDataCard.SetBinding(GMEShowDownloadDataCard.CommandProperty, "ShowDownloadDataCommand");
            content.Items.Add(showDownloadDataCard);
        }
    }
}