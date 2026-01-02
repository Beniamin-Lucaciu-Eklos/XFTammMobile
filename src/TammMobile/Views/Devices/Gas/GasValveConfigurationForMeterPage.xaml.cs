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
    public partial class GasValveConfigurationForMeterPage : DeviceContentPage
    {
        protected override void OnInitializeComponent()
        {
            InitializeComponent();
        }

        protected override void OnClearControls()
        {
            base.OnClearControls();
            mainContent.Children.Clear();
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

                if (UIDeviceRules.IsWarningEnsureOpticalPortIsReadySupported(model))
                {
                    mainContent.Children.Insert(0, new WarningEnsureOpticalPortIsReadyFrame());
                }

                if (GasValveSettingsCard.Supports(UnitOfWork.Context.Stage.Device.Model))
                {
                    content.Items.Add(new GasValveSettingsCard(UnitOfWork.Context));
                    IsProceedVisible = true;
                }

                if (UIDeviceRules.IsValveManagementCplConcordiaF4Supported(UnitOfWork.Context.Stage.Device.Model))
                {
                    content.Items.Add(new GasLeakageTestSettingsCard(UnitOfWork.Context));
                    IsProceedVisible = true;
                }

                if (UIDeviceRules.IsOpenValveOutputStateWriteSupported(UnitOfWork.Context.Stage.Device.Model, UnitOfWork.Context.User.CompanyId, UnitOfWork.Context.Application.SoftwareOptions)
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(UnitOfWork.Context, TMSwFeatureCodes.StandAloneGasMeter_Button_ValveManagement_ValveOpening_XAC0))
                {
                    var btnOpenvalveOutput = new CommandBarButtonView
                    {
                        Text = "OpenValveAbbreviation".GetClientResource(),
                        FontIconUnicode = TrnIconFont.LockOpenRight,
                    };
                    btnOpenvalveOutput.SetBinding(CommandBarButtonView.CommandProperty, "OpenValveCommand");
                    innerCommands.Children.Add(btnOpenvalveOutput);
                }

                if (UIDeviceRules.IsCloseValveOutputStateWriteSupported(UnitOfWork.Context.Stage.Device.Model, UnitOfWork.Context.User.CompanyId, UnitOfWork.Context.Application.SoftwareOptions)
                    && SoftwareFeaturesHelper.IsAuthorizedForUser(UnitOfWork.Context, TMSwFeatureCodes.StandAloneGasMeter_Button_ValveManagement_ValveClosing_XAC1))
                {
                    CommandBarButtonView btmClosedValveOutput = new CommandBarButtonView
                    {
                        Text = "CloseValveAbbreviation".GetClientResource(),
                        FontIconUnicode = TrnIconFont.Lock,
                    };
                    btmClosedValveOutput.SetBinding(CommandBarButtonView.CommandProperty, "CloseValveCommand");
                    innerCommands.Children.Add(btmClosedValveOutput);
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