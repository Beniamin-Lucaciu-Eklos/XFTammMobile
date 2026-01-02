using System;
using TammMobile.Core.Devices;
using TammMobile.Core.Security;
using TammMobile.Core.UIHelpers;
using TammMobile.Resources;
using TammMobile.Views.Cards.Gas.Write;
using TammMobile.Views.Controls;
using Terranova.CrossPlatform.Mobile.Core;
using Xamarin.Forms;

namespace TammMobile.Views.Devices.Gas
{
    public partial class GasNewInstallationForMeterPage : DeviceContentPage
    {
        protected override void OnInitializeComponent()
        {
            InitializeComponent();
        }

        protected override void OnClearControls()
        {
            base.OnClearControls();

            content.Items.Clear();
            mainContent.Children.Clear();
            innerCommands.Children.Clear();
        }

        protected override void OnCreateControls()
        {
            try
            {
                base.OnCreateControls();

                IsProceedVisible = false;

                IDeviceModel model = Device.Model;

                if (Cards.Gas.Write.GasGeneralInformationsCard.Supports(model))
                {
                    content.Items.Add(new Cards.Gas.Write.GasGeneralInformationsCard(Context));
                    IsProceedVisible = true;
                }

                if (GasPushSchedulerOnOpenedAndClosedValve.Supports(model))
                {
                    content.Items.Add(new GasPushSchedulerOnOpenedAndClosedValve(Context));
                    IsProceedVisible = true;
                }

                if (GasPushSchedulerOnClosedValveCard.Supports(model))
                {
                    content.Items.Add(new GasPushSchedulerOnClosedValveCard(Context));
                    IsProceedVisible = true;
                }

                if (GasPushSchedulerOnOrphanStateCard.Supports(model))
                {
                    content.Items.Add(new GasPushSchedulerOnOrphanStateCard(Context));
                    IsProceedVisible = true;
                }

                if (GasWakeUpCard.Supports(model))
                {
                    content.Items.Add(new GasWakeUpCard(Context));
                    IsProceedVisible = true;
                }

                if (GasPushScheduler1Card.Supports(model))
                {
                    content.Items.Add(new GasPushScheduler1Card(Context));
                    IsProceedVisible = true;
                }

                if (GasPushScheduler2Card.Supports(model))
                {
                    content.Items.Add(new GasPushScheduler2Card(Context));
                    IsProceedVisible = true;
                }

                if (GasPushScheduler3Card.Supports(model))
                {
                    content.Items.Add(new GasPushScheduler3Card(Context));
                    IsProceedVisible = true;
                }

                if (GasPushScheduler4Card.Supports(model))
                {
                    content.Items.Add(new GasPushScheduler4Card(Context));
                    IsProceedVisible = true;
                }

                if (GasSimCard.Supports(model))
                {
                    //Prova di profilazione
                    //content.Items.Add(new GasSimCard(Context, new ViewInfo { AuthorizationCode = TMSwFeatureCodes.StandAloneGasMeter_Card_Installation_SimSettings_XCA6 }));
                    content.Items.Add(new GasSimCard(Context));
                    IsProceedVisible = true;
                }

                if (GasGprsCard.Supports(model))
                {
                    content.Items.Add(new GasGprsCard(Context));
                    IsProceedVisible = true;
                }

                if (Cards.Gas.Write.GasCommunicationCard.Supports(model))
                {
                    content.Items.Add(new GasCommunicationCard(Context));
                    IsProceedVisible = true;
                }

                if (GasPressureThresholdsSettingsCard.Supports(model))
                {
                    GasPressureThresholdsSettingsCard pressureThresholdsSettings = new GasPressureThresholdsSettingsCard(Context);
                    pressureThresholdsSettings.SetBinding(GasPressureThresholdsSettingsCard.BindingContextProperty, "PressureThresholdsSettings");
                    content.Items.Add(pressureThresholdsSettings);
                    IsProceedVisible = true;
                }

                if (GasPhysicalRFChannelInformationPlanCard.Supports(model))
                {
                    content.Items.Add(new GasPhysicalRFChannelInformationPlanCard(Context));
                }

                if (UIDeviceRules.IsWarningEnsureOpticalPortIsReadySupported(model))
                {
                    mainContent.Children.Insert(0, new WarningEnsureOpticalPortIsReadyFrame());
                }

                if (GasWarningStatusNCNMDependentSequenceCard.Supports(model))
                {
                    mainContent.Children.Insert(0, new GasWarningStatusNCNMDependentSequenceCard());
                }

                if (UIDeviceRules.IsWarningStatusNcDependentMetrixMX3000Supported(model) && Device.Status.Value != DeviceStatus.NotConfigured)
                {
                    mainContent.Children.Insert(0, new WarningStatusMetrixMX3000Frame());
                }

                if (UIDeviceRules.IsPM1AffiliationSupported(model, Context.User.CompanyId, Context.Application.SoftwareOptions)
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.StandAloneGasMeter_Button_Installation_GatewayAffiliation_XAA0))
                {
                    var btnPM1Affiliation = new CommandBarButtonView
                    {
                        Text = "StartAffiliationAbbreviation".GetClientResource(),
                        FontIconUnicode = TrnIconFont.Security,
                    };
                    btnPM1Affiliation.SetBinding(CommandBarButtonView.CommandProperty, "StartAffiliationCommand");
                    innerCommands.Children.Add(btnPM1Affiliation);
                }

                if (UIDeviceRules.IsPM1AffiliationMetersitSupported(model)
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.StandAloneGasMeter_Button_Installation_GatewayAffiliation_XAA0))
                {
                    var btnPM1Affiliation = new CommandBarButtonView
                    {
                        Text = "StartAffiliationAbbreviation".GetClientResource(),
                        FontIconUnicode = TrnIconFont.Tungsten,
                    };
                    btnPM1Affiliation.Command = new Command(async () =>
                    {
                        string title = "AffiliationTitleDialog".GetClientResource();
                        string message = "AffiliationMessageDialog".GetClientResource();
                        await Application.Current.MainPage.DisplayAlert(title, message, "OK");
                    });
                    innerCommands.Children.Add(btnPM1Affiliation);
                }

                if (UIDeviceRules.IsCommunicationTestSupported(model, Context.User.CompanyId, Context.Application.SoftwareOptions)
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.StandAloneGasMeter_Button_Installation_CommunicationTest_XAA1))
                {
                    CommandBarButtonView cmdTestCommunication = new CommandBarButtonView
                    {
                        Text = "CommunicationTestAbbreviation".GetClientResource(),
                        FontIconUnicode = TrnIconFont.Wifi,
                    };
                    cmdTestCommunication.SetBinding(CommandBarButtonView.CommandProperty, "CommunicationTestCommand");
                    innerCommands.Children.Add(cmdTestCommunication);
                }

                if (UIDeviceRules.IsSacCommunicationTestWithCommunicationParametersSupported(model)
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.StandAloneGasMeter_Button_Installation_CommunicationTest_XAA1))
                {
                    CommandBarButtonView cmdTestCommunication = new CommandBarButtonView
                    {
                        Text = "CommunicationTestAbbreviation".GetClientResource(),
                        FontIconUnicode = TrnIconFont.Wifi,
                    };
                    cmdTestCommunication.SetBinding(CommandBarButtonView.CommandProperty, "SacCommunicationTestWithCommunicationParametersCommand");
                    innerCommands.Children.Add(cmdTestCommunication);
                }

                if (UIDeviceRules.IsSacCommunicationTestMetersitDnGprsDlmsSupported(model)
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.StandAloneGasMeter_Button_Installation_CommunicationTest_XAA1))
                {
                    CommandBarButtonView cmdTestCommunication = new CommandBarButtonView
                    {
                        Text = "CommunicationTestAbbreviation".GetClientResource(),
                        FontIconUnicode = TrnIconFont.Wifi,
                    };

                    cmdTestCommunication.Command = new Command(async () =>
                    {
                        string title = "CommunicationTest".GetClientResource();
                        string message = "CommunicationTestMetersitDnGprsDlmsMessageDialog".GetClientResource();
                        await Application.Current.MainPage.DisplayAlert(title, message, "OK");
                    });
                    innerCommands.Children.Add(cmdTestCommunication);
                }

                if (UIDeviceRules.IsSacCommunicationTestFiorentiniSsmIcon250LteSupported(model)
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.StandAloneGasMeter_Button_Installation_CommunicationTest_XAA1))
                {
                    CommandBarButtonView cmdTestCommunication = new CommandBarButtonView
                    {
                        Text = "CommunicationTestAbbreviation".GetClientResource(),
                        FontIconUnicode = TrnIconFont.Wifi,
                    };
                    cmdTestCommunication.SetBinding(CommandBarButtonView.CommandProperty, "SacCommunicationTestFiorentiniSsmIcon250LteCommand");
                    innerCommands.Children.Add(cmdTestCommunication);
                }

                if (UIDeviceRules.IsSacCommunicationTestItronCorusSupported(model)
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.StandAloneGasMeter_Button_Installation_CommunicationTest_XAA1))
                {
                    CommandBarButtonView cmdTestCommunication = new CommandBarButtonView
                    {
                        Text = "CommunicationTestAbbreviation".GetClientResource(),
                        FontIconUnicode = TrnIconFont.Wifi,
                    };
                    cmdTestCommunication.SetBinding(CommandBarButtonView.CommandProperty, "SacCommunicationTestItronCorusCommand");
                    innerCommands.Children.Add(cmdTestCommunication);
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