using System;
using TammMobile.Core.Devices;
using TammMobile.Core.Security;
using TammMobile.Core.UIHelpers;
using TammMobile.Resources;
using TammMobile.Views.Cards.Electric.GME;
using TammMobile.Views.Controls;
using Terranova.CrossPlatform.Mobile.Core;
using Xamarin.Forms;

namespace TammMobile.Views.Devices.Electric.GME
{
    public partial class GMECommunicationManagementPage : DeviceContentPage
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

                //content.Items.Add(new ImportConfigurationCard());

                if (GMESimCard.Supports(model))
                {
                    content.Items.Add(new GMESimCard(Context));
                    IsProceedVisible = true;
                }

                if (GMEGprsCard.Supports(model))
                {
                    content.Items.Add(new GMEGprsCard(Context));
                    IsProceedVisible = true;
                }

                if (UIDeviceRules.IsMDMCommunicationTest(model)
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.StandAloneGMEMeter_Button_CommunicationManagement_CommunicationTest_XAG0))
                {
                    CommandBarButtonView cmdMDMCommunicationTest = new CommandBarButtonView
                    {
                        Text = "CommunicationTestAbbreviation".GetClientResource(),
                        FontIconUnicode = TrnIconFont.Wifi,
                    };
                    cmdMDMCommunicationTest.SetBinding(CommandBarButtonView.CommandProperty, "MDMCommunicationTestCommand");
                    innerCommands.Children.Add(cmdMDMCommunicationTest);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}