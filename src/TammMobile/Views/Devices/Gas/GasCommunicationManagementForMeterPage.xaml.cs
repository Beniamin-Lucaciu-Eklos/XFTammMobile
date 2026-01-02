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
    public partial class GasCommunicationManagementForMeterPage : DeviceContentPage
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

                //content.Items.Add(new ImportConfigurationCard());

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

                if (GasWakeUpCard.Supports(model, true))
                {
                    content.Items.Add(new GasWakeUpCard(Context, true));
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
                    content.Items.Add(new GasSimCard(Context, new ViewInfo { AuthorizationCode = TMSwFeatureCodes.StandAloneGasMeter_Card_CommunicationManagement_SimSettings_XCB6 }));
                    IsProceedVisible = true;
                }

                if (GasGprsCard.Supports(model))
                {
                    content.Items.Add(new GasGprsCard(Context));
                    IsProceedVisible = true;
                }

                if (GasCommunicationCard.Supports(model, true))
                {
                    content.Items.Add(new GasCommunicationCard(Context, true));
                    IsProceedVisible = true;
                }

                if (GasPhysicalChannelInformationPlanCard.Supports(model))
                {
                    content.Items.Add(new GasPhysicalChannelInformationPlanCard(Context));
                    IsProceedVisible = true;
                }

                if (GasPhysicalRFChannelInformationPlanCard.Supports(model))
                {
                    content.Items.Add(new GasPhysicalRFChannelInformationPlanCard(Context));
                }

                if (GasCommunicationWithGatewayCard.Supports(model))
                {
                    content.Items.Add(new GasCommunicationWithGatewayCard(Context));
                    IsProceedVisible = true;
                }

                if (GasCommunicationPriorityBandsSetupCard.Supports(model))
                {
                    content.Items.Add(new GasCommunicationPriorityBandsSetupCard(Context));
                    IsProceedVisible = true;
                }

                if (UIDeviceRules.IsWarningEnsureOpticalPortIsReadySupported(model))
                {
                    mainContent.Children.Insert(0, new WarningEnsureOpticalPortIsReadyFrame());
                }

                if (UIDeviceRules.IsWarningStatusNcDependentMetrixMX3000Supported(model) && Device.Status.Value != DeviceStatus.NotConfigured)
                {
                    mainContent.Children.Insert(0, new WarningStatusMetrixMX3000Frame());
                }

                if (GasWarningStatusNONMDependentSequenceCard.Supports(model))
                {
                    mainContent.Children.Insert(0, new GasWarningStatusNONMDependentSequenceCard());
                }

                if (UIDeviceRules.IsPM1PushSupported(model, Context.User.CompanyId, Context.Application.SoftwareOptions)
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.StandAloneGasMeter_Button_CommunicationManagement_CommunicationTest_XAB1))
                {
                    var btnPM1PushData = new CommandBarButtonView
                    {
                        Text = "PM1PushData".GetClientResource(),
                        FontIconUnicode = TrnIconFont.Security,
                    };
                    btnPM1PushData.SetBinding(CommandBarButtonView.CommandProperty, "PM1PushDataCommand");
                    innerCommands.Children.Add(btnPM1PushData);
                }

                if (UIDeviceRules.IsPM1PushMetersitSupported(model)
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.StandAloneGasMeter_Button_CommunicationManagement_CommunicationTest_XAB1))
                {
                    var btnPM1Push = new CommandBarButtonView
                    {
                        Text = "StartPushAbbreviation".GetClientResource(),
                        FontIconUnicode = TrnIconFont.Star,
                    };
                    btnPM1Push.Command = new Command(async () =>
                    {
                        string title = "PushTitleDialog".GetClientResource();
                        string message = "PushMessageDialog".GetClientResource();
                        await Application.Current.MainPage.DisplayAlert(title, message, "OK");
                    });
                    innerCommands.Children.Add(btnPM1Push);
                }

                if (UIDeviceRules.IsPM1AffiliationSupported(model, Context.User.CompanyId, Context.Application.SoftwareOptions)
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.StandAloneGasMeter_Button_CommunicationManagement_GatewayAffiliation_XAB0))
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
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.StandAloneGasMeter_Button_CommunicationManagement_GatewayAffiliation_XAB0))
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
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.StandAloneGasMeter_Button_CommunicationManagement_CommunicationTest_XAB1))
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
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.StandAloneGasMeter_Button_CommunicationManagement_CommunicationTest_XAB1))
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
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.StandAloneGasMeter_Button_CommunicationManagement_CommunicationTest_XAB1))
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
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(Context, TMSwFeatureCodes.StandAloneGasMeter_Button_CommunicationManagement_CommunicationTest_XAB1))
                {
                    CommandBarButtonView cmdTestCommunication = new CommandBarButtonView
                    {
                        Text = "CommunicationTestAbbreviation".GetClientResource(),
                        FontIconUnicode = TrnIconFont.Wifi,
                    };
                    cmdTestCommunication.SetBinding(CommandBarButtonView.CommandProperty, "SacCommunicationTestFiorentiniSsmIcon250LteCommand");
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