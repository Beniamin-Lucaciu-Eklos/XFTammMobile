using System;
using TammMobile.Core.Devices;
using TammMobile.Core.Security;
using TammMobile.Core.UIHelpers;
using TammMobile.Resources;
using TammMobile.Views.Cards.Electric.GME;
using TammMobile.Views.Cards.Electric.GME.Write;
using TammMobile.Views.Controls;
using Terranova.CrossPlatform.Mobile.Core;
using Xamarin.Forms;

namespace TammMobile.Views.Devices.Electric.GME
{
    public partial class GMEInstallationPage : DeviceContentPage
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

                if (UIDeviceRules.IsWarningConnectionTimeoutActarisSL7000Supported(model))
                {
                    GMEUIMessageReadCard uIWarningConnectionTimeoutMessage = new GMEUIMessageReadCard();
                    uIWarningConnectionTimeoutMessage.SetDynamicResource(GMEUIMessageReadCard.ContentBackgroundColorProperty, "PinkColor");
                    uIWarningConnectionTimeoutMessage.Message = "ActarisSl7000WarningWaitingConnectionTimeout".GetClientResource();
                    content.Items.Add(uIWarningConnectionTimeoutMessage);
                }

                if (GMEWriteGeneralInformationsCard.Supports(model))
                {
                    content.Items.Add(new GMEWriteGeneralInformationsCard(Context));
                    IsProceedVisible = true;
                }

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

                //TODO: da rivedere la card? ci sono anche i LoadProfile...
                if (GMELoggerSettingsCard.Supports(model))
                {
                    content.Items.Add(new GMELoggerSettingsCard(Context));
                    IsProceedVisible = true;
                }

                if (UIDeviceRules.IsMDMCommunicationTest(model)
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.StandAloneGMEMeter_Button_Installation_CommunicationTest_XAF0))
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