using System;
using TammMobile.Core.Devices;
using TammMobile.Core.Security;
using TammMobile.Core.UIHelpers;
using TammMobile.Resources;
using TammMobile.Views.Cards.Gas.Write;
using TammMobile.Views.Cards.Water.Write;
using TammMobile.Views.Controls;
using Terranova.CrossPlatform.Mobile.Core;
using Xamarin.Forms;

namespace TammMobile.Views.Devices.Water.Configurator
{
    public partial class WaterCommunicationManagementPage : DeviceContentPage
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

                if (WaterNBIoTSetupCard.Supports(model))
                {
                    content.Items.Add(new WaterNBIoTSetupCard(Context));
                    IsProceedVisible = true;
                }

                if (WaterSimCard.Supports(model))
                {
                    content.Items.Add(new WaterSimCard(Context));
                    IsProceedVisible = true;
                }

                if (WaterGprsCard.Supports(model))
                {
                    content.Items.Add(new WaterGprsCard(Context));
                    IsProceedVisible = true;
                }

                if (WaterLoraCommunicationSetupCard.Supports(model))
                {
                    content.Items.Add(new WaterLoraCommunicationSetupCard(Context));
                    IsProceedVisible = true;
                }

                if (WaterWMBusCommunicationSetupCard.Supports(model))
                {
                    content.Items.Add(new WaterWMBusCommunicationSetupCard(Context));
                    IsProceedVisible = true;
                }

                if (WaterCommunicationCard.Supports(model))
                {
                    content.Items.Add(new WaterCommunicationCard(Context));
                    IsProceedVisible = true;
                }

                if (UIDeviceRules.IsPushFiorentiniAquoWithParametersSupported(model)
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.ConfiguratorWaterMeter_Button_CommunicationManagement_CommunicationTest_XAE0))
                {
                    CommandBarButtonView cmdTestCommunication = new CommandBarButtonView
                    {
                        Text = "CommunicationTestAbbreviation".GetClientResource(),
                        FontIconUnicode = TrnIconFont.BigTopUpdates,
                    };
                    cmdTestCommunication.SetBinding(CommandBarButtonView.CommandProperty, "CommunicationTestWithParametersCommand");
                    innerCommands.Children.Add(cmdTestCommunication);
                }
                else if (UIDeviceRules.IsPushFiorentiniWaterSupported(model)
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.ConfiguratorWaterMeter_Button_CommunicationManagement_CommunicationTest_XAE0))
                {
                    CommandBarButtonView cmdTestCommunication = new CommandBarButtonView
                    {
                        Text = "CommunicationTestAbbreviation".GetClientResource(),
                        FontIconUnicode = TrnIconFont.BigTopUpdates,
                    };
                    cmdTestCommunication.SetBinding(CommandBarButtonView.CommandProperty, "CommunicationTestCommand");
                    innerCommands.Children.Add(cmdTestCommunication);
                }

                if (UIDeviceRules.IsForceLoraJoinSupported(model)
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.ConfiguratorWaterMeter_Button_CommunicationManagement_LoRaJoin_XAE1))
                {
                    CommandBarButtonView cmdForceLoraJoin = new CommandBarButtonView
                    {
                        Text = "ForceLoraJoin".GetClientResource(),
                        FontIconUnicode = TrnIconFont.LeakAdd
                    };
                    cmdForceLoraJoin.SetBinding(CommandBarButtonView.CommandProperty, "ForceLoraJoinCommand");
                    innerCommands.Children.Add(cmdForceLoraJoin);
                }

                if (UIDeviceRules.IsForceRadioOnSupported(model)
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.ConfiguratorWaterMeter_Button_CommunicationManagement_RadioOn_XAE2))
                {
                    CommandBarButtonView cmdForceRadioOn = new CommandBarButtonView
                    {
                        Text = "ForceRadioOn".GetClientResource(),
                        FontIconUnicode = TrnIconFont.PowerSettingsNew
                    };
                    cmdForceRadioOn.SetBinding(CommandBarButtonView.CommandProperty, "ForceRadioOnCommand");
                    innerCommands.Children.Add(cmdForceRadioOn);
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